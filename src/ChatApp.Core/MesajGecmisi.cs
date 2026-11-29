using System.Text;

namespace ChatApp.Core;

/// <summary>Sohbet geçmişini bellekte tutar ve istenirse .txt dosyasına kaydeder (isteğe bağlı geliştirme).</summary>
public class MesajGecmisi
{
    private readonly List<Mesaj> _mesajlar = new();
    private readonly object _kilit = new();

    public IReadOnlyList<Mesaj> Mesajlar { get { lock (_kilit) return _mesajlar.ToList(); } }

    public void Ekle(Mesaj m) { lock (_kilit) _mesajlar.Add(m); }
    public void Temizle() { lock (_kilit) _mesajlar.Clear(); }

    public void Kaydet(string dosyaYolu, string baslik)
    {
        var liste = Mesajlar;
        using var w = new StreamWriter(dosyaYolu, false, new UTF8Encoding(true));
        w.WriteLine($"# {baslik}");
        w.WriteLine($"# Kaydedilme: {DateTime.Now:yyyy-MM-dd HH:mm:ss}   Mesaj sayısı: {liste.Count}");
        foreach (var m in liste) w.WriteLine(m.Goruntule());
    }
}
