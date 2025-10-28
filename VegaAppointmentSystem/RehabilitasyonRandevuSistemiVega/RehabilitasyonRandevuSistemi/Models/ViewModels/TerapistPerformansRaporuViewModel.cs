using System.ComponentModel.DataAnnotations;

namespace RehabilitasyonRandevuSistemi.Models.ViewModels;

/// <summary>
/// 👨‍⚕️ Terapist performans raporu ViewModel
/// </summary>
public class TerapistPerformansRaporuViewModel
{
    [Display(Name = "Başlangıç Tarihi")]
    public DateTime BaslangicTarihi { get; set; }

    [Display(Name = "Bitiş Tarihi")]
    public DateTime BitisTarihi { get; set; }

    [Display(Name = "Toplam Terapist")]
    public int ToplamTerapist { get; set; }

    [Display(Name = "Ortalama Performans")]
    public decimal OrtalamaPerformans { get; set; }

    [Display(Name = "Toplam Gelir")]
    public decimal ToplamGelir { get; set; }

    [Display(Name = "En Yüksek Performans")]
    public decimal EnYuksekPerformans { get; set; }

    [Display(Name = "Terapistler")]
    public List<TerapistPerformansDetayViewModel> Terapistler { get; set; } = new();

    [Display(Name = "Aktif Terapist")]
    public int AktifTerapist { get; set; }

    [Display(Name = "Toplam Randevu")]
    public int ToplamRandevu { get; set; }

    // Eksik property'ler
    public DateTime Baslangic { get; set; }
    public DateTime Bitis { get; set; }
    public List<TerapistPerformansDetay> TerapistPerformanslari { get; set; } = new();
}

/// <summary>
/// 👨‍⚕️ Terapist performans detay ViewModel
/// </summary>
public class TerapistPerformansDetayViewModel
{
    [Display(Name = "Terapist ID")]
    public int TerapistId { get; set; }

    [Display(Name = "Terapist Adı")]
    public string TerapistAdi { get; set; } = string.Empty;

    [Display(Name = "Uzmanlık Alanı")]
    public string UzmanlikAlani { get; set; } = string.Empty;

    [Display(Name = "Toplam Randevu")]
    public int ToplamRandevu { get; set; }

    [Display(Name = "Tamamlanan Randevu")]
    public int TamamlananRandevu { get; set; }

    [Display(Name = "İptal Edilen Randevu")]
    public int IptalEdilenRandevu { get; set; }

    [Display(Name = "Performans Oranı")]
    public decimal PerformansOrani { get; set; }

    [Display(Name = "Toplam Gelir")]
    public decimal ToplamGelir { get; set; }

    [Display(Name = "Ortalama Gelir")]
    public decimal OrtalamaGelir { get; set; }

    [Display(Name = "Grup Seansı Sayısı")]
    public int GrupSeansiSayisi { get; set; }

    [Display(Name = "Bireysel Seans Sayısı")]
    public int BireyselSeansSayisi { get; set; }
}