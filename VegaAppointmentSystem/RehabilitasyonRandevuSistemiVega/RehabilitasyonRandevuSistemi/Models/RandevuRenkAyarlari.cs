using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RehabilitasyonRandevuSistemi.Models;

/// <summary>
/// 🎨 Randevu renk ayarları modeli
/// </summary>
public class RandevuRenkAyarlari
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    [Display(Name = "Renk Tipi")]
    public string RenkTipi { get; set; } = string.Empty; // "RandevuDurumu" veya "DanisanTipi"

    [Required]
    [Display(Name = "Değer ID")]
    public int DegerId { get; set; } // Enum değeri (RandevuDurumu veya DanisanTipi)

    [Required]
    [MaxLength(7)]
    [Display(Name = "Renk Kodu")]
    public string RenkKodu { get; set; } = string.Empty; // Hex renk kodu (#FF0000)

    [MaxLength(100)]
    [Display(Name = "Açıklama")]
    public string? Aciklama { get; set; }

    [Display(Name = "Aktif mi?")]
    public bool AktifMi { get; set; } = true;

    [Display(Name = "Sistem Varsayılanı mı?")]
    public bool SistemVarsayilanMi { get; set; } = false;

    [Display(Name = "Oluşturma Tarihi")]
    public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

    [Display(Name = "Güncelleme Tarihi")]
    public DateTime? GuncellenmeTarihi { get; set; }

    [Display(Name = "Güncelleyen Kullanıcı")]
    public int? GuncelleyenKullaniciId { get; set; }

    public virtual Kullanici? GuncelleyenKullanici { get; set; }
}