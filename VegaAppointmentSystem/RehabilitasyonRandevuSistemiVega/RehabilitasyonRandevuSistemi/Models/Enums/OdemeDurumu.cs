using System.ComponentModel.DataAnnotations;

namespace RehabilitasyonRandevuSistemi.Models.Enums;

/// <summary>
/// 💰 Ödeme durumu enum'u - Senior Developer Standard
/// </summary>
public enum OdemeDurumu
{
    [Display(Name = "Beklemede")]
    Beklemede = 1,

    [Display(Name = "Ödendi")]
    Odendi = 2,

    [Display(Name = "Kısmi Ödendi")]
    KismiOdendi = 3,

    [Display(Name = "Gecikmiş")]
    Gecikmis = 4,

    [Display(Name = "İptal Edildi")]
    IptalEdildi = 5
}

/// <summary>
/// 🎯 Ödeme durumu extension methods - Senior Developer Feature
/// </summary>
public static class OdemeDurumuExtensions
{
    /// <summary>
    /// Ödeme durumu enum'unu string'e çevir
    /// </summary>
    public static string ToDisplayString(this OdemeDurumu durum)
    {
        return durum switch
        {
            OdemeDurumu.Beklemede => "Beklemede",
            OdemeDurumu.Odendi => "Ödendi",
            OdemeDurumu.KismiOdendi => "Kısmi Ödendi",
            OdemeDurumu.Gecikmis => "Gecikmiş",
            OdemeDurumu.IptalEdildi => "İptal Edildi",
            _ => "Bilinmiyor"
        };
    }

    /// <summary>
    /// Ödeme durumu için Bootstrap class
    /// </summary>
    public static string GetBootstrapClass(this OdemeDurumu durum)
    {
        return durum switch
        {
            OdemeDurumu.Beklemede => "badge bg-warning",
            OdemeDurumu.Odendi => "badge bg-success",
            OdemeDurumu.KismiOdendi => "badge bg-info",
            OdemeDurumu.Gecikmis => "badge bg-danger",
            OdemeDurumu.IptalEdildi => "badge bg-secondary",
            _ => "badge bg-light text-dark"
        };
    }

    /// <summary>
    /// Ödeme durumu için FontAwesome icon
    /// </summary>
    public static string GetIcon(this OdemeDurumu durum)
    {
        return durum switch
        {
            OdemeDurumu.Beklemede => "fas fa-clock text-warning",
            OdemeDurumu.Odendi => "fas fa-check-circle text-success",
            OdemeDurumu.KismiOdendi => "fas fa-percentage text-info",
            OdemeDurumu.Gecikmis => "fas fa-exclamation-triangle text-danger",
            OdemeDurumu.IptalEdildi => "fas fa-times-circle text-secondary",
            _ => "fas fa-question-circle text-muted"
        };
    }

    /// <summary>
    /// Ödeme tamamlanmış mı?
    /// </summary>
    public static bool IsPaid(this OdemeDurumu durum)
    {
        return durum == OdemeDurumu.Odendi;
    }

    /// <summary>
    /// Ödeme bekliyor mu?
    /// </summary>
    public static bool IsPending(this OdemeDurumu durum)
    {
        return durum == OdemeDurumu.Beklemede || durum == OdemeDurumu.Gecikmis;
    }
}
