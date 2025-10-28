namespace RehabilitasyonRandevuSistemi.Models.ViewModels;

/// <summary>
/// 📊 Danışan performans analizi için ViewModel
/// </summary>
public class DanisanPerformansViewModel
{
    public int DanisanId { get; set; }
    public string AdSoyad { get; set; } = string.Empty;
    public string TerapistAdi { get; set; } = string.Empty;
    public string UzmanlikAlani { get; set; } = string.Empty;
    public string Telefon { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int Yas { get; set; }
    public DateTime? DogumTarihi { get; set; }
    public DateTime? Baslangic { get; set; }
    public DateTime? Bitis { get; set; }
    public bool AktifMi { get; set; } = true;
    
    // Performans metrikleri
    public int ToplamSeans { get; set; }
    public int KatildiSeans { get; set; }
    public int GelmediSeans { get; set; }
    public int IptalSeans { get; set; }
    public double KatilimOrani { get; set; }
    public double DevamsizlikOrani { get; set; }
    public double IptalOrani { get; set; }
    public double PerformansPuani { get; set; }
    public string PerformansDurumu { get; set; } = string.Empty;
    public string RiskSeviyesi { get; set; } = string.Empty;
    
    // Finansal bilgiler
    public decimal ToplamUcret { get; set; }
    public decimal OdenenTutar { get; set; }
    public decimal KalanBakiye { get; set; }
    public decimal OrtalamaSeansUcreti { get; set; }
    
    // Tarih bilgileri
    public DateTime SonSeansTarihi { get; set; }
    public DateTime IlkSeansTarihi { get; set; }
    public double? OrtalamaDegerlendirme { get; set; }
    
    // Analiz verileri
    public List<string> AktifUyarilar { get; set; } = new();
    public List<string> Oneriler { get; set; } = new();
    public List<SeansGecmisiItem> SeansGecmisi { get; set; } = new();
    public Dictionary<string, int> AylikKatilimTrendi { get; set; } = new();
    public List<object> DurumDagilimi { get; set; } = new();
    
    // Eksik property'ler - View'larda kullanılan
    public int Katildi { get; set; }
    public int Gelmedi { get; set; }
    public int Iptal { get; set; }
    public DateTime? IlkSeans { get; set; }
    public DateTime? SonSeans { get; set; }
    
    // Sıralama
    public int Siralama { get; set; }
    public int ToplamDanisanSayisi { get; set; }
}
