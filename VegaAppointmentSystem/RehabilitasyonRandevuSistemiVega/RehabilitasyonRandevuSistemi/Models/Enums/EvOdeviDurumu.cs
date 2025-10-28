using System.ComponentModel.DataAnnotations;

namespace RehabilitasyonRandevuSistemi.Models.Enums;

/// <summary>
/// 📚 Ev ödevi durumu enum'u
/// </summary>
public enum EvOdeviDurumu
{
    /// <summary>
    /// ⏳ Beklemede
    /// </summary>
    [Display(Name = "Beklemede")]
    Beklemede = 1,

    /// <summary>
    /// ✅ Tamamlandı
    /// </summary>
    [Display(Name = "Tamamlandı")]
    Tamamlandi = 2,

    /// <summary>
    /// ⏰ Gecikti
    /// </summary>
    [Display(Name = "Gecikti")]
    Gecikti = 3,

    /// <summary>
    /// ❌ İptal edildi
    /// </summary>
    [Display(Name = "İptal Edildi")]
    IptalEdildi = 4
}

/// <summary>
/// 🎯 Ev ödevi durumu extension methods
/// </summary>
public static class EvOdeviDurumuExtensions
{
    /// <summary>
    /// Ev ödevi durumu enum'unu string'e çevir
    /// </summary>
    public static string ToDisplayString(this EvOdeviDurumu durum)
    {
        return durum switch
        {
            EvOdeviDurumu.Beklemede => "Beklemede",
            EvOdeviDurumu.Tamamlandi => "Tamamlandı",
            EvOdeviDurumu.Gecikti => "Gecikti",
            EvOdeviDurumu.IptalEdildi => "İptal Edildi",
            _ => "Bilinmiyor"
        };
    }

    /// <summary>
    /// Ev ödevi durumu için Bootstrap badge class
    /// </summary>
    public static string GetBadgeClass(this EvOdeviDurumu durum)
    {
        return durum switch
        {
            EvOdeviDurumu.Beklemede => "badge bg-warning",
            EvOdeviDurumu.Tamamlandi => "badge bg-success",
            EvOdeviDurumu.Gecikti => "badge bg-danger",
            EvOdeviDurumu.IptalEdildi => "badge bg-secondary",
            _ => "badge bg-light text-dark"
        };
    }

    /// <summary>
    /// Ev ödevi durumu için FontAwesome icon
    /// </summary>
    public static string GetIcon(this EvOdeviDurumu durum)
    {
        return durum switch
        {
            EvOdeviDurumu.Beklemede => "fas fa-clock text-warning",
            EvOdeviDurumu.Tamamlandi => "fas fa-check-circle text-success",
            EvOdeviDurumu.Gecikti => "fas fa-exclamation-triangle text-danger",
            EvOdeviDurumu.IptalEdildi => "fas fa-times-circle text-secondary",
            _ => "fas fa-question-circle text-muted"
        };
    }
}
