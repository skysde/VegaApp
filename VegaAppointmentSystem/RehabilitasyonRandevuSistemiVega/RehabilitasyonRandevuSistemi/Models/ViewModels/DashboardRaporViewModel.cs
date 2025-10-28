namespace RehabilitasyonRandevuSistemi.Models.ViewModels;

/// <summary>
/// 📊 Dashboard Rapor ViewModel - Geliştirilmiş
/// </summary>
public class DashboardRaporViewModel
{
    // Temel İstatistikler
    public int ToplamDanisan { get; set; }
    public int ToplamTerapist { get; set; }
    public int BugunkuRandevu { get; set; }
    public int BuAyRandevu { get; set; }
    public decimal BuAyGelir { get; set; }
    public DateTime GuncellemeZamani { get; set; }
    
    // Yeni KPI'lar
    public int BuHaftaRandevu { get; set; }
    public decimal BuHaftaGelir { get; set; }
    public int AktifDanisan { get; set; }
    public int YeniDanisanBuAy { get; set; }
    public int TamamlananRandevuBuAy { get; set; }
    public decimal OrtalamaRandevuUcreti { get; set; }
    public decimal TahsilatOrani { get; set; }
    
    // Trend Verileri
    public decimal GelirArtisOrani { get; set; }
    public decimal RandevuArtisOrani { get; set; }
    public decimal DanisanArtisOrani { get; set; }
    
    // Durum Dağılımı
    public Dictionary<string, int> RandevuDurumDagilimi { get; set; } = new();
    public Dictionary<string, decimal> TerapistGelirDagilimi { get; set; } = new();
    
    // Haftalık Trend
    public List<GunlukIstatistik> HaftalikTrend { get; set; } = new();
}

/// <summary>
/// 📈 Günlük İstatistik Modeli
/// </summary>
public class GunlukIstatistik
{
    public DateTime Tarih { get; set; }
    public int RandevuSayisi { get; set; }
    public decimal Gelir { get; set; }
    public int DanisanSayisi { get; set; }
}
