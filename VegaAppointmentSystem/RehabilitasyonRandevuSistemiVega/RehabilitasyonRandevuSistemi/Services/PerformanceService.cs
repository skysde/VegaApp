using System.Diagnostics;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace RehabilitasyonRandevuSistemi.Services;

/// <summary>
/// 📈 Performans izleme ve optimizasyon servisi - Enterprise Level
/// </summary>
public class PerformanceService : IPerformanceService
{
    private readonly ILogger<PerformanceService> _logger;
    private readonly ICacheService _cacheService;
    private readonly Dictionary<string, List<long>> _operationTimes = new();
    private readonly Dictionary<string, long> _operationCounts = new();
    private readonly object _lockObject = new();

    public PerformanceService(ILogger<PerformanceService> logger, ICacheService cacheService)
    {
        _logger = logger;
        _cacheService = cacheService;
    }

    #region 🎯 Performance Monitoring

    /// <summary>
    /// İşlem süresini ölçer (async)
    /// </summary>
    public async Task<T> MeasureAsync<T>(string operationName, Func<Task<T>> operation)
    {
        var stopwatch = Stopwatch.StartNew();
        try
        {
            var result = await operation();
            stopwatch.Stop();
            
            RecordOperation(operationName, stopwatch.ElapsedMilliseconds);
            
            _logger.LogDebug("Operation {OperationName} completed in {ElapsedMs}ms", 
                operationName, stopwatch.ElapsedMilliseconds);
            
            return result;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogError(ex, "Operation {OperationName} failed after {ElapsedMs}ms", 
                operationName, stopwatch.ElapsedMilliseconds);
            throw;
        }
    }

    /// <summary>
    /// İşlem süresini ölçer (sync)
    /// </summary>
    public T Measure<T>(string operationName, Func<T> operation)
    {
        var stopwatch = Stopwatch.StartNew();
        try
        {
            var result = operation();
            stopwatch.Stop();
            
            RecordOperation(operationName, stopwatch.ElapsedMilliseconds);
            
            _logger.LogDebug("Operation {OperationName} completed in {ElapsedMs}ms", 
                operationName, stopwatch.ElapsedMilliseconds);
            
            return result;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogError(ex, "Operation {OperationName} failed after {ElapsedMs}ms", 
                operationName, stopwatch.ElapsedMilliseconds);
            throw;
        }
    }

    /// <summary>
    /// Performans istatistiklerini getirir
    /// </summary>
    public async Task<PerformanceStatistics> GetStatisticsAsync()
    {
        return await Task.FromResult(new PerformanceStatistics
        {
            TotalOperations = _operationCounts.Values.Sum(),
            SlowOperations = _operationTimes.Values
                .SelectMany(times => times)
                .Count(time => time > 1000), // 1 saniyeden yavaş işlemler
            AverageExecutionTime = _operationTimes.Values
                .SelectMany(times => times)
                .DefaultIfEmpty(0)
                .Average(),
            MaxExecutionTime = _operationTimes.Values
                .SelectMany(times => times)
                .DefaultIfEmpty(0)
                .Max(),
            MinExecutionTime = _operationTimes.Values
                .SelectMany(times => times)
                .DefaultIfEmpty(0)
                .Min(),
            OperationCounts = new Dictionary<string, long>(_operationCounts),
            AverageTimes = _operationTimes.ToDictionary(
                kvp => kvp.Key,
                kvp => kvp.Value.DefaultIfEmpty(0).Average()
            ),
            LastUpdated = DateTime.Now
        });
    }

    /// <summary>
    /// Performans raporu oluşturur
    /// </summary>
    public async Task<PerformanceReport> GenerateReportAsync()
    {
        var statistics = await GetStatisticsAsync();
        var memoryUsage = await GetMemoryUsageAsync();
        var cacheHitRatio = await CalculateCacheHitRatioAsync();
        
        var report = new PerformanceReport
        {
            Statistics = statistics,
            MemoryUsage = memoryUsage,
            CacheHitRatio = cacheHitRatio,
            GeneratedAt = DateTime.Now
        };

        // Öneriler oluştur
        report.Recommendations = GenerateRecommendations(statistics, memoryUsage, cacheHitRatio);
        report.Issues = DetectIssues(statistics, memoryUsage);

        return report;
    }

    #endregion

    #region 🔍 Query Optimization

    /// <summary>
    /// Query optimizasyonu uygular
    /// </summary>
    public async Task OptimizeQueryAsync<T>(IQueryable<T> query) where T : class
    {
        try
        {
            // Query plan analizi
            var queryString = query?.ToString() ?? string.Empty;
            _logger.LogDebug("Optimizing query: {Query}", queryString);

            // AsNoTracking önerisi
            if (!queryString.Contains("AsNoTracking"))
            {
                _logger.LogWarning("Consider using AsNoTracking() for read-only queries");
            }

            // Include optimizasyonu
            if (queryString.Contains("Include"))
            {
                _logger.LogWarning("Review Include() statements for potential N+1 problems");
            }

            await Task.CompletedTask;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Query optimization failed");
        }
    }

    /// <summary>
    /// N+1 query problemini tespit eder
    /// </summary>
    public Task<bool> DetectNPlusOneProblemAsync<T>(IQueryable<T> query) where T : class
    {
        try
        {
            var queryString = query?.ToString() ?? string.Empty;
            
            // Basit N+1 tespiti
            var hasInclude = queryString.Contains("Include");
            var hasNavigationProperties = typeof(T).GetProperties()
                .Any(p => p.PropertyType.IsClass && p.PropertyType != typeof(string));

            if (hasInclude && hasNavigationProperties)
            {
                _logger.LogWarning("Potential N+1 query problem detected in {Type}", typeof(T).Name);
                return Task.FromResult(true);
            }

            return Task.FromResult(false);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "N+1 detection failed");
            return Task.FromResult(false);
        }
    }

    /// <summary>
    /// Lazy loading sorunlarını tespit eder
    /// </summary>
    public Task<List<string>> DetectLazyLoadingIssuesAsync<T>(IQueryable<T> query) where T : class
    {
        var issues = new List<string>();

        try
        {
            var queryString = query?.ToString() ?? string.Empty;
            var entityType = typeof(T);

            // Navigation property kontrolü
            var navigationProperties = entityType.GetProperties()
                .Where(p => p.PropertyType.IsClass && p.PropertyType != typeof(string))
                .ToList();

            foreach (var prop in navigationProperties)
            {
                if (!queryString.Contains($"Include({prop.Name}"))
                {
                    issues.Add($"Navigation property '{prop.Name}' might cause lazy loading");
                }
            }

            return Task.FromResult(issues);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Lazy loading detection failed");
            return Task.FromResult(new List<string> { "Lazy loading detection failed" });
        }
    }

    #endregion

    #region 📊 Memory Management

    /// <summary>
    /// Memory kullanımını izler
    /// </summary>
    public async Task<MemoryUsageInfo> GetMemoryUsageAsync()
    {
        return await Task.FromResult(new MemoryUsageInfo
        {
            TotalMemory = GC.GetTotalMemory(false),
            UsedMemory = Process.GetCurrentProcess().WorkingSet64,
            AvailableMemory = GC.GetTotalMemory(false),
            MemoryUsagePercentage = (double)Process.GetCurrentProcess().WorkingSet64 / GC.GetTotalMemory(false) * 100,
            Gen0Collections = GC.CollectionCount(0),
            Gen1Collections = GC.CollectionCount(1),
            Gen2Collections = GC.CollectionCount(2)
        });
    }

    /// <summary>
    /// Memory leak tespit eder
    /// </summary>
    public async Task<bool> DetectMemoryLeakAsync()
    {
        var memoryUsage = await GetMemoryUsageAsync();
        
        // Basit memory leak tespiti
        if (memoryUsage.MemoryUsagePercentage > 80)
        {
            _logger.LogWarning("High memory usage detected: {Percentage}%", memoryUsage.MemoryUsagePercentage);
            return true;
        }

        return false;
    }

    /// <summary>
    /// Garbage collection önerileri
    /// </summary>
    public async Task<List<string>> GetGCOptimizationSuggestionsAsync()
    {
        var suggestions = new List<string>();
        var memoryUsage = await GetMemoryUsageAsync();

        if (memoryUsage.Gen2Collections > memoryUsage.Gen1Collections)
        {
            suggestions.Add("Consider reducing object lifetime to avoid Gen2 collections");
        }

        if (memoryUsage.MemoryUsagePercentage > 70)
        {
            suggestions.Add("High memory usage detected, consider implementing object pooling");
        }

        return suggestions;
    }

    #endregion

    #region 🚀 Caching Optimization

    /// <summary>
    /// Cache hit ratio hesaplar
    /// </summary>
    public async Task<double> CalculateCacheHitRatioAsync()
    {
        try
        {
            var statistics = await _cacheService.GetStatisticsAsync();
            var hitRatioProperty = statistics.GetType().GetProperty("HitRatio");
            return hitRatioProperty != null ? (double)hitRatioProperty.GetValue(statistics)! : 0.0;
        }
        catch
        {
            return 0.0;
        }
    }

    /// <summary>
    /// Cache optimizasyon önerileri
    /// </summary>
    public async Task<List<string>> GetCacheOptimizationSuggestionsAsync()
    {
        var suggestions = new List<string>();
        var hitRatio = await CalculateCacheHitRatioAsync();

        if (hitRatio < 0.7)
        {
            suggestions.Add("Cache hit ratio is low, consider increasing cache expiration time");
        }

        if (hitRatio > 0.95)
        {
            suggestions.Add("Cache hit ratio is very high, consider reducing cache size");
        }

        return suggestions;
    }

    /// <summary>
    /// Cache stratejisi önerir
    /// </summary>
    public async Task<CacheStrategy> RecommendCacheStrategyAsync(string operationType)
    {
        var strategy = new CacheStrategy
        {
            StrategyType = operationType.ToLower() switch
            {
                "read" => "Read-Through",
                "write" => "Write-Through",
                "update" => "Write-Behind",
                _ => "Cache-Aside"
            },
            ExpirationTime = TimeSpan.FromMinutes(30),
            MaxSize = 1000
        };

        strategy.Recommendations.Add($"Use {strategy.StrategyType} pattern for {operationType} operations");
        
        return await Task.FromResult(strategy);
    }

    #endregion

    #region 🔧 Helper Methods

    private void RecordOperation(string operationName, long elapsedMs)
    {
        lock (_lockObject)
        {
            if (!_operationTimes.ContainsKey(operationName))
            {
                _operationTimes[operationName] = new List<long>();
            }
            
            _operationTimes[operationName].Add(elapsedMs);
            
            if (!_operationCounts.ContainsKey(operationName))
            {
                _operationCounts[operationName] = 0;
            }
            
            _operationCounts[operationName]++;
        }
    }

    private List<string> GenerateRecommendations(PerformanceStatistics statistics, MemoryUsageInfo memoryUsage, double cacheHitRatio)
    {
        var recommendations = new List<string>();

        if (statistics.AverageExecutionTime > 1000)
        {
            recommendations.Add("Average execution time is high, consider query optimization");
        }

        if (memoryUsage.MemoryUsagePercentage > 80)
        {
            recommendations.Add("High memory usage, consider implementing caching strategy");
        }

        if (cacheHitRatio < 0.7)
        {
            recommendations.Add("Low cache hit ratio, consider increasing cache expiration time");
        }

        return recommendations;
    }

    private List<string> DetectIssues(PerformanceStatistics statistics, MemoryUsageInfo memoryUsage)
    {
        var issues = new List<string>();

        if (statistics.SlowOperations > statistics.TotalOperations * 0.1)
        {
            issues.Add("More than 10% of operations are slow");
        }

        if (memoryUsage.MemoryUsagePercentage > 90)
        {
            issues.Add("Critical memory usage level");
        }

        return issues;
    }

    #endregion
}
