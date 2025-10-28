using System.ComponentModel.DataAnnotations;

namespace RehabilitasyonRandevuSistemi.Models.Enums;

/// <summary>
/// 📋 Devamsızlık tipi enum'u - Magic string'leri kaldırmak için
/// </summary>
public enum DevamsizlikTipi
{
    /// <summary>
    /// 👥 Danışan devamsızlığı
    /// </summary>
    [Display(Name = "Danışan")]
    Danisan = 1,

    /// <summary>
    /// 🏥 Terapist devamsızlığı
    /// </summary>
    [Display(Name = "Terapist")]
    Terapist = 2,

    /// <summary>
    /// 👤 Personel devamsızlığı
    /// </summary>
    [Display(Name = "Personel")]
    Personel = 3
}

/// <summary>
/// 🎯 DevamsizlikTipi extension methods
/// </summary>
public static class DevamsizlikTipiExtensions
{
    /// <summary>
    /// Devamsızlık tipini string'e çevir
    /// </summary>
    public static string ToDisplayString(this DevamsizlikTipi tip)
    {
        return tip switch
        {
            DevamsizlikTipi.Danisan => "Danışan",
            DevamsizlikTipi.Terapist => "Terapist",
            DevamsizlikTipi.Personel => "Personel",
            _ => "Bilinmiyor"
        };
    }

    /// <summary>
    /// Devamsızlık tipi için Bootstrap badge class
    /// </summary>
    public static string GetBadgeClass(this DevamsizlikTipi tip)
    {
        return tip switch
        {
            DevamsizlikTipi.Danisan => "badge bg-primary",
            DevamsizlikTipi.Terapist => "badge bg-info",
            DevamsizlikTipi.Personel => "badge bg-secondary",
            _ => "badge bg-light text-dark"
        };
    }

    /// <summary>
    /// Devamsızlık tipi için FontAwesome icon
    /// </summary>
    public static string GetIcon(this DevamsizlikTipi tip)
    {
        return tip switch
        {
            DevamsizlikTipi.Danisan => "fas fa-users text-primary",
            DevamsizlikTipi.Terapist => "fas fa-user-md text-info",
            DevamsizlikTipi.Personel => "fas fa-users-cog text-secondary",
            _ => "fas fa-question-circle text-muted"
        };
    }

    /// <summary>
    /// String'den enum'a çevir (backward compatibility için)
    /// </summary>
    public static DevamsizlikTipi FromString(string tip)
    {
        return tip?.ToLower() switch
        {
            "danisan" => DevamsizlikTipi.Danisan,
            "terapist" => DevamsizlikTipi.Terapist,
            "personel" => DevamsizlikTipi.Personel,
            _ => DevamsizlikTipi.Danisan // Default
        };
    }

    /// <summary>
    /// Enum'dan string'e çevir (backward compatibility için)
    /// </summary>
    public static string ToLowerString(this DevamsizlikTipi tip)
    {
        return tip switch
        {
            DevamsizlikTipi.Danisan => "danisan",
            DevamsizlikTipi.Terapist => "terapist",
            DevamsizlikTipi.Personel => "personel",
            _ => "danisan"
        };
    }

    /// <summary>
    /// Tüm devamsızlık tiplerini getir
    /// </summary>
    public static IEnumerable<DevamsizlikTipi> GetAll()
    {
        return Enum.GetValues<DevamsizlikTipi>();
    }
}
