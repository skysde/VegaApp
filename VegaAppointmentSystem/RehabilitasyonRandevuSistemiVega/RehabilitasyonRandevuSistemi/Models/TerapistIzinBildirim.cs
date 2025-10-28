using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using RehabilitasyonRandevuSistemi.Models.Base;

namespace RehabilitasyonRandevuSistemi.Models;

/// <summary>
/// 🔔 Terapist izin bildirimleri için model sınıfı
/// İzin eklendiğinde etkilenen randevular için otomatik bildirim oluşturulur
/// </summary>
public class TerapistIzinBildirim : AuditableEntity
{
    [Required]
    public int TerapistId { get; set; }

    [Required]
    public int EtkilenenRandevuSayisi { get; set; }

    [Required]
    [Display(Name = "İzin Başlangıç Tarihi")]
    public DateTime IzinBaslangic { get; set; }

    [Required]
    [Display(Name = "İzin Bitiş Tarihi")]
    public DateTime IzinBitis { get; set; }

    [Required]
    [StringLength(1000)]
    [Display(Name = "Bildirim Mesajı")]
    public string Mesaj { get; set; } = string.Empty;

    [Display(Name = "Okundu mu?")]
    public bool Okundu { get; set; } = false;

    [Display(Name = "Okunma Tarihi")]
    public DateTime? OkunmaTarihi { get; set; }

    [StringLength(500)]
    [Display(Name = "Ek Notlar")]
    public string? EkNotlar { get; set; }

    // Navigation Properties
    [ForeignKey("TerapistId")]
    public virtual Terapist Terapist { get; set; } = null!;

    [ForeignKey("OlusturanKullaniciId")]
    public new virtual Kullanici? OlusturanKullanici { get; set; }

    [ForeignKey("GuncelleyenKullaniciId")]
    public new virtual Kullanici? GuncelleyenKullanici { get; set; }

    // NotMapped Properties
    [NotMapped]
    public string TerapistAdi => Terapist?.AdSoyad ?? "";

    [NotMapped]
    public string IzinTarihAraligi => $"{IzinBaslangic:dd.MM.yyyy} - {IzinBitis:dd.MM.yyyy}";

    [NotMapped]
    public string OkunmaDurumu => Okundu ? "Okundu" : "Okunmadı";

    [NotMapped]
    public string OkunmaDurumuBadgeClass => Okundu ? "badge bg-success" : "badge bg-warning";

    [NotMapped]
    public string OkunmaDurumuIcon => Okundu ? "fas fa-check-circle" : "fas fa-clock";

    [NotMapped]
    public bool AcilMi => EtkilenenRandevuSayisi > 5; // 5'ten fazla randevu etkileniyorsa acil

    [NotMapped]
    public string AcilDurumu => AcilMi ? "Acil" : "Normal";

    [NotMapped]
    public string AcilDurumuBadgeClass => AcilMi ? "badge bg-danger" : "badge bg-info";
}
