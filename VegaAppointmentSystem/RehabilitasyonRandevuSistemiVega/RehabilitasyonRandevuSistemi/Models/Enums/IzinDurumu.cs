using System.ComponentModel.DataAnnotations;

namespace RehabilitasyonRandevuSistemi.Models.Enums;

/// <summary>
/// 🏥 İzin durumu enum'u - Onay mekanizması kaldırıldı, direkt aktif
/// </summary>
public enum IzinDurumu
{
    /// <summary>
    /// Aktif izin (direkt onaylandı)
    /// </summary>
    [Display(Name = "Aktif")]
    Aktif = 1,
    
    /// <summary>
    /// İptal edilmiş izin
    /// </summary>
    [Display(Name = "İptal")]
    Iptal = 2
}

/// <summary>
/// 🎯 İzin durumu extension methods
/// </summary>
public static class IzinDurumuExtensions
{
    /// <summary>
    /// İzin durumu enum'unu string'e çevir
    /// </summary>
    public static string ToDisplayString(this IzinDurumu durum)
    {
        return durum switch
        {
            IzinDurumu.Aktif => "Aktif",
            IzinDurumu.Iptal => "İptal",
            _ => "Bilinmiyor"
        };
    }

    /// <summary>
    /// İzin durumu için Bootstrap badge class
    /// </summary>
    public static string GetBadgeClass(this IzinDurumu durum)
    {
        return durum switch
        {
            IzinDurumu.Aktif => "badge bg-success",
            IzinDurumu.Iptal => "badge bg-danger",
            _ => "badge bg-secondary"
        };
    }

    /// <summary>
    /// İzin durumu için FontAwesome icon
    /// </summary>
    public static string GetIcon(this IzinDurumu durum)
    {
        return durum switch
        {
            IzinDurumu.Aktif => "fas fa-check-circle",
            IzinDurumu.Iptal => "fas fa-times-circle",
            _ => "fas fa-question"
        };
    }

    /// <summary>
    /// İzin durumu için renk kodu
    /// </summary>
    public static string GetColorCode(this IzinDurumu durum)
    {
        return durum switch
        {
            IzinDurumu.Aktif => "#28a745", // Yeşil
            IzinDurumu.Iptal => "#dc3545", // Kırmızı
            _ => "#6c757d" // Gri
        };
    }
}
