namespace RehabilitasyonRandevuSistemi.Models.ViewModels;

/// <summary>
/// 📈 Aylık trend öğesi için ViewModel
/// </summary>
public class AylikTrendItem
{
    public string Ay { get; set; } = string.Empty;
    public int KatilimSayisi { get; set; }
    public int ToplamSeans { get; set; }
    public double KatilimOrani { get; set; }
    public decimal ToplamGelir { get; set; }
    public int AktifDanisanSayisi { get; set; }
}
