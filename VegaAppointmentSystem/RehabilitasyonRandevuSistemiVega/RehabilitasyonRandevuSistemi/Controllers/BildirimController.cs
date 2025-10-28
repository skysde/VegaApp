using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RehabilitasyonRandevuSistemi.Services;
using RehabilitasyonRandevuSistemi.Models;
using RehabilitasyonRandevuSistemi.Models.Enums;

namespace RehabilitasyonRandevuSistemi.Controllers;

/// <summary>
/// 🔔 Bildirim Controller - Real-time bildirim sistemi için
/// </summary>
[Authorize]
public class BildirimController : BaseController
{
    private readonly IBildirimService _bildirimService;
    private readonly ILogger<BildirimController> _logger;

    public BildirimController(
        IBildirimService bildirimService,
        ILogger<BildirimController> logger) : base(logger)
    {
        _bildirimService = bildirimService;
        _logger = logger;
    }

    /// <summary>
    /// Bildirimler ana sayfası
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        try
        {
            var kullaniciId = GetCurrentUserId();
            if (!kullaniciId.HasValue)
            {
                return RedirectToAction("Login", "Account");
            }

            var bildirimler = await _bildirimService.GetKullaniciBildirimleriAsync(kullaniciId.Value);
            var istatistikler = await _bildirimService.GetIstatistiklerAsync(kullaniciId.Value);
            var ayarlar = await _bildirimService.GetBildirimAyarlariAsync(kullaniciId.Value);

            var model = new BildirimIndexViewModel
            {
                Bildirimler = bildirimler,
                Istatistikler = istatistikler,
                Ayarlar = ayarlar
            };

            return View(model);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Bildirimler sayfası yüklenirken hata oluştu");
            return View("Error");
        }
    }

    /// <summary>
    /// Okunmamış bildirimleri getir (AJAX)
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetOkunmamislar()
    {
        try
        {
            var kullaniciId = GetCurrentUserId();
            if (!kullaniciId.HasValue)
            {
                return Json(new { success = false, message = "Kullanıcı bulunamadı" });
            }

            var bildirimler = await _bildirimService.GetOkunmamislarAsync(kullaniciId.Value);
            return Json(new { success = true, data = bildirimler });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Okunmamış bildirimler getirilirken hata oluştu");
            return Json(new { success = false, message = "Bildirimler yüklenemedi" });
        }
    }

    /// <summary>
    /// Okunmamış bildirim sayısını getir (AJAX)
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetOkunmamisSayi()
    {
        try
        {
            var kullaniciId = GetCurrentUserId();
            if (!kullaniciId.HasValue)
            {
                return Json(new { success = false, count = 0 });
            }

            var sayi = await _bildirimService.GetOkunmamisSayiAsync(kullaniciId.Value);
            return Json(new { success = true, count = sayi });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Okunmamış bildirim sayısı getirilirken hata oluştu");
            return Json(new { success = false, count = 0 });
        }
    }

    /// <summary>
    /// Bildirimi okundu olarak işaretle (AJAX)
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> OkunduIsaretle(int id)
    {
        try
        {
            var kullaniciId = GetCurrentUserId();
            if (!kullaniciId.HasValue)
            {
                return Json(new { success = false, message = "Kullanıcı bulunamadı" });
            }

            await _bildirimService.OkunduOlarakIsaretleAsync(id, kullaniciId.Value);
            return Json(new { success = true });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Bildirim okundu işaretlenirken hata oluştu. BildirimId: {BildirimId}", id);
            return Json(new { success = false, message = "İşlem başarısız" });
        }
    }

    /// <summary>
    /// Tüm bildirimleri okundu olarak işaretle (AJAX)
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> TumunuOkunduIsaretle()
    {
        try
        {
            var kullaniciId = GetCurrentUserId();
            if (!kullaniciId.HasValue)
            {
                return Json(new { success = false, message = "Kullanıcı bulunamadı" });
            }

            await _bildirimService.TumunuOkunduIsaretleAsync(kullaniciId.Value);
            return Json(new { success = true });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Tüm bildirimler okundu işaretlenirken hata oluştu");
            return Json(new { success = false, message = "İşlem başarısız" });
        }
    }

    /// <summary>
    /// Bildirimi sil (AJAX)
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Sil(int id)
    {
        try
        {
            var kullaniciId = GetCurrentUserId();
            if (!kullaniciId.HasValue)
            {
                return Json(new { success = false, message = "Kullanıcı bulunamadı" });
            }

            await _bildirimService.SilAsync(id, kullaniciId.Value);
            return Json(new { success = true });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Bildirim silinirken hata oluştu. BildirimId: {BildirimId}", id);
            return Json(new { success = false, message = "İşlem başarısız" });
        }
    }

    /// <summary>
    /// Bildirim ayarları sayfası
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Ayarlar()
    {
        try
        {
            var kullaniciId = GetCurrentUserId();
            if (!kullaniciId.HasValue)
            {
                return RedirectToAction("Login", "Account");
            }

            var ayarlar = await _bildirimService.GetBildirimAyarlariAsync(kullaniciId.Value);
            return View(ayarlar);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Bildirim ayarları sayfası yüklenirken hata oluştu");
            return View("Error");
        }
    }

    /// <summary>
    /// Bildirim ayarlarını güncelle (AJAX)
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> AyarGuncelle(string ayarTipi, bool aktif)
    {
        try
        {
            var kullaniciId = GetCurrentUserId();
            if (!kullaniciId.HasValue)
            {
                return Json(new { success = false, message = "Kullanıcı bulunamadı" });
            }

            await _bildirimService.BildirimAyariniGuncelleAsync(kullaniciId.Value, ayarTipi, aktif);
            return Json(new { success = true });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Bildirim ayarı güncellenirken hata oluştu. AyarTipi: {AyarTipi}", ayarTipi);
            return Json(new { success = false, message = "İşlem başarısız" });
        }
    }

    /// <summary>
    /// Bildirim istatistikleri (AJAX)
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Istatistikler()
    {
        try
        {
            var kullaniciId = GetCurrentUserId();
            if (!kullaniciId.HasValue)
            {
                return Json(new { success = false, message = "Kullanıcı bulunamadı" });
            }

            var istatistikler = await _bildirimService.GetIstatistiklerAsync(kullaniciId.Value);
            return Json(new { success = true, data = istatistikler });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Bildirim istatistikleri getirilirken hata oluştu");
            return Json(new { success = false, message = "İstatistikler yüklenemedi" });
        }
    }

    /// <summary>
    /// Son bildirimleri getir (AJAX)
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> SonBildirimler(int adet = 10)
    {
        try
        {
            var kullaniciId = GetCurrentUserId();
            if (!kullaniciId.HasValue)
            {
                return Json(new { success = false, message = "Kullanıcı bulunamadı" });
            }

            var bildirimler = await _bildirimService.GetSonBildirimlerAsync(kullaniciId.Value, adet);
            return Json(new { success = true, data = bildirimler });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Son bildirimler getirilirken hata oluştu");
            return Json(new { success = false, message = "Bildirimler yüklenemedi" });
        }
    }

    /// <summary>
    /// Bildirim detayı
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Detay(int id)
    {
        try
        {
            var kullaniciId = GetCurrentUserId();
            if (!kullaniciId.HasValue)
            {
                return RedirectToAction("Login", "Account");
            }

            var bildirimler = await _bildirimService.GetKullaniciBildirimleriAsync(kullaniciId.Value);
            var bildirim = bildirimler.FirstOrDefault(b => b.Id == id);

            if (bildirim == null)
            {
                return NotFound();
            }

            // Bildirimi okundu olarak işaretle
            if (!bildirim.OkunduMu)
            {
                await _bildirimService.OkunduOlarakIsaretleAsync(id, kullaniciId.Value);
            }

            return View(bildirim);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Bildirim detayı yüklenirken hata oluştu. BildirimId: {BildirimId}", id);
            return View("Error");
        }
    }

    /// <summary>
    /// Bildirimleri temizle (AJAX)
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Temizle()
    {
        try
        {
            var kullaniciId = GetCurrentUserId();
            if (!kullaniciId.HasValue)
            {
                return Json(new { success = false, message = "Kullanıcı bulunamadı" });
            }

            await _bildirimService.KullaniciBildirimleriniTemizleAsync(kullaniciId.Value);
            return Json(new { success = true });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Bildirimler temizlenirken hata oluştu");
            return Json(new { success = false, message = "İşlem başarısız" });
        }
    }
}

/// <summary>
/// 📊 Bildirim Index ViewModel
/// </summary>
public class BildirimIndexViewModel
{
    public List<Bildirim> Bildirimler { get; set; } = new();
    public BildirimIstatistikleri Istatistikler { get; set; } = new();
    public BildirimAyarlari Ayarlar { get; set; } = new();
}
