using System.Text.Json;
using System.Text.Json.Serialization;

namespace ChatApp.Core;

/// <summary>Protokoldeki mesaj türleri.</summary>
public enum MesajTuru
{
    Giris,            // istemci → sunucu: kullanıcı adı ile bağlanma isteği
    GirisOnay,        // sunucu → istemci: giriş kabul edildi
    GirisRed,         // sunucu → istemci: giriş reddedildi (Metin = neden)
    Genel,            // herkese giden sohbet mesajı
    Ozel,             // özel mesaj (Alici dolu)
    Sistem,           // sunucu bildirimi (katıldı / ayrıldı ...)
    KullaniciListesi, // sunucu → istemci: çevrimiçi kullanıcılar (Kullanicilar)
    Cikis             // istemci → sunucu: bağlantıyı kesiyorum
}

/// <summary>
/// Ağ üzerinden gönderilen mesaj. Her mesaj tek satırlık JSON olarak (satır sonu ile ayrılarak) iletilir.
/// </summary>
public sealed record Mesaj
{
    public MesajTuru Tur { get; init; }
    public string Gonderen { get; init; } = "";
    public string? Alici { get; init; }
    public string Metin { get; init; } = "";
    public DateTime Zaman { get; init; } = DateTime.Now;
    public List<string>? Kullanicilar { get; init; }

    private static readonly JsonSerializerOptions Secenekler = new()
    {
        Converters = { new JsonStringEnumConverter() },
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    /// <summary>Tek satır JSON (JSON içinde satır sonları \n olarak kaçışlanır).</summary>
    public string Serilestir() => JsonSerializer.Serialize(this, Secenekler);

    /// <summary>Geçersiz satırda null döner (bozuk veri bağlantıyı çökertmez).</summary>
    public static Mesaj? Coz(string? satir)
    {
        if (string.IsNullOrWhiteSpace(satir)) return null;
        try { return JsonSerializer.Deserialize<Mesaj>(satir, Secenekler); }
        catch (JsonException) { return null; }
    }

    /// <summary>Arayüzde ve geçmiş dosyasında kullanılan okunabilir biçim.</summary>
    public string Goruntule() => Tur switch
    {
        MesajTuru.Genel => $"[{Zaman:HH:mm:ss}] {Gonderen}: {Metin}",
        MesajTuru.Ozel => $"[{Zaman:HH:mm:ss}] (özel) {Gonderen} → {Alici}: {Metin}",
        MesajTuru.Sistem => $"[{Zaman:HH:mm:ss}] *** {Metin}",
        _ => $"[{Zaman:HH:mm:ss}] {Tur}: {Metin}"
    };

    public static Mesaj Sistem(string metin) => new() { Tur = MesajTuru.Sistem, Gonderen = "Sunucu", Metin = metin };
}
