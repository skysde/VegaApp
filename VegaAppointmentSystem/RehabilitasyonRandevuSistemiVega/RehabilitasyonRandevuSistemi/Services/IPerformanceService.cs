using System.Diagnostics;

namespace RehabilitasyonRandevuSistemi.Services;

/// <summary>
/// 📈 Performans izleme ve optimizasyon servisi - Enterprise Level
/// </summary>
public interface IPerformanceService
{
    #region 🎯 Performance Monitoring
    
    /// <summary>
    /// İşlem süresini ölçer
    /// </summary>
    Task<T> MeasureAsync<T>(string operationName, Func<Task<T>> operation);
    
    /// <summary>
    /// İşlem süresini ölçer (sync)
    /// </summary>
    T Measure<T>(string operationName, Func<T> operation);
    
    /// <summary>
    /// Performans istatistiklerini getirir
    /// </summary>
    Task<PerformanceStatistics> GetStatisticsAsync();
    
    /// <summary>
    /// Performans raporu oluşturur
    /// </summary>
    Task<PerformanceReport> GenerateReportAsync();
    
    #endregion

    #region 🔍 Query Optimization
    
    /// <summary>
    /// Query optimizasyonu uygular
    /// </summary>
    Task OptimizeQueryAsync<T>(IQueryable<T> query) where T : class;
    
    /// <summary>
    /// N+1 query problemini tespit eder
    /// </summary>
    Task<bool> DetectNPlusOneProblemAsync<T>(IQueryable<T> query) where T : class;
    
    /// <summary>
    /// Lazy loading sorunlarını tespit eder
    /// </summary>
    Task<List<string>> DetectLazyLoadingIssuesAsync<T>(IQueryable<T> query) where T : class;
    
    #endregion

    #region 📊 Memory Management
    
    /// <summary>
    /// Memory kullanımını izler
    /// </summary>
    Task<MemoryUsageInfo> GetMemoryUsageAsync();
    
    /// <summary>
    /// Memory leak tespit eder
    /// </summary>
    Task<bool> DetectMemoryLeakAsync();
    
    /// <summary>
    /// Garbage collection önerileri
    /// </summary>
    Task<List<string>> GetGCOptimizationSuggestionsAsync();
    
    #endregion

    #region 🚀 Caching Optimization
    
    /// <summary>
    /// Cache hit ratio hesaplar
    /// </summary>
    Task<double> CalculateCacheHitRatioAsync();
    
    /// <summary>
    /// Cache optimizasyon önerileri
    /// </summary>
    Task<List<string>> GetCacheOptimizationSuggestionsAsync();
    
    /// <summary>
    /// Cache stratejisi önerir
    /// </summary>
    Task<CacheStrategy> RecommendCacheStrategyAsync(string operationType);
    
    #endregion
}

/// <summary>
/// 📊 Performans metriği
/// </summary>
public class PerformanceMetric
{
    public string OperationName { get; set; } = string.Empty;
    public TimeSpan Duration { get; set; }
    public DateTime Timestamp { get; set; }
    public bool IsSuccess { get; set; }
    public Dictionary<string, object> AdditionalData { get; set; } = new();
}

/// <summary>
/// 📊 Performans istatistikleri
/// </summary>
public class PerformanceStatistics
{
    public long TotalOperations { get; set; }
    public long SlowOperations { get; set; }
    public double AverageExecutionTime { get; set; }
    public double MaxExecutionTime { get; set; }
    public double MinExecutionTime { get; set; }
    public Dictionary<string, long> OperationCounts { get; set; } = new();
    public Dictionary<string, double> AverageTimes { get; set; } = new();
    public DateTime LastUpdated { get; set; }
}

/// <summary>
/// 📈 Performans raporu
/// </summary>
public class PerformanceReport
{
    public PerformanceStatistics Statistics { get; set; } = new();
    public List<string> Recommendations { get; set; } = new();
    public List<string> Issues { get; set; } = new();
    public MemoryUsageInfo MemoryUsage { get; set; } = new();
    public double CacheHitRatio { get; set; }
    public DateTime GeneratedAt { get; set; }
    
    // View'da kullanılan property'ler
    public double AverageCpuUsage { get; set; }
    public double AverageMemoryUsageMB { get; set; }
    public string DatabasePerformanceSummary { get; set; } = string.Empty;
    public string CachePerformanceSummary { get; set; } = string.Empty;
}

/// <summary>
/// 💾 Memory kullanım bilgisi
/// </summary>
public class MemoryUsageInfo
{
    public long TotalMemory { get; set; }
    public long UsedMemory { get; set; }
    public long AvailableMemory { get; set; }
    public double MemoryUsagePercentage { get; set; }
    public long Gen0Collections { get; set; }
    public long Gen1Collections { get; set; }
    public long Gen2Collections { get; set; }
}

/// <summary>
/// 🗄️ Cache stratejisi
/// </summary>
public class CacheStrategy
{
    public string StrategyType { get; set; } = string.Empty;
    public TimeSpan ExpirationTime { get; set; }
    public int MaxSize { get; set; }
    public List<string> Recommendations { get; set; } = new();
}
