using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RehabilitasyonRandevuSistemi.Models.ViewModels;
using RehabilitasyonRandevuSistemi.Services;

namespace RehabilitasyonRandevuSistemi.Controllers;

/// <summary>
/// 📊 Gider Paneli Controller - Proje mimarisine uygun
/// </summary>
[Authorize(Roles = "Admin,Yetkili")]
public class GiderPaneliController : BaseController
{
    private readonly IGiderPaneliService _giderPaneliService;

    public GiderPaneliController(
        IGiderPaneliService giderPaneliService,
        ILogger<GiderPaneliController> logger)
        : base(logger)
    {
        _giderPaneliService = giderPaneliService;
    }

    /// <summary>
    /// 🏠 Ana Dashboard
    /// </summary>
    public async Task<IActionResult> Index()
    {
        try
        {
            var dashboardData = await _giderPaneliService.GetDashboardDataAsync();
            return View(dashboardData);
        }
        catch (Exception ex)
        {
            LogError(ex, "Gider Paneli Index hatası");
            SetErrorMessage("Dashboard verileri yüklenirken bir hata oluştu.");
            return View(new GiderPaneliDashboardViewModel());
        }
    }

    /// <summary>
    /// 📈 Trend verileri (AJAX)
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetTrendData(int gunSayisi = 30)
    {
        try
        {
            var trendData = await _giderPaneliService.GetTrendDataAsync(gunSayisi);
            return Json(new { success = true, data = trendData });
        }
        catch (Exception ex)
        {
            LogError(ex, "GetTrendData hatası");
            return Json(new { success = false, message = "Trend verileri alınamadı." });
        }
    }

    /// <summary>
    /// 📊 Kategori verileri (AJAX)
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetKategoriData(DateTime? baslangic, DateTime? bitis)
    {
        try
        {
            var kategoriData = await _giderPaneliService.GetKategoriDataAsync(baslangic, bitis);
            return Json(new { success = true, data = kategoriData });
        }
        catch (Exception ex)
        {
            LogError(ex, "GetKategoriData hatası");
            return Json(new { success = false, message = "Kategori verileri alınamadı." });
        }
    }

    /// <summary>
    /// 📋 Son işlemler (AJAX)
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetSonIslemler(int adet = 10)
    {
        try
        {
            var sonIslemler = await _giderPaneliService.GetSonIslemlerAsync(adet);
            return Json(new { success = true, data = sonIslemler });
        }
        catch (Exception ex)
        {
            LogError(ex, "GetSonIslemler hatası");
            return Json(new { success = false, message = "Son işlemler alınamadı." });
        }
    }

    /// <summary>
    /// 📊 Karşılaştırma verileri (AJAX)
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetKarsilastirmaData()
    {
        try
        {
            var karsilastirmaData = await _giderPaneliService.GetKarsilastirmaDataAsync();
            return Json(new { success = true, data = karsilastirmaData });
        }
        catch (Exception ex)
        {
            LogError(ex, "GetKarsilastirmaData hatası");
            return Json(new { success = false, message = "Karşılaştırma verileri alınamadı." });
        }
    }


    /// <summary>
    /// 🔄 Dashboard verilerini yenile (AJAX)
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> RefreshDashboard()
    {
        try
        {
            var dashboardData = await _giderPaneliService.GetDashboardDataAsync();
            return Json(new { success = true, data = dashboardData });
        }
        catch (Exception ex)
        {
            LogError(ex, "RefreshDashboard hatası");
            return Json(new { success = false, message = "Dashboard verileri yenilenemedi." });
        }
    }
}
