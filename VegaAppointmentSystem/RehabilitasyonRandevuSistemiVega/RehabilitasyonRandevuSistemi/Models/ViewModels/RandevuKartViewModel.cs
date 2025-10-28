namespace RehabilitasyonRandevuSistemi.Models.ViewModels;

/// <summary>
/// 🎫 Randevu Kart ViewModel
/// </summary>
public class RandevuKartViewModel
{
    public int Id { get; set; }
    public DateTime Baslangic { get; set; }
    public DateTime Bitis { get; set; }
    public string DanisanAdi { get; set; } = string.Empty;
    public string TerapistAdi { get; set; } = string.Empty;
    public string UzmanlikAlani { get; set; } = string.Empty;
    public string Durum { get; set; } = string.Empty;
    public bool GrupSeansiMi { get; set; }
    public string Renk { get; set; } = string.Empty;
    public decimal Ucret { get; set; }
    public string Notlar { get; set; } = string.Empty;
    
    // Ek Property'ler
    public string DurumAdi { get; set; } = string.Empty;
    public string DurumRengi { get; set; } = string.Empty;
    public string CssClass { get; set; } = string.Empty;
    public bool OdemeAlindi { get; set; }
    public string Not { get; set; } = string.Empty;
    public int GrupKatilimciSayisi { get; set; }
    public string SaatAraligi { get; set; } = string.Empty;
    public string UcretText { get; set; } = string.Empty;
    public int SureDakika { get; set; }
    public List<string> GrupKatilimciIsimleri { get; set; } = new();
    public string GrupKatilimciIsimleriText { get; set; } = string.Empty;
    public Models.Enums.RandevuDurumu RandevuDurumu { get; set; }
    public Models.Enums.RandevuTuru RandevuTuru { get; set; }
    public string UzmanlikAlaniKategorisi { get; set; } = string.Empty;
}
