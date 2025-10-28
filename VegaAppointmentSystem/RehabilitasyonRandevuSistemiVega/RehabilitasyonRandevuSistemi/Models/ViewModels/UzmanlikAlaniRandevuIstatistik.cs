namespace RehabilitasyonRandevuSistemi.Models.ViewModels;

/// <summary>
/// 🎯 Uzmanlık alanı randevu istatistikleri
/// </summary>
public class UzmanlikAlaniRandevuIstatistik
{
    public int UzmanlikAlaniId { get; set; }
    public string UzmanlikAlani { get; set; } = string.Empty;
    public int ToplamRandevu { get; set; }
    public int Bireysel { get; set; }
    public int Grup { get; set; }
    public int Geldi { get; set; }
    public int Gelmedi { get; set; }
    public int Iptal { get; set; }
    public decimal ToplamUcret { get; set; }
    public decimal ToplamOdenen { get; set; }
    public double TamamlanmaOrani { get; set; }
    public decimal OrtalamaUcret { get; set; }
}
