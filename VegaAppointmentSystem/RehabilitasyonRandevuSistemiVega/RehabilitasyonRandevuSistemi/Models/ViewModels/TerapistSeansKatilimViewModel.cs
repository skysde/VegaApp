using System.ComponentModel.DataAnnotations;

namespace RehabilitasyonRandevuSistemi.Models.ViewModels;

/// <summary>
/// 📊 Terapist seans katılım raporu ViewModel
/// </summary>
public class TerapistSeansKatilimViewModel
{
    [Display(Name = "Başlangıç Tarihi")]
    public DateTime Baslangic { get; set; } = DateTime.Today.AddDays(-30);

    [Display(Name = "Bitiş Tarihi")]
    public DateTime Bitis { get; set; } = DateTime.Today;

    [Display(Name = "Terapist")]
    public int? TerapistId { get; set; }

    public List<dynamic> Terapistler { get; set; } = new();
    public Terapist? SeciliTerapist { get; set; }

    // Rapor verileri
    public int ToplamSeans { get; set; }
    public int GerceklesenSeans { get; set; }
    public int IptalEdilenSeans { get; set; }
    public int DanisanGelmedi { get; set; }
    public double TamamlanmaOrani { get; set; }
}
