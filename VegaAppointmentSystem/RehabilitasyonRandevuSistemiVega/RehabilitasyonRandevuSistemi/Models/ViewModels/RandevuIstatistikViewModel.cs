namespace RehabilitasyonRandevuSistemi.Models.ViewModels;

/// <summary>
/// 📊 Randevu İstatistikleri ViewModel
/// </summary>
public class RandevuIstatistikViewModel
{
    /// <summary>
    /// 📅 Toplam randevu sayısı
    /// </summary>
    public int ToplamRandevu { get; set; }

    /// <summary>
    /// ✅ Geldi randevu sayısı
    /// </summary>
    public int GeldiRandevu { get; set; }

    /// <summary>
    /// ❌ Gelmedi randevu sayısı
    /// </summary>
    public int GelmediRandevu { get; set; }

    /// <summary>
    /// 🚫 İptal randevu sayısı
    /// </summary>
    public int IptalRandevu { get; set; }

    /// <summary>
    /// 👤 Bireysel randevu sayısı
    /// </summary>
    public int BireyselRandevu { get; set; }

    /// <summary>
    /// 👥 Grup randevu sayısı
    /// </summary>
    public int GrupRandevu { get; set; }

    /// <summary>
    /// 💰 Toplam ücret
    /// </summary>
    public decimal ToplamUcret { get; set; }

    /// <summary>
    /// ✅ Ödeme alınan ücret
    /// </summary>
    public decimal OdemeAlinanUcret { get; set; }

    /// <summary>
    /// ⏳ Bekleyen ücret
    /// </summary>
    public decimal BekleyenUcret { get; set; }

    /// <summary>
    /// 📈 Geldi oranı
    /// </summary>
    public double GeldiOrani => ToplamRandevu > 0 ? (double)GeldiRandevu / ToplamRandevu * 100 : 0;

    /// <summary>
    /// 📈 Ödeme oranı
    /// </summary>
    public double OdemeOrani => ToplamUcret > 0 ? (double)(OdemeAlinanUcret / ToplamUcret) * 100 : 0;
}
