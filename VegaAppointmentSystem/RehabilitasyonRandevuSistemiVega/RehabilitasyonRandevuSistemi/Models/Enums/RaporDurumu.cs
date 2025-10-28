using System.ComponentModel.DataAnnotations;

namespace RehabilitasyonRandevuSistemi.Models.Enums;

/// <summary>
/// 📊 Rapor durumu enum'u
/// </summary>
public enum RaporDurumu
{
    /// <summary>
    /// 📝 Taslak
    /// </summary>
    [Display(Name = "Taslak")]
    Taslak = 1,

    /// <summary>
    /// ⏳ Onay bekliyor
    /// </summary>
    [Display(Name = "Onay Bekliyor")]
    OnayBekliyor = 2,

    /// <summary>
    /// ✅ Onaylandı
    /// </summary>
    [Display(Name = "Onaylandı")]
    Onaylandi = 3,

    /// <summary>
    /// ❌ Reddedildi
    /// </summary>
    [Display(Name = "Reddedildi")]
    Reddedildi = 4,

    /// <summary>
    /// 📄 Yayınlandı
    /// </summary>
    [Display(Name = "Yayınlandı")]
    Yayinlandi = 5
}

/// <summary>
/// 🎯 Rapor durumu extension methods
/// </summary>
public static class RaporDurumuExtensions
{
    /// <summary>
    /// Rapor durumu enum'unu string'e çevir
    /// </summary>
    public static string ToDisplayString(this RaporDurumu durum)
    {
        return durum switch
        {
            RaporDurumu.Taslak => "Taslak",
            RaporDurumu.OnayBekliyor => "Onay Bekliyor",
            RaporDurumu.Onaylandi => "Onaylandı",
            RaporDurumu.Reddedildi => "Reddedildi",
            RaporDurumu.Yayinlandi => "Yayınlandı",
            _ => "Bilinmiyor"
        };
    }

    /// <summary>
    /// Rapor durumu için Bootstrap badge class
    /// </summary>
    public static string GetBadgeClass(this RaporDurumu durum)
    {
        return durum switch
        {
            RaporDurumu.Taslak => "badge bg-warning",
            RaporDurumu.OnayBekliyor => "badge bg-info",
            RaporDurumu.Onaylandi => "badge bg-success",
            RaporDurumu.Reddedildi => "badge bg-danger",
            RaporDurumu.Yayinlandi => "badge bg-primary",
            _ => "badge bg-light text-dark"
        };
    }

    /// <summary>
    /// Rapor durumu için FontAwesome icon
    /// </summary>
    public static string GetIcon(this RaporDurumu durum)
    {
        return durum switch
        {
            RaporDurumu.Taslak => "fas fa-edit text-warning",
            RaporDurumu.OnayBekliyor => "fas fa-clock text-info",
            RaporDurumu.Onaylandi => "fas fa-check text-success",
            RaporDurumu.Reddedildi => "fas fa-times text-danger",
            RaporDurumu.Yayinlandi => "fas fa-file-pdf text-primary",
            _ => "fas fa-question-circle text-muted"
        };
    }

    /// <summary>
    /// Rapor yayınlanabilir mi?
    /// </summary>
    public static bool IsYayinlanabilir(this RaporDurumu durum)
    {
        return durum == RaporDurumu.Onaylandi;
    }

    /// <summary>
    /// Rapor düzenlenebilir mi?
    /// </summary>
    public static bool IsDuzenlenebilir(this RaporDurumu durum)
    {
        return durum == RaporDurumu.Taslak || durum == RaporDurumu.Reddedildi;
    }
}
