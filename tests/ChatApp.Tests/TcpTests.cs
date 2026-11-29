using System.Net;
using ChatApp.Core;

namespace ChatApp.Tests;

public static class TcpTests
{
    private static ChatSunucu SunucuBaslat()
    {
        var s = new ChatSunucu();
        s.Baslat(IPAddress.Loopback, 0); // işletim sistemi boş bir port seçer
        return s;
    }

    [Test]
    public static async Task Sunucu_BaslarVeIstemciKullaniciAdiylaBaglanir()
    {
        await using var s = SunucuBaslat();
        Assert.True(s.Calisiyor && s.Port > 0);
        await using var a = new ChatIstemci();
        var t = new MesajToplayici(a);
        await a.BaglanAsync("127.0.0.1", s.Port, "ayse");
        Assert.True(a.Bagli);
        await Bekle.KosulAsync(() => s.Istemciler.Count == 1, "sunucu istemciyi listelemeli");
        var bilgi = s.Istemciler[0];
        Assert.Equal("ayse", bilgi.KullaniciAdi);
        Assert.True(bilgi.UzakAdres.StartsWith("127.0.0.1:"), "Sunucu istemcinin IP:port bilgisini tutmalı: " + bilgi.UzakAdres);
        await Bekle.KosulAsync(() => t.SonListe.Contains("ayse"), "kullanıcı listesi istemciye gelmeli");
    }

    [Test]
    public static async Task GenelMesaj_DigerIstemciyeZamanBilgisiyleUlasir()
    {
        await using var s = SunucuBaslat();
        await using var a = new ChatIstemci();
        await using var b = new ChatIstemci();
        var tb = new MesajToplayici(b);
        var ta = new MesajToplayici(a);
        await a.BaglanAsync("127.0.0.1", s.Port, "ali");
        await b.BaglanAsync("127.0.0.1", s.Port, "veli");
        await Bekle.KosulAsync(() => s.Istemciler.Count == 2, "iki istemci");

        var once = DateTime.Now.AddSeconds(-1);
        await a.GonderAsync("Merhaba Veli! Türkçe: ğüşıöç");
        await Bekle.KosulAsync(() => tb.Var(m => m.Tur == MesajTuru.Genel && m.Gonderen == "ali"), "veli mesajı almalı");
        var m = tb.Mesajlar.First(x => x.Tur == MesajTuru.Genel);
        Assert.Equal("Merhaba Veli! Türkçe: ğüşıöç", m.Metin);
        Assert.True(m.Zaman >= once && m.Zaman <= DateTime.Now.AddSeconds(1), "Mesaj zaman bilgisi taşımalı");
        Assert.True(m.Goruntule().StartsWith($"[{m.Zaman:HH:mm:ss}] ali:"), m.Goruntule());
        await Bekle.KosulAsync(() => ta.Var(x => x.Tur == MesajTuru.Genel && x.Gonderen == "ali"), "gönderen kendi mesajını da görmeli");
        await Bekle.KosulAsync(() => s.Istemciler.First(i => i.KullaniciAdi == "ali").MesajSayisi == 1, "sunucu mesaj sayısını tutmalı");
    }

    [Test]
    public static async Task OzelMesaj_YalnizcaAliciyaUlasir()
    {
        await using var s = SunucuBaslat();
        await using var a = new ChatIstemci();
        await using var b = new ChatIstemci();
        await using var c = new ChatIstemci();
        var tb = new MesajToplayici(b);
        var tc = new MesajToplayici(c);
        await a.BaglanAsync("127.0.0.1", s.Port, "a");
        await b.BaglanAsync("127.0.0.1", s.Port, "b");
        await c.BaglanAsync("127.0.0.1", s.Port, "c");
        await a.GonderAsync("gizli", alici: "b");
        await a.GonderAsync("herkese");
        await Bekle.KosulAsync(() => tc.Var(m => m.Metin == "herkese"), "c genel mesajı almalı");
        await Bekle.KosulAsync(() => tb.Var(m => m.Tur == MesajTuru.Ozel && m.Metin == "gizli"), "b özel mesajı almalı");
        Assert.True(!tc.Var(m => m.Metin == "gizli"), "c özel mesajı GÖRMEMELİ");
    }

    [Test]
    public static async Task AyniKullaniciAdi_Reddedilir()
    {
        await using var s = SunucuBaslat();
        await using var a = new ChatIstemci();
        await a.BaglanAsync("127.0.0.1", s.Port, "zeynep");
        await using var b = new ChatIstemci();
        var ex = Assert.Throws<ChatBaglantiException>(() => b.BaglanAsync("127.0.0.1", s.Port, "ZEYNEP").GetAwaiter().GetResult());
        Assert.True(ex.Message.Contains("kullanımda"), ex.Message);
        Assert.True(!b.Bagli);
    }

    [Test]
    public static async Task GecersizKullaniciAdi_BaglanmadanReddedilir()
    {
        await using var s = SunucuBaslat();
        await using var a = new ChatIstemci();
        Assert.Throws<ChatBaglantiException>(() => a.BaglanAsync("127.0.0.1", s.Port, "   ").GetAwaiter().GetResult());
        Assert.Throws<ChatBaglantiException>(() => a.BaglanAsync("127.0.0.1", s.Port, new string('x', 25)).GetAwaiter().GetResult());
        Assert.Throws<ChatBaglantiException>(() => a.BaglanAsync("127.0.0.1", s.Port, "Sunucu").GetAwaiter().GetResult());
    }

    [Test]
    public static async Task BaglantiyiKes_SunucuListedenCikarirVeDigerlerineBildirir()
    {
        await using var s = SunucuBaslat();
        await using var a = new ChatIstemci();
        var b = new ChatIstemci();
        var ta = new MesajToplayici(a);
        await a.BaglanAsync("127.0.0.1", s.Port, "kalan");
        await b.BaglanAsync("127.0.0.1", s.Port, "giden");
        await Bekle.KosulAsync(() => s.Istemciler.Count == 2, "iki istemci");
        await b.BaglantiyiKesAsync();
        Assert.True(!b.Bagli);
        await Bekle.KosulAsync(() => s.Istemciler.Count == 1, "sunucu ayrılan istemciyi silmeli");
        await Bekle.KosulAsync(() => ta.Var(m => m.Tur == MesajTuru.Sistem && m.Metin.Contains("giden sohbetten ayrıldı")), "ayrılma bildirimi");
        await Bekle.KosulAsync(() => ta.SonListe.Count == 1 && ta.SonListe[0] == "kalan", "kullanıcı listesi güncellenmeli");
        Assert.True(ta.KopmaNedeni is null, "Kalan istemcinin bağlantısı kopmamalı");
    }

    [Test]
    public static async Task SunucuDurunca_IstemciCokmedenBilgilendirilir()
    {
        var s = SunucuBaslat();
        await using var a = new ChatIstemci();
        var ta = new MesajToplayici(a);
        await a.BaglanAsync("127.0.0.1", s.Port, "x");
        await s.DurdurAsync();
        await Bekle.KosulAsync(() => ta.KopmaNedeni is not null, "BaglantiKesildi olayı");
        Assert.True(!a.Bagli);
        var ex = Assert.Throws<ChatBaglantiException>(() => a.GonderAsync("merhaba").GetAwaiter().GetResult());
        Assert.True(ex.Message.Contains("bağlı değilsiniz"), ex.Message);
    }

    [Test]
    public static async Task KapaliPorta_Baglanma_AnlasilirHataVerir()
    {
        // Önce bir port alıp sunucuyu kapatarak kesinlikle boş bir port elde ederiz
        var s = SunucuBaslat();
        int port = s.Port;
        await s.DurdurAsync();
        await using var a = new ChatIstemci();
        var ex = Assert.Throws<ChatBaglantiException>(() => a.BaglanAsync("127.0.0.1", port, "deneme", TimeSpan.FromSeconds(3)).GetAwaiter().GetResult());
        Assert.True(ex.Message.Contains("reddedildi") || ex.Message.Contains("zaman aşımı"), ex.Message);
    }

    [Test]
    public static async Task KullanimdakiPort_SunucuHatasiAnlasilir()
    {
        await using var s1 = SunucuBaslat();
        var s2 = new ChatSunucu();
        var ex = Assert.Throws<ChatBaglantiException>(() => s2.Baslat(IPAddress.Loopback, s1.Port));
        Assert.True(ex.Message.Contains("kullanımda"), ex.Message);
        Assert.True(!s2.Calisiyor);
    }

    [Test]
    public static async Task SunucuDuyurusu_TumIstemcilereUlasir()
    {
        await using var s = SunucuBaslat();
        await using var a = new ChatIstemci();
        var ta = new MesajToplayici(a);
        await a.BaglanAsync("127.0.0.1", s.Port, "dinleyici");
        await s.DuyuruGonderAsync("Ders 10 dakika sonra başlıyor");
        await Bekle.KosulAsync(() => ta.Var(m => m.Gonderen == "Sunucu" && m.Metin.StartsWith("Ders")), "duyuru");
    }
}
