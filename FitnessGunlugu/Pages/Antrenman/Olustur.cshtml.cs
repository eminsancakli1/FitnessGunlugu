// Pages/Antrenman/Olustur.cshtml.cs
using FitnessGunlugu.Data;
using FitnessGunlugu.Models;
using FitnessGunlugu.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace FitnessGunlugu.Pages.Antrenman
{
    [Authorize]
    public class OlusturModel : PageModel
    {
        private readonly AppDbContext _db;
        private readonly UserManager<IdentityUser> _um;
        private readonly MLServisi _ml;

        public OlusturModel(AppDbContext db, UserManager<IdentityUser> um, MLServisi ml)
        { _db = db; _um = um; _ml = ml; }

        [BindProperty] public Models.Antrenman YeniAntrenman { get; set; } = new();

        public List<AntrenmanOnerisi> HedefProgram { get; set; } = new();
        public List<AntrenmanOnerisi> FullBodyProgram { get; set; } = new();
        public List<AntrenmanOnerisi> KardiyoProgram { get; set; } = new();
        public string HedefBolge { get; set; } = "Tüm Vücut";

        public async Task OnGetAsync()
        {
            var uid = _um.GetUserId(User)!;
            var profil = await _db.ProfilBilgiler.FirstOrDefaultAsync(p => p.UserId == uid);

            float kilo = 70f;
            string hedef = "Kas geliştirme";

            if (profil != null)
            {
                kilo = (float)profil.Kilo;
                hedef = profil.Hedef;
                if (!string.IsNullOrEmpty(profil.HedefBolgeler))
                    HedefBolge = profil.HedefBolgeler.Split(',').FirstOrDefault() ?? "Tüm Vücut";
            }

            HedefProgram = _ml.AntrenmanOner(kilo, hedef, HedefBolge, 60);
            FullBodyProgram = _ml.AntrenmanOner(kilo, hedef, "Tüm Vücut", 60);
            KardiyoProgram = _ml.AntrenmanOner(kilo, "Kilo vermek", "Kardiyo", 45);
        }

        // AJAX: Bölge seçince sağdaki öneri kartını güncelle
        public async Task<IActionResult> OnGetOnerisiGetirAsync(string bolge, int sure = 60)
        {
            var uid = _um.GetUserId(User)!;
            var profil = await _db.ProfilBilgiler.FirstOrDefaultAsync(p => p.UserId == uid);

            float kilo = profil != null ? (float)profil.Kilo : 70f;
            string hedef = profil != null ? profil.Hedef : "Kas geliştirme";

            var oneriler = _ml.AntrenmanOner(kilo, hedef, bolge, sure);

            var sonuc = new
            {
                toplamKalori = oneriler.Sum(o => o.TahminiKalori),
                hareketler = oneriler.Select(o => new
                {
                    egzersizAdi = o.EgzersizAdi,
                    kasGrubu = o.KasGrubu,
                    setSayisi = o.SetSayisi,
                    tekrarSayisi = o.TekrarSayisi,
                    onerilAgirlikKg = o.OnerilAgirlikKg,
                    tahminiKalori = o.TahminiKalori
                })
            };

            return new JsonResult(sonuc);
        }

        // Manuel program oluştur
        public async Task<IActionResult> OnPostAsync()
        {
            YeniAntrenman.UserId = _um.GetUserId(User)!;
            YeniAntrenman.Tarih = DateTime.Now;
            _db.Antrenmanlar.Add(YeniAntrenman);
            await _db.SaveChangesAsync();
            return RedirectToPage("/Antrenman/Detay", new { id = YeniAntrenman.Id });
        }

        // Otomatik ML programı kaydet
        public async Task<IActionResult> OnPostOtomatikAsync(string programAdi, string bolge, int sure)
        {
            var uid = _um.GetUserId(User)!;
            var profil = await _db.ProfilBilgiler.FirstOrDefaultAsync(p => p.UserId == uid);

            float kilo = profil != null ? (float)profil.Kilo : 70f;
            string hedef = profil != null ? profil.Hedef : "Kas geliştirme";

            var oneriler = _ml.AntrenmanOner(kilo, hedef, bolge, sure);

            var ant = new Models.Antrenman
            {
                UserId = uid,
                Ad = programAdi,
                Tarih = DateTime.Now,
                SureDakika = sure,
                Notlar = " ML tarafından otomatik oluşturuldu."
            };
            _db.Antrenmanlar.Add(ant);
            await _db.SaveChangesAsync();

            foreach (var o in oneriler)
            {
                _db.AntrenmanEgzersizler.Add(new AntrenmanEgzersiz
                {
                    AntrenmanId = ant.Id,
                    EgzersizAdi = o.EgzersizAdi,
                    KasGrubu = o.KasGrubu,
                    SetSayisi = o.SetSayisi,
                    TekrarSayisi = o.TekrarSayisi,
                    AgirlikKg = o.OnerilAgirlikKg > 0 ? o.OnerilAgirlikKg : 0,
                    Form = "Tam"
                });
            }
            await _db.SaveChangesAsync();

            TempData["Basarili"] = $"{programAdi} başarıyla oluşturuldu!";
            return RedirectToPage("/Antrenman/Detay", new { id = ant.Id });
        }
    }
}