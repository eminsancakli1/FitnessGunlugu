using FitnessGunlugu.Data;
using FitnessGunlugu.Models;
using FitnessGunlugu.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FitnessGunlugu.Pages.Gelisim
{
    [Authorize]
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _db;
        private readonly UserManager<IdentityUser> _um;
        private readonly MLServisi _ml;

        public IndexModel(AppDbContext db, UserManager<IdentityUser> um, MLServisi ml)
        { _db = db; _um = um; _ml = ml; }

        [BindProperty] public GelisimKaydi Kayit { get; set; } = new();

        public List<GelisimKaydi> Kayitlar { get; set; } = new();
        public List<string> KiloEtiketler { get; set; } = new();
        public List<double> KiloVeriler { get; set; } = new();
        public List<string> AntEtiketler { get; set; } = new();
        public List<double> AntKaloriVeriler { get; set; } = new();
        public List<double> AntAgirlikVeriler { get; set; } = new();

        public double? IlkKilo { get; set; }
        public double? SonKilo { get; set; }
        public DateTime? IlkKayitTarihi { get; set; } // Hafta hesabı için eklendi
        public double KiloDegisim { get; set; }

        public int ToplamAntrenman { get; set; }
        public int ToplamKalori { get; set; }
        public double ToplamAgirlik { get; set; }
        public float MLKaloriTahmini { get; set; }
        public string VkiMesaji { get; set; } = "";
        public string OnerHedef { get; set; } = "";

        private string Uid => _um.GetUserId(User)!;

        public async Task OnGetAsync()
        {
            Kayitlar = await _db.GelisimKayitlari
                .Where(g => g.UserId == Uid)
                .OrderBy(g => g.Tarih)
                .ToListAsync();

            if (Kayitlar.Any())
            {
                IlkKilo = Kayitlar.First().Kilo;
                SonKilo = Kayitlar.Last().Kilo;
                IlkKayitTarihi = Kayitlar.Min(k => k.Tarih); // Başlangıç tarihini aldık
                KiloDegisim = SonKilo!.Value - IlkKilo!.Value;
                KiloEtiketler = Kayitlar.Select(k => k.Tarih.ToString("dd.MM")).ToList();
                KiloVeriler = Kayitlar.Select(k => k.Kilo).ToList();
            }

            var antrenmanlar = await _db.Antrenmanlar
                .Include(a => a.Egzersizler)
                .Where(a => a.UserId == Uid)
                .OrderBy(a => a.Tarih)
                .ToListAsync();

            ToplamAntrenman = antrenmanlar.Count;
            ToplamKalori = antrenmanlar.Sum(a => a.Egzersizler.Sum(e => e.YakilanKalori));
            ToplamAgirlik = antrenmanlar.Sum(a => a.Egzersizler.Sum(e => e.ToplamAgirlik));

            var son10 = antrenmanlar.TakeLast(10).ToList();
            AntEtiketler = son10.Select(a => a.Tarih.ToString("dd.MM")).ToList();
            AntKaloriVeriler = son10.Select(a => (double)a.Egzersizler.Sum(e => e.YakilanKalori)).ToList();
            AntAgirlikVeriler = son10.Select(a => a.Egzersizler.Sum(e => e.ToplamAgirlik)).ToList();

            var profil = await _db.ProfilBilgiler
                .FirstOrDefaultAsync(p => p.UserId == Uid);

            if (profil != null && antrenmanlar.Any())
            {
                var sonAnt = antrenmanlar.Last();
                float ortaAgirlik = sonAnt.Egzersizler.Any()
                    ? (float)sonAnt.Egzersizler.Average(e => e.AgirlikKg) : 50f;
                float ortaSet = sonAnt.Egzersizler.Any()
                    ? (float)sonAnt.Egzersizler.Average(e => e.SetSayisi) : 3f;
                float ortaTekrar = sonAnt.Egzersizler.Any()
                    ? (float)sonAnt.Egzersizler.Average(e => e.TekrarSayisi) : 10f;

                MLKaloriTahmini = _ml.KaloriTahminEt(
                    ortaAgirlik, ortaSet, ortaTekrar, sonAnt.SureDakika, true);

                var (_, vkiMesaj, onerHedef) = _ml.VkiTabanliOner(
                    (float)profil.Kilo, (float)profil.Boy,
                    profil.Hedef,
                    profil.HedefBolgeler.Split(',').FirstOrDefault() ?? "Tüm Vücut");

                VkiMesaji = vkiMesaj;
                OnerHedef = onerHedef;
            }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            Kayit.UserId = Uid;
            Kayit.Tarih = DateTime.Today;
            _db.GelisimKayitlari.Add(Kayit);
            await _db.SaveChangesAsync();
            TempData["Basarili"] = "Kilo kaydedildi!";
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostSilAsync(int id)
        {
            var k = await _db.GelisimKayitlari
                .FirstOrDefaultAsync(x => x.Id == id && x.UserId == Uid);
            if (k != null) _db.GelisimKayitlari.Remove(k);
            await _db.SaveChangesAsync();
            return RedirectToPage();
        }
    }
}