using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RehabilitasyonRandevuSistemi.Data;
using RehabilitasyonRandevuSistemi.Models;
using RehabilitasyonRandevuSistemi.Models.Enums;
using RehabilitasyonRandevuSistemi.Services;
using RehabilitasyonRandevuSistemi.Extensions;

namespace RehabilitasyonRandevuSistemi.Controllers;

/// <summary>
/// 🛠️ Yardımcı işlemler için API controller
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin,Yetkili,Terapist")]
public class UtilApiController : BaseController
{
    private readonly ApplicationDbContext _context;
    private readonly IRandevuService _randevuService;
    private readonly IRenkAyarlariService _renkAyarlariService;

    public UtilApiController(
        ApplicationDbContext context,
        IRandevuService randevuService,
        IRenkAyarlariService renkAyarlariService,
        ILogger<UtilApiController> logger)
        : base(logger)
    {
        _context = context;
        _randevuService = randevuService;
        _renkAyarlariService = renkAyarlariService;
    }

    /// <summary>
    /// 🔍 Randevu öğelerini getirir (FullCalendar için)
    /// </summary>
    [HttpGet("GetRandevuItems")]
    public async Task<IActionResult> GetRandevuItems(int start = 0, int end = 20, string? filter = null)
    {
        try
        {
            var query = _context.Randevular
                .Include(r => r.Danisan)
                .Include(r => r.Terapist)
                // SeansTipi kaldırıldı - artık Terapist.UzmanlikAlani kullanılıyor
                .Where(r => r.AktifMi);

            // Filtreleme
            if (!string.IsNullOrEmpty(filter))
            {
                query = query.Where(r => 
                    (r.Danisan != null && r.Danisan.AdSoyad.Contains(filter)) || 
                    (r.Terapist != null && r.Terapist.AdSoyad.Contains(filter)) ||
                    (r.UzmanlikAlaniKategorisi != null && r.UzmanlikAlaniKategorisi.Ad.Contains(filter)));
            }

            var randevularData = await query
                .OrderBy(r => r.Baslangic)
                .Skip(start)
                .Take(end - start)
                .ToListAsync();

            var randevular = new List<object>();
            foreach (var r in randevularData)
            {
                var backgroundColor = await _renkAyarlariService.GetRandevuDurumuRenkAsync(r.RandevuDurumu);
                randevular.Add(new
                {
                    id = r.Id,
                    title = $"{r.Danisan!.AdSoyad} - {(r.UzmanlikAlaniKategorisi != null ? r.UzmanlikAlaniKategorisi.Ad : "")}",
                    start = r.Baslangic,
                    end = r.Bitis,
                    backgroundColor = backgroundColor,
                    borderColor = backgroundColor,
                    textColor = "#ffffff",
                    extendedProps = new
                    {
                        danisanId = r.DanisanId,
                        terapistId = r.TerapistId,
                        uzmanlikAlani = (r.UzmanlikAlaniKategorisi != null ? r.UzmanlikAlaniKategorisi.Ad : ""),
                        ucret = r.Ucret,
                        odemeAlindi = r.OdemeAlindi,
                        durum = r.RandevuDurumu.GetDisplayName()
                    }
                });
            }

            return Json(new { success = true, data = randevular });
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Randevu öğeleri alınırken hata oluştu");
            return Json(new { success = false, message = "Randevu öğeleri alınırken hata oluştu." });
        }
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
                // SeansTipi kaldırıldı - artık Terapist.UzmanlikAlani kullanılıyor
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
            var randevularData = await queryBuilder
                .OrderByDescending(r => r.Baslangic)
                .Skip(skip)
                .Take(pageSize.Value)
                .ToListAsync();

            var randevular = new List<object>();
            foreach (var r in randevularData)
            {
                var renkKodu = await _renkAyarlariService.GetRandevuDurumuRenkAsync(r.RandevuDurumu);
                randevular.Add(new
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
                    uzmanlikAlani = (r.UzmanlikAlaniKategorisi != null ? r.UzmanlikAlaniKategorisi.Ad : ""),
                    randevuDurumu = new
                    {
                        Id = r.RandevuDurumu.GetId(),
                        Ad = r.RandevuDurumu.GetDisplayName(),
                        RenkKodu = renkKodu
                    }
                });
            }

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
    /// 🎯 Drop işlemlerini handle eder
    /// </summary>
    [HttpPost("HandleDrop")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Yetkili,Terapist")]
    public async Task<IActionResult> HandleDrop([FromBody] HandleDropRequest request)
    {
        try
        {
            switch (request.ItemType.ToLower())
            {
                case "randevu":
                    return await HandleRandevuDrop(request);
                case "danisan":
                    return await HandleDanisanDrop(request);
                case "terapist":
                    return await HandleTerapistDrop(request);
                default:
                    return Json(new { success = false, message = "Geçersiz öğe tipi." });
            }
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Drop işlemi sırasında hata oluştu");
            return Json(new { success = false, message = "Drop işlemi sırasında hata oluştu." });
        }
    }

    private async Task<IActionResult> HandleRandevuDrop(HandleDropRequest request)
    {
        if (!int.TryParse(request.ItemId, out int randevuId))
            return Json(new { success = false, message = "Geçersiz randevu ID." });

        var randevu = await _context.Randevular
            .Include(r => r.Danisan)
            .Include(r => r.Terapist)
            .FirstOrDefaultAsync(r => r.Id == randevuId);

        if (randevu == null)
            return Json(new { success = false, message = "Randevu bulunamadı." });

        // Yeni tarih/saat bilgisini parse et
        if (!DateTime.TryParse(request.DropZoneId, out var yeniTarih))
            return Json(new { success = false, message = "Geçersiz tarih formatı." });

        var sure = randevu.Bitis - randevu.Baslangic;
        var yeniBitis = yeniTarih.Add(sure);

        // Çakışma kontrolü
        var (cakisiyor, cakisanRandevular) = await _randevuService.CheckCakismaAsync(
            randevu.TerapistId, yeniTarih, yeniBitis, randevuId);

        if (cakisiyor)
        {
            var cakisanMesaj = $"Çakışan randevular: {string.Join(", ", cakisanRandevular.Select(r => $"{r.Danisan?.AdSoyad ?? "Bilinmeyen"} ({r.Baslangic:HH:mm})"))}";
            return Json(new { success = false, message = cakisanMesaj });
        }

        // Randevu güncelle
        randevu.Baslangic = yeniTarih;
        randevu.Bitis = yeniBitis;
        randevu.GuncellenmeTarihi = DateTime.Now;
        randevu.GuncelleyenKullaniciId = GetCurrentUserId() ?? 0;

        await _context.SaveChangesAsync();

        return Json(new { success = true, message = "Randevu başarıyla taşındı." });
    }

    private async Task<IActionResult> HandleDanisanDrop(HandleDropRequest request)
    {
        // Danışan drop işlemi - yeni randevu oluştur
        if (!int.TryParse(request.ItemId, out int danisanId))
            return Json(new { success = false, message = "Geçersiz danışan ID." });

        if (!DateTime.TryParse(request.DropZoneId, out var yeniTarih))
            return Json(new { success = false, message = "Geçersiz tarih formatı." });

        // Varsayılan değerler
        var varsayilanTerapistId = await _context.Terapistler
            .Where(t => t.AktifMi)
            .Select(t => t.Id)
            .FirstOrDefaultAsync();

        // SeansTipi kaldırıldı - artık Terapist.UzmanlikAlani kullanılıyor
        var varsayilanTerapist = await _context.Terapistler
            .Where(t => t.AktifMi)
            .FirstOrDefaultAsync();

        if (varsayilanTerapistId == 0 || varsayilanTerapist == null)
            return Json(new { success = false, message = "Varsayılan terapist bulunamadı." });

        var yeniRandevu = new Randevu
        {
            DanisanId = danisanId,
            TerapistId = varsayilanTerapistId,
            UzmanlikAlaniKategorisiId = varsayilanTerapist.UzmanlikAlaniKategorisiId,
            Baslangic = yeniTarih,
            Bitis = yeniTarih.AddMinutes(40), // Varsayılan 40 dakika
            Ucret = 0,
            Not = "Drag & Drop ile oluşturuldu",
            RandevuDurumu = Models.Enums.RandevuDurumu.Geldi,
            AktifMi = true,
            KayitTarihi = DateTime.Now,
            OlusturmaTarihi = DateTime.Now,
            OlusturanKullaniciId = GetCurrentUserId() ?? 0
        };

        _context.Randevular.Add(yeniRandevu);
        await _context.SaveChangesAsync();

        return Json(new { success = true, message = "Yeni randevu oluşturuldu.", randevuId = yeniRandevu.Id });
    }

    private async Task<IActionResult> HandleTerapistDrop(HandleDropRequest request)
    {
        // Terapist drop işlemi - randevu terapistini değiştir
        if (!int.TryParse(request.ItemId, out int terapistId))
            return Json(new { success = false, message = "Geçersiz terapist ID." });

        if (!int.TryParse(request.DropZoneId, out int randevuId))
            return Json(new { success = false, message = "Geçersiz randevu ID." });

        var randevu = await _context.Randevular
            .FirstOrDefaultAsync(r => r.Id == randevuId);

        if (randevu == null)
            return Json(new { success = false, message = "Randevu bulunamadı." });

        // Çakışma kontrolü
        var (cakisiyor, cakisanRandevular) = await _randevuService.CheckCakismaAsync(
            terapistId, randevu.Baslangic, randevu.Bitis, randevuId);

        if (cakisiyor)
        {
            var cakisanMesaj = $"Çakışan randevular: {string.Join(", ", cakisanRandevular.Select(r => $"{r.Danisan?.AdSoyad ?? "Bilinmeyen"} ({r.Baslangic:HH:mm})"))}";
            return Json(new { success = false, message = cakisanMesaj });
        }

        // Randevu güncelle
        randevu.TerapistId = terapistId;
        randevu.GuncellenmeTarihi = DateTime.Now;
        randevu.GuncelleyenKullaniciId = GetCurrentUserId() ?? 0;

        await _context.SaveChangesAsync();

        return Json(new { success = true, message = "Randevu terapisti değiştirildi." });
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
            // SeansTipi kaldırıldı - artık Terapist.UzmanlikAlani kullanılıyor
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
                uzmanlikAlani = (r.UzmanlikAlaniKategorisi != null ? r.UzmanlikAlaniKategorisi.Ad : "")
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

    /// <summary>
    /// 👨‍⚕️ Tüm aktif terapistleri getirir (detaylı)
    /// </summary>
    [HttpGet("GetAllTerapistler")]
    public async Task<IActionResult> GetAllTerapistler()
    {
        try
        {
            var terapistler = await _context.Terapistler
                .Include(t => t.UzmanlikAlaniKategorisi)
                .Where(t => t.AktifMi && !t.KurumdanAyrildiMi)
                .OrderBy(t => t.AdSoyad)
                .Select(t => new
                {
                    id = t.Id,
                    adSoyad = t.AdSoyad,
                    telefon = t.Telefon ?? string.Empty,
                    email = t.Email ?? string.Empty,
                    uzmanlikAlani = t.UzmanlikAlaniKategorisi != null ? t.UzmanlikAlaniKategorisi.Ad : "Belirtilmemiş",
                    uzmanlikAlaniId = t.UzmanlikAlaniKategorisiId
                })
                .ToListAsync();

            return Json(new { success = true, data = terapistler });
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Tüm terapistler alınırken hata oluştu");
            return Json(new { success = false, message = "Terapistler alınırken bir hata oluştu." });
        }
    }

    /// <summary>
    /// 👥 Tüm aktif danışanları getirir (detaylı)
    /// </summary>
    [HttpGet("GetAllDanisanlar")]
    public async Task<IActionResult> GetAllDanisanlar()
    {
        try
        {
            var danisanlar = await _context.Danisanlar
                .Where(d => d.AktifMi && !d.KurumdanAyrildiMi)
                .OrderBy(d => d.AdSoyad)
                .Select(d => new
                {
                    id = d.Id,
                    adSoyad = d.AdSoyad,
                    telefon = d.Telefon ?? string.Empty,
                    email = d.Email ?? string.Empty,
                    bakiye = d.Bakiye,
                    randevuTuru = d.VarsayilanRandevuTuru.ToString()
                })
                .ToListAsync();

            return Json(new { success = true, data = danisanlar });
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Tüm danışanlar alınırken hata oluştu");
            return Json(new { success = false, message = "Danışanlar alınırken bir hata oluştu." });
        }
    }

    /// <summary>
    /// 🎯 Randevu durumu ID'sini getirir
    /// </summary>
    private int GetRandevuDurumuIdAsync(string durumAdi)
    {
        return durumAdi.ToLower() switch
        {
            "geldi" => (int)Models.Enums.RandevuDurumu.Geldi,
            "gelmedi" => (int)Models.Enums.RandevuDurumu.Gelmedi,
            "iptal" => (int)Models.Enums.RandevuDurumu.Iptal,
            _ => (int)Models.Enums.RandevuDurumu.Geldi
        };
    }
} 