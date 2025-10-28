using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using RehabilitasyonRandevuSistemi.Models.Base;

namespace RehabilitasyonRandevuSistemi.Models;

/// <summary>
/// 👥 Danışan-Doktor ilişkisi için ara tablo modeli
/// Bir danışan birden fazla doktor tarafından takip edilebilir
/// </summary>
public class DanisanDoktor : AuditableEntity
{
    // 🔗 İlişki Alanları
    [Required(ErrorMessage = "Danışan seçilmelidir.")]
    [Display(Name = "Danışan")]
    public int DanisanId { get; set; }

    [ForeignKey(nameof(DanisanId))]
    public virtual Danisan Danisan { get; set; } = null!;

    [Required(ErrorMessage = "Doktor seçilmelidir.")]
    [Display(Name = "Doktor")]
    public int DoktorId { get; set; }

    [ForeignKey(nameof(DoktorId))]
    public virtual Doktor Doktor { get; set; } = null!;

    // 📅 Takip Tarihleri
    [Required(ErrorMessage = "Başlangıç tarihi zorunludur.")]
    [DataType(DataType.Date)]
    [Display(Name = "Başlangıç Tarihi")]
    public DateTime BaslangicTarihi { get; set; } = DateTime.Today;

    [DataType(DataType.Date)]
    [Display(Name = "Bitiş Tarihi")]
    public DateTime? BitisTarihi { get; set; }

    // 📝 Takip Notları
    [MaxLength(1000)]
    [Display(Name = "Takip Notu")]
    public string? TakipNotu { get; set; }

    [MaxLength(500)]
    [Display(Name = "Özel Notlar")]
    public string? OzelNotlar { get; set; }

    // ✅ Aktiflik
    [Display(Name = "Aktif mi?")]
    public new bool AktifMi { get; set; } = true;

    // NotMapped Properties
    [NotMapped]
    public string DanisanAdi => Danisan?.AdSoyad ?? "";

    [NotMapped]
    public string DoktorAdi => Doktor?.AdSoyad ?? "";

    [NotMapped]
    public bool HalaTakipEdiliyor => BitisTarihi == null;

    [NotMapped]
    public string TakipSuresi
    {
        get
        {
            var bitis = BitisTarihi ?? DateTime.Today;
            var sure = bitis - BaslangicTarihi;
            return $"{(int)sure.TotalDays} gün";
        }
    }
}
