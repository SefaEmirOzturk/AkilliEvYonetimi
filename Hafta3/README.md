# Akıllı Ev Cihaz Yönetim Simülatörü — 3. Hafta (Bildirim Sistemi)

## Projenin 3. Hafta Özeti
Bu aşamada cihaz yönetimi sorumluluğu `Program` sınıfından alınarak `CihazYoneticisi` sınıfına taşınmış ve başarılı cihaz işlemleri sonrasında kullanıcıyı bilgilendiren gevşek bağlı bir bildirim sistemi (`IBildirimServisi` ve `KonsolBildirimServisi`) eklenmiştir.

## Mimari Yapı
```text
Program (Menü)
   └── CihazYoneticisi (Cihaz listesi ve işlemler)
          ├── Cihaz (abstract)
          │     ├── Lamba : Cihaz, IAyarlanabilir
          │     ├── Klima : Cihaz, IAyarlanabilir
          │     └── GuvenlikSistemi : Cihaz
          └── IBildirimServisi (interface)
                └── KonsolBildirimServisi
```

## Değerlendirme Soruları

### 1. CihazYoneticisi neden oluşturuldu?
`Program` sınıfının yalnızca kullanıcı menüsünü ve girdi/çıktı akışını yönetmesi, cihaz listesi ile cihazlar üzerindeki tüm iş mantığının (ekleme, bulma, listeleme, açma, kapatma ve ayarlama) tek bir merkezde toplanması için oluşturuldu. Bu sayede kullanıcı arayüzü ile iş mantığı birbirinden ayrıldı.

### 2. CihazYoneticisi neden doğrudan KonsolBildirimServisi'ne bağlı değildir?
`CihazYoneticisi` somut `KonsolBildirimServisi` sınıfına doğrudan bağlı olsaydı, ileride SMS, e-posta veya mobil bildirim gibi farklı bir bildirim yöntemi eklendiğinde `CihazYoneticisi` sınıfının kaynak kodunun değiştirilmesi gerekirdi. Bunun yerine `IBildirimServisi` arayüzüne bağlı kalarak gevşek bağlılık (loose coupling) sağlandı ve yeni bildirim yöntemlerinin mevcut yönetici kodunu bozmadan sisteme eklenebilmesi mümkün kılındı.

### 3. Bildirim servisi neden constructor üzerinden verilmektedir?
Bağımlılık Enjeksiyonu (Constructor Injection) uygulamak için bildirim servisi dışarıdan alınmaktadır. Böylece `CihazYoneticisi` hangi bildirim sınıfının kullanılacağını kendi içinde `new` ile oluşturmak zorunda kalmaz; servis kolayca değiştirilebilir ve sınıf bağımsız olarak test edilebilir hale gelir.

### 4. Kullanılan SOLID prensipleri nelerdir? Kullanım amaçları nedir?
* **Single Responsibility Principle (Tek Sorumluluk Prensibi):** Her sınıf tek bir görev üstlenir. `Program` yalnızca menüyü, `CihazYoneticisi` cihaz işlemlerini, `Lamba`/`Klima`/`GuvenlikSistemi` sınıfları yalnızca kendi durumlarını, `KonsolBildirimServisi` ise yalnızca bildirim göndermeyi yönetir.
* **Open/Closed Principle (Açık/Kapalı Prensibi):** Sistem genişletmeye açık, değişikliğe kapalıdır. Yeni bir `IBildirimServisi` uygulaması (ör. `SmsBildirimServisi`) veya yeni bir cihaz türü eklendiğinde `CihazYoneticisi` sınıfında değişiklik yapılmaz.
* **Liskov Substitution Principle (Liskov Yerine Geçme Prensibi):** `Lamba`, `Klima` ve `GuvenlikSistemi` nesneleri üst sınıf olan `Cihaz` yerine; `IBildirimServisi` arayüzünü uygulayan herhangi bir servis sınıfı da diğerinin yerine sorunsuzca kullanılabilir.
* **Interface Segregation Principle (Arayüz Ayrımı Prensibi):** Sınıflar kullanmadıkları metotları içeren arayüzlere zorlanmaz. Ayarlanabilir olmayan `GuvenlikSistemi` sınıfı `IAyarlanabilir` arayüzünü uygulamaz; bu arayüz yalnızca `Lamba` ve `Klima` tarafından uygulanır.
* **Dependency Inversion Principle (Bağımlılıkların Tersine Çevrilmesi Prensibi):** Üst seviye `CihazYoneticisi` sınıfı, alt seviye somut `KonsolBildirimServisi` sınıfına değil `IBildirimServisi` soyutlamasına bağımlıdır.

## Çalıştırma
```bash
git clone [https://github.com/SefaEmirOzturk/AkilliEvYonetimi.git](https://github.com/SefaEmirOzturk/AkilliEvYonetimi.git)
cd AkilliEvYonetimi/Hafta3
dotnet run
```
