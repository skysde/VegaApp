using System.ComponentModel.DataAnnotations;

namespace RehabilitasyonRandevuSistemi.Models.ViewModels;

/// <summary>
/// 👨‍⚕️ Terapist dashboard için ViewModel
/// </summary>
public class TerapistDashboardViewModel
{
    [Display(Name = "Terapist Adı")]
    public string TerapistAdi { get; set; } = string.Empty;

    [Display(Name = "Terapist ID")]
    public int TerapistId { get; set; }

    [Display(Name = "Bugünkü Randevular")]
    public List<TerapistRandevuViewModel> BugunkuRandevular { get; set; } = new();

    [Display(Name = "Bu Haftaki Randevular")]
    public List<TerapistRandevuViewModel> BuHaftakiRandevular { get; set; } = new();

    [Display(Name = "Bu Haftaki Toplam Randevu")]
    public int BuHaftakiToplamRandevu { get; set; }

    [Display(Name = "Bu Haftaki Tamamlanan Randevu")]
    public int BuHaftakiTamamlananRandevu { get; set; }

    [Display(Name = "Bu Haftaki Grup Seansı")]
    public int BuHaftakiGrupSeansi { get; set; }

    [Display(Name = "Bu Haftaki Bireysel Seans")]
    public int BuHaftakiBireyselSeans { get; set; }

    [Display(Name = "Tamamlanma Oranı")]
    public decimal TamamlanmaOrani { get; set; }

    [Display(Name = "Bu Haftaki Toplam Gelir")]
    public decimal BuHaftakiToplamGelir { get; set; }

    [Display(Name = "Bu Haftaki Grup Seansı Geliri")]
    public decimal BuHaftakiGrupSeansiGeliri { get; set; }

    [Display(Name = "Bu Haftaki Bireysel Seans Geliri")]
    public decimal BuHaftakiBireyselSeansGeliri { get; set; }

    [Display(Name = "Ortalama Günlük Gelir")]
    public decimal OrtalamaGunlukGelir { get; set; }

    [Display(Name = "Uzmanlık Alanı Dağılımı")]
    public List<UzmanlikAlaniDagilimViewModel> UzmanlikAlaniDagilimi { get; set; } = new();
}

/// <summary>
/// 📅 Terapist randevu ViewModel
/// </summary>
public class TerapistRandevuViewModel
{
    [Display(Name = "Randevu ID")]
    public int Id { get; set; }

    [Display(Name = "Başlangıç")]
    public DateTime Baslangic { get; set; }

    [Display(Name = "Bitiş")]
    public DateTime Bitis { get; set; }

    [Display(Name = "Grup Seansı mı?")]
    public bool GrupSeansiMi { get; set; }

    [Display(Name = "Danışan Adı")]
    public string DanisanAdi { get; set; } = string.Empty;

    [Display(Name = "Katılımcı Sayısı")]
    public int KatilimciSayisi { get; set; }

    [Display(Name = "Uzmanlık Alanı")]
    public string UzmanlikAlaniAdi { get; set; } = string.Empty;

    [Display(Name = "Randevu Durumu")]
    public string RandevuDurumu { get; set; } = string.Empty;

    [Display(Name = "Ücret")]
    public decimal? Ucret { get; set; }

    [Display(Name = "Not")]
    public string? Not { get; set; }
}

/// <summary>
/// 📊 Uzmanlık alanı dağılım ViewModel
/// </summary>
public class UzmanlikAlaniDagilimViewModel
{
    [Display(Name = "Uzmanlık Alanı")]
    public string UzmanlikAlani { get; set; } = string.Empty;

    [Display(Name = "Randevu Sayısı")]
    public int RandevuSayisi { get; set; }

    [Display(Name = "Yüzde")]
    public decimal Yuzde { get; set; }

    [Display(Name = "Gelir")]
    public decimal Gelir { get; set; }
}
