using FitnessGunlugu.MLModels;
using Microsoft.ML;

namespace FitnessGunlugu.Services
{
    public class AntrenmanOnerisi
    {
        public string EgzersizAdi { get; set; } = "";
        public string KasGrubu { get; set; } = "";
        public string Aciklama { get; set; } = "";
        public int SetSayisi { get; set; }
        public int TekrarSayisi { get; set; }
        public float OnerilAgirlikKg { get; set; }
        public int TahminiKalori { get; set; }
        public string DinlenmeSuresi { get; set; } = "";
        public string Yogunluk { get; set; } = "";
    }

    public class DiyetOnerisi
    {
        public int GunlukKalori { get; set; }
        public int ProteinGram { get; set; }
        public int KarbGram { get; set; }
        public int YagGram { get; set; }
        public List<OgunOnerisi> OgunOneriler { get; set; } = new();
    }

    public class OgunOnerisi
    {
        public string OgunAdi { get; set; } = "";
        public string Saat { get; set; } = "";
        public int Kalori { get; set; }
        public string Besinler { get; set; } = "";
    }

    public class MLServisi
    {
        private readonly MLContext _ml;
        private ITransformer? _model;
        private readonly string _modelYolu = "kalori_model.zip";

        public static readonly Dictionary<int, (string Ad, string Kas, string Aciklama, float Kat)> Egzersizler = new()
        {
            {0,  ("Bench Press",       "Göğüs",   "Yatay itme — pektoral ana hareket",   0.055f)},
            {1,  ("Incline Press",     "Göğüs",   "Üst göğüs geliştirici",               0.050f)},
            {2,  ("Push-up",           "Göğüs",   "Vücut ağırlığı itme hareketi",         0.045f)},
            {3,  ("Pull-up",           "Sırt",    "Barfikste dikey çekiş",               0.060f)},
            {4,  ("Bent Over Row",     "Sırt",    "Yatık barbell çekiş",                 0.055f)},
            {5,  ("Deadlift",          "Sırt",    "Yerden çekiş — tüm arka zincir",       0.080f)},
            {6,  ("Shoulder Press",    "Omuz",    "Dikey itme hareketi",                 0.050f)},
            {7,  ("Lateral Raise",     "Omuz",    "Omuz genişletici yardımcı hareket",    0.035f)},
            {8,  ("Squat",             "Bacak",   "Çömelme — quadriceps ana hareket",     0.085f)},
            {9,  ("Romanian Deadlift", "Bacak",   "Hamstring odaklı çekiş",               0.070f)},
            {10, ("Leg Press",         "Bacak",   "Makine bacak baskısı",                 0.065f)},
            {11, ("Bicep Curl",        "Kol",     "Biceps kıvırma hareketi",             0.040f)},
            {12, ("Tricep Pushdown",   "Kol",     "Triceps uzatma hareketi",             0.040f)},
            {13, ("Plank",             "Core",    "İzometrik karın stabilizasyonu",       0.030f)},
            {14, ("Crunch",            "Core",    "Karın kıvırma hareketi",               0.035f)},
            {15, ("Running",           "Kardiyo", "Koşu — aerobik kondisyon",             0.120f)},
            {16, ("Hip Thrust",        "Bacak",   "Kalça kaldırma — glute geliştirici",   0.060f)},
            {17, ("Calf Raises",       "Bacak",   "Baldır kaldırma hareketi",             0.030f)},
            {18, ("Leg Raises",        "Core",    "Bacak kaldırma — alt karın",           0.035f)},
            {19, ("Dumbbell Row",      "Sırt",    "Tek kol dambıl çekiş",                 0.050f)},
            {20, ("Face Pull",         "Omuz",    "Arka omuz & rotator cuff",             0.040f)},
        };

        public MLServisi()
        {
            _ml = new MLContext(seed: 42);
            EgitVeyaYukle();
        }

        private void EgitVeyaYukle()
        {
            if (File.Exists(_modelYolu))
            {
                _model = _ml.Model.Load(_modelYolu, out _);
                return;
            }
            Egit();
        }
        // ML.NET FastTree Regression algoritması kullanılır
        // FastTree: Gradient Boosted Decision Trees — küçük veri setlerinde etkili

        private void Egit()
        {

            // 1000 sentetik örnek oluştur — gerçek veri olmadığı için yapay veri kullanılır
            // Gerçek projede kullanıcı verisiyle yeniden eğitilebilir
            var veriler = new List<KaloriGirdisi>();
            var rng = new Random(42);

            for (int i = 0; i < 1000; i++)
            {
                float ag = rng.Next(5, 200);
                float set = rng.Next(1, 6);
                float tek = rng.Next(4, 25);
                float sur = rng.Next(20, 150);
                float frm = rng.NextDouble() > 0.3 ? 1.0f : 0.7f;
                float kal = ag * set * tek * 0.055f * frm + sur * 0.12f;

                veriler.Add(new KaloriGirdisi
                {
                    AgirlikKg = ag,
                    SetSayisi = set,
                    TekrarSayisi = tek,
                    SureDakika = sur,
                    FormPuani = frm,
                    YakilanKalori = kal
                });
            }

            var dv = _ml.Data.LoadFromEnumerable(veriler);
            var pipe = _ml.Transforms
                .Concatenate("Features",
                    nameof(KaloriGirdisi.AgirlikKg),
                    nameof(KaloriGirdisi.SetSayisi),
                    nameof(KaloriGirdisi.TekrarSayisi),
                    nameof(KaloriGirdisi.SureDakika),
                    nameof(KaloriGirdisi.FormPuani))
                .Append(_ml.Regression.Trainers.FastTree(
                    labelColumnName: nameof(KaloriGirdisi.YakilanKalori),
                    numberOfTrees: 150,   // 150 karar ağacı — overfitting/underfitting dengesi
                    numberOfLeaves: 30)); // Her ağaçta 30 yaprak


            _model = pipe.Fit(dv);
            _ml.Model.Save(_model, dv.Schema, _modelYolu);
        }

        public float KaloriTahminEt(float ag, float set, float tek, float sur, bool tamForm)
        {
            if (_model == null) return 0;
            var eng = _ml.Model.CreatePredictionEngine<KaloriGirdisi, KaloriTahmini>(_model);
            var t = eng.Predict(new KaloriGirdisi
            {
                AgirlikKg = ag,
                SetSayisi = set,
                TekrarSayisi = tek,
                SureDakika = sur,
                FormPuani = tamForm ? 1.0f : 0.7f
            });
            return MathF.Max(0, t.YakilanKalori);
        }

        public (List<AntrenmanOnerisi> Oneriler, string VkiMesaji, string OnerHedef)
            VkiTabanliOner(float kilo, float boy, string mevcutHedef, string bolge, int sure = 60)
        {
            float bm = boy / 100f;
            float vki = kilo / (bm * bm);
            string msg, onerHedef;

            if (vki < 18.5f) { msg = $"VKİ'niz {vki:F1} — Zayıf. Kas geliştirme önerilir."; onerHedef = "Kas geliştirme"; }
            else if (vki < 25f) { msg = $"VKİ'niz {vki:F1} — Normal. Hedefinize devam edin."; onerHedef = mevcutHedef; }
            else if (vki < 30f) { msg = $"VKİ'niz {vki:F1} — Fazla kilolu. Kardiyo önerilir."; onerHedef = "Kilo vermek"; }
            else { msg = $"VKİ'niz {vki:F1} — Obez. Düşük yoğunluklu kardiyo başlat."; onerHedef = "Kilo vermek"; }

            return (AntrenmanOner(kilo, onerHedef, bolge, sure), msg, onerHedef);
        }

        public List<AntrenmanOnerisi> AntrenmanOner(
            float kilo, string hedef, string bolge, int sure = 60)
        {
            var (set, tek, din, yog) = hedef switch
            {
                "Kas geliştirme" => (4, 8, "90 sn", "Ağır"),
                "Kilo vermek" => (3, 15, "45 sn", "Orta"),
                _ => (3, 10, "60 sn", "Orta")
            };

            int[] kodlar = bolge switch
            {
                "Göğüs" => new[] { 0, 1, 2, 6 },
                "Sırt" => new[] { 3, 4, 5, 19 },
                "Omuz" => new[] { 6, 7, 20, 0 },
                "Bacak" => new[] { 8, 9, 10, 16, 17 },
                "Kol" => new[] { 11, 12, 0 },
                "Core" => new[] { 13, 14, 18, 8 },
                "Kardiyo" => new[] { 15, 8, 13 },
                "Üst Vücut" => new[] { 0, 3, 6, 11, 12 },
                "Alt Vücut" => new[] { 8, 9, 10, 16, 17 },
                "Karın" => new[] { 13, 14, 18 },
                _ => new[] { 0, 3, 8, 6, 13 }
            };

            var sonuc = new List<AntrenmanOnerisi>();
            foreach (var kod in kodlar)
            {
                if (!Egzersizler.TryGetValue(kod, out var e)) continue;

                float ag = kod switch
                {
                    0 => kilo * 0.60f,
                    3 => kilo * 0.40f,
                    4 => kilo * 0.50f,
                    5 => kilo * 0.80f,
                    6 => kilo * 0.30f,
                    8 => kilo * 1.00f,
                    9 => kilo * 0.70f,
                    10 => kilo * 1.20f,
                    11 => kilo * 0.20f,
                    12 => kilo * 0.25f,
                    16 => kilo * 0.90f,
                    19 => kilo * 0.40f,
                    _ => 0f
                };

                float mlKal = KaloriTahminEt(
                    ag > 0 ? ag : kilo * 0.5f, set, tek,
                    (float)sure / kodlar.Length, true);
                float katKal = e.Kat * set * tek * (ag > 0 ? ag : kilo * 0.3f);
                int kal = (int)MathF.Round((mlKal + katKal) / 2f);

                sonuc.Add(new AntrenmanOnerisi
                {
                    EgzersizAdi = e.Ad,
                    KasGrubu = e.Kas,
                    Aciklama = e.Aciklama,
                    SetSayisi = set,
                    TekrarSayisi = tek,
                    OnerilAgirlikKg = MathF.Round(ag, 1),
                    TahminiKalori = kal,
                    DinlenmeSuresi = din,
                    Yogunluk = yog
                });
            }
            return sonuc;
        }

        public DiyetOnerisi DiyetOner(
            float kilo, float boy, int yas,
            string cinsiyet, string hedef, string aktivite)
        {
            double bmr = cinsiyet == "Erkek"
                ? 10 * kilo + 6.25 * boy - 5 * yas + 5
                : 10 * kilo + 6.25 * boy - 5 * yas - 161;

            double c = aktivite switch
            {
                "Sedanter" => 1.2,
                "Az aktif" => 1.375,
                "Orta" => 1.55,
                "Çok aktif" => 1.725,
                _ => 1.9
            };

            double tdee = bmr * c;
            double hKal = hedef == "Kilo vermek" ? tdee - 500
                        : hedef == "Kas geliştirme" ? tdee + 300
                        : tdee;

            double prot = hedef == "Kas geliştirme" ? kilo * 2.2 : kilo * 1.8;
            double yagK = hKal * 0.25;
            double karbK = hKal - prot * 4 - yagK;
            bool kas = hedef == "Kas geliştirme";

            return new DiyetOnerisi
            {
                GunlukKalori = (int)hKal,
                ProteinGram = (int)prot,
                KarbGram = (int)(karbK / 4),
                YagGram = (int)(yagK / 9),
                OgunOneriler = new()
                {
                    new() { OgunAdi="Kahvaltı",         Saat="07:00–08:00", Kalori=(int)(hKal*0.25),
                            Besinler = kas ? "Yulaf(80g)+3 yumurta+muz+fıstık ezmesi"
                                          : "2 yumurta+tam tahıllı ekmek+yeşillik" },
                    new() { OgunAdi="Ara Öğün",         Saat="10:30–11:00", Kalori=(int)(hKal*0.10),
                            Besinler = kas ? "Protein shake+meyve" : "Yoğurt+bir avuç badem" },
                    new() { OgunAdi="Öğle",             Saat="12:30–13:30", Kalori=(int)(hKal*0.30),
                            Besinler = kas ? "Pirinç(150g)+tavuk(200g)+salata"
                                          : "Izgara tavuk+bulgur(az)+bol sebze" },
                    new() { OgunAdi="Antrenman Öncesi", Saat="16:00–17:00", Kalori=(int)(hKal*0.15),
                            Besinler = "Muz+yulaf ezmesi+kahve (isteğe bağlı)" },
                    new() { OgunAdi="Akşam",            Saat="19:00–20:00", Kalori=(int)(hKal*0.20),
                            Besinler = kas ? "Somon/kırmızı et(180g)+tatlı patates+brokoli"
                                          : "Izgara balık+bol sebze+yoğurt" },
                }
            };
        }

        public (int Kalori, double Protein, double Karb, double Yag, string Uyari)
           YemekKaloriTahminEt(string yemekAdi, int gunlukHedef, int buguneKadarAlinan)
        {
            var ad = yemekAdi.ToLower(new System.Globalization.CultureInfo("tr-TR"));

            var db = new Dictionary<string, (int kal, double p, double k, double y)>
    {
        // ── SABAH KAHVALTISı ────────────────────────────────────────
        {"yumurta",              (155, 13,  1,  11)},
        {"haşlanmış yumurta",    (155, 13,  1,  11)},
        {"sahanda yumurta",      (196, 14,  1,  15)},
        {"omlet",                (154, 11,  2,  11)},
        {"menemen",              (145, 9,   8,   9)},
        {"ekmek",                (265,  9, 49,   3)},
        {"tam buğday ekmek",     (247, 13, 41,   4)},
        {"çavdar ekmeği",        (259, 9,  48,   3)},
        {"simit",                (261,  9, 52,   3)},
        {"açma",                 (320,  7, 45,  13)},
        {"poğaça",               (310,  8, 38,  14)},
        {"börek",                (320,  8, 28,  19)},
        {"su böreği",            (290,  9, 26,  17)},
        {"peynirli börek",       (340, 12, 28,  20)},
        {"lor peyniri",          ( 98, 11,  3,   5)},
        {"beyaz peynir",         (264, 18,  3,  21)},
        {"kaşar peyniri",        (402, 25,  3,  32)},
        {"peynir",               (402, 25,  1,  33)},
        {"zeytin",               (115,  1,  6,  11)},
        {"bal",                  (304,  0, 82,   0)},
        {"reçel",                (250,  0, 65,   0)},
        {"fıstık ezmesi",        (588, 25, 20,  50)},
        {"tahin",                (595, 17, 21,  53)},
        {"tahin pekmez",         (450, 10, 55,  22)},
        {"granola",              (471, 10, 64,  20)},
        {"yulaf",                (389, 17, 66,   7)},
        {"yulaf ezmesi",         (389, 17, 66,   7)},
        {"mısır gevreği",        (379,  7, 84,   4)},
        {"müsli",                (363, 10, 69,   6)},

        // ── SÜT ÜRÜNLERİ ────────────────────────────────────────────
        {"süt",                  ( 61,  3,  5,   3)},
        {"tam yağlı süt",        ( 61,  3,  5,   3)},
        {"yağsız süt",           ( 34,  3,  5,   0)},
        {"yoğurt",               ( 59,  3,  4,   3)},
        {"light yoğurt",         ( 40,  4,  5,   0)},
        {"ayran",                ( 40,  3,  4,   1)},
        {"kefir",                ( 61,  3,  5,   3)},
        {"çiğ köfte",            (130,  4, 22,   3)},

        // ── ET & TAVUK & BALIK ──────────────────────────────────────
        {"tavuk göğsü",          (165, 31,  0,   4)},
        {"tavuk",                (165, 31,  0,   4)},
        {"izgara tavuk",         (165, 31,  0,   4)},
        {"fırın tavuk",          (190, 29,  0,   8)},
        {"tavuk but",            (215, 26,  0,  12)},
        {"tavuk kanat",          (290, 27,  0,  19)},
        {"kırmızı et",           (250, 26,  0,  17)},
        {"dana kıyma",           (215, 23,  0,  13)},
        {"kuzu eti",             (294, 25,  0,  21)},
        {"biftek",               (271, 26,  0,  18)},
        {"köfte",                (195, 15,  8,  12)},
        {"izgara köfte",         (180, 16,  4,  11)},
        {"kavurma",              (320, 22,  2,  25)},
        {"döner",                (290, 20, 18,  15)},
        {"kebap",                (250, 22,  5,  16)},
        {"adana kebap",          (270, 20,  8,  18)},
        {"urfa kebap",           (255, 21,  6,  17)},
        {"şiş kebap",            (230, 24,  3,  14)},
        {"lahmacun",             (185,  9, 25,   6)},
        {"pide",                 (280, 10, 40,   9)},
        {"balık",                (150, 28,  0,   5)},
        {"somon",                (208, 20,  0,  13)},
        {"alabalık",             (148, 20,  0,   7)},
        {"hamsi",                (131, 20,  0,   5)},
        {"levrek",               (124, 24,  0,   3)},
        {"çipura",               (143, 26,  0,   4)},
        {"ton balığı",           (144, 30,  0,   3)},
        {"karides",              ( 99, 24,  0,   1)},
        {"midye",                ( 86, 12,  4,   2)},

        // ── TAHIL & PİLAV & MAKARNA ─────────────────────────────────
        {"pirinç",               (130,  3, 28,   0)},
        {"pirinç pilavı",        (130,  3, 28,   0)},
        {"pilav",                (130,  3, 28,   0)},
        {"bulgur",               ( 83,  3, 18,   0)},
        {"bulgur pilavı",        ( 83,  3, 18,   0)},
        {"makarna",              (158,  6, 31,   1)},
        {"spagetti",             (158,  6, 31,   1)},
        {"erişte",               (155,  6, 30,   1)},
        {"mısır",                ( 86,  3, 19,   1)},
        {"patates",              ( 77,  2, 17,   0)},
        {"haşlanmış patates",    ( 77,  2, 17,   0)},
        {"kızartma",             (312,  3, 35,  17)},
        {"patates kızartması",   (312,  3, 35,  17)},
        {"tatlı patates",        ( 86,  2, 20,   0)},

        // ── SEBZE ────────────────────────────────────────────────────
        {"salata",               ( 15,  1,  3,   0)},
        {"yeşil salata",         ( 15,  1,  3,   0)},
        {"domates",              ( 18,  1,  4,   0)},
        {"salatalık",            ( 16,  1,  4,   0)},
        {"marul",                ( 15,  1,  3,   0)},
        {"brokoli",              ( 34,  3,  7,   0)},
        {"ıspanak",              ( 23,  3,  4,   0)},
        {"havuç",                ( 41,  1, 10,   0)},
        {"bezelye",              ( 81,  5, 14,   0)},
        {"fasulye",              ( 31,  2,  7,   0)},
        {"biber",                ( 31,  1,  7,   0)},
        {"kabak",                ( 17,  1,  3,   0)},
        {"patlıcan",             ( 25,  1,  6,   0)},
        {"mantar",               ( 22,  3,  3,   0)},
        {"soğan",                ( 40,  1,  9,   0)},
        {"sarımsak",             (149,  6, 33,   0)},

        // ── KURUBAKLAGIL ─────────────────────────────────────────────
        {"mercimek",             (116,  9, 20,   0)},
        {"kırmızı mercimek",     (116,  9, 20,   0)},
        {"yeşil mercimek",       (116,  9, 20,   0)},
        {"nohut",                (164,  9, 27,   3)},
        {"kuru fasulye",         (127,  9, 22,   1)},
        {"barbunya",             (127,  9, 22,   1)},
        {"soya fasulyesi",       (173, 17,  9,   9)},
        {"edamame",              (121, 11,  9,   5)},

        // ── ÇORBA ────────────────────────────────────────────────────
        {"çorba",                ( 70,  4,  8,   2)},
        {"mercimek çorbası",     ( 85,  5, 12,   2)},
        {"ezogelin çorbası",     ( 80,  5, 12,   2)},
        {"domates çorbası",      ( 55,  2,  8,   2)},
        {"tavuk çorbası",        ( 75,  6,  6,   3)},
        {"yayla çorbası",        ( 90,  5,  9,   4)},
        {"işkembe çorbası",      (110,  7,  3,   8)},

        // ── MEYVE ────────────────────────────────────────────────────
        {"muz",                  ( 89,  1, 23,   0)},
        {"elma",                 ( 52,  0, 14,   0)},
        {"portakal",             ( 47,  1, 12,   0)},
        {"çilek",                ( 32,  1,  8,   0)},
        {"karpuz",               ( 30,  1,  8,   0)},
        {"kavun",                ( 34,  1,  8,   0)},
        {"üzüm",                 ( 67,  1, 17,   0)},
        {"kiraz",                ( 50,  1, 12,   0)},
        {"şeftali",              ( 39,  1, 10,   0)},
        {"armut",                ( 57,  0, 15,   0)},
        {"kivi",                 ( 61,  1, 15,   0)},
        {"ananas",               ( 50,  1, 13,   0)},
        {"mango",                ( 60,  1, 15,   0)},
        {"avokado",              (160,  2,  9,  15)},
        {"hurma",                (282,  2, 75,   0)},
        {"incir",                ( 74,  1, 19,   0)},

        // ── KURUYEMIŞ ────────────────────────────────────────────────
        {"badem",                (579, 21, 22,  50)},
        {"ceviz",                (654, 15, 14,  65)},
        {"fındık",               (628, 15, 17,  61)},
        {"antep fıstığı",        (560, 20, 28,  45)},
        {"kaju",                 (553, 18, 30,  44)},
        {"yer fıstığı",          (567, 26, 16,  49)},
        {"kabak çekirdeği",      (446, 19, 54,  19)},
        {"ayçekirdeği",          (582, 21, 20,  51)},

        // ── FAST FOOD & HAZIR ────────────────────────────────────────
        {"pizza",                (266, 11, 33,  10)},
        {"burger",               (295, 17, 24,  14)},
        {"tavuk burger",         (270, 18, 26,  11)},
        {"hot dog",              (290, 11, 24,  17)},
        {"sandviç",              (250,  9, 30,  11)},
        {"tost",                 (280, 10, 32,  13)},
        {"dürüm",                (310, 16, 32,  13)},

        // ── TATLI & ATISTIRMALIK ─────────────────────────────────────
        {"çikolata",             (546,  5, 60,  31)},
        {"sütlü çikolata",       (535,  8, 59,  30)},
        {"bisküvi",              (480,  6, 68,  20)},
        {"kek",                  (380,  5, 55,  16)},
        {"kurabiye",             (450,  5, 65,  19)},
        {"baklava",              (429,  6, 52,  22)},
        {"sütlaç",               (130,  4, 23,   3)},
        {"dondurma",             (207,  4, 24,  11)},
        {"gözleme",              (230,  7, 32,   9)},

        // ── İÇECEK ───────────────────────────────────────────────────
        {"kahve",                (  2,  0,  0,   0)},
        {"sütlü kahve",          ( 50,  2,  5,   2)},
        {"çay",                  (  1,  0,  0,   0)},
        {"meyve suyu",           ( 46,  0, 11,   0)},
        {"portakal suyu",        ( 45,  1, 10,   0)},
        {"maden suyu",           (  0,  0,  0,   0)},
        {"smoothie",             (100,  2, 20,   1)},
        {"protein shake",        (120, 25,  5,   2)},
        {"zeytinyağı",           (884,  0,  0, 100)},

        // ── TÜRK MUTFAĞI YEMEKLER ────────────────────────────────────
        {"dolma",                (140,  5, 16,   6)},
        {"sarma",                (130,  5, 15,   6)},
        {"karnıyarık",           (210,  8, 12,  15)},
        {"imam bayıldı",         (185,  3, 14,  13)},
        {"musakka",              (230, 10, 15,  15)},
        {"türlü",                (120,  4, 15,   5)},
        {"etli güveç",           (200, 15, 10,  11)},
        {"zeytinyağlı",          (150,  3, 14,   9)},
        {"mücver",               (180,  7, 18,   9)},
        {"cacık",                ( 40,  2,  4,   2)},
        {"haydari",              ( 80,  4,  4,   6)},
        {"humus",                (166,  8, 14,   9)},
        {"ezme",                 ( 45,  2,  6,   2)},
        {"soslu köfte",          (230, 16, 10,  14)},
        {"izmir köfte",          (220, 15,  9,  14)},
        {"hünkar beğendi",       (270, 14, 16,  17)},
        {"kuru fasulye yemeği",  (150, 10, 22,   3)},
        {"nohut yemeği",         (170, 10, 24,   4)},
        {"tarhana çorbası",      ( 95,  5, 14,   3)},

        // ── SPOR & FİTNES ────────────────────────────────────────────
        {"protein bar",          (220, 20, 22,   7)},
        {"enerji barı",          (180,  5, 35,   4)},
        {"bcaa",                 (  5,  1,  0,   0)},
        {"kreatin",              (  0,  0,  0,   0)},
        {"yulaf proteini",       (350, 20, 55,   5)},
    };

            int kalori = 0; double protein = 0, karb = 0, yag = 0; bool bulundu = false;

            // Tam eşleşme
            if (db.TryGetValue(ad, out var v))
            { kalori = v.kal; protein = v.p; karb = v.k; yag = v.y; bulundu = true; }
            else
            {
                // Kısmi eşleşme — en uzun anahtarı bul (daha doğru sonuç)
                string enUzunEslesen = "";
                foreach (var kvp in db)
                {
                    if ((ad.Contains(kvp.Key) || kvp.Key.Contains(ad))
                        && kvp.Key.Length > enUzunEslesen.Length)
                    {
                        enUzunEslesen = kvp.Key;
                    }
                }
                if (enUzunEslesen != "")
                {
                    var deger = db[enUzunEslesen];
                    kalori = deger.kal; protein = deger.p; karb = deger.k; yag = deger.y;
                    bulundu = true;
                }
            }

            // Bilinmeyen yemek — ortalama değer
            if (!bulundu) { kalori = 200; protein = 10; karb = 25; yag = 7; }

            // Uyarı hesapla
            string uyari = "";
            int yeniToplam = buguneKadarAlinan + kalori;
            if (yeniToplam > gunlukHedef)
            {
                int asim = yeniToplam - gunlukHedef;
                uyari = $"⚠️ Günlük kalori hedefinizi {asim} kcal aşıyorsunuz! " +
                        $"(Hedef: {gunlukHedef} / Toplam: {yeniToplam} kcal)";
            }
            else if (yeniToplam > gunlukHedef * 0.9)
            {
                uyari = $"ℹ️ Hedefinize yaklaşıyorsunuz. " +
                        $"Kalan: {gunlukHedef - yeniToplam} kcal";
            }

            return (kalori, protein, karb, yag, uyari);
        }
    }
}