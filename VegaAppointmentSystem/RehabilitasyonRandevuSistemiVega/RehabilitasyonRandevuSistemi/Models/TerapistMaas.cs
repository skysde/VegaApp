using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using RehabilitasyonRandevuSistemi.Models.Enums;
using RehabilitasyonRandevuSistemi.Models.Base;

namespace RehabilitasyonRandevuSistemi.Models;

/// <summary>
/// 💰 Terapist maaş kayıtları için model sınıfı
/// </summary>
public class TerapistMaas : AuditableEntity
{

    [Required]
    public int TerapistId { get; set; }

    [Required]
    [Column(TypeName = "decimal(10,2)")]
    public decimal Miktar { get; set; }

    [Required]
    public DateTime OdemeTarihi { get; set; }

    [Required]
    [StringLength(20)]
    public string Donem { get; set; } = string.Empty; // 2024-01, 2024-02, vs.

    [Display(Name = "Ödeme Şekli")]
    public OdemeSekli? OdemeSekli { get; set; }

    public bool OdendiMi { get; set; } = false;

    [StringLength(500)]
    public string? Aciklama { get; set; }

    [StringLength(500)]
    public string? Not { get; set; }

    // Audit Fields (moved to AuditableEntity)

    // Navigation Properties
    [ForeignKey("TerapistId")]
    public virtual Terapist Terapist { get; set; } = null!;

    [ForeignKey("OlusturanKullaniciId")]
    public new virtual Kullanici? OlusturanKullanici { get; set; }

    [ForeignKey("GuncelleyenKullaniciId")]
    public new virtual Kullanici? GuncelleyenKullanici { get; set; }
}
