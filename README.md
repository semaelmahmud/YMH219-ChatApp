# YMH219-ChatApp — İstemci-Sunucu Sohbet Uygulaması (TCP)

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi. **TcpListener** ve **TcpClient** sınıflarıyla geliştirilmiş, bir sunucu ve birden fazla istemcinin gerçek TCP bağlantısı üzerinden mesajlaştığı Windows Forms sohbet uygulaması. Tüm ağ işlemleri **async/await** ile yapılır; arayüz donmaz.

## Kullanılan Teknolojiler

| Teknoloji | Açıklama |
|---|---|
| C# / .NET 10 (`net10.0-windows`) | Dil ve çalışma zamanı |
| `System.Net.Sockets` (TcpListener, TcpClient, NetworkStream) | TCP sunucu/istemci |
| `StreamReader` / `StreamWriter` | Satır tabanlı mesaj okuma/yazma |
| `System.Text.Json` | Mesajların tek satırlık JSON olarak serileştirilmesi |
| async/await, `CancellationToken`, `SemaphoreSlim` | Eşzamanlı, donmayan ağ işlemleri |
| Windows Forms | Sunucu ve istemci arayüzleri (ListView, RichTextBox, ListBox) |

**NuGet paketi kullanılmamıştır.**

## Mimari ve Sınıf Tasarımı

```
YMH219-ChatApp/
├── src/ChatApp.Core/              # Ağ ve iş mantığı (arayüzden bağımsız, test edilebilir)
│   ├── Mesaj.cs                   # record: Tur, Gonderen, Alici, Metin, Zaman (+ JSON serileştirme)
│   ├── MesajKanali.cs             # TcpClient üzerinde StreamReader/StreamWriter ile satır tabanlı iletişim
│   ├── ChatSunucu.cs              # TcpListener: istemci kabulü, genel/özel mesaj iletimi, kullanıcı listesi, olaylar
│   ├── ChatIstemci.cs             # TcpClient: bağlan, gönder, bağlantıyı kes, gelen mesaj olayları
│   ├── BagliIstemci.cs            # Sunucudaki istemci bilgisi: kullanıcı adı, IP:port, bağlanma zamanı, mesaj sayısı
│   ├── KullaniciAdiDogrulayici.cs # Kullanıcı adı kuralları
│   ├── MesajGecmisi.cs            # Geçmişi .txt'ye kaydetme
│   └── ChatBaglantiException.cs   # Anlaşılır bağlantı hataları
├── src/ChatApp/                   # Windows Forms
│   ├── Forms/BaslangicForm.cs     # Sunucu / istemci penceresi açma (her biri ayrı process)
│   ├── Forms/SunucuForm.cs        # Sunucu arayüzü
│   └── Forms/IstemciForm.cs       # İstemci arayüzü
└── tests/ChatApp.Tests/           # 13 test — 10'u gerçek TCP bağlantısıyla (127.0.0.1)
```

**Protokol:** Her mesaj tek satırlık bir JSON nesnesidir (satır sonu ile ayrılır). Türler: `Giris`, `GirisOnay`, `GirisRed`, `Genel`, `Ozel`, `Sistem`, `KullaniciListesi`, `Cikis`. Bağlanan istemci ilk mesajda kullanıcı adını gönderir; sunucu adı doğrular (boş, çok uzun, ayrılmış veya kullanımdaysa reddeder).

## Kurulum ve Çalıştırma

1. **.NET 10 SDK** ve **Visual Studio 2022 (17.14+) / 2026** (".NET masaüstü geliştirme" iş yükü).
2. `git clone https://github.com/semaelmahmud/YMH219-ChatApp.git` → `YMH219-ChatApp.sln` dosyasını açın; başlangıç projesi **ChatApp** → **Ctrl+F5**.
3. Açılan başlangıç penceresinden:
   - **Sunucu Penceresi Aç** → port (varsayılan 5000) → **Sunucuyu Başlat**
   - **İstemci Penceresi Aç** (birden fazla kez) → sunucu `127.0.0.1`, port `5000`, kullanıcı adı → **Bağlan**
4. Komut satırından doğrudan: `ChatApp.exe --sunucu` veya `ChatApp.exe --istemci`
5. Farklı bilgisayarlar arasında denemek için sunucuda **"Yerel ağdan bağlantıya izin ver (0.0.0.0)"** seçilir; Windows Güvenlik Duvarı izin isteyebilir. İstemcide sunucunun IP adresi yazılır.
6. Testler: `dotnet run --project tests/ChatApp.Tests`

## Temel Özellikler

- ✅ Sunucu belirli bir portta istemci bağlantılarını dinler (TcpListener)
- ✅ İstemci, kullanıcı adı ile sunucuya bağlanır (TcpClient)
- ✅ Gönderilen ve alınan mesajlar **zaman bilgisiyle** gösterilir (renkli: kendi mesajın mavi, özel mesaj mor, sunucu turuncu, sistem gri)
- ✅ **Bağlan**, **Mesaj Gönder** (veya Enter) ve **Bağlantıyı Kes** işlemleri
- ✅ Bağlantı hataları (sunucu kapalı, adres bulunamadı, port kullanımda, aynı kullanıcı adı, bağlantının kopması) **uygulamayı kapatmadan** kullanıcıya bildirilir
- ✅ Sunucu, bağlı istemcilerin **kullanıcı adı, IP:port, bağlanma zamanı ve mesaj sayısını** listeler
- ✅ İki ayrı uygulama örneği (process) gerçek TCP üzerinden mesajlaşır
- ⭐ İsteğe bağlı: **birden fazla istemciyle ortak sohbet odası**, **özel mesaj**, katılma/ayrılma bildirimleri, çevrimiçi kullanıcı listesi, **sunucu duyurusu**, **mesaj geçmişini kaydetme**

## Ekran Görüntüleri

**Sunucu — bağlı istemciler (IP:port), günlük ve sohbet odası:**

![Sunucu](docs/screenshots/01-sunucu.png)

**İstemci (Mehmet) — özel mesaj için Ayse seçili:**

![İstemci Mehmet](docs/screenshots/02-istemci-mehmet.png)

**İstemci (Ayse) — genel, özel ve sunucu mesajları:**

![İstemci Ayse](docs/screenshots/03-istemci-ayse.png)

## Test Sonuçları

Bkz. [TEST_REPORT.md](TEST_REPORT.md) — 13/13 otomatik test geçti (gerçek TCP); ayrıca 1 sunucu + 2 istemci ayrı process olarak Windows üzerinde çalıştırılıp test edildi.

## Bilinen Sınırlamalar / Geliştirme Notları

- Bağlantı şifrelenmez (TLS yok); eğitim amaçlıdır, güvenilir yerel ağda kullanılmalıdır.
- Kullanıcı kimlik doğrulaması (parola) yoktur; yalnızca benzersiz kullanıcı adı kontrol edilir.
- Mesajlar en fazla 2000 karakterdir.

## Öğrenci Bilgileri

- **Ad Soyad:** Sema Elmahmud
- **Öğrenci No:** 250541618
- **E-posta:** 250541618@firat.edu.tr
- **Ders:** Nesne Tabanlı Programlama (YMH 219)

## Yapay Zekâ Kullanımı

Bu projenin geliştirilmesinde yapay zekâ asistanı **Claude (Anthropic)** kullanılmıştır. Kodun büyük bölümü, README ve test raporu Claude yardımıyla hazırlanmıştır. Proje tarafımdan Windows üzerinde Visual Studio ile derlenmiş, çalıştırılmış ve test edilmiştir; test sonuçları ve ekran görüntüleri bu çalıştırmalardan alınmıştır.
