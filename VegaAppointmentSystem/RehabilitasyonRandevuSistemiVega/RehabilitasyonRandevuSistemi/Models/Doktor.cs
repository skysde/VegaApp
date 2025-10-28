using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using RehabilitasyonRandevuSistemi.Models.Base;

namespace RehabilitasyonRandevuSistemi.Models;

/// <summary>
/// 👨‍⚕️ Danışanları takip eden doktorlar için basitleştirilmiş model sınıfı
/// </summary>
public class Doktor : AuditableEntity
{
    // 👤 Temel Bilgiler
    [Required(ErrorMessage = "Ad Soyad zorunludur.")]
    [MaxLength(100)]
    [Display(Name = "Ad Soyad")]
    public string AdSoyad { get; set; } = string.Empty;

    [MaxLength(200)]
    [Display(Name = "Uzmanlık Alanı")]
    public string? UzmanlikAlani { get; set; }

    [MaxLength(200)]
    [Display(Name = "Hastane/Kurum")]
    public string? HastaneKurum { get; set; }

    // ✅ Aktiflik
    [Display(Name = "Aktif mi?")]
    public new bool AktifMi { get; set; } = true;

    // Navigation Properties
    public virtual ICollection<DanisanDoktor> DanisanDoktorlar { get; set; } = new List<DanisanDoktor>();
    public virtual ICollection<DoktorRaporu> DoktorRaporlari { get; set; } = new List<DoktorRaporu>();
}
