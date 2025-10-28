using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using RehabilitasyonRandevuSistemi.Models;

namespace RehabilitasyonRandevuSistemi.Models.ViewModels;

/// <summary>
/// ?? Danýþana ait tüm cari hareketleri ve finansal özet bilgilerini temsil eder.
/// </summary>
public class CariDetayViewModel
{
    // ?? Danýþan Bilgileri
    [Display(Name = "Danýþan ID")]
    public int DanisanId { get; set; }

    [Display(Name = "Ad Soyad")]
    public string AdSoyad { get; set; } = string.Empty;

    [Display(Name = "Terapist")]
    public string TerapistAdi { get; set; } = string.Empty;

    // ?? Finansal Bilgiler
    [Display(Name = "Toplam Ödeme (?)")]
    [DataType(DataType.Currency)]
    public decimal ToplamOdeme { get; set; }

    [Display(Name = "Toplam Borç (?)")]
    [DataType(DataType.Currency)]
    public decimal ToplamBorc { get; set; }

    [Display(Name = "Bakiye (?)")]
    [DataType(DataType.Currency)]
    public decimal Bakiye => ToplamOdeme - ToplamBorc;

    // ?? Tarih Filtreleme (Ýleri seviye analizler için kullanýlabilir)
    [Display(Name = "Baþlangýç Tarihi")]
    [DataType(DataType.Date)]
    public DateTime? BaslangicTarihi { get; set; }

    [Display(Name = "Bitiþ Tarihi")]
    [DataType(DataType.Date)]
    public DateTime? BitisTarihi { get; set; }

    // ?? Detaylý Hareket Listeleri
    [Display(Name = "Randevular")]
    public List<Randevu> Randevular { get; set; } = new();

    [Display(Name = "Ödemeler")]
    public List<Odeme> Odemeler { get; set; } = new();
}
