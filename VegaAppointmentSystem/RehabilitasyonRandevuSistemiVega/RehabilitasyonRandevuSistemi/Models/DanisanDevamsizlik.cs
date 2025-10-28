using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using RehabilitasyonRandevuSistemi.Models.Enums;
using RehabilitasyonRandevuSistemi.Models.Base;

namespace RehabilitasyonRandevuSistemi.Models;

/// <summary>
/// 👥 Danışan devamsızlık kayıtları için model sınıfı
/// </summary>
public class DanisanDevamsizlik : AuditableEntity
{

    [Required]
    public int DanisanId { get; set; }

    [Required]
    public DateTime Tarih { get; set; }

    [Required]
    [Display(Name = "Devamsızlık Türü")]
    public DevamsizlikTuru DevamsizlikTuru { get; set; }

    [StringLength(200)]
    public string? Aciklama { get; set; }

    public bool MazeretliMi { get; set; } = false;

    [StringLength(500)]
    public string? Not { get; set; }

    // Randevu ile ilişki (iptal edilen randevular için)
    public int? RandevuId { get; set; }

    // Audit Fields (moved to AuditableEntity)

    // Navigation Properties
    [ForeignKey("DanisanId")]
    public virtual Danisan Danisan { get; set; } = null!;

    [ForeignKey("RandevuId")]
    public virtual Randevu? Randevu { get; set; }

    [ForeignKey("OlusturanKullaniciId")]
    public new virtual Kullanici? OlusturanKullanici { get; set; }

    [ForeignKey("GuncelleyenKullaniciId")]
    public new virtual Kullanici? GuncelleyenKullanici { get; set; }
}
