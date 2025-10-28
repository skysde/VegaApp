using System.ComponentModel.DataAnnotations;

namespace RehabilitasyonRandevuSistemi.Models.ViewModels;

/// <summary>
/// 📊 Danışan seans katılım raporu ViewModel
/// </summary>
public class DanisanSeansKatilimViewModel
{
    [Display(Name = "Başlangıç Tarihi")]
    public DateTime Baslangic { get; set; } = DateTime.Today.AddDays(-30);

    [Display(Name = "Bitiş Tarihi")]
    public DateTime Bitis { get; set; } = DateTime.Today;

    [Display(Name = "Danışan")]
    public int? DanisanId { get; set; }

    public List<dynamic> Danisanlar { get; set; } = new();
    public Danisan? SeciliDanisan { get; set; }

    // Rapor verileri
    public int ToplamRandevu { get; set; }
    public int KatildigiSeans { get; set; }
    public int KatilmadigiSeans { get; set; }
    public int IptalEdilenSeans { get; set; }
    public double KatilimOrani { get; set; }
}
