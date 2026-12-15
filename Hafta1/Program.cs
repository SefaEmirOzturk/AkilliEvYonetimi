using System;
using System.Collections.Generic;

namespace AkilliEvYonetimi
{
    // 1. Cihaz türlerini temsil eden enum
    public enum CihazTuru
    {
        Lamba,
        Klima,
        GuvenlikSistemi
    }

    // 2. Cihaz sınıfı
    public class Cihaz
    {
        // 3. Cihaz özellikleri
        public int Kimlik { get; set; }
        public string Ad { get; set; }
        public CihazTuru Tur { get; set; }
        public bool AcikMi { get; private set; }

        // 4. Constructor: Bilgiler dışarıdan alınır, cihaz başlangıçta kapalıdır
        public Cihaz(int kimlik, string ad, CihazTuru tur)
        {
            Kimlik = kimlik;
            Ad = ad;
            Tur = tur;
            AcikMi = false;
        }

        // 5. Cihazı açma ve kapatma metotları
        public void Ac()
        {
            AcikMi = true;
        }

        public void Kapat()
        {
            AcikMi = false;
        }

        // 6. Cihaz bilgilerini ekrana yazdıran metot
        public void BilgileriGoster()
        {
            string durum = AcikMi ? "Açık" : "Kapalı";
            Console.WriteLine($"Kimlik: {Kimlik} | Ad: {Ad} | Tür: {Tur} | Durum: {durum}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // 7. Cihazların saklandığı liste ve başlangıç cihazları
            List<Cihaz> cihazlar = new List<Cihaz>
            {
                new Cihaz(1, "Salon Lambası", CihazTuru.Lamba),
                new Cihaz(2, "Oturma Odası Kliması", CihazTuru.Klima),
                new Cihaz(3, "Giriş Kapısı Alarmı", CihazTuru.GuvenlikSistemi)
            };

            // 8. Kullanıcı menüsü
            while (true)
            {
                Console.WriteLine("\n--- Evdeki Cihazları Yönetme Sistemi ---");
                Console.WriteLine("1. Cihazları Listele");
                Console.WriteLine("2. Yeni Cihaz Ekle");
                Console.WriteLine("3. Cihaz Aç");
                Console.WriteLine("4. Cihaz Kapat");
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

                        // 9. Aynı kimliğe sahip iki cihazın eklenmesini engelleme
                        bool kimlikMevcut = false;
                        foreach (Cihaz c in cihazlar)
                        {
                            if (c.Kimlik == yeniKimlik)
                            {
                                kimlikMevcut = true;
                                break;
                            }
                        }

                        if (kimlikMevcut)
                        {
                            Console.WriteLine("Hata: Bu kimliğe sahip bir cihaz zaten mevcut!");
                            break;
                        }

                        Console.Write("Cihaz Adı: ");
                        string yeniAd = Console.ReadLine();

                        Console.WriteLine("Cihaz Türü Seçiniz (0: Lamba, 1: Klima, 2: GuvenlikSistemi): ");
                        if (!int.TryParse(Console.ReadLine(), out int turSecimi) || !Enum.IsDefined(typeof(CihazTuru), turSecimi))
                        {
                            Console.WriteLine("Hata: Geçersiz cihaz türü seçimi!");
                            break;
                        }

                        CihazTuru secilenTur = (CihazTuru)turSecimi;
                        cihazlar.Add(new Cihaz(yeniKimlik, yeniAd, secilenTur));
                        Console.WriteLine("Cihaz başarıyla eklendi.");
                        break;

                    case "3":
                        Console.Write("Açmak istediğiniz cihazın kimliğini giriniz: ");
                        if (!int.TryParse(Console.ReadLine(), out int acilacakKimlik))
                        {
                            Console.WriteLine("Hata: Geçerli bir sayı giriniz.");
                            break;
                        }

                        Cihaz acilacakCihaz = CihazBul(cihazlar, acilacakKimlik);
                        // 10. Olmayan cihaz kontrolü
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
                        // 10. Olmayan cihaz kontrolü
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

                    default:
                        Console.WriteLine("Geçersiz seçim! Lütfen menüdeki numaralardan birini girin.");
                        break;
                }
            }
        }

        // Kimliğe göre cihazı listede arayan yardımcı metot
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
