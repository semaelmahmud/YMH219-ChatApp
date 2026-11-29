using System.Net.Sockets;
using System.Text;

namespace ChatApp.Core;

/// <summary>
/// Bir TcpClient üzerinde satır tabanlı mesaj alışverişi: StreamReader / StreamWriter + NetworkStream.
/// Yazma işlemleri SemaphoreSlim ile sıraya alınır (aynı anda iki görev yazarsa veri karışmaz).
/// </summary>
public sealed class MesajKanali : IDisposable
{
    private readonly TcpClient _tcp;
    private readonly StreamReader _okuyucu;
    private readonly StreamWriter _yazici;
    private readonly SemaphoreSlim _yazmaKilidi = new(1, 1);
    private bool _kapatildi;

    public MesajKanali(TcpClient tcp)
    {
        _tcp = tcp ?? throw new ArgumentNullException(nameof(tcp));
        _tcp.NoDelay = true;
        NetworkStream akis = _tcp.GetStream();
        var utf8 = new UTF8Encoding(false);
        _okuyucu = new StreamReader(akis, utf8);
        _yazici = new StreamWriter(akis, utf8) { AutoFlush = true, NewLine = "\n" };
    }

    public string UzakAdres => _tcp.Client?.RemoteEndPoint?.ToString() ?? "?";

    public async Task GonderAsync(Mesaj m, CancellationToken ct = default)
    {
        await _yazmaKilidi.WaitAsync(ct).ConfigureAwait(false);
        try { await _yazici.WriteLineAsync(m.Serilestir().AsMemory(), ct).ConfigureAwait(false); }
        finally { _yazmaKilidi.Release(); }
    }

    /// <summary>Bir sonraki geçerli mesajı okur. Bağlantı kapandıysa null döner.</summary>
    public async Task<Mesaj?> OkuAsync(CancellationToken ct = default)
    {
        while (true)
        {
            var satir = await _okuyucu.ReadLineAsync(ct).ConfigureAwait(false);
            if (satir is null) return null;          // karşı taraf bağlantıyı kapattı
            var m = Mesaj.Coz(satir);
            if (m is not null) return m;             // bozuk satırları atla
        }
    }

    public void Dispose()
    {
        if (_kapatildi) return;
        _kapatildi = true;
        try { _tcp.Close(); } catch { /* zaten kapalı */ }
        _yazmaKilidi.Dispose();
    }
}
