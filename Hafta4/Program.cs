using System;
using System.Collections.Generic;
using System.IO;

namespace AkilliEvYonetimi
{
    // Bildirim arayüzü ve konsol implementasyonu (Hafta 3)
    public interface IBildirimServisi
    {
        void BildirimGonder(string mesaj);
    }

    public class KonsolBildirimServisi : IBildirimServisi
    {
        public void BildirimGonder(string mesaj)
        {
            Console.WriteLine($"[BİLDİRİM] {mesaj}");
        }
    }

    // 9, 10, 11 & 13. Dosyaya kayıt ve geçmiş okuma işlemlerinden sorumlu sınıf
    public class DosyaKayitServisi
    {
        private readonly string _dosyaYolu;

        public DosyaKayitServisi(string dosyaYolu = "islem_gecmisi.txt")
        {
            _dosyaYolu = dosyaYolu;
        }

        public void Kaydet(string mesaj)
        {
            string zamanDamgasi = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            string satir = $"[{zamanDamgasi}] {mesaj}{Environment.NewLine}";
            File.AppendAllText(_dosyaYolu, satir);
        }

        public void GecmisiGoster()
        {
            Console.WriteLine("\n--- İşlem Geçmişi ---");
            if (!File.Exists(_dosyaYolu))
            {
                Console.WriteLine("Henüz kayıtlı bir işlem geçmişi bulunmamaktadır.");
                return;
            }

            string icerik = File.ReadAllText(_dosyaYolu);
            if (string.IsNullOrWhiteSpace(icerik))
            {
                Console.WriteLine("Henüz kayıtlı bir işlem geçmişi bulunmamaktadır.");
                return;
            }

            Console.WriteLine(icerik.TrimEnd());
        }
    }

    // Ayarlanabilir cihaz arayüzü (Hafta 2)
    public interface IAyarlanabilir
    {
        bool Ayarla(int yeniDeger);
    }

    // 2. Otomasyon senaryolarını temsil eden interface
    public interface ISenaryo
    {
        string Ad { get; }
        void Calistir(List<Cihaz> cihazlar);
    }

    // 3 & 4. Evden Çıkış Senaryosu: Lambalar ve klimalar kapanır, güvenlik sistemi açılır
    public class EvdenCikisSenaryosu : ISenaryo
    {
        public string Ad => "Evden Çıkış Senaryosu";

        public void Calistir(List<Cihaz> cihazlar)
        {
            foreach (Cihaz cihaz in cihazlar)
            {
                if (cihaz is Lamba || cihaz is Klima)
                {
                    cihaz.Kapat();
                }
                else if (cihaz is GuvenlikSistemi)
                {
                    cihaz.Ac();
                }
            }
        }
    }

    // 3 & 5. Gece Senaryosu: Lambalar kapanır, klimalar açılıp 22 °C'ye ayarlanır, güvenlik sistemi açılır
    public class GeceSenaryosu : ISenaryo
    {
        public string Ad => "Gece Senaryosu";

        public void Calistir(List<Cihaz> cihazlar)
        {
            foreach (Cihaz cihaz in cihazlar)
            {
                if (cihaz is Lamba)
                {
                    cihaz.Kapat();
                }
                else if (cihaz is Klima klima)
                {
                    klima.Ac();
                    klima.Ayarla(22);
                }
                else if (cihaz is GuvenlikSistemi)
                {
                    cihaz.Ac();
                }
            }
        }
    }

    // Cihaz sınıfları (Dosya ve bildirim işlemleriyle ilgilenmezler)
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

    // Cihaz, senaryo, bildirim ve kayıt işlemlerini koordine eden yönetici sınıf
    public class CihazYoneticisi
    {
        private readonly List<Cihaz> _cihazlar;
        private readonly IBildirimServisi _bildirimServisi;
        private readonly DosyaKayitServisi _kayitServisi;

        public CihazYoneticisi(IBildirimServisi bildirimServisi, DosyaKayitServisi kayitServisi)
        {
            _bildirimServisi = bildirimServisi;
            _kayitServisi = kayitServisi;
            _cihazlar = new List<Cihaz>
            {
                new Lamba(1, "Salon Lambası"),
                new Klima(2, "Salon Kliması"),
                new GuvenlikSistemi(3, "Güvenlik Sistemi")
            };
        }

        private void BildirVeKaydet(string mesaj)
        {
            _bildirimServisi.BildirimGonder(mesaj);
            _kayitServisi.Kaydet(mesaj);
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
            BildirVeKaydet($"{yeniCihaz.Ad} (Kimlik: {yeniCihaz.Kimlik}) sisteme eklendi.");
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
            BildirVeKaydet($"{cihaz.Ad} açıldı.");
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
            BildirVeKaydet($"{cihaz.Ad} kapatıldı.");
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
                    BildirVeKaydet($"{cihaz.Ad} parlaklığı %{yeniDeger} olarak ayarlandı.");
                else if (cihaz is Klima)
                    BildirVeKaydet($"{cihaz.Ad} {yeniDeger} °C sıcaklığa ayarlandı.");
                else
                    BildirVeKaydet($"{cihaz.Ad} {yeniDeger} değerine ayarlandı.");
            }
            else
            {
                Console.WriteLine("Hata: Girilen değer izin verilen aralık dışında! Mevcut ayar korundu.");
            }
        }

        // 6. Senaryolar ISenaryo interface'i üzerinden çalıştırılır
        public void SenaryoCalistir(ISenaryo senaryo)
        {
            senaryo.Calistir(_cihazlar);
            BildirVeKaydet($"{senaryo.Ad} çalıştırıldı.");
        }

        public void IslemGecmisiniGoster()
        {
            _kayitServisi.GecmisiGoster();
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            IBildirimServisi bildirimServisi = new KonsolBildirimServisi();
            DosyaKayitServisi kayitServisi = new DosyaKayitServisi("islem_gecmisi.txt");
            CihazYoneticisi yonetici = new CihazYoneticisi(bildirimServisi, kayitServisi);

            // Mevcut otomasyon senaryoları
            List<ISenaryo> senaryolar = new List<ISenaryo>
            {
                new EvdenCikisSenaryosu(),
                new GeceSenaryosu()
            };

            while (true)
            {
                // 15. Final sürüm menüsü
                Console.WriteLine("\n--- Akıllı Ev Yönetim Sistemi (Final) ---");
                Console.WriteLine("1 - Cihazlari Listele");
                Console.WriteLine("2 - Cihaz Ekle");
                Console.WriteLine("3 - Cihaz Ac");
                Console.WriteLine("4 - Cihaz Kapat");
                Console.WriteLine("5 - Cihaz Ayarla");
                Console.WriteLine("6 - Senaryo Calistir");
                Console.WriteLine("7 - Islem Gecmisini Goster");
                Console.WriteLine("0 - Cikis");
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

                    // 7 & 8. Senaryo Çalıştır
                    case "6":
                        Console.WriteLine("\n--- Mevcut Senaryolar ---");
                        for (int i = 0; i < senaryolar.Count; i++)
                        {
                            Console.WriteLine($"{i + 1} - {senaryolar[i].Ad}");
                        }

                        Console.Write("Çalıştırmak istediğiniz senaryo numarasını giriniz: ");
                        if (!int.TryParse(Console.ReadLine(), out int senaryoSecimi) ||
                            senaryoSecimi < 1 || senaryoSecimi > senaryolar.Count)
                        {
                            Console.WriteLine("Hata: Geçersiz senaryo seçimi!");
                            break;
                        }

                        ISenaryo secilenSenaryo = senaryolar[senaryoSecimi - 1];
                        yonetici.SenaryoCalistir(secilenSenaryo);
                        break;

                    // 12 & 13. İşlem Geçmişini Göster
                    case "7":
                        yonetici.IslemGecmisiniGoster();
                        break;

                    default:
                        Console.WriteLine("Geçersiz seçim! Lütfen menüdeki numaralardan birini girin.");
                        break;
                }
            }
        }
    }
}
