using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using RehabilitasyonRandevuSistemi.Data;
using RehabilitasyonRandevuSistemi.Services;
using RehabilitasyonRandevuSistemi.Models;
using System.Security.Claims;

namespace RehabilitasyonRandevuSistemi.Controllers;

/// <summary>
/// 🔧 Versioned API Controller'lar için base class - Senior Developer Standard
/// </summary>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize]
public abstract class BaseVersionedApiController : BaseController
{
    protected readonly ApplicationDbContext _context;
    protected readonly ICacheService _cacheService;
    protected readonly ILogger _logger;

    protected BaseVersionedApiController(
        ApplicationDbContext context,
        ICacheService cacheService,
        ILogger logger) : base(logger)
    {
        _context = context;
        _cacheService = cacheService;
        _logger = logger;
    }

    /// <summary>
    /// ✅ Başarılı API yanıtı - Versioned
    /// </summary>
    protected IActionResult SuccessResponse(object? data = null, string message = "İşlem başarılı")
    {
        return Json(new { 
            success = true, 
            message, 
            data,
            version = GetApiVersion(),
            timestamp = DateTime.UtcNow
        });
    }

    /// <summary>
    /// ❌ Hatalı API yanıtı - Versioned
    /// </summary>
    protected IActionResult ErrorResponse(string message = "Bir hata oluştu", object? data = null, int statusCode = 400)
    {
        Response.StatusCode = statusCode;
        return Json(new { 
            success = false, 
            message, 
            data,
            version = GetApiVersion(),
            timestamp = DateTime.UtcNow,
            errorCode = statusCode
        });
    }

    /// <summary>
    /// 📊 Sayfalama yanıtı - Versioned
    /// </summary>
    protected IActionResult PagedResponse<T>(IEnumerable<T> data, int page, int pageSize, int totalCount)
    {
        return Json(new
        {
            success = true,
            data,
            pagination = new
            {
                page,
                pageSize,
                totalCount,
                totalPages = (int)Math.Ceiling((double)totalCount / pageSize),
                hasNext = page * pageSize < totalCount,
                hasPrevious = page > 1
            },
            version = GetApiVersion(),
            timestamp = DateTime.UtcNow
        });
    }

    /// <summary>
    /// 🔍 Mevcut API versiyonunu getir
    /// </summary>
    protected string GetApiVersion()
    {
        var version = HttpContext.GetRequestedApiVersion();
        return version?.ToString() ?? "1.0";
    }

    /// <summary>
    /// 🔍 Mevcut kullanıcı ID'sini getir - Versioned
    /// </summary>
    protected new int GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        return userIdClaim != null && int.TryParse(userIdClaim.Value, out int userId) ? userId : 0;
    }

    /// <summary>
    /// 👤 Mevcut kullanıcı bilgilerini getir - Versioned
    /// </summary>
    protected async Task<Kullanici?> GetCurrentUserAsync()
    {
        var userId = GetCurrentUserId();
        if (userId == 0) return null;

        return await _context.Kullanicilar.FindAsync(userId);
    }

    /// <summary>
    /// 🛡️ Yetki kontrolü - Versioned
    /// </summary>
    protected bool HasPermission(string permission)
    {
        return User.IsInRole(permission);
    }

    /// <summary>
    /// 🛡️ Terapist yetkisi kontrolü - Versioned
    /// </summary>
    protected new bool IsTerapist()
    {
        return User.IsInRole("Terapist") || User.IsInRole("Yetkili") || User.IsInRole("Admin");
    }

    /// <summary>
    /// 🛡️ Admin yetkisi kontrolü - Versioned
    /// </summary>
    protected new bool IsAdmin()
    {
        return User.IsInRole("Admin");
    }
}
