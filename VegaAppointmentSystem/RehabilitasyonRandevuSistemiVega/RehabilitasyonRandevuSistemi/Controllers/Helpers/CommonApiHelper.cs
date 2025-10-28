using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RehabilitasyonRandevuSistemi.Data;
using RehabilitasyonRandevuSistemi.Models;
using RehabilitasyonRandevuSistemi.Extensions;

namespace RehabilitasyonRandevuSistemi.Controllers.Helpers;

/// <summary>
/// 🔧 Ortak API endpoint'leri için helper sınıfı
/// </summary>
public static class CommonApiHelper
{
    /// <summary>
    /// 👥 Danışanları getir
    /// </summary>
    public static async Task<IActionResult> GetDanisanlarAsync(ApplicationDbContext context, ILogger logger)
    {
        try
        {
            var danisanlar = await context.Danisanlar
                .Where(d => d.AktifMi && !d.KurumdanAyrildiMi)
                .OrderBy(d => d.AdSoyad)
                .Select(d => new { value = d.Id, text = d.AdSoyad })
                .ToListAsync();

            return new JsonResult(danisanlar);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "❌ Danışanlar API'si hatası");
            return new JsonResult(new List<object>());
        }
    }

    /// <summary>
    /// 👨‍⚕️ Terapistleri getir
    /// </summary>
    public static async Task<IActionResult> GetTerapistlerAsync(ApplicationDbContext context, ILogger logger)
    {
        try
        {
            var terapistler = await context.Terapistler
                .Where(t => t.AktifMi && !t.KurumdanAyrildiMi)
                .OrderBy(t => t.AdSoyad)
                .Select(t => new { value = t.Id, text = t.AdSoyad })
                .ToListAsync();

            return new JsonResult(terapistler);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "❌ Terapistler API'si hatası");
            return new JsonResult(new List<object>());
        }
    }


    /// <summary>
    /// 📊 Randevu durumlarını getir
    /// </summary>
    public static IActionResult GetRandevuDurumlariAsync(ApplicationDbContext context, ILogger logger)
    {
        try
        {
            var durumlar = Enum.GetValues<Models.Enums.RandevuDurumu>()
                .Select(d => new { value = (int)d, text = d.GetDisplayName() })
                .ToList();

            return new JsonResult(durumlar);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "❌ Randevu durumları API'si hatası");
            return new JsonResult(new List<object>());
        }
    }

    /// <summary>
    /// 👥 Detaylı danışan listesi getir
    /// </summary>
    public static async Task<IActionResult> GetDanisanlarDetayAsync(ApplicationDbContext context, ILogger logger)
    {
        try
        {
            var danisanlar = await context.Danisanlar
                .Where(d => d.AktifMi && !d.KurumdanAyrildiMi)
                .OrderBy(d => d.AdSoyad)
                .Select(d => new
                {
                    d.Id,
                    d.AdSoyad,
                    d.Telefon,
                    d.Email,
                    d.Bakiye,
                })
                .ToListAsync();

            return new JsonResult(new { success = true, data = danisanlar });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Danışanlar alınırken hata oluştu");
            return new JsonResult(new { success = false, message = "Danışanlar alınırken hata oluştu." });
        }
    }

    /// <summary>
    /// 👨‍⚕️ Detaylı terapist listesi getir
    /// </summary>
    public static async Task<IActionResult> GetTerapistlerDetayAsync(ApplicationDbContext context, ILogger logger)
    {
        try
        {
            var terapistler = await context.Terapistler
                .Where(t => t.AktifMi && !t.KurumdanAyrildiMi)
                .OrderBy(t => t.AdSoyad)
                .Select(t => new
                {
                    t.Id,
                    t.AdSoyad,
                    t.Telefon,
                    t.Email,
                    UzmanlikAlani = t.Not
                })
                .ToListAsync();

            return new JsonResult(new { success = true, data = terapistler });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Terapistler alınırken hata oluştu");
            return new JsonResult(new { success = false, message = "Terapistler alınırken hata oluştu." });
        }
    }

} 