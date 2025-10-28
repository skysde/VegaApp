using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RehabilitasyonRandevuSistemi.Models.Cache;
using RehabilitasyonRandevuSistemi.Services;

namespace RehabilitasyonRandevuSistemi.Controllers;

/// <summary>
/// 🔧 Admin işlemleri - Cache yönetimi
/// </summary>
[Authorize(Roles = "Admin")]
public class AdminController : BaseController
{
    private readonly ICacheService _cacheService;
    private readonly ILogger<AdminController> _logger;

    public AdminController(ICacheService cacheService, ILogger<AdminController> logger) : base(logger)
    {
        _cacheService = cacheService;
        _logger = logger;
    }

    /// <summary>
    /// 📊 Cache istatistikleri
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> CacheStatistics()
    {
        try
        {
            var stats = await _cacheService.GetStatisticsAsync();
            return Json(stats);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Cache istatistikleri alınırken hata oluştu");
            return Json(new { error = "Cache istatistikleri alınamadı" });
        }
    }

    /// <summary>
    /// 🗑️ Cache temizle
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> ClearCache()
    {
        try
        {
            await _cacheService.ClearAsync();
            _logger.LogInformation("Cache temizlendi - Kullanıcı: {UserId}", GetCurrentUserId());
            return Json(new { success = true, message = "Cache başarıyla temizlendi" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Cache temizlenirken hata oluştu");
            return Json(new { success = false, error = "Cache temizlenemedi" });
        }
    }

    /// <summary>
    /// 🗑️ Pattern ile cache temizle
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> ClearCacheByPattern([FromBody] ClearCacheRequest request)
    {
        try
        {
            if (string.IsNullOrEmpty(request.Pattern))
            {
                return Json(new { success = false, error = "Pattern boş olamaz" });
            }

            await _cacheService.RemoveByPatternAsync(request.Pattern);
            _logger.LogInformation("Cache pattern temizlendi: {Pattern} - Kullanıcı: {UserId}", 
                request.Pattern, GetCurrentUserId());
            
            return Json(new { success = true, message = $"Pattern '{request.Pattern}' temizlendi" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Cache pattern temizlenirken hata oluştu: {Pattern}", request.Pattern);
            return Json(new { success = false, error = "Cache pattern temizlenemedi" });
        }
    }

    /// <summary>
    /// 🔍 Cache key kontrolü
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> CheckCacheKey(string key)
    {
        try
        {
            if (string.IsNullOrEmpty(key))
            {
                return Json(new { success = false, error = "Key boş olamaz" });
            }

            var exists = await _cacheService.ExistsAsync(key);
            return Json(new { success = true, exists = exists, key = key });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Cache key kontrolü sırasında hata oluştu: {Key}", key);
            return Json(new { success = false, error = "Cache key kontrol edilemedi" });
        }
    }

    /// <summary>
    /// 🗑️ Belirli cache key'ini sil
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> RemoveCacheKey([FromBody] RemoveCacheKeyRequest request)
    {
        try
        {
            if (string.IsNullOrEmpty(request.Key))
            {
                return Json(new { success = false, error = "Key boş olamaz" });
            }

            await _cacheService.RemoveAsync(request.Key);
            _logger.LogInformation("Cache key silindi: {Key} - Kullanıcı: {UserId}", 
                request.Key, GetCurrentUserId());
            
            return Json(new { success = true, message = $"Key '{request.Key}' silindi" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Cache key silinirken hata oluştu: {Key}", request.Key);
            return Json(new { success = false, error = "Cache key silinemedi" });
        }
    }
}

/// <summary>
/// Cache temizleme isteği
/// </summary>
public class ClearCacheRequest
{
    public string Pattern { get; set; } = string.Empty;
}

/// <summary>
/// Cache key silme isteği
/// </summary>
public class RemoveCacheKeyRequest
{
    public string Key { get; set; } = string.Empty;
}
