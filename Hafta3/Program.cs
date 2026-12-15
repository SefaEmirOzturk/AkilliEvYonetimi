using System;
using System.Collections.Generic;

namespace AkilliEvYonetimi
{
    // 2. Bildirim gönderme davranışını temsil eden interface
    public interface IBildirimServisi
    {
        void BildirimGonder(string mesaj);
    }

    // 3. Bildirimleri konsola yazdıran sınıf
    public class KonsolBildirimServisi : IBildirimServisi
    {
        public void BildirimGonder(string mesaj)
        {
            Console.WriteLine($"[BİLDİRİM] {mesaj}");
        }
    }

    public interface IAyarlanabilir
    {
        bool Ayarla(int yeniDeger);
    }

    // 8. Cihaz sınıfları bildirim gönderme işlemiyle ilgilenmez
    public abstract class Cihaz
    {
        public int Kimlik { get; set; }
        public string Ad { get; set; }
        public bool AcikMi { get; private set; }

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

        public abstract void BilgileriGoster();
    }

    public class Lamba : Cihaz, IAyarlanabilir
    {
        public int Parlaklik { get; private set; }

        public Lamba(int kimlik, string ad) : base(kimlik, ad)
        {
            Parlaklik = 50;
        }

        public bool Ayarla(int yeniDeger)
        {
            if (yeniDeger < 1 || yeniDeger > 100)
                return false;

            Parlaklik = yeniDeger;
            return true;
        }

        public override void BilgileriGoster()
        {
            string durum = AcikMi ? "Açık" : "Kapalı";
            Console.WriteLine($"Kimlik: {Kimlik} | Ad: {Ad} | Tür: Lamba | Durum: {durum} | Parlaklık: %{Parlaklik}");
        }
    }

    public class Klima : Cihaz, IAyarlanabilir
    {
        public int HedefSicaklik { get; private set; }

        public Klima(int kimlik, string ad) : base(kimlik, ad)
        {
            HedefSicaklik = 24;
        }

        public bool Ayarla(int yeniDeger)
        {
            if (yeniDeger < 16 || yeniDeger > 30)
                return false;

            HedefSicaklik = yeniDeger;
            return true;
        }

        public override void BilgileriGoster()
        {
            string durum = AcikMi ? "Açık" : "Kapalı";
            Console.WriteLine($"Kimlik: {Kimlik} | Ad: {Ad} | Tür: Klima | Durum: {durum} | Hedef Sıcaklık: {HedefSicaklik} °C");
        }
    }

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

    // 4 & 5. Cihaz listesini ve işlemlerini yöneten sınıf
    public class CihazYoneticisi
    {
        private readonly List<Cihaz> _cihazlar;
        private readonly IBildirimServisi _bildirimServisi;

        // 6 & 10. Bildirim servisi constructor üzerinden dışarıdan verilir (Dependency Injection)
        public CihazYoneticisi(IBildirimServisi bildirimServisi)
        {
            _bildirimServisi = bildirimServisi;
            _cihazlar = new List<Cihaz>
            {
                new Lamba(1, "Salon Lambası"),
                new Klima(2, "Salon Kliması"),
                new GuvenlikSistemi(3, "Güvenlik Sistemi")
            };
        }

        public Cihaz CihazBul(int kimlik)
        {
            foreach (Cihaz cihaz in _cihazlar)
            {
                if (cihaz.Kimlik == kimlik)
                    return cihaz;
            }
            return null;
        }

        public void CihazlariListele()
        {
            Console.WriteLine("\n--- Kayıtlı Cihazlar ---");
            if (_cihazlar.Count == 0)
            {
                Console.WriteLine("Sistemde kayıtlı cihaz bulunmamaktadır.");
                return;
            }

            foreach (Cihaz cihaz in _cihazlar)
            {
                cihaz.BilgileriGoster();
            }
        }

        public void CihazEkle(Cihaz yeniCihaz)
        {
            if (CihazBul(yeniCihaz.Kimlik) != null)
            {
                Console.WriteLine("Hata: Bu kimliğe sahip bir cihaz zaten mevcut!");
                return;
            }

            _cihazlar.Add(yeniCihaz);
            // 7. Başarılı işlem sonrası bildirim
            _bildirimServisi.BildirimGonder($"{yeniCihaz.Ad} sisteme eklendi.");
        }

        public void CihazAc(int kimlik)
        {
            Cihaz cihaz = CihazBul(kimlik);
            if (cihaz == null)
            {
                Console.WriteLine("Hata: Belirtilen kimliğe sahip bir cihaz bulunamadı!");
                return;
            }

            cihaz.Ac();
            _bildirimServisi.BildirimGonder($"{cihaz.Ad} açıldı.");
        }

        public void CihazKapat(int kimlik)
        {
            Cihaz cihaz = CihazBul(kimlik);
            if (cihaz == null)
            {
                Console.WriteLine("Hata: Belirtilen kimliğe sahip bir cihaz bulunamadı!");
                return;
            }

            cihaz.Kapat();
            _bildirimServisi.BildirimGonder($"{cihaz.Ad} kapatıldı.");
        }

        public void CihazAyarla(int kimlik, int yeniDeger)
        {
            Cihaz cihaz = CihazBul(kimlik);
            if (cihaz == null)
            {
                Console.WriteLine("Hata: Belirtilen kimliğe sahip bir cihaz bulunamadı!");
                return;
            }

            if (!(cihaz is IAyarlanabilir ayarlanabilirCihaz))
            {
                Console.WriteLine("Bilgi: Bu cihaz ayarlanabilir değildir.");
                return;
            }

            if (!cihaz.AcikMi)
            {
                Console.WriteLine("Hata: Kapalı bir cihaz ayarlanamaz. Lütfen önce cihazı açınız.");
                return;
            }

            if (ayarlanabilirCihaz.Ayarla(yeniDeger))
            {
                if (cihaz is Lamba)
                    _bildirimServisi.BildirimGonder($"{cihaz.Ad} parlaklığı %{yeniDeger} olarak ayarlandı.");
                else if (cihaz is Klima)
                    _bildirimServisi.BildirimGonder($"{cihaz.Ad} {yeniDeger} dereceye ayarlandı.");
                else
                    _bildirimServisi.BildirimGonder($"{cihaz.Ad} {yeniDeger} değerine ayarlandı.");
            }
            else
            {
                Console.WriteLine("Hata: Girilen değer izin verilen aralık dışında! Mevcut ayar korundu.");
            }
        }
    }

    // Program sınıfı artık yalnızca menüyü yönetir
    class Program
    {
        static void Main(string[] args)
        {
            IBildirimServisi bildirimServisi = new KonsolBildirimServisi();
            CihazYoneticisi yonetici = new CihazYoneticisi(bildirimServisi);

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
                        yonetici.CihazlariListele();
                        break;

                    case "2":
                        Console.Write("Yeni Cihaz Kimliği (Sayı): ");
                        if (!int.TryParse(Console.ReadLine(), out int yeniKimlik))
                        {
                            Console.WriteLine("Hata: Geçerli bir sayısal kimlik giriniz.");
                            break;
                        }

                        if (yonetici.CihazBul(yeniKimlik) != null)
                        {
                            Console.WriteLine("Hata: Bu kimliğe sahip bir cihaz zaten mevcut!");
                            break;
                        }

                        Console.Write("Cihaz Adı: ");
                        string yeniAd = Console.ReadLine();

                        Console.Write("Cihaz Türü Seçiniz (1: Lamba, 2: Klima, 3: Güvenlik Sistemi): ");
                        string turSecimi = Console.ReadLine();

                        Cihaz yeniCihaz = turSecimi switch
                        {
                            "1" => new Lamba(yeniKimlik, yeniAd),
                            "2" => new Klima(yeniKimlik, yeniAd),
                            "3" => new GuvenlikSistemi(yeniKimlik, yeniAd),
                            _ => null
                        };

                        if (yeniCihaz == null)
                        {
                            Console.WriteLine("Hata: Geçersiz cihaz türü seçimi!");
                            break;
                        }

                        yonetici.CihazEkle(yeniCihaz);
                        break;

                    case "3":
                        Console.Write("Açmak istediğiniz cihazın kimliğini giriniz: ");
                        if (!int.TryParse(Console.ReadLine(), out int acilacakKimlik))
                        {
                            Console.WriteLine("Hata: Geçerli bir sayı giriniz.");
                            break;
                        }
                        yonetici.CihazAc(acilacakKimlik);
                        break;

                    case "4":
                        Console.Write("Kapatmak istediğiniz cihazın kimliğini giriniz: ");
                        if (!int.TryParse(Console.ReadLine(), out int kapatilacakKimlik))
                        {
                            Console.WriteLine("Hata: Geçerli bir sayı giriniz.");
                            break;
                        }
                        yonetici.CihazKapat(kapatilacakKimlik);
                        break;

                    case "5":
                        Console.Write("Ayarlamak istediğiniz cihazın kimliğini giriniz: ");
                        if (!int.TryParse(Console.ReadLine(), out int ayarlanacakKimlik))
                        {
                            Console.WriteLine("Hata: Geçerli bir sayı giriniz.");
                            break;
                        }

                        Cihaz secilenCihaz = yonetici.CihazBul(ayarlanacakKimlik);
                        if (secilenCihaz == null)
                        {
                            Console.WriteLine("Hata: Belirtilen kimliğe sahip bir cihaz bulunamadı!");
                            break;
                        }

                        if (!(secilenCihaz is IAyarlanabilir))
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
                            Console.Write("Yeni parlaklık değerini giriniz (1-100): ");
                        else if (secilenCihaz is Klima)
                            Console.Write("Yeni hedef sıcaklık değerini giriniz (16-30 °C): ");

                        if (!int.TryParse(Console.ReadLine(), out int yeniDeger))
                        {
                            Console.WriteLine("Hata: Geçersiz sayısal değer! Mevcut ayar korundu.");
                            break;
                        }

                        yonetici.CihazAyarla(ayarlanacakKimlik, yeniDeger);
                        break;

                    default:
                        Console.WriteLine("Geçersiz seçim! Lütfen menüdeki numaralardan birini girin.");
                        break;
                }
            }
        }
    }
}
