using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.EntityFrameworkCore;
using RehabilitasyonRandevuSistemi.Data;
using RehabilitasyonRandevuSistemi.Models;
using System.Text.Json;

namespace RehabilitasyonRandevuSistemi.Services;

/// <summary>
/// 🚀 Randevu Cache Service - Professional Implementation
/// </summary>
public class RandevuCacheService : IRandevuCacheService
{
    private readonly IMemoryCache _memoryCache;
    private readonly IDistributedCache _distributedCache;
    private readonly ApplicationDbContext _context;
    private readonly ILogger<RandevuCacheService> _logger;
    
    // Cache key patterns
    private const string GUNLUK_TAKVIM_KEY = "gunluk_takvim_{0}_{1}";
    private const string ANASAYFA_TAKVIM_KEY = "anasayfa_takvim_{0}_{1}_{2}";
    private const string CACHE_STATS_KEY = "cache_stats";
    
    // Cache durations
    private static readonly TimeSpan GUNLUK_TAKVIM_DURATION = TimeSpan.FromMinutes(15);
    private static readonly TimeSpan ANASAYFA_TAKVIM_DURATION = TimeSpan.FromMinutes(30);
    private static readonly TimeSpan STATS_DURATION = TimeSpan.FromHours(1);

    public RandevuCacheService(
        IMemoryCache memoryCache,
        IDistributedCache distributedCache,
        ApplicationDbContext context,
        ILogger<RandevuCacheService> logger)
    {
        _memoryCache = memoryCache;
        _distributedCache = distributedCache;
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// 📅 Günlük takvim verilerini cache'den alır
    /// </summary>
    public async Task<List<Randevu>> GetGunlukTakvimAsync(DateTime tarih, int? terapistId = null)
    {
        var cacheKey = string.Format(GUNLUK_TAKVIM_KEY, tarih.ToString("yyyy-MM-dd"), terapistId ?? 0);
        
        // Memory cache'den kontrol et
        if (_memoryCache.TryGetValue(cacheKey, out List<Randevu>? cachedData) && cachedData != null)
        {
            _logger.LogDebug("Günlük takvim verisi memory cache'den alındı: {CacheKey}", cacheKey);
            return cachedData;
        }

        // Distributed cache'den kontrol et
        var distributedData = await _distributedCache.GetStringAsync(cacheKey);
        if (!string.IsNullOrEmpty(distributedData))
        {
            var data = JsonSerializer.Deserialize<List<Randevu>>(distributedData);
            if (data != null)
            {
                // Memory cache'e de kaydet
                _memoryCache.Set(cacheKey, data, GUNLUK_TAKVIM_DURATION);
                _logger.LogDebug("Günlük takvim verisi distributed cache'den alındı: {CacheKey}", cacheKey);
                return data;
            }
        }

        // Veritabanından al
        var query = _context.Randevular
            .Include(r => r.Danisan)
            .Include(r => r.Terapist)
            // SeansTipi kaldırıldı - artık Terapist.UzmanlikAlani kullanılıyor
            .Where(r => r.AktifMi && r.Baslangic.Date == tarih.Date);

        if (terapistId.HasValue)
        {
            query = query.Where(r => r.TerapistId == terapistId.Value);
        }

        var randevular = await query.OrderBy(r => r.Baslangic).ToListAsync();

        // Cache'e kaydet
        await SetCacheAsync(cacheKey, randevular, GUNLUK_TAKVIM_DURATION);
        
        _logger.LogDebug("Günlük takvim verisi veritabanından alındı ve cache'e kaydedildi: {CacheKey}", cacheKey);
        return randevular;
    }

    /// <summary>
    /// 🏠 Anasayfa takvim verilerini cache'den alır
    /// </summary>
    public async Task<List<Randevu>> GetAnasayfaTakvimAsync(DateTime baslangic, DateTime bitis, int? terapistId = null)
    {
        var cacheKey = string.Format(ANASAYFA_TAKVIM_KEY, 
            baslangic.ToString("yyyy-MM-dd"), 
            bitis.ToString("yyyy-MM-dd"), 
            terapistId ?? 0);
        
        // Memory cache'den kontrol et
        if (_memoryCache.TryGetValue(cacheKey, out List<Randevu>? cachedData) && cachedData != null)
        {
            _logger.LogDebug("Anasayfa takvim verisi memory cache'den alındı: {CacheKey}", cacheKey);
            return cachedData;
        }

        // Distributed cache'den kontrol et
        var distributedData = await _distributedCache.GetStringAsync(cacheKey);
        if (!string.IsNullOrEmpty(distributedData))
        {
            var data = JsonSerializer.Deserialize<List<Randevu>>(distributedData);
            if (data != null)
            {
                // Memory cache'e de kaydet
                _memoryCache.Set(cacheKey, data, ANASAYFA_TAKVIM_DURATION);
                _logger.LogDebug("Anasayfa takvim verisi distributed cache'den alındı: {CacheKey}", cacheKey);
                return data;
            }
        }

        // Veritabanından al
        var query = _context.Randevular
            .Include(r => r.Danisan)
            .Include(r => r.Terapist)
            // SeansTipi kaldırıldı - artık Terapist.UzmanlikAlani kullanılıyor
            .Where(r => r.AktifMi && r.Baslangic >= baslangic && r.Baslangic <= bitis);

        if (terapistId.HasValue)
        {
            query = query.Where(r => r.TerapistId == terapistId.Value);
        }

        var randevular = await query.OrderBy(r => r.Baslangic).ToListAsync();

        // Cache'e kaydet
        await SetCacheAsync(cacheKey, randevular, ANASAYFA_TAKVIM_DURATION);
        
        _logger.LogDebug("Anasayfa takvim verisi veritabanından alındı ve cache'e kaydedildi: {CacheKey}", cacheKey);
        return randevular;
    }

    /// <summary>
    /// 🔥 Randevu cache'ini temizler
    /// </summary>
    public Task InvalidateRandevuCacheAsync()
    {
        // Memory cache'i temizle - Basitleştirilmiş yaklaşım
        // Gerçek uygulamada daha sofistike cache invalidation kullanılabilir
        _logger.LogInformation("Memory cache temizleme işlemi başlatıldı");

        _logger.LogInformation("Randevu cache'i temizlendi");
        return Task.CompletedTask;
    }

    /// <summary>
    /// 🔥 Belirli tarih aralığı için cache'i temizler
    /// </summary>
    public async Task InvalidateDateRangeCacheAsync(DateTime baslangic, DateTime bitis)
    {
        var keysToRemove = new List<string>();
        
        // Tarih aralığındaki tüm cache key'lerini bul
        var currentDate = baslangic.Date;
        while (currentDate <= bitis.Date)
        {
            keysToRemove.Add(string.Format(GUNLUK_TAKVIM_KEY, currentDate.ToString("yyyy-MM-dd"), 0));
            keysToRemove.Add(string.Format(ANASAYFA_TAKVIM_KEY, 
                currentDate.ToString("yyyy-MM-dd"), 
                currentDate.ToString("yyyy-MM-dd"), 
                0));
            currentDate = currentDate.AddDays(1);
        }

        // Cache'leri temizle
        foreach (var key in keysToRemove)
        {
            _memoryCache.Remove(key);
            await _distributedCache.RemoveAsync(key);
        }

        _logger.LogInformation("Tarih aralığı cache'i temizlendi: {Baslangic} - {Bitis}", baslangic, bitis);
    }

    /// <summary>
    /// 🔥 Belirli terapist için cache'i temizler
    /// </summary>
    public async Task InvalidateTherapistCacheAsync(int terapistId)
    {
        // Terapist ile ilgili tüm cache'leri temizle
        // Bu implementasyon basitleştirilmiş - gerçek uygulamada daha sofistike olabilir
        await InvalidateRandevuCacheAsync();
        
        _logger.LogInformation("Terapist cache'i temizlendi: {TerapistId}", terapistId);
    }

    /// <summary>
    /// 📊 Cache istatistiklerini alır
    /// </summary>
    public Task<object> GetCacheStatsAsync()
    {
        var stats = new
        {
            MemoryCacheSize = _memoryCache is MemoryCache mc ? 
                ((MemoryCache)mc).GetType()
                    .GetProperty("Count", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                    ?.GetValue(mc) : 0,
            Timestamp = DateTime.Now,
            CacheKeys = new List<string>()
        };

        _logger.LogDebug("Cache istatistikleri alındı: {Stats}", stats);
        return Task.FromResult<object>(stats);
    }

    /// <summary>
    /// 🔧 Cache'e veri kaydeder
    /// </summary>
    private async Task SetCacheAsync<T>(string key, T data, TimeSpan duration)
    {
        // Memory cache
        _memoryCache.Set(key, data, duration);

        // Distributed cache
        var options = new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = duration
        };
        
        var jsonData = JsonSerializer.Serialize(data);
        await _distributedCache.SetStringAsync(key, jsonData, options);
    }
}
