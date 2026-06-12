using FitnessGunlugu.Data;
using FitnessGunlugu.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FitnessGunlugu.Pages.Account
{
    public class GirisModel : PageModel
    {
        private readonly SignInManager<IdentityUser> _sm;
        private readonly UserManager<IdentityUser> _um;
        private readonly AppDbContext _db;

        public GirisModel(SignInManager<IdentityUser> sm,
                          UserManager<IdentityUser> um,
                          AppDbContext db)
        { _sm = sm; _um = um; _db = db; }

        [BindProperty] public string KullaniciAdi { get; set; } = "";
        [BindProperty] public string Sifre { get; set; } = "";
        [BindProperty] public bool BeniHatirla { get; set; }
        public string? Hata { get; set; }

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            var sonuc = await _sm.PasswordSignInAsync(
                KullaniciAdi, Sifre, BeniHatirla, false);

            if (sonuc.Succeeded)
            {
                var kullanici = await _um.FindByNameAsync(KullaniciAdi);
                if (kullanici != null)
                {
                    _db.KullaniciLoglari.Add(new KullaniciLog
                    {
                        UserId = kullanici.Id,
                        KullaniciAdi = KullaniciAdi,
                        IslemTuru = "Giris",
                        Tarih = DateTime.Now,
                        IpAdresi = HttpContext.Connection.RemoteIpAddress?.ToString()
                    });
                    await _db.SaveChangesAsync();
                }
                return RedirectToPage("/Index");
            }

            Hata = "Kullanıcı adı veya şifre hatalı.";
            return Page();
        }
    }
}