using FitnessGunlugu.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace FitnessGunlugu.Pages
{
    [Authorize]
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _db;
        private readonly UserManager<IdentityUser> _um;

        public IndexModel(AppDbContext db, UserManager<IdentityUser> um)
        { _db = db; _um = um; }

        public int ToplamAntrenman { get; set; }
        public int BuHaftaAntrenman { get; set; }
        public int ToplamKalori { get; set; }
        public List<FitnessGunlugu.Models.Antrenman> SonAntrenmanlar { get; set; } = new();

        public async Task OnGetAsync()
        {
            var uid = _um.GetUserId(User)!;
            var haftaBasi = DateTime.Today.AddDays(-(int)DateTime.Today.DayOfWeek + 1);

            ToplamAntrenman = await _db.Antrenmanlar.CountAsync(a => a.UserId == uid);
            BuHaftaAntrenman = await _db.Antrenmanlar
                .CountAsync(a => a.UserId == uid && a.Tarih >= haftaBasi);

            var egzersizler = await _db.AntrenmanEgzersizler
                .Where(e => _db.Antrenmanlar
                    .Any(a => a.Id == e.AntrenmanId && a.UserId == uid))
                .ToListAsync();
            ToplamKalori = egzersizler.Sum(e => e.YakilanKalori);

            SonAntrenmanlar = await _db.Antrenmanlar
                .Include(a => a.Egzersizler)
                .Where(a => a.UserId == uid)
                .OrderByDescending(a => a.Tarih)
                .Take(5).ToListAsync();
        }
    }
}