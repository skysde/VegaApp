using System.Net.Mail;
using System.Text.Json;
using System.Text;

namespace RehabilitasyonRandevuSistemi.Services;

/// <summary>
/// 📧 Error notification service implementation - Enterprise Level
/// </summary>
public class ErrorNotificationService : IErrorNotificationService
{
    private readonly ILogger<ErrorNotificationService> _logger;
    private readonly IConfiguration _configuration;
    private readonly ISmtpClient _smtpClient;

    public ErrorNotificationService(
        ILogger<ErrorNotificationService> logger,
        IConfiguration configuration,
        ISmtpClient smtpClient)
    {
        _logger = logger;
        _configuration = configuration;
        _smtpClient = smtpClient;
    }

    /// <summary>
    /// Critical error notification gönderir
    /// </summary>
    public async Task SendCriticalErrorNotificationAsync(CriticalError criticalError)
    {
        try
        {
            var notification = new EmailNotification
            {
                To = GetAdminEmails(),
                Subject = $"🚨 CRITICAL ERROR ALERT - {criticalError.Severity}",
                Body = GenerateCriticalErrorEmailBody(criticalError),
                IsHtml = true
            };

            await SendEmailAsync(notification);

            // Slack notification da gönder
            await SendSlackNotificationAsync(new SlackNotification
            {
                Channel = "#alerts",
                Message = $"🚨 CRITICAL ERROR: {criticalError.Message}",
                Color = "danger",
                Attachments = new Dictionary<string, object>
                {
                    ["fields"] = new[]
                    {
                        new { title = "Error ID", value = criticalError.ErrorId, @short = true },
                        new { title = "Category", value = criticalError.Category.ToString(), @short = true },
                        new { title = "Severity", value = criticalError.Severity, @short = true },
                        new { title = "Occurrence Count", value = criticalError.OccurrenceCount.ToString(), @short = true }
                    }
                }
            });

            _logger.LogInformation("Critical error notification sent for error: {ErrorId}", criticalError.ErrorId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send critical error notification");
        }
    }

    /// <summary>
    /// Error threshold aşıldığında notification gönderir
    /// </summary>
    public async Task SendErrorThresholdNotificationAsync(int errorCount, int threshold)
    {
        try
        {
            var notification = new EmailNotification
            {
                To = GetAdminEmails(),
                Subject = $"⚠️ ERROR THRESHOLD EXCEEDED",
                Body = GenerateThresholdEmailBody(errorCount, threshold),
                IsHtml = true
            };

            await SendEmailAsync(notification);

            _logger.LogWarning("Error threshold notification sent. Count: {Count}, Threshold: {Threshold}", 
                errorCount, threshold);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send error threshold notification");
        }
    }

    /// <summary>
    /// System recovery notification gönderir
    /// </summary>
    public async Task SendRecoveryNotificationAsync(string operation, bool isSuccessful)
    {
        try
        {
            var notification = new EmailNotification
            {
                To = GetAdminEmails(),
                Subject = isSuccessful ? "✅ SYSTEM RECOVERY SUCCESSFUL" : "❌ SYSTEM RECOVERY FAILED",
                Body = GenerateRecoveryEmailBody(operation, isSuccessful),
                IsHtml = true
            };

            await SendEmailAsync(notification);

            _logger.LogInformation("Recovery notification sent. Operation: {Operation}, Success: {Success}", 
                operation, isSuccessful);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send recovery notification");
        }
    }

    /// <summary>
    /// Daily error summary gönderir
    /// </summary>
    public async Task SendDailyErrorSummaryAsync(ErrorStatistics statistics)
    {
        try
        {
            var notification = new EmailNotification
            {
                To = GetAdminEmails(),
                Subject = $"📊 Daily Error Summary - {DateTime.Now:yyyy-MM-dd}",
                Body = GenerateDailySummaryEmailBody(statistics),
                IsHtml = true
            };

            await SendEmailAsync(notification);

            _logger.LogInformation("Daily error summary sent");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send daily error summary");
        }
    }

    /// <summary>
    /// Security incident notification gönderir
    /// </summary>
    public async Task SendSecurityIncidentNotificationAsync(SecurityEvent securityEvent)
    {
        try
        {
            var notification = new EmailNotification
            {
                To = GetAdminEmails(),
                Subject = $"🔒 SECURITY INCIDENT - {securityEvent.Severity}",
                Body = GenerateSecurityIncidentEmailBody(securityEvent),
                IsHtml = true
            };

            await SendEmailAsync(notification);

            // SMS notification da gönder (critical security events için)
            if (securityEvent.Severity == "Critical" || securityEvent.Severity == "High")
            {
                await SendSmsNotificationAsync(new SmsNotification
                {
                    PhoneNumber = GetAdminPhoneNumbers(),
                    Message = $"SECURITY ALERT: {securityEvent.EventType} - {securityEvent.Description}"
                });
            }

            _logger.LogWarning("Security incident notification sent: {EventType}", securityEvent.EventType);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send security incident notification");
        }
    }

    /// <summary>
    /// Performance degradation notification gönderir
    /// </summary>
    public async Task SendPerformanceDegradationNotificationAsync(PerformanceMetric metric)
    {
        try
        {
            var notification = new EmailNotification
            {
                To = GetAdminEmails(),
                Subject = $"📈 PERFORMANCE DEGRADATION DETECTED",
                Body = GeneratePerformanceDegradationEmailBody(metric),
                IsHtml = true
            };

            await SendEmailAsync(notification);

            _logger.LogWarning("Performance degradation notification sent for: {OperationName}", 
                metric.OperationName);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send performance degradation notification");
        }
    }

    #region Helper Methods

    /// <summary>
    /// Email gönderir
    /// </summary>
    private async Task SendEmailAsync(EmailNotification notification)
    {
        try
        {
            using var message = new MailMessage();
            message.To.Add(notification.To);
            message.Subject = notification.Subject;
            message.Body = notification.Body;
            message.IsBodyHtml = notification.IsHtml;

            await _smtpClient.SendMailAsync(message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send email notification");
            throw;
        }
    }

    /// <summary>
    /// Slack notification gönderir
    /// </summary>
    private async Task SendSlackNotificationAsync(SlackNotification notification)
    {
        try
        {
            var webhookUrl = _configuration["Slack:WebhookUrl"];
            if (string.IsNullOrEmpty(webhookUrl))
            {
                _logger.LogWarning("Slack webhook URL not configured");
                return;
            }

            var payload = new
            {
                channel = notification.Channel,
                text = notification.Message,
                attachments = new[]
                {
                    new
                    {
                        color = notification.Color,
                        fields = notification.Attachments.ContainsKey("fields") 
                            ? notification.Attachments["fields"] 
                            : null
                    }
                }
            };

            using var httpClient = new HttpClient();
            var json = JsonSerializer.Serialize(payload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            await httpClient.PostAsync(webhookUrl, content);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send Slack notification");
        }
    }

    /// <summary>
    /// SMS notification gönderir
    /// </summary>
    private async Task SendSmsNotificationAsync(SmsNotification notification)
    {
        try
        {
            // Bu gerçek implementasyonda SMS provider (Twilio, AWS SNS, vb.) kullanılmalı
            _logger.LogInformation("SMS notification would be sent to: {PhoneNumber}", notification.PhoneNumber);
            await Task.CompletedTask;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send SMS notification");
        }
    }

    /// <summary>
    /// Admin email adreslerini alır
    /// </summary>
    private string GetAdminEmails()
    {
        return _configuration["Notifications:AdminEmails"] ?? "admin@example.com";
    }

    /// <summary>
    /// Admin telefon numaralarını alır
    /// </summary>
    private string GetAdminPhoneNumbers()
    {
        return _configuration["Notifications:AdminPhones"] ?? "+1234567890";
    }

    /// <summary>
    /// Critical error email body oluşturur
    /// </summary>
    private string GenerateCriticalErrorEmailBody(CriticalError criticalError)
    {
        return $@"
            <html>
            <body>
                <h2 style='color: red;'>🚨 CRITICAL ERROR ALERT</h2>
                <p><strong>Error ID:</strong> {criticalError.ErrorId}</p>
                <p><strong>Message:</strong> {criticalError.Message}</p>
                <p><strong>Category:</strong> {criticalError.Category}</p>
                <p><strong>Severity:</strong> {criticalError.Severity}</p>
                <p><strong>First Occurrence:</strong> {criticalError.FirstOccurrence}</p>
                <p><strong>Last Occurrence:</strong> {criticalError.LastOccurrence}</p>
                <p><strong>Occurrence Count:</strong> {criticalError.OccurrenceCount}</p>
                <p><strong>Timestamp:</strong> {DateTime.Now}</p>
                <hr>
                <p><em>This is an automated alert from the Error Monitoring System.</em></p>
            </body>
            </html>";
    }

    /// <summary>
    /// Threshold email body oluşturur
    /// </summary>
    private string GenerateThresholdEmailBody(int errorCount, int threshold)
    {
        return $@"
            <html>
            <body>
                <h2 style='color: orange;'>⚠️ ERROR THRESHOLD EXCEEDED</h2>
                <p><strong>Current Error Count:</strong> {errorCount}</p>
                <p><strong>Threshold:</strong> {threshold}</p>
                <p><strong>Excess:</strong> {errorCount - threshold}</p>
                <p><strong>Timestamp:</strong> {DateTime.Now}</p>
                <hr>
                <p><em>Please investigate the increased error rate.</em></p>
            </body>
            </html>";
    }

    /// <summary>
    /// Recovery email body oluşturur
    /// </summary>
    private string GenerateRecoveryEmailBody(string operation, bool isSuccessful)
    {
        var status = isSuccessful ? "SUCCESSFUL" : "FAILED";
        var color = isSuccessful ? "green" : "red";
        var emoji = isSuccessful ? "✅" : "❌";

        return $@"
            <html>
            <body>
                <h2 style='color: {color};'>{emoji} SYSTEM RECOVERY {status}</h2>
                <p><strong>Operation:</strong> {operation}</p>
                <p><strong>Status:</strong> {status}</p>
                <p><strong>Timestamp:</strong> {DateTime.Now}</p>
                <hr>
                <p><em>System recovery attempt completed.</em></p>
            </body>
            </html>";
    }

    /// <summary>
    /// Daily summary email body oluşturur
    /// </summary>
    private string GenerateDailySummaryEmailBody(ErrorStatistics statistics)
    {
        return $@"
            <html>
            <body>
                <h2 style='color: blue;'>📊 Daily Error Summary</h2>
                <p><strong>Date:</strong> {DateTime.Now:yyyy-MM-dd}</p>
                <p><strong>Total Errors:</strong> {statistics.TotalErrors}</p>
                <p><strong>Critical Errors:</strong> {statistics.CriticalErrors}</p>
                <p><strong>Warnings:</strong> {statistics.Warnings}</p>
                <p><strong>Average Error Rate:</strong> {statistics.AverageErrorRate:F2}</p>
                <p><strong>Last Error:</strong> {statistics.LastError}</p>
                <p><strong>Uptime:</strong> {statistics.Uptime.Days} days</p>
                <hr>
                <h3>Errors by Category:</h3>
                <ul>
                    {string.Join("", statistics.ErrorsByCategory.Select(kvp => $"<li><strong>{kvp.Key}:</strong> {kvp.Value}</li>"))}
                </ul>
                <hr>
                <p><em>This is an automated daily summary from the Error Monitoring System.</em></p>
            </body>
            </html>";
    }

    /// <summary>
    /// Security incident email body oluşturur
    /// </summary>
    private string GenerateSecurityIncidentEmailBody(SecurityEvent securityEvent)
    {
        return $@"
            <html>
            <body>
                <h2 style='color: red;'>🔒 SECURITY INCIDENT</h2>
                <p><strong>Event Type:</strong> {securityEvent.EventType}</p>
                <p><strong>Description:</strong> {securityEvent.Description}</p>
                <p><strong>Severity:</strong> {securityEvent.Severity}</p>
                <p><strong>User ID:</strong> {securityEvent.UserId}</p>
                <p><strong>IP Address:</strong> {securityEvent.IpAddress}</p>
                <p><strong>Timestamp:</strong> {securityEvent.Timestamp}</p>
                <hr>
                <p><em>This is an automated security alert from the Error Monitoring System.</em></p>
            </body>
            </html>";
    }

    /// <summary>
    /// Performance degradation email body oluşturur
    /// </summary>
    private string GeneratePerformanceDegradationEmailBody(PerformanceMetric metric)
    {
        return $@"
            <html>
            <body>
                <h2 style='color: orange;'>📈 PERFORMANCE DEGRADATION DETECTED</h2>
                <p><strong>Operation:</strong> {metric.OperationName}</p>
                <p><strong>Duration:</strong> {metric.Duration.TotalMilliseconds}ms</p>
                <p><strong>Success:</strong> {metric.IsSuccess}</p>
                <p><strong>Timestamp:</strong> {metric.Timestamp}</p>
                <hr>
                <p><em>Performance degradation detected in the system.</em></p>
            </body>
            </html>";
    }

    #endregion
}

/// <summary>
/// 📧 SMTP Client interface
/// </summary>
public interface ISmtpClient : IDisposable
{
    Task SendMailAsync(MailMessage message);
}
