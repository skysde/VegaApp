using RehabilitasyonRandevuSistemi.Models;

namespace RehabilitasyonRandevuSistemi.Models.ViewModels;

/// <summary>
/// 👥 Danışan Rapor ViewModel
/// </summary>
public class DanisanRaporViewModel
{
    public DateTime BaslangicTarihi { get; set; }
    public DateTime BitisTarihi { get; set; }
    public List<Danisan> Danisanlar { get; set; } = new();
    public int ToplamDanisan { get; set; }
    public int AktifDanisan { get; set; }
}