using Microsoft.Extensions.Caching.Memory;
using System.Collections.Concurrent;

namespace RehabilitasyonRandevuSistemi.Services;

/// <summary>
/// 🚀 Cache servisi implementasyonu - Sadece Memory Cache
/// </summary>
public class CacheService : ICacheService
{
    private readonly IMemoryCache _memoryCache;
    private readonly ILogger<CacheService> _logger;
    private readonly ConcurrentDictionary<string, byte> _cacheKeys = new();
    private long _hitCount = 0;
    private long _missCount = 0;

    public CacheService(IMemoryCache memoryCache, ILogger<CacheService> logger)
    {
        _memoryCache = memoryCache;
        _logger = logger;
    }

    /// <summary>
    /// Cache'den değer alır
    /// </summary>
    public Task<T?> GetAsync<T>(string key)
    {
        try
        {
            if (_memoryCache.TryGetValue(key, out T? value))
            {
                Interlocked.Increment(ref _hitCount);
                _logger.LogDebug("Cache hit: {Key}", key);
                return Task.FromResult(value);
            }

            Interlocked.Increment(ref _missCount);
            _logger.LogDebug("Cache miss: {Key}", key);
            return Task.FromResult(default(T));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Cache get işlemi sırasında hata oluştu. Key: {Key}", key);
            return Task.FromResult(default(T));
        }
    }

    /// <summary>
    /// Cache'e değer set eder
    /// </summary>
    public Task SetAsync<T>(string key, T value, TimeSpan? expiration = null)
    {
        try
        {
            var cacheDuration = expiration ?? GetCacheDuration(GetCacheTypeFromKey(key));
            
            // Memory cache'e kaydet
            _memoryCache.Set(key, value, cacheDuration);
            _cacheKeys.TryAdd(key, 0);

            _logger.LogDebug("Cache set: {Key}, Duration: {Duration}", key, cacheDuration);
            return Task.CompletedTask;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Cache set işlemi sırasında hata oluştu. Key: {Key}", key);
            return Task.CompletedTask;
        }
    }

    /// <summary>
    /// Cache'den değer siler
    /// </summary>
    public Task RemoveAsync(string key)
    {
        try
        {
            _memoryCache.Remove(key);
            _cacheKeys.TryRemove(key, out _);
            _logger.LogDebug("Cache removed: {Key}", key);
            return Task.CompletedTask;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Cache remove işlemi sırasında hata oluştu. Key: {Key}", key);
            return Task.CompletedTask;
        }
    }

    /// <summary>
    /// Pattern ile cache'den değerleri siler
    /// </summary>
    public Task RemoveByPatternAsync(string pattern)
    {
        try
        {
            var keysToRemove = _cacheKeys.Keys
                .Where(k => k.StartsWith(pattern, StringComparison.OrdinalIgnoreCase))
                .ToList();
            
            foreach (var key in keysToRemove)
            {
                _memoryCache.Remove(key);
                _cacheKeys.TryRemove(key, out _);
            }

            _logger.LogDebug("Cache removed by pattern: {Pattern}, Count: {Count}", pattern, keysToRemove.Count);
            return Task.CompletedTask;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Cache remove by pattern işlemi sırasında hata oluştu. Pattern: {Pattern}", pattern);
            return Task.CompletedTask;
        }
    }

    /// <summary>
    /// Cache'de değer var mı kontrol eder
    /// </summary>
    public Task<bool> ExistsAsync(string key)
    {
        try
        {
            return Task.FromResult(_memoryCache.TryGetValue(key, out _));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Cache exists kontrolü sırasında hata oluştu. Key: {Key}", key);
            return Task.FromResult(false);
        }
    }

    /// <summary>
    /// Cache'i temizler
    /// </summary>
    public Task ClearAsync()
    {
        try
        {
            // Tüm key'leri temizle
            foreach (var key in _cacheKeys.Keys.ToList())
            {
                _memoryCache.Remove(key);
            }
            _cacheKeys.Clear();

            // Memory cache'i compact et
            if (_memoryCache is MemoryCache mc)
            {
                mc.Compact(1.0);
            }

            _logger.LogDebug("Cache cleared");
            return Task.CompletedTask;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Cache clear işlemi sırasında hata oluştu");
            return Task.CompletedTask;
        }
    }

    /// <summary>
    /// GetOrSet işlemi
    /// </summary>
    public async Task<T> GetOrSetAsync<T>(string key, Func<Task<T>> factory, TimeSpan? expiration = null)
    {
        try
        {
            var cachedValue = await GetAsync<T>(key);
            if (cachedValue != null)
            {
                return cachedValue;
            }

            var value = await factory();
            await SetAsync(key, value, expiration);
            return value;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "GetOrSetAsync işlemi sırasında hata oluştu. Key: {Key}", key);
            return await factory();
        }
    }

    /// <summary>
    /// Cache istatistikleri
    /// </summary>
    public Task<object> GetStatisticsAsync()
    {
        try
        {
            var totalRequests = _hitCount + _missCount;
            var hitRatio = totalRequests > 0 ? (double)_hitCount / totalRequests : 0;

            return Task.FromResult<object>(new
            {
                TotalKeys = _cacheKeys.Count,
                HitCount = _hitCount,
                MissCount = _missCount,
                HitRatio = Math.Round(hitRatio * 100, 2),
                TotalRequests = totalRequests,
                LastAccess = DateTime.Now
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Cache istatistikleri getirilirken hata oluştu");
            return Task.FromResult<object>(new { });
        }
    }



    /// <summary>
    /// Cache key oluşturur
    /// </summary>
    public string CreateKey(string prefix, params object[] parameters)
    {
        var keyParts = new List<string> { prefix };
        keyParts.AddRange(parameters.Select(p => p?.ToString() ?? "null"));
        return string.Join(":", keyParts);
    }

    /// <summary>
    /// Cache süresini alır
    /// </summary>
    public TimeSpan GetCacheDuration(string cacheType)
    {
        return cacheType switch
        {
            "devamsizlik_statistics" => TimeSpan.FromMinutes(30),
            "devamsizlik_list" => TimeSpan.FromMinutes(15),
            "devamsizlik_grafik" => TimeSpan.FromMinutes(60),
            "devamsizlik_audit" => TimeSpan.FromMinutes(10),
            "user_permissions" => TimeSpan.FromHours(1),
            "entity_data" => TimeSpan.FromMinutes(20),
            _ => TimeSpan.FromMinutes(10)
        };
    }

    /// <summary>
    /// Key'den cache tipini çıkarır
    /// </summary>
    private string GetCacheTypeFromKey(string key)
    {
        if (key.Contains("devamsizlik_statistics")) return "devamsizlik_statistics";
        if (key.Contains("devamsizlik_list")) return "devamsizlik_list";
        if (key.Contains("devamsizlik_grafik")) return "devamsizlik_grafik";
        if (key.Contains("devamsizlik_audit")) return "devamsizlik_audit";
        if (key.Contains("user_permissions")) return "user_permissions";
        if (key.Contains("entity_data")) return "entity_data";
        return "default";
    }

    /// <summary>
    /// Uzmanlık alanı cache'ini temizler
    /// </summary>
    public Task InvalidateUzmanlikAlaniCacheAsync()
    {
        try
        {
            _logger.LogInformation("Uzmanlık alanı cache'i temizleniyor...");
            
            // Tüm cache'i temizle - daha agresif yaklaşım
            _logger.LogInformation("Tüm cache temizleniyor...");
            ClearAsync().Wait();
            
            _logger.LogInformation("Uzmanlık alanı cache'i başarıyla temizlendi (tüm cache temizlendi)");
            return Task.CompletedTask;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Uzmanlık alanı cache'i temizlenirken hata oluştu");
            return Task.CompletedTask;
        }
    }

    /// <summary>
    /// Terapist cache'ini temizler
    /// </summary>
    public Task InvalidateTerapistCacheAsync()
    {
        try
        {
            _logger.LogInformation("Terapist cache'i temizleniyor...");
            
            // Tüm cache'i temizle - daha agresif yaklaşım
            _logger.LogInformation("Tüm cache temizleniyor...");
            ClearAsync().Wait();
            
            _logger.LogInformation("Terapist cache'i başarıyla temizlendi (tüm cache temizlendi)");
            return Task.CompletedTask;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Terapist cache'i temizlenirken hata oluştu");
            return Task.CompletedTask;
        }
    }

    /// <summary>
    /// Danışan cache'ini temizler
    /// </summary>
    public Task InvalidateDanisanCacheAsync()
    {
        try
        {
            _logger.LogInformation("Danışan cache'i temizleniyor...");
            
            // Tüm cache'i temizle - daha agresif yaklaşım
            _logger.LogInformation("Tüm cache temizleniyor...");
            ClearAsync().Wait();
            
            _logger.LogInformation("Danışan cache'i başarıyla temizlendi (tüm cache temizlendi)");
            return Task.CompletedTask;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Danışan cache'i temizlenirken hata oluştu");
            return Task.CompletedTask;
        }
    }
}
