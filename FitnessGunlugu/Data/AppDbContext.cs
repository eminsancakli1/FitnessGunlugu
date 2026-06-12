using FitnessGunlugu.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace FitnessGunlugu.Data
{
    // IdentityDbContext — ASP.NET Core Identity tablolarını (Users, Roles vb.) otomatik ekliyor 
    // Toplam 10 özel tablo + 7 Identity tablosu = 17 tablo var 
    public class AppDbContext : IdentityDbContext<IdentityUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> o) : base(o) { }

        // Antrenman verileri 
        public DbSet<Antrenman> Antrenmanlar { get; set; }
        public DbSet<AntrenmanEgzersiz> AntrenmanEgzersizler { get; set; }

        // Beslenme takibi
        public DbSet<OgunKaydi> OgunKayitlari { get; set; }

        // Kullanıcı profili
        public DbSet<ProfilBilgi> ProfilBilgiler { get; set; }

        // Aktivite takibi
        public DbSet<GunlukAdim> GunlukAdimlar { get; set; }
        public DbSet<GelisimKaydi> GelisimKayitlari { get; set; }

        // İletişim ve yönetim
        public DbSet<IletisimMesaji> IletisimMesajlari { get; set; }
        public DbSet<KullaniciLog> KullaniciLoglari { get; set; }

        // ML kalori tahmini sonuçları (opsiyonel — OgunKaydi da kullanılıyor)
        public DbSet<YemekKaydi> YemekKayitlari { get; set; }

   
    }
}