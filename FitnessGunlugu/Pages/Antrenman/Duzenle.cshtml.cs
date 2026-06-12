using FitnessGunlugu.Data;
using FitnessGunlugu.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace FitnessGunlugu.Pages.Antrenman
{
    [Authorize]
    public class DuzenleModel : PageModel
    {
        private readonly AppDbContext _db;
        private readonly UserManager<IdentityUser> _um;
        public DuzenleModel(AppDbContext db, UserManager<IdentityUser> um) { _db = db; _um = um; }

        [BindProperty] public Models.Antrenman Antrenman { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var uid = _um.GetUserId(User)!;
            var a = await _db.Antrenmanlar.FirstOrDefaultAsync(x => x.Id == id && x.UserId == uid);
            if (a == null) return NotFound();
            Antrenman = a;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var uid = _um.GetUserId(User)!;
            var mevcut = await _db.Antrenmanlar.FirstOrDefaultAsync(x => x.Id == Antrenman.Id && x.UserId == uid);
            if (mevcut == null) return NotFound();

            mevcut.Ad = Antrenman.Ad;
            mevcut.Tarih = Antrenman.Tarih;
            mevcut.SureDakika = Antrenman.SureDakika;
            mevcut.Notlar = Antrenman.Notlar;

            await _db.SaveChangesAsync();
            TempData["Basarili"] = "Antrenman güncellendi!";
            return RedirectToPage("/Antrenman/Liste");
        }
    }
}