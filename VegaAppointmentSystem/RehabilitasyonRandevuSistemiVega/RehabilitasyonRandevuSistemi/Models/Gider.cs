using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace RehabilitasyonRandevuSistemi.Models;

/// <summary>
/// 💸 Gider Modeli - Basit ve anlaşılır yapı
/// </summary>
public class Gider
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "Açıklama alanı zorunludur.")]
    [MaxLength(200, ErrorMessage = "Açıklama en fazla 200 karakter olabilir.")]
    [Display(Name = "Açıklama")]
    public string Aciklama { get; set; } = string.Empty;

    [Required(ErrorMessage = "Tutar alanı zorunludur.")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Tutar 0'dan büyük olmalıdır.")]
    [Display(Name = "Tutar")]
    [Column(TypeName = "decimal(10,2)")]
    public decimal Tutar { get; set; }

    [Required(ErrorMessage = "Tarih alanı zorunludur.")]
    [Display(Name = "Tarih")]
    [DataType(DataType.Date)]
    public DateTime Tarih { get; set; } = DateTime.Today;

    [Required(ErrorMessage = "Kategori seçimi zorunludur.")]
    [Display(Name = "Kategori")]
    public int GiderKategorisiId { get; set; }

    [Display(Name = "Ödendi Mi?")]
    public bool OdendiMi { get; set; } = false;

    [Display(Name = "Ödeme Tarihi")]
    [DataType(DataType.Date)]
    public DateTime? OdemeTarihi { get; set; }

    [MaxLength(500, ErrorMessage = "Not en fazla 500 karakter olabilir.")]
    [Display(Name = "Not")]
    public string? Not { get; set; }

    [Display(Name = "Aktif Mi?")]
    public bool AktifMi { get; set; } = true;

    [Display(Name = "Kayıt Tarihi")]
    public DateTime KayitTarihi { get; set; } = DateTime.Now;

    [Display(Name = "Güncelleme Tarihi")]
    public DateTime? GuncellenmeTarihi { get; set; }

    [Display(Name = "Oluşturan Kullanıcı")]
    public int? OlusturanKullaniciId { get; set; }

    [Display(Name = "Güncelleyen Kullanıcı")]
    public int? GuncelleyenKullaniciId { get; set; }

    // Navigation Properties
    [ForeignKey("GiderKategorisiId")]
    public virtual GiderKategorisi? GiderKategorisi { get; set; }

    [ForeignKey("OlusturanKullaniciId")]
    public virtual Kullanici? OlusturanKullanici { get; set; }

    [ForeignKey("GuncelleyenKullaniciId")]
    public virtual Kullanici? GuncelleyenKullanici { get; set; }

    // ViewModel Properties
    [NotMapped]
    public List<SelectListItem>? GiderKategorileri { get; set; }
}