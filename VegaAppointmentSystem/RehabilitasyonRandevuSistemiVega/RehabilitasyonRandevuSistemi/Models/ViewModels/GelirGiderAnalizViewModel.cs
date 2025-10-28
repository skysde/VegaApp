using System.ComponentModel.DataAnnotations;

namespace RehabilitasyonRandevuSistemi.Models.ViewModels;

/// <summary>
/// 💰 Gelir-Gider Analiz ViewModel'i
/// </summary>
public class GelirGiderAnalizViewModel
{
    [Display(Name = "Başlangıç Tarihi")]
    public DateTime Baslangic { get; set; }

    [Display(Name = "Bitiş Tarihi")]
    public DateTime Bitis { get; set; }

    [Display(Name = "Toplam Gelir")]
    [DataType(DataType.Currency)]
    public decimal ToplamGelir { get; set; }

    [Display(Name = "Toplam Gider")]
    [DataType(DataType.Currency)]
    public decimal ToplamGider { get; set; }

    [Display(Name = "Net Kar/Zarar")]
    [DataType(DataType.Currency)]
    public decimal NetKar { get; set; }

    [Display(Name = "Gider Kategorileri")]
    public Dictionary<string, decimal> GiderKategorileri { get; set; } = new Dictionary<string, decimal>();

    [Display(Name = "Aylık Trend")]
    public object AylikTrend { get; set; } = new object();

    // Computed Properties
    public decimal GelirOrani => ToplamGelir > 0 ? (ToplamGelir / (ToplamGelir + ToplamGider)) * 100 : 0;
    public decimal GiderOrani => ToplamGider > 0 ? (ToplamGider / (ToplamGelir + ToplamGider)) * 100 : 0;
    public bool KarVar => NetKar > 0;
    public string KarDurumu => KarVar ? "Kar" : "Zarar";
    public string KarDurumuClass => KarVar ? "text-success" : "text-danger";
    public string KarDurumuIcon => KarVar ? "fas fa-arrow-up" : "fas fa-arrow-down";
}
