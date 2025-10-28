using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RehabilitasyonRandevuSistemi.Services;
using RehabilitasyonRandevuSistemi.Attributes;

namespace RehabilitasyonRandevuSistemi.Controllers;

/// <summary>
/// 📊 Error Monitoring Dashboard Controller - Enterprise Level
/// </summary>
[Authorize]
[RequireAdmin]
public class ErrorMonitoringController : BaseController
{
    private readonly IErrorHandlingService _errorHandlingService;
    private readonly IPerformanceService _performanceService;
    private readonly ISecurityService _securityService;

    public ErrorMonitoringController(
        ILogger<ErrorMonitoringController> logger,
        IErrorHandlingService errorHandlingService,
        IPerformanceService performanceService,
        ISecurityService securityService,
        ICacheService? cacheService = null,
        IUnitOfWork? unitOfWork = null)
        : base(logger, cacheService, unitOfWork)
    {
        _errorHandlingService = errorHandlingService;
        _performanceService = performanceService;
        _securityService = securityService;
    }

    /// <summary>
    /// 📊 Error Dashboard Ana Sayfa
    /// </summary>
    public async Task<IActionResult> Index()
    {
        try
        {
            var errorStatistics = await _errorHandlingService.GetErrorStatisticsAsync();
            var errorTrends = await _errorHandlingService.AnalyzeErrorTrendsAsync();
            var criticalErrors = await _errorHandlingService.GetCriticalErrorsAsync();
            var securityReport = await _securityService.GenerateSecurityReportAsync();
            var performanceReport = await _performanceService.GenerateReportAsync();

            var dashboard = new ErrorMonitoringDashboard
            {
                ErrorStatistics = errorStatistics,
                ErrorTrends = errorTrends,
                CriticalErrors = criticalErrors,
                SecurityReport = securityReport,
                PerformanceReport = performanceReport,
                LastUpdated = DateTime.Now
            };

            return View(dashboard);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error loading error monitoring dashboard");
            SetErrorMessage("Error monitoring dashboard yüklenirken hata oluştu.");
            return View(new ErrorMonitoringDashboard());
        }
    }

    /// <summary>
    /// 📈 Error Trends API
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetErrorTrends()
    {
        try
        {
            var trends = await _errorHandlingService.AnalyzeErrorTrendsAsync();
            return Json(trends);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error getting error trends");
            return Json(new { error = "Error trends alınırken hata oluştu." });
        }
    }

    /// <summary>
    /// 🚨 Critical Errors API
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetCriticalErrors()
    {
        try
        {
            var criticalErrors = await _errorHandlingService.GetCriticalErrorsAsync();
            return Json(criticalErrors);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error getting critical errors");
            return Json(new { error = "Critical errors alınırken hata oluştu." });
        }
    }

    /// <summary>
    /// 📊 Error Statistics API
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetErrorStatistics()
    {
        try
        {
            var statistics = await _errorHandlingService.GetErrorStatisticsAsync();
            return Json(statistics);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error getting error statistics");
            return Json(new { error = "Error statistics alınırken hata oluştu." });
        }
    }

    /// <summary>
    /// 🔧 Error Recovery Attempt
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> AttemptRecovery(string errorId, string context)
    {
        try
        {
            // Bu gerçek implementasyonda errorId ile specific error'ı bulup recovery attempt yapılmalı
            var recoveryResult = await _errorHandlingService.AttemptRecoveryAsync(
                new Exception($"Recovery attempt for error: {errorId}"), context);

            if (recoveryResult.IsRecovered)
            {
                SetSuccessMessage($"Recovery başarılı: {recoveryResult.Message}");
            }
            else
            {
                SetErrorMessage($"Recovery başarısız: {recoveryResult.Message}");
            }

            return Json(recoveryResult);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error during recovery attempt");
            return Json(new { success = false, message = "Recovery attempt sırasında hata oluştu." });
        }
    }

    /// <summary>
    /// 📋 Error Report Generate
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> GenerateErrorReport()
    {
        try
        {
            var report = await _errorHandlingService.GenerateErrorReportAsync();
            
            // Report'u cache'e kaydet
            var reportId = Guid.NewGuid().ToString();
            await SetCacheAsync($"error_report_{reportId}", report, TimeSpan.FromHours(1));
            
            SetSuccessMessage($"Error report oluşturuldu. Report ID: {reportId}");
            return Json(new { reportId, report });
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error generating error report");
            return Json(new { error = "Error report oluşturulurken hata oluştu." });
        }
    }

    /// <summary>
    /// 🎯 Error Prevention Suggestions
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetPreventionSuggestions()
    {
        try
        {
            var suggestions = await _errorHandlingService.GetErrorPreventionSuggestionsAsync();
            return Json(suggestions);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error getting prevention suggestions");
            return Json(new { error = "Prevention suggestions alınırken hata oluştu." });
        }
    }

    /// <summary>
    /// 🔍 Code Quality Analysis
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetCodeQualityAnalysis()
    {
        try
        {
            var codeQuality = await _errorHandlingService.AnalyzeCodeQualityAsync();
            return Json(codeQuality);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error getting code quality analysis");
            return Json(new { error = "Code quality analysis alınırken hata oluştu." });
        }
    }
}

/// <summary>
/// 📊 Error Monitoring Dashboard Model
/// </summary>
public class ErrorMonitoringDashboard
{
    public ErrorStatistics ErrorStatistics { get; set; } = new();
    public ErrorTrendAnalysis ErrorTrends { get; set; } = new();
    public List<CriticalError> CriticalErrors { get; set; } = new();
    public SecurityReport SecurityReport { get; set; } = new();
    public PerformanceReport PerformanceReport { get; set; } = new();
    public DateTime LastUpdated { get; set; }
}
