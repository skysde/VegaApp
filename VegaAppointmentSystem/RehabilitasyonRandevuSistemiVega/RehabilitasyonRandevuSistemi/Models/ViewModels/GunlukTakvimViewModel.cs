namespace RehabilitasyonRandevuSistemi.Models.ViewModels;

/// <summary>
/// 📅 Günlük Takvim ViewModel
/// </summary>
public class GunlukTakvimViewModel
{
    public DateTime Tarih { get; set; }
    public DateTime SecilenTarih { get; set; }
    public string TarihEtiketi { get; set; } = string.Empty;
    public DateTime OncekiGun { get; set; }
    public DateTime SonrakiGun { get; set; }
    public List<TakvimItem> Randevular { get; set; } = new();
    public List<TakvimItem> GrupSeanslari { get; set; } = new();
    public List<TerapistGunlukProgramViewModel> TerapistProgramlari { get; set; } = new();
    public List<string> SaatSlotlari { get; set; } = new();
    public int ToplamRandevuSayisi { get; set; }
    public decimal ToplamGelir { get; set; }
    public DashboardOzetViewModel DashboardOzet { get; set; } = new();
}

/// <summary>
/// 📅 Takvim Item
/// </summary>
public class TakvimItem
{
    public int Id { get; set; }
    public DateTime Baslangic { get; set; }
    public DateTime Bitis { get; set; }
    public string DanisanAdi { get; set; } = string.Empty;
    public string TerapistAdi { get; set; } = string.Empty;
    public string UzmanlikAlani { get; set; } = string.Empty;
    public bool GrupSeansiMi { get; set; }
    public string Renk { get; set; } = string.Empty;
}
