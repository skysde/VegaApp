namespace RehabilitasyonRandevuSistemi.Models.ViewModels;

/// <summary>
/// 📊 Finansal kategori dağılımı için ViewModel
/// </summary>
public class FinansalKategoriViewModel
{
    /// <summary>
    /// Gelir kategorileri
    /// </summary>
    public List<FinansalKategoriItemViewModel> GelirKategorileri { get; set; } = new();

    /// <summary>
    /// Gider kategorileri
    /// </summary>
    public List<FinansalKategoriItemViewModel> GiderKategorileri { get; set; } = new();
}

/// <summary>
/// 📊 Kategori item için ViewModel
/// </summary>
public class FinansalKategoriItemViewModel
{
    /// <summary>
    /// Kategori adı
    /// </summary>
    public string Kategori { get; set; } = string.Empty;

    /// <summary>
    /// Toplam tutar
    /// </summary>
    public decimal Tutar { get; set; }

    /// <summary>
    /// Grafik rengi
    /// </summary>
    public string Renk { get; set; } = "#007bff";
}
