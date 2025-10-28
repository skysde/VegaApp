using System.ComponentModel.DataAnnotations;

namespace RehabilitasyonRandevuSistemi.Models.ViewModels;

/// <summary>
/// 🔐 Kullanıcı oluşturma ve düzenleme için ViewModel
/// </summary>
public class KullaniciViewModel
{
    public int? Id { get; set; }

    [Required(ErrorMessage = "Kullanıcı adı zorunludur")]
    [StringLength(50, ErrorMessage = "Kullanıcı adı en fazla 50 karakter olabilir")]
    [Display(Name = "Kullanıcı Adı")]
    public string KullaniciAdi { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ad Soyad zorunludur")]
    [StringLength(100, ErrorMessage = "Ad Soyad en fazla 100 karakter olabilir")]
    [Display(Name = "Ad Soyad")]
    public string AdSoyad { get; set; } = string.Empty;


    [StringLength(100, MinimumLength = 6, ErrorMessage = "Şifre en az 6 karakter olmalıdır")]
    [DataType(DataType.Password)]
    [Display(Name = "Şifre")]
    public string? Sifre { get; set; }

    [Compare("Sifre", ErrorMessage = "Şifreler eşleşmiyor")]
    [DataType(DataType.Password)]
    [Display(Name = "Şifre Tekrarı")]
    public string? SifreTekrar { get; set; }

    [Required(ErrorMessage = "Rol seçimi zorunludur")]
    [Display(Name = "Rol")]
    public int RolId { get; set; }

    [Display(Name = "Aktif")]
    public bool AktifMi { get; set; } = true;

    // Navigation properties
    public string? RolAdi { get; set; }

    // Dropdown listesi
    public List<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem>? Roller { get; set; }
}
