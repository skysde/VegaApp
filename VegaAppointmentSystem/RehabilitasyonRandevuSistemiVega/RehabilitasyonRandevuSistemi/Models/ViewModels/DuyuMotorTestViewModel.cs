using System.ComponentModel.DataAnnotations;

namespace RehabilitasyonRandevuSistemi.Models.ViewModels;

/// <summary>
/// 📋 Duyu Motor Test Formu ViewModel
/// </summary>
public class DuyuMotorTestViewModel
{
    public int? Id { get; set; }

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

    [Required(ErrorMessage = "Çocuğun adı zorunludur.")]
    [MaxLength(100, ErrorMessage = "Çocuğun adı en fazla 100 karakter olabilir.")]
    [Display(Name = "Çocuğun Adı")]
    public string CocukAdi { get; set; } = string.Empty;

    [Required(ErrorMessage = "Cinsiyet seçimi zorunludur.")]
    [Display(Name = "Cinsiyet")]
    public string Cinsiyet { get; set; } = string.Empty;

    [Required(ErrorMessage = "Doğum tarihi zorunludur.")]
    [Display(Name = "Doğum Tarihi")]
    [DataType(DataType.Date)]
    public DateTime DogumTarihi { get; set; }

    [Required(ErrorMessage = "Anketi uygulayan kişi zorunludur.")]
    [MaxLength(100, ErrorMessage = "Anketi uygulayan kişi en fazla 100 karakter olabilir.")]
    [Display(Name = "Anketi Uygulayan")]
    public string AnketiUygulayan { get; set; } = string.Empty;

    // Alt Ölçek Puanları
    [Required(ErrorMessage = "A. Regülasyon puanı zorunludur.")]
    [Range(0, 6, ErrorMessage = "A. Regülasyon puanı 0-6 arasında olmalıdır.")]
    [Display(Name = "A. Regülasyon Aktivite seviyesi ve dikkat")]
    public int RegulasyonPuan { get; set; }

    [Required(ErrorMessage = "B. Dokunma puanı zorunludur.")]
    [Range(0, 9, ErrorMessage = "B. Dokunma puanı 0-9 arasında olmalıdır.")]
    [Display(Name = "B. Dokunmanın duyusal olarak işlemlenmesi")]
    public int DokunmaPuan { get; set; }

    [Required(ErrorMessage = "C. Hareket Hiporeaktif puanı zorunludur.")]
    [Range(0, 4, ErrorMessage = "C. Hareket Hiporeaktif puanı 0-4 arasında olmalıdır.")]
    [Display(Name = "C. Hareketin duyusal olarak işlemlenmesi - Hiporeaktif")]
    public int HareketHiporeaktifPuan { get; set; }

    [Required(ErrorMessage = "C. Hareket Hiperreaktif puanı zorunludur.")]
    [Range(0, 7, ErrorMessage = "C. Hareket Hiperreaktif puanı 0-7 arasında olmalıdır.")]
    [Display(Name = "C. Hareketin duyusal olarak işlemlenmesi - Hiperreaktif")]
    public int HareketHiperreaktifPuan { get; set; }

    [Required(ErrorMessage = "D. Duygusal olgunluk puanı zorunludur.")]
    [Range(0, 10, ErrorMessage = "D. Duygusal olgunluk puanı 0-10 arasında olmalıdır.")]
    [Display(Name = "D. Duygusal olgunluk")]
    public int DuygusalOlgunlukPuan { get; set; }

    [Required(ErrorMessage = "E. Motor olgunluk puanı zorunludur.")]
    [Range(0, 15, ErrorMessage = "E. Motor olgunluk puanı 0-15 arasında olmalıdır.")]
    [Display(Name = "E. Hareket olgunluğu Motor planlama ve koordinasyon")]
    public int MotorOlgunlukPuan { get; set; }

    // Terapist Notları
    [MaxLength(2000, ErrorMessage = "Terapist Notları en fazla 2000 karakter olabilir.")]
    [Display(Name = "Terapist Notları")]
    public string? TerapistNotlari { get; set; }

    [MaxLength(1000, ErrorMessage = "Öneriler en fazla 1000 karakter olabilir.")]
    [Display(Name = "Öneriler")]
    public string? Oneriler { get; set; }

    [MaxLength(1000, ErrorMessage = "Genel Değerlendirme en fazla 1000 karakter olabilir.")]
    [Display(Name = "Genel Değerlendirme")]
    public string? GenelDegerlendirme { get; set; }

    // Hesaplanan Özellikler
    [Display(Name = "Toplam Ham Puan")]
    public int ToplamHamPuan => RegulasyonPuan + DokunmaPuan + HareketHiporeaktifPuan + 
                               HareketHiperreaktifPuan + DuygusalOlgunlukPuan + MotorOlgunlukPuan;

    [Display(Name = "Yaş (Ay)")]
    public int YasAy => (int)((DateTime.Now - DogumTarihi).TotalDays / 30.44);
}
