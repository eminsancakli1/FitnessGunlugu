using System.ComponentModel.DataAnnotations;

namespace FitnessGunlugu.Models
{
    // Antrenman oturumu — bir kullanıcının yaptığı tek bir antrenmanı temsil eder
    public class Antrenman
    {
        public int Id { get; set; }
        public string UserId { get; set; } = ""; // Identity kullanıcısına bağlı foreign key
        [Required] public string Ad { get; set; } = "";
        public DateTime Tarih { get; set; } = DateTime.Today;
        public int SureDakika { get; set; }
        public string? Notlar { get; set; }
        // Navigation property — EF Core ile JOIN yapılır (Include ile yüklenir)
        public List<AntrenmanEgzersiz> Egzersizler { get; set; } = new();
    }

    // Antrenman içindeki tek bir egzersiz hareketi
    public class AntrenmanEgzersiz
    {
        public int Id { get; set; }
        public int AntrenmanId { get; set; }       // Hangi antrenmanın hareketi
        public Antrenman? Antrenman { get; set; }  // Geri navigation property
        public string EgzersizAdi { get; set; } = "";
        public string KasGrubu { get; set; } = "";
        public int SetSayisi { get; set; }
        public int TekrarSayisi { get; set; }
        public double AgirlikKg { get; set; }
        public string Form { get; set; } = "Tam"; // "Tam" veya "Kısmi"

        // Hesaplanan özellikler — veritabanına kaydedilmez, her seferinde hesaplanır
        public double ToplamAgirlik => SetSayisi * TekrarSayisi * AgirlikKg;
        public int YakilanKalori =>
            (int)(ToplamAgirlik * 0.05 * (Form == "Tam" ? 1.0 : 0.7));
        // Kısmi form %30 daha az kalori yakar (0.7 katsayısı)
    }

    // Günlük öğün kaydı — yenilen yemekler ve besin değerleri
    public class OgunKaydi
    {
        public int Id { get; set; }
        public string UserId { get; set; } = "";
        public DateTime Tarih { get; set; } = DateTime.Today;
        public string OgunTuru { get; set; } = "Kahvaltı";
        [Required] public string BesinAdi { get; set; } = "";
        public int Kalori { get; set; }
        public double Protein { get; set; }
        public double Karbonhidrat { get; set; }
        public double Yag { get; set; }
    }

    // Kullanıcının fiziksel profil bilgileri ve fitness hedefleri
    public class ProfilBilgi
    {
        public int Id { get; set; }
        public string UserId { get; set; } = "";
        public string AdSoyad { get; set; } = "";
        public int Yas { get; set; }
        public double Boy { get; set; } // cm cinsinden
        public double Kilo { get; set; } // kg cinsinden
        public string Cinsiyet { get; set; } = "Erkek";
        public string AktiviteSeviyesi { get; set; } = "Orta";
        public string Hedef { get; set; } = "Kas geliştirme";
        public string HedefBolgeler { get; set; } = "";

        // VKİ = kilo / (boy/100)² — matematiksel hesap, veritabanına kaydedilmez
        public double VKI => Boy > 0
            ? Math.Round(Kilo / Math.Pow(Boy / 100.0, 2), 1) : 0;

        // VKİ kategorisi — WHO standartları (18.5 / 25 / 30 eşikleri)
        public string VKIKategori => VKI < 18.5 ? "Zayıf"
            : VKI < 25 ? "Normal"
            : VKI < 30 ? "Fazla kilolu" : "Obez";

        // Mifflin-St Jeor BMR formülü — tıbbi standarttır
        // TDEE = BMR × aktivite katsayısı
        // Hedefe göre kalori açığı (-500) veya fazlası (+300) eklenir
        public int GunlukKaloriHedefi
        {
            get
            {
                double bmr = Cinsiyet == "Erkek"
                    ? 10 * Kilo + 6.25 * Boy - 5 * Yas + 5
                    : 10 * Kilo + 6.25 * Boy - 5 * Yas - 161;
                double c = AktiviteSeviyesi switch
                {
                    "Sedanter" => 1.2,
                    "Az aktif" => 1.375,
                    "Orta" => 1.55,
                    "Çok aktif" => 1.725,
                    _ => 1.9
                };
                double t = bmr * c;
                return Hedef == "Kilo vermek" ? (int)(t - 500)  // Kalori açığı
                     : Hedef == "Kas geliştirme" ? (int)(t + 300)  // Kalori fazlası
                     : (int)t;                                       // Form koruma
            }
        }
    }

    // Günlük adım sayacı — 1 adım ≈ 0.04 kcal yakımı
    public class GunlukAdim
    {
        public int Id { get; set; }
        public string UserId { get; set; } = "";
        public DateTime Tarih { get; set; } = DateTime.Today;
        public int AdimSayisi { get; set; }
        public int YakilanKalori => (int)(AdimSayisi * 0.04); // Ortalama adım kalori katsayısı
    }

    // Kilo takip kaydı — gelişim grafiği için kullanılır
    public class GelisimKaydi
    {
        public int Id { get; set; }
        public string UserId { get; set; } = "";
        public DateTime Tarih { get; set; } = DateTime.Today;
        public double Kilo { get; set; }
        public string? Not { get; set; }
    }

    // Kullanıcıdan gelen iletişim formu mesajları
    public class IletisimMesaji
    {
        public int Id { get; set; }
        public string? UserId { get; set; } // Giriş yapmamış kullanıcı da mesaj gönderebilir
        public string AdSoyad { get; set; } = "";
        public string Eposta { get; set; } = "";
        [Required] public string Konu { get; set; } = "Öneri";
        [Required] public string Mesaj { get; set; } = "";
        public DateTime Tarih { get; set; } = DateTime.Now;
        public bool Okundu { get; set; } = false; // Admin okundu işareti
    }

    // Kullanıcı giriş/çıkış loglarını admin panelinde izleme için
    public class KullaniciLog
    {
        public int Id { get; set; }
        public string UserId { get; set; } = "";
        public string KullaniciAdi { get; set; } = "";
        public string IslemTuru { get; set; } = ""; // "Giris" veya "Cikis"
        public DateTime Tarih { get; set; } = DateTime.Now;
        public string? IpAdresi { get; set; } // Güvenlik takibi için IP kaydı 
    }

    // ML kalori tahmini sonuçları — YemekKaydi ayrı tablo (OgunKaydi de kullanılıyor)
    public class YemekKaydi
    {
        public int Id { get; set; }
        public string UserId { get; set; } = "";
        public DateTime Tarih { get; set; } = DateTime.Today;
        public string OgunTuru { get; set; } = "Kahvaltı";
        public string YemekAdi { get; set; } = "";
        public int MLKaloriTahmini { get; set; } // ML modelinin tahmini
        public int GercekKalori { get; set; } // Kullanıcının girdiği gerçek değer
        public double Protein { get; set; }
        public double Karbonhidrat { get; set; }
        public double Yag { get; set; }
        public string? Uyari { get; set; } // Kalori aşımı uyarı mesajı
    }

    
}