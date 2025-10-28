using RehabilitasyonRandevuSistemi.Services;

namespace RehabilitasyonRandevuSistemi.Extensions;

/// <summary>
/// 🗄️ Cache işlemleri için extension method'lar
/// </summary>
public static class CacheExtensions
{
    /// <summary>
    /// Danışan ile ilgili cache'leri temizler
    /// </summary>
    public static async Task InvalidateDanisanCacheAsync(this ICacheService cacheService)
    {
        // Pattern-based temizleme
        await cacheService.RemoveByPatternAsync("danisanlar_*");
        await cacheService.RemoveAsync("all_danisan");
    }

    /// <summary>
    /// Terapist ile ilgili cache'leri temizler
    /// </summary>
    public static async Task InvalidateTerapistCacheAsync(this ICacheService cacheService)
    {
        // Pattern-based temizleme
        await cacheService.RemoveByPatternAsync("terapistler_*");
        await cacheService.RemoveAsync("all_terapist");
    }

    /// <summary>
    /// Kullanıcı ile ilgili cache'leri temizler
    /// </summary>
    public static async Task InvalidateKullaniciCacheAsync(this ICacheService cacheService)
    {
        // ✅ Daha agresif temizleme - tüm kullanıcı cache'lerini temizle
        await cacheService.RemoveByPatternAsync("kullanicilar");
        await cacheService.RemoveAsync("all_kullanici");
        
        // ✅ Ek güvenlik için tüm cache'i temizle
        await cacheService.ClearAsync();
    }

    /// <summary>
    /// Randevu ile ilgili cache'leri temizler
    /// </summary>
    public static async Task InvalidateRandevuCacheAsync(this ICacheService cacheService)
    {
        // Pattern-based temizleme
        await cacheService.RemoveByPatternAsync("randevular_*");
        await cacheService.RemoveAsync("all_randevu");
    }

    /// <summary>
    /// Uzmanlık alanı kategorisi ile ilgili cache'leri temizler
    /// </summary>
    public static async Task InvalidateUzmanlikAlaniCacheAsync(this ICacheService cacheService)
    {
        // Pattern-based temizleme
        await cacheService.RemoveByPatternAsync("uzmanlik_alani_*");
        await cacheService.RemoveAsync("all_uzmanlik_alani");
        
        // Terapist cache'lerini de temizle çünkü uzmanlık alanı bilgisi içeriyor
        await cacheService.InvalidateTerapistCacheAsync();
    }

    /// <summary>
    /// Tüm cache'leri temizler
    /// </summary>
    public static async Task InvalidateAllCacheAsync(this ICacheService cacheService)
    {
        await cacheService.InvalidateDanisanCacheAsync();
        await cacheService.InvalidateTerapistCacheAsync();
        await cacheService.InvalidateKullaniciCacheAsync();
        await cacheService.InvalidateRandevuCacheAsync();
        await cacheService.InvalidateUzmanlikAlaniCacheAsync();
    }
} 