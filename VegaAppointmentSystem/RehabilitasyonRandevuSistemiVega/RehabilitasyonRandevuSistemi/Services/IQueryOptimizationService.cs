using Microsoft.EntityFrameworkCore;

namespace RehabilitasyonRandevuSistemi.Services;

/// <summary>
/// 🔍 Query optimizasyonu için service interface
/// </summary>
public interface IQueryOptimizationService
{
    /// <summary>
    /// Query'yi optimize eder
    /// </summary>
    IQueryable<T> OptimizeQuery<T>(IQueryable<T> query) where T : class;
    
    /// <summary>
    /// N+1 problem tespiti yapar
    /// </summary>
    Task<bool> DetectNPlusOneProblemAsync<T>(IQueryable<T> query) where T : class;
    
    /// <summary>
    /// Lazy loading sorunlarını tespit eder
    /// </summary>
    Task<List<string>> DetectLazyLoadingIssuesAsync<T>(IQueryable<T> query) where T : class;
    
    /// <summary>
    /// Query performansını analiz eder
    /// </summary>
    Task<QueryPerformanceReport> AnalyzeQueryPerformanceAsync<T>(IQueryable<T> query) where T : class;
    
    /// <summary>
    /// AsNoTracking önerisi yapar
    /// </summary>
    IQueryable<T> SuggestAsNoTracking<T>(IQueryable<T> query) where T : class;
    
    /// <summary>
    /// Include optimizasyonu yapar
    /// </summary>
    IQueryable<T> OptimizeIncludes<T>(IQueryable<T> query) where T : class;
}

/// <summary>
/// 📊 Query performans raporu
/// </summary>
public class QueryPerformanceReport
{
    public string QueryString { get; set; } = string.Empty;
    public bool HasNPlusOneProblem { get; set; }
    public bool HasLazyLoadingIssues { get; set; }
    public List<string> LazyLoadingIssues { get; set; } = new();
    public bool ShouldUseAsNoTracking { get; set; }
    public List<string> Recommendations { get; set; } = new();
    public DateTime AnalyzedAt { get; set; } = DateTime.Now;
}
