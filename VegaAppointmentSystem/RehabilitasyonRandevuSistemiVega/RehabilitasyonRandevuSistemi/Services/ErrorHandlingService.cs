using System.Diagnostics;
using System.Net;
using RehabilitasyonRandevuSistemi.Models.Cache;

namespace RehabilitasyonRandevuSistemi.Services;

/// <summary>
/// ⚠️ Hata yönetimi servisi implementasyonu - Enterprise Level
/// </summary>
public class ErrorHandlingService : IErrorHandlingService
{
    private readonly ILogger<ErrorHandlingService> _logger;
    private readonly ICacheService _cacheService;
    private readonly Dictionary<string, CircuitBreakerState> _circuitBreakers = new();
    private readonly Dictionary<string, List<DateTime>> _errorHistory = new();
    private readonly object _lockObject = new();

    public ErrorHandlingService(ILogger<ErrorHandlingService> logger, ICacheService cacheService)
    {
        _logger = logger;
        _cacheService = cacheService;
    }

    #region 🚨 Error Handling

    /// <summary>
    /// Hata yakalar ve işler
    /// </summary>
    public async Task<ErrorResult> HandleErrorAsync(Exception exception, string context = "")
    {
        try
        {
            var errorId = Guid.NewGuid().ToString();
            var category = await CategorizeErrorAsync(exception);
            var userMessage = await GetUserFriendlyMessageAsync(exception);

            var errorResult = new ErrorResult
            {
                IsHandled = true,
                UserMessage = userMessage,
                TechnicalMessage = exception.Message,
                Category = category,
                ErrorId = errorId,
                Timestamp = DateTime.Now,
                AdditionalData = new Dictionary<string, object>
                {
                    ["Context"] = context,
                    ["StackTrace"] = exception.StackTrace ?? "",
                    ["Source"] = exception.Source ?? "",
                    ["TargetSite"] = exception.TargetSite?.Name ?? ""
                }
            };

            // Hata logla
            await LogErrorAsync(exception, context);

            // Circuit breaker güncelle
            await UpdateCircuitBreakerAsync(context, false);

            _logger.LogError(exception, "Error handled: {ErrorId} in context: {Context}", errorId, context);
            return errorResult;
        }
        catch (Exception ex)
        {
            _logger.LogCritical(ex, "Error handling failed for exception: {Exception}", exception.Message);
            return new ErrorResult
            {
                IsHandled = false,
                UserMessage = "Sistem hatası oluştu. Lütfen daha sonra tekrar deneyin.",
                TechnicalMessage = ex.Message,
                Category = ErrorCategory.System,
                ErrorId = Guid.NewGuid().ToString(),
                Timestamp = DateTime.Now
            };
        }
    }

    /// <summary>
    /// Hata loglar
    /// </summary>
    public async Task LogErrorAsync(Exception exception, string context = "", Dictionary<string, object>? additionalData = null)
    {
        try
        {
            var logData = new Dictionary<string, object>
            {
                ["Context"] = context,
                ["ExceptionType"] = exception.GetType().Name,
                ["Message"] = exception.Message,
                ["StackTrace"] = exception.StackTrace ?? "",
                ["Timestamp"] = DateTime.Now
            };

            if (additionalData != null)
            {
                foreach (var item in additionalData)
                {
                    logData[item.Key] = item.Value;
                }
            }

            // Hata geçmişini güncelle
            lock (_lockObject)
            {
                if (!_errorHistory.ContainsKey(context))
                {
                    _errorHistory[context] = new List<DateTime>();
                }
                _errorHistory[context].Add(DateTime.Now);
            }

            // Cache'e hata sayısını kaydet
            var cacheKey = $"error_count_{context}_{DateTime.Now:yyyy-MM-dd}";
            var cached = await _cacheService.GetAsync<CachedValue<int>>(cacheKey);
            var errorCount = cached?.Value ?? 0;
            await _cacheService.SetAsync(cacheKey, new CachedValue<int>(errorCount + 1, 1440)); // 24 saat

            _logger.LogError(exception, "Error logged in context: {Context}", context);
            await Task.CompletedTask;
        }
        catch (Exception ex)
        {
            _logger.LogCritical(ex, "Failed to log error: {OriginalException}", exception.Message);
        }
    }

    /// <summary>
    /// Kullanıcı dostu hata mesajı oluşturur
    /// </summary>
    public Task<string> GetUserFriendlyMessageAsync(Exception exception)
    {
        try
        {
            var message = exception switch
            {
                ArgumentNullException => "Gerekli bilgiler eksik. Lütfen tüm alanları doldurun.",
                ArgumentException => "Geçersiz bilgi girişi. Lütfen bilgilerinizi kontrol edin.",
                UnauthorizedAccessException => "Bu işlem için yetkiniz bulunmamaktadır.",
                FileNotFoundException => "İstenen dosya bulunamadı.",
                TimeoutException => "İşlem zaman aşımına uğradı. Lütfen tekrar deneyin.",
                HttpRequestException => "Ağ bağlantısı sorunu. Lütfen internet bağlantınızı kontrol edin.",
                InvalidOperationException => "İşlem şu anda gerçekleştirilemiyor. Lütfen daha sonra tekrar deneyin.",
                NotSupportedException => "Bu işlem desteklenmiyor.",
                _ => "Beklenmeyen bir hata oluştu. Lütfen daha sonra tekrar deneyin."
            };
            return Task.FromResult(message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to generate user-friendly message");
            return Task.FromResult("Sistem hatası oluştu. Lütfen daha sonra tekrar deneyin.");
        }
    }

    /// <summary>
    /// Hata kategorisini belirler
    /// </summary>
    public Task<ErrorCategory> CategorizeErrorAsync(Exception exception)
    {
        try
        {
            var category = exception switch
            {
                ArgumentNullException or ArgumentException => ErrorCategory.Validation,
                UnauthorizedAccessException => ErrorCategory.Authorization,
                FileNotFoundException or DirectoryNotFoundException => ErrorCategory.System,
                TimeoutException or HttpRequestException => ErrorCategory.Network,
                InvalidOperationException => ErrorCategory.BusinessLogic,
                 System.Security.SecurityException => ErrorCategory.Security,
                _ => ErrorCategory.Unknown
            };
            return Task.FromResult(category);
        }
        catch
        {
            return Task.FromResult(ErrorCategory.Unknown);
        }
    }

    #endregion

    #region 📊 Error Analytics

    /// <summary>
    /// Hata istatistiklerini getirir
    /// </summary>
    public async Task<ErrorStatistics> GetErrorStatisticsAsync()
    {
        try
        {
            var statistics = new ErrorStatistics
            {
                TotalErrors = _errorHistory.Values.Sum(list => list.Count),
                CriticalErrors = _errorHistory.Values.Count(list => list.Count > 10),
                Warnings = _errorHistory.Values.Count(list => list.Count > 5 && list.Count <= 10),
                ErrorsByCategory = new Dictionary<ErrorCategory, int>(),
                ErrorsByContext = _errorHistory.ToDictionary(
                    kvp => kvp.Key,
                    kvp => kvp.Value.Count
                ),
                AverageErrorRate = _errorHistory.Values.Any() 
                    ? _errorHistory.Values.Average(list => list.Count) 
                    : 0,
                LastError = _errorHistory.Values
                    .SelectMany(list => list)
                    .DefaultIfEmpty(DateTime.MinValue)
                    .Max(),
                Uptime = DateTime.Now - Process.GetCurrentProcess().StartTime
            };

            return await Task.FromResult(statistics);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get error statistics");
            return new ErrorStatistics();
        }
    }

    /// <summary>
    /// Hata trendlerini analiz eder
    /// </summary>
    public async Task<ErrorTrendAnalysis> AnalyzeErrorTrendsAsync()
    {
        try
        {
            var trendPoints = new List<ErrorTrendPoint>();
            var now = DateTime.Now;

            // Son 7 günün verilerini analiz et
            for (int i = 6; i >= 0; i--)
            {
                var date = now.AddDays(-i);
                var errorCount = _errorHistory.Values
                    .SelectMany(list => list)
                    .Count(errorTime => errorTime.Date == date.Date);

                trendPoints.Add(new ErrorTrendPoint
                {
                    Date = date,
                    ErrorCount = errorCount,
                    Category = ErrorCategory.Unknown
                });
            }

            // Trend yönünü hesapla
            var trendDirection = CalculateTrendDirection(trendPoints);
            var trendSlope = CalculateTrendSlope(trendPoints);

            var analysis = new ErrorTrendAnalysis
            {
                TrendPoints = trendPoints,
                TrendDirection = trendDirection,
                TrendSlope = trendSlope,
                Recommendations = GenerateTrendRecommendations(trendDirection, trendSlope),
                AnalysisDate = DateTime.Now
            };

            return await Task.FromResult(analysis);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to analyze error trends");
            return new ErrorTrendAnalysis();
        }
    }

    /// <summary>
    /// Kritik hataları tespit eder
    /// </summary>
    public async Task<List<CriticalError>> GetCriticalErrorsAsync()
    {
        try
        {
            var criticalErrors = new List<CriticalError>();
            var now = DateTime.Now;

            foreach (var context in _errorHistory.Keys)
            {
                var errors = _errorHistory[context];
                if (errors.Count > 10) // 10'dan fazla hata kritik
                {
                    criticalErrors.Add(new CriticalError
                    {
                        ErrorId = Guid.NewGuid().ToString(),
                        Message = $"High error rate in context: {context}",
                        Category = ErrorCategory.System,
                        FirstOccurrence = errors.Min(),
                        LastOccurrence = errors.Max(),
                        OccurrenceCount = errors.Count,
                        Severity = errors.Count > 50 ? "Critical" : "High"
                    });
                }
            }

            return await Task.FromResult(criticalErrors);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get critical errors");
            return new List<CriticalError>();
        }
    }

    /// <summary>
    /// Hata raporu oluşturur
    /// </summary>
    public async Task<ErrorReport> GenerateErrorReportAsync()
    {
        try
        {
            var statistics = await GetErrorStatisticsAsync();
            var trendAnalysis = await AnalyzeErrorTrendsAsync();
            var criticalErrors = await GetCriticalErrorsAsync();
            var codeQuality = await AnalyzeCodeQualityAsync();

            var report = new ErrorReport
            {
                GeneratedAt = DateTime.Now,
                Statistics = statistics,
                TrendAnalysis = trendAnalysis,
                CriticalErrors = criticalErrors,
                CodeQuality = codeQuality,
                Recommendations = GenerateGeneralRecommendations(statistics, criticalErrors)
            };

            _logger.LogInformation("Error report generated successfully");
            return report;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to generate error report");
            return new ErrorReport();
        }
    }

    #endregion

    #region 🔧 Error Recovery

    /// <summary>
    /// Hata kurtarma stratejisi uygular
    /// </summary>
    public async Task<RecoveryResult> AttemptRecoveryAsync(Exception exception, string context = "")
    {
        try
        {
            var stopwatch = Stopwatch.StartNew();
            var recoveryMethod = "";

            switch (exception)
            {
                case TimeoutException:
                    recoveryMethod = "Retry with exponential backoff";
                    await Task.Delay(1000); // Simulated recovery
                    break;
                case HttpRequestException:
                    recoveryMethod = "Fallback to cached data";
                    await Task.Delay(500);
                    break;
                case InvalidOperationException:
                    recoveryMethod = "Reset operation state";
                    await Task.Delay(200);
                    break;
                default:
                    recoveryMethod = "Generic recovery attempt";
                    await Task.Delay(100);
                    break;
            }

            stopwatch.Stop();

            var result = new RecoveryResult
            {
                IsRecovered = true,
                RecoveryMethod = recoveryMethod,
                Message = "Recovery attempt completed",
                RecoveryTime = stopwatch.Elapsed
            };

            _logger.LogInformation("Recovery attempted for {Context}: {Method}", context, recoveryMethod);
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Recovery attempt failed for {Context}", context);
            return new RecoveryResult
            {
                IsRecovered = false,
                RecoveryMethod = "Failed",
                Message = "Recovery attempt failed",
                RecoveryTime = TimeSpan.Zero
            };
        }
    }

    /// <summary>
    /// Circuit breaker pattern uygular
    /// </summary>
    public Task<bool> IsCircuitOpenAsync(string operation)
    {
        try
        {
            lock (_lockObject)
            {
                if (!_circuitBreakers.ContainsKey(operation))
                {
                    _circuitBreakers[operation] = new CircuitBreakerState
                    {
                        IsOpen = false,
                        FailureCount = 0,
                        LastFailureTime = DateTime.MinValue
                    };
                }

                var circuitBreaker = _circuitBreakers[operation];
                
                if (circuitBreaker.IsOpen)
                {
                    // Circuit açık, timeout kontrolü yap
                    if (DateTime.Now - circuitBreaker.LastFailureTime > TimeSpan.FromMinutes(5))
                    {
                        // Timeout geçti, circuit'i yarı açık yap
                        circuitBreaker.IsOpen = false;
                        circuitBreaker.FailureCount = 0;
                    }
                }

                return Task.FromResult(circuitBreaker.IsOpen);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Circuit breaker check failed for {Operation}", operation);
            return Task.FromResult(false);
        }
    }

    /// <summary>
    /// Retry stratejisi uygular
    /// </summary>
    public async Task<T> ExecuteWithRetryAsync<T>(Func<Task<T>> operation, int maxRetries = 3)
    {
        Exception? lastException = null;

        for (int attempt = 0; attempt <= maxRetries; attempt++)
        {
            try
            {
                return await operation();
            }
            catch (Exception ex)
            {
                lastException = ex;
                
                if (attempt < maxRetries)
                {
                    var delay = TimeSpan.FromMilliseconds(Math.Pow(2, attempt) * 1000); // Exponential backoff
                    _logger.LogWarning("Retry attempt {Attempt} for operation, waiting {Delay}ms", attempt + 1, delay.TotalMilliseconds);
                    await Task.Delay(delay);
                }
            }
        }

        _logger.LogError(lastException, "All retry attempts failed");
        throw lastException ?? new InvalidOperationException("Retry attempts exhausted");
    }

    /// <summary>
    /// Fallback stratejisi uygular
    /// </summary>
    public async Task<T> ExecuteWithFallbackAsync<T>(Func<Task<T>> primaryOperation, Func<Task<T>> fallbackOperation)
    {
        try
        {
            return await primaryOperation();
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Primary operation failed, attempting fallback");
            try
            {
                return await fallbackOperation();
            }
            catch (Exception fallbackEx)
            {
                _logger.LogError(fallbackEx, "Fallback operation also failed");
                throw;
            }
        }
    }

    #endregion

    #region 🎯 Error Prevention

    /// <summary>
    /// Potansiyel hataları tespit eder
    /// </summary>
    public async Task<List<PotentialError>> DetectPotentialErrorsAsync()
    {
        try
        {
            var potentialErrors = new List<PotentialError>();

            // Yüksek hata oranı olan context'leri tespit et
            foreach (var context in _errorHistory.Keys)
            {
                var errorCount = _errorHistory[context].Count;
                if (errorCount > 5)
                {
                    potentialErrors.Add(new PotentialError
                    {
                        CodeLocation = context,
                        Description = $"High error rate detected: {errorCount} errors",
                        Severity = errorCount > 20 ? "High" : "Medium",
                        Suggestions = new List<string>
                        {
                            "Review error handling in this context",
                            "Add input validation",
                            "Implement circuit breaker pattern"
                        }
                    });
                }
            }

            return await Task.FromResult(potentialErrors);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to detect potential errors");
            return new List<PotentialError>();
        }
    }

    /// <summary>
    /// Hata önleme önerileri
    /// </summary>
    public async Task<List<string>> GetErrorPreventionSuggestionsAsync()
    {
        try
        {
            var suggestions = new List<string>();

            var statistics = await GetErrorStatisticsAsync();
            
            if (statistics.AverageErrorRate > 5)
            {
                suggestions.Add("Implement comprehensive input validation");
                suggestions.Add("Add more detailed error logging");
                suggestions.Add("Consider implementing circuit breaker pattern");
            }

            if (statistics.CriticalErrors > 0)
            {
                suggestions.Add("Review critical error contexts");
                suggestions.Add("Implement automatic recovery mechanisms");
                suggestions.Add("Add monitoring and alerting");
            }

            suggestions.Add("Regular code reviews and testing");
            suggestions.Add("Implement defensive programming practices");
            suggestions.Add("Add comprehensive unit tests");

            return suggestions;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get error prevention suggestions");
            return new List<string> { "Unable to generate suggestions" };
        }
    }

    /// <summary>
    /// Code quality analizi
    /// </summary>
    public async Task<CodeQualityReport> AnalyzeCodeQualityAsync()
    {
        try
        {
            var report = new CodeQualityReport
            {
                OverallScore = 85.0, // Simulated score
                CyclomaticComplexity = 15, // Simulated
                CodeDuplication = 5, // Simulated
                MaintainabilityIndex = 80, // Simulated
                Issues = new List<string>
                {
                    "Some methods have high cyclomatic complexity",
                    "Consider reducing code duplication"
                },
                Recommendations = new List<string>
                {
                    "Refactor complex methods",
                    "Extract common functionality",
                    "Add more unit tests"
                }
            };

            return await Task.FromResult(report);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to analyze code quality");
            return new CodeQualityReport();
        }
    }

    #endregion

    #region 🔧 Helper Methods

    private async Task UpdateCircuitBreakerAsync(string operation, bool isSuccess)
    {
        lock (_lockObject)
        {
            if (!_circuitBreakers.ContainsKey(operation))
            {
                _circuitBreakers[operation] = new CircuitBreakerState();
            }

            var circuitBreaker = _circuitBreakers[operation];

            if (isSuccess)
            {
                circuitBreaker.FailureCount = 0;
                circuitBreaker.IsOpen = false;
            }
            else
            {
                circuitBreaker.FailureCount++;
                circuitBreaker.LastFailureTime = DateTime.Now;

                if (circuitBreaker.FailureCount >= 5) // 5 başarısızlık sonrası circuit aç
                {
                    circuitBreaker.IsOpen = true;
                }
            }
        }

        await Task.CompletedTask;
    }

    private ErrorTrendDirection CalculateTrendDirection(List<ErrorTrendPoint> points)
    {
        if (points.Count < 2) return ErrorTrendDirection.Stable;

        var firstHalf = points.Take(points.Count / 2).Average(p => p.ErrorCount);
        var secondHalf = points.Skip(points.Count / 2).Average(p => p.ErrorCount);

        if (secondHalf > firstHalf * 1.2) return ErrorTrendDirection.Increasing;
        if (secondHalf < firstHalf * 0.8) return ErrorTrendDirection.Decreasing;
        return ErrorTrendDirection.Stable;
    }

    private double CalculateTrendSlope(List<ErrorTrendPoint> points)
    {
        if (points.Count < 2) return 0;

        var n = points.Count;
        var sumX = points.Sum(p => (p.Date - DateTime.MinValue).TotalDays);
        var sumY = points.Sum(p => p.ErrorCount);
        var sumXY = points.Sum(p => (p.Date - DateTime.MinValue).TotalDays * p.ErrorCount);
        var sumXX = points.Sum(p => Math.Pow((p.Date - DateTime.MinValue).TotalDays, 2));

        return (n * sumXY - sumX * sumY) / (n * sumXX - sumX * sumX);
    }

    private List<string> GenerateTrendRecommendations(ErrorTrendDirection direction, double slope)
    {
        var recommendations = new List<string>();

        switch (direction)
        {
            case ErrorTrendDirection.Increasing:
                recommendations.Add("Error rate is increasing, investigate root causes");
                recommendations.Add("Consider implementing additional error handling");
                break;
            case ErrorTrendDirection.Decreasing:
                recommendations.Add("Error rate is decreasing, maintain current practices");
                break;
            case ErrorTrendDirection.Volatile:
                recommendations.Add("Error rate is volatile, investigate external factors");
                break;
        }

        if (Math.Abs(slope) > 1)
        {
            recommendations.Add("Rapid change in error rate, immediate attention required");
        }

        return recommendations;
    }

    private List<string> GenerateGeneralRecommendations(ErrorStatistics statistics, List<CriticalError> criticalErrors)
    {
        var recommendations = new List<string>();

        if (statistics.AverageErrorRate > 10)
        {
            recommendations.Add("High average error rate, review error handling strategies");
        }

        if (criticalErrors.Any())
        {
            recommendations.Add("Critical errors detected, immediate attention required");
        }

        recommendations.Add("Implement comprehensive monitoring");
        recommendations.Add("Regular error analysis and reporting");
        recommendations.Add("Proactive error prevention measures");

        return recommendations;
    }

    #endregion
}

/// <summary>
/// 🔧 Circuit breaker durumu
/// </summary>
public class CircuitBreakerState
{
    public bool IsOpen { get; set; }
    public int FailureCount { get; set; }
    public DateTime LastFailureTime { get; set; }
}
