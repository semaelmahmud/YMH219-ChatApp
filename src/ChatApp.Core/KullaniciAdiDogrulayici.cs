namespace ChatApp.Core;

public static class KullaniciAdiDogrulayici
{
    public const int MaksimumUzunluk = 20;

    /// <summary>Geçerliyse null, değilse hata açıklaması döner.</summary>
    public static string? Dogrula(string? ad)
    {
        if (string.IsNullOrWhiteSpace(ad)) return "Kullanıcı adı boş olamaz.";
        ad = ad.Trim();
        if (ad.Length > MaksimumUzunluk) return $"Kullanıcı adı en fazla {MaksimumUzunluk} karakter olabilir.";
        if (ad.Equals("Sunucu", StringComparison.OrdinalIgnoreCase)) return "'Sunucu' adı ayrılmıştır.";
        if (ad.Any(c => char.IsControl(c) || c == ',')) return "Kullanıcı adında kontrol karakteri veya virgül olamaz.";
        return null;
    }
}
