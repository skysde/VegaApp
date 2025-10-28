using System;
using System.ComponentModel.DataAnnotations;

namespace RehabilitasyonRandevuSistemi.Models.ViewModels;

/// <summary>
/// ?? Ödeme analiz raporu için kullanýlan ViewModel.
/// Toplam tahsilat, alacak ve adet bazlý verileri içerir.
/// </summary>
public class OdemeAnalizViewModel
{
    // ?? Opsiyonel filtreleme için tarih aralýðý
    [DataType(DataType.Date)]
    [Display(Name = "Baþlangýç Tarihi")]
    public DateTime? BaslangicTarihi { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Bitiþ Tarihi")]
    public DateTime? BitisTarihi { get; set; }

    // ?? Opsiyonel danýþan filtreleme
    [Display(Name = "Danýþan ID")]
    public int? DanisanId { get; set; }

    // ?? Toplam tahsil edilen ödeme
    [Display(Name = "Toplam Tahsilat (?)")]
    [DataType(DataType.Currency)]
    public decimal ToplamTahsilat { get; set; }

    // ?? Beklenen ödeme (alacak) toplamý
    [Display(Name = "Toplam Borç / Alacak (?)")]
    [DataType(DataType.Currency)]
    public decimal ToplamBorc { get; set; }

    // ?? Genel toplam (tahsilat + borç)
    [Display(Name = "Toplam Tutar (?)")]
    [DataType(DataType.Currency)]
    public decimal ToplamTutar => ToplamTahsilat + ToplamBorc;

    // ? Tahsil edilen ödeme sayýsý
    [Display(Name = "Alýnan Ödeme Sayýsý")]
    public int OdemeAlinanAdet { get; set; }

    // ?? Bekleyen ödeme sayýsý
    [Display(Name = "Bekleyen Ödeme Sayýsý")]
    public int OdemeBekleyenAdet { get; set; }

    // ?? Ek Alanlar (Controller ve View'de kullanýlýyor)

    [Display(Name = "Toplam Ücret (?)")]
    [DataType(DataType.Currency)]
    public decimal ToplamUcret { get; set; }

    [Display(Name = "Toplam Ödeme Alýnan (?)")]
    [DataType(DataType.Currency)]
    public decimal ToplamOdemeAlinan { get; set; }

    [Display(Name = "Toplam Ödeme Bekleyen (?)")]
    [DataType(DataType.Currency)]
    public decimal ToplamOdemeBekleyen { get; set; }
}
