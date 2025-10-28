using System.ComponentModel.DataAnnotations;

namespace RehabilitasyonRandevuSistemi.Models.Enums;

/// <summary>
/// 💳 Ödeme şekli enum'u
/// </summary>
public enum OdemeSekli
{
    /// <summary>
    /// 💵 Nakit ödeme
    /// </summary>
    [Display(Name = "Nakit")]
    Nakit = 1,

    /// <summary>
    /// 🏦 Havale/EFT
    /// </summary>
    [Display(Name = "Havale/EFT")]
    Havale = 2,

    /// <summary>
    /// 💳 Kredi kartı
    /// </summary>
    [Display(Name = "Kredi Kartı")]
    KrediKarti = 3,

    /// <summary>
    /// 🏧 Banka kartı
    /// </summary>
    [Display(Name = "Banka Kartı")]
    BankaKarti = 4,

    /// <summary>
    /// 📄 Çek
    /// </summary>
    [Display(Name = "Çek")]
    Cek = 5,

    /// <summary>
    /// 🏛️ Devlet ödemesi
    /// </summary>
    [Display(Name = "Devlet Ödemesi")]
    DevletOdemesi = 6,

    /// <summary>
    /// 🏢 Kurum ödemesi
    /// </summary>
    [Display(Name = "Kurum Ödemesi")]
    KurumOdemesi = 7,

    /// <summary>
    /// 📱 Dijital ödeme
    /// </summary>
    [Display(Name = "Dijital Ödeme")]
    DijitalOdeme = 8
}

/// <summary>
/// 🎯 Ödeme şekli extension methods
/// </summary>
public static class OdemeSekliExtensions
{
    /// <summary>
    /// Ödeme şekli enum'unu string'e çevir
    /// </summary>
    public static string ToDisplayString(this OdemeSekli sekil)
    {
        return sekil switch
        {
            OdemeSekli.Nakit => "Nakit",
            OdemeSekli.Havale => "Havale/EFT",
            OdemeSekli.KrediKarti => "Kredi Kartı",
            OdemeSekli.BankaKarti => "Banka Kartı",
            OdemeSekli.Cek => "Çek",
            OdemeSekli.DevletOdemesi => "Devlet Ödemesi",
            OdemeSekli.KurumOdemesi => "Kurum Ödemesi",
            OdemeSekli.DijitalOdeme => "Dijital Ödeme",
            _ => "Bilinmiyor"
        };
    }

    /// <summary>
    /// Ödeme şekli için Bootstrap badge class
    /// </summary>
    public static string GetBadgeClass(this OdemeSekli sekil)
    {
        return sekil switch
        {
            OdemeSekli.Nakit => "badge bg-success",
            OdemeSekli.Havale => "badge bg-primary",
            OdemeSekli.KrediKarti => "badge bg-info",
            OdemeSekli.BankaKarti => "badge bg-info",
            OdemeSekli.Cek => "badge bg-warning",
            OdemeSekli.DevletOdemesi => "badge bg-secondary",
            OdemeSekli.KurumOdemesi => "badge bg-dark",
            OdemeSekli.DijitalOdeme => "badge bg-light text-dark",
            _ => "badge bg-light text-dark"
        };
    }

    /// <summary>
    /// Ödeme şekli için FontAwesome icon
    /// </summary>
    public static string GetIcon(this OdemeSekli sekil)
    {
        return sekil switch
        {
            OdemeSekli.Nakit => "fas fa-money-bill-wave text-success",
            OdemeSekli.Havale => "fas fa-university text-primary",
            OdemeSekli.KrediKarti => "fas fa-credit-card text-info",
            OdemeSekli.BankaKarti => "fas fa-credit-card text-info",
            OdemeSekli.Cek => "fas fa-file-invoice text-warning",
            OdemeSekli.DevletOdemesi => "fas fa-landmark text-secondary",
            OdemeSekli.KurumOdemesi => "fas fa-building text-dark",
            OdemeSekli.DijitalOdeme => "fas fa-mobile-alt text-primary",
            _ => "fas fa-question-circle text-muted"
        };
    }

    /// <summary>
    /// Anında ödeme mi? (Nakit, Kredi Kartı, Banka Kartı, Dijital Ödeme)
    /// </summary>
    public static bool IsAnindaOdeme(this OdemeSekli sekil)
    {
        return sekil == OdemeSekli.Nakit || 
               sekil == OdemeSekli.KrediKarti || 
               sekil == OdemeSekli.BankaKarti ||
               sekil == OdemeSekli.DijitalOdeme;
    }

    /// <summary>
    /// Gecikmeli ödeme mi? (Havale, Çek)
    /// </summary>
    public static bool IsGecikmeliOdeme(this OdemeSekli sekil)
    {
        return sekil == OdemeSekli.Havale || 
               sekil == OdemeSekli.Cek;
    }
}
