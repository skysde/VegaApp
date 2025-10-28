using System.ComponentModel.DataAnnotations;

namespace RehabilitasyonRandevuSistemi.Models.ViewModels;

/// <summary>
/// 🏦 Hibrit Finansal Panel Ana ViewModel
/// Mevcut Cari, Odeme ve GiderPaneli sistemlerini birleştiren dashboard
/// </summary>
public class FinansalPanelViewModel : BaseViewModel
{
    /// <summary>
    /// 📊 Özet kartları (dashboard ana metrikleri)
    /// </summary>
    public OzetKartlariViewModel OzetKartlari { get; set; } = new();

    /// <summary>
    /// 👥 Cari hesaplar listesi (danışan bazlı finansal durum)
    /// </summary>
    public List<CariOzetViewModel> CariOzetleri { get; set; } = new();

    /// <summary>
    /// 💰 Son ödemeler listesi
    /// </summary>
    public List<OdemeViewModel> SonOdemeler { get; set; } = new();

    /// <summary>
    /// 💸 Son giderler listesi
    /// </summary>
    public List<GiderPaneliSonIslemViewModel> SonGiderler { get; set; } = new();

    /// <summary>
    /// 🔍 Filtre seçenekleri
    /// </summary>
    public FinansalFiltreViewModel Filtreler { get; set; } = new();

    /// <summary>
    /// 📈 Trend verileri (son 7 gün)
    /// </summary>
    public List<FinansalTrendViewModel> TrendVerileri { get; set; } = new();

    /// <summary>
    /// 📊 Kategori dağılımları
    /// </summary>
    public FinansalKategoriViewModel KategoriDagilimi { get; set; } = new();

    /// <summary>
    /// 🎯 Aktif tab (Genel Bakis, Cari, Odeme, Gider-Gelir)
    /// </summary>
    public string AktifTab { get; set; } = "genel";

    /// <summary>
    /// 📄 Sayfalama bilgileri
    /// </summary>
    public int CurrentPage { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public int TotalCount { get; set; }
    public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);

    /// <summary>
    /// 🔄 Yükleme durumu
    /// </summary>
    public bool IsLoading { get; set; } = false;

    /// <summary>
    /// ❌ Hata mesajı
    /// </summary>
    public string? ErrorMessage { get; set; }

    /// <summary>
    /// ✅ Başarı mesajı
    /// </summary>
    public string? SuccessMessage { get; set; }
}

/// <summary>
/// 📊 Özet kartları ViewModel (dashboard ana metrikleri)
/// </summary>
public class OzetKartlariViewModel
{
    /// <summary>
    /// 💰 Toplam bakiye (tüm danışanların net durumu)
    /// </summary>
    [Display(Name = "Toplam Bakiye")]
    [DataType(DataType.Currency)]
    public decimal ToplamBakiye { get; set; }

    /// <summary>
    /// 💸 Toplam borç (tüm danışanların borç toplamı)
    /// </summary>
    [Display(Name = "Toplam Borç")]
    [DataType(DataType.Currency)]
    public decimal ToplamBorc { get; set; }

    /// <summary>
    /// 💳 Toplam ödeme (tüm danışanların ödeme toplamı)
    /// </summary>
    [Display(Name = "Toplam Ödeme")]
    [DataType(DataType.Currency)]
    public decimal ToplamOdeme { get; set; }

    /// <summary>
    /// 📈 Bu ay gelir
    /// </summary>
    [Display(Name = "Bu Ay Gelir")]
    [DataType(DataType.Currency)]
    public decimal BuAyGelir { get; set; }

    /// <summary>
    /// 📉 Bu ay gider
    /// </summary>
    [Display(Name = "Bu Ay Gider")]
    [DataType(DataType.Currency)]
    public decimal BuAyGider { get; set; }

    /// <summary>
    /// 💰 Net kar (Bu ay gelir - Bu ay gider)
    /// </summary>
    [Display(Name = "Net Kar")]
    [DataType(DataType.Currency)]
    public decimal NetKar => BuAyGelir - BuAyGider;

    /// <summary>
    /// 👥 Borçlu danışan sayısı
    /// </summary>
    [Display(Name = "Borçlu Danışan")]
    public int BorcluDanisanSayisi { get; set; }

    /// <summary>
    /// 👥 Toplam danışan sayısı
    /// </summary>
    [Display(Name = "Toplam Danışan")]
    public int ToplamDanisanSayisi { get; set; }

    /// <summary>
    /// 📊 Borçlu danışan oranı (%)
    /// </summary>
    [Display(Name = "Borçlu Oranı")]
    public decimal BorcluOrani => ToplamDanisanSayisi > 0 ? (decimal)BorcluDanisanSayisi / ToplamDanisanSayisi * 100 : 0;

    /// <summary>
    /// 📈 Bu ay vs geçen ay gelir değişimi (%)
    /// </summary>
    [Display(Name = "Gelir Değişimi")]
    public decimal GelirDegisimi { get; set; }

    /// <summary>
    /// 📉 Bu ay vs geçen ay gider değişimi (%)
    /// </summary>
    [Display(Name = "Gider Değişimi")]
    public decimal GiderDegisimi { get; set; }
}

/// <summary>
/// 🔍 Finansal filtre seçenekleri
/// </summary>
public class FinansalFiltreViewModel
{
    /// <summary>
    /// 📅 Başlangıç tarihi
    /// </summary>
    [Display(Name = "Başlangıç Tarihi")]
    [DataType(DataType.Date)]
    public DateTime? BaslangicTarihi { get; set; }

    /// <summary>
    /// 📅 Bitiş tarihi
    /// </summary>
    [Display(Name = "Bitiş Tarihi")]
    [DataType(DataType.Date)]
    public DateTime? BitisTarihi { get; set; }

    /// <summary>
    /// 👤 Danışan ID (filtreleme için)
    /// </summary>
    [Display(Name = "Danışan")]
    public int? DanisanId { get; set; }

    /// <summary>
    /// 💰 Ödeme durumu (Tümü, Ödendi, Ödenmedi)
    /// </summary>
    [Display(Name = "Ödeme Durumu")]
    public string? OdemeDurumu { get; set; }

    /// <summary>
    /// 📊 Bakiye durumu (Tümü, Borçlu, Alacaklı, Sıfır)
    /// </summary>
    [Display(Name = "Bakiye Durumu")]
    public string? BakiyeDurumu { get; set; }

    /// <summary>
    /// 🔍 Arama terimi
    /// </summary>
    [Display(Name = "Arama")]
    public string? AramaTerimi { get; set; }

    /// <summary>
    /// 💰 Minimum tutar
    /// </summary>
    [Display(Name = "Min Tutar")]
    [DataType(DataType.Currency)]
    public decimal? MinTutar { get; set; }

    /// <summary>
    /// 💰 Maksimum tutar
    /// </summary>
    [Display(Name = "Max Tutar")]
    [DataType(DataType.Currency)]
    public decimal? MaxTutar { get; set; }

    /// <summary>
    /// 👨‍⚕️ Terapist ID
    /// </summary>
    [Display(Name = "Terapist")]
    public int? TerapistId { get; set; }

    /// <summary>
    /// 🏷️ Uzmanlık alanı kategorisi
    /// </summary>
    [Display(Name = "Uzmanlık Alanı")]
    public int? UzmanlikAlaniKategorisiId { get; set; }

    /// <summary>
    /// 📄 Sayfa boyutu
    /// </summary>
    [Display(Name = "Sayfa Boyutu")]
    public int PageSize { get; set; } = 20;

    /// <summary>
    /// 🔄 Sıralama alanı
    /// </summary>
    [Display(Name = "Sıralama")]
    public string? SortBy { get; set; } = "Tarih";

    /// <summary>
    /// 🔄 Sıralama yönü
    /// </summary>
    [Display(Name = "Yön")]
    public string? SortDirection { get; set; } = "desc";
}


