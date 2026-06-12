using FitnessGunlugu.Data;
using FitnessGunlugu.Models;
using FitnessGunlugu.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace FitnessGunlugu.Pages.Admin
{
    [Authorize]
    public class MesajlarModel : PageModel
    {
        private readonly AppDbContext _db;
        private readonly UserManager<IdentityUser> _um;
        private readonly MLServisi _ml;

        public MesajlarModel(AppDbContext db,
                              UserManager<IdentityUser> um,
                              MLServisi ml)
        { _db = db; _um = um; _ml = ml; }

        public List<IletisimMesaji> Mesajlar { get; set; } = new();
        public int OkunmamisSayi { get; set; }
        public List<KullaniciLog> Loglar { get; set; } = new();
        public List<IdentityUser> Kullanicilar { get; set; } = new();
        public string AktifTab { get; set; } = "mesajlar";
        public string? SeciliUserId { get; set; }
        public string? SeciliAd { get; set; }
        public List<Models.Antrenman> KullaniciAntrenmanlar { get; set; } = new();
        public List<YemekKaydi> KullaniciYemekler { get; set; } = new();
        public List<GelisimKaydi> KullaniciGelisim { get; set; } = new();

        private bool AdminMi => User.Identity?.Name == "Emin";

        public async Task<IActionResult> OnGetAsync(
            string tab = "mesajlar", string? userId = null)
        {
            if (!AdminMi) return RedirectToPage("/Index");
            AktifTab = tab;

            Mesajlar = await _db.IletisimMesajlari
                .OrderByDescending(m => m.Tarih).ToListAsync();
            OkunmamisSayi = Mesajlar.Count(m => !m.Okundu);

            Loglar = await _db.KullaniciLoglari
                .OrderByDescending(l => l.Tarih).Take(200).ToListAsync();
            Kullanicilar = _um.Users.ToList();
      

            if (userId != null)
            {
                SeciliUserId = userId;
                var u = await _um.FindByIdAsync(userId);
                SeciliAd = u?.UserName;

                KullaniciAntrenmanlar = await _db.Antrenmanlar
                    .Include(a => a.Egzersizler)
                    .Where(a => a.UserId == userId)
                    .OrderByDescending(a => a.Tarih).Take(10).ToListAsync();

                KullaniciYemekler = await _db.YemekKayitlari
                    .Where(y => y.UserId == userId)
                    .OrderByDescending(y => y.Tarih).Take(20).ToListAsync();

                KullaniciGelisim = await _db.GelisimKayitlari
                    .Where(g => g.UserId == userId)
                    .OrderByDescending(g => g.Tarih).Take(10).ToListAsync();

                AktifTab = "kullanici";
            }
            return Page();
        }

        public async Task<IActionResult> OnPostOkunduAsync(int id)
        {
            if (!AdminMi) return RedirectToPage("/Index");
            var m = await _db.IletisimMesajlari.FindAsync(id);
            if (m != null) { m.Okundu = true; await _db.SaveChangesAsync(); }
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostSilAsync(int id)
        {
            if (!AdminMi) return RedirectToPage("/Index");
            var m = await _db.IletisimMesajlari.FindAsync(id);
            if (m != null) { _db.IletisimMesajlari.Remove(m); await _db.SaveChangesAsync(); }
            return RedirectToPage();
        }

        }
    }
