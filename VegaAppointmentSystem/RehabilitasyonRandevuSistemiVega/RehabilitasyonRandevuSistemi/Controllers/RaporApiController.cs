using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RehabilitasyonRandevuSistemi.Data;
using RehabilitasyonRandevuSistemi.Models;
using RehabilitasyonRandevuSistemi.Services;
using RehabilitasyonRandevuSistemi.Extensions;

namespace RehabilitasyonRandevuSistemi.Controllers;

/// <summary>
/// 📊 Rapor işlemleri için API controller
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin,Yetkili,Terapist")]
public class RaporApiController : BaseController
{
    private readonly ApplicationDbContext _context;
    // Yeni Raporlama sistemi için dependency injection
    // private readonly IRaporlamaService _raporlamaService;

    public RaporApiController(
        ApplicationDbContext context,
        // IRaporlamaService raporlamaService,
        ILogger<RaporApiController> logger)
        : base(logger)
    {
        _context = context;
        // _raporlamaService = raporlamaService;
    }

    /// <summary>
    /// 📊 Dashboard verilerini getirir
    /// </summary>
    [HttpGet("GetDashboardData")]
    public async Task<IActionResult> GetDashboardData()
    {
        try
        {
            var today = DateTime.Today;
            var weekStart = today.AddDays(-(int)today.DayOfWeek);
            var weekEnd = weekStart.AddDays(7);

            var dashboardData = new
            {
                bugunRandevuSayisi = await GetTodayAppointmentsCount(today),
                haftalikRandevuSayisi = await GetWeeklyAppointmentsCount(today),
                aktifDanisanSayisi = await GetActiveClientsCount(),
                toplamGelir = await GetTotalRevenue(),
                yaklasanRandevular = await GetUpcomingAppointments(today),
                sonAktiviteler = await GetRecentActivities()
            };

            return Json(new { success = true, data = dashboardData });
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Dashboard verileri alınırken hata oluştu");
            return Json(new { success = false, message = "Dashboard verileri alınırken hata oluştu." });
        }
    }

    /// <summary>
    /// 🔍 Gelişmiş arama
    /// </summary>
    [HttpGet("AdvancedSearch")]
    public async Task<IActionResult> AdvancedSearch(
        string? query = null,
        string? type = null,
        DateTime? startDate = null,
        DateTime? endDate = null,
        int? page = 1,
        int? pageSize = 20)
    {
        try
        {
            var queryBuilder = _context.Randevular
                .Include(r => r.Danisan)
                .Include(r => r.Terapist)
                // SeansTipi kaldırıldı - artık UzmanlikAlani kullanılıyor
                .Where(r => r.AktifMi);

            // Arama filtresi
            if (!string.IsNullOrEmpty(query))
            {
                queryBuilder = queryBuilder.Where(r =>
                    (r.Danisan != null && r.Danisan.AdSoyad.Contains(query)) ||
                    (r.Terapist != null && r.Terapist.AdSoyad.Contains(query)) ||
                    (r.UzmanlikAlaniKategorisi != null && r.UzmanlikAlaniKategorisi.Ad.Contains(query)) ||
                    (!string.IsNullOrEmpty(r.Not) && r.Not.Contains(query)));
            }

            // Tip filtresi
            if (!string.IsNullOrEmpty(type))
            {
                switch (type.ToLower())
                {
                    case "bugun":
                        queryBuilder = queryBuilder.Where(r => r.Baslangic.Date == DateTime.Today);
                        break;
                    case "buhafta":
                        var weekStart = DateTime.Today.AddDays(-(int)DateTime.Today.DayOfWeek);
                        var weekEnd = weekStart.AddDays(7);
                        queryBuilder = queryBuilder.Where(r => r.Baslangic >= weekStart && r.Baslangic < weekEnd);
                        break;
                    case "buay":
                        queryBuilder = queryBuilder.Where(r => r.Baslangic.Month == DateTime.Today.Month && r.Baslangic.Year == DateTime.Today.Year);
                        break;
                }
            }

            // Tarih aralığı filtresi
            if (startDate.HasValue)
                queryBuilder = queryBuilder.Where(r => r.Baslangic >= startDate.Value);

            if (endDate.HasValue)
                queryBuilder = queryBuilder.Where(r => r.Baslangic <= endDate.Value);

            // Toplam kayıt sayısı
            var totalCount = await queryBuilder.CountAsync();

            // Sayfalama
            var skip = (page!.Value - 1) * pageSize!.Value;
            var randevular = await queryBuilder
                .OrderByDescending(r => r.Baslangic)
                .Skip(skip)
                .Take(pageSize.Value)
                .Select(r => new
                {
                    r.Id,
                    r.Baslangic,
                    r.Bitis,
                    r.Ucret,
                    r.Not,
                    r.OdemeAlindi,
                    danisan = new
                    {
                        r.Danisan!.Id,
                        r.Danisan.AdSoyad,
                        r.Danisan.Telefon
                    },
                    terapist = new
                    {
                        r.Terapist!.Id,
                        r.Terapist.AdSoyad
                    },
                    uzmanlikAlani = r.UzmanlikAlaniKategorisi != null ? r.UzmanlikAlaniKategorisi.Ad : "Bilinmiyor",
                    randevuDurumu = new
                    {
                        Id = r.RandevuDurumu.GetId(),
                        Ad = r.RandevuDurumu.GetDisplayName(),
                        RenkKodu = r.RandevuDurumu.GetDefaultColorCode()
                    }
                })
                .ToListAsync();

            var result = new
            {
                data = randevular,
                totalCount,
                page = page.Value,
                pageSize = pageSize.Value,
                totalPages = (int)Math.Ceiling((double)totalCount / pageSize.Value)
            };

            return Json(new { success = true, data = result });
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Gelişmiş arama sırasında hata oluştu");
            return Json(new { success = false, message = "Gelişmiş arama sırasında hata oluştu." });
        }
    }

    /// <summary>
    /// 📈 Terapist performans raporu
    /// </summary>
    [HttpGet("terapist-performans")]
    public async Task<IActionResult> GetTerapistPerformans(DateTime? startDate = null, DateTime? endDate = null)
    {
        try
        {
            var baslangic = startDate ?? DateTime.Today.AddDays(-30);
            var bitis = endDate ?? DateTime.Today;

            var terapistPerformans = await _context.Terapistler
                .Where(t => t.AktifMi)
                .Select(t => new
                {
                    t.Id,
                    t.AdSoyad,
                    randevuSayisi = _context.Randevular.Count(r =>
                        r.TerapistId == t.Id &&
                        r.Baslangic >= baslangic &&
                        r.Baslangic <= bitis &&
                        r.AktifMi),
                    tamamlananRandevu = _context.Randevular.Count(r =>
                        r.TerapistId == t.Id &&
                        r.Baslangic >= baslangic &&
                        r.Baslangic <= bitis &&
                        r.AktifMi &&
                        r.RandevuDurumu == Models.Enums.RandevuDurumu.Geldi),
                    toplamGelir = _context.Randevular
                        .Where(r => r.TerapistId == t.Id &&
                                   r.Baslangic >= baslangic &&
                                   r.Baslangic <= bitis &&
                                   r.AktifMi)
                        .Sum(r => r.Ucret ?? 0),
                    ortalamaRandevuSuresi = _context.Randevular
                        .Where(r => r.TerapistId == t.Id &&
                                   r.Baslangic >= baslangic &&
                                   r.Baslangic <= bitis &&
                                   r.AktifMi)
                        .Average(r => (r.Bitis - r.Baslangic).TotalMinutes)
                })
                .ToListAsync();

            return Json(new { success = true, data = terapistPerformans });
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Terapist performans raporu alınırken hata oluştu");
            return Json(new { success = false, message = "Terapist performans raporu alınırken hata oluştu." });
        }
    }

    /// <summary>
    /// 📊 Seans tipi analizi
    /// </summary>
    [HttpGet("seans-tipi-analizi")]
    public async Task<IActionResult> GetSeansTipiAnalizi(DateTime? startDate = null, DateTime? endDate = null)
    {
        try
        {
            var baslangic = startDate ?? DateTime.Today.AddDays(-30);
            var bitis = endDate ?? DateTime.Today;

            // SeansTipleri kaldırıldı - artık UzmanlikAlani kullanılıyor
            var seansTipiAnalizi = await _context.Randevular
                .Where(r => r.AktifMi && 
                           r.Baslangic >= baslangic && 
                           r.Baslangic <= bitis &&
                           r.UzmanlikAlaniKategorisi != null)
                .GroupBy(r => r.UzmanlikAlaniKategorisi!.Ad)
                .Select(g => new
                {
                    Id = 0, // Artık ID yok
                    Ad = g.Key,
                    randevuSayisi = g.Count(),
                    toplamGelir = g.Sum(r => r.Ucret ?? 0),
                    ortalamaUcret = g.Average(r => r.Ucret ?? 0)
                })
                .ToListAsync();

            return Json(new { success = true, data = seansTipiAnalizi });
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Seans tipi analizi alınırken hata oluştu");
            return Json(new { success = false, message = "Seans tipi analizi alınırken hata oluştu." });
        }
    }

    /// <summary>
    /// 💰 Gelir analizi
    /// </summary>
    [HttpGet("gelir-analizi")]
    public async Task<IActionResult> GetGelirAnalizi(DateTime? startDate = null, DateTime? endDate = null)
    {
        try
        {
            var baslangic = startDate ?? DateTime.Today.AddDays(-30);
            var bitis = endDate ?? DateTime.Today;

            var gelirAnalizi = await _context.Randevular
                .Where(r => r.Baslangic >= baslangic &&
                           r.Baslangic <= bitis &&
                           r.AktifMi)
                .GroupBy(r => r.Baslangic.Date)
                .Select(g => new
                {
                    tarih = g.Key,
                    toplamGelir = g.Sum(r => r.Ucret ?? 0),
                    randevuSayisi = g.Count(),
                    ortalamaGelir = g.Average(r => r.Ucret ?? 0)
                })
                .OrderBy(x => x.tarih)
                .ToListAsync();

            return Json(new { success = true, data = gelirAnalizi });
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Gelir analizi alınırken hata oluştu");
            return Json(new { success = false, message = "Gelir analizi alınırken hata oluştu." });
        }
    }

    // Helper metodlar
    private async Task<int> GetTodayAppointmentsCount(DateTime today)
    {
        return await _context.Randevular
            .CountAsync(r => r.Baslangic.Date == today.Date && r.AktifMi);
    }

    private async Task<int> GetWeeklyAppointmentsCount(DateTime today)
    {
        var weekStart = today.AddDays(-(int)today.DayOfWeek);
        var weekEnd = weekStart.AddDays(7);
        return await _context.Randevular
            .CountAsync(r => r.Baslangic >= weekStart && r.Baslangic < weekEnd && r.AktifMi);
    }

    private async Task<int> GetActiveClientsCount()
    {
        return await _context.Danisanlar
            .CountAsync(d => d.AktifMi);
    }

    private async Task<decimal> GetTotalRevenue()
    {
        return await _context.Randevular
            .Where(r => r.AktifMi)
            .SumAsync(r => r.Ucret ?? 0);
    }

    private async Task<List<object>> GetUpcomingAppointments(DateTime today)
    {
        return await _context.Randevular
            .Include(r => r.Danisan)
            .Include(r => r.Terapist)
            // SeansTipi kaldırıldı - artık UzmanlikAlani kullanılıyor
            .Where(r => r.Baslangic >= today && r.AktifMi)
            .OrderBy(r => r.Baslangic)
            .Take(5)
            .Select(r => new
            {
                r.Id,
                r.Baslangic,
                r.Bitis,
                danisanAdi = r.Danisan!.AdSoyad,
                terapistAdi = r.Terapist!.AdSoyad,
                uzmanlikAlani = r.UzmanlikAlaniKategorisi != null ? r.UzmanlikAlaniKategorisi.Ad : "Bilinmiyor"
            })
            .Cast<object>()
            .ToListAsync();
    }

    private async Task<List<object>> GetRecentActivities()
    {
        return await _context.Randevular
            .Include(r => r.Danisan)
            .Include(r => r.Terapist)
            .Where(r => r.OlusturmaTarihi >= DateTime.Today.AddDays(-7) && r.AktifMi)
            .OrderByDescending(r => r.OlusturmaTarihi)
            .Take(10)
            .Select(r => new
            {
                tip = "Randevu Oluşturuldu",
                tarih = r.OlusturmaTarihi,
                detay = $"{r.Danisan!.AdSoyad} için {r.Terapist!.AdSoyad} ile randevu oluşturuldu",
                randevuId = r.Id
            })
            .Cast<object>()
            .ToListAsync();
    }
} 