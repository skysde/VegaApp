using System.ComponentModel.DataAnnotations;

namespace RehabilitasyonRandevuSistemi.Models.ViewModels;

/// <summary>
/// 🔐 Kullanıcının mevcut şifresini doğrulayarak yeni şifre belirlemesini sağlayan ViewModel.
/// </summary>
public class SifreDegistirViewModel
{
    /// <summary>
    /// 🔐 Mevcut (eski) şifre.
    /// </summary>
    [Required(ErrorMessage = "Mevcut şifre zorunludur.")]
    [DataType(DataType.Password)]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "Mevcut şifre en az 8 karakter olmalıdır.")]
    [Display(Name = "Mevcut şifre")]
    public string EskiSifre { get; set; } = string.Empty;

    /// <summary>
    /// 🔐 Yeni şifre.
    /// </summary>
    [Required(ErrorMessage = "Yeni şifre zorunludur.")]
    [DataType(DataType.Password)]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "Yeni şifre en az 8 karakter olmalıdır.")]
    [Display(Name = "Yeni şifre")]
    public string YeniSifre { get; set; } = string.Empty;

    /// <summary>
    /// 🔐 Yeni şifrenin doğrulaması (tekrar).
    /// </summary>
    [Required(ErrorMessage = "Yeni şifre tekrar zorunludur.")]
    [DataType(DataType.Password)]
    [Display(Name = "Yeni şifre (Tekrar)")]
    [Compare("YeniSifre", ErrorMessage = "Yeni şifreler eşleşmiyor.")]
    public string YeniSifreTekrar { get; set; } = string.Empty;
}
