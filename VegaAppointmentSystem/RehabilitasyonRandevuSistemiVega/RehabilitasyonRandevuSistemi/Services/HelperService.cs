using RehabilitasyonRandevuSistemi.Models.ViewModels;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;

namespace RehabilitasyonRandevuSistemi.Services;

/// <summary>
/// 🔧 Helper metodları için service implementasyonu
/// </summary>
public class HelperService : IHelperService
{
    private readonly ILogger<HelperService> _logger;

    public HelperService(ILogger<HelperService> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Model validasyonu yapar
    /// </summary>
    public bool ValidateModel<T>(T model, out List<ValidationResult> validationResults) where T : class
    {
        validationResults = new List<ValidationResult>();
        
        if (model == null)
        {
            validationResults.Add(new ValidationResult("Model boş olamaz."));
            return false;
        }

        var context = new ValidationContext(model);
        var isValid = Validator.TryValidateObject(model, context, validationResults, true);
        
        if (!isValid)
        {
            _logger.LogWarning("Model validasyonu başarısız: {ModelType}, Hata sayısı: {ErrorCount}", 
                typeof(T).Name, validationResults.Count);
        }

        return isValid;
    }

    /// <summary>
    /// Model validasyonu yapar (sadece bool döner)
    /// </summary>
    public bool ValidateModel<T>(T model) where T : class
    {
        return ValidateModel(model, out _);
    }

    /// <summary>
    /// Kullanıcı ID'sini al
    /// </summary>
    public int? GetCurrentUserId(ClaimsPrincipal user)
    {
        var userIdClaim = user.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(userIdClaim, out int userId) ? userId : null;
    }

    /// <summary>
    /// Kullanıcı adını al
    /// </summary>
    public string GetCurrentUserName(ClaimsPrincipal user)
    {
        return user.FindFirstValue(ClaimTypes.Name) ?? "Bilinmeyen Kullanıcı";
    }

    /// <summary>
    /// Kullanıcı rolünü al
    /// </summary>
    public string GetCurrentUserRole(ClaimsPrincipal user)
    {
        return user.FindFirstValue(ClaimTypes.Role) ?? "Kullanici";
    }

    /// <summary>
    /// Admin yetkisi kontrolü
    /// </summary>
    public bool IsAdmin(ClaimsPrincipal user)
    {
        return user.IsInRole("Admin");
    }

    /// <summary>
    /// Yetkili seviyesi kontrolü
    /// </summary>
    public bool IsYetkili(ClaimsPrincipal user)
    {
        return user.IsInRole("Admin") || user.IsInRole("Yetkili");
    }

    /// <summary>
    /// Belirli rol kontrolü
    /// </summary>
    public bool IsInRole(ClaimsPrincipal user, string role)
    {
        return user.IsInRole(role);
    }

    /// <summary>
    /// Belirli rollerden herhangi biri kontrolü
    /// </summary>
    public bool IsInAnyRole(ClaimsPrincipal user, params string[] roles)
    {
        return roles.Any(role => user.IsInRole(role));
    }
}
