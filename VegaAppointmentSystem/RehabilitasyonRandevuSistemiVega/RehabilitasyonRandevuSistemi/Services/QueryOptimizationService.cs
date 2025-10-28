using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace RehabilitasyonRandevuSistemi.Services;

/// <summary>
/// 🔍 Query optimizasyonu için service implementasyonu
/// </summary>
public class QueryOptimizationService : IQueryOptimizationService
{
    private readonly ILogger<QueryOptimizationService> _logger;

    public QueryOptimizationService(ILogger<QueryOptimizationService> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Query'yi optimize eder
    /// </summary>
    public IQueryable<T> OptimizeQuery<T>(IQueryable<T> query) where T : class
    {
        try
        {
            // AsNoTracking önerisi
            query = SuggestAsNoTracking(query);
            
            // Include optimizasyonu
            query = OptimizeIncludes(query);
            
            _logger.LogDebug("Query optimized for {Type}", typeof(T).Name);
            return query;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Query optimization failed for {Type}", typeof(T).Name);
            return query;
        }
    }

    /// <summary>
    /// N+1 problem tespiti yapar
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
            _logger.LogError(ex, "N+1 detection failed for {Type}", typeof(T).Name);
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
            _logger.LogError(ex, "Lazy loading detection failed for {Type}", typeof(T).Name);
            return Task.FromResult(new List<string> { "Lazy loading detection failed" });
        }
    }

    /// <summary>
    /// Query performansını analiz eder
    /// </summary>
    public async Task<QueryPerformanceReport> AnalyzeQueryPerformanceAsync<T>(IQueryable<T> query) where T : class
    {
        var report = new QueryPerformanceReport
        {
            QueryString = query?.ToString() ?? string.Empty
        };

        try
        {
            // N+1 problem tespiti
            report.HasNPlusOneProblem = await DetectNPlusOneProblemAsync(query ?? throw new ArgumentNullException(nameof(query)));
            
            // Lazy loading sorunları
            report.LazyLoadingIssues = await DetectLazyLoadingIssuesAsync(query);
            report.HasLazyLoadingIssues = report.LazyLoadingIssues.Any();
            
            // AsNoTracking önerisi
            report.ShouldUseAsNoTracking = ShouldSuggestAsNoTracking(query);
            
            // Öneriler oluştur
            report.Recommendations = GenerateRecommendations(report);
            
            _logger.LogDebug("Query performance analyzed for {Type}", typeof(T).Name);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Query performance analysis failed for {Type}", typeof(T).Name);
        }

        return report;
    }

    /// <summary>
    /// AsNoTracking önerisi yapar
    /// </summary>
    public IQueryable<T> SuggestAsNoTracking<T>(IQueryable<T> query) where T : class
    {
        try
        {
            if (ShouldSuggestAsNoTracking(query))
            {
                _logger.LogDebug("AsNoTracking suggested for {Type}", typeof(T).Name);
                return query.AsNoTracking();
            }
            
            return query;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "AsNoTracking suggestion failed for {Type}", typeof(T).Name);
            return query;
        }
    }

    /// <summary>
    /// Include optimizasyonu yapar
    /// </summary>
    public IQueryable<T> OptimizeIncludes<T>(IQueryable<T> query) where T : class
    {
        try
        {
            // Bu metod şu anda basit bir implementasyon
            // Gelecekte daha gelişmiş include optimizasyonu eklenebilir
            return query;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Include optimization failed for {Type}", typeof(T).Name);
            return query;
        }
    }

    /// <summary>
    /// AsNoTracking önerisi yapılmalı mı kontrol eder
    /// </summary>
    private bool ShouldSuggestAsNoTracking<T>(IQueryable<T> query) where T : class
    {
        var queryString = query?.ToString() ?? string.Empty;
        
        // Zaten AsNoTracking kullanılmışsa öneri yapma
        if (queryString.Contains("AsNoTracking"))
            return false;
            
        // Read-only operasyonlar için AsNoTracking öner
        return true;
    }

    /// <summary>
    /// Öneriler oluşturur
    /// </summary>
    private List<string> GenerateRecommendations(QueryPerformanceReport report)
    {
        var recommendations = new List<string>();

        if (report.HasNPlusOneProblem)
        {
            recommendations.Add("Consider using Include() to avoid N+1 queries");
        }

        if (report.HasLazyLoadingIssues)
        {
            recommendations.Add("Add Include() statements for navigation properties");
        }

        if (report.ShouldUseAsNoTracking)
        {
            recommendations.Add("Use AsNoTracking() for read-only queries");
        }

        if (!report.HasNPlusOneProblem && !report.HasLazyLoadingIssues && !report.ShouldUseAsNoTracking)
        {
            recommendations.Add("Query appears to be well optimized");
        }

        return recommendations;
    }
}
