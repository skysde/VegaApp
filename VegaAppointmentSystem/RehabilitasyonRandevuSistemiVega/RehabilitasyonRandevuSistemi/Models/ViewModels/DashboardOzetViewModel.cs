namespace RehabilitasyonRandevuSistemi.Models.ViewModels;

/// <summary>
/// 📊 Dashboard Özet ViewModel
/// </summary>
public class DashboardOzetViewModel
{
    // Genel İstatistikler
    public int ToplamDanisan { get; set; }
    public int ToplamTerapist { get; set; }
    public int ToplamRandevu { get; set; }
    public decimal ToplamGelir { get; set; }

    // Bugünkü İstatistikler
    public int BugunkuRandevu { get; set; }
    public int BugunkuGelenRandevu { get; set; }
    public decimal BugunkuGelir { get; set; }

    // Bu Hafta İstatistikler
    public int BuHaftaRandevu { get; set; }
    public int BuHaftaGelenRandevu { get; set; }
    public decimal BuHaftaGelir { get; set; }

    // Bu Ay İstatistikler
    public int BuAyRandevu { get; set; }
    public int BuAyGelenRandevu { get; set; }
    public decimal BuAyGelir { get; set; }

    // Oranlar
    public double GelmeOrani { get; set; }
    public double DolulukOrani { get; set; }
    
    // Ek Property'ler
    public int TamamlananRandevu { get; set; }
    public int IptalEdilenRandevu { get; set; }
    public int BugunkuRandevuSayisi { get; set; }
    public int HaftalikRandevuSayisi { get; set; }
    public int AktifDanisanSayisi { get; set; }
    public decimal HaftalikGelir { get; set; }
    public double TamamlanmaOrani { get; set; }
    
    // Ek Property'ler
    public int DegerlendirmeDanisanSayisi { get; set; }
    public int DevamliDanisanSayisi { get; set; }
    public int BuAyDegerlendirmeRandevuSayisi { get; set; }
    public int BuAyDevamliDanisanRandevuSayisi { get; set; }
    public int DegerlendirmeDanisanDonusturmeSayisi { get; set; }
}
