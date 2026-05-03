# Mini Kurs Takip Uygulaması

Bu proje, eğitim kurumları ve kurs merkezleri için hazırlanmış WinForms tabanlı mini kurs takip uygulamasıdır.

## Güncel Durum

Uygulama artık varsayılan olarak **SQL Server veritabanı ile çalışır**. JSON veri dosyası aktif veri kaynağı değildir; sadece eski alternatif repository dosyası olarak projede bırakılmıştır.

Varsayılan bağlantı:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=EgitimKursTakip;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=True"
  }
}
```

Bağlantı ayarı `appsettings.json` dosyasındadır. SQL Server Express kullanıyorsan örnek olarak şöyle değiştirebilirsin:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.\\SQLEXPRESS;Database=EgitimKursTakip;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=True"
  }
}
```

Uygulama ilk açılışta:

- `EgitimKursTakip` veritabanını oluşturur.
- Gerekli tabloları oluşturur.
- Veritabanı boşsa örnek öğrenci, kurs, ders, devam ve başarı kayıtlarını ekler.

## Modüller

- Öğrenci / kursiyer yönetimi
- Kurs / etkinlik yönetimi
- Gerçek ders takvimi ekranı
- Kursa bağlı ders paneli ve ders listesi
- Devam takibi
- Başarı / puanlama takibi
- Katılım, başarı, devamsızlık ve kurs performans raporları
- CSV dışa aktarma
- SQL Server tabanlı veri saklama

## Ders Takvimi / Ders Paneli

Yeni sekmede şu işlemler yapılabilir:

- Takvim üzerinde ders olan günleri görme
- Seçili güne ait dersleri listeleme
- Kursa göre tüm dersleri listeleme
- Ders ekleme
- Ders düzenleme
- Ders silme
- Seçili ders için doğrudan yoklama ekranını açma

Ders alanları:

- Kurs
- Tarih
- Başlangıç saati
- Bitiş saati
- Konu
- Sınıf / salon
- Açıklama

## Proje Yapısı

`DAL` klasörü:

- `IKursTakipRepository.cs`
- `SqlServerKursTakipRepository.cs`
- `JsonKursTakipRepository.cs`

`BLL` klasörü:

- `KursTakipService.cs`

`Configuration` klasörü:

- `AppSettings.cs`

`Database` klasörü:

- `EgitimKursTakip.sql`

## SQL Server Scripti

`Database/EgitimKursTakip.sql` dosyası manuel kurulum için bırakılmıştır. Uygulama normalde tabloları kendi oluşturur, ancak öğretmene/teslim dosyasına göstermek için script ayrıca mevcuttur.

Script şunları içerir:

- Tablolar
- İlişkiler
- Ders takvimi alanları
- View'lar
- Ders ekleme/güncelleme prosedürü
- Ders silme prosedürü
- Raporlama için temel indeksler

> Not: SQL Server bağlantısı için projeye `Microsoft.Data.SqlClient` paket referansı eklenmiştir.
