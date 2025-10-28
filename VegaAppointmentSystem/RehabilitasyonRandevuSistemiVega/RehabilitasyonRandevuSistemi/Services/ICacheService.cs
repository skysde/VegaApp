namespace RehabilitasyonRandevuSistemi.Services;

/// <summary>
/// 🚀 Cache servisi interface'i
/// </summary>
public interface ICacheService
{
    /// <summary>
    /// Cache'den değer alır
    /// </summary>
    Task<T?> GetAsync<T>(string key);

    /// <summary>
    /// Cache'e değer set eder
    /// </summary>
    Task SetAsync<T>(string key, T value, TimeSpan? expiration = null);

    /// <summary>
    /// Cache'den değer siler
    /// </summary>
    Task RemoveAsync(string key);

    /// <summary>
    /// Pattern ile cache'den değerleri siler
    /// </summary>
    Task RemoveByPatternAsync(string pattern);

    /// <summary>
    /// Cache'de değer var mı kontrol eder
    /// </summary>
    Task<bool> ExistsAsync(string key);

    /// <summary>
    /// Cache'i temizler
    /// </summary>
    Task ClearAsync();

    /// <summary>
    /// Cache key oluşturur
    /// </summary>
    string CreateKey(string prefix, params object[] parameters);

    /// <summary>
    /// Cache süresini alır
    /// </summary>
    TimeSpan GetCacheDuration(string cacheType);

    /// <summary>
    /// GetOrSet işlemi
    /// </summary>
    Task<T> GetOrSetAsync<T>(string key, Func<Task<T>> factory, TimeSpan? expiration = null);

    /// <summary>
    /// Cache istatistikleri
    /// </summary>
    Task<object> GetStatisticsAsync();

    /// <summary>
    /// Uzmanlık alanı cache'ini temizler
    /// </summary>
    Task InvalidateUzmanlikAlaniCacheAsync();

    /// <summary>
    /// Terapist cache'ini temizler
    /// </summary>
    Task InvalidateTerapistCacheAsync();

    /// <summary>
    /// Danışan cache'ini temizler
    /// </summary>
    Task InvalidateDanisanCacheAsync();
}