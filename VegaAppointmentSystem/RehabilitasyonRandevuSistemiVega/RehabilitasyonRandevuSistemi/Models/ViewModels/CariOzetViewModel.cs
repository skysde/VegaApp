using System.ComponentModel.DataAnnotations;

namespace RehabilitasyonRandevuSistemi.Models.ViewModels;

/// <summary>
/// 💰 Danışanlara ait cari finansal özet bilgisini temsil eder.
/// Listeleme, raporlama ve grafik ekranları için uygundur.
/// </summary>
public class CariOzetViewModel
{
    [Display(Name = "Danışan ID")]
    public int DanisanId { get; set; }

    [Display(Name = "Ad Soyad")]
    public string AdSoyad { get; set; } = string.Empty;

    [Display(Name = "Telefon")]
    public string? Telefon { get; set; }

    [Display(Name = "Email")]
    public string? Email { get; set; }

    [Display(Name = "Terapist Adı")]
    public string TerapistAdi { get; set; } = string.Empty;

    [Display(Name = "Toplam Ödeme (₺)")]
    [DataType(DataType.Currency)]
    public decimal ToplamOdeme { get; set; }

    [Display(Name = "Toplam Borç (₺)")]
    [DataType(DataType.Currency)]
    public decimal ToplamBorc { get; set; }

    [Display(Name = "Bakiye (₺)")]
    [DataType(DataType.Currency)]
    public decimal Bakiye { get; set; }

    [Display(Name = "Aktif")]
    public bool AktifMi { get; set; }
}
