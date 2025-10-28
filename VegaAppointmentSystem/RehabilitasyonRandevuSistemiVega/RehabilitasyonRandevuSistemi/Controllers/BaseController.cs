using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Security.Claims;
using RehabilitasyonRandevuSistemi.Services;
using RehabilitasyonRandevuSistemi.Models.ViewModels;
using System.ComponentModel.DataAnnotations;

namespace RehabilitasyonRandevuSistemi.Controllers;

/// <summary>
/// 🔐 Tüm controller'lar için ortak yetkilendirme ve helper methodları sağlar - Enterprise Level
/// </summary>
[Authorize]  // AUTHENTICATION AKTİF
public abstract class BaseController : Controller
{
    protected readonly ILogger Logger;
    protected readonly ICacheService? CacheService;
    protected readonly IUnitOfWork? UnitOfWork;
    protected readonly IHelperService? HelperService;

    protected BaseController(ILogger logger, ICacheService? cacheService = null, IUnitOfWork? unitOfWork = null, IHelperService? helperService = null)
    {
        Logger = logger;
        CacheService = cacheService;
        UnitOfWork = unitOfWork;
        HelperService = helperService;
    }

    /// <summary>
    /// 🆔 Oturum açmış kullanıcının ID'sini döner.
    /// </summary>
    protected int? GetCurrentUserId()
    {
        return HelperService?.GetCurrentUserId(User) ?? null;
    }

    /// <summary>
    /// 👤 Oturum açmış kullanıcının adını döner.
    /// </summary>
    protected string GetCurrentUserName()
    {
        return HelperService?.GetCurrentUserName(User) ?? "Bilinmeyen Kullanıcı";
    }

    /// <summary>
    /// 🎭 Oturum açmış kullanıcının rolünü döner.
    /// </summary>
    protected string GetCurrentUserRole()
    {
        return HelperService?.GetCurrentUserRole(User) ?? "Kullanici";
    }

    /// <summary>
    /// 👑 Kullanıcının admin yetkisi var mı?
    /// </summary>
    protected bool IsAdmin()
    {
        return HelperService?.IsAdmin(User) ?? false;
    }

    /// <summary>
    /// 👑 Kullanıcının yetkili seviyesi var mı? (Admin veya Yetkili)
    /// </summary>
    protected bool IsYetkili()
    {
        return HelperService?.IsYetkili(User) ?? false;
    }

    /// <summary>
    /// 🩺 Kullanıcının terapist yetkisi var mı? (Herhangi bir seviye)
    /// </summary>
    protected bool IsTerapist()
    {
        return User.IsInRole("Terapist") || IsYetkili();
    }


    /// <summary>
    /// 📊 Kullanıcının tüm verileri görme yetkisi var mı?
    /// </summary>
    protected bool CanViewAllData()
    {
        return IsYetkili(); // Admin ve Yetkili
    }

    /// <summary>
    /// ✏️ Kullanıcının tüm verileri düzenleme yetkisi var mı?
    /// </summary>
    protected bool CanEditAllData()
    {
        return IsYetkili(); // Admin ve Yetkili
    }


    /// <summary>
    /// 🚫 Yetkisiz işlem için hata mesajı döner.
    /// </summary>
    protected IActionResult UnauthorizedAction(string message = "Bu işlem için yetkiniz bulunmamaktadır.")
    {
        TempData["HataMesaji"] = $"🚫 {message}";
        return RedirectToAction("Index", "Home");
    }

    /// <summary>
    /// ✅ Başarı mesajı ayarlar
    /// </summary>
    protected void SetSuccessMessage(string message)
    {
        TempData["BasariMesaji"] = $"✅ {message}";
    }

    /// <summary>
    /// ❌ Hata mesajı ayarlar
    /// </summary>
    protected void SetErrorMessage(string message)
    {
        TempData["HataMesaji"] = $"❌ {message}";
    }

    /// <summary>
    /// ℹ️ Bilgi mesajı ayarlar
    /// </summary>
    protected void SetInfoMessage(string message)
    {
        TempData["BilgiMesaji"] = $"ℹ️ {message}";
    }

    /// <summary>
    /// ❌ Hata mesajı ekler
    /// </summary>
    protected void AddErrorMessage(string message)
    {
        if (TempData["HataMesaji"] == null)
            TempData["HataMesaji"] = $"❌ {message}";
        else
            TempData["HataMesaji"] += $"<br>❌ {message}";
    }

    /// <summary>
    /// 📝 Log error mesajı
    /// </summary>
    protected void LogError(Exception exception, string message)
    {
        Logger.LogError(exception, message);
    }

    /// <summary>
    /// 📝 Log error mesajı (sadece mesaj)
    /// </summary>
    protected void LogError(string message)
    {
        Logger.LogError(message);
    }

    /// <summary>
    /// 📝 Audit alanlarını ayarlar (oluşturma için)
    /// </summary>
    protected void SetAuditFieldsForCreate(dynamic entity)
    {
        var currentUserId = GetCurrentUserId();
        var currentTime = DateTime.Now;

        entity.OlusturmaTarihi = currentTime;
        entity.OlusturanKullaniciId = currentUserId;
    }

    /// <summary>
    /// 📝 Audit alanlarını ayarlar (güncelleme için)
    /// </summary>
    protected void SetAuditFieldsForUpdate(dynamic entity)
    {
        var currentUserId = GetCurrentUserId();
        var currentTime = DateTime.Now;

        entity.GuncellenmeTarihi = currentTime;
        entity.GuncelleyenKullaniciId = currentUserId;
    }

    /// <summary>
    /// 📝 Audit alanlarını ayarlar (hem oluşturma hem güncelleme için)
    /// </summary>
    protected void SetAuditFields(dynamic entity, bool isNew = false)
    {
        var currentUserId = GetCurrentUserId();
        var currentTime = DateTime.Now;

        if (isNew)
        {
            entity.OlusturmaTarihi = currentTime;
            entity.OlusturanKullaniciId = currentUserId;
        }

        entity.GuncellenmeTarihi = currentTime;
        entity.GuncelleyenKullaniciId = currentUserId;
    }

    /// <summary>
    /// 🔄 Ortak CRUD işlemleri için helper metodlar
    /// </summary>
    protected async Task<IActionResult> ExecuteCrudOperationAsync<T>(
        Func<Task<bool>> operation,
        string successMessage,
        string errorMessage,
        string redirectAction = "Index")
    {
        try
        {
            var result = await operation();
            if (result)
            {
                SetSuccessMessage(successMessage);
                return RedirectToAction(redirectAction);
            }
            
            SetErrorMessage(errorMessage);
            return RedirectToAction(redirectAction);
        }
        catch (Exception ex)
        {
            LogError(ex, errorMessage);
            SetErrorMessage(errorMessage);
            return RedirectToAction(redirectAction);
        }
    }

    /// <summary>
    /// 🔄 Ortak Add işlemi
    /// </summary>
    protected async Task<IActionResult> ExecuteAddAsync<T>(
        Func<Task<bool>> addOperation,
        string entityName)
    {
        return await ExecuteCrudOperationAsync<bool>(
            addOperation,
            $"✅ {entityName} başarıyla eklendi.",
            $"❌ {entityName} eklenirken bir hata oluştu."
        );
    }

    /// <summary>
    /// 🔄 Ortak Update işlemi
    /// </summary>
    protected async Task<IActionResult> ExecuteUpdateAsync<T>(
        Func<Task<bool>> updateOperation,
        string entityName)
    {
        return await ExecuteCrudOperationAsync<bool>(
            updateOperation,
            $"✅ {entityName} başarıyla güncellendi.",
            $"❌ {entityName} güncellenirken bir hata oluştu."
        );
    }

    /// <summary>
    /// 🔄 Ortak Delete işlemi
    /// </summary>
    protected async Task<IActionResult> ExecuteDeleteAsync<T>(
        Func<Task<bool>> deleteOperation,
        string entityName)
    {
        return await ExecuteCrudOperationAsync<bool>(
            deleteOperation,
            $"🗑️ {entityName} başarıyla silindi.",
            $"❌ {entityName} silinirken bir hata oluştu."
        );
    }

    #region 🎯 Enterprise-Level Helper Methods

    /// <summary>
    /// 📊 Pagination için ortak metod
    /// </summary>
    protected object CreatePagedViewModel<T>(List<T> items, int page, int pageSize, int totalCount, string? searchTerm = null)
    {
        return new
        {
            Items = items,
            CurrentPage = page,
            PageSize = pageSize,
            TotalCount = totalCount,
            TotalPages = (int)Math.Ceiling((double)totalCount / pageSize),
            SearchTerm = searchTerm,
            HasPreviousPage = page > 1,
            HasNextPage = page < (int)Math.Ceiling((double)totalCount / pageSize)
        };
    }

    /// <summary>
    /// 🔍 Search için ortak metod
    /// </summary>
    protected bool IsValidSearchTerm(string? searchTerm)
    {
        return !string.IsNullOrWhiteSpace(searchTerm) && searchTerm.Length >= 2;
    }

    /// <summary>
    /// 📅 Date range validation
    /// </summary>
    protected bool IsValidDateRange(DateTime? startDate, DateTime? endDate)
    {
        if (startDate.HasValue && endDate.HasValue)
        {
            return startDate.Value <= endDate.Value;
        }
        return true;
    }

    /// <summary>
    /// 🎯 Model validation helper
    /// </summary>
    protected bool ValidateModel<T>(T model) where T : class
    {
        if (HelperService == null)
        {
            // Fallback to direct validation
            if (model == null)
            {
                ModelState.AddModelError("", "Model boş olamaz.");
                return false;
            }

            var context = new ValidationContext(model);
            var results = new List<ValidationResult>();
            var isValidDirect = Validator.TryValidateObject(model, context, results, true);

            if (!isValidDirect)
            {
                foreach (var result in results)
                {
                    foreach (var memberName in result.MemberNames)
                    {
                        ModelState.AddModelError(memberName, result.ErrorMessage ?? "");
                    }
                }
            }

            return isValidDirect;
        }

        var isValid = HelperService.ValidateModel(model, out var validationResults);
        
        if (!isValid)
        {
            foreach (var result in validationResults)
            {
                foreach (var memberName in result.MemberNames)
                {
                    ModelState.AddModelError(memberName, result.ErrorMessage ?? "");
                }
            }
        }

        return isValid;
    }

    /// <summary>
    /// 🚀 Cache helper metodları
    /// </summary>
    protected async Task<T?> GetFromCacheAsync<T>(string key) where T : class
    {
        if (CacheService == null) return null;
        return await CacheService.GetAsync<T>(key);
    }

    protected async Task SetCacheAsync<T>(string key, T value, TimeSpan? expiration = null) where T : class
    {
        if (CacheService == null) return;
        await CacheService.SetAsync(key, value, expiration);
    }

    protected async Task RemoveCacheAsync(string key)
    {
        if (CacheService == null) return;
        await CacheService.RemoveAsync(key);
    }

    protected async Task RemoveCacheByPatternAsync(string pattern)
    {
        if (CacheService == null) return;
        await CacheService.RemoveByPatternAsync(pattern);
    }

    /// <summary>
    /// 🔄 Transaction helper metodları
    /// </summary>
    protected async Task<T> ExecuteInTransactionAsync<T>(Func<Task<T>> operation)
    {
        if (UnitOfWork == null)
        {
            return await operation();
        }

        using var transaction = await UnitOfWork.BeginTransactionAsync();
        try
        {
            var result = await operation();
            await UnitOfWork.CommitTransactionAsync();
            return result;
        }
        catch
        {
            await UnitOfWork.RollbackTransactionAsync();
            throw;
        }
    }

    /// <summary>
    /// 📊 Response helper metodları
    /// </summary>
    protected IActionResult SuccessResponse<T>(T data, string message = "İşlem başarılı")
    {
        return Json(new { success = true, message, data });
    }

    protected IActionResult ErrorResponse(string message = "İşlem başarısız", object? data = null)
    {
        return Json(new { success = false, message, data });
    }

    protected IActionResult ValidationErrorResponse()
    {
        var errors = ModelState
            .Where(x => x.Value?.Errors.Count > 0)
            .ToDictionary(
                kvp => kvp.Key,
                kvp => kvp.Value?.Errors.Select(e => e.ErrorMessage).ToArray() ?? Array.Empty<string>()
            );

        return Json(new { success = false, message = "Validation hatası", errors });
    }

    /// <summary>
    /// 🔍 Logging helper metodları
    /// </summary>
    protected void LogAction(string action, string entity, int? id = null, object? data = null)
    {
        var message = $"Action: {action}, Entity: {entity}";
        if (id.HasValue) message += $", ID: {id}";
        if (data != null) message += $", Data: {System.Text.Json.JsonSerializer.Serialize(data)}";
        
        Logger.LogInformation(message);
    }

    protected void LogError(string action, string entity, Exception ex, int? id = null)
    {
        var message = $"Error in {action}, Entity: {entity}";
        if (id.HasValue) message += $", ID: {id}";
        
        Logger.LogError(ex, message);
    }

    /// <summary>
    /// 🎯 Performance monitoring
    /// </summary>
    protected async Task<T> MeasurePerformanceAsync<T>(string operationName, Func<Task<T>> operation)
    {
        var stopwatch = System.Diagnostics.Stopwatch.StartNew();
        try
        {
            var result = await operation();
            stopwatch.Stop();
            Logger.LogInformation("Operation {OperationName} completed in {ElapsedMs}ms", 
                operationName, stopwatch.ElapsedMilliseconds);
            return result;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            Logger.LogError(ex, "Operation {OperationName} failed after {ElapsedMs}ms", 
                operationName, stopwatch.ElapsedMilliseconds);
            throw;
        }
    }

    /// <summary>
    /// 🔒 Security helper metodları
    /// </summary>
    protected bool IsAuthorizedForAction(string action, string resource)
    {
        // Bu metod daha sonra policy-based authorization ile genişletilebilir
        return IsYetkili() || (IsTerapist() && action == "View");
    }

    protected IActionResult UnauthorizedJson(string message = "Bu işlem için yetkiniz bulunmamaktadır.")
    {
        return Json(new { success = false, message, unauthorized = true });
    }

    /// <summary>
    /// 📊 Data filtering helper
    /// </summary>
    protected IQueryable<T> ApplyUserFilter<T>(IQueryable<T> query) where T : class
    {
        if (User.IsInRole("Terapist") && !User.IsInRole("Admin") && !User.IsInRole("Yetkili"))
        {
            // Bu metod entity'ye göre özelleştirilebilir
            // Örneğin: query = query.Where(x => x.CreatedBy == GetCurrentUserId());
        }
        return query;
    }

    /// <summary>
    /// 🔧 Checkbox değerlerini profesyonel şekilde işler
    /// </summary>
    protected bool ProcessCheckboxValue(string fieldName)
    {
        try
        {
            var formValues = Request.Form[fieldName].ToArray();
            
            // Eğer "true" değeri varsa true döndür
            if (formValues.Contains("true"))
                return true;
                
            // Eğer sadece "false" değeri varsa false döndür
            if (formValues.Contains("false") && !formValues.Contains("true"))
                return false;
                
            // Hiçbir değer yoksa false döndür
            return false;
        }
        catch (Exception ex)
        {
            LogError(ex, "Checkbox değeri işlenirken hata: " + fieldName);
            return false;
        }
    }

    #endregion
} 