# YMH219-ChatApp — Test Raporu

**Ortam:** Windows 11 (NT 10.0.26300), Visual Studio 2026 Insiders, .NET SDK 11.0.100-rc.3, çalışma zamanı .NET 10.0.14
**Tarih:** 26–28.11.2026

## 1. Derleme
✅ Çözümü Derle: 3 başarılı, 0 başarısız (ilk derlemede hatasız; düzeltmelerden sonra yeniden derlendi).

## 2. Otomatik Testler — 13/13 GEÇTİ (gerçek TCP, 127.0.0.1)

Testler gerçek bir `ChatSunucu` başlatır (işletim sisteminin seçtiği boş portta) ve gerçek `ChatIstemci` nesneleriyle bağlanır.

```
[GEÇTİ]  MesajTests.Serilestir_TekSatirVeGeriDonusum
[GEÇTİ]  MesajTests.BozukSatir_NullDoner
[GEÇTİ]  MesajTests.Gecmis_DosyayaKaydedilir
[GEÇTİ]  TcpTests.Sunucu_BaslarVeIstemciKullaniciAdiylaBaglanir
[GEÇTİ]  TcpTests.GenelMesaj_DigerIstemciyeZamanBilgisiyleUlasir
[GEÇTİ]  TcpTests.OzelMesaj_YalnizcaAliciyaUlasir
[GEÇTİ]  TcpTests.AyniKullaniciAdi_Reddedilir
[GEÇTİ]  TcpTests.GecersizKullaniciAdi_BaglanmadanReddedilir
[GEÇTİ]  TcpTests.BaglantiyiKes_SunucuListedenCikarirVeDigerlerineBildirir
[GEÇTİ]  TcpTests.SunucuDurunca_IstemciCokmedenBilgilendirilir
[GEÇTİ]  TcpTests.KapaliPorta_Baglanma_AnlasilirHataVerir
[GEÇTİ]  TcpTests.KullanimdakiPort_SunucuHatasiAnlasilir
[GEÇTİ]  TcpTests.SunucuDuyurusu_TumIstemcilereUlasir
Toplam: 13, Geçen: 13, Kalan: 0
```

## 3. Arayüz Testleri — 1 sunucu + 2 istemci, üç ayrı process (Windows)

| # | Senaryo | Sonuç |
|---|---|---|
| 1 | Sunucu port 5000'de başlatıldı → "ÇALIŞIYOR — 127.0.0.1:5000" | ✅ |
| 2 | İstemci "Ayse" bağlandı → sunucu listesinde `Ayse 127.0.0.1:53065`, günlükte "Ayse bağlandı" | ✅ |
| 3 | İkinci istemci "Mehmet" bağlandı → iki istemcide de çevrimiçi listesi (2) | ✅ |
| 4 | Mehmet genel mesaj (Türkçe karakterli) → Ayse ve sunucu odasında `[ss:dd:sn] Mehmet: …` | ✅ |
| 5 | Mehmet → Ayse **özel mesaj** → yalnızca iki tarafta mor "(özel) Mehmet → Ayse" | ✅ |
| 6 | Ayse yanıtı, sunucuda mesaj sayaçları (Ayse 1, Mehmet 2) | ✅ |
| 7 | Sunucu duyurusu → tüm istemcilerde turuncu "Sunucu: …" | ✅ |
| 8 | Ayse **Bağlantıyı Kes** → sunucu listesi 1, "Ayse ayrıldı", Mehmet'te "Ayse sohbetten ayrıldı" ve liste güncel | ✅ |
| 9 | Sunucu **Durdur** (Mehmet bağlıyken) → Mehmet'te "Bağlantı kesildi: Sunucu bağlantıyı kapattı." uyarısı, uygulama açık kalır | ✅ |
| 10 | Sunucu kapalıyken **Bağlan** → "Bağlantı reddedildi: 127.0.0.1:5000 adresinde çalışan bir sunucu yok." (çökme yok) | ✅ |
| 11 | **Geçmişi Kaydet** → .txt dosyası zaman damgalı tüm mesajları içeriyor (UTF-8) | ✅ |
| 12 | İstemci pencereleri kapatılınca sunucu "… ayrıldı" kaydı tutar | ✅ |

## 4. Bulunan ve Düzeltilen Hatalar

1. **Başlangıç penceresi küçük/bozuk görünüyordu** (kodla oluşturulan formda ölçekleme ayarı eksikti) → otomatik boyutlanan FlowLayoutPanel ile yeniden yazıldı ✅
2. **Sunucudaki istemci listesinin sütunları %150 DPI'da dar kalıyordu** → sütunlar başlık/içerik genişliğine göre otomatik boyutlandırılıyor ✅

## 5. Notlar

- Farklı bilgisayarlar arası (LAN) bağlantı test edilmedi; tek makinede 127.0.0.1 ile test edildi. LAN için "0.0.0.0" seçeneği ve güvenlik duvarı izni gerekir.
