using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using RehabilitasyonRandevuSistemi.Models.Enums;
using RehabilitasyonRandevuSistemi.Models.Base;

namespace RehabilitasyonRandevuSistemi.Models;

/// <summary>
/// 🏥 Terapist izin kayıtları için model sınıfı
/// </summary>
public class TerapistIzin : AuditableEntity
{

    [Required]
    public int TerapistId { get; set; }

    [Required]
    public DateTime BaslangicTarihi { get; set; }

    [Required]
    public DateTime BitisTarihi { get; set; }

    [Required]
    [Display(Name = "İzin Türü")]
    public IzinTuru IzinTuru { get; set; }

    [StringLength(200)]
    public string? Aciklama { get; set; }

    [Required]
    [Display(Name = "İzin Durumu")]
    public IzinDurumu Durum { get; set; } = IzinDurumu.Aktif; // Direkt aktif, onay mekanizması kaldırıldı

    [NotMapped]
    public int GunSayisi => (BitisTarihi - BaslangicTarihi).Days + 1;

    [NotMapped]
    public string DurumAdi => Durum.ToDisplayString();

    [NotMapped]
    public string DurumBadgeClass => Durum.GetBadgeClass();

    [NotMapped]
    public string DurumIcon => Durum.GetIcon();

    [NotMapped]
    public string DurumColorCode => Durum.GetColorCode();

    // Audit Fields (moved to AuditableEntity)

    // Navigation Properties
    [ForeignKey("TerapistId")]
    public virtual Terapist Terapist { get; set; } = null!;

    [ForeignKey("OlusturanKullaniciId")]
    public new virtual Kullanici? OlusturanKullanici { get; set; }

    [ForeignKey("GuncelleyenKullaniciId")]
    public new virtual Kullanici? GuncelleyenKullanici { get; set; }
}
