using RehabilitasyonRandevuSistemi.Models;

namespace RehabilitasyonRandevuSistemi.Services;

/// <summary>
/// 🚀 Randevu Cache Service Interface - Professional Implementation
/// </summary>
public interface IRandevuCacheService
{
    /// <summary>
    /// 📅 Günlük takvim verilerini cache'den alır
    /// </summary>
    Task<List<Randevu>> GetGunlukTakvimAsync(DateTime tarih, int? terapistId = null);
    
    /// <summary>
    /// 🏠 Anasayfa takvim verilerini cache'den alır
    /// </summary>
    Task<List<Randevu>> GetAnasayfaTakvimAsync(DateTime baslangic, DateTime bitis, int? terapistId = null);
    
    /// <summary>
    /// 🔥 Randevu cache'ini temizler
    /// </summary>
    Task InvalidateRandevuCacheAsync();
    
    /// <summary>
    /// 🔥 Belirli tarih aralığı için cache'i temizler
    /// </summary>
    Task InvalidateDateRangeCacheAsync(DateTime baslangic, DateTime bitis);
    
    /// <summary>
    /// 🔥 Belirli terapist için cache'i temizler
    /// </summary>
    Task InvalidateTherapistCacheAsync(int terapistId);
    
    /// <summary>
    /// 📊 Cache istatistiklerini alır
    /// </summary>
    Task<object> GetCacheStatsAsync();
}
