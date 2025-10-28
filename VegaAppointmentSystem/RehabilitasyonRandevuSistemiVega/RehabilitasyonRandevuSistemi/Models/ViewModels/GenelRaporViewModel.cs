using System;
using System.ComponentModel.DataAnnotations;

namespace RehabilitasyonRandevuSistemi.Models.ViewModels;

/// <summary>
/// Sistem genelindeki danışan, terapist, randevu ve finansal verilerin özet raporunu temsil eder.
/// Yönetim panelinde veya dış raporlarda kullanılabilir.
/// </summary>
public class GenelRaporViewModel
{
    // 📅 Tarih Aralığı
    [Display(Name = "Başlangıç Tarihi")]
    public DateTime Baslangic { get; set; }

    [Display(Name = "Bitiş Tarihi")]
    public DateTime Bitis { get; set; }

    // 👥 Danışan Bilgileri
    [Display(Name = "Toplam Danışan Sayısı")]
    public int DanisanSayisi { get; set; } = 0;

    // Service'de kullanılan alternatif
    public int ToplamDanisanSayisi { get; set; } = 0;

    [Display(Name = "Aktif Danışan Sayısı")]
    public int AktifDanisanSayisi { get; set; } = 0;

    // 👨‍⚕️ Terapist Bilgileri
    [Display(Name = "Toplam Terapist Sayısı")]
    public int TerapistSayisi { get; set; } = 0;

    // Service'de kullanılan alternatif
    public int ToplamTerapistSayisi { get; set; } = 0;

    [Display(Name = "Aktif Terapist Sayısı")]
    public int AktifTerapistSayisi { get; set; } = 0;

    // 📅 Randevu Bilgileri
    [Display(Name = "Toplam Randevu Sayısı")]
    public int ToplamRandevu { get; set; } = 0;

    [Display(Name = "Toplam Randevu Sayısı")]
    public int RandevuSayisi { get; set; } = 0; // View'da kullanılan alternatif

    // Service'de kullanılan alternatif
    public int ToplamRandevuSayisi { get; set; } = 0;

    [Display(Name = "Tamamlanan Randevu")]
    public int TamamlananRandevu { get; set; } = 0;

    [Display(Name = "İptal Edilen Randevu")]
    public int IptalEdilenRandevu { get; set; } = 0;

    // 💰 Finansal Bilgiler
    [Display(Name = "Toplam Ödeme (₺)")]
    [DataType(DataType.Currency)]
    public decimal ToplamOdeme { get; set; } = 0;

    [Display(Name = "Toplam Ödeme (₺)")]
    [DataType(DataType.Currency)]
    public decimal ToplamOdemeTutari { get; set; } = 0; // View'da kullanılan alternatif

    [Display(Name = "Ortalama Randevu Ücreti")]
    [DataType(DataType.Currency)]
    public decimal OrtalamaRandevuUcreti { get; set; } = 0;

    // 📊 Grup Seansı Bilgileri
    [Display(Name = "Toplam Grup Seansı Sayısı")]
    public int GrupSeansiSayisi { get; set; } = 0; // View'da kullanılan alternatif

    // 📊 Raporlama Bilgisi
    [Display(Name = "Raporlama Tarihi")]
    public DateTime RaporlamaTarihi { get; set; } = DateTime.UtcNow;
}
