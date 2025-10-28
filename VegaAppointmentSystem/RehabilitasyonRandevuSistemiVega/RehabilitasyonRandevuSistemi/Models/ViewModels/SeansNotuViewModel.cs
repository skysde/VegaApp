using System.ComponentModel.DataAnnotations;
using RehabilitasyonRandevuSistemi.Attributes;

namespace RehabilitasyonRandevuSistemi.Models.ViewModels;

/// <summary>
/// 📝 Seans notu için ViewModel
/// </summary>
public class SeansNotuViewModel
{
    public int? Id { get; set; }

    [Required(ErrorMessage = "Randevu seçimi zorunludur.")]
    [Display(Name = "Randevu")]
    public int RandevuId { get; set; }

    [Required(ErrorMessage = "Terapist seçimi zorunludur.")]
    [Display(Name = "Terapist")]
    public int TerapistId { get; set; }

    [Required(ErrorMessage = "Seans notu zorunludur.")]
    [MaxLength(2000, ErrorMessage = "Seans notu en fazla 2000 karakter olabilir.")]
    [Display(Name = "Seans Notu")]
    [RegularExpression(@"^[^<>]*$", ErrorMessage = "Seans notunda özel karakterler kullanılamaz.")]
    public string Not { get; set; } = string.Empty;

    [MaxLength(1000, ErrorMessage = "Hedefler en fazla 1000 karakter olabilir.")]
    [Display(Name = "Hedefler")]
    [RegularExpression(@"^[^<>]*$", ErrorMessage = "Hedeflerde özel karakterler kullanılamaz.")]
    public string? Hedefler { get; set; }

    [MaxLength(1000, ErrorMessage = "İlerleme en fazla 1000 karakter olabilir.")]
    [Display(Name = "İlerleme")]
    [RegularExpression(@"^[^<>]*$", ErrorMessage = "İlerlemede özel karakterler kullanılamaz.")]
    public string? Ilerleme { get; set; }

    [MaxLength(1000, ErrorMessage = "Sonraki plan en fazla 1000 karakter olabilir.")]
    [Display(Name = "Sonraki Plan")]
    [RegularExpression(@"^[^<>]*$", ErrorMessage = "Sonraki planda özel karakterler kullanılamaz.")]
    public string? SonrakiPlan { get; set; }

    [Display(Name = "Etiketler")]
    [MaxLength(10, ErrorMessage = "En fazla 10 etiket seçebilirsiniz.")]
    public List<string> Etiketler { get; set; } = new List<string>();

    [Range(1, 5, ErrorMessage = "Seans değerlendirmesi 1-5 arasında olmalıdır.")]
    [Display(Name = "Seans Değerlendirmesi")]
    public int? SeansDegerlendirmesi { get; set; }

    [Display(Name = "Danışan Katılımı")]
    public bool DanisanKatilimi { get; set; } = true;

    [Required(ErrorMessage = "Seans tarihi zorunludur.")]
    [Display(Name = "Seans Tarihi")]
    [DataType(DataType.Date)]
    [PastDate(ErrorMessage = "Seans tarihi bugün veya geçmişte olmalıdır.")]
    public DateTime SeansTarihi { get; set; } = DateTime.Today;

    // Navigation property'ler
    public string? DanisanAdi { get; set; }
    public string? TerapistAdi { get; set; }
    public string? UzmanlikAlani { get; set; }
    public DateTime? RandevuTarihi { get; set; }
    public string? RandevuSaati { get; set; }

    // Mevcut etiketler
    public List<string> MevcutEtiketler { get; set; } = new List<string>
    {
        "İyi İlerleme",
        "Dikkat Gerekli",
        "Hedef Belirlendi",
        "Egzersiz Verildi",
        "Ev Ödevi",
        "Aile Görüşmesi",
        "Doktor Raporu",
        "Test Yapıldı",
        "Motivasyon Yüksek",
        "Motivasyon Düşük"
    };
} 