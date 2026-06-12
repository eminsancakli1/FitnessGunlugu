using Microsoft.ML.Data;

namespace FitnessGunlugu.MLModels
{
    public class KaloriGirdisi
    {
        [LoadColumn(0)] public float AgirlikKg { get; set; }
        [LoadColumn(1)] public float SetSayisi { get; set; }
        [LoadColumn(2)] public float TekrarSayisi { get; set; }
        [LoadColumn(3)] public float SureDakika { get; set; }
        [LoadColumn(4)] public float FormPuani { get; set; }
        [LoadColumn(5)] public float YakilanKalori { get; set; }
    }

    public class KaloriTahmini
    {
        [ColumnName("Score")]
        public float YakilanKalori { get; set; }
    }

    public class OnerGirdisi
    {
        [LoadColumn(0)] public float Kilo { get; set; }
        [LoadColumn(1)] public float HedefKodu { get; set; }
        [LoadColumn(2)] public float BolgeKodu { get; set; }
        [LoadColumn(3)] public float EgzersizKodu { get; set; }
    }

    public class OnerTahmini
    {
        [ColumnName("Score")]
        public float EgzersizKodu { get; set; }
    }
}