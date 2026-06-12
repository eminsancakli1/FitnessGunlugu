using FitnessGunlugu.Data;
using FitnessGunlugu.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// SQLite veritabanı bağlantısını yapılandır — fitness.db dosyası otomatik oluşturulur
builder.Services.AddDbContext<AppDbContext>(o =>
    o.UseSqlite("Data Source=fitness.db"));

// ASP.NET Core Identity ayarları — şifre kuralları gevşetildi (geliştirme kolaylığı)
builder.Services.AddIdentity<IdentityUser, IdentityRole>(o =>
{
    o.Password.RequireDigit = false; // Rakam zorunluluğu yok
    o.Password.RequireUppercase = false; // Büyük harf zorunluluğu yok
    o.Password.RequireNonAlphanumeric = false; // Özel karakter zorunluluğu yok
    o.Password.RequiredLength = 6;     // Minimum 6 karakter
    o.SignIn.RequireConfirmedAccount = false; // E-posta onayı gerekmez
})
.AddEntityFrameworkStores<AppDbContext>()   // Identity tablolarını EF Core ile yönet
.AddDefaultTokenProviders();                // Şifre sıfırlama token desteği

// ML servisi tek instance olarak kaydedilir (Singleton)
// Çünkü model dosyası bir kez yüklenmeli, her istekte yeniden yüklenmemeli
builder.Services.AddSingleton<MLServisi>();
builder.Services.AddRazorPages();

// Kimlik doğrulama cookie ayarları — yetkisiz erişimde yönlendirme sayfaları burada
builder.Services.ConfigureApplicationCookie(o =>
{
    o.LoginPath = "/Account/Giris";
    o.LogoutPath = "/Account/Logout";
});

var app = builder.Build();

// Uygulama ilk açıldığında veritabanını oluştur 
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated(); // Migration yerine EnsureCreated kullandım hızlı geliştirme için
}

// Middleware sırası kritik — Authentication, Authorization'an önce gelmeli
app.UseStaticFiles();      // wwwroot klasörü serve edilir
app.UseRouting();          // URL → Sayfa eşleştirmesi
app.UseAuthentication();   // Kim olduğu belirlenir (cookie okunur)
app.UseAuthorization();    // Sayfaya erişim izni kontrol edilir
app.MapRazorPages();       // Razor Pages route'ları aktif edilir
app.Run();