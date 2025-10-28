using RehabilitasyonRandevuSistemi.Models.ViewModels;
using RehabilitasyonRandevuSistemi.Models.Common;

namespace RehabilitasyonRandevuSistemi.Services;

/// <summary>
/// 🏦 Hibrit Finansal Panel Service Interface
/// Mevcut Cari, Odeme ve GiderPaneli servislerini birleştiren ana servis
/// </summary>
public interface IFinansalPanelService
{
    /// <summary>
    /// 🏠 Ana dashboard verilerini getirir
    /// </summary>
    /// <param name="userId">Kullanıcı ID</param>
    /// <param name="filtreler">Filtre seçenekleri</param>
    /// <returns>FinansalPanelViewModel</returns>
    Task<FinansalPanelViewModel> GetDashboardDataAsync(int userId, FinansalFiltreViewModel? filtreler = null);

    /// <summary>
    /// 📊 Özet kartları verilerini getirir
    /// </summary>
    /// <param name="userId">Kullanıcı ID</param>
    /// <returns>OzetKartlariViewModel</returns>
    Task<OzetKartlariViewModel> GetOzetKartlariAsync(int userId);

    /// <summary>
    /// 👥 Cari hesaplar listesini getirir (sayfalama ile)
    /// </summary>
    /// <param name="userId">Kullanıcı ID</param>
    /// <param name="page">Sayfa numarası</param>
    /// <param name="pageSize">Sayfa boyutu</param>
    /// <param name="filtreler">Filtre seçenekleri</param>
    /// <returns>CariOzetViewModel listesi</returns>
    Task<(List<CariOzetViewModel> Items, int TotalCount)> GetCariOzetleriAsync(int userId, int page = 1, int pageSize = 20, FinansalFiltreViewModel? filtreler = null);

    /// <summary>
    /// 💰 Son ödemeler listesini getirir
    /// </summary>
    /// <param name="userId">Kullanıcı ID</param>
    /// <param name="adet">Getirilecek ödeme sayısı</param>
    /// <param name="filtreler">Filtre seçenekleri</param>
    /// <returns>OdemeViewModel listesi</returns>
    Task<List<OdemeViewModel>> GetSonOdemelerAsync(int userId, int adet = 10, FinansalFiltreViewModel? filtreler = null);
    
    /// <summary>
    /// 💰 Son ödemeleri getirir (sayfalama ile)
    /// </summary>
    /// <param name="userId">Kullanıcı ID</param>
    /// <param name="page">Sayfa numarası</param>
    /// <param name="pageSize">Sayfa boyutu</param>
    /// <param name="baslangic">Başlangıç tarihi</param>
    /// <param name="bitis">Bitiş tarihi</param>
    /// <returns>PagedResult OdemeViewModel</returns>
    Task<PagedResult<OdemeViewModel>> GetSonOdemelerPagedAsync(int userId, int page = 1, int pageSize = 20, DateTime? baslangic = null, DateTime? bitis = null);

    /// <summary>
    /// 💸 Son giderler listesini getirir
    /// </summary>
    /// <param name="userId">Kullanıcı ID</param>
    /// <param name="adet">Getirilecek gider sayısı</param>
    /// <param name="filtreler">Filtre seçenekleri</param>
    /// <returns>GiderPaneliSonIslemViewModel listesi</returns>
    Task<List<GiderPaneliSonIslemViewModel>> GetSonGiderlerAsync(int userId, int adet = 10, FinansalFiltreViewModel? filtreler = null);

    /// <summary>
    /// 📈 Trend verilerini getirir
    /// </summary>
    /// <param name="userId">Kullanıcı ID</param>
    /// <param name="gunSayisi">Gün sayısı (varsayılan: 7)</param>
    /// <returns>FinansalTrendViewModel listesi</returns>
    Task<List<FinansalTrendViewModel>> GetTrendVerileriAsync(int userId, int gunSayisi = 7);

    /// <summary>
    /// 📊 Kategori dağılımını getirir
    /// </summary>
    /// <param name="userId">Kullanıcı ID</param>
    /// <param name="filtreler">Filtre seçenekleri</param>
    /// <returns>FinansalKategoriViewModel</returns>
    Task<FinansalKategoriViewModel> GetKategoriDagilimiAsync(int userId, FinansalFiltreViewModel? filtreler = null);

    /// <summary>
    /// 🔄 Dashboard verilerini yeniler (cache'i temizler)
    /// </summary>
    /// <param name="userId">Kullanıcı ID</param>
    /// <returns>Başarı durumu</returns>
    Task<bool> RefreshDashboardAsync(int userId);

    /// <summary>
    /// 📊 Finansal özet raporu getirir
    /// </summary>
    /// <param name="userId">Kullanıcı ID</param>
    /// <param name="baslangic">Başlangıç tarihi</param>
    /// <param name="bitis">Bitiş tarihi</param>
    /// <returns>FinansalPanelViewModel</returns>
    Task<FinansalPanelViewModel> GetFinansalOzetRaporuAsync(int userId, DateTime baslangic, DateTime bitis);

    /// <summary>
    /// 💰 Hızlı ödeme ekleme
    /// </summary>
    /// <param name="odeme">Ödeme bilgileri</param>
    /// <param name="userId">Kullanıcı ID</param>
    /// <returns>Başarı durumu ve mesaj</returns>
    Task<(bool Basarili, string Mesaj)> HizliOdemeEkleAsync(OdemeViewModel odeme, int userId);

    /// <summary>
    /// 📊 Borçlu danışanlar listesi
    /// </summary>
    /// <param name="userId">Kullanıcı ID</param>
    /// <param name="minBorc">Minimum borç tutarı</param>
    /// <returns>CariOzetViewModel listesi</returns>
    Task<List<CariOzetViewModel>> GetBorcluDanisanlarAsync(int userId, decimal minBorc = 0);

    /// <summary>
    /// 📈 Performans metrikleri
    /// </summary>
    /// <param name="userId">Kullanıcı ID</param>
    /// <returns>Performans metrikleri</returns>
    Task<Dictionary<string, object>> GetPerformansMetrikleriAsync(int userId);
}
