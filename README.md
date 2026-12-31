# Fersha

**Türkçe** | [English](README.en.md)

Restoranın masalarını, siparişlerini ve kasasını tek programda toplayan Windows uygulaması.

[![Fersha tanıtım videosu](docs/tanitim.gif)](docs/fersha-tanitim.mp4)

Tam videoyu izlemek için görsele tıkla: [fersha-tanitim.mp4](docs/fersha-tanitim.mp4) (52 saniye).

## Proje hakkında

Fersha benim ilk projem. Mustafa Rüştü Ferliarslan ve İsmail Furkan Çağrı Şahin ile üç kişi, birlikte geliştirdik; hepimiz her yere el attık.

Amaç, bir restoranda masa, sipariş, rezervasyon, kasa ve rapor işlerini ayrı ayrı değil tek programdan takip edebilmekti.

## Neler var?

- **Masalar:** Hangi masanın boş, dolu, rezerve ya da temizlikte olduğu renklerden görülür; dolu masanın hesabı kartın üstündedir.
- **Sipariş ve kasa:** Masaya ürün eklenir, ödeme nakit, kart ya da QR ile alınır, para üstü hesaplanır.
- **Rezervasyonlar:** Aynı masaya çakışan saatte ikinci rezervasyon alınmaz.
- **Web sayfası:** Müşteri menüyü görür, boş masalardan birini ayırtır ve telefon numarasıyla rezervasyonunu sorgular.
- **Raporlar:** Günlük satış, en çok satanlar, garson performansı ve kategori satışı.
- **Yönetim:** Çalışanlar, kullanıcılar, masalar, kategoriler ve stoklar. Raporlar ve yönetim yalnızca yönetici ve müdüre açıktır.

## Ekran görüntüleri

Görüntülerdeki kişi, sipariş ve tutarlar örnektir. Masaüstü görüntüleri program Linux üzerinde Wine ile çalıştırılarak alındığı için yazı tipi ve simgeler Windows'takinden biraz farklı görünebilir.

| | |
| --- | --- |
| **Masalar**<br>![Masalar](docs/ekran/masalar.webp) | **Sipariş**<br>![Sipariş](docs/ekran/siparis.webp) |
| **Kasa**<br>![Kasa](docs/ekran/kasa.webp) | **Rezervasyonlar**<br>![Rezervasyonlar](docs/ekran/rezervasyonlar.webp) |
| **Raporlar**<br>![Raporlar](docs/ekran/raporlar.webp) | **Web rezervasyonu**<br>![Web rezervasyonu](docs/ekran/web-rezervasyon.webp) |

<details>
<summary>Diğer ekranlar</summary>

| | |
| --- | --- |
| **Menü yönetimi**<br>![Menü yönetimi](docs/ekran/menu.webp) | **Stoklar**<br>![Stoklar](docs/ekran/stoklar.webp) |
| **En çok satanlar**<br>![En çok satanlar](docs/ekran/cok-satanlar.webp) | **Giriş**<br>![Giriş](docs/ekran/giris.webp) |
| **Web menüsü**<br>![Web menüsü](docs/ekran/web-menu.webp) | **Rezervasyon sorgulama**<br>![Rezervasyon sorgulama](docs/ekran/web-sorgu.webp) |

<img src="docs/ekran/web-mobil-menu.webp" width="280" alt="Telefonda menü"> <img src="docs/ekran/web-mobil.webp" width="280" alt="Telefonda rezervasyon">

</details>

## Kullanılan teknolojiler

C#, .NET 8, Windows Forms (ReaLTaiizor), ASP.NET Core Minimal API, SQL Server, HTML, CSS, JavaScript ve Bootstrap.

## Kurulum

Windows, .NET 8 SDK ve SQL Server (Express yeterlidir) gerekir.

```bash
git clone https://github.com/aliugur1/Fersha.git
cd Fersha
```

1. [`FERSHA.sql`](FERSHA.sql) dosyasını SQL Server Management Studio'da aç ve çalıştır. `FERSHA` veritabanını örnek verilerle kurar. Aynı adda bir veritabanı varsa hiçbir şeye dokunmadan durur; yeniden kurmak için önce eskisini yedekleyip sil.
2. Varsayılan sunucu `.\SQLEXPRESS`. Farklı bir sunucu kullanıyorsan `FERSHA_DB` ortam değişkenine bağlantı cümlesini yaz.
3. Programı ve web sayfasını ayrı terminallerde başlat:

```bash
dotnet run --project FershaOtomasyon/FershaOtomasyon
dotnet run --project RestoranWebAPI/RestoranWebAPI
```

Web sayfası `http://localhost:5052/menu.html` adresinde açılır.

### Örnek girişler

| Kullanıcı | Şifre | Rol |
| --- | --- | --- |
| `admin` | `admin123` | Admin |
| `mudur` | `mudur123` | Müdür |
| `kasiyer1` | `kasa123` | Kasiyer |
| `garson1` | `garson123` | Garson |

Bu şifreler yalnızca denemek içindir; gerçek kullanımda değiştir.

## Proje yapısı

| Yol | İçerik |
| --- | --- |
| `FershaOtomasyon/` | Masaüstü uygulaması |
| `RestoranWebAPI/` | Web API ile menü ve rezervasyon sayfaları |
| `FERSHA.sql` | Veritabanı şeması, yordamlar ve örnek veriler |
| `docs/` | Tanıtım videosu ve ekran görüntüleri |
