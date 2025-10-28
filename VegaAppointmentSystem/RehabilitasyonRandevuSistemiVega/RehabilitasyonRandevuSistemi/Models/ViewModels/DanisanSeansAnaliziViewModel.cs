namespace RehabilitasyonRandevuSistemi.Models.ViewModels;

/// <summary>
/// 📊 Danışan seans analizi için ViewModel
/// </summary>
public class DanisanSeansAnaliziViewModel
{
    public int DanisanId { get; set; }
    public string AdSoyad { get; set; } = string.Empty;
    public string TerapistAdi { get; set; } = string.Empty;
    public string Telefon { get; set; } = string.Empty;
    public int Yas { get; set; }
    public DateTime? Baslangic { get; set; }
    public DateTime? Bitis { get; set; }
    
    // Seans istatistikleri
    public int ToplamSeans { get; set; }
    public int ToplamSeansSayisi { get; set; }
    public int KatildiSeans { get; set; }
    public int GelmediSeans { get; set; }
    public int IptalSeans { get; set; }
    public double KatilimOrani { get; set; }
    public double DuzenlilikPuani { get; set; }
    public string PerformansDurumu { get; set; } = string.Empty;
    public string RiskSeviyesi { get; set; } = string.Empty;
    
    // Sıralama ve karşılaştırma
    public int Siralama { get; set; }
    public int ToplamDanisanSayisi { get; set; }
    
    // Uyarılar ve öneriler
    public List<string> AktifUyarilar { get; set; } = new();
    public List<string> Oneriler { get; set; } = new();
    
    // Finansal bilgiler
    public decimal ToplamUcret { get; set; }
    public decimal OdenenTutar { get; set; }
    public decimal KalanBakiye { get; set; }
    
    // Seans geçmişi
    public List<SeansGecmisiItem> SeansGecmisi { get; set; } = new();
    public Dictionary<string, int> AylikKatilimTrendi { get; set; } = new();
    
    // Tarih bilgileri
    public DateTime? SonSeansTarihi { get; set; }
    public DateTime? IlkSeansTarihi { get; set; }
    public double? OrtalamaDegerlendirme { get; set; }
    
    // Eksik property'ler
    public DateTime? DogumTarihi { get; set; }
    public string Email { get; set; } = string.Empty;
    public bool AktifMi { get; set; } = true;
    public double DevamsizlikOrani { get; set; }
    public double IptalOrani { get; set; }
    public double OrtalamaHaftalikSeans { get; set; }
    public double OrtalamaKatilim { get; set; }
    public double GenelOrtalamaKatilim { get; set; }
    public Dictionary<string, int> DurumDagilimi { get; set; } = new();
    public Dictionary<string, int> UzmanlikAlaniDagilim { get; set; } = new();
}