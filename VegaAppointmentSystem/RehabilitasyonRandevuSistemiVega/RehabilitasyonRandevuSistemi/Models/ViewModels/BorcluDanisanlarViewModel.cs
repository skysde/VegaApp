using System.ComponentModel.DataAnnotations;

namespace RehabilitasyonRandevuSistemi.Models.ViewModels;

/// <summary>
/// 💰 Borçlu danışanlar raporu ViewModel
/// </summary>
public class BorcluDanisanlarViewModel
{
    public List<BorcluDanisanItem> BorcluDanisanlar { get; set; } = new();
    public decimal ToplamBorcTutari { get; set; }
    public int BorcluDanisanSayisi { get; set; }
}

/// <summary>
/// 💰 Borçlu danışan item
/// </summary>
public class BorcluDanisanItem
{
    public int DanisanId { get; set; }
    public string AdSoyad { get; set; } = string.Empty;
    public string? Telefon { get; set; }
    public decimal ToplamBorc { get; set; }
    public DateTime? SonOdemeTarihi { get; set; }
}
