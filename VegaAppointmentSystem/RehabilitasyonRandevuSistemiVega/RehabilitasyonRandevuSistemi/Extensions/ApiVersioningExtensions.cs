using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.AspNetCore.Mvc.Versioning;
using Microsoft.Extensions.Options;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace RehabilitasyonRandevuSistemi.Extensions;

/// <summary>
/// 🔧 API Versioning için extension methods - Senior Developer Standard
/// </summary>
public static class ApiVersioningExtensions
{
    /// <summary>
    /// API Versioning servislerini ekle
    /// </summary>
    public static IServiceCollection AddApiVersioningServices(this IServiceCollection services)
    {
        // API Versioning
        services.AddApiVersioning(opt =>
        {
            opt.DefaultApiVersion = new ApiVersion(1, 0);
            opt.AssumeDefaultVersionWhenUnspecified = true;
            opt.ApiVersionReader = ApiVersionReader.Combine(
                new UrlSegmentApiVersionReader(),
                new QueryStringApiVersionReader("version"),
                new HeaderApiVersionReader("X-Version"),
                new MediaTypeApiVersionReader("ver")
            );
            opt.ReportApiVersions = true;
        });

        // API Versioning Explorer
        services.AddVersionedApiExplorer(setup =>
        {
            setup.GroupNameFormat = "'v'VVV";
            setup.SubstituteApiVersionInUrl = true;
        });

        // Swagger Configuration
        services.AddTransient<IConfigureOptions<SwaggerGenOptions>, ConfigureSwaggerOptions>();
        services.AddSwaggerGen();

        return services;
    }
}

/// <summary>
/// 🔧 Swagger configuration for API versioning
/// </summary>
public class ConfigureSwaggerOptions : IConfigureOptions<SwaggerGenOptions>
{
    private readonly IApiVersionDescriptionProvider _provider;

    public ConfigureSwaggerOptions(IApiVersionDescriptionProvider provider)
    {
        _provider = provider;
    }

    public void Configure(SwaggerGenOptions options)
    {
        foreach (var description in _provider.ApiVersionDescriptions)
        {
            options.SwaggerDoc(description.GroupName, CreateInfoForApiVersion(description));
        }
    }

    private static Microsoft.OpenApi.Models.OpenApiInfo CreateInfoForApiVersion(ApiVersionDescription description)
    {
        var info = new Microsoft.OpenApi.Models.OpenApiInfo()
        {
            Title = "Rehabilitasyon Randevu Sistemi API",
            Version = description.ApiVersion.ToString(),
            Description = "Rehabilitasyon merkezi randevu yönetim sistemi API'si",
            Contact = new Microsoft.OpenApi.Models.OpenApiContact
            {
                Name = "Senior Developer",
                Email = "developer@rehabilitasyon.com"
            },
            License = new Microsoft.OpenApi.Models.OpenApiLicense
            {
                Name = "MIT License",
                Url = new Uri("https://opensource.org/licenses/MIT")
            }
        };

        if (description.IsDeprecated)
        {
            info.Description += " (Bu versiyon kullanımdan kaldırılmıştır.)";
        }

        return info;
    }
}
