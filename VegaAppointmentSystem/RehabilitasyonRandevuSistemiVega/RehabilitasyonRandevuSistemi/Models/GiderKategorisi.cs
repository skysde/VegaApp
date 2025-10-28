using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RehabilitasyonRandevuSistemi.Models;

/// <summary>
/// 💸 Gider kategorileri - Dinamik kategori yönetimi
/// </summary>
public class GiderKategorisi
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "Kategori adı zorunludur.")]
    [MaxLength(100, ErrorMessage = "Kategori adı en fazla 100 karakter olabilir.")]
    [Display(Name = "Kategori Adı")]
    public string Ad { get; set; } = string.Empty;

    [MaxLength(500, ErrorMessage = "Açıklama en fazla 500 karakter olabilir.")]
    [Display(Name = "Açıklama")]
    public string? Aciklama { get; set; }

    [MaxLength(7, ErrorMessage = "Renk kodu 7 karakter olmalıdır (#RRGGBB).")]
    [Display(Name = "Renk Kodu")]
    public string? RenkKodu { get; set; } = "#dc3545"; // Varsayılan kırmızı

    [Display(Name = "Aktif Mi?")]
    public bool AktifMi { get; set; } = true;

    [Display(Name = "Sistem Varsayılanı")]
    public bool SistemVarsayilaniMi { get; set; } = false;

    // 🕒 Audit Fields
    [Display(Name = "Kayıt Tarihi")]
    public DateTime KayitTarihi { get; set; } = DateTime.Now;

    [Display(Name = "Oluşturan Kullanıcı")]
    public int? OlusturanKullaniciId { get; set; }

    [Display(Name = "Güncelleme Tarihi")]
    public DateTime? GuncellenmeTarihi { get; set; }

    [Display(Name = "Güncelleyen Kullanıcı")]
    public int? GuncelleyenKullaniciId { get; set; }

    // 🔗 Navigation Properties
    public virtual ICollection<Gider> Giderler { get; set; } = new List<Gider>();
}
