using Microsoft.AspNetCore.Mvc;
using RehabilitasyonRandevuSistemi.Models;

namespace RehabilitasyonRandevuSistemi.Controllers;

/// <summary>
/// ⚠️ Hata yönetimi controller'ı
/// </summary>
public class ErrorController : Controller
{
    private readonly ILogger<ErrorController> _logger;

    public ErrorController(ILogger<ErrorController> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// 🚫 Genel hata sayfası
    /// </summary>
    [Route("Error")]
    public IActionResult Error()
    {
        _logger.LogError("Genel hata sayfası görüntülendi");
        
        var errorViewModel = new ErrorViewModel
        {
            RequestId = HttpContext.TraceIdentifier
        };
        
        return View(errorViewModel);
    }

    /// <summary>
    /// 📄 HTTP durum kodu sayfası
    /// </summary>
    [Route("Error/StatusCode/{code}")]
    public new IActionResult StatusCode(int code)
    {
        _logger.LogWarning("HTTP {StatusCode} hatası oluştu", code);

        var errorMessage = code switch
        {
            400 => "Geçersiz istek",
            401 => "Yetkisiz erişim",
            403 => "Erişim reddedildi",
            404 => "Sayfa bulunamadı",
            500 => "Sunucu hatası",
            502 => "Geçici sunucu hatası",
            503 => "Hizmet kullanılamıyor",
            _ => "Bilinmeyen hata"
        };

        ViewBag.StatusCode = code;
        ViewBag.ErrorMessage = errorMessage;

        return View("Error");
    }

    /// <summary>
    /// 🚫 Erişim reddedildi sayfası
    /// </summary>
    [Route("Error/AccessDenied")]
    public IActionResult AccessDenied()
    {
        _logger.LogWarning("Erişim reddedildi: {User}", User.Identity?.Name);
        return View();
    }

    /// <summary>
    /// 🔒 Yetkilendirme hatası
    /// </summary>
    [Route("Error/Unauthorized")]
    public new IActionResult Unauthorized()
    {
        _logger.LogWarning("Yetkilendirme hatası: {User}", User.Identity?.Name);
        return View();
    }
} 