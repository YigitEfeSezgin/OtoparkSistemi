#  Otopark Yönetim Sistemi (C#)

Bu proje, C# programlama dili kullanılarak geliştirilmiş, temel seviyede araç giriş-çıkış takibi ve otopark doluluk kontrolü yapan bir konsol uygulamasıdır.

## 📋 Proje Hakkında
Bu uygulama, bir otoparkın operasyonlarını dijital ortamda yönetmek için tasarlanmıştır. Küçük ölçekli işletmelerin veya eğitim amaçlı senaryoların araç kayıtlarını tutmasını sağlar.

## ✨ Temel Özellikler
* **Araç Girişi:** Plaka ve araç tipi bilgisiyle sisteme araç kaydetme.
* **Araç Çıkışı:** Kayıtlı araçları sistemden çıkarma ve park süresine göre ücret hesaplama.
* **Anlık Durum Listeleme:** Otoparkta halihazırda bulunan tüm araçları ve detaylarını görüntüleme.
* **Kapasite Yönetimi:** Otopark kapasitesi dolduğunda yeni araç girişini engelleme.
* **Dinamik Ücretlendirme:** Araç tipine göre farklı saatlik tarifeler.

## 🛠️ Kullanılan Teknolojiler
* **Dil:** C#
* **Platform:** .NET 6.0 Console Application
* **IDE:** Visual Studio / VS Code

## 🚀 Kurulum ve Çalıştırma

Projeyi yerel bilgisayarınızda denemek için şu adımları izleyin:

1.  **Depoyu (Repository) kopyalayın:**
    ```bash
    git clone [https://github.com/](https://github.com/)[KULLANICI_ADIN]/[PROJE_ADIN].git
    ```
2.  **Proje dizinine gidin:**
    ```bash
    cd [PROJE_ADIN]
    ```
3.  **Uygulamayı derleyin ve çalıştırın:**
    ```bash
    dotnet run
    ```

## 📂 Dosya Yapısı
```text
├── Program.cs          # Uygulamanın ana menüsü ve giriş noktası
├── Models/             # Araç ve Otopark sınıflarının bulunduğu klasör
├── Services/           # İş mantığı ve hesaplama kodları
└── README.md           # Proje dokümantasyonu
