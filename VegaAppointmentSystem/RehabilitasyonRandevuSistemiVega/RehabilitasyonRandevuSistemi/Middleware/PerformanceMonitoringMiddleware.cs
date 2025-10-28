using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Hosting;
using System.Diagnostics;

namespace RehabilitasyonRandevuSistemi.Middleware;

/// <summary>
/// 📊 Performans izleme middleware
/// </summary>
public class PerformanceMonitoringMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<PerformanceMonitoringMiddleware> _logger;
    private readonly Dictionary<string, long> _endpointTimings;
    private readonly long _memoryThreshold;

    public PerformanceMonitoringMiddleware(RequestDelegate next, ILogger<PerformanceMonitoringMiddleware> logger, IWebHostEnvironment environment)
    {
        _next = next;
        _logger = logger;
        _endpointTimings = new Dictionary<string, long>();
        
        // Environment'a göre memory threshold ayarla
        _memoryThreshold = environment.IsDevelopment() ? 200 * 1024 * 1024 : 100 * 1024 * 1024; // 200MB Development, 100MB Production
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();
        var originalBodyStream = context.Response.Body;

        try
        {
            using var memoryStream = new MemoryStream();
            context.Response.Body = memoryStream;

            await _next(context);

            stopwatch.Stop();
            var elapsedMs = stopwatch.ElapsedMilliseconds;

            // 📊 Performans metriklerini kaydet
            _ = LogPerformanceMetrics(context, elapsedMs);

            // ⚠️ Yavaş endpoint'leri uyar
            if (elapsedMs > 1000) // 1 saniyeden fazla
            {
                _logger.LogWarning("🐌 Yavaş endpoint: {Method} {Path} - {ElapsedMs}ms", 
                    context.Request.Method, context.Request.Path, elapsedMs);
            }

            // 📦 Response'u geri yaz
            memoryStream.Position = 0;
            await memoryStream.CopyToAsync(originalBodyStream);
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogError(ex, "❌ Endpoint hatası: {Method} {Path} - {ElapsedMs}ms", 
                context.Request.Method, context.Request.Path, stopwatch.ElapsedMilliseconds);
            throw;
        }
        finally
        {
            context.Response.Body = originalBodyStream;
        }
    }

    /// <summary>
    /// 📊 Performans metriklerini logla
    /// </summary>
    private Task LogPerformanceMetrics(HttpContext context, long elapsedMs)
    {
        var endpoint = $"{context.Request.Method} {context.Request.Path}";
        
        // 📈 Endpoint timing'lerini güncelle
        lock (_endpointTimings)
        {
            if (_endpointTimings.ContainsKey(endpoint))
            {
                _endpointTimings[endpoint] = (_endpointTimings[endpoint] + elapsedMs) / 2; // Ortalama
            }
            else
            {
                _endpointTimings[endpoint] = elapsedMs;
            }
        }

        // 📊 Detaylı log
        var logLevel = elapsedMs switch
        {
            < 100 => LogLevel.Debug,
            < 500 => LogLevel.Information,
            < 1000 => LogLevel.Warning,
            _ => LogLevel.Error
        };

        _logger.Log(logLevel, "📊 {Method} {Path} - {ElapsedMs}ms - Status: {StatusCode}", 
            context.Request.Method, 
            context.Request.Path, 
            elapsedMs, 
            context.Response.StatusCode);

        // 📈 Memory kullanımını izle
        var memoryUsage = GC.GetTotalMemory(false);
        if (memoryUsage > _memoryThreshold)
        {
            _logger.LogWarning("💾 Yüksek memory kullanımı: {MemoryUsage}MB (Threshold: {Threshold}MB)", 
                memoryUsage / 1024 / 1024, _memoryThreshold / 1024 / 1024);
        }

        return Task.CompletedTask;
    }

    /// <summary>
    /// 📊 Endpoint performans istatistikleri
    /// </summary>
    public Dictionary<string, long> GetEndpointTimings()
    {
        lock (_endpointTimings)
        {
            return new Dictionary<string, long>(_endpointTimings);
        }
    }

    /// <summary>
    /// 🧹 Performans verilerini temizle
    /// </summary>
    public void ClearTimings()
    {
        lock (_endpointTimings)
        {
            _endpointTimings.Clear();
        }
    }
}

/// <summary>
/// 📊 Performans metrikleri
/// </summary>
public class PerformanceMetrics
{
    public string Endpoint { get; set; } = string.Empty;
    public long AverageResponseTime { get; set; }
    public long MinResponseTime { get; set; }
    public long MaxResponseTime { get; set; }
    public int RequestCount { get; set; }
    public DateTime LastRequest { get; set; }
} 