namespace RehabilitasyonRandevuSistemi.Models.ViewModels;

/// <summary>
/// 📅 Seans geçmişi öğesi için ViewModel
/// </summary>
public class SeansGecmisiItem
{
    public int Id { get; set; }
    public DateTime Tarih { get; set; }
    public string Durum { get; set; } = string.Empty;
    public decimal? Ucret { get; set; }
    public bool OdemeAlindi { get; set; }
    public string Not { get; set; } = string.Empty;
    public string DurumRengi { get; set; } = string.Empty;
    public string DurumIkon { get; set; } = string.Empty;
    public string TerapistAdi { get; set; } = string.Empty;
    public string UzmanlikAlani { get; set; } = string.Empty;
    public bool GrupSeansiMi { get; set; }
    public int KatilimciSayisi { get; set; }
    public string Saat { get; set; } = string.Empty;
}
