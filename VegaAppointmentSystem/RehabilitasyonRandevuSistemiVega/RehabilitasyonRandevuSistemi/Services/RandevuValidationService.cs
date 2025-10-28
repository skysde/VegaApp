using Microsoft.EntityFrameworkCore;
using RehabilitasyonRandevuSistemi.Data;
using RehabilitasyonRandevuSistemi.Models;
using RehabilitasyonRandevuSistemi.Models.ViewModels;

namespace RehabilitasyonRandevuSistemi.Services;

/// <summary>
/// 🔍 Randevu validasyon servisi
/// </summary>
public class RandevuValidationService : IRandevuValidationService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<RandevuValidationService> _logger;

    public RandevuValidationService(
        ApplicationDbContext _context,
        ILogger<RandevuValidationService> logger)
    {
        this._context = _context;
        _logger = logger;
    }

    /// <summary>
    /// 🔍 Grup seansı validasyonu
    /// </summary>
    public async Task<(bool gecerli, string mesaj)> ValidateGrupSeansiAsync(HizliRandevuRequest request)
    {
        try
        {
            // Maksimum katılımcı kontrolü
            if (request.MaksimumKatilimci.HasValue && request.DanisanIdleri.Count > request.MaksimumKatilimci.Value)
            {
                return (false, $"Katılımcı sayısı ({request.DanisanIdleri.Count}) maksimum katılımcı sayısını ({request.MaksimumKatilimci.Value}) aşıyor.");
            }

            // Minimum katılımcı kontrolü
            if (request.DanisanIdleri.Count < 2)
            {
                return (false, "Grup seansı için en az 2 katılımcı gereklidir.");
            }

            // Danışan "Kurumdan Ayrıldı" kontrolü
            var danisanlar = await _context.Danisanlar
                .Where(d => request.DanisanIdleri.Contains(d.Id))
                .ToListAsync();

            var ayrilanDanisanlar = danisanlar.Where(d => d.KurumdanAyrildiMi).ToList();
            if (ayrilanDanisanlar.Any())
            {
                var ayrilanlar = string.Join(", ", ayrilanDanisanlar.Select(d => d.AdSoyad));
                return (false, $"Aşağıdaki danışanlar kurumdan ayrılmış: {ayrilanlar}");
            }

            return (true, "Validasyon başarılı.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Grup seansı validasyonu sırasında hata oluştu");
            return (false, "Validasyon sırasında bir hata oluştu.");
        }
    }

    /// <summary>
    /// 🔍 Bireysel randevu validasyonu
    /// </summary>
    public async Task<(bool gecerli, string mesaj)> ValidateBireyselRandevuAsync(RandevuViewModel model)
    {
        try
        {
            // Danışan "Kurumdan Ayrıldı" kontrolü
            if (model.DanisanId > 0)
            {
                var danisan = await _context.Danisanlar.FindAsync(model.DanisanId);
                if (danisan != null && danisan.KurumdanAyrildiMi)
                {
                    return (false, $"Danışan {danisan.AdSoyad} kurumdan ayrılmış. Randevu oluşturulamaz.");
                }
            }

            return (true, "Validasyon başarılı.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Bireysel randevu validasyonu sırasında hata oluştu");
            return (false, "Validasyon sırasında bir hata oluştu.");
        }
    }
}

/// <summary>
/// 🔍 Randevu validasyon servisi interface
/// </summary>
public interface IRandevuValidationService
{
    /// <summary>
    /// Grup seansı validasyonu yapar
    /// </summary>
    Task<(bool gecerli, string mesaj)> ValidateGrupSeansiAsync(HizliRandevuRequest request);

    /// <summary>
    /// Bireysel randevu validasyonu yapar
    /// </summary>
    Task<(bool gecerli, string mesaj)> ValidateBireyselRandevuAsync(RandevuViewModel model);
}

