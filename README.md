# HRYS - Hastane Randevu Yönetim Sistemi

C# Windows Forms ve SQL Server ile geliştirilmiş masaüstü hastane randevu yönetim uygulaması. Veritabanı, Gazi Üniversitesi Yönetim Bilişim Sistemleri bölümündeki Veri Tabanı Yönetimi dersinde, arayüz ise Görsel Programlama dersinde hazırlandı.

## Özellikler

- Rol bazlı giriş (sekreter, doktor, hasta)
- Hasta ekleme, güncelleme, silme ve fotoğraf yükleme
- Sekreterin tüm hastaları, doktorun kendi hastalarını, hastanın ise yalnızca kendi kaydını görebilmesi
- TC, ad, kan grubu ve doğum tarihi aralığına göre arama
- Hastane ve polikliniğe göre doktor filtreleyerek randevu oluşturma
- Doktorun yalnızca kendi randevularında tanı ve tedavi kaydı girebilmesi
- Hasta listesini Excel'e, hasta raporlarını PDF'e aktarma

## Teknolojiler

- C#, .NET Framework 4.7.2, Windows Forms
- SQL Server, Entity Framework 6 (Database First)
- ClosedXML (Excel), iText (PDF)

## Veritabanı

Tablolar: `hastalar`, `doktorlar`, `hastaneler`, `poliklinikler`, `randevular`, `muayenekayit`, `receteler`, `kan_grupları`, `kullanicilar`, `roller`

## Çalıştırma

Gerekenler: Windows, Visual Studio (.NET masaüstü geliştirme), SQL Server Express ve SQL Server Management Studio.

1. `veritabani/HRYS.sql` dosyasını Management Studio'da aç ve çalıştır. `HRYS` veritabanını, tabloları ve örnek verileri oluşturur.
2. SQL Server adın `.\SQLEXPRESS` değilse `HRYS/App.config` içindeki `data source` değerini kendi sunucu adınla değiştir.
3. `HRYS.sln` dosyasını Visual Studio'da aç, NuGet paketlerini geri yükle ve çalıştır.

Örnek kullanıcılar (parola: `demo123`):

| Rol | Kullanıcı adı |
| --- | --- |
| Sekreter | `sekreter` |
| Doktor | `doktor` |
| Hasta | `hasta` |

## Not

Ders projesidir, gerçek hasta verisiyle kullanılmak üzere tasarlanmamıştır.
