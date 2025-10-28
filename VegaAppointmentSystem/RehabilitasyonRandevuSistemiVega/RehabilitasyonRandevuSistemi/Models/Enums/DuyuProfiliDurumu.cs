using System.ComponentModel.DataAnnotations;

namespace RehabilitasyonRandevuSistemi.Models.Enums;

/// <summary>
/// 🏷️ Duyu Profili Test Durumu
/// </summary>
public enum DuyuProfiliDurumu
{
    /// <summary>
    /// Test başlatıldı
    /// </summary>
    [Display(Name = "Başlatıldı")]
    Baslatildi = 1,

    /// <summary>
    /// Test tamamlandı
    /// </summary>
    [Display(Name = "Tamamlandı")]
    Tamamlandi = 2,

    /// <summary>
    /// Test analiz edildi
    /// </summary>
    [Display(Name = "Analiz Edildi")]
    AnalizEdildi = 3,

    /// <summary>
    /// Test raporlandı
    /// </summary>
    [Display(Name = "Raporlandı")]
    Raporlandi = 4,

    /// <summary>
    /// Test iptal edildi
    /// </summary>
    [Display(Name = "İptal Edildi")]
    IptalEdildi = 5
}
