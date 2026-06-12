// Pages/AntrenmanOnerisi.cshtml.cs
using Microsoft.AspNetCore.Mvc.RazorPages;
using FitnessGunlugu.Services;

namespace FitnessGunlugu.Pages
{
    public class AntrenmanOnerisiModel : PageModel
    {
        private readonly MLServisi _mlMotoru;

        public AntrenmanOnerisiModel(MLServisi mlMotoru)
        {
            _mlMotoru = mlMotoru;
        }

        public List<AntrenmanOnerisi> Liste { get; set; } = new();  // null yerine boş liste

        public void OnGet()
        {
            var sonuc = _mlMotoru.VkiTabanliOner(75, 180, "Kas geliştirme", "Göğüs");
            Liste = sonuc.Oneriler;
        }
    }
}