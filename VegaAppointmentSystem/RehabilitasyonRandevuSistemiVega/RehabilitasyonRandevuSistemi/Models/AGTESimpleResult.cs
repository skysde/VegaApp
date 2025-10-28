using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RehabilitasyonRandevuSistemi.Models;

/// <summary>
/// 🧠 AGTE Basit Test Sonucu - Sadece çizim odaklı
/// </summary>
public class AGTESimpleResult
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "Danışan seçimi zorunludur.")]
    [Display(Name = "Danışan")]
    public int DanisanId { get; set; }

    [Required(ErrorMessage = "Terapist seçimi zorunludur.")]
    [Display(Name = "Terapist")]
    public int TerapistId { get; set; }

    [Required(ErrorMessage = "Test tarihi zorunludur.")]
    [Display(Name = "Test Tarihi")]
    [DataType(DataType.Date)]
    public DateTime TestTarihi { get; set; } = DateTime.Today;

        [Required(ErrorMessage = "Yaş (yıl) zorunludur.")]
        [Display(Name = "Yaş (Yıl)")]
        public int YasYil { get; set; }

    [Display(Name = "Notlar")]
    public string? Notlar { get; set; }

    [Display(Name = "Değerlendirmeler")]
    public string? Degerlendirmeler { get; set; }

    [Display(Name = "Çizim Verisi")]
    public string? CizimVerisi { get; set; }

    // Sistem Bilgileri
    [Display(Name = "Oluşturulma Tarihi")]
    public DateTime OlusturulmaTarihi { get; set; } = DateTime.Now;

    [Display(Name = "Güncellenme Tarihi")]
    public DateTime? GuncellenmeTarihi { get; set; }

    [Display(Name = "Durum")]
    public bool AktifMi { get; set; } = true;

    // 🔗 İlişkiler
    [ForeignKey("DanisanId")]
    public virtual Danisan Danisan { get; set; } = null!;

    [ForeignKey("TerapistId")]
    public virtual Terapist Terapist { get; set; } = null!;
}
