namespace RehabilitasyonRandevuSistemi.Models.ViewModels;

/// <summary>
/// 👨‍⚕️ Terapist Günlük Program ViewModel
/// </summary>
public class TerapistGunlukProgramViewModel
{
    public int TerapistId { get; set; }
    public string TerapistAdi { get; set; } = string.Empty;
    public string UzmanlikAlani { get; set; } = string.Empty;
    public DateTime Tarih { get; set; }
    public List<GunlukProgramItem> Programlar { get; set; } = new();
    public List<RandevuKartViewModel> Randevular { get; set; } = new();
    public int ToplamRandevuSayisi { get; set; }
    public decimal ToplamGelir { get; set; }
    public List<string> CalismaSaatleri { get; set; } = new();
}

/// <summary>
/// 📅 Günlük Program Item
/// </summary>
public class GunlukProgramItem
{
    public DateTime Baslangic { get; set; }
    public DateTime Bitis { get; set; }
    public string DanisanAdi { get; set; } = string.Empty;
    public string UzmanlikAlani { get; set; } = string.Empty;
    public bool GrupSeansiMi { get; set; }
}
