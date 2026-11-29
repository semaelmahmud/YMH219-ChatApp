using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;

namespace ChatApp.Core;

/// <summary>
/// TcpListener tabanlı sohbet sunucusu. Birden çok istemciyi aynı "odada" toplar,
/// genel ve özel mesajları iletir, katılma/ayrılma bildirimlerini ve kullanıcı listesini dağıtır.
/// Tüm ağ işlemleri async/await ile yapılır; olaylar arka plan iş parçacığından tetiklenir.
/// </summary>
public sealed class ChatSunucu : IAsyncDisposable
{
    private readonly ConcurrentDictionary<Guid, BagliIstemci> _istemciler = new();
    private TcpListener? _dinleyici;
    private CancellationTokenSource? _cts;
    private Task? _kabulGorevi;

    public bool Calisiyor { get; private set; }
    public int Port { get; private set; }
    public IPAddress? Adres { get; private set; }
    public MesajGecmisi Gecmis { get; } = new();

    public IReadOnlyList<BagliIstemci> Istemciler =>
        _istemciler.Values.Where(i => i.KullaniciAdi != "").OrderBy(i => i.BaglanmaZamani).ToList();

    public event EventHandler<BagliIstemci>? IstemciBaglandi;
    public event EventHandler<BagliIstemci>? IstemciAyrildi;
    public event EventHandler<Mesaj>? MesajIletildi;
    public event EventHandler<string>? Gunluk;

    /// <summary>Sunucuyu başlatır. port = 0 verilirse işletim sistemi boş bir port seçer (testler için).</summary>
    public void Baslat(IPAddress adres, int port)
    {
        if (Calisiyor) throw new InvalidOperationException("Sunucu zaten çalışıyor.");
        if (port is < 0 or > 65535) throw new ArgumentOutOfRangeException(nameof(port), "Port 0-65535 arasında olmalı.");
        try
        {
            _dinleyici = new TcpListener(adres, port);
            _dinleyici.Start();
        }
        catch (SocketException ex)
        {
            _dinleyici = null;
            throw new ChatBaglantiException(ex.SocketErrorCode == SocketError.AddressAlreadyInUse
                ? $"{port} numaralı port kullanımda. Başka bir port seçin veya diğer sunucuyu kapatın."
                : $"Sunucu başlatılamadı: {ex.Message}", ex);
        }
        Adres = adres;
        Port = ((IPEndPoint)_dinleyici.LocalEndpoint).Port;
        _cts = new CancellationTokenSource();
        Calisiyor = true;
        _kabulGorevi = Task.Run(() => KabulDongusuAsync(_cts.Token));
        Gunluk?.Invoke(this, $"Sunucu başlatıldı: {Adres}:{Port}");
    }

    private async Task KabulDongusuAsync(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            TcpClient tcp;
            try { tcp = await _dinleyici!.AcceptTcpClientAsync(ct).ConfigureAwait(false); }
            catch (OperationCanceledException) { break; }
            catch (ObjectDisposedException) { break; }
            catch (SocketException ex) { Gunluk?.Invoke(this, "Kabul hatası: " + ex.Message); continue; }

            _ = Task.Run(() => IstemciyiYonetAsync(tcp, ct), ct);
        }
    }

    private async Task IstemciyiYonetAsync(TcpClient tcp, CancellationToken ct)
    {
        var istemci = new BagliIstemci(new MesajKanali(tcp));
        _istemciler[istemci.Id] = istemci;
        try
        {
            // 1) İlk mesaj Giris olmalı (5 sn içinde)
            using var girisZamanAsimi = CancellationTokenSource.CreateLinkedTokenSource(ct);
            girisZamanAsimi.CancelAfter(TimeSpan.FromSeconds(5));
            var giris = await istemci.Kanal.OkuAsync(girisZamanAsimi.Token).ConfigureAwait(false);
            if (giris is null || giris.Tur != MesajTuru.Giris)
            {
                await GuvenliGonder(istemci, new Mesaj { Tur = MesajTuru.GirisRed, Metin = "Önce kullanıcı adıyla giriş yapılmalı." });
                return;
            }
            var ad = giris.Gonderen?.Trim() ?? "";
            var hata = KullaniciAdiDogrulayici.Dogrula(ad);
            if (hata is null && _istemciler.Values.Any(i => i.KullaniciAdi.Equals(ad, StringComparison.OrdinalIgnoreCase)))
                hata = $"'{ad}' kullanıcı adı şu anda kullanımda.";
            if (hata is not null)
            {
                await GuvenliGonder(istemci, new Mesaj { Tur = MesajTuru.GirisRed, Metin = hata });
                Gunluk?.Invoke(this, $"Giriş reddedildi ({istemci.UzakAdres}): {hata}");
                return;
            }

            istemci.KullaniciAdi = ad;
            await GuvenliGonder(istemci, new Mesaj { Tur = MesajTuru.GirisOnay, Gonderen = "Sunucu", Metin = $"Hoş geldin {ad}!" });
            IstemciBaglandi?.Invoke(this, istemci);
            Gunluk?.Invoke(this, $"{ad} bağlandı ({istemci.UzakAdres})");
            await HerkeseGonderAsync(Mesaj.Sistem($"{ad} sohbete katıldı."));
            await KullaniciListesiniGonderAsync();

            // 2) Mesaj döngüsü
            while (!ct.IsCancellationRequested)
            {
                var m = await istemci.Kanal.OkuAsync(ct).ConfigureAwait(false);
                if (m is null || m.Tur == MesajTuru.Cikis) break;
                if (string.IsNullOrWhiteSpace(m.Metin)) continue;

                istemci.MesajSayisi++;
                var metin = m.Metin.Length > 2000 ? m.Metin[..2000] : m.Metin;
                if (!string.IsNullOrEmpty(m.Alici))
                {
                    var hedef = _istemciler.Values.FirstOrDefault(i => i.KullaniciAdi.Equals(m.Alici, StringComparison.OrdinalIgnoreCase));
                    if (hedef is null)
                    {
                        await GuvenliGonder(istemci, Mesaj.Sistem($"'{m.Alici}' çevrimiçi değil; özel mesaj iletilemedi."));
                        continue;
                    }
                    var ozel = new Mesaj { Tur = MesajTuru.Ozel, Gonderen = ad, Alici = hedef.KullaniciAdi, Metin = metin, Zaman = DateTime.Now };
                    await GuvenliGonder(hedef, ozel);
                    if (hedef != istemci) await GuvenliGonder(istemci, ozel); // gönderene de göster
                    Gecmis.Ekle(ozel);
                    MesajIletildi?.Invoke(this, ozel);
                }
                else
                {
                    var genel = new Mesaj { Tur = MesajTuru.Genel, Gonderen = ad, Metin = metin, Zaman = DateTime.Now };
                    await HerkeseGonderAsync(genel);
                }
            }
        }
        catch (OperationCanceledException) { /* sunucu durduruldu veya giriş zaman aşımı */ }
        catch (IOException) { /* istemci bağlantısı koptu */ }
        catch (ObjectDisposedException) { }
        catch (Exception ex) { Gunluk?.Invoke(this, $"İstemci hatası ({istemci.UzakAdres}): {ex.Message}"); }
        finally
        {
            _istemciler.TryRemove(istemci.Id, out _);
            istemci.Kanal.Dispose();
            if (istemci.KullaniciAdi != "")
            {
                IstemciAyrildi?.Invoke(this, istemci);
                Gunluk?.Invoke(this, $"{istemci.KullaniciAdi} ayrıldı.");
                if (Calisiyor)
                {
                    await HerkeseGonderAsync(Mesaj.Sistem($"{istemci.KullaniciAdi} sohbetten ayrıldı."));
                    await KullaniciListesiniGonderAsync();
                }
            }
        }
    }

    /// <summary>Tüm giriş yapmış istemcilere mesaj gönderir ve geçmişe ekler.</summary>
    public async Task HerkeseGonderAsync(Mesaj m)
    {
        if (m.Tur is MesajTuru.Genel or MesajTuru.Sistem)
        {
            Gecmis.Ekle(m);
            MesajIletildi?.Invoke(this, m);
        }
        foreach (var i in _istemciler.Values.Where(x => x.KullaniciAdi != ""))
            await GuvenliGonder(i, m);
    }

    /// <summary>Sunucu yöneticisinin duyurusu.</summary>
    public Task DuyuruGonderAsync(string metin) =>
        HerkeseGonderAsync(new Mesaj { Tur = MesajTuru.Genel, Gonderen = "Sunucu", Metin = metin, Zaman = DateTime.Now });

    private Task KullaniciListesiniGonderAsync() => HerkeseGonderAsync(new Mesaj
    {
        Tur = MesajTuru.KullaniciListesi,
        Gonderen = "Sunucu",
        Kullanicilar = Istemciler.Select(i => i.KullaniciAdi).ToList()
    });

    private static async Task GuvenliGonder(BagliIstemci i, Mesaj m)
    {
        try { await i.Kanal.GonderAsync(m).ConfigureAwait(false); }
        catch (Exception ex) when (ex is IOException or ObjectDisposedException or InvalidOperationException) { /* kopmuş istemci */ }
    }

    public async Task DurdurAsync()
    {
        if (!Calisiyor) return;
        Calisiyor = false;
        await HerkeseGonderAsync(Mesaj.Sistem("Sunucu kapatılıyor."));
        _cts?.Cancel();
        try { _dinleyici?.Stop(); } catch { }
        foreach (var i in _istemciler.Values) i.Kanal.Dispose();
        if (_kabulGorevi is not null) { try { await _kabulGorevi.ConfigureAwait(false); } catch { } }
        _cts?.Dispose();
        _cts = null;
        Gunluk?.Invoke(this, "Sunucu durduruldu.");
    }

    public async ValueTask DisposeAsync() => await DurdurAsync();
}
