using System.Collections.Concurrent;
using System.Net;

namespace RehabilitasyonRandevuSistemi.Middleware;

/// <summary>
/// 🛡️ Rate limiting middleware - API endpoint'leri için throttling
/// </summary>
public class RateLimitingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RateLimitingMiddleware> _logger;
    private readonly RateLimitingOptions _options;

    // In-memory rate limiting store (production'da Redis kullanılmalı)
    private static readonly ConcurrentDictionary<string, RateLimitInfo> _rateLimitStore = new();

    public RateLimitingMiddleware(RequestDelegate next, ILogger<RateLimitingMiddleware> logger, RateLimitingOptions options)
    {
        _next = next;
        _logger = logger;
        _options = options;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            // Rate limiting kontrolü
            if (await IsRateLimitExceededAsync(context))
            {
                await HandleRateLimitExceededAsync(context);
                return;
            }

            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Rate limiting middleware error");
            await _next(context);
        }
    }

    /// <summary>
    /// Rate limit aşıldı mı kontrol eder
    /// </summary>
    private Task<bool> IsRateLimitExceededAsync(HttpContext context)
    {
        var clientId = GetClientIdentifier(context);
        var endpoint = GetEndpointIdentifier(context);

        var key = $"{clientId}:{endpoint}";
        var now = DateTime.UtcNow;

        // Endpoint-specific rate limiting ayarları
        var (maxRequests, window) = GetRateLimitSettings(context);

        // Rate limit bilgilerini al veya oluştur
        var rateLimitInfo = _rateLimitStore.AddOrUpdate(key, 
            new RateLimitInfo { FirstRequest = now, RequestCount = 1 },
            (k, existing) =>
            {
                // Zaman penceresi sıfırlanmış mı?
                if (now - existing.FirstRequest > window)
                {
                    return new RateLimitInfo { FirstRequest = now, RequestCount = 1 };
                }

                // Request sayısını artır
                return new RateLimitInfo 
                { 
                    FirstRequest = existing.FirstRequest, 
                    RequestCount = existing.RequestCount + 1 
                };
            });

        // Rate limit aşıldı mı?
        if (rateLimitInfo.RequestCount > maxRequests)
        {
            _logger.LogWarning("Rate limit exceeded for {ClientId} on {Endpoint}. Count: {Count}/{MaxRequests} in {Window}ms", 
                clientId, endpoint, rateLimitInfo.RequestCount, maxRequests, window.TotalMilliseconds);
            return Task.FromResult(true);
        }

        return Task.FromResult(false);
    }

    /// <summary>
    /// Endpoint'e göre rate limiting ayarlarını döner
    /// </summary>
    private (int maxRequests, TimeSpan window) GetRateLimitSettings(HttpContext context)
    {
        var path = context.Request.Path.Value?.ToLowerInvariant() ?? "";
        var method = context.Request.Method.ToUpperInvariant();

        // Login endpoint'i için özel kurallar
        if (path.Contains("/account/giris") || path.Contains("/account/login"))
        {
            return (_options.LoginMaxRequests, _options.LoginWindow);
        }

        // API endpoint'leri için özel kurallar
        if (path.StartsWith("/api"))
        {
            return (_options.ApiMaxRequests, _options.ApiWindow);
        }

        // Diğer endpoint'ler için genel kurallar
        return (_options.MaxRequests, _options.Window);
    }

    /// <summary>
    /// Rate limit aşıldığında response döner
    /// </summary>
    private async Task HandleRateLimitExceededAsync(HttpContext context)
    {
        var (maxRequests, window) = GetRateLimitSettings(context);
        
        context.Response.StatusCode = (int)HttpStatusCode.TooManyRequests;
        context.Response.Headers.Append("Retry-After", window.TotalSeconds.ToString());
        context.Response.Headers.Append("X-RateLimit-Limit", maxRequests.ToString());
        context.Response.Headers.Append("X-RateLimit-Remaining", "0");
        context.Response.Headers.Append("X-RateLimit-Reset", DateTime.UtcNow.Add(window).ToString("R"));

        var response = new
        {
            error = "Rate limit exceeded",
            message = $"Too many requests. Maximum {maxRequests} requests per {window.TotalMinutes} minute(s). Please try again after {window.TotalSeconds} seconds.",
            retryAfter = window.TotalSeconds,
            limit = maxRequests,
            window = window.TotalMinutes
        };

        await context.Response.WriteAsJsonAsync(response);
    }

    /// <summary>
    /// Client identifier'ı alır (IP + User Agent)
    /// </summary>
    private string GetClientIdentifier(HttpContext context)
    {
        var ipAddress = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        var userAgent = context.Request.Headers.UserAgent.ToString();
        return $"{ipAddress}:{userAgent.GetHashCode()}";
    }

    /// <summary>
    /// Endpoint identifier'ı alır
    /// </summary>
    private string GetEndpointIdentifier(HttpContext context)
    {
        var path = context.Request.Path.Value ?? "";
        var method = context.Request.Method;
        return $"{method}:{path}";
    }
}

/// <summary>
/// Rate limiting seçenekleri
/// </summary>
public class RateLimitingOptions
{
    public int MaxRequests { get; set; } = 1000; // Maksimum request sayısı (artırıldı)
    public TimeSpan Window { get; set; } = TimeSpan.FromMinutes(1); // Zaman penceresi
    public bool EnableLogging { get; set; } = true;
    
    // Login endpoint için özel rate limiting
    public int LoginMaxRequests { get; set; } = 5;
    public TimeSpan LoginWindow { get; set; } = TimeSpan.FromMinutes(5);
    
    // API endpoint'leri için özel rate limiting
    public int ApiMaxRequests { get; set; } = 60;
    public TimeSpan ApiWindow { get; set; } = TimeSpan.FromMinutes(1);
}

/// <summary>
/// Rate limit bilgileri
/// </summary>
public class RateLimitInfo
{
    public DateTime FirstRequest { get; set; }
    public int RequestCount { get; set; }
}
