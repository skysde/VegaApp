using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using RehabilitasyonRandevuSistemi.Models.Base;
using RehabilitasyonRandevuSistemi.Models.Enums;

namespace RehabilitasyonRandevuSistemi.Models;

/// <summary>
/// 📋 Değerlendirme formu - Danışanların değerlendirme süreçlerini takip eder
/// </summary>
public class DegerlendirmeFormu : AuditableEntity
{
    [Key]
    public new int Id { get; set; }

    // 👤 Danışan bilgisi (zorunlu)
    [Required(ErrorMessage = "Danışan seçilmelidir.")]
    [Display(Name = "Danışan")]
    public int DanisanId { get; set; }

    [ForeignKey(nameof(DanisanId))]
    public virtual Danisan Danisan { get; set; } = null!;

    // 👨‍⚕️ Terapist bilgisi (zorunlu)
    [Required(ErrorMessage = "Terapist seçilmelidir.")]
    [Display(Name = "Terapist")]
    public int TerapistId { get; set; }

    [ForeignKey(nameof(TerapistId))]
    public virtual Terapist Terapist { get; set; } = null!;

    // 📅 Değerlendirme tarihi
    [Required(ErrorMessage = "Değerlendirme tarihi girilmelidir.")]
    [Display(Name = "Değerlendirme Tarihi")]
    [DataType(DataType.Date)]
    public DateTime DegerlendirmeTarihi { get; set; } = DateTime.Today;

    // 📝 Değerlendirme türü
    [Required(ErrorMessage = "Değerlendirme türü seçilmelidir.")]
    [Display(Name = "Değerlendirme Türü")]
    public DegerlendirmeTuru DegerlendirmeTuru { get; set; }

    // 👀 Gözlem notları
    [Display(Name = "Gözlem Notları")]
    [MaxLength(2000, ErrorMessage = "Gözlem notları en fazla 2000 karakter olabilir.")]
    public string? GozlemNotlari { get; set; }

    // 💪 Güçlü yönler
    [Display(Name = "Güçlü Yönler")]
    [MaxLength(1500, ErrorMessage = "Güçlü yönler en fazla 1500 karakter olabilir.")]
    public string? GucluYonler { get; set; }

    // 📈 Gelişme alanları
    [Display(Name = "Gelişme Alanları")]
    [MaxLength(1500, ErrorMessage = "Gelişme alanları en fazla 1500 karakter olabilir.")]
    public string? GelismeAlanlari { get; set; }

    // 🎯 Öneriler ve hedefler
    [Display(Name = "Öneriler ve Hedefler")]
    [MaxLength(1500, ErrorMessage = "Öneriler ve hedefler en fazla 1500 karakter olabilir.")]
    public string? OnerilerVeHedefler { get; set; }

    // 👨‍👩‍👧‍👦 Aile bilgilendirme
    [Display(Name = "Aile Bilgilendirme")]
    [MaxLength(1000, ErrorMessage = "Aile bilgilendirme en fazla 1000 karakter olabilir.")]
    public string? AileBilgilendirme { get; set; }

    // ➡️ Sonraki adımlar
    [Display(Name = "Sonraki Adımlar")]
    [MaxLength(1000, ErrorMessage = "Sonraki adımlar en fazla 1000 karakter olabilir.")]
    public string? SonrakiAdimlar { get; set; }

    // ✅ Devamlı danışan olabilir mi?
    [Display(Name = "Devamlı Danışan Olabilir Mi?")]
    public bool DevamliDanisanOlabilirMi { get; set; } = false;

    // 📅 Devamlı danışan yapılma tarihi
    [Display(Name = "Devamlı Danışan Yapılma Tarihi")]
    [DataType(DataType.Date)]
    public DateTime? DevamliDanisanYapilmaTarihi { get; set; }

    // 📊 Genel değerlendirme puanı (1-10)
    [Display(Name = "Genel Değerlendirme Puanı")]
    [Range(1, 10, ErrorMessage = "Puan 1 ile 10 arasında olmalıdır.")]
    public int? GenelPuan { get; set; }

    // 🏷️ Durum
    [Display(Name = "Durum")]
    public DegerlendirmeDurumu Durum { get; set; } = DegerlendirmeDurumu.Tamamlandi;

    // 📝 Ek notlar
    [Display(Name = "Ek Notlar")]
    [MaxLength(1000, ErrorMessage = "Ek notlar en fazla 1000 karakter olabilir.")]
    public string? EkNotlar { get; set; }
}

/// <summary>
/// 📋 Değerlendirme türü enum
/// </summary>
public enum DegerlendirmeTuru
{
    [Display(Name = "İlk Görüşme")]
    IlkGorusme = 1,

    [Display(Name = "Ara Değerlendirme")]
    AraDegerlendirme = 2,

    [Display(Name = "Final Değerlendirme")]
    FinalDegerlendirme = 3,

    [Display(Name = "Yeniden Değerlendirme")]
    YenidenDegerlendirme = 4
}

/// <summary>
/// 📋 Değerlendirme durumu enum
/// </summary>
public enum DegerlendirmeDurumu
{
    [Display(Name = "Beklemede")]
    Beklemede = 1,

    [Display(Name = "Tamamlandı")]
    Tamamlandi = 2,

    [Display(Name = "Onaylandı")]
    Onaylandi = 3,

    [Display(Name = "Reddedildi")]
    Reddedildi = 4
}
