using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using RehabilitasyonRandevuSistemi.Data;
using RehabilitasyonRandevuSistemi.Models.ViewModels;
using RehabilitasyonRandevuSistemi.Services;
using System.Security.Claims;

namespace RehabilitasyonRandevuSistemi.Controllers;

/// <summary>
/// 👨‍👩‍👧‍👦 Aile toplantıları yönetimi controller'ı
/// </summary>
[Authorize(Roles = "Admin,Yetkili,Terapist")]
public class AileToplantisiController : Controller
{
    private readonly IAileToplantisiService _aileToplantisiService;
    private readonly ApplicationDbContext _context;
    private readonly ILogger<AileToplantisiController> _logger;

    public AileToplantisiController(
        IAileToplantisiService aileToplantisiService,
        ApplicationDbContext context,
        ILogger<AileToplantisiController> logger)
    {
        _aileToplantisiService = aileToplantisiService;
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// 📋 Aile toplantıları listesi
    /// </summary>
    public async Task<IActionResult> Index()
    {
        try
        {
            var toplantilar = await _aileToplantisiService.GetAllAsync();
            var istatistikler = await _aileToplantisiService.GetToplantiIstatistikleriAsync();

            ViewData["ToplamToplanti"] = istatistikler.GetValueOrDefault("ToplamToplanti", 0);
            ViewData["BuAyToplanti"] = istatistikler.GetValueOrDefault("BuAyToplanti", 0);
            ViewData["BuHaftaToplanti"] = istatistikler.GetValueOrDefault("BuHaftaToplanti", 0);

            return View(toplantilar);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Aile toplantıları listesi yüklenirken hata oluştu");
            TempData["Error"] = "Aile toplantıları listesi yüklenirken bir hata oluştu.";
            return View(new List<Models.AileToplantisi>());
        }
    }

    /// <summary>
    /// 👁️ Aile toplantısı detayı
    /// </summary>
    public async Task<IActionResult> Detay(int id)
    {
        try
        {
            var toplanti = await _aileToplantisiService.GetByIdAsync(id);
            if (toplanti == null)
            {
                TempData["Error"] = "Aile toplantısı bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            return View(toplanti);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Aile toplantısı detayı yüklenirken hata oluştu: {Id}", id);
            TempData["Error"] = "Aile toplantısı detayı yüklenirken bir hata oluştu.";
            return RedirectToAction(nameof(Index));
        }
    }

    /// <summary>
    /// ➕ Yeni aile toplantısı ekleme formu
    /// </summary>
    public async Task<IActionResult> Ekle(int? danisanId = null)
    {
        try
        {
            var model = new AileToplantisiViewModel
            {
                ToplantiTarihi = DateTime.Today
            };

            if (danisanId.HasValue)
            {
                model.DanisanId = danisanId.Value;
                var danisan = await _context.Danisanlar
                    .FirstOrDefaultAsync(d => d.Id == danisanId.Value);
                if (danisan != null)
                {
                    model.DanisanAdi = danisan.AdSoyad;
                }
            }

            await PopulateDropdownsAsync(model);
            return View(model);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Aile toplantısı ekleme formu yüklenirken hata oluştu");
            TempData["Error"] = "Form yüklenirken bir hata oluştu.";
            return RedirectToAction(nameof(Index));
        }
    }

    /// <summary>
    /// 💾 Yeni aile toplantısı kaydetme
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Ekle(AileToplantisiViewModel model)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropdownsAsync(model);
                return View(model);
            }

            var kullaniciId = GetCurrentUserId();
            var toplanti = await _aileToplantisiService.CreateAsync(model, kullaniciId);

            TempData["Success"] = "Aile toplantısı başarıyla eklendi.";
            return RedirectToAction(nameof(Detay), new { id = toplanti.Id });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Aile toplantısı eklenirken hata oluştu");
            TempData["Error"] = "Aile toplantısı eklenirken bir hata oluştu.";
            await PopulateDropdownsAsync(model);
            return View(model);
        }
    }

    /// <summary>
    /// ✏️ Aile toplantısı düzenleme formu
    /// </summary>
    public async Task<IActionResult> Duzenle(int id)
    {
        try
        {
            var toplanti = await _aileToplantisiService.GetByIdAsync(id);
            if (toplanti == null)
            {
                TempData["Error"] = "Aile toplantısı bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            var model = new AileToplantisiViewModel
            {
                Id = toplanti.Id,
                DanisanId = toplanti.DanisanId,
                ToplantiTarihi = toplanti.ToplantiTarihi,
                ToplantiKonusu = toplanti.ToplantiKonusu,
                Katilimcilar = toplanti.Katilimcilar,
                KonusulanKonular = toplanti.KonusulanKonular,
                AlinanKararlar = toplanti.AlinanKararlar,
                SonrakiAdimlar = toplanti.SonrakiAdimlar,
                Notlar = toplanti.Notlar,
                ToplantiSuresi = toplanti.ToplantiSuresi,
                ToplantiYeri = toplanti.ToplantiYeri,
                DanisanAdi = toplanti.DanisanAdi
            };

            await PopulateDropdownsAsync(model);
            return View(model);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Aile toplantısı düzenleme formu yüklenirken hata oluştu: {Id}", id);
            TempData["Error"] = "Form yüklenirken bir hata oluştu.";
            return RedirectToAction(nameof(Index));
        }
    }

    /// <summary>
    /// 💾 Aile toplantısı güncelleme
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Duzenle(int id, AileToplantisiViewModel model)
    {
        try
        {
            if (id != model.Id)
            {
                TempData["Error"] = "Geçersiz işlem.";
                return RedirectToAction(nameof(Index));
            }

            if (!ModelState.IsValid)
            {
                await PopulateDropdownsAsync(model);
                return View(model);
            }

            var kullaniciId = GetCurrentUserId();
            await _aileToplantisiService.UpdateAsync(id, model, kullaniciId);

            TempData["Success"] = "Aile toplantısı başarıyla güncellendi.";
            return RedirectToAction(nameof(Detay), new { id });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Aile toplantısı güncellenirken hata oluştu: {Id}", id);
            TempData["Error"] = "Aile toplantısı güncellenirken bir hata oluştu.";
            await PopulateDropdownsAsync(model);
            return View(model);
        }
    }

    /// <summary>
    /// 🗑️ Aile toplantısı silme
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Sil(int id)
    {
        try
        {
            var kullaniciId = GetCurrentUserId();
            var result = await _aileToplantisiService.DeleteAsync(id, kullaniciId);

            if (result)
            {
                TempData["Success"] = "Aile toplantısı başarıyla silindi.";
            }
            else
            {
                TempData["Error"] = "Aile toplantısı silinirken bir hata oluştu.";
            }

            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Aile toplantısı silinirken hata oluştu: {Id}", id);
            TempData["Error"] = "Aile toplantısı silinirken bir hata oluştu.";
            return RedirectToAction(nameof(Index));
        }
    }

    /// <summary>
    /// 🔍 Aile toplantısı arama
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Ara(string? searchTerm)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return RedirectToAction(nameof(Index));
            }

            var toplantilar = await _aileToplantisiService.SearchAsync(searchTerm);
            ViewData["SearchTerm"] = searchTerm;
            ViewData["SearchResults"] = toplantilar.Count;

            return View("Index", toplantilar);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Aile toplantısı arama yapılırken hata oluştu: {SearchTerm}", searchTerm);
            TempData["Error"] = "Arama yapılırken bir hata oluştu.";
            return RedirectToAction(nameof(Index));
        }
    }

    /// <summary>
    /// 📄 Aile toplantısı çıktısı
    /// </summary>
    public async Task<IActionResult> Cikti(int id)
    {
        try
        {
            var toplanti = await _aileToplantisiService.GetByIdAsync(id);
            if (toplanti == null)
            {
                TempData["Error"] = "Aile toplantısı bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            return View("Cikti", toplanti);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Aile toplantısı çıktısı oluşturulurken hata oluştu: {Id}", id);
            TempData["Error"] = "Çıktı oluşturulurken bir hata oluştu.";
            return RedirectToAction(nameof(Index));
        }
    }

    /// <summary>
    /// 📊 Danışan aile toplantıları
    /// </summary>
    public async Task<IActionResult> DanisanToplantilari(int danisanId)
    {
        try
        {
            var toplantilar = await _aileToplantisiService.GetByDanisanIdAsync(danisanId);
            var danisan = await _context.Danisanlar
                .FirstOrDefaultAsync(d => d.Id == danisanId);

            ViewData["DanisanAdi"] = danisan?.AdSoyad ?? "Bilinmeyen Danışan";
            ViewData["DanisanId"] = danisanId;

            return View(toplantilar);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Danışan aile toplantıları yüklenirken hata oluştu: {DanisanId}", danisanId);
            TempData["Error"] = "Danışan aile toplantıları yüklenirken bir hata oluştu.";
            return RedirectToAction(nameof(Index));
        }
    }

    /// <summary>
    /// 📋 Dropdown listelerini doldur
    /// </summary>
    private async Task PopulateDropdownsAsync(AileToplantisiViewModel model)
    {
        try
        {
            model.Danisanlar = await _context.Danisanlar
                .Where(d => d.AktifMi)
                .Select(d => new SelectListItem
                {
                    Value = d.Id.ToString(),
                    Text = d.AdSoyad
                })
                .OrderBy(x => x.Text)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Dropdown listeleri doldurulurken hata oluştu");
        }
    }

    /// <summary>
    /// 📊 Danışan devamsızlık verilerini getirir (AJAX)
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetDanisanDevamsizlikData(int danisanId)
    {
        try
        {
            var devamsizlikData = await _aileToplantisiService.GetDanisanDevamsizlikIstatistikleriAsync(danisanId);
            return Json(new { success = true, data = devamsizlikData });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Danışan devamsızlık verileri alınırken hata oluştu");
            return Json(new { success = false, message = "Veri alınırken bir hata oluştu." });
        }
    }

    /// <summary>
    /// 💰 Danışan finansal verilerini getirir (AJAX)
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetDanisanFinansalData(int danisanId)
    {
        try
        {
            var finansalData = await _aileToplantisiService.GetDanisanFinansalOzetiAsync(danisanId);
            return Json(new { success = true, data = finansalData });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Danışan finansal verileri alınırken hata oluştu");
            return Json(new { success = false, message = "Veri alınırken bir hata oluştu." });
        }
    }

    /// <summary>
    /// 💳 Danışan ödeme geçmişini getirir (AJAX)
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetDanisanOdemeGecmisi(int danisanId)
    {
        try
        {
            var odemeGecmisi = await _aileToplantisiService.GetDanisanSonOdemeleriAsync(danisanId);
            return Json(new { success = true, data = odemeGecmisi });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Danışan ödeme geçmişi alınırken hata oluştu");
            return Json(new { success = false, message = "Veri alınırken bir hata oluştu." });
        }
    }

    /// <summary>
    /// 👤 Mevcut kullanıcı ID'sini al
    /// </summary>
    private int? GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return int.TryParse(userIdClaim, out var userId) ? userId : null;
    }
}
