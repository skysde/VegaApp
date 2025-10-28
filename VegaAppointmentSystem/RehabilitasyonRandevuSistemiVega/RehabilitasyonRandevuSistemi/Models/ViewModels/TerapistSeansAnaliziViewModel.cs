namespace RehabilitasyonRandevuSistemi.Models.ViewModels;

/// <summary>
/// 📊 Terapist seans analizi için ViewModel
/// </summary>
public class TerapistSeansAnaliziViewModel
{
    public int TerapistId { get; set; }
    public string TerapistAdi { get; set; } = string.Empty;
    public string AdSoyad { get; set; } = string.Empty;
    public string UzmanlikAlani { get; set; } = string.Empty;
    public string Telefon { get; set; } = string.Empty;
    public string PerformansSeviyesi { get; set; } = string.Empty;
    public string YogunlukDurumu { get; set; } = string.Empty;
    
    // Seans istatistikleri
    public int ToplamSeans { get; set; }
    public int ToplamSeansSayisi { get; set; }
    public int TamamlananSeans { get; set; }
    public int ToplamDanisanSayisi { get; set; }
    public double GenelKatilimOrani { get; set; }
    public double OrtalamaKatilim { get; set; }
    public double OrtalamaGunlukSeans { get; set; }
    public double VerimlilikPuani { get; set; }
    public int Siralama { get; set; }
    public int ToplamTerapistSayisi { get; set; }
    public double OrtalamaFark { get; set; }
    
    // Tarih bilgileri
    public DateTime Baslangic { get; set; }
    public DateTime Bitis { get; set; }
    public DateTime SonSeansTarihi { get; set; }
    public DateTime IlkSeansTarihi { get; set; }
    public double? OrtalamaDegerlendirme { get; set; }
    
    // Dağılım bilgileri
    public Dictionary<string, int> GunlereDagilim { get; set; } = new();
    public Dictionary<string, int> SaatlereDagilim { get; set; } = new();
    public string EnYogunGun { get; set; } = string.Empty;
    public string EnPopulerSeansSaati { get; set; } = string.Empty;
    
    // Devamsızlık ve katılım
    public double DevamsizlikOrani { get; set; }
    public List<string> KritikUyarilar { get; set; } = new();
    public List<string> DusukKatilimliDanisan { get; set; } = new();
    public List<string> YuksekKatilimliDanisan { get; set; } = new();
    public List<string> Oneriler { get; set; } = new();
    
    // Genel istatistikler
    public double GenelOrtalamaKatilim { get; set; }
    public decimal ToplamGelir { get; set; }
    
    // Eksik property'ler
    public int GelmediSeans { get; set; }
    public int IptalSeans { get; set; }
    public Dictionary<string, int> AylikSeansTrendi { get; set; } = new();
    public string Email { get; set; } = string.Empty;
    public bool AktifMi { get; set; } = true;
    public DateTime? IseBaslamaTarihi { get; set; }
    public double IptalOrani { get; set; }
    public double TamamlanmaOrani { get; set; }
    public int AktifDanisanSayisi { get; set; }
    public double OrtalamaHaftalikSeans { get; set; }
    public double OrtalamaDanisanBasinaSeans { get; set; }
    public decimal TahsilEdilen { get; set; }
    public decimal BekleyenTahsilat { get; set; }
    public decimal OrtalamaSeasUcreti { get; set; }
    public List<DanisanKatilimItem> DanisanPerformansListesi { get; set; } = new();
    public Dictionary<string, int> DurumDagilimi { get; set; } = new();
}