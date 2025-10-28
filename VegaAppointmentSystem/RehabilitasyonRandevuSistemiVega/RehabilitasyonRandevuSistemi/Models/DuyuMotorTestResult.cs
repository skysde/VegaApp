using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RehabilitasyonRandevuSistemi.Models;

/// <summary>
/// 🧠 Duyu ve Motor Fonksiyon Test Sonucu
/// </summary>
[Table("DuyuMotorTestResults")]
public class DuyuMotorTestResult
{
    [Key]
    public int Id { get; set; }

    // Temel Bilgiler
    [Required]
    [Display(Name = "Danışan")]
    public int DanisanId { get; set; }

    [Required]
    [Display(Name = "Terapist")]
    public int TerapistId { get; set; }

    [Required]
    [Display(Name = "Test Tarihi")]
    public DateTime TestTarihi { get; set; }

    [Required]
    [Display(Name = "Çocuğun Adı")]
    [MaxLength(100)]
    public string CocukAdi { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Cinsiyet")]
    public string Cinsiyet { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Doğum Tarihi")]
    public DateTime DogumTarihi { get; set; }

    [Required]
    [Display(Name = "Anketi Uygulayan")]
    [MaxLength(100)]
    public string AnketiUygulayan { get; set; } = string.Empty;

    // Alt Ölçek Puanları
    [Required]
    [Range(0, 6)]
    [Display(Name = "A. Regülasyon Aktivite seviyesi ve dikkat")]
    public int RegulasyonPuan { get; set; }

    [Required]
    [Range(0, 9)]
    [Display(Name = "B. Dokunmanın duyusal olarak işlemlenmesi")]
    public int DokunmaPuan { get; set; }

    [Required]
    [Range(0, 4)]
    [Display(Name = "C. Hareketin duyusal olarak işlemlenmesi - Hiporeaktif")]
    public int HareketHiporeaktifPuan { get; set; }

    [Required]
    [Range(0, 7)]
    [Display(Name = "C. Hareketin duyusal olarak işlemlenmesi - Hiperreaktif")]
    public int HareketHiperreaktifPuan { get; set; }

    [Required]
    [Range(0, 10)]
    [Display(Name = "D. Duygusal olgunluk")]
    public int DuygusalOlgunlukPuan { get; set; }

    [Required]
    [Range(0, 15)]
    [Display(Name = "E. Hareket olgunluğu Motor planlama ve koordinasyon")]
    public int MotorOlgunlukPuan { get; set; }

    // Analiz Sonuçları
    [Display(Name = "A. Regülasyon Norm Durumu")]
    public DuyuMotorNormDurumu RegulasyonNorm { get; set; }

    [Display(Name = "B. Dokunma Norm Durumu")]
    public DuyuMotorNormDurumu DokunmaNorm { get; set; }

    [Display(Name = "C. Hareket Hiporeaktif Norm Durumu")]
    public DuyuMotorNormDurumu HareketHiporeaktifNorm { get; set; }

    [Display(Name = "C. Hareket Hiperreaktif Norm Durumu")]
    public DuyuMotorNormDurumu HareketHiperreaktifNorm { get; set; }

    [Display(Name = "D. Duygusal Olgunluk Norm Durumu")]
    public DuyuMotorNormDurumu DuygusalOlgunlukNorm { get; set; }

    [Display(Name = "E. Motor Olgunluk Norm Durumu")]
    public DuyuMotorNormDurumu MotorOlgunlukNorm { get; set; }

    [Display(Name = "Genel Risk Seviyesi")]
    public DuyuMotorRiskSeviyesi GenelRiskSeviyesi { get; set; }

    [Display(Name = "Risk Açıklaması")]
    public string? RiskAciklamasi { get; set; }

    // Terapist Notları
    [MaxLength(2000)]
    [Display(Name = "Terapist Notları")]
    public string? TerapistNotlari { get; set; }

    [MaxLength(1000)]
    [Display(Name = "Öneriler")]
    public string? Oneriler { get; set; }

    [MaxLength(1000)]
    [Display(Name = "Genel Değerlendirme")]
    public string? GenelDegerlendirme { get; set; }

    // Sistem Bilgileri
    [Display(Name = "Oluşturulma Tarihi")]
    public DateTime OlusturulmaTarihi { get; set; } = DateTime.Now;

    [Display(Name = "Güncellenme Tarihi")]
    public DateTime? GuncellenmeTarihi { get; set; }

    [Display(Name = "Durum")]
    public bool AktifMi { get; set; } = true;

    // İlişkiler
    [ForeignKey("DanisanId")]
    public virtual Danisan Danisan { get; set; } = null!;

    [ForeignKey("TerapistId")]
    public virtual Terapist Terapist { get; set; } = null!;

    // Hesaplanan Özellikler
    [NotMapped]
    [Display(Name = "Toplam Ham Puan")]
    public int ToplamHamPuan => RegulasyonPuan + DokunmaPuan + HareketHiporeaktifPuan + 
                               HareketHiperreaktifPuan + DuygusalOlgunlukPuan + MotorOlgunlukPuan;

    [NotMapped]
    [Display(Name = "Yaş (Ay)")]
    public int YasAy => (int)((DateTime.Now - DogumTarihi).TotalDays / 30.44);
}

/// <summary>
/// 📋 Duyu Motor Norm Durumu Enum
/// </summary>
public enum DuyuMotorNormDurumu
{
    [Display(Name = "Normal")]
    Normal = 1,

    [Display(Name = "Risk Altında")]
    RiskAltinda = 2
}

/// <summary>
/// ⚠️ Duyu Motor Risk Seviyesi Enum
/// </summary>
public enum DuyuMotorRiskSeviyesi
{
    [Display(Name = "Düşük Risk")]
    Dusuk = 1,

    [Display(Name = "Orta Risk")]
    Orta = 2,

    [Display(Name = "Yüksek Risk")]
    Yuksek = 3,

    [Display(Name = "Kritik Risk")]
    Kritik = 4
}
