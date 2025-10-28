namespace RehabilitasyonRandevuSistemi.Models.ViewModels;

/// <summary>
/// 👨‍⚕️ Terapist randevu istatistikleri
/// </summary>
public class TerapistRandevuIstatistik
{
    public int TerapistId { get; set; }
    public string TerapistAdi { get; set; } = string.Empty;
    public int ToplamRandevu { get; set; }
    public int Bireysel { get; set; }
    public int Grup { get; set; }
    public int Geldi { get; set; }
    public int Gelmedi { get; set; }
    public int Iptal { get; set; }
    public decimal ToplamUcret { get; set; }
    public decimal ToplamOdenen { get; set; }
    public decimal TamamlanmaOrani { get; set; }
    public decimal OrtalamaUcret { get; set; }
}
