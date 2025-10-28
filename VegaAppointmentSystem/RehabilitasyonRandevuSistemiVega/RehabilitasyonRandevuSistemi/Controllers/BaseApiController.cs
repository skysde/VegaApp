using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RehabilitasyonRandevuSistemi.Data;
using RehabilitasyonRandevuSistemi.Models;
using RehabilitasyonRandevuSistemi.Services;
using System.Security.Claims;

namespace RehabilitasyonRandevuSistemi.Controllers;

/// <summary>
/// 🔧 Tüm API Controller'lar için ortak base class
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public abstract class BaseApiController : BaseController
{
    protected readonly ApplicationDbContext _context;
    protected readonly ICacheService _cacheService;
    protected readonly ILogger _logger;

    protected BaseApiController(
        ApplicationDbContext context,
        ICacheService cacheService,
        ILogger logger) : base(logger)
    {
        _context = context;
        _cacheService = cacheService;
        _logger = logger;
    }

    /// <summary>
    /// ✅ Başarılı API yanıtı
    /// </summary>
    protected IActionResult SuccessResponse(object? data = null, string message = "İşlem başarılı")
    {
        return Json(new { success = true, message, data });
    }

    /// <summary>
    /// ❌ Hatalı API yanıtı
    /// </summary>
    protected new IActionResult ErrorResponse(string message = "Bir hata oluştu", object? data = null)
    {
        return Json(new { success = false, message, data });
    }

    /// <summary>
    /// 🔍 Mevcut kullanıcı ID'sini getir
    /// </summary>
    protected new int? GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        return userIdClaim != null && int.TryParse(userIdClaim.Value, out int userId) ? userId : null;
    }

    /// <summary>
    /// 👤 Mevcut kullanıcı bilgilerini getir
    /// </summary>
    protected async Task<Kullanici?> GetCurrentUserAsync()
    {
        var userId = GetCurrentUserId();
        return userId > 0 ? await _context.Kullanicilar.FindAsync(userId) : null;
    }

    /// <summary>
    /// 🛡️ Yetki kontrolü
    /// </summary>
    protected bool HasPermission(string policy)
    {
        return User.HasClaim(c => c.Type == "Permission" && c.Value == policy);
    }

    /// <summary>
    /// 📝 Loglama
    /// </summary>
    protected void LogInfo(string message, params object[] args)
    {
        _logger.LogInformation(message, args);
    }

    protected void LogWarning(string message, params object[] args)
    {
        _logger.LogWarning(message, args);
    }

    protected void LogError(Exception ex, string message, params object[] args)
    {
        _logger.LogError(ex, message, args);
    }

    /// <summary>
    /// 🔄 Cache işlemleri
    /// </summary>
    protected new async Task<T?> GetFromCacheAsync<T>(string key) where T : class
    {
        return await _cacheService.GetAsync<T>(key);
    }

    protected new async Task SetCacheAsync<T>(string key, T value, TimeSpan? expiration = null) where T : class
    {
        await _cacheService.SetAsync(key, value, expiration);
    }

    protected async Task InvalidateCacheAsync(string pattern)
    {
        await _cacheService.RemoveByPatternAsync(pattern);
    }

    /// <summary>
    /// 📊 Sayfalama yardımcısı
    /// </summary>
    protected async Task<(List<T> Items, int TotalCount, int PageCount)> GetPaginatedDataAsync<T>(
        IQueryable<T> query, int page, int pageSize) where T : class
    {
        var totalCount = await query.CountAsync();
        var pageCount = (int)Math.Ceiling((double)totalCount / pageSize);
        
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, totalCount, pageCount);
    }

    /// <summary>
    /// 🔍 Arama yardımcısı
    /// </summary>
    protected IQueryable<T> ApplySearch<T>(IQueryable<T> query, string? searchTerm, 
        Func<IQueryable<T>, string, IQueryable<T>> searchFunction)
    {
        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            return searchFunction(query, searchTerm);
        }
        return query;
    }

    /// <summary>
    /// 📅 Tarih aralığı filtresi
    /// </summary>
    protected IQueryable<T> ApplyDateRangeFilter<T>(IQueryable<T> query, 
        DateTime? startDate, DateTime? endDate,
        Func<IQueryable<T>, DateTime, DateTime, IQueryable<T>> dateFilterFunction)
    {
        if (startDate.HasValue && endDate.HasValue)
        {
            return dateFilterFunction(query, startDate.Value, endDate.Value);
        }
        return query;
    }

    /// <summary>
    /// 🎯 Validation yardımcısı
    /// </summary>
    protected bool IsValidId(int id) => id > 0;
    
    protected bool IsValidEmail(string? email) => 
        !string.IsNullOrWhiteSpace(email) && email.Contains('@');
    
    protected bool IsValidPhone(string? phone) => 
        !string.IsNullOrWhiteSpace(phone) && phone.Length >= 10;
} 