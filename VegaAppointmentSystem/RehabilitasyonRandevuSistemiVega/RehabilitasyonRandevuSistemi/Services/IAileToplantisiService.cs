using RehabilitasyonRandevuSistemi.Models;
using RehabilitasyonRandevuSistemi.Models.ViewModels;

namespace RehabilitasyonRandevuSistemi.Services;

/// <summary>
/// 👨‍👩‍👧‍👦 Aile toplantıları için servis arayüzü
/// </summary>
public interface IAileToplantisiService
{
    Task<List<AileToplantisi>> GetAllAsync();
    Task<List<AileToplantisi>> GetByDanisanIdAsync(int danisanId);
    Task<List<AileToplantisi>> GetByDateRangeAsync(DateTime baslangic, DateTime bitis);
    Task<AileToplantisi?> GetByIdAsync(int id);
    Task<AileToplantisi> CreateAsync(AileToplantisiViewModel model, int? kullaniciId = null);
    Task<AileToplantisi> UpdateAsync(int id, AileToplantisiViewModel model, int? kullaniciId = null);
    Task<bool> DeleteAsync(int id, int? kullaniciId = null);
    Task<List<AileToplantisi>> GetRecentToplantilarAsync(int count = 10);
    Task<Dictionary<string, int>> GetToplantiIstatistikleriAsync();
    Task<List<AileToplantisi>> SearchAsync(string searchTerm);
    
    #region 👥 Katılımcı Yönetimi
    
    /// <summary>
    /// ➕ Aile toplantısına katılımcı ekler
    /// </summary>
    Task<(bool basarili, string mesaj)> AddKatilimciAsync(int toplantiId, int danisanId, string katilimciTuru, int ekleyenKullaniciId);
    
    /// <summary>
    /// ➖ Aile toplantısından katılımcı çıkarır
    /// </summary>
    Task<(bool basarili, string mesaj)> RemoveKatilimciAsync(int katilimciId, int silenKullaniciId);
    
    /// <summary>
    /// 📋 Aile toplantısı katılımcılarını getirir
    /// </summary>
    Task<List<AileToplantisiKatilimciViewModel>> GetKatilimcilarAsync(int toplantiId);
    
    /// <summary>
    /// ✅ Katılımcı katılım durumunu günceller
    /// </summary>
    Task<(bool basarili, string mesaj)> UpdateKatilimciDurumuAsync(int katilimciId, bool katildiMi, string? not, int guncelleyenKullaniciId);
    
    /// <summary>
    /// 📧 Katılımcılara bildirim gönderir
    /// </summary>
    Task<(bool basarili, string mesaj)> SendKatilimciBildirimiAsync(int toplantiId, string mesaj, int gondericiKullaniciId);
    
    #endregion

    #region 📊 Devamsızlık ve Finansal Analiz

    /// <summary>
    /// 📊 Danışan devamsızlık istatistiklerini getirir
    /// </summary>
    Task<Dictionary<string, object>> GetDanisanDevamsizlikIstatistikleriAsync(int danisanId);

    /// <summary>
    /// 💰 Danışan finansal özetini getirir
    /// </summary>
    Task<Dictionary<string, object>> GetDanisanFinansalOzetiAsync(int danisanId);

    /// <summary>
    /// 💳 Danışan son ödemelerini getirir
    /// </summary>
    Task<List<Odeme>> GetDanisanSonOdemeleriAsync(int danisanId, int adet = 10);

    #endregion
}
