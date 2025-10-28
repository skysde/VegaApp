using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using RehabilitasyonRandevuSistemi.Models.Enums;
using Microsoft.EntityFrameworkCore;
using RehabilitasyonRandevuSistemi.Data;
using RehabilitasyonRandevuSistemi.Models;
using RehabilitasyonRandevuSistemi.Services;
using System.Security.Claims;
using RehabilitasyonRandevuSistemi.Models.ViewModels;
using RehabilitasyonRandevuSistemi.Models.Common;

namespace RehabilitasyonRandevuSistemi.Controllers;

/// <summary>
/// 📅 Devamsızlık yönetimi controller'ı
/// </summary>
[Authorize(Roles = "Admin,Yetkili")]
public class DevamsizlikController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IDevamsizlikService _devamsizlikService;
    private readonly ILogger<DevamsizlikController> _logger;

    public DevamsizlikController(ApplicationDbContext context, IDevamsizlikService devamsizlikService, ILogger<DevamsizlikController> logger)
    {
        _context = context;
        _devamsizlikService = devamsizlikService;
        _logger = logger;
    }

    /// <summary>
    /// 📊 Devamsızlık listesi - sekmeli görünüm (Danışan, Terapist, Personel)
    /// </summary>
    [Authorize(Roles = "Admin,Yetkili")]
    public async Task<IActionResult> Index(DevamsizlikTipi tip = DevamsizlikTipi.Danisan, int page = 1, int pageSize = 25, 
        DateTime? baslangicTarihi = null, DateTime? bitisTarihi = null, 
        DevamsizlikTuru? devamsizlikTuru = null, bool? mazeretliMi = null, string? searchTerm = null)
    {
        try
        {
            // Filtreleme parametreleri
            var filter = new DevamsizlikFilterViewModel
            {
                Tip = tip,
                Page = page,
                PageSize = pageSize,
                BaslangicTarihi = baslangicTarihi,
                BitisTarihi = bitisTarihi,
                DevamsizlikTuru = devamsizlikTuru,
                MazeretliMi = mazeretliMi,
                SearchTerm = searchTerm
            };

            // Sayfalanmış devamsızlık verilerini getir
            var devamsizliklar = await _devamsizlikService.GetPagedAsync(
                tip.ToLowerString(), page, pageSize, baslangicTarihi, bitisTarihi, devamsizlikTuru, mazeretliMi, searchTerm);

            // İstatistikleri getir
            var istatistikler = await _devamsizlikService.GetStatisticsAsync();
            var istatistikViewModel = new DevamsizlikIstatistikViewModel
            {
                DanisanDevamsizlik = ((dynamic)istatistikler).DanisanDevamsizlikSayisi,
                TerapistDevamsizlik = ((dynamic)istatistikler).TerapistDevamsizlikSayisi,
                PersonelDevamsizlik = ((dynamic)istatistikler).PersonelDevamsizlikSayisi,
                ToplamDevamsizlik = ((dynamic)istatistikler).ToplamDevamsizlik,
                MazeretliDevamsizlik = ((dynamic)istatistikler).MazeretliDevamsizlik,
                MazeretsizDevamsizlik = ((dynamic)istatistikler).MazeretsizDevamsizlik
            };

            // ViewModel oluştur
            var model = new DevamsizlikListViewModel
            {
                Devamsizliklar = devamsizliklar,
                Filter = filter,
                Istatistikler = istatistikViewModel
            };

            return View(model);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Devamsızlık listesi yüklenirken hata oluştu");
            TempData["Error"] = "Devamsızlık listesi yüklenirken bir hata oluştu.";
            
            // Hata durumunda boş model döndür
            var emptyModel = new DevamsizlikListViewModel
            {
                Devamsizliklar = new PagedResult<object>(),
                Filter = new DevamsizlikFilterViewModel { Tip = tip },
                Istatistikler = new DevamsizlikIstatistikViewModel()
            };
            
            return View(emptyModel);
        }
    }

    /// <summary>
    /// ❌ Manuel devamsızlık ekleme kaldırıldı - Sadece otomatik devamsızlık sistemi kullanılıyor
    /// </summary>
    public IActionResult Ekle(DevamsizlikTipi tip, int? id)
    {
        TempData["Info"] = "Manuel devamsızlık sistemi kaldırıldı. Devamsızlık kayıtları sadece randevu iptal durumunda otomatik oluşturulur.";
        return RedirectToAction("Index", new { tip });
    }

    /// <summary>
    /// ❌ Manuel devamsızlık silme kaldırıldı - Sadece otomatik devamsızlık sistemi kullanılıyor
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Sil(DevamsizlikTipi tip, int id)
    {
        TempData["Info"] = "Manuel devamsızlık sistemi kaldırıldı. Devamsızlık kayıtları sadece randevu iptal durumunda otomatik oluşturulur.";
        return RedirectToAction("Index", new { tip });
    }

    /// <summary>
    /// 📊 Devamsızlık grafikleri sayfası
    /// </summary>
    public async Task<IActionResult> Grafikler()
    {
        try
        {
            // İstatistikleri al
            var statistics = await _devamsizlikService.GetStatisticsAsync();
            ViewData["Statistics"] = statistics;
            
            return View();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Devamsızlık grafikleri yüklenirken hata oluştu");
            TempData["ErrorMessage"] = "Grafikler yüklenirken bir hata oluştu.";
            return View();
        }
    }

    /// <summary>
    /// 📈 Devamsızlık grafik verilerini getir (JSON API)
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetDevamsizlikGrafikData(DevamsizlikTipi tip, DateTime? baslangic, DateTime? bitis)
    {
        try
        {
            var grafikVerileri = await _devamsizlikService.GetGrafikVerileriAsync(baslangic, bitis);
            return Json(new { success = true, data = grafikVerileri });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Grafik verileri getirilirken hata oluştu");
            return Json(new { success = false, message = "Grafik verileri getirilirken bir hata oluştu." });
        }
    }

    /// <summary>
    /// 📊 Dashboard widget verilerini getirir (AJAX)
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetDashboardWidgetData()
    {
        try
        {
            var widgetVerileri = await _devamsizlikService.GetDashboardWidgetVerileriAsync();
            return Json(new { success = true, data = widgetVerileri });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Dashboard widget verileri getirilirken hata oluştu");
            return Json(new { success = false, message = "Dashboard widget verileri getirilirken bir hata oluştu." });
        }
    }

    /// <summary>
    /// 📊 Aylık devamsızlık trendi verilerini getir
    /// </summary>
    private async Task<object> GetAylikDevamsizlikTrendi(DevamsizlikTipi tip, DateTime baslangic, DateTime bitis)
    {
        var aylar = new List<string>();
        var devamsizlikSayilari = new List<int>();

        for (var tarih = baslangic; tarih <= bitis; tarih = tarih.AddMonths(1))
        {
            aylar.Add(tarih.ToString("MMM yyyy"));
            
            var sayi = tip switch
            {
                DevamsizlikTipi.Danisan => await _context.DanisanDevamsizliklar
                    .Where(d => d.Tarih.Month == tarih.Month && d.Tarih.Year == tarih.Year)
                    .CountAsync(),
                DevamsizlikTipi.Terapist => await _context.TerapistDevamsizliklar
                    .Where(d => d.Tarih.Month == tarih.Month && d.Tarih.Year == tarih.Year)
                    .CountAsync(),
                DevamsizlikTipi.Personel => await _context.PersonelDevamsizliklar
                    .Where(d => d.Tarih.Month == tarih.Month && d.Tarih.Year == tarih.Year)
                    .CountAsync(),
                _ => 0
            };
            
            devamsizlikSayilari.Add(sayi);
        }

        return new { aylar, devamsizlikSayilari };
    }

    /// <summary>
    /// 🎯 Devamsızlık türlerine göre dağılım verilerini getir
    /// </summary>
    private async Task<object> GetDevamsizlikTurDagilimi(DevamsizlikTipi tip, DateTime baslangic, DateTime bitis)
    {
        var turler = new List<string>();
        var sayilar = new List<int>();

        var turlerListesi = Enum.GetValues<DevamsizlikTuru>();

        foreach (var tur in turlerListesi)
        {
            var sayi = tip switch
            {
                DevamsizlikTipi.Danisan => await _context.DanisanDevamsizliklar
                    .Where(d => d.DevamsizlikTuru == tur && d.Tarih >= baslangic && d.Tarih <= bitis)
                    .CountAsync(),
                DevamsizlikTipi.Terapist => await _context.TerapistDevamsizliklar
                    .Where(d => d.DevamsizlikTuru == tur && d.Tarih >= baslangic && d.Tarih <= bitis)
                    .CountAsync(),
                DevamsizlikTipi.Personel => await _context.PersonelDevamsizliklar
                    .Where(d => d.DevamsizlikTuru == tur && d.Tarih >= baslangic && d.Tarih <= bitis)
                    .CountAsync(),
                _ => 0
            };

            if (sayi > 0)
            {
                turler.Add(tur.ToDisplayString());
                sayilar.Add(sayi);
            }
        }

        return new { turler, sayilar };
    }

    /// <summary>
    /// 👥 Kişi bazlı devamsızlık karşılaştırması verilerini getir
    /// </summary>
    private async Task<object> GetKisiBazliDevamsizlik(DevamsizlikTipi tip, DateTime baslangic, DateTime bitis)
    {
        var kisiler = new List<string>();
        var devamsizlikSayilari = new List<int>();

        if (tip == DevamsizlikTipi.Danisan)
        {
            var danisanlar = await _context.DanisanDevamsizliklar
                .Include(d => d.Danisan)
                .Where(d => d.Tarih >= baslangic && d.Tarih <= bitis)
                .GroupBy(d => d.Danisan.AdSoyad)
                .Select(g => new { AdSoyad = g.Key, Sayi = g.Count() })
                .OrderByDescending(x => x.Sayi)
                .Take(10)
                .ToListAsync();

            kisiler = danisanlar.Select(d => d.AdSoyad).ToList();
            devamsizlikSayilari = danisanlar.Select(d => d.Sayi).ToList();
        }
        else if (tip == DevamsizlikTipi.Terapist)
        {
            var terapistler = await _context.TerapistDevamsizliklar
                .Include(d => d.Terapist)
                .Where(d => d.Tarih >= baslangic && d.Tarih <= bitis)
                .GroupBy(d => d.Terapist.AdSoyad)
                .Select(g => new { AdSoyad = g.Key, Sayi = g.Count() })
                .OrderByDescending(x => x.Sayi)
                .Take(10)
                .ToListAsync();

            kisiler = terapistler.Select(t => t.AdSoyad).ToList();
            devamsizlikSayilari = terapistler.Select(t => t.Sayi).ToList();
        }
        else if (tip == DevamsizlikTipi.Personel)
        {
            var personeller = await _context.PersonelDevamsizliklar
                .Include(d => d.Personel)
                .Where(d => d.Tarih >= baslangic && d.Tarih <= bitis)
                .GroupBy(d => d.Personel.AdSoyad)
                .Select(g => new { AdSoyad = g.Key, Sayi = g.Count() })
                .OrderByDescending(x => x.Sayi)
                .Take(10)
                .ToListAsync();

            kisiler = personeller.Select(p => p.AdSoyad).ToList();
            devamsizlikSayilari = personeller.Select(p => p.Sayi).ToList();
        }

        return new { kisiler, devamsizlikSayilari };
    }

    /// <summary>
    /// ⚖️ Mazeretli/Mazeretsiz oranı verilerini getir
    /// </summary>
    private async Task<object> GetMazeretOrani(DevamsizlikTipi tip, DateTime baslangic, DateTime bitis)
    {
        var mazeretli = 0;
        var mazeretsiz = 0;

        if (tip == DevamsizlikTipi.Danisan)
        {
            mazeretli = await _context.DanisanDevamsizliklar
                .Where(d => d.MazeretliMi && d.Tarih >= baslangic && d.Tarih <= bitis)
                .CountAsync();
            mazeretsiz = await _context.DanisanDevamsizliklar
                .Where(d => !d.MazeretliMi && d.Tarih >= baslangic && d.Tarih <= bitis)
                .CountAsync();
        }
        else if (tip == DevamsizlikTipi.Terapist)
        {
            mazeretli = await _context.TerapistDevamsizliklar
                .Where(d => d.MazeretliMi && d.Tarih >= baslangic && d.Tarih <= bitis)
                .CountAsync();
            mazeretsiz = await _context.TerapistDevamsizliklar
                .Where(d => !d.MazeretliMi && d.Tarih >= baslangic && d.Tarih <= bitis)
                .CountAsync();
        }
        else if (tip == DevamsizlikTipi.Personel)
        {
            mazeretli = await _context.PersonelDevamsizliklar
                .Where(d => d.MazeretliMi && d.Tarih >= baslangic && d.Tarih <= bitis)
                .CountAsync();
            mazeretsiz = await _context.PersonelDevamsizliklar
                .Where(d => !d.MazeretliMi && d.Tarih >= baslangic && d.Tarih <= bitis)
                .CountAsync();
        }

        return new { mazeretli, mazeretsiz };
    }

    /// <summary>
    /// 👤 Mevcut kullanıcı ID'sini al
    /// </summary>
    private int? GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return int.TryParse(userIdClaim, out var userId) ? userId : null;
    }

    /// <summary>
    /// ❌ Manuel devamsızlık güncelleme kaldırıldı - Sadece otomatik devamsızlık sistemi kullanılıyor
    /// </summary>
    [HttpGet]
    public IActionResult Guncelle(DevamsizlikTipi tip, int id)
    {
        TempData["Info"] = "Manuel devamsızlık sistemi kaldırıldı. Devamsızlık kayıtları sadece randevu iptal durumunda otomatik oluşturulur.";
        return RedirectToAction("Index", new { tip });
    }

    /// <summary>
    /// ❌ Manuel devamsızlık güncelleme kaldırıldı - Sadece otomatik devamsızlık sistemi kullanılıyor
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Guncelle(DevamsizlikViewModel model)
    {
        TempData["Info"] = "Manuel devamsızlık sistemi kaldırıldı. Devamsızlık kayıtları sadece randevu iptal durumunda otomatik oluşturulur.";
        return RedirectToAction("Index", new { tip = model.Tip });
    }


    /// <summary>
    /// 🔍 Filtrelenmiş devamsızlık listesi (AJAX)
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetFiltered(DevamsizlikTipi tip, int page = 1, int pageSize = 25, 
        DateTime? baslangicTarihi = null, DateTime? bitisTarihi = null, 
        DevamsizlikTuru? devamsizlikTuru = null, bool? mazeretliMi = null, string? searchTerm = null)
    {
        try
        {
            var result = await _devamsizlikService.GetPagedAsync(
                tip.ToString().ToLower(), page, pageSize, baslangicTarihi, bitisTarihi, devamsizlikTuru, mazeretliMi, searchTerm);

            return Json(new
            {
                success = true,
                data = result.Items,
                currentPage = result.CurrentPage,
                pageSize = result.PageSize,
                totalCount = result.TotalCount,
                totalPages = result.TotalPages,
                hasPreviousPage = result.HasPreviousPage,
                hasNextPage = result.HasNextPage,
                pageInfo = result.PageInfo
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Filtrelenmiş devamsızlık listesi getirilirken hata oluştu");
            return Json(new { success = false, message = "Veri getirilirken bir hata oluştu." });
        }
    }

    /// <summary>
    /// 🔍 Duplicate kontrolü (AJAX)
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> CheckDuplicate(DevamsizlikTipi tip, int entityId, DateTime tarih, int? excludeId = null)
    {
        try
        {
            var isDuplicate = await _devamsizlikService.IsDuplicateAsync(tip.ToString().ToLower(), entityId, tarih, excludeId);
            return Json(new { isDuplicate });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Duplicate kontrolü yapılırken hata oluştu");
            return Json(new { isDuplicate = false });
        }
    }

}
