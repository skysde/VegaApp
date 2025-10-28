using Microsoft.EntityFrameworkCore;
using RehabilitasyonRandevuSistemi.Data;
using RehabilitasyonRandevuSistemi.Models.Enums;

namespace RehabilitasyonRandevuSistemi.Services;

/// <summary>
/// 🔄 Randevu Durum Güncelleme Background Service
/// Randevu başlangıç zamanından 2 dakika sonra otomatik "Geldi" yapar
/// </summary>
public class RandevuDurumGuncellemeService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<RandevuDurumGuncellemeService> _logger;

    public RandevuDurumGuncellemeService(
        IServiceProvider serviceProvider,
        ILogger<RandevuDurumGuncellemeService> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("🔄 Randevu Durum Güncelleme Service başlatıldı");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await GuncelleRandevuDurumlari();
                await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Randevu durum güncelleme hatası");
                await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken); // Hata durumunda 5 dakika bekle
            }
        }

        _logger.LogInformation("🔄 Randevu Durum Güncelleme Service durduruldu");
    }

    private async Task GuncelleRandevuDurumlari()
    {
        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var simdininIkiDakikaOncesi = DateTime.Now.AddMinutes(-2);
        
        // Başlangıç zamanı 2 dakika önce geçmiş ve hala "Planlandi" durumunda olan randevuları bul
        var randevular = await context.Randevular
            .Where(r => r.Baslangic <= simdininIkiDakikaOncesi &&
                       r.RandevuDurumu == RandevuDurumu.Planlandi &&
                       r.AktifMi)
            .ToListAsync();

        if (randevular.Any())
        {
            foreach (var randevu in randevular)
            {
                randevu.RandevuDurumu = RandevuDurumu.Geldi;
                randevu.GuncellenmeTarihi = DateTime.Now;
            }

            await context.SaveChangesAsync();
            
            _logger.LogInformation("✅ {Count} randevu otomatik olarak 'Geldi' durumuna güncellendi", 
                randevular.Count);
        }
    }
}
