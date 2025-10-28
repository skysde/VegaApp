using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RehabilitasyonRandevuSistemi.Data;
using RehabilitasyonRandevuSistemi.Models;
using RehabilitasyonRandevuSistemi.Models.ViewModels;
using RehabilitasyonRandevuSistemi.Services;

namespace RehabilitasyonRandevuSistemi.Controllers;

/// <summary>
/// 💰 Cari hesap yönetimi controller'ı
/// </summary>
[Authorize(Roles = "Admin,Yetkili")] // Sadece Admin ve Yetkili erişebilir
public class CariController : BaseController
{
    private readonly ApplicationDbContext _context;
    private readonly IBakiyeService _bakiyeService;

    public CariController(ApplicationDbContext context, IBakiyeService bakiyeService, ILogger<CariController> logger)
        : base(logger)
    {
        _context = context;
        _bakiyeService = bakiyeService;
    }

    /// <summary>
    /// 📋 Tüm danışanların finansal özetini listeler - Redirect to FinansalPanel
    /// </summary>
    public IActionResult Index()
    {
        // Redirect to new FinansalPanel with cari tab
        return RedirectToAction("Index", "FinansalPanel", new { tab = "cari" });
    }

    /// <summary>
    /// 🔍 Belirli bir danışanın detaylı cari hareketlerini listeler.
    /// </summary>
    public async Task<IActionResult> Detay(int id, DateTime? baslangic = null, DateTime? bitis = null)
    {
        try
        {
            var model = await _bakiyeService.GetDanisanCariDetayAsync(id, baslangic, bitis);
            
            if (model.DanisanId == 0)
            {
                return NotFound();
            }

            return View(model);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Cari detay alınırken hata oluştu: {DanisanId}", id);
            AddErrorMessage("Cari detay yüklenirken bir hata oluştu.");
            return RedirectToAction(nameof(Index));
        }
    }

    /// <summary>
    /// 💰 Finansal özet API endpoint'i
    /// </summary>
    [HttpGet]
    [Route("Cari/api/finansal-ozet")]
    public async Task<IActionResult> GetFinansalOzet()
    {
        try
        {
            var danisanlar = await _bakiyeService.GetAllDanisanBakiyeAsync();
            
            var toplamBorc = danisanlar.Sum(d => d.ToplamBorc);
            var toplamOdeme = danisanlar.Sum(d => d.ToplamOdeme);
            var toplamBakiye = danisanlar.Sum(d => d.Bakiye);
            
            var bugun = DateTime.Today;
            var buAyBaslangici = new DateTime(bugun.Year, bugun.Month, 1);
            var buAyBitisi = buAyBaslangici.AddMonths(1).AddDays(-1);
            
            // Bu ayki borç hesaplama
            var buAyBorc = await _context.Randevular
                .Where(r => !r.OdemeAlindi && r.AktifMi && r.Ucret.HasValue &&
                           r.Baslangic >= buAyBaslangici && r.Baslangic <= buAyBitisi)
                .SumAsync(r => r.Ucret!.Value);
            
            // Haftalık seans sayısı hesaplama
            var haftaBaslangici = bugun.AddDays(-(int)bugun.DayOfWeek);
            var haftaBitisi = haftaBaslangici.AddDays(6);
            var haftalikSeansSayisi = await _context.Randevular
                .Where(r => r.AktifMi && r.Baslangic >= haftaBaslangici && r.Baslangic <= haftaBitisi)
                .CountAsync();
            
            var tahsilatOrani = toplamBorc > 0 ? ((toplamOdeme / (toplamBorc + toplamOdeme)) * 100) : 0;
            
            var ozet = new
            {
                toplamBorc = toplamBorc,
                toplamOdeme = toplamOdeme,
                toplamBakiye = toplamBakiye,
                buAyBorc = buAyBorc,
                haftalikSeansSayisi = haftalikSeansSayisi,
                tahsilatOrani = Math.Round(tahsilatOrani, 1),
                danisanSayisi = danisanlar.Count,
                borcluDanisanSayisi = danisanlar.Count(d => d.ToplamBorc > 0)
            };
            
            return Json(new { success = true, data = ozet });
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Finansal özet alınırken hata oluştu");
            return Json(new { success = false, message = "Finansal özet alınırken hata oluştu." });
        }
    }
}
