using System.ComponentModel.DataAnnotations;

namespace RehabilitasyonRandevuSistemi.Models.ViewModels;

/// <summary>
/// 📊 Gider Paneli Ana Dashboard ViewModel
/// </summary>
public class GiderPaneliDashboardViewModel : BaseViewModel
{
    // Bugünkü veriler
    public decimal BugunGelir { get; set; }
    public decimal BugunGider { get; set; }
    public decimal BugunKar => BugunGelir - BugunGider;

    // Bu ayın verileri
    public decimal BuAyGelir { get; set; }
    public decimal BuAyGider { get; set; }
    public decimal BuAyKar => BuAyGelir - BuAyGider;

    // Geçen ayın verileri
    public decimal GecenAyGelir { get; set; }
    public decimal GecenAyGider { get; set; }
    public decimal GecenAyKar => GecenAyGelir - GecenAyGider;

    // Ödenecek giderler
    public decimal OdenecekGider { get; set; }

    // Karşılaştırma yüzdeleri
    public decimal GelirDegisim => GecenAyGelir > 0 ? ((BuAyGelir - GecenAyGelir) / GecenAyGelir * 100) : 0;
    public decimal GiderDegisim => GecenAyGider > 0 ? ((BuAyGider - GecenAyGider) / GecenAyGider * 100) : 0;

    // Trend verileri
    public List<GiderPaneliTrendViewModel> GunlukTrend { get; set; } = new();

    // Kategori dağılımları
    public List<GiderPaneliKategoriItemViewModel> GelirKategorileri { get; set; } = new();
    public List<GiderPaneliKategoriItemViewModel> GiderKategorileri { get; set; } = new();

    // Son işlemler
    public List<GiderPaneliSonIslemViewModel> SonGelirler { get; set; } = new();
    public List<GiderPaneliSonIslemViewModel> SonGiderler { get; set; } = new();
}

/// <summary>
/// 📈 Trend verisi ViewModel
/// </summary>
public class GiderPaneliTrendViewModel
{
    public DateTime Tarih { get; set; }
    public decimal Gelir { get; set; }
    public decimal Gider { get; set; }
    public decimal Kar => Gelir - Gider;
}

/// <summary>
/// 📊 Kategori dağılım ViewModel
/// </summary>
public class GiderPaneliKategoriViewModel
{
    public List<GiderPaneliKategoriItemViewModel> GelirKategorileri { get; set; } = new();
    public List<GiderPaneliKategoriItemViewModel> GiderKategorileri { get; set; } = new();
}

/// <summary>
/// 📊 Kategori item ViewModel
/// </summary>
public class GiderPaneliKategoriItemViewModel
{
    public string Kategori { get; set; } = string.Empty;
    public decimal Tutar { get; set; }
    public string Renk { get; set; } = "#6c757d";
    public decimal Yuzde { get; set; }
}

/// <summary>
/// 📋 Son işlemler ViewModel
/// </summary>
public class GiderPaneliSonIslemlerViewModel
{
    public List<GiderPaneliSonIslemViewModel> SonGelirler { get; set; } = new();
    public List<GiderPaneliSonIslemViewModel> SonGiderler { get; set; } = new();
}

/// <summary>
/// 📋 Son işlem ViewModel
/// </summary>
public class GiderPaneliSonIslemViewModel
{
    public int Id { get; set; }
    public string Aciklama { get; set; } = string.Empty;
    public decimal Tutar { get; set; }
    public DateTime Tarih { get; set; }
    public string Kategori { get; set; } = string.Empty;
    public string Renk { get; set; } = "#6c757d";
    public bool? OdendiMi { get; set; } // Sadece giderler için
}

/// <summary>
/// 📊 Karşılaştırma ViewModel
/// </summary>
public class GiderPaneliKarsilastirmaViewModel
{
    public decimal BuAyGelir { get; set; }
    public decimal BuAyGider { get; set; }
    public decimal GecenAyGelir { get; set; }
    public decimal GecenAyGider { get; set; }
    public decimal GelirDegisim => GecenAyGelir > 0 ? ((BuAyGelir - GecenAyGelir) / GecenAyGelir * 100) : 0;
    public decimal GiderDegisim => GecenAyGider > 0 ? ((BuAyGider - GecenAyGider) / GecenAyGider * 100) : 0;
}
