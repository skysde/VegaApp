using RehabilitasyonRandevuSistemi.Models.ViewModels;

namespace RehabilitasyonRandevuSistemi.Services;

/// <summary>
/// 📊 Gider Paneli Service Interface
/// </summary>
public interface IGiderPaneliService
{
    /// <summary>
    /// 🏠 Ana dashboard verilerini getir
    /// </summary>
    Task<GiderPaneliDashboardViewModel> GetDashboardDataAsync();

    /// <summary>
    /// 📈 Trend verilerini getir (son 30 gün)
    /// </summary>
    Task<List<GiderPaneliTrendViewModel>> GetTrendDataAsync(int gunSayisi = 30);

    /// <summary>
    /// 📊 Kategori dağılım verilerini getir
    /// </summary>
    Task<GiderPaneliKategoriViewModel> GetKategoriDataAsync(DateTime? baslangic = null, DateTime? bitis = null);

    /// <summary>
    /// 📋 Son işlemleri getir
    /// </summary>
    Task<GiderPaneliSonIslemlerViewModel> GetSonIslemlerAsync(int adet = 10);

    /// <summary>
    /// 📊 Aylık karşılaştırma verilerini getir
    /// </summary>
    Task<GiderPaneliKarsilastirmaViewModel> GetKarsilastirmaDataAsync();


}
