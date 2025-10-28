using System.ComponentModel.DataAnnotations;

namespace RehabilitasyonRandevuSistemi.Models.ViewModels;

/// <summary>
/// 📋 AGTE Basit Test Formu ViewModel
/// </summary>
public class AGTESimpleViewModel
{
    public int? Id { get; set; }

    [Required(ErrorMessage = "Danışan seçimi zorunludur.")]
    [Display(Name = "Danışan")]
    public int DanisanId { get; set; }

    [Required(ErrorMessage = "Terapist seçimi zorunludur.")]
    [Display(Name = "Terapist")]
    public int TerapistId { get; set; }

    [Required(ErrorMessage = "Test tarihi zorunludur.")]
    [Display(Name = "Test Tarihi")]
    [DataType(DataType.Date)]
    public DateTime TestTarihi { get; set; } = DateTime.Today;

    [Required(ErrorMessage = "Yaş (yıl) zorunludur.")]
    [Display(Name = "Yaş (Yıl)")]
    public int YasYil { get; set; }

    [Display(Name = "Notlar")]
    public string? Notlar { get; set; }

    [Display(Name = "Değerlendirmeler")]
    public string? Degerlendirmeler { get; set; }

    [Display(Name = "Çizim Verisi")]
    public string? CizimVerisi { get; set; }

    // Görüntüleme için
    public string DanisanAdi { get; set; } = string.Empty;
    public string TerapistAdi { get; set; } = string.Empty;
    public string DanisanYasi { get; set; } = string.Empty;
}
