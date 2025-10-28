using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using RehabilitasyonRandevuSistemi.Models.Base;

namespace RehabilitasyonRandevuSistemi.Models;

/// <summary>
/// 📋 Randevu aktarım log modeli
/// </summary>
public class RandevuAktarimLog : AuditableEntity
{
    [Required]
    [Display(Name = "Randevu")]
    public int RandevuId { get; set; }

    [ForeignKey(nameof(RandevuId))]
    public virtual Randevu Randevu { get; set; } = null!;

    [Required]
    [Display(Name = "Eski Terapist")]
    public int EskiTerapistId { get; set; }

    [ForeignKey(nameof(EskiTerapistId))]
    public virtual Terapist EskiTerapist { get; set; } = null!;

    [Required]
    [Display(Name = "Yeni Terapist")]
    public int YeniTerapistId { get; set; }

    [ForeignKey(nameof(YeniTerapistId))]
    public virtual Terapist YeniTerapist { get; set; } = null!;

    [Required]
    [Display(Name = "Aktaran Kullanıcı")]
    public int AktaranKullaniciId { get; set; }

    [ForeignKey(nameof(AktaranKullaniciId))]
    public virtual Kullanici AktaranKullanici { get; set; } = null!;

    [Required]
    [Display(Name = "Aktarım Tarihi")]
    public DateTime AktarimTarihi { get; set; } = DateTime.Now;

    [MaxLength(500)]
    [Display(Name = "Aktarım Notu")]
    public string? AktarimNotu { get; set; }

    [Display(Name = "Aktif mi?")]
    public new bool AktifMi { get; set; } = true;
}
