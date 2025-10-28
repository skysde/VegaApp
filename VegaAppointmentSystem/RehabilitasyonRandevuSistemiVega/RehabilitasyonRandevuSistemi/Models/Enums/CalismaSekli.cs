using System.ComponentModel.DataAnnotations;

namespace RehabilitasyonRandevuSistemi.Models.Enums;

/// <summary>
/// ⏰ Çalışma şekli enum'u
/// </summary>
public enum CalismaSekli
{
    /// <summary>
    /// 🕐 Tam zamanlı
    /// </summary>
    [Display(Name = "Tam Zamanlı")]
    TamZamanli = 1,

    /// <summary>
    /// 🕐 Yarı zamanlı
    /// </summary>
    [Display(Name = "Yarı Zamanlı")]
    YariZamanli = 2,

    /// <summary>
    /// 📅 Vardiyalı
    /// </summary>
    [Display(Name = "Vardiyalı")]
    Vardiyali = 3,

    /// <summary>
    /// 🏠 Uzaktan çalışma
    /// </summary>
    [Display(Name = "Uzaktan Çalışma")]
    UzaktanCalisma = 4,

    /// <summary>
    /// 🔄 Hibrit çalışma
    /// </summary>
    [Display(Name = "Hibrit Çalışma")]
    HibritCalisma = 5,

    /// <summary>
    /// 📋 Proje bazlı
    /// </summary>
    [Display(Name = "Proje Bazlı")]
    ProjeBazli = 6,

    /// <summary>
    /// 🎯 Sözleşmeli
    /// </summary>
    [Display(Name = "Sözleşmeli")]
    Sozlesmeli = 7,

    /// <summary>
    /// 🎓 Stajyer
    /// </summary>
    [Display(Name = "Stajyer")]
    Stajyer = 8
}

/// <summary>
/// 🎯 Çalışma şekli extension methods
/// </summary>
public static class CalismaSekliExtensions
{
    /// <summary>
    /// Çalışma şekli enum'unu string'e çevir
    /// </summary>
    public static string ToDisplayString(this CalismaSekli sekil)
    {
        return sekil switch
        {
            CalismaSekli.TamZamanli => "Tam Zamanlı",
            CalismaSekli.YariZamanli => "Yarı Zamanlı",
            CalismaSekli.Vardiyali => "Vardiyalı",
            CalismaSekli.UzaktanCalisma => "Uzaktan Çalışma",
            CalismaSekli.HibritCalisma => "Hibrit Çalışma",
            CalismaSekli.ProjeBazli => "Proje Bazlı",
            CalismaSekli.Sozlesmeli => "Sözleşmeli",
            CalismaSekli.Stajyer => "Stajyer",
            _ => "Bilinmiyor"
        };
    }

    /// <summary>
    /// Çalışma şekli için Bootstrap badge class
    /// </summary>
    public static string GetBadgeClass(this CalismaSekli sekil)
    {
        return sekil switch
        {
            CalismaSekli.TamZamanli => "badge bg-success",
            CalismaSekli.YariZamanli => "badge bg-info",
            CalismaSekli.Vardiyali => "badge bg-warning",
            CalismaSekli.UzaktanCalisma => "badge bg-primary",
            CalismaSekli.HibritCalisma => "badge bg-secondary",
            CalismaSekli.ProjeBazli => "badge bg-dark",
            CalismaSekli.Sozlesmeli => "badge bg-light text-dark",
            CalismaSekli.Stajyer => "badge bg-light text-dark",
            _ => "badge bg-light text-dark"
        };
    }

    /// <summary>
    /// Çalışma şekli için FontAwesome icon
    /// </summary>
    public static string GetIcon(this CalismaSekli sekil)
    {
        return sekil switch
        {
            CalismaSekli.TamZamanli => "fas fa-clock text-success",
            CalismaSekli.YariZamanli => "fas fa-clock text-info",
            CalismaSekli.Vardiyali => "fas fa-clock text-warning",
            CalismaSekli.UzaktanCalisma => "fas fa-home text-primary",
            CalismaSekli.HibritCalisma => "fas fa-balance-scale text-secondary",
            CalismaSekli.ProjeBazli => "fas fa-project-diagram text-dark",
            CalismaSekli.Sozlesmeli => "fas fa-file-contract text-muted",
            CalismaSekli.Stajyer => "fas fa-graduation-cap text-muted",
            _ => "fas fa-question-circle text-muted"
        };
    }

    /// <summary>
    /// Tam zamanlı mı?
    /// </summary>
    public static bool IsTamZamanli(this CalismaSekli sekil)
    {
        return sekil == CalismaSekli.TamZamanli;
    }

    /// <summary>
    /// Esnek çalışma mı? (Uzaktan, Hibrit, Proje bazlı)
    /// </summary>
    public static bool IsEsnekCalisma(this CalismaSekli sekil)
    {
        return sekil == CalismaSekli.UzaktanCalisma || 
               sekil == CalismaSekli.HibritCalisma || 
               sekil == CalismaSekli.ProjeBazli;
    }
}
