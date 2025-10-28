using Microsoft.AspNetCore.Mvc;

namespace RehabilitasyonRandevuSistemi.Helpers;

/// <summary>
/// 📡 API response'ları için helper sınıfı
/// </summary>
public static class ApiResponseHelper
{
    /// <summary>
    /// ✅ Başarılı response
    /// </summary>
    public static JsonResult Success(object? data = null, string message = "İşlem başarılı")
    {
        return new JsonResult(new { success = true, data, message });
    }

    /// <summary>
    /// ❌ Hata response
    /// </summary>
    public static JsonResult Error(string message = "Bir hata oluştu")
    {
        return new JsonResult(new { success = false, message });
    }

    /// <summary>
    /// ⚠️ Uyarı response
    /// </summary>
    public static JsonResult Warning(string message, object? data = null)
    {
        return new JsonResult(new { success = false, message, data, isWarning = true });
    }

    /// <summary>
    /// 📋 Liste response
    /// </summary>
    public static JsonResult List<T>(List<T> items, int totalCount = 0)
    {
        return new JsonResult(new { success = true, data = items, totalCount });
    }

    /// <summary>
    /// 🔍 Arama sonucu response
    /// </summary>
    public static JsonResult SearchResult(object results)
    {
        return new JsonResult(new { success = true, data = results });
    }
} 