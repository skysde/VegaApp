using System.ComponentModel.DataAnnotations;

namespace RehabilitasyonRandevuSistemi.Models.Enums;

/// <summary>
/// 🔁 Tekrarlayan randevu periyodu enum'u
/// </summary>
public enum TekrarPeriyodu
{
    [Display(Name = "Haftalık")]
    Haftalik = 1,
    
    [Display(Name = "2 Haftada Bir")]
    IkiHaftadaBir = 2,
    
    [Display(Name = "Aylık")]
    Aylik = 3
}

/// <summary>
/// 🎯 TekrarPeriyodu extension methods
/// </summary>
public static class TekrarPeriyoduExtensions
{
    /// <summary>
    /// Tekrar periyodunu string'e çevir
    /// </summary>
    public static string ToDisplayString(this TekrarPeriyodu periyod)
    {
        return periyod switch
        {
            TekrarPeriyodu.Haftalik => "Haftalık",
            TekrarPeriyodu.IkiHaftadaBir => "2 Haftada Bir",
            TekrarPeriyodu.Aylik => "Aylık",
            _ => "Bilinmiyor"
        };
    }

    /// <summary>
    /// Periyoda göre gün sayısını hesapla
    /// </summary>
    public static int GetGunSayisi(this TekrarPeriyodu periyod)
    {
        return periyod switch
        {
            TekrarPeriyodu.Haftalik => 7,
            TekrarPeriyodu.IkiHaftadaBir => 14,
            TekrarPeriyodu.Aylik => 30,
            _ => 7
        };
    }

    /// <summary>
    /// Periyoda göre Bootstrap class
    /// </summary>
    public static string GetBootstrapClass(this TekrarPeriyodu periyod)
    {
        return periyod switch
        {
            TekrarPeriyodu.Haftalik => "badge bg-primary",
            TekrarPeriyodu.IkiHaftadaBir => "badge bg-info",
            TekrarPeriyodu.Aylik => "badge bg-success",
            _ => "badge bg-light text-dark"
        };
    }

    /// <summary>
    /// Periyoda göre FontAwesome icon
    /// </summary>
    public static string GetIcon(this TekrarPeriyodu periyod)
    {
        return periyod switch
        {
            TekrarPeriyodu.Haftalik => "fas fa-calendar-week text-primary",
            TekrarPeriyodu.IkiHaftadaBir => "fas fa-calendar-alt text-info",
            TekrarPeriyodu.Aylik => "fas fa-calendar text-success",
            _ => "fas fa-calendar text-muted"
        };
    }

    /// <summary>
    /// Tekrar periyodunu string'e çevir (GetDisplayName ile aynı)
    /// </summary>
    public static string GetDisplayName(this TekrarPeriyodu periyod)
    {
        return ToDisplayString(periyod);
    }
}
