// Pages/Antrenman/Detay.cshtml.cs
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
    public class DetayModel : PageModel
    {
        private readonly AppDbContext _db;
        private readonly UserManager<IdentityUser> _um;

        public DetayModel(AppDbContext db, UserManager<IdentityUser> um)
        { _db = db; _um = um; }

        public FitnessGunlugu.Models.Antrenman Antrenman { get; set; } = new();
        [BindProperty] public AntrenmanEgzersiz YeniEgzersiz { get; set; } = new();
        public int ToplamYakilanKalori { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var uid = _um.GetUserId(User)!;
            var antrenman = await _db.Antrenmanlar
                .Include(a => a.Egzersizler)
                .FirstOrDefaultAsync(a => a.Id == id && a.UserId == uid);

            if (antrenman == null) return RedirectToPage("/Index");

            Antrenman = antrenman;
            ToplamYakilanKalori = Antrenman.Egzersizler.Sum(e => e.YakilanKalori);
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            YeniEgzersiz.AntrenmanId = id;
            _db.AntrenmanEgzersizler.Add(YeniEgzersiz);
            await _db.SaveChangesAsync();
            return RedirectToPage(new { id });
        }

        public async Task<IActionResult> OnPostSilAsync(int id)
        {
            var uid = _um.GetUserId(User)!;
            var a = await _db.Antrenmanlar
                .Include(x => x.Egzersizler)
                .FirstOrDefaultAsync(x => x.Id == id && x.UserId == uid);

            if (a != null)
            {
                _db.AntrenmanEgzersizler.RemoveRange(a.Egzersizler);
                _db.Antrenmanlar.Remove(a);
                await _db.SaveChangesAsync();
                TempData["Basarili"] = "Antrenman silindi.";
            }
            return RedirectToPage("/Antrenman/Liste");
        }
    }
}