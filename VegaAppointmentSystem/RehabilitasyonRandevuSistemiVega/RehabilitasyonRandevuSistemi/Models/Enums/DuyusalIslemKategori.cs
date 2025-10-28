using System.ComponentModel.DataAnnotations;

namespace RehabilitasyonRandevuSistemi.Models.Enums;

/// <summary>
/// 🎯 Duyusal İşlem Kategori Türleri - 3-10 Yaş Duyusal İşlem Testi
/// </summary>
public enum DuyusalIslemKategori
{
    /// <summary>
    /// Kesin Fark (Az) - Diğerlerine göre belirgin şekilde daha az
    /// </summary>
    [Display(Name = "Kesin Fark (Az)")]
    KesinFarkAz = 1,

    /// <summary>
    /// Muhtemel Fark (Az) - Diğerlerine göre muhtemelen daha az
    /// </summary>
    [Display(Name = "Muhtemel Fark (Az)")]
    MuhtemelFarkAz = 2,

    /// <summary>
    /// Tipik Performans - Normal gelişim aralığı
    /// </summary>
    [Display(Name = "Tipik Performans")]
    TipikPerformans = 3,

    /// <summary>
    /// Muhtemel Fark (Fazla) - Diğerlerinden muhtemelen daha fazla
    /// </summary>
    [Display(Name = "Muhtemel Fark (Fazla)")]
    MuhtemelFarkFazla = 4,

    /// <summary>
    /// Kesin Fark (Fazla) - Diğerlerinden belirgin şekilde daha fazla
    /// </summary>
    [Display(Name = "Kesin Fark (Fazla)")]
    KesinFarkFazla = 5
}
