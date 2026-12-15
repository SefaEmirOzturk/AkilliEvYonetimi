using System;
using System.Collections.Generic;

namespace AkilliEvYonetimi
{
    // 7. Lamba ve klima için ortak ayarlanabilir arayüzü
    public interface IAyarlanabilir
    {
        bool Ayarla(int yeniDeger);
    }

    // 2. Ortak özellikleri barındıran soyut (abstract) Cihaz sınıfı
    public abstract class Cihaz
    {
        public int Kimlik { get; set; }
        public string Ad { get; set; }
        public bool AcikMi { get; private set; }

        // 4. Yeni oluşturulan bütün cihazlar kapalı başlar
        protected Cihaz(int kimlik, string ad)
        {
            Kimlik = kimlik;
            Ad = ad;
            AcikMi = false;
        }

        public void Ac()
        {
            AcikMi = true;
        }

        public void Kapat()
        {
            AcikMi = false;
        }

        // 11. Her alt sınıf kendi bilgilerini ekrana yazdırır
        public abstract void BilgileriGoster();
    }

    // 3 & 5. Lamba sınıfı
    public class Lamba : Cihaz, IAyarlanabilir
    {
        public int Parlaklik { get; private set; }

        public Lamba(int kimlik, string ad) : base(kimlik, ad)
        {
            Parlaklik = 50; // Başlangıç değeri %50
        }

        public bool Ayarla(int yeniDeger)
        {
            // Yalnızca 1-100 arasındaki değerler kabul edilir
            if (yeniDeger < 1 || yeniDeger > 100)
            {
                return false;
            }

            Parlaklik = yeniDeger;
            return true;
        }

        public override void BilgileriGoster()
        {
            string durum = AcikMi ? "Açık" : "Kapalı";
            Console.WriteLine($"Kimlik: {Kimlik} | Ad: {Ad} | Tür: Lamba | Durum: {durum} | Parlaklık: %{Parlaklik}");
        }
    }

    // 3 & 6. Klima sınıfı
    public class Klima : Cihaz, IAyarlanabilir
    {
        public int HedefSicaklik { get; private set; }

        public Klima(int kimlik, string ad) : base(kimlik, ad)
        {
            HedefSicaklik = 24; // Başlangıç değeri 24 °C
        }

        public bool Ayarla(int yeniDeger)
        {
            // Yalnızca 16-30 °C arasındaki değerler kabul edilir
            if (yeniDeger < 16 || yeniDeger > 30)
            {
                return false;
            }

            HedefSicaklik = yeniDeger;
            return true;
        }

        public override void BilgileriGoster()
        {
            string durum = AcikMi ? "Açık" : "Kapalı";
            Console.WriteLine($"Kimlik: {Kimlik} | Ad: {Ad} | Tür: Klima | Durum: {durum} | Hedef Sıcaklık: {HedefSicaklik} °C");
        }
    }

    // 3 & 7. Güvenlik sistemi sınıfı (IAyarlanabilir kullanmaz)
    public class GuvenlikSistemi : Cihaz
    {
        public GuvenlikSistemi(int kimlik, string ad) : base(kimlik, ad)
        {
        }

        public override void BilgileriGoster()
        {
            string durum = AcikMi ? "Açık" : "Kapalı";
            Console.WriteLine($"Kimlik: {Kimlik} | Ad: {Ad} | Tür: Güvenlik Sistemi | Durum: {durum}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Başlangıç cihazları
            List<Cihaz> cihazlar = new List<Cihaz>
            {
                new Lamba(1, "Salon Lambası"),
                new Klima(2, "Oturma Odası Kliması"),
                new GuvenlikSistemi(3, "Giriş Kapısı Alarmı")
            };

            while (true)
            {
                Console.WriteLine("\n--- Evdeki Cihazları Yönetme Sistemi ---");
                Console.WriteLine("1. Cihazları Listele");
                Console.WriteLine("2. Yeni Cihaz Ekle");
                Console.WriteLine("3. Cihaz Aç");
                Console.WriteLine("4. Cihaz Kapat");
                Console.WriteLine("5. Cihaz Ayarla");
                Console.WriteLine("0. Çıkış");
                Console.Write("Seçiminiz: ");

                string secim = Console.ReadLine();

                if (secim == "0")
                {
                    Console.WriteLine("Programdan çıkılıyor...");
                    break;
                }

                switch (secim)
                {
                    case "1":
                        Console.WriteLine("\n--- Kayıtlı Cihazlar ---");
                        if (cihazlar.Count == 0)
                        {
                            Console.WriteLine("Sistemde kayıtlı cihaz bulunmamaktadır.");
                        }
                        else
                        {
                            foreach (Cihaz cihaz in cihazlar)
                            {
                                cihaz.BilgileriGoster();
                            }
                        }
                        break;

                    case "2":
                        Console.Write("Yeni Cihaz Kimliği (Sayı): ");
                        if (!int.TryParse(Console.ReadLine(), out int yeniKimlik))
                        {
                            Console.WriteLine("Hata: Geçerli bir sayısal kimlik giriniz.");
                            break;
                        }

                        if (CihazBul(cihazlar, yeniKimlik) != null)
                        {
                            Console.WriteLine("Hata: Bu kimliğe sahip bir cihaz zaten mevcut!");
                            break;
                        }

                        Console.Write("Cihaz Adı: ");
                        string yeniAd = Console.ReadLine();

                        Console.Write("Cihaz Türü Seçiniz (1: Lamba, 2: Klima, 3: Güvenlik Sistemi): ");
                        string turSecimi = Console.ReadLine();

                        Cihaz yeniCihaz = null;
                        switch (turSecimi)
                        {
                            case "1":
                                yeniCihaz = new Lamba(yeniKimlik, yeniAd);
                                break;
                            case "2":
                                yeniCihaz = new Klima(yeniKimlik, yeniAd);
                                break;
                            case "3":
                                yeniCihaz = new GuvenlikSistemi(yeniKimlik, yeniAd);
                                break;
                            default:
                                Console.WriteLine("Hata: Geçersiz cihaz türü seçimi!");
                                break;
                        }

                        if (yeniCihaz != null)
                        {
                            cihazlar.Add(yeniCihaz);
                            Console.WriteLine("Cihaz başarıyla eklendi.");
                        }
                        break;

                    case "3":
                        Console.Write("Açmak istediğiniz cihazın kimliğini giriniz: ");
                        if (!int.TryParse(Console.ReadLine(), out int acilacakKimlik))
                        {
                            Console.WriteLine("Hata: Geçerli bir sayı giriniz.");
                            break;
                        }

                        Cihaz acilacakCihaz = CihazBul(cihazlar, acilacakKimlik);
                        if (acilacakCihaz == null)
                        {
                            Console.WriteLine("Hata: Belirtilen kimliğe sahip bir cihaz bulunamadı!");
                        }
                        else
                        {
                            acilacakCihaz.Ac();
                            Console.WriteLine($"{acilacakCihaz.Ad} açıldı.");
                        }
                        break;

                    case "4":
                        Console.Write("Kapatmak istediğiniz cihazın kimliğini giriniz: ");
                        if (!int.TryParse(Console.ReadLine(), out int kapatilacakKimlik))
                        {
                            Console.WriteLine("Hata: Geçerli bir sayı giriniz.");
                            break;
                        }

                        Cihaz kapatilacakCihaz = CihazBul(cihazlar, kapatilacakKimlik);
                        if (kapatilacakCihaz == null)
                        {
                            Console.WriteLine("Hata: Belirtilen kimliğe sahip bir cihaz bulunamadı!");
                        }
                        else
                        {
                            kapatilacakCihaz.Kapat();
                            Console.WriteLine($"{kapatilacakCihaz.Ad} kapatıldı.");
                        }
                        break;

                    // 8, 9 & 10. Cihaz Ayarla seçeneği
                    case "5":
                        Console.Write("Ayarlamak istediğiniz cihazın kimliğini giriniz: ");
                        if (!int.TryParse(Console.ReadLine(), out int ayarlanacakKimlik))
                        {
                            Console.WriteLine("Hata: Geçerli bir sayı giriniz.");
                            break;
                        }

                        Cihaz secilenCihaz = CihazBul(cihazlar, ayarlanacakKimlik);
                        if (secilenCihaz == null)
                        {
                            Console.WriteLine("Hata: Belirtilen kimliğe sahip bir cihaz bulunamadı!");
                            break;
                        }

                        if (!(secilenCihaz is IAyarlanabilir ayarlanabilirCihaz))
                        {
                            Console.WriteLine("Bilgi: Bu cihaz ayarlanabilir değildir.");
                            break;
                        }

                        if (!secilenCihaz.AcikMi)
                        {
                            Console.WriteLine("Hata: Kapalı bir cihaz ayarlanamaz. Lütfen önce cihazı açınız.");
                            break;
                        }

                        if (secilenCihaz is Lamba)
                        {
                            Console.Write("Yeni parlaklık değerini giriniz (1-100): ");
                        }
                        else if (secilenCihaz is Klima)
                        {
                            Console.Write("Yeni hedef sıcaklık değerini giriniz (16-30 °C): ");
                        }

                        if (!int.TryParse(Console.ReadLine(), out int yeniDeger))
                        {
                            Console.WriteLine("Hata: Geçersiz sayısal değer! Mevcut ayar korundu.");
                            break;
                        }

                        if (ayarlanabilirCihaz.Ayarla(yeniDeger))
                        {
                            Console.WriteLine("Cihaz ayarı başarıyla güncellendi.");
                        }
                        else
                        {
                            Console.WriteLine("Hata: Girilen değer izin verilen aralık dışında! Mevcut ayar korundu.");
                        }
                        break;

                    default:
                        Console.WriteLine("Geçersiz seçim! Lütfen menüdeki numaralardan birini girin.");
                        break;
                }
            }
        }

        static Cihaz CihazBul(List<Cihaz> cihazlar, int kimlik)
        {
            foreach (Cihaz cihaz in cihazlar)
            {
                if (cihaz.Kimlik == kimlik)
                {
                    return cihaz;
                }
            }
            return null;
        }
    }
}
