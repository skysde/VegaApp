using System.ComponentModel.DataAnnotations;

namespace RehabilitasyonRandevuSistemi.Models.ViewModels;

/// <summary>
/// 👨‍👩‍👧‍👦 Aile toplantısı için ViewModel
/// </summary>
public class AileToplantisiViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Danışan seçimi zorunludur.")]
    [Display(Name = "Danışan")]
    public int DanisanId { get; set; }

    [Required(ErrorMessage = "Toplantı tarihi zorunludur.")]
    [DataType(DataType.Date)]
    [Display(Name = "Toplantı Tarihi")]
    public DateTime ToplantiTarihi { get; set; } = DateTime.Today;

    [Required(ErrorMessage = "Toplantı konusu zorunludur.")]
    [StringLength(200, ErrorMessage = "Toplantı konusu en fazla 200 karakter olabilir.")]
    [Display(Name = "Toplantı Konusu")]
    public string ToplantiKonusu { get; set; } = string.Empty;

    [Required(ErrorMessage = "Katılımcılar zorunludur.")]
    [StringLength(1000, ErrorMessage = "Katılımcılar en fazla 1000 karakter olabilir.")]
    [Display(Name = "Katılımcılar")]
    public string Katilimcilar { get; set; } = string.Empty;

    [Required(ErrorMessage = "Konuşulan konular zorunludur.")]
    [StringLength(2000, ErrorMessage = "Konuşulan konular en fazla 2000 karakter olabilir.")]
    [Display(Name = "Konuşulan Konular")]
    public string KonusulanKonular { get; set; } = string.Empty;

    [StringLength(1000, ErrorMessage = "Alınan kararlar en fazla 1000 karakter olabilir.")]
    [Display(Name = "Alınan Kararlar")]
    public string? AlinanKararlar { get; set; }

    [StringLength(1000, ErrorMessage = "Sonraki adımlar en fazla 1000 karakter olabilir.")]
    [Display(Name = "Sonraki Adımlar")]
    public string? SonrakiAdimlar { get; set; }

    [StringLength(500, ErrorMessage = "Notlar en fazla 500 karakter olabilir.")]
    [Display(Name = "Notlar")]
    public string? Notlar { get; set; }

    [Range(15, 300, ErrorMessage = "Toplantı süresi 15-300 dakika arasında olmalıdır.")]
    [Display(Name = "Toplantı Süresi (Dakika)")]
    public int? ToplantiSuresi { get; set; }

    [StringLength(100, ErrorMessage = "Toplantı yeri en fazla 100 karakter olabilir.")]
    [Display(Name = "Toplantı Yeri")]
    public string? ToplantiYeri { get; set; }

    // Navigation Properties
    public string? DanisanAdi { get; set; }
    public string? TerapistAdi { get; set; }

    // Dropdown listesi
    public List<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem>? Danisanlar { get; set; }
}
