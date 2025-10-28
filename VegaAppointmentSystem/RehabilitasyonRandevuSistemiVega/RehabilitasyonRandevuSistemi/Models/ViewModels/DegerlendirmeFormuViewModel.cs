using System.ComponentModel.DataAnnotations;

namespace RehabilitasyonRandevuSistemi.Models.ViewModels;

/// <summary>
/// 📋 Değerlendirme formu ViewModel
/// </summary>
public class DegerlendirmeFormuViewModel : BaseViewModel
{
    [Required(ErrorMessage = "Danışan seçilmelidir.")]
    [Display(Name = "Danışan")]
    public int DanisanId { get; set; }

    [Required(ErrorMessage = "Terapist seçilmelidir.")]
    [Display(Name = "Terapist")]
    public int TerapistId { get; set; }

    [Required(ErrorMessage = "Değerlendirme tarihi girilmelidir.")]
    [Display(Name = "Değerlendirme Tarihi")]
    [DataType(DataType.Date)]
    public DateTime DegerlendirmeTarihi { get; set; } = DateTime.Today;

    [Required(ErrorMessage = "Değerlendirme türü seçilmelidir.")]
    [Display(Name = "Değerlendirme Türü")]
    public DegerlendirmeTuru DegerlendirmeTuru { get; set; }

    [Display(Name = "Gözlem Notları")]
    [MaxLength(2000, ErrorMessage = "Gözlem notları en fazla 2000 karakter olabilir.")]
    public string? GozlemNotlari { get; set; }

    [Display(Name = "Güçlü Yönler")]
    [MaxLength(1500, ErrorMessage = "Güçlü yönler en fazla 1500 karakter olabilir.")]
    public string? GucluYonler { get; set; }

    [Display(Name = "Gelişme Alanları")]
    [MaxLength(1500, ErrorMessage = "Gelişme alanları en fazla 1500 karakter olabilir.")]
    public string? GelismeAlanlari { get; set; }

    [Display(Name = "Öneriler ve Hedefler")]
    [MaxLength(1500, ErrorMessage = "Öneriler ve hedefler en fazla 1500 karakter olabilir.")]
    public string? OnerilerVeHedefler { get; set; }

    [Display(Name = "Aile Bilgilendirme")]
    [MaxLength(1000, ErrorMessage = "Aile bilgilendirme en fazla 1000 karakter olabilir.")]
    public string? AileBilgilendirme { get; set; }

    [Display(Name = "Sonraki Adımlar")]
    [MaxLength(1000, ErrorMessage = "Sonraki adımlar en fazla 1000 karakter olabilir.")]
    public string? SonrakiAdimlar { get; set; }

    [Display(Name = "Devamlı Danışan Olabilir Mi?")]
    public bool DevamliDanisanOlabilirMi { get; set; } = false;

    [Display(Name = "Devamlı Danışan Yapılma Tarihi")]
    [DataType(DataType.Date)]
    public DateTime? DevamliDanisanYapilmaTarihi { get; set; }

    [Display(Name = "Genel Değerlendirme Puanı")]
    [Range(1, 10, ErrorMessage = "Puan 1 ile 10 arasında olmalıdır.")]
    public int? GenelPuan { get; set; }

    [Display(Name = "Durum")]
    public DegerlendirmeDurumu Durum { get; set; } = DegerlendirmeDurumu.Tamamlandi;

    [Display(Name = "Ek Notlar")]
    [MaxLength(1000, ErrorMessage = "Ek notlar en fazla 1000 karakter olabilir.")]
    public string? EkNotlar { get; set; }

    // Navigation properties
    public Danisan? Danisan { get; set; }
    public Terapist? Terapist { get; set; }
}
