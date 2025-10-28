using System.Net.Mail;

namespace RehabilitasyonRandevuSistemi.Services;

/// <summary>
/// 📧 Error notification service interface - Enterprise Level
/// </summary>
public interface IErrorNotificationService
{
    /// <summary>
    /// Critical error notification gönderir
    /// </summary>
    Task SendCriticalErrorNotificationAsync(CriticalError criticalError);

    /// <summary>
    /// Error threshold aşıldığında notification gönderir
    /// </summary>
    Task SendErrorThresholdNotificationAsync(int errorCount, int threshold);

    /// <summary>
    /// System recovery notification gönderir
    /// </summary>
    Task SendRecoveryNotificationAsync(string operation, bool isSuccessful);

    /// <summary>
    /// Daily error summary gönderir
    /// </summary>
    Task SendDailyErrorSummaryAsync(ErrorStatistics statistics);

    /// <summary>
    /// Security incident notification gönderir
    /// </summary>
    Task SendSecurityIncidentNotificationAsync(SecurityEvent securityEvent);

    /// <summary>
    /// Performance degradation notification gönderir
    /// </summary>
    Task SendPerformanceDegradationNotificationAsync(PerformanceMetric metric);
}

/// <summary>
/// 📧 Email notification model
/// </summary>
public class EmailNotification
{
    public string To { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public bool IsHtml { get; set; } = true;
    public List<string> Attachments { get; set; } = new();
}

/// <summary>
/// 📱 SMS notification model
/// </summary>
public class SmsNotification
{
    public string PhoneNumber { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}

/// <summary>
/// 🔔 Slack notification model
/// </summary>
public class SlackNotification
{
    public string Channel { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string Color { get; set; } = "danger";
    public Dictionary<string, object> Attachments { get; set; } = new();
}
