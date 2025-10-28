using System.Diagnostics;

namespace RehabilitasyonRandevuSistemi.Services;

/// <summary>
/// ⚠️ Hata yönetimi servisi - Enterprise Level
/// </summary>
public interface IErrorHandlingService
{
    #region 🚨 Error Handling
    
    /// <summary>
    /// Hata yakalar ve işler
    /// </summary>
    Task<ErrorResult> HandleErrorAsync(Exception exception, string context = "");
    
    /// <summary>
    /// Hata loglar
    /// </summary>
    Task LogErrorAsync(Exception exception, string context = "", Dictionary<string, object>? additionalData = null);
    
    /// <summary>
    /// Kullanıcı dostu hata mesajı oluşturur
    /// </summary>
    Task<string> GetUserFriendlyMessageAsync(Exception exception);
    
    /// <summary>
    /// Hata kategorisini belirler
    /// </summary>
    Task<ErrorCategory> CategorizeErrorAsync(Exception exception);
    
    #endregion

    #region 📊 Error Analytics
    
    /// <summary>
    /// Hata istatistiklerini getirir
    /// </summary>
    Task<ErrorStatistics> GetErrorStatisticsAsync();
    
    /// <summary>
    /// Hata trendlerini analiz eder
    /// </summary>
    Task<ErrorTrendAnalysis> AnalyzeErrorTrendsAsync();
    
    /// <summary>
    /// Kritik hataları tespit eder
    /// </summary>
    Task<List<CriticalError>> GetCriticalErrorsAsync();
    
    /// <summary>
    /// Hata raporu oluşturur
    /// </summary>
    Task<ErrorReport> GenerateErrorReportAsync();
    
    #endregion

    #region 🔧 Error Recovery
    
    /// <summary>
    /// Hata kurtarma stratejisi uygular
    /// </summary>
    Task<RecoveryResult> AttemptRecoveryAsync(Exception exception, string context = "");
    
    /// <summary>
    /// Circuit breaker pattern uygular
    /// </summary>
    Task<bool> IsCircuitOpenAsync(string operation);
    
    /// <summary>
    /// Retry stratejisi uygular
    /// </summary>
    Task<T> ExecuteWithRetryAsync<T>(Func<Task<T>> operation, int maxRetries = 3);
    
    /// <summary>
    /// Fallback stratejisi uygular
    /// </summary>
    Task<T> ExecuteWithFallbackAsync<T>(Func<Task<T>> primaryOperation, Func<Task<T>> fallbackOperation);
    
    #endregion

    #region 🎯 Error Prevention
    
    /// <summary>
    /// Potansiyel hataları tespit eder
    /// </summary>
    Task<List<PotentialError>> DetectPotentialErrorsAsync();
    
    /// <summary>
    /// Hata önleme önerileri
    /// </summary>
    Task<List<string>> GetErrorPreventionSuggestionsAsync();
    
    /// <summary>
    /// Code quality analizi
    /// </summary>
    Task<CodeQualityReport> AnalyzeCodeQualityAsync();
    
    #endregion
}

/// <summary>
/// 🚨 Hata sonucu
/// </summary>
public class ErrorResult
{
    public bool IsHandled { get; set; }
    public string UserMessage { get; set; } = string.Empty;
    public string TechnicalMessage { get; set; } = string.Empty;
    public ErrorCategory Category { get; set; }
    public string ErrorId { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
    public Dictionary<string, object> AdditionalData { get; set; } = new();
}

/// <summary>
/// 📊 Hata kategorisi
/// </summary>
public enum ErrorCategory
{
    Unknown,
    Database,
    Network,
    Authentication,
    Authorization,
    Validation,
    BusinessLogic,
    ExternalService,
    System,
    Security
}

/// <summary>
/// 📈 Hata istatistikleri
/// </summary>
public class ErrorStatistics
{
    public int TotalErrors { get; set; }
    public int CriticalErrors { get; set; }
    public int Warnings { get; set; }
    public Dictionary<ErrorCategory, int> ErrorsByCategory { get; set; } = new();
    public Dictionary<string, int> ErrorsByContext { get; set; } = new();
    public double AverageErrorRate { get; set; }
    public DateTime LastError { get; set; }
    public TimeSpan Uptime { get; set; }
}

/// <summary>
/// 📊 Hata trend analizi
/// </summary>
public class ErrorTrendAnalysis
{
    public List<ErrorTrendPoint> TrendPoints { get; set; } = new();
    public ErrorTrendDirection TrendDirection { get; set; }
    public double TrendSlope { get; set; }
    public List<string> Recommendations { get; set; } = new();
    public DateTime AnalysisDate { get; set; }
}

/// <summary>
/// 📈 Hata trend noktası
/// </summary>
public class ErrorTrendPoint
{
    public DateTime Date { get; set; }
    public int ErrorCount { get; set; }
    public ErrorCategory Category { get; set; }
}

/// <summary>
/// 📈 Hata trend yönü
/// </summary>
public enum ErrorTrendDirection
{
    Increasing,
    Decreasing,
    Stable,
    Volatile
}

/// <summary>
/// 🚨 Kritik hata
/// </summary>
public class CriticalError
{
    public string ErrorId { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public ErrorCategory Category { get; set; }
    public DateTime FirstOccurrence { get; set; }
    public DateTime LastOccurrence { get; set; }
    public int OccurrenceCount { get; set; }
    public string Severity { get; set; } = string.Empty;
}

/// <summary>
/// 📊 Hata raporu
/// </summary>
public class ErrorReport
{
    public DateTime GeneratedAt { get; set; }
    public ErrorStatistics Statistics { get; set; } = new();
    public ErrorTrendAnalysis TrendAnalysis { get; set; } = new();
    public List<CriticalError> CriticalErrors { get; set; } = new();
    public List<string> Recommendations { get; set; } = new();
    public CodeQualityReport CodeQuality { get; set; } = new();
}

/// <summary>
/// 🔧 Kurtarma sonucu
/// </summary>
public class RecoveryResult
{
    public bool IsRecovered { get; set; }
    public string RecoveryMethod { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public TimeSpan RecoveryTime { get; set; }
}

/// <summary>
/// ⚠️ Potansiyel hata
/// </summary>
public class PotentialError
{
    public string CodeLocation { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Severity { get; set; } = string.Empty;
    public List<string> Suggestions { get; set; } = new();
}

/// <summary>
/// 📊 Kod kalitesi raporu
/// </summary>
public class CodeQualityReport
{
    public double OverallScore { get; set; }
    public int CyclomaticComplexity { get; set; }
    public int CodeDuplication { get; set; }
    public int MaintainabilityIndex { get; set; }
    public List<string> Issues { get; set; } = new();
    public List<string> Recommendations { get; set; } = new();
}
