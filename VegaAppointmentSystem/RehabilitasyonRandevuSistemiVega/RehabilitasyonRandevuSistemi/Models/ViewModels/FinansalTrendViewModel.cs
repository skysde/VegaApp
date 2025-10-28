using System.ComponentModel.DataAnnotations;

namespace RehabilitasyonRandevuSistemi.Models.ViewModels;

/// <summary>
/// 📈 Finansal trend verileri için ViewModel
/// </summary>
public class FinansalTrendViewModel
{
    /// <summary>
    /// Tarih
    /// </summary>
    public DateTime Tarih { get; set; }

    /// <summary>
    /// Günlük gelir
    /// </summary>
    public decimal Gelir { get; set; }

    /// <summary>
    /// Günlük gider
    /// </summary>
    public decimal Gider { get; set; }

    /// <summary>
    /// Net kar (Gelir - Gider)
    /// </summary>
    public decimal NetKar { get; set; }
}
