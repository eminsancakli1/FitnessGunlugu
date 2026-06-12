Fitness Günlüğü

ASP.NET Core 8 Razor Pages ile geliştirilmiş, makine öğrenmesi destekli fitness takip web uygulaması.

![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?style=flat&logo=dotnet)
![ML.NET](https://img.shields.io/badge/ML.NET-3.0.1-FF6B6B?style=flat)
![SQLite](https://img.shields.io/badge/SQLite-003B57?style=flat&logo=sqlite)
![Bootstrap](https://img.shields.io/badge/Bootstrap-5.3-7952B3?style=flat&logo=bootstrap)

---

##  Özellikler

###  Antrenman Yönetimi
- Manuel ve ML destekli otomatik antrenman oluşturma
- 8 kas grubu, 100+ egzersiz içeren veritabanı
- Her harekette set / tekrar / ağırlık / form takibi
- ML ile kalori tahmini
- Antrenman tamamlama sistemi ve streak takibi

###  Diyet Takibi
- 3 farklı kişiselleştirilmiş diyet planı
- 7 günlük haftalık menü planı
- 200+ yemek içeren kalori veritabanı
- Günlük kalori hedefi ve uyarı sistemi

###  Gelişim Takibi
- Tarihli kilo kayıtları
- Chart.js ile görsel grafikler
- VKİ analizi ve kategori gösterimi
- Haftalık süreç takibi

###  Admin Paneli
- Kullanıcı giriş/çıkış log takibi
- Kullanıcı verilerini inceleme
- İletişim mesajları yönetimi

---

##  Makine Öğrenmesi

| Özellik | Yöntem |
|---|---|
| Egzersiz kalori tahmini | FastTree Regression (ML.NET) |
| Antrenman program önerisi | Kural tabanlı + ML hibrit |
| VKİ analizi | Matematiksel formül |
| Kişisel diyet planı | Mifflin-St Jeor BMR formülü |
| Yemek kalori tahmini | 200+ yemek sözlüğü |


##  Teknoloji Stack

| Katman | Teknoloji |
|---|---|
| Backend | ASP.NET Core 8 Razor Pages |
| Veritabanı | SQLite + Entity Framework Core 8 |
| Kimlik Doğrulama | ASP.NET Core Identity |
| Makine Öğrenmesi | ML.NET 3.0.1 + FastTree |
| Frontend | Bootstrap 5.3 + Bootstrap Icons |
| Grafikler | Chart.js |

---

##  Kurulum

### Gereksinimler
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) veya [VS Code](https://code.visualstudio.com/)
- Git

### Adımlar

**1. Projeyi klonla**
```bash
git clone https://github.com/KULLANICI_ADIN/FitnessGunlugu.git
cd FitnessGunlugu
```

**2. Paketleri yükle**
```bash
dotnet restore
```

**3. Projeyi çalıştır**
```bash
dotnet run
```

**4. Tarayıcıda aç**http://localhost:5000


>  İlk çalıştırmada `fitness.db` otomatik oluşturulur. `kalori_model.zip` ML modeli de ilk açılışta eğitilir.---##  Proje Yapısı
FitnessGunlugu/
├── Data/
│   └── AppDbContext.cs          # Veritabanı bağlamı
├── Models/
│   └── Models.cs                # Veri modelleri
├── Services/
│   └── MLServisi.cs             # ML.NET servisi
├── Pages/
│   ├── Account/                 # Giriş, Kayıt, Çıkış
│   ├── Admin/                   # Admin paneli
│   ├── Antrenman/               # Antrenman sayfaları
│   ├── Diyet/                   # Diyet sayfası
│   ├── Gelisim/                 # Gelişim takibi
│   ├── Profil/                  # Kullanıcı profili
│   ├── Iletisim/                # İletişim formu
│   └── Shared/
│       └── _Layout.cshtml       # Ana şablon
├── Program.cs                   # Uygulama başlangıcı
└── FitnessGunlugu.csproj        # Proje dosyası---

##  Admin Hesabı

Kayıt olduktan sonra admin paneline erişmek için kullanıcı adını `Program.cs` ve ilgili sayfalarda `"Emin"` yerine kendi kullanıcı adınla değiştirin.

```csharp
// Pages/Admin/Mesajlar.cshtml.cs
private bool AdminMi => User.Identity?.Name == "KULLANICI_ADIN";
```

---

## 📝 Lisans

Bu proje [MIT Lisansı](LICENSE) ile lisanslanmıştır.

---

## 🤝 İletişim

Herhangi bir soru veya öneri için issue açabilirsiniz.
