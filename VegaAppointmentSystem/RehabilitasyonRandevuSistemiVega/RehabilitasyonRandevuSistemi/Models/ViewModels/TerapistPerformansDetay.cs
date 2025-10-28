namespace RehabilitasyonRandevuSistemi.Models.ViewModels;

/// <summary>
/// 📊 Terapist performans detay analizi için ViewModel
/// </summary>
public class TerapistPerformansDetay
{
    public int TerapistId { get; set; }
    public string TerapistAdi { get; set; } = string.Empty;
    public string AdSoyad { get; set; } = string.Empty;
    public string UzmanlikAlani { get; set; } = string.Empty;
    public string Telefon { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public bool AktifMi { get; set; } = true;
    public DateTime? IseBaslamaTarihi { get; set; }
    
    // Performans metrikleri
    public int ToplamRandevu { get; set; }
    public int TamamlananRandevu { get; set; }
    public int IptalEdilenRandevu { get; set; }
    public double PerformansOrani { get; set; }
    public double TamamlanmaOrani { get; set; }
    public double IptalOrani { get; set; }
    public string PerformansSeviyesi { get; set; } = string.Empty;
    public string YogunlukDurumu { get; set; } = string.Empty;
    
    // Seans istatistikleri
    public int ToplamSeans { get; set; }
    public int TamamlananSeans { get; set; }
    public int GelmediSeans { get; set; }
    public int IptalSeans { get; set; }
    public double KatilimOrani { get; set; }
    public double DevamsizlikOrani { get; set; }
    public double OrtalamaKatilim { get; set; }
    public double OrtalamaGunlukSeans { get; set; }
    public double OrtalamaHaftalikSeans { get; set; }
    public double OrtalamaDanisanBasinaSeans { get; set; }
    
    // Danışan bilgileri
    public int ToplamDanisanSayisi { get; set; }
    public int AktifDanisanSayisi { get; set; }
    public List<string> DusukKatilimliDanisan { get; set; } = new();
    public List<string> YuksekKatilimliDanisan { get; set; } = new();
    
    // Finansal bilgiler
    public decimal ToplamGelir { get; set; }
    public decimal OrtalamaGelir { get; set; }
    public decimal TahsilEdilen { get; set; }
    public decimal BekleyenTahsilat { get; set; }
    public decimal OrtalamaSeasUcreti { get; set; }
    
    // Grup seans bilgileri
    public int GrupSeansiSayisi { get; set; }
    public int BireyselSeansSayisi { get; set; }
    
    // Tarih bilgileri
    public DateTime Baslangic { get; set; }
    public DateTime Bitis { get; set; }
    public DateTime SonSeansTarihi { get; set; }
    public DateTime IlkSeansTarihi { get; set; }
    public double? OrtalamaDegerlendirme { get; set; }
    
    // Analiz verileri
    public List<string> KritikUyarilar { get; set; } = new();
    public List<string> Oneriler { get; set; } = new();
    public List<object> DanisanPerformansListesi { get; set; } = new();
    public List<object> AylikSeansTrendi { get; set; } = new();
    public List<object> DurumDagilimi { get; set; } = new();
    public Dictionary<string, int> GunlereDagilim { get; set; } = new();
    public Dictionary<string, int> SaatlereDagilim { get; set; } = new();
    public string EnYogunGun { get; set; } = string.Empty;
    public string EnPopulerSeansSaati { get; set; } = string.Empty;
    
    // Sıralama
    public int Siralama { get; set; }
    public int ToplamTerapistSayisi { get; set; }
    public double GenelOrtalamaKatilim { get; set; }
    public double OrtalamaFark { get; set; }
    public double VerimlilikPuani { get; set; }
    
    // Eksik property'ler - RaporlamaService'den gelen veriler için
    public int BireyselRandevu { get; set; }
    public int GrupSeansi { get; set; }
    public int IptalRandevu { get; set; }
    public decimal OrtalamaRandevuUcreti { get; set; }
    public double CalismaSaati { get; set; }
    public decimal SaatlikGelir { get; set; }
    public int GrupSeansiKatilimciSayisi { get; set; }
    public decimal OrtalamaGrupSeansiKatilimci { get; set; }
    public int EnYuksekGunlukRandevu { get; set; }
    public int EnDusukGunlukRandevu { get; set; }
    public int AktifGunSayisi { get; set; }
    public double GunlukOrtalamaRandevu { get; set; }
    public double PerformansSkoru { get; set; }
}
