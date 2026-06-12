using FitnessGunlugu.Data;
using FitnessGunlugu.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace FitnessGunlugu.Pages.Antrenman
{
    [Authorize]
    public class ListeModel : PageModel
    {
        private readonly AppDbContext _db;
        private readonly UserManager<IdentityUser> _um;
        private readonly MLServisi _ml;

        public ListeModel(AppDbContext db, UserManager<IdentityUser> um, MLServisi ml)
        { _db = db; _um = um; _ml = ml; }

        public List<Models.Antrenman> Antrenmanlar { get; set; } = new();
        public List<AntrenmanOnerisi> MLOnerileri { get; set; } = new();
        public int BugunkuAdim { get; set; }
        public int AdimKalorisi { get; set; }

        private string Uid => _um.GetUserId(User)!;

        public async Task OnGetAsync()
        {
            Antrenmanlar = await _db.Antrenmanlar
                .Include(a => a.Egzersizler)
                .Where(a => a.UserId == Uid)
                .OrderByDescending(a => a.Tarih)
                .ToListAsync();

            var adim = await _db.GunlukAdimlar
                .FirstOrDefaultAsync(a => a.UserId == Uid && a.Tarih == DateTime.Today);
            BugunkuAdim = adim?.AdimSayisi ?? 0;
            AdimKalorisi = adim?.YakilanKalori ?? 0;

            var profil = await _db.ProfilBilgiler
                .FirstOrDefaultAsync(p => p.UserId == Uid);
            if (profil != null)
            {
                MLOnerileri = _ml.AntrenmanOner(
                    (float)profil.Kilo,
                    profil.Hedef,
                    profil.HedefBolgeler.Split(',').FirstOrDefault() ?? "Tüm Vücut");
            }
        }

        public async Task<IActionResult> OnPostAdimKaydetAsync(int adimSayisi)
        {
            var a = await _db.GunlukAdimlar
                .FirstOrDefaultAsync(x => x.UserId == Uid && x.Tarih == DateTime.Today);
            if (a == null)
                _db.GunlukAdimlar.Add(new Models.GunlukAdim
                { UserId = Uid, Tarih = DateTime.Today, AdimSayisi = adimSayisi });
            else
                a.AdimSayisi = adimSayisi;
            await _db.SaveChangesAsync();
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostSilAsync(int id)
        {
            var a = await _db.Antrenmanlar
                .Include(x => x.Egzersizler)
                .FirstOrDefaultAsync(x => x.Id == id && x.UserId == Uid);
            if (a != null)
            {
                _db.AntrenmanEgzersizler.RemoveRange(a.Egzersizler);
                _db.Antrenmanlar.Remove(a);
                await _db.SaveChangesAsync();
                TempData["Basarili"] = "Antrenman silindi.";
            }
            return RedirectToPage();
        }
    }
}