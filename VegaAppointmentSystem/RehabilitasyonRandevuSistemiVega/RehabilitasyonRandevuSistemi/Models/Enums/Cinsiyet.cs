using System.ComponentModel.DataAnnotations;

namespace RehabilitasyonRandevuSistemi.Models.Enums;

/// <summary>
/// 👤 Cinsiyet enum'u - Senior Developer Standard
/// </summary>
public enum Cinsiyet
{
    [Display(Name = "Belirtilmemiş")]
    Belirtilmemis = 0,

    [Display(Name = "Kadın")]
    Kadin = 1,

    [Display(Name = "Erkek")]
    Erkek = 2
}

/// <summary>
/// 🎯 Cinsiyet extension methods - Senior Developer Feature
/// </summary>
public static class CinsiyetExtensions
{
    /// <summary>
    /// Cinsiyet enum'unu string'e çevir
    /// </summary>
    public static string ToDisplayString(this Cinsiyet cinsiyet)
    {
        return cinsiyet switch
        {
            Cinsiyet.Kadin => "Kadın",
            Cinsiyet.Erkek => "Erkek",
            _ => "Belirtilmemiş"
        };
    }

    /// <summary>
    /// String'i cinsiyet enum'una çevir
    /// </summary>
    public static Cinsiyet ToCinsiyet(this string cinsiyetString)
    {
        return cinsiyetString?.ToLower() switch
        {
            "kadın" or "kadin" or "female" => Cinsiyet.Kadin,
            "erkek" or "male" => Cinsiyet.Erkek,
            _ => Cinsiyet.Belirtilmemis
        };
    }

    /// <summary>
    /// Cinsiyet için FontAwesome icon
    /// </summary>
    public static string GetIcon(this Cinsiyet cinsiyet)
    {
        return cinsiyet switch
        {
            Cinsiyet.Kadin => "fas fa-venus text-pink",
            Cinsiyet.Erkek => "fas fa-mars text-blue",
            _ => "fas fa-user text-muted"
        };
    }
}
