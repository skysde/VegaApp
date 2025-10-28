using System.ComponentModel.DataAnnotations;

namespace RehabilitasyonRandevuSistemi.Models.ViewModels;

/// <summary>
/// 🎭 Rol ViewModel
/// </summary>
public class RolViewModel : BaseViewModel
{
    /// <summary>
    /// 📝 Rol adı
    /// </summary>
    [Required(ErrorMessage = "Rol adı zorunludur")]
    [StringLength(50, ErrorMessage = "Rol adı en fazla 50 karakter olabilir")]
    [Display(Name = "Rol Adı")]
    public string Ad { get; set; } = string.Empty;

    /// <summary>
    /// 📝 Açıklama
    /// </summary>
    [StringLength(200, ErrorMessage = "Açıklama en fazla 200 karakter olabilir")]
    [Display(Name = "Açıklama")]
    public string? Aciklama { get; set; }

    /// <summary>
    /// 🎯 Yetkiler
    /// </summary>
    [Display(Name = "Yetkiler")]
    public List<string> Yetkiler { get; set; } = new();
} 