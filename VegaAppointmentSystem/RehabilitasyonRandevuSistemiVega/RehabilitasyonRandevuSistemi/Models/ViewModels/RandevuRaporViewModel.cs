using RehabilitasyonRandevuSistemi.Models;

namespace RehabilitasyonRandevuSistemi.Models.ViewModels;

/// <summary>
/// 📈 Randevu Rapor ViewModel
/// </summary>
public class RandevuRaporViewModel
{
    public DateTime BaslangicTarihi { get; set; }
    public DateTime BitisTarihi { get; set; }
    public List<Randevu> Randevular { get; set; } = new();
    public int ToplamRandevu { get; set; }
    public decimal ToplamGelir { get; set; }
}