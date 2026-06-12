using FitnessGunlugu.Data;
using FitnessGunlugu.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FitnessGunlugu.Pages.Account
{
    public class LogoutModel : PageModel
    {
        private readonly SignInManager<IdentityUser> _sm;
        private readonly UserManager<IdentityUser> _um;
        private readonly AppDbContext _db;

        public LogoutModel(SignInManager<IdentityUser> sm,
                           UserManager<IdentityUser> um,
                           AppDbContext db)
        { _sm = sm; _um = um; _db = db; }

        public IActionResult OnGet()
        {
            if (!User.Identity?.IsAuthenticated ?? true)
                return RedirectToPage("/Account/Giris");
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                var kullanici = await _um.GetUserAsync(User);
                if (kullanici != null)
                {
                    _db.KullaniciLoglari.Add(new KullaniciLog
                    {
                        UserId = kullanici.Id,
                        KullaniciAdi = kullanici.UserName ?? "",
                        IslemTuru = "Cikis",
                        Tarih = DateTime.Now,
                        IpAdresi = HttpContext.Connection.RemoteIpAddress?.ToString()
                    });
                    await _db.SaveChangesAsync();
                }
            }
            await _sm.SignOutAsync();
            return RedirectToPage("/Account/Giris");
        }
    }
}