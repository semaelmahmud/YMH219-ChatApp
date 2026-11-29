using ChatApp.Core;

namespace ChatApp.Tests;

public static class MesajTests
{
    [Test]
    public static void Serilestir_TekSatirVeGeriDonusum()
    {
        var m = new Mesaj { Tur = MesajTuru.Ozel, Gonderen = "a", Alici = "b", Metin = "satır1\nsatır2 \"tırnak\" ğ", Zaman = new DateTime(2026, 11, 26, 22, 0, 0) };
        var s = m.Serilestir();
        Assert.True(!s.Contains('\n'), "Serileştirilmiş mesaj tek satır olmalı");
        var g = Mesaj.Coz(s)!;
        Assert.Equal(m.Tur, g.Tur);
        Assert.Equal(m.Metin, g.Metin);
        Assert.Equal(m.Alici, g.Alici);
        Assert.Equal(m.Zaman, g.Zaman);
    }

    [Test]
    public static void BozukSatir_NullDoner()
    {
        Assert.Equal(null, Mesaj.Coz("{bozuk"));
        Assert.Equal(null, Mesaj.Coz(""));
    }

    [Test]
    public static void Gecmis_DosyayaKaydedilir()
    {
        var g = new MesajGecmisi();
        g.Ekle(new Mesaj { Tur = MesajTuru.Genel, Gonderen = "ali", Metin = "selam", Zaman = new DateTime(2026, 1, 1, 10, 0, 5) });
        g.Ekle(Mesaj.Sistem("veli katıldı"));
        var yol = Path.Combine(Path.GetTempPath(), "ymh219-chat-" + Guid.NewGuid() + ".txt");
        g.Kaydet(yol, "Test");
        var satirlar = File.ReadAllLines(yol);
        Assert.True(satirlar.Any(s => s == "[10:00:05] ali: selam"), string.Join("|", satirlar));
        Assert.True(satirlar.Any(s => s.Contains("*** veli katıldı")));
    }
}
