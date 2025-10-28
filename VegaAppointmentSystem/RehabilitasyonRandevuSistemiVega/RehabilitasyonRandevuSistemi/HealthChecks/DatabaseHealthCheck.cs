using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.EntityFrameworkCore;
using RehabilitasyonRandevuSistemi.Data;

namespace RehabilitasyonRandevuSistemi.HealthChecks;

/// <summary>
/// 🗄️ Veritabanı sağlık kontrolü
/// </summary>
public class DatabaseHealthCheck : IHealthCheck
{
    private readonly ApplicationDbContext _context;

    public DatabaseHealthCheck(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        try
        {
            // Veritabanı bağlantısını test et
            await _context.Database.CanConnectAsync(cancellationToken);

            // Basit bir sorgu çalıştır
            var randevuCount = await _context.Randevular.CountAsync(cancellationToken);

            return HealthCheckResult.Healthy(
                description: $"Veritabanı bağlantısı başarılı. Toplam randevu sayısı: {randevuCount}",
                data: new Dictionary<string, object>
                {
                    { "RandevuSayisi", randevuCount },
                    { "DatabaseName", _context.Database.GetDbConnection().Database },
                    { "ServerName", _context.Database.GetDbConnection().DataSource }
                });
        }
        catch (Exception ex)
        {
            return HealthCheckResult.Unhealthy(
                description: "Veritabanı bağlantısı başarısız",
                exception: ex);
        }
    }
} 