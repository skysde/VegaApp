namespace RehabilitasyonRandevuSistemi.Models.ViewModels;

/// <summary>
/// 👥 Aile toplantısı katılımcısı için ViewModel
/// </summary>
public class AileToplantisiKatilimciViewModel
{
    public int Id { get; set; }
    public int AileToplantisiId { get; set; }
    public int DanisanId { get; set; }
    public string DanisanAdi { get; set; } = string.Empty;
    public string KatilimciTuru { get; set; } = string.Empty; // "Danışan", "Aile Üyesi", "Veli", vb.
    public bool KatildiMi { get; set; }
    public DateTime? KatilimTarihi { get; set; }
    public string? Not { get; set; }
    public string? Telefon { get; set; }
    public string? Email { get; set; }
    public DateTime OlusturmaTarihi { get; set; }
    public int OlusturanKullaniciId { get; set; }
    public string OlusturanKullaniciAdi { get; set; } = string.Empty;
}
