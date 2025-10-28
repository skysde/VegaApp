using System.ComponentModel.DataAnnotations;

namespace RehabilitasyonRandevuSistemi.Models.Enums;

/// <summary>
/// 🏖️ İzin türü enum'u
/// </summary>
public enum IzinTuru
{
    /// <summary>
    /// 📅 Yıllık izin
    /// </summary>
    [Display(Name = "Yıllık İzin")]
    YillikIzin = 1,

    /// <summary>
    /// 🤒 Hastalık izni
    /// </summary>
    [Display(Name = "Hastalık İzni")]
    HastalikIznı = 2,

    /// <summary>
    /// 👶 Doğum izni
    /// </summary>
    [Display(Name = "Doğum İzni")]
    DogumIznı = 3,

    /// <summary>
    /// 💔 Ölüm izni
    /// </summary>
    [Display(Name = "Ölüm İzni")]
    OlumIznı = 4,

    /// <summary>
    /// 🎓 Eğitim izni
    /// </summary>
    [Display(Name = "Eğitim İzni")]
    EgitimIznı = 5,

    /// <summary>
    /// 🏥 Sağlık izni
    /// </summary>
    [Display(Name = "Sağlık İzni")]
    SaglikIznı = 6,

    /// <summary>
    /// 🏛️ Resmi izin
    /// </summary>
    [Display(Name = "Resmi İzin")]
    ResmiIznı = 7,

    /// <summary>
    /// 🎯 Özel izin
    /// </summary>
    [Display(Name = "Özel İzin")]
    OzelIznı = 8
}

/// <summary>
/// 🎯 İzin türü extension methods
/// </summary>
public static class IzinTuruExtensions
{
    /// <summary>
    /// İzin türü enum'unu string'e çevir
    /// </summary>
    public static string ToDisplayString(this IzinTuru tur)
    {
        return tur switch
        {
            IzinTuru.YillikIzin => "Yıllık İzin",
            IzinTuru.HastalikIznı => "Hastalık İzni",
            IzinTuru.DogumIznı => "Doğum İzni",
            IzinTuru.OlumIznı => "Ölüm İzni",
            IzinTuru.EgitimIznı => "Eğitim İzni",
            IzinTuru.SaglikIznı => "Sağlık İzni",
            IzinTuru.ResmiIznı => "Resmi İzin",
            IzinTuru.OzelIznı => "Özel İzin",
            _ => "Bilinmiyor"
        };
    }

    /// <summary>
    /// İzin türü için Bootstrap badge class
    /// </summary>
    public static string GetBadgeClass(this IzinTuru tur)
    {
        return tur switch
        {
            IzinTuru.YillikIzin => "badge bg-primary",
            IzinTuru.HastalikIznı => "badge bg-warning",
            IzinTuru.DogumIznı => "badge bg-info",
            IzinTuru.OlumIznı => "badge bg-dark",
            IzinTuru.EgitimIznı => "badge bg-success",
            IzinTuru.SaglikIznı => "badge bg-warning",
            IzinTuru.ResmiIznı => "badge bg-secondary",
            IzinTuru.OzelIznı => "badge bg-light text-dark",
            _ => "badge bg-light text-dark"
        };
    }

    /// <summary>
    /// İzin türü için FontAwesome icon
    /// </summary>
    public static string GetIcon(this IzinTuru tur)
    {
        return tur switch
        {
            IzinTuru.YillikIzin => "fas fa-calendar-alt text-primary",
            IzinTuru.HastalikIznı => "fas fa-thermometer-half text-warning",
            IzinTuru.DogumIznı => "fas fa-baby text-info",
            IzinTuru.OlumIznı => "fas fa-heart-broken text-dark",
            IzinTuru.EgitimIznı => "fas fa-graduation-cap text-success",
            IzinTuru.SaglikIznı => "fas fa-user-md text-warning",
            IzinTuru.ResmiIznı => "fas fa-building text-secondary",
            IzinTuru.OzelIznı => "fas fa-star text-warning",
            _ => "fas fa-question-circle text-muted"
        };
    }

    /// <summary>
    /// Ücretli izin mi?
    /// </summary>
    public static bool IsUcretli(this IzinTuru tur)
    {
        return tur == IzinTuru.YillikIzin || 
               tur == IzinTuru.DogumIznı || 
               tur == IzinTuru.EgitimIznı ||
               tur == IzinTuru.ResmiIznı;
    }
}
