using RehabilitasyonRandevuSistemi.Models;

namespace RehabilitasyonRandevuSistemi.Models.ViewModels;

/// <summary>
/// 💰 Finansal Rapor ViewModel
/// </summary>
public class FinansalRaporViewModel
{
    public DateTime BaslangicTarihi { get; set; }
    public DateTime BitisTarihi { get; set; }
    public List<Randevu> Randevular { get; set; } = new();
    public decimal ToplamGelir { get; set; }
    public decimal OdemeAlinan { get; set; }
    public decimal BekleyenOdeme { get; set; }
}
