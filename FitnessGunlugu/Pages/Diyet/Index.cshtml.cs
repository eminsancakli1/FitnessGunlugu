using FitnessGunlugu.Data;
using FitnessGunlugu.Models;
using FitnessGunlugu.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace FitnessGunlugu.Pages.Diyet
{
    public class DiyetPlani
    {
        public string PlanAdi { get; set; } = "";
        public string Aciklama { get; set; } = "";
        public DiyetOnerisi Diyet { get; set; } = new();
    }

    [Authorize]
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _db;
        private readonly UserManager<IdentityUser> _um;
        private readonly MLServisi _ml;

        public IndexModel(AppDbContext db, UserManager<IdentityUser> um, MLServisi ml)
        { _db = db; _um = um; _ml = ml; }

        public List<DiyetPlani> Planlar { get; set; } = new();
        public int SeciliPlanIndex { get; set; } = 0;
        public string ProfilEksik { get; set; } = "";

        // DİKKAT: Veritabanında OgunKaydi tablosu olduğu için onu kullanıyoruz
        public List<OgunKaydi> BugunkuYemekler { get; set; } = new();
        public int BugunkuKalori { get; set; }
        public int GunlukHedef { get; set; }

        [BindProperty] public string YemekAdi { get; set; } = "";
        [BindProperty] public string OgunTuru { get; set; } = "Kahvaltı";

        private string Uid => _um.GetUserId(User)!;

        public async Task OnGetAsync()
        {
            SeciliPlanIndex = TempData["SeciliPlan"] is int idx ? idx : 0;
            await PlanlariYukle();
            await YemekleriYukle();
        }

        public async Task<IActionResult> OnPostPlanSecAsync(int planIndex)
        {
            TempData["SeciliPlan"] = planIndex;
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostYemekEkleAsync()
        {
            if (string.IsNullOrWhiteSpace(YemekAdi))
                return RedirectToPage();

            await YemekleriYukle();
            var profil = await _db.ProfilBilgiler.FirstOrDefaultAsync(p => p.UserId == Uid);

            int hedef = profil?.GunlukKaloriHedefi ?? 2000;
            int alinan = BugunkuKalori;

            // Metot çağrısı hatasız çalışacak
            var (kal, prot, karb, yag, uyari) = _ml.YemekKaloriTahminEt(YemekAdi, hedef, alinan);

            var kayit = new OgunKaydi
            {
                UserId = Uid,
                Tarih = DateTime.Today,
                OgunTuru = OgunTuru,
                BesinAdi = YemekAdi, // Db'deki kolon adı
                Kalori = kal,
                Protein = prot,
                Karbonhidrat = karb,
                Yag = yag
            };

            _db.OgunKayitlari.Add(kayit);
            await _db.SaveChangesAsync();

            if (!string.IsNullOrEmpty(uyari))
                TempData["Uyari"] = uyari;
            else
                TempData["Basarili"] = $"{YemekAdi} eklendi — ~{kal} kcal";

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostYemekSilAsync(int id)
        {
            var y = await _db.OgunKayitlari.FirstOrDefaultAsync(x => x.Id == id && x.UserId == Uid);
            if (y != null) _db.OgunKayitlari.Remove(y);
            await _db.SaveChangesAsync();
            return RedirectToPage();
        }

        private async Task YemekleriYukle()
        {
            BugunkuYemekler = await _db.OgunKayitlari
                .Where(y => y.UserId == Uid && y.Tarih == DateTime.Today)
                .OrderBy(y => y.Id)
                .ToListAsync();
            BugunkuKalori = BugunkuYemekler.Sum(y => y.Kalori);
        }

        private async Task PlanlariYukle()
        {
            var profil = await _db.ProfilBilgiler.FirstOrDefaultAsync(p => p.UserId == Uid);

            if (profil == null || profil.Boy == 0 || profil.Kilo == 0 || profil.Yas == 0)
            {
                ProfilEksik = "Diyet önerisi için Profil sayfasından bilgilerini gir.";
                return;
            }

            GunlukHedef = profil.GunlukKaloriHedefi;

            Planlar.Add(new DiyetPlani { PlanAdi = "Hedef Planı", Aciklama = profil.Hedef, Diyet = _ml.DiyetOner((float)profil.Kilo, (float)profil.Boy, profil.Yas, profil.Cinsiyet, profil.Hedef, profil.AktiviteSeviyesi) });
            Planlar.Add(new DiyetPlani { PlanAdi = "Dengeli Plan", Aciklama = "Form koruma odaklı", Diyet = _ml.DiyetOner((float)profil.Kilo, (float)profil.Boy, profil.Yas, profil.Cinsiyet, "Formda kalmak", profil.AktiviteSeviyesi) });
            Planlar.Add(new DiyetPlani { PlanAdi = "Yüksek Protein", Aciklama = "Kas geliştirme odaklı", Diyet = _ml.DiyetOner((float)profil.Kilo, (float)profil.Boy, profil.Yas, profil.Cinsiyet, "Kas geliştirme", "Çok aktif") });

            if (SeciliPlanIndex >= Planlar.Count) SeciliPlanIndex = 0;
        }
    }
}