namespace RehabilitasyonRandevuSistemi.Models.ViewModels;

/// <summary>
/// 📊 Günlük randevu istatistikleri
/// </summary>
public class GunlukRandevuIstatistik
{
    public DateTime Tarih { get; set; }
    public int Toplam { get; set; }
    public int Bireysel { get; set; }
    public int Grup { get; set; }
    public int Geldi { get; set; }
    public int Gelmedi { get; set; }
    public int Iptal { get; set; }
    public decimal GunlukUcret { get; set; }
    public decimal GunlukOdenen { get; set; }
}
