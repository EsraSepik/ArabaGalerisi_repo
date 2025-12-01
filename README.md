# 🚗 Araba Galerisi Yönetim Sistemi

Bu proje, **ASP.NET Core MVC (.NET 8)** kullanılarak geliştirilmiş modern bir web uygulamasıdır. Proje, araçların listelenmesi, eklenmesi, güncellenmesi ve silinmesi (CRUD) işlemlerini gerçekleştirir.

## 🛠 Kullanılan Teknolojiler ve Mimari

* **Platform:** .NET 8.0
* **Framework:** ASP.NET Core MVC
* **Veritabanı:** SQLite (Entity Framework Core ile Code-First yaklaşımı)
* **Tasarım Deseni:** Repository Design Pattern (Interface & Dependency Injection)
* **IDE:** Visual Studio Code

## 🚀 Öne Çıkan Özellikler

* **Repository Pattern:** Veri erişim katmanı (Data Access Layer) ile İş mantığı (Business Logic) birbirinden `Interface` yapısı kullanılarak ayrılmıştır (Loose Coupling).
* **CRUD İşlemleri:** Araç ekleme, okuma, güncelleme ve silme fonksiyonları.
* **Validasyonlar:** Data Annotations kullanılarak sunucu taraflı veri doğrulama (Örn: Motor hacmi aralığı, Zorunlu alanlar).
* **Veritabanı:** SQLite kullanılarak kalıcı veri saklama.

## 📦 Kurulum

Projeyi bilgisayarınızda çalıştırmak için:

1.  Repoyu klonlayın.
2.  Terminalde proje klasörüne gidin.
3.  Gerekli paketleri yükleyin: `dotnet restore`
4.  Veritabanını oluşturun: `dotnet ef database update`
5.  Projeyi ayağa kaldırın: `dotnet run`
