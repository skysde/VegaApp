using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using RehabilitasyonRandevuSistemi.Models.Base;

namespace RehabilitasyonRandevuSistemi.Models;

/// <summary>
/// 📝 Danışan terapist değişikliği log kayıtları
/// </summary>
public class DanisanTerapistDegisiklikLog : AuditableEntity
{
    [Required]
    public int DanisanId { get; set; }

    [Required]
    public int EskiTerapistId { get; set; }

    [Required]
    public int YeniTerapistId { get; set; }

    [Required]
    [StringLength(50)]
    [Display(Name = "Seçilen Seçenek")]
    public string Secenek { get; set; } = string.Empty; // "YeniTerapisteAktar" veya "EskiTerapistteDevam"

    [Required]
    [Display(Name = "Değişiklik Tarihi")]
    public DateTime DegisiklikTarihi { get; set; }

    [StringLength(500)]
    [Display(Name = "Değişiklik Notu")]
    public string? DegisiklikNotu { get; set; }

    [Display(Name = "Aktarılan Randevu Sayısı")]
    public int AktarilanRandevuSayisi { get; set; } = 0;

    [Display(Name = "İptal Edilen Randevu Sayısı")]
    public int IptalEdilenRandevuSayisi { get; set; } = 0;

    [Display(Name = "İşlem Başarılı mı?")]
    public bool Basarili { get; set; } = true;

    [StringLength(1000)]
    [Display(Name = "Hata Detayları")]
    public string? HataDetaylari { get; set; }

    // Navigation Properties
    [ForeignKey("DanisanId")]
    public virtual Danisan Danisan { get; set; } = null!;

    [ForeignKey("EskiTerapistId")]
    public virtual Terapist EskiTerapist { get; set; } = null!;

    [ForeignKey("YeniTerapistId")]
    public virtual Terapist YeniTerapist { get; set; } = null!;

    [ForeignKey("OlusturanKullaniciId")]
    public new virtual Kullanici? OlusturanKullanici { get; set; }

    [ForeignKey("GuncelleyenKullaniciId")]
    public new virtual Kullanici? GuncelleyenKullanici { get; set; }

    // NotMapped Properties
    [NotMapped]
    public string DanisanAdi => Danisan?.AdSoyad ?? "";

    [NotMapped]
    public string EskiTerapistAdi => EskiTerapist?.AdSoyad ?? "";

    [NotMapped]
    public string YeniTerapistAdi => YeniTerapist?.AdSoyad ?? "";

    [NotMapped]
    public string SecenekAdi => Secenek switch
    {
        "YeniTerapisteAktar" => "Yeni Terapiste Aktar",
        "EskiTerapistteDevam" => "Eski Terapistte Devam Et",
        _ => "Bilinmiyor"
    };

    [NotMapped]
    public string BasariliDurumu => Basarili ? "Başarılı" : "Başarısız";

    [NotMapped]
    public string BasariliDurumuBadgeClass => Basarili ? "badge bg-success" : "badge bg-danger";

    [NotMapped]
    public string BasariliDurumuIcon => Basarili ? "fas fa-check-circle" : "fas fa-times-circle";

    [NotMapped]
    public string ToplamEtkilenenRandevu => (AktarilanRandevuSayisi + IptalEdilenRandevuSayisi).ToString();

    [NotMapped]
    public bool HataVar => !Basarili || !string.IsNullOrEmpty(HataDetaylari);
}
