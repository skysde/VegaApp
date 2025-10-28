namespace RehabilitasyonRandevuSistemi.Models.ViewModels;

/// <summary>
/// 👥 Danışan katılım öğesi için ViewModel
/// </summary>
public class DanisanKatilimItem
{
    public int DanisanId { get; set; }
    public string AdSoyad { get; set; } = string.Empty;
    public string KatilimDurumu { get; set; } = string.Empty;
    public int ToplamSeans { get; set; }
    public int Katildi { get; set; }
    public int Gelmedi { get; set; }
    public int Iptal { get; set; }
    public double KatilimOrani { get; set; }
    public string KatilimRengi { get; set; } = string.Empty;
    public DateTime? IlkSeans { get; set; }
    public DateTime? SonSeans { get; set; }
    public string TerapistAdi { get; set; } = string.Empty;
    public string UzmanlikAlani { get; set; } = string.Empty;
    public double PerformansPuani { get; set; }
    public string RiskSeviyesi { get; set; } = string.Empty;
}
