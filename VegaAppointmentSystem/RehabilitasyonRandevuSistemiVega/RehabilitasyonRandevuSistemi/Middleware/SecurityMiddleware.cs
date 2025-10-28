using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using RehabilitasyonRandevuSistemi.Services;
using System.Net;
using System.Text.RegularExpressions;

namespace RehabilitasyonRandevuSistemi.Middleware;

/// <summary>
/// 🔒 Güvenlik middleware'i - Enterprise Level
/// </summary>
public class SecurityMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<SecurityMiddleware> _logger;

    public SecurityMiddleware(
        RequestDelegate next, 
        ILogger<SecurityMiddleware> logger)
    {
        _next = next;
        _logger = logger;
        // Lazy loading ile çözülecek - alanlar kaldırıldı
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            // 🛡️ Güvenlik kontrolleri (lazy loading ile)
            await PerformSecurityChecksAsync(context);

            // 🚀 Request'i işle
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleSecurityExceptionAsync(context, ex);
        }
    }

    /// <summary>
    /// 🔍 Güvenlik kontrollerini gerçekleştirir
    /// </summary>
    private async Task PerformSecurityChecksAsync(HttpContext context)
    {
        try
        {
            var request = context.Request;
            var clientIp = GetClientIpAddress(context);

            // 🚨 SQL Injection kontrolü
            if (await CheckForSqlInjectionAsync(request, context))
            {
                await LogSecurityViolationAsync(context, "SQL_INJECTION_ATTEMPT", clientIp);
                await BlockRequestAsync(context, "SQL Injection attempt detected");
                return;
            }

            // 🚨 XSS kontrolü
            if (await CheckForXssAsync(request, context))
            {
                await LogSecurityViolationAsync(context, "XSS_ATTEMPT", clientIp);
                await BlockRequestAsync(context, "XSS attempt detected");
                return;
            }

            // 🚨 Rate Limiting kontrolü
            if (await CheckRateLimitAsync(context, clientIp))
            {
                await LogSecurityViolationAsync(context, "RATE_LIMIT_EXCEEDED", clientIp);
                await BlockRequestAsync(context, "Rate limit exceeded");
                return;
            }

            // 🚨 Brute Force kontrolü
            if (await CheckBruteForceAsync(context, clientIp))
            {
                await LogSecurityViolationAsync(context, "BRUTE_FORCE_ATTEMPT", clientIp);
                await BlockRequestAsync(context, "Brute force attempt detected");
                return;
            }

            // 🚨 Suspicious Activity kontrolü
            if (await CheckSuspiciousActivityAsync(context))
            {
                await LogSecurityViolationAsync(context, "SUSPICIOUS_ACTIVITY", clientIp);
                await BlockRequestAsync(context, "Suspicious activity detected");
                return;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Security checks failed");
            // Güvenlik kontrolleri başarısız olsa bile request'i devam ettir
        }
    }

    /// <summary>
    /// 🔍 SQL Injection kontrolü
    /// </summary>
    private Task<bool> CheckForSqlInjectionAsync(HttpRequest request, HttpContext context)
    {
        try
        {
            // Basit SQL injection pattern kontrolü
            var sqlPatterns = new[]
            {
                @"(\b(SELECT|INSERT|UPDATE|DELETE|DROP|CREATE|ALTER|EXEC|UNION)\b)",
                @"(\b(OR|AND)\b.*\b(OR|AND)\b)",
                @"(--|#|\/\*|\*\/)",
                @"(\b(SCRIPT|JAVASCRIPT|VBSCRIPT)\b)"
            };

            // Query string kontrolü
            if (!string.IsNullOrEmpty(request.QueryString.Value))
            {
                foreach (var pattern in sqlPatterns)
                {
                    if (System.Text.RegularExpressions.Regex.IsMatch(request.QueryString.Value, pattern, System.Text.RegularExpressions.RegexOptions.IgnoreCase))
                    {
                        _logger.LogWarning("SQL injection attempt detected in query string: {QueryString}", request.QueryString.Value);
                        return Task.FromResult(true);
                    }
                }
            }

            // Form data kontrolü
            if (request.HasFormContentType)
            {
                foreach (var formKey in request.Form.Keys)
                {
                    var formValue = request.Form[formKey];
                    
                    // Anti-forgery token'ı atla
                    if (formKey == "__RequestVerificationToken")
                        continue;
                    
                    // Renk kodu alanları için özel kontrol
                    if (IsColorCodeField(formKey, formValue.ToString()))
                        continue;
                    
                    foreach (var pattern in sqlPatterns)
                    {
                        if (!string.IsNullOrEmpty(formValue) && System.Text.RegularExpressions.Regex.IsMatch(formValue.ToString(), pattern, System.Text.RegularExpressions.RegexOptions.IgnoreCase))
                        {
                            _logger.LogWarning("SQL injection attempt detected in form data: {FormKey}={FormValue}", formKey, formValue);
                            return Task.FromResult(true);
                        }
                    }
                }
            }

            return Task.FromResult(false);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "SQL injection check failed");
            return Task.FromResult(false);
        }
    }

    /// <summary>
    /// 🎨 Renk kodu alanı kontrolü
    /// </summary>
    private bool IsColorCodeField(string fieldName, string value)
    {
        try
        {
            // Renk kodu alanları
            var colorFields = new[] { "RenkKodu", "Color", "BackgroundColor", "TextColor", "BorderColor", "FillColor" };
            
            if (colorFields.Contains(fieldName) && !string.IsNullOrEmpty(value))
            {
                // Virgülle ayrılmış değerleri kontrol et (form'dan gelen çift değerler için)
                var values = value.Split(',', StringSplitOptions.RemoveEmptyEntries)
                                 .Select(v => v.Trim())
                                 .Where(v => !string.IsNullOrEmpty(v))
                                 .ToList();
                
                // Tüm değerlerin renk kodu olup olmadığını kontrol et
                foreach (var val in values)
                {
                    if (!IsValidColorCode(val))
                        return false;
                }
                
                return values.Count > 0; // En az bir geçerli renk kodu olmalı
            }
            
            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Color code field check failed");
            return false;
        }
    }

    /// <summary>
    /// 🎨 Tek renk kodu validasyonu
    /// </summary>
    private bool IsValidColorCode(string value)
    {
        try
        {
            // Hex renk kodu kontrolü (#RRGGBB formatı)
            if (value.StartsWith("#") && value.Length == 7)
            {
                return System.Text.RegularExpressions.Regex.IsMatch(value, @"^#[0-9A-Fa-f]{6}$");
            }
            
            // RGB renk kodu kontrolü (rgb(r,g,b) formatı)
            if (value.StartsWith("rgb(") && value.EndsWith(")"))
            {
                return System.Text.RegularExpressions.Regex.IsMatch(value, @"^rgb\(\s*\d+\s*,\s*\d+\s*,\s*\d+\s*\)$");
            }
            
            // RGBA renk kodu kontrolü (rgba(r,g,b,a) formatı)
            if (value.StartsWith("rgba(") && value.EndsWith(")"))
            {
                return System.Text.RegularExpressions.Regex.IsMatch(value, @"^rgba\(\s*\d+\s*,\s*\d+\s*,\s*\d+\s*,\s*[\d.]+\s*\)$");
            }
            
            // CSS renk isimleri kontrolü
            var cssColorNames = new[] { "red", "blue", "green", "yellow", "orange", "purple", "pink", "brown", "black", "white", "gray", "grey" };
            return cssColorNames.Contains(value.ToLowerInvariant());
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Color code validation failed");
            return false;
        }
    }

    /// <summary>
    /// 🔍 XSS kontrolü
    /// </summary>
    private Task<bool> CheckForXssAsync(HttpRequest request, HttpContext context)
    {
        try
        {
            // Basit XSS pattern kontrolü
            var xssPatterns = new[]
            {
                @"<script[^>]*>.*?</script>",
                @"javascript:",
                @"on\w+\s*=",
                @"<iframe[^>]*>",
                @"<object[^>]*>",
                @"<embed[^>]*>"
            };

            // Query string kontrolü
            if (!string.IsNullOrEmpty(request.QueryString.Value))
            {
                foreach (var pattern in xssPatterns)
                {
                    if (System.Text.RegularExpressions.Regex.IsMatch(request.QueryString.Value, pattern, System.Text.RegularExpressions.RegexOptions.IgnoreCase))
                    {
                        _logger.LogWarning("XSS attempt detected in query string: {QueryString}", request.QueryString.Value);
                        return Task.FromResult(true);
                    }
                }
            }

            // Form data kontrolü
            if (request.HasFormContentType)
            {
                foreach (var formKey in request.Form.Keys)
                {
                    var formValue = request.Form[formKey];
                    foreach (var pattern in xssPatterns)
                    {
                        if (!string.IsNullOrEmpty(formValue) && System.Text.RegularExpressions.Regex.IsMatch(formValue.ToString(), pattern, System.Text.RegularExpressions.RegexOptions.IgnoreCase))
                        {
                            _logger.LogWarning("XSS attempt detected in form data: {FormKey}={FormValue}", formKey, formValue);
                            return Task.FromResult(true);
                        }
                    }
                }
            }

            return Task.FromResult(false);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "XSS check failed");
            return Task.FromResult(false);
        }
    }

    /// <summary>
    /// 🚨 Rate Limiting kontrolü
    /// </summary>
    private Task<bool> CheckRateLimitAsync(HttpContext context, string clientIp)
    {
        try
        {
            // Rate limiting aktif - SecurityMiddleware'de ek kontrol
            // Ana rate limiting RateLimitingMiddleware'de yapılıyor
            // Burada sadece ek güvenlik kontrolü
            _logger.LogDebug("Rate limit check for IP: {ClientIp}", clientIp);
            
            // API endpoint'leri için daha sıkı kontrol
            if (context.Request.Path.StartsWithSegments("/api"))
            {
                // API endpoint'leri için ek rate limiting kontrolü
                // Bu kontrol RateLimitingMiddleware ile koordineli çalışır
                return Task.FromResult(false); // RateLimitingMiddleware'e bırak
            }
            
            return Task.FromResult(false); // Normal sayfalar için rate limiting yok
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Rate limit check failed");
            return Task.FromResult(false);
        }
    }

    /// <summary>
    /// 🚨 Brute Force kontrolü
    /// </summary>
    private Task<bool> CheckBruteForceAsync(HttpContext context, string clientIp)
    {
        try
        {
            // Basit brute force kontrolü - gerçek implementasyonda cache kullanılmalı
            _logger.LogDebug("Brute force check for IP: {ClientIp}", clientIp);
            return Task.FromResult(false); // Şimdilik brute force kontrolü devre dışı
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Brute force check failed");
            return Task.FromResult(false);
        }
    }

    /// <summary>
    /// 🚨 Şüpheli aktivite kontrolü
    /// </summary>
    private Task<bool> CheckSuspiciousActivityAsync(HttpContext context)
    {
        try
        {
            var userId = GetUserIdFromContext(context);
            if (userId > 0)
            {
                var action = GetActionFromPath(context.Request.Path);
                _logger.LogDebug("Suspicious activity check for user: {UserId}, action: {Action}", userId, action);
                return Task.FromResult(false); // Şimdilik şüpheli aktivite kontrolü devre dışı
            }
            return Task.FromResult(false);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Suspicious activity check failed");
            return Task.FromResult(false);
        }
    }

    /// <summary>
    /// 🚫 Request'i engeller
    /// </summary>
    private Task BlockRequestAsync(HttpContext context, string reason)
    {
        context.Response.StatusCode = (int)HttpStatusCode.Forbidden;
        context.Response.ContentType = "application/json";
        
        var response = new
        {
            error = "Request blocked",
            reason = reason,
            timestamp = DateTime.UtcNow
        };

        return context.Response.WriteAsync(System.Text.Json.JsonSerializer.Serialize(response));
    }

    /// <summary>
    /// 📝 Güvenlik ihlalini loglar
    /// </summary>
    private Task LogSecurityViolationAsync(HttpContext context, string violationType, string clientIp)
    {
        try
        {
            var userId = GetUserIdFromContext(context);
            var userAgent = context.Request.Headers["User-Agent"].FirstOrDefault() ?? "Unknown";
            var referer = context.Request.Headers["Referer"].FirstOrDefault() ?? "Unknown";

            _logger.LogWarning("Security violation detected: {ViolationType} from IP: {ClientIp}, User: {UserId}, UserAgent: {UserAgent}, Referer: {Referer}",
                violationType, clientIp, userId, userAgent, referer);
            return Task.CompletedTask;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to log security violation");
            return Task.CompletedTask;
        }
    }

    /// <summary>
    /// 🚨 Güvenlik exception'ını işler
    /// </summary>
    private Task HandleSecurityExceptionAsync(HttpContext context, Exception ex)
    {
        try
        {
            _logger.LogError(ex, "Security middleware exception occurred");
            
            // Response başladıysa header değiştirme
            if (!context.Response.HasStarted)
            {
                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                context.Response.ContentType = "application/json";
            }
            
            var response = new
            {
                error = "Security error occurred",
                message = "An internal security error occurred",
                timestamp = DateTime.UtcNow
            };

            return context.Response.WriteAsync(System.Text.Json.JsonSerializer.Serialize(response));
        }
        catch (Exception handlerEx)
        {
            _logger.LogCritical(handlerEx, "Failed to handle security exception");
            if (!context.Response.HasStarted)
            {
                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            }
            return Task.CompletedTask;
        }
    }

    /// <summary>
    /// 🌐 Client IP adresini alır
    /// </summary>
    private string GetClientIpAddress(HttpContext context)
    {
        try
        {
            // X-Forwarded-For header'ını kontrol et (proxy/load balancer arkasında)
            var forwardedFor = context.Request.Headers["X-Forwarded-For"].FirstOrDefault();
            if (!string.IsNullOrEmpty(forwardedFor))
            {
                return forwardedFor.Split(',')[0].Trim();
            }

            // X-Real-IP header'ını kontrol et
            var realIp = context.Request.Headers["X-Real-IP"].FirstOrDefault();
            if (!string.IsNullOrEmpty(realIp))
            {
                return realIp;
            }

            // Remote IP adresini al
            return context.Connection.RemoteIpAddress?.ToString() ?? "Unknown";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get client IP address");
            return "Unknown";
        }
    }

    /// <summary>
    /// 🆔 Context'ten user ID'yi alır
    /// </summary>
    private int GetUserIdFromContext(HttpContext context)
    {
        try
        {
            var userIdClaim = context.User.FindFirst("sub") ?? context.User.FindFirst("nameid");
            if (userIdClaim != null && int.TryParse(userIdClaim.Value, out int userId))
            {
                return userId;
            }
            return 0;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get user ID from context");
            return 0;
        }
    }

    /// <summary>
    /// 🎯 Path'ten action'ı çıkarır
    /// </summary>
    private string GetActionFromPath(PathString path)
    {
        try
        {
            var pathSegments = path.Value?.Split('/', StringSplitOptions.RemoveEmptyEntries);
            if (pathSegments != null && pathSegments.Length > 0)
            {
                return pathSegments[0].ToLowerInvariant();
            }
            return "unknown";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get action from path");
            return "unknown";
        }
    }
}