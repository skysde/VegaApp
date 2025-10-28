namespace RehabilitasyonRandevuSistemi.Models.ViewModels;

/// <summary>
/// 📊 Dashboard ViewModel - Ana sayfa için
/// </summary>
public class DashboardViewModel
{
    // Danışan İstatistikleri
    public int ToplamDanisan { get; set; }
    public int AktifDanisan { get; set; }
    public int BuAyYeniDanisan { get; set; }
    public int BuHaftaYeniDanisan { get; set; }

    // Terapist İstatistikleri
    public int ToplamTerapist { get; set; }
    public int AktifTerapistSayisi { get; set; }

    // Randevu İstatistikleri
    public int ToplamRandevu { get; set; }
    public int BugunkuRandevuSayisi { get; set; }
    public int BuHaftaRandevuSayisi { get; set; }
    public int BuAyRandevuSayisi { get; set; }

    // Finansal İstatistikler
    public decimal ToplamGelir { get; set; }
    public decimal BuAyGelir { get; set; }
    public decimal BuHaftaGelir { get; set; }
    public decimal BekleyenOdeme { get; set; }
    public decimal DolulukOrani { get; set; }
    
    // Ek İstatistikler
    public int AktifDanisanSayisi { get; set; }
    public int DegerlendirmeDanisanSayisi { get; set; }
    public int DevamliDanisanSayisi { get; set; }
    public int BuAyDegerlendirmeRandevuSayisi { get; set; }
    public int BuAyDevamliDanisanRandevuSayisi { get; set; }
    public int DegerlendirmeDanisanDonusturmeSayisi { get; set; }
    public DateTime GuncellemeZamani { get; set; }
}
