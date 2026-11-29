using System.Net.Sockets;

namespace ChatApp.Core;

/// <summary>
/// TcpClient tabanlı sohbet istemcisi. Bağlanma, mesaj gönderme ve bağlantıyı kesme işlemlerini
/// async olarak yapar; gelen mesajları olaylarla bildirir. Hatalar ChatBaglantiException ile
/// anlaşılır bir metne dönüştürülür (uygulama çökmez).
/// </summary>
public sealed class ChatIstemci : IAsyncDisposable
{
    private MesajKanali? _kanal;
    private CancellationTokenSource? _cts;
    private Task? _dinlemeGorevi;
    private bool _kullaniciKesti;

    public bool Bagli { get; private set; }
    public string KullaniciAdi { get; private set; } = "";
    public IReadOnlyList<string> CevrimiciKullanicilar { get; private set; } = Array.Empty<string>();
    public MesajGecmisi Gecmis { get; } = new();

    public event EventHandler<Mesaj>? MesajAlindi;
    public event EventHandler<IReadOnlyList<string>>? KullanicilarGuncellendi;
    /// <summary>Bağlantı beklenmedik şekilde koptuğunda (sunucu kapandı vb.) tetiklenir.</summary>
    public event EventHandler<string>? BaglantiKesildi;

    public async Task BaglanAsync(string sunucu, int port, string kullaniciAdi, TimeSpan? zamanAsimi = null)
    {
        if (Bagli) throw new InvalidOperationException("Zaten bağlı.");
        var hata = KullaniciAdiDogrulayici.Dogrula(kullaniciAdi);
        if (hata is not null) throw new ChatBaglantiException(hata);
        if (string.IsNullOrWhiteSpace(sunucu)) throw new ChatBaglantiException("Sunucu adresi boş olamaz.");
        if (port is < 1 or > 65535) throw new ChatBaglantiException("Port 1-65535 arasında olmalı.");

        var tcp = new TcpClient();
        using var zaman = new CancellationTokenSource(zamanAsimi ?? TimeSpan.FromSeconds(5));
        try
        {
            await tcp.ConnectAsync(sunucu.Trim(), port, zaman.Token).ConfigureAwait(false);
        }
        catch (OperationCanceledException ex)
        {
            tcp.Dispose();
            throw new ChatBaglantiException($"{sunucu}:{port} adresine bağlanma zaman aşımına uğradı. Sunucunun çalıştığından emin olun.", ex);
        }
        catch (SocketException ex)
        {
            tcp.Dispose();
            throw new ChatBaglantiException(ex.SocketErrorCode switch
            {
                SocketError.ConnectionRefused => $"Bağlantı reddedildi: {sunucu}:{port} adresinde çalışan bir sunucu yok.",
                SocketError.HostNotFound or SocketError.NoData => $"'{sunucu}' adresi bulunamadı.",
                _ => $"Sunucuya bağlanılamadı ({ex.SocketErrorCode}): {ex.Message}"
            }, ex);
        }

        var kanal = new MesajKanali(tcp);
        try
        {
            await kanal.GonderAsync(new Mesaj { Tur = MesajTuru.Giris, Gonderen = kullaniciAdi.Trim() }).ConfigureAwait(false);
            using var yanitZaman = new CancellationTokenSource(zamanAsimi ?? TimeSpan.FromSeconds(5));
            var yanit = await kanal.OkuAsync(yanitZaman.Token).ConfigureAwait(false);
            if (yanit is null) throw new ChatBaglantiException("Sunucu bağlantıyı kapattı.");
            if (yanit.Tur == MesajTuru.GirisRed) throw new ChatBaglantiException("Giriş reddedildi: " + yanit.Metin);
            if (yanit.Tur != MesajTuru.GirisOnay) throw new ChatBaglantiException("Sunucudan beklenmeyen yanıt alındı.");
            Gecmis.Ekle(Mesaj.Sistem(yanit.Metin));
        }
        catch (Exception ex) when (ex is not ChatBaglantiException)
        {
            kanal.Dispose();
            throw new ChatBaglantiException("Giriş sırasında bağlantı hatası: " + ex.Message, ex);
        }
        catch
        {
            kanal.Dispose();
            throw;
        }

        _kanal = kanal;
        KullaniciAdi = kullaniciAdi.Trim();
        _kullaniciKesti = false;
        _cts = new CancellationTokenSource();
        Bagli = true;
        _dinlemeGorevi = Task.Run(() => DinleAsync(_cts.Token));
    }

    private async Task DinleAsync(CancellationToken ct)
    {
        string neden = "Sunucu bağlantıyı kapattı.";
        try
        {
            while (!ct.IsCancellationRequested)
            {
                var m = await _kanal!.OkuAsync(ct).ConfigureAwait(false);
                if (m is null) break;
                if (m.Tur == MesajTuru.KullaniciListesi)
                {
                    CevrimiciKullanicilar = m.Kullanicilar ?? new List<string>();
                    KullanicilarGuncellendi?.Invoke(this, CevrimiciKullanicilar);
                    continue;
                }
                Gecmis.Ekle(m);
                MesajAlindi?.Invoke(this, m);
            }
        }
        catch (OperationCanceledException) { }
        catch (IOException ex) { neden = "Bağlantı koptu: " + ex.Message; }
        catch (ObjectDisposedException) { }
        finally
        {
            bool beklenmedik = Bagli && !_kullaniciKesti;
            Bagli = false;
            _kanal?.Dispose();
            if (beklenmedik) BaglantiKesildi?.Invoke(this, neden);
        }
    }

    /// <summary>Genel mesaj (alici = null) veya özel mesaj gönderir.</summary>
    public async Task GonderAsync(string metin, string? alici = null)
    {
        if (!Bagli || _kanal is null) throw new ChatBaglantiException("Sunucuya bağlı değilsiniz.");
        if (string.IsNullOrWhiteSpace(metin)) return;
        try
        {
            await _kanal.GonderAsync(new Mesaj { Tur = alici is null ? MesajTuru.Genel : MesajTuru.Ozel, Gonderen = KullaniciAdi, Alici = alici, Metin = metin.Trim() })
                        .ConfigureAwait(false);
        }
        catch (Exception ex) when (ex is IOException or ObjectDisposedException or InvalidOperationException)
        {
            throw new ChatBaglantiException("Mesaj gönderilemedi, bağlantı kopmuş olabilir.", ex);
        }
    }

    public async Task BaglantiyiKesAsync()
    {
        if (!Bagli) return;
        _kullaniciKesti = true;
        try { if (_kanal is not null) await _kanal.GonderAsync(new Mesaj { Tur = MesajTuru.Cikis, Gonderen = KullaniciAdi }).ConfigureAwait(false); }
        catch { /* zaten kopmuş */ }
        _cts?.Cancel();
        _kanal?.Dispose();
        if (_dinlemeGorevi is not null) { try { await _dinlemeGorevi.ConfigureAwait(false); } catch { } }
        Bagli = false;
        CevrimiciKullanicilar = Array.Empty<string>();
    }

    public async ValueTask DisposeAsync() => await BaglantiyiKesAsync();
}
