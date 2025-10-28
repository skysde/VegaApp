using RehabilitasyonRandevuSistemi.Middleware;

namespace RehabilitasyonRandevuSistemi.Extensions;

/// <summary>
/// 🛡️ Rate limiting extension metodları
/// </summary>
public static class RateLimitingExtensions
{
    /// <summary>
    /// Rate limiting middleware'ini ekler
    /// </summary>
    public static IServiceCollection AddRateLimiting(this IServiceCollection services, IConfiguration configuration)
    {
        // Rate limiting seçeneklerini konfigüre et
        services.Configure<RateLimitingOptions>(configuration.GetSection("RateLimiting"));
        
        // Rate limiting seçeneklerini register et
        services.AddSingleton<RateLimitingOptions>(provider =>
        {
            var config = provider.GetRequiredService<IConfiguration>();
            var options = new RateLimitingOptions();
            config.GetSection("RateLimiting").Bind(options);
            return options;
        });

        return services;
    }

    /// <summary>
    /// Rate limiting middleware'ini pipeline'a ekler
    /// </summary>
    public static IApplicationBuilder UseRateLimiting(this IApplicationBuilder app)
    {
        return app.UseMiddleware<RateLimitingMiddleware>();
    }
}
