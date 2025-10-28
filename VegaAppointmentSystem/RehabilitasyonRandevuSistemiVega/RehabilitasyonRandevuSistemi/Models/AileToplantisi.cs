using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RehabilitasyonRandevuSistemi.Models;

/// <summary>
/// 👨‍👩‍👧‍👦 Aile toplantıları için model sınıfı
/// </summary>
public class AileToplantisi
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int DanisanId { get; set; }

    [Required]
    [DataType(DataType.Date)]
    [Display(Name = "Toplantı Tarihi")]
    public DateTime ToplantiTarihi { get; set; }

    [Required]
    [StringLength(200)]
    [Display(Name = "Toplantı Konusu")]
    public string ToplantiKonusu { get; set; } = string.Empty;

    [Required]
    [StringLength(1000)]
    [Display(Name = "Katılımcılar")]
    public string Katilimcilar { get; set; } = string.Empty; // Anne, Baba, Veli, vs.

    [Required]
    [StringLength(2000)]
    [Display(Name = "Konuşulan Konular")]
    public string KonusulanKonular { get; set; } = string.Empty;

    [StringLength(1000)]
    [Display(Name = "Alınan Kararlar")]
    public string? AlinanKararlar { get; set; }

    [StringLength(1000)]
    [Display(Name = "Sonraki Adımlar")]
    public string? SonrakiAdimlar { get; set; }

    [StringLength(500)]
    [Display(Name = "Notlar")]
    public string? Notlar { get; set; }

    [Display(Name = "Toplantı Süresi (Dakika)")]
    [Range(15, 300, ErrorMessage = "Toplantı süresi 15-300 dakika arasında olmalıdır.")]
    public int? ToplantiSuresi { get; set; }

    [Display(Name = "Toplantı Yeri")]
    [StringLength(100)]
    public string? ToplantiYeri { get; set; }

    // Audit Fields
    public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;
    public DateTime? GuncellemeTarihi { get; set; }
    public int? OlusturanKullaniciId { get; set; }
    public int? GuncelleyenKullaniciId { get; set; }
    public bool AktifMi { get; set; } = true;

    // Navigation Properties
    [ForeignKey("DanisanId")]
    public virtual Danisan Danisan { get; set; } = null!;

    [ForeignKey("OlusturanKullaniciId")]
    public virtual Kullanici? OlusturanKullanici { get; set; }

    [ForeignKey("GuncelleyenKullaniciId")]
    public virtual Kullanici? GuncelleyenKullanici { get; set; }

    // NotMapped Properties
    [NotMapped]
    public string DanisanAdi => Danisan?.AdSoyad ?? "";

    [NotMapped]
    public string ToplantiTarihiFormatted => ToplantiTarihi.ToString("dd.MM.yyyy");

    [NotMapped]
    public string ToplantiSuresiFormatted => ToplantiSuresi.HasValue ? $"{ToplantiSuresi} dakika" : "Belirtilmemiş";
}
