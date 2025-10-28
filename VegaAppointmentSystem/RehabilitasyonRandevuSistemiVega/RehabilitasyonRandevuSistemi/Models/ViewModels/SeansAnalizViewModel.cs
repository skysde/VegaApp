using RehabilitasyonRandevuSistemi.Models;

namespace RehabilitasyonRandevuSistemi.Models.ViewModels;

/// <summary>
/// 🎯 Seans Analiz ViewModel
/// </summary>
public class SeansAnalizViewModel
{
    public DateTime BaslangicTarihi { get; set; }
    public DateTime BitisTarihi { get; set; }
    public List<Randevu> Randevular { get; set; } = new();
    public int ToplamSeans { get; set; }
    public int TamamlananSeans { get; set; }
    public decimal ToplamGelir { get; set; }
}
