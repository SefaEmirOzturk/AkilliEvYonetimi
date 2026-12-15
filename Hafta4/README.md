# Akıllı Ev Cihaz Yönetim Simülatörü (v1.0)

## Projenin Amacı
Bu proje, bir evdeki akıllı cihazların (lamba, klima, güvenlik sistemi) konsol üzerinden yönetilmesini, cihazlara özel ayarların yapılmasını, yapılan işlemlerin kullanıcıya bildirilmesini, hazır otomasyon senaryolarının çalıştırılmasını ve işlem geçmişinin kalıcı olarak dosyada saklanmasını simüle etmek amacıyla C# ve Nesne Yönelimli Programlama (OOP) prensipleriyle geliştirilmiştir.

## Temel Özellikler
* **Cihaz Yönetimi:** Yeni cihaz ekleme (mükerrer kimlik kontrolü ile), kayıtlı cihazları listeleme, cihaz açma ve kapatma.
* **Cihaza Özel Ayarlar:** Açık durumdaki lambanın parlaklığını (%1–100) ve klimanın hedef sıcaklığını (16–30 °C) ayarlama; cihaz kapatılıp açıldığında mevcut ayarı, geçersiz girişlerde ise son geçerli ayarı koruma.
* **Bildirim Sistemi:** Başarılı cihaz ekleme, açma, kapatma, ayarlama ve senaryo çalıştırma işlemlerinden sonra `IBildirimServisi` üzerinden konsola bildirim gönderme.
* **Otomasyon Senaryoları:** `ISenaryo` arayüzü üzerinden tek komutla birden fazla cihazı yöneten **Evden Çıkış Senaryosu** (lambalar ve klimalar kapanır, güvenlik sistemi açılır) ve **Gece Senaryosu** (lambalar kapanır, klimalar 22 °C'ye ayarlanır, güvenlik sistemi açılır).
* **Kalıcı İşlem Geçmişi:** `DosyaKayitServisi` ile yapılan tüm önemli işlemleri zaman damgasıyla `islem_gecmisi.txt` dosyasına ekleme ve menüden geçmişi görüntüleme.
* **Hata Yönetimi:** Olmayan kimlik, kapalı veya ayarlanamayan cihaz, geçersiz aralık/menü/senaryo seçimi ve sayı yerine metin girilmesi gibi durumlarda program çökmeden kullanıcıyı bilgilendirerek çalışmaya devam eder.

## Kullanılan OOP Kavramları
* **Kapsülleme (Encapsulation):** `AcikMi`, `Parlaklik` ve `HedefSicaklik` özellikleri `private set` ile korunarak yalnızca doğrulama yapan metotlar aracılığıyla güncellenir.
* **Soyutlama (Abstraction):** Ortak cihaz yapısını tanımlayan `abstract class Cihaz` ile `IAyarlanabilir`, `IBildirimServisi` ve `ISenaryo` arayüzleri kullanılmıştır.
* **Kalıtım (Inheritance):** `Lamba`, `Klima` ve `GuvenlikSistemi` sınıfları `Cihaz` temel sınıfından türetilmiştir.
* **Çok Biçimlilik (Polymorphism):** `BilgileriGoster()` metodu her cihaz türünde `override` edilerek farklı çıktı üretir; senaryolar ise `ISenaryo` referansı üzerinden tek biçimde çalıştırılır.

## Kullanılan SOLID Prensipleri
* **Single Responsibility (Tek Sorumluluk):** `Program` menüyü, `CihazYoneticisi` cihaz operasyonlarını, cihaz sınıfları yalnızca kendi durumlarını, `KonsolBildirimServisi` bildirimleri, `DosyaKayitServisi` ise dosya okuma/yazma işlemlerini üstlenir.
* **Open/Closed (Açık/Kapalı):** Yeni bir cihaz türü, yeni bir bildirim kanalı (SMS, e-posta vb.) veya yeni bir otomasyon senaryosu eklendiğinde mevcut yönetici sınıflarında değişiklik yapılmadan sistem genişletilebilir.
* **Liskov Substitution (Liskov Yerine Geçme):** Alt cihaz sınıfları `Cihaz` yerine, tüm senaryo sınıfları `ISenaryo` yerine ve bildirim sınıfları `IBildirimServisi` yerine sorunsuzca kullanılabilir.
* **Interface Segregation (Arayüz Ayrımı):** Ayarlanabilir olmayan `GuvenlikSistemi`, `IAyarlanabilir` arayüzünü uygulamaya zorlanmamıştır.
* **Dependency Inversion (Bağımlılıkların Tersine Çevrilmesi):** `CihazYoneticisi`, somut `KonsolBildirimServisi` sınıfına değil `IBildirimServisi` arayüzüne bağımlıdır ve bağımlılıklar constructor üzerinden dışarıdan enjekte edilir.

## Programın Çalıştırılması
1. Bilgisayarınızda **.NET SDK** kurulu olduğundan emin olun.
2. Projeyi bilgisayarınıza klonlayın:
   ```bash
   git clone [https://github.com/SefaEmirOzturk/AkilliEvYonetimi.git](https://github.com/SefaEmirOzturk/AkilliEvYonetimi.git)
   cd AkilliEvYonetimi
