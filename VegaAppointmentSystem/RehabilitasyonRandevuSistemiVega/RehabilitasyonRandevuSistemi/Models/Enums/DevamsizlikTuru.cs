using System.ComponentModel.DataAnnotations;

namespace RehabilitasyonRandevuSistemi.Models.Enums;

/// <summary>
/// 📋 Devamsızlık türü enum'u
/// </summary>
public enum DevamsizlikTuru
{
    /// <summary>
    /// 🤒 Hastalık nedeniyle devamsızlık
    /// </summary>
    [Display(Name = "Hastalık")]
    Hastalik = 1,

    /// <summary>
    /// ⏰ Geç kalma
    /// </summary>
    [Display(Name = "Geç Kalma")]
    GecKalma = 2,

    /// <summary>
    /// 🚪 Erken çıkış
    /// </summary>
    [Display(Name = "Erken Çıkış")]
    ErkenCikis = 3,

    /// <summary>
    /// 👤 Kişisel neden
    /// </summary>
    [Display(Name = "Kişisel Neden")]
    KisiselNeden = 4,

    /// <summary>
    /// 📅 Randevuya gelmedi (otomatik)
    /// </summary>
    [Display(Name = "Randevuya Gelmedi")]
    RandevuyaGelmedi = 5
}

/// <summary>
/// 🎯 Devamsızlık türü extension methods
/// </summary>
public static class DevamsizlikTuruExtensions
{
    /// <summary>
    /// Devamsızlık türü enum'unu string'e çevir
    /// </summary>
    public static string ToDisplayString(this DevamsizlikTuru tur)
    {
        return tur switch
        {
            DevamsizlikTuru.Hastalik => "Hastalık",
            DevamsizlikTuru.GecKalma => "Geç Kalma",
            DevamsizlikTuru.ErkenCikis => "Erken Çıkış",
            DevamsizlikTuru.KisiselNeden => "Kişisel Neden",
            DevamsizlikTuru.RandevuyaGelmedi => "Randevuya Gelmedi",
            _ => "Bilinmiyor"
        };
    }

    /// <summary>
    /// Devamsızlık türü için Bootstrap badge class
    /// </summary>
    public static string GetBadgeClass(this DevamsizlikTuru tur)
    {
        return tur switch
        {
            DevamsizlikTuru.Hastalik => "badge bg-warning",
            DevamsizlikTuru.GecKalma => "badge bg-secondary",
            DevamsizlikTuru.ErkenCikis => "badge bg-secondary",
            DevamsizlikTuru.KisiselNeden => "badge bg-primary",
            DevamsizlikTuru.RandevuyaGelmedi => "badge bg-danger",
            _ => "badge bg-light text-dark"
        };
    }

    /// <summary>
    /// Devamsızlık türü için FontAwesome icon
    /// </summary>
    public static string GetIcon(this DevamsizlikTuru tur)
    {
        return tur switch
        {
            DevamsizlikTuru.Hastalik => "fas fa-thermometer-half text-warning",
            DevamsizlikTuru.GecKalma => "fas fa-clock text-secondary",
            DevamsizlikTuru.ErkenCikis => "fas fa-sign-out-alt text-secondary",
            DevamsizlikTuru.KisiselNeden => "fas fa-user text-primary",
            DevamsizlikTuru.RandevuyaGelmedi => "fas fa-calendar-times text-danger",
            _ => "fas fa-question-circle text-muted"
        };
    }

    /// <summary>
    /// Mazeretli mi?
    /// </summary>
    public static bool IsMazeretli(this DevamsizlikTuru tur)
    {
        return tur == DevamsizlikTuru.Hastalik || 
               tur == DevamsizlikTuru.KisiselNeden;
    }
}
