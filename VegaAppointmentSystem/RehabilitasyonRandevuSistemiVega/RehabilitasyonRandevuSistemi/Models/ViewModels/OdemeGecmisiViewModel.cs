using System.ComponentModel.DataAnnotations;

namespace RehabilitasyonRandevuSistemi.Models.ViewModels;

/// <summary>
/// 📊 Ödeme geçmişi raporu ViewModel
/// </summary>
public class OdemeGecmisiViewModel
{
    [Display(Name = "Başlangıç Tarihi")]
    public DateTime Baslangic { get; set; } = DateTime.Today.AddDays(-30);

    [Display(Name = "Bitiş Tarihi")]
    public DateTime Bitis { get; set; } = DateTime.Today;

    [Display(Name = "Danışan")]
    public int? DanisanId { get; set; }

    public List<dynamic> Danisanlar { get; set; } = new();
    public Danisan? SeciliDanisan { get; set; }
    public List<Odeme> OdemeGecmisi { get; set; } = new();
}
