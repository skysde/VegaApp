using Microsoft.AspNetCore.Mvc;

namespace RehabilitasyonRandevuSistemi.Helpers;

/// <summary>
/// 🔧 Exception handling için ortak helper sınıfı
/// </summary>
public static class ExceptionHelper
{
    /// <summary>
    /// 🛡️ Try-catch wrapper ile async işlem yap
    /// </summary>
    public static async Task<T> ExecuteAsync<T>(Func<Task<T>> action, ILogger logger, string operationName, T defaultValue)
    {
        try
        {
            return await action();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "❌ {OperationName} hatası", operationName);
            return defaultValue;
        }
    }

    /// <summary>
    /// 🛡️ Try-catch wrapper ile async işlem yap (bool dönen)
    /// </summary>
    public static async Task<bool> ExecuteAsync(Func<Task<bool>> action, ILogger logger, string operationName)
    {
        try
        {
            return await action();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "❌ {OperationName} hatası", operationName);
            return false;
        }
    }

    /// <summary>
    /// 🛡️ Try-catch wrapper ile async işlem yap (void dönen)
    /// </summary>
    public static async Task ExecuteAsync(Func<Task> action, ILogger logger, string operationName)
    {
        try
        {
            await action();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "❌ {OperationName} hatası", operationName);
        }
    }

    /// <summary>
    /// 🛡️ Try-catch wrapper ile sync işlem yap
    /// </summary>
    public static T Execute<T>(Func<T> action, ILogger logger, string operationName, T defaultValue)
    {
        try
        {
            return action();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "❌ {OperationName} hatası", operationName);
            return defaultValue;
        }
    }

    /// <summary>
    /// 🛡️ Try-catch wrapper ile sync işlem yap (bool dönen)
    /// </summary>
    public static bool Execute(Func<bool> action, ILogger logger, string operationName)
    {
        try
        {
            return action();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "❌ {OperationName} hatası", operationName);
            return false;
        }
    }

    /// <summary>
    /// 🛡️ Try-catch wrapper ile sync işlem yap (void dönen)
    /// </summary>
    public static void Execute(Action action, ILogger logger, string operationName)
    {
        try
        {
            action();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "❌ {OperationName} hatası", operationName);
        }
    }

    /// <summary>
    /// 📊 API response için başarılı sonuç
    /// </summary>
    public static IActionResult SuccessResponse(object? data = null, string message = "İşlem başarılı")
    {
        return new JsonResult(new { success = true, message, data });
    }

    /// <summary>
    /// ❌ API response için hatalı sonuç
    /// </summary>
    public static IActionResult ErrorResponse(string message = "Bir hata oluştu", object? data = null)
    {
        return new JsonResult(new { success = false, message, data });
    }

    /// <summary>
    /// 🔄 API response için exception handling
    /// </summary>
    public static IActionResult HandleException(Exception ex, ILogger logger, string operationName, object? data = null)
    {
        logger.LogError(ex, "❌ {OperationName} hatası", operationName);
        return ErrorResponse($"{operationName} sırasında bir hata oluştu.", data);
    }
} 