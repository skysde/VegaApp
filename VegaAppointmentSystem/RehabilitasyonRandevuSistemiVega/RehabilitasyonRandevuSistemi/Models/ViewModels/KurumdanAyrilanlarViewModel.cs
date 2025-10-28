using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace RehabilitasyonRandevuSistemi.Models.ViewModels;

/// <summary>
/// 🏥 Kurumdan ayrılanlar raporu için view model
/// </summary>
public class KurumdanAyrilanlarViewModel
{
    [Display(Name = "Başlangıç Tarihi")]
    public DateTime Baslangic { get; set; }

    [Display(Name = "Bitiş Tarihi")]
    public DateTime Bitis { get; set; }

    [Display(Name = "Toplam Ayrılan Danışan")]
    public int ToplamAyrilanDanisan { get; set; }

    [Display(Name = "Toplam Ayrılan Terapist")]
    public int ToplamAyrilanTerapist { get; set; }

    [Display(Name = "Toplam Ayrılan Personel")]
    public int ToplamAyrilanPersonel { get; set; }

    [Display(Name = "Toplam Ayrılan")]
    public int ToplamAyrilan => ToplamAyrilanDanisan + ToplamAyrilanTerapist + ToplamAyrilanPersonel;

    [Display(Name = "Ayrılanlar Listesi")]
    public List<AyrilanKisiViewModel> Ayrilanlar { get; set; } = new();

    [Display(Name = "Ayrılma Nedenleri")]
    public Dictionary<string, int> AyrilmaNedenleri { get; set; } = new();

    [Display(Name = "Aylık Ayrılma Trendi")]
    public Dictionary<string, int> AylikAyrilmaTrendi { get; set; } = new();
}

/// <summary>
/// Ayrılan kişi bilgileri
/// </summary>
public class AyrilanKisiViewModel
{
    public int Id { get; set; }
    
    [Display(Name = "Ad Soyad")]
    public string AdSoyad { get; set; } = string.Empty;
    
    [Display(Name = "Tip")]
    public string Tip { get; set; } = string.Empty; // Danışan, Terapist, Personel
    
    [Display(Name = "Ayrılma Tarihi")]
    public DateTime AyrilmaTarihi { get; set; }
    
    [Display(Name = "Ayrılma Nedeni")]
    public string AyrilmaNedeni { get; set; } = string.Empty;
    
    [Display(Name = "Süre")]
    public string Sure { get; set; } = string.Empty; // Kurumda geçen süre
    
    [Display(Name = "Son Randevu Tarihi")]
    public DateTime? SonRandevuTarihi { get; set; }
    
    [Display(Name = "Toplam Randevu Sayısı")]
    public int ToplamRandevuSayisi { get; set; }
    
    [Display(Name = "Toplam Ödeme")]
    public decimal ToplamOdeme { get; set; }
    
    [Display(Name = "Bakiye")]
    public decimal Bakiye { get; set; }
}
