using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FitnessGunlugu.Pages.Account
{
    public class KayitModel : PageModel
    {
        private readonly UserManager<IdentityUser> _um;
        private readonly SignInManager<IdentityUser> _sm;

        public KayitModel(UserManager<IdentityUser> um,
                          SignInManager<IdentityUser> sm)
        { _um = um; _sm = sm; }

        [BindProperty] public string KullaniciAdi { get; set; } = "";
        [BindProperty] public string Sifre { get; set; } = "";
        [BindProperty] public string SifreTekrar { get; set; } = "";
        public string? Hata { get; set; }

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            if (Sifre != SifreTekrar)
            { Hata = "Şifreler eşleşmiyor."; return Page(); }

            var kullanici = new IdentityUser { UserName = KullaniciAdi };
            var sonuc = await _um.CreateAsync(kullanici, Sifre);

            if (sonuc.Succeeded)
            {
                await _sm.SignInAsync(kullanici, isPersistent: false);
                TempData["Basarili"] = "Kayıt başarılı! Hoş geldin, " + KullaniciAdi + "!";
                return RedirectToPage("/Index");
            }

            Hata = string.Join(" ", sonuc.Errors.Select(e => e.Description));
            return Page();
        }
    }
}