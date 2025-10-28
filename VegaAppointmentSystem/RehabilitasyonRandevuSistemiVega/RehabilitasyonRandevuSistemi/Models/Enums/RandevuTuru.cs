using System.ComponentModel.DataAnnotations;

namespace RehabilitasyonRandevuSistemi.Models.Enums;

/// <summary>
/// 📅 Randevu türü enum'u - Değerlendirme vs Devamlı Takip
/// </summary>
public enum RandevuTuru
{
    /// <summary>
    /// Değerlendirme randevusu - Tek seferlik danışanlar
    /// </summary>
    [Display(Name = "Değerlendirme")]
    Degerlendirme = 1,
    
    /// <summary>
    /// Devamlı takip randevusu - Sürekli takip edilen danışanlar
    /// </summary>
    [Display(Name = "Devamlı Takip")]
    DevamliTakip = 2
}

/// <summary>
/// 🎯 Randevu türü extension methods
/// </summary>
public static class RandevuTuruExtensions
{
    /// <summary>
    /// Randevu türü enum'unu string'e çevir
    /// </summary>
    public static string ToDisplayString(this RandevuTuru tur)
    {
        return tur switch
        {
            RandevuTuru.Degerlendirme => "Değerlendirme",
            RandevuTuru.DevamliTakip => "Devamlı Takip",
            _ => "Bilinmiyor"
        };
    }

    /// <summary>
    /// Randevu türü için Bootstrap badge class
    /// </summary>
    public static string GetBadgeClass(this RandevuTuru tur)
    {
        return tur switch
        {
            RandevuTuru.Degerlendirme => "badge bg-warning text-dark",
            RandevuTuru.DevamliTakip => "badge bg-success",
            _ => "badge bg-secondary"
        };
    }

    /// <summary>
    /// Randevu türü için FontAwesome icon
    /// </summary>
    public static string GetIcon(this RandevuTuru tur)
    {
        return tur switch
        {
            RandevuTuru.Degerlendirme => "fas fa-clipboard-check",
            RandevuTuru.DevamliTakip => "fas fa-user-check",
            _ => "fas fa-calendar"
        };
    }
}
