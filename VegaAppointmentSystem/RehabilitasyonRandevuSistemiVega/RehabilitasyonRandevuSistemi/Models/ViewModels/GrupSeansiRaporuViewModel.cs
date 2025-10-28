using System.ComponentModel.DataAnnotations;

namespace RehabilitasyonRandevuSistemi.Models.ViewModels;

/// <summary>
/// 👥 Grup seansı raporu ViewModel
/// </summary>
public class GrupSeansiRaporuViewModel
{
    [Display(Name = "Başlangıç Tarihi")]
    public DateTime BaslangicTarihi { get; set; }

    [Display(Name = "Bitiş Tarihi")]
    public DateTime BitisTarihi { get; set; }

    [Display(Name = "Toplam Grup Seansı")]
    public int ToplamGrupSeansi { get; set; }

    [Display(Name = "Toplam Katılımcı")]
    public int ToplamKatilimci { get; set; }

    [Display(Name = "Ortalama Katılımcı Sayısı")]
    public decimal OrtalamaKatilimciSayisi { get; set; }

    [Display(Name = "Toplam Gelir")]
    public decimal ToplamGelir { get; set; }

    [Display(Name = "Ortalama Seans Ücreti")]
    public decimal OrtalamaSeansUcreti { get; set; }

    [Display(Name = "Ortalama Katılımcı Ücreti")]
    public decimal OrtalamaKatilimciUcreti { get; set; }

    [Display(Name = "Grup Seans Detayları")]
    public List<GrupSeansiDetayRapor> GrupSeansDetaylari { get; set; } = new();

    [Display(Name = "Terapist Dağılım")]
    public List<GrupSeansiTerapistIstatistik> TerapistDagilim { get; set; } = new();

    [Display(Name = "Günlük Dağılım")]
    public List<GrupSeansiGunlukIstatistik> GunlukDagilim { get; set; } = new();

    [Display(Name = "Aktif Grup Seansı")]
    public int AktifGrupSeansi { get; set; }

    [Display(Name = "Tamamlanan Grup Seansı")]
    public int TamamlananGrupSeansi { get; set; }

    [Display(Name = "İptal Grup Seansı")]
    public int IptalGrupSeansi { get; set; }

    // Eksik property'ler
    public DateTime Baslangic { get; set; }
    public DateTime Bitis { get; set; }
    public double OrtalamaKatilimci { get; set; }
    public double OrtalamaKapasite { get; set; }
    public List<GrupSeansiRaporuDetayViewModel> GrupSeanslari { get; set; } = new();
}

/// <summary>
/// 👥 Grup seansı raporu detay ViewModel
/// </summary>
public class GrupSeansiRaporuDetayViewModel
{
    [Display(Name = "ID")]
    public int Id { get; set; }

    [Display(Name = "Başlangıç")]
    public DateTime Baslangic { get; set; }

    [Display(Name = "Bitiş")]
    public DateTime Bitis { get; set; }

    [Display(Name = "Terapist Adı")]
    public string TerapistAdi { get; set; } = string.Empty;

    [Display(Name = "Uzmanlık Alanı")]
    public string UzmanlikAlaniAdi { get; set; } = string.Empty;

    [Display(Name = "Mevcut Katılımcı")]
    public int MevcutKatilimci { get; set; }

    [Display(Name = "Maksimum Katılımcı")]
    public int MaksimumKatilimci { get; set; }

    [Display(Name = "Toplam Gelir")]
    public decimal ToplamGelir { get; set; }

    [Display(Name = "Randevu Durumu")]
    public Models.Enums.RandevuDurumu RandevuDurumu { get; set; }

    [Display(Name = "Randevu Durumu Adı")]
    public string RandevuDurumuAdi { get; set; } = string.Empty;
}

/// <summary>
/// 👥 Grup seansı detay rapor ViewModel
/// </summary>
public class GrupSeansiDetayRapor
{
    [Display(Name = "ID")]
    public int Id { get; set; }

    [Display(Name = "Tarih")]
    public DateTime Tarih { get; set; }

    [Display(Name = "Terapist")]
    public string TerapistAdi { get; set; } = string.Empty;

    [Display(Name = "Katılımcı Sayısı")]
    public int KatilimciSayisi { get; set; }

    [Display(Name = "Gelir")]
    public decimal Gelir { get; set; }

    // Eksik property'ler
    public int RandevuId { get; set; }
    public string UzmanlikAlani { get; set; } = string.Empty;
    public string Saat { get; set; } = string.Empty;
    public int MaksimumKapasite { get; set; }
    public double DolulukOrani { get; set; }
    public decimal ToplamUcret { get; set; }
    public decimal ToplamOdenen { get; set; }
    public decimal ToplamBorc { get; set; }
    public string Durum { get; set; } = string.Empty;
    public List<object> KatilimciListesi { get; set; } = new();
}

/// <summary>
/// 👥 Grup seansı terapist istatistik ViewModel
/// </summary>
public class GrupSeansiTerapistIstatistik
{
    [Display(Name = "Terapist Adı")]
    public string TerapistAdi { get; set; } = string.Empty;

    [Display(Name = "Grup Seansı Sayısı")]
    public int GrupSeansiSayisi { get; set; }

    [Display(Name = "Toplam Katılımcı")]
    public int ToplamKatilimci { get; set; }

    [Display(Name = "Gelir")]
    public decimal Gelir { get; set; }

    // Eksik property'ler
    public int TerapistId { get; set; }
    public string UzmanlikAlani { get; set; } = string.Empty;
    public double OrtalamaKatilimci { get; set; }
    public decimal ToplamGelir { get; set; }
    public decimal OrtalamaSeansUcreti { get; set; }
    public int EnYuksekKatilimci { get; set; }
    public int EnDusukKatilimci { get; set; }
}

/// <summary>
/// 👥 Grup seansı günlük istatistik ViewModel
/// </summary>
public class GrupSeansiGunlukIstatistik
{
    [Display(Name = "Tarih")]
    public DateTime Tarih { get; set; }

    [Display(Name = "Grup Seansı Sayısı")]
    public int GrupSeansiSayisi { get; set; }

    [Display(Name = "Toplam Katılımcı")]
    public int ToplamKatilimci { get; set; }

    [Display(Name = "Gelir")]
    public decimal Gelir { get; set; }

    // Eksik property'ler
    public double OrtalamaKatilimci { get; set; }
    public decimal ToplamGelir { get; set; }
    public decimal OrtalamaSeansUcreti { get; set; }
    public int AktifTerapist { get; set; }
}