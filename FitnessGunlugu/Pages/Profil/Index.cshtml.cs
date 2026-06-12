// Pages/Profil/Index.cshtml.cs
using FitnessGunlugu.Data;
using FitnessGunlugu.Models;
using FitnessGunlugu.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace FitnessGunlugu.Pages.Profil
{
    [Authorize]
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _db;
        private readonly UserManager<IdentityUser> _um;
        private readonly MLServisi _ml;

        public IndexModel(AppDbContext db, UserManager<IdentityUser> um, MLServisi ml)
        { _db = db; _um = um; _ml = ml; }

        [BindProperty]
        public ProfilBilgi KullaniciProfil { get; set; } = new();
        public string VkiMesaji { get; set; } = "";
        public string OnerHedef { get; set; } = "";

        public async Task<IActionResult> OnGetAsync()
        {
            var uid = _um.GetUserId(User)!;
            var profil = await _db.ProfilBilgiler.FirstOrDefaultAsync(p => p.UserId == uid);

            if (profil != null)
            {
                KullaniciProfil = profil;
                if (profil.Boy > 0 && profil.Kilo > 0)
                {
                    var (_, vkiMesaj, onerHedef) = _ml.VkiTabanliOner(
                        (float)profil.Kilo, (float)profil.Boy,
                        profil.Hedef,
                        profil.HedefBolgeler.Split(',').FirstOrDefault() ?? "Tüm Vücut");
                    VkiMesaji = vkiMesaj;
                    OnerHedef = onerHedef;
                }
            }
            else
            {
                KullaniciProfil.AdSoyad = User.Identity?.Name ?? "";
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var uid = _um.GetUserId(User)!;
            var mevcut = await _db.ProfilBilgiler.FirstOrDefaultAsync(p => p.UserId == uid);

            if (mevcut == null)
            {
                KullaniciProfil.UserId = uid;
                _db.ProfilBilgiler.Add(KullaniciProfil);
            }
            else
            {
                mevcut.AdSoyad = KullaniciProfil.AdSoyad;
                mevcut.Yas = KullaniciProfil.Yas;
                mevcut.Boy = KullaniciProfil.Boy;
                mevcut.Kilo = KullaniciProfil.Kilo;
                mevcut.Cinsiyet = KullaniciProfil.Cinsiyet;
                mevcut.AktiviteSeviyesi = KullaniciProfil.AktiviteSeviyesi;
                mevcut.Hedef = KullaniciProfil.Hedef;
                mevcut.HedefBolgeler = KullaniciProfil.HedefBolgeler;
            }
            await _db.SaveChangesAsync();
            TempData["Basarili"] = "Profil bilgilerin güncellendi!";
            return RedirectToPage();
        }
    }
}