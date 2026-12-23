# HRYS - Hastane Randevu Yönetim Sistemi

C# Windows Forms ve SQL Server ile geliştirilmiş masaüstü hastane randevu yönetim uygulaması. Veritabanı, Gazi Üniversitesi Yönetim Bilişim Sistemleri bölümündeki Veri Tabanı Yönetimi dersinde, arayüz ise Görsel Programlama dersinde hazırlandı.

## Özellikler

- Rol bazlı giriş ve kullanıcı kaydı (doktor, hasta)
- Hasta ekleme, güncelleme, silme ve fotoğraf yükleme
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

1. SQL Server'da `HRYS` adlı veritabanını oluştur. Tablo yapısı `HRYSModel.edmx` dosyasındadır.
2. `App.config` içindeki `data source` değerini kendi SQL Server adınla değiştir.
3. `gorselprogramlama_sinav.sln` dosyasını Visual Studio'da aç, NuGet paketlerini geri yükle ve çalıştır.

## Not

Ders projesidir, gerçek hasta verisiyle kullanılmak üzere tasarlanmamıştır.
