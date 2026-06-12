using FitnessGunlugu.Data;
using FitnessGunlugu.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FitnessGunlugu.Pages.Iletisim
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _db;
        private readonly UserManager<IdentityUser> _um;
        public IndexModel(AppDbContext db, UserManager<IdentityUser> um)
        { _db = db; _um = um; }

        [BindProperty] public IletisimMesaji Mesaj { get; set; } = new();

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();

            Mesaj.UserId = _um.GetUserId(User);
            Mesaj.Tarih = DateTime.Now;
            _db.IletisimMesajlari.Add(Mesaj);
            await _db.SaveChangesAsync();

            TempData["Basarili"] = "Mesajınız alındı! En kısa sürede dönüş yapacağız.";
            return RedirectToPage();
        }
    }
}