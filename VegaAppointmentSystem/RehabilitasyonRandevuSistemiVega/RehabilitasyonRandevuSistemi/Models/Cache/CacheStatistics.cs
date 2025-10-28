namespace RehabilitasyonRandevuSistemi.Models.Cache;

/// <summary>
/// 📊 Cache istatistikleri modeli
/// </summary>
public class CacheStatistics
{
    /// <summary>
    /// Toplam cache key sayısı
    /// </summary>
    public int TotalKeys { get; set; }

    /// <summary>
    /// Cache hit sayısı
    /// </summary>
    public long HitCount { get; set; }

    /// <summary>
    /// Cache miss sayısı
    /// </summary>
    public long MissCount { get; set; }

    /// <summary>
    /// Hit oranı (yüzde)
    /// </summary>
    public double HitRatio { get; set; }

    /// <summary>
    /// Toplam istek sayısı
    /// </summary>
    public long TotalRequests { get; set; }

    /// <summary>
    /// Son erişim zamanı
    /// </summary>
    public DateTime LastAccess { get; set; }

    /// <summary>
    /// Memory kullanımı (MB)
    /// </summary>
    public double MemoryUsageMB { get; set; }

    /// <summary>
    /// En çok kullanılan key'ler
    /// </summary>
    public List<CacheKeyUsage> TopKeys { get; set; } = new();

    /// <summary>
    /// Cache key kullanım bilgisi
    /// </summary>
    public class CacheKeyUsage
    {
        public string Key { get; set; } = string.Empty;
        public int UsageCount { get; set; }
        public DateTime LastUsed { get; set; }
    }
}
