using RehabilitasyonRandevuSistemi.Models.ViewModels;
using System.ComponentModel.DataAnnotations;

namespace RehabilitasyonRandevuSistemi.Services;

/// <summary>
/// 🔧 Helper metodları için service interface
/// </summary>
public interface IHelperService
{
    /// <summary>
    /// Model validasyonu yapar
    /// </summary>
    bool ValidateModel<T>(T model, out List<ValidationResult> validationResults) where T : class;
    
    /// <summary>
    /// Model validasyonu yapar (sadece bool döner)
    /// </summary>
    bool ValidateModel<T>(T model) where T : class;
    
    /// <summary>
    /// Kullanıcı ID'sini al
    /// </summary>
    int? GetCurrentUserId(System.Security.Claims.ClaimsPrincipal user);
    
    /// <summary>
    /// Kullanıcı adını al
    /// </summary>
    string GetCurrentUserName(System.Security.Claims.ClaimsPrincipal user);
    
    /// <summary>
    /// Kullanıcı rolünü al
    /// </summary>
    string GetCurrentUserRole(System.Security.Claims.ClaimsPrincipal user);
    
    /// <summary>
    /// Admin yetkisi kontrolü
    /// </summary>
    bool IsAdmin(System.Security.Claims.ClaimsPrincipal user);
    
    /// <summary>
    /// Yetkili seviyesi kontrolü
    /// </summary>
    bool IsYetkili(System.Security.Claims.ClaimsPrincipal user);
    
    /// <summary>
    /// Belirli rol kontrolü
    /// </summary>
    bool IsInRole(System.Security.Claims.ClaimsPrincipal user, string role);
    
    /// <summary>
    /// Belirli rollerden herhangi biri kontrolü
    /// </summary>
    bool IsInAnyRole(System.Security.Claims.ClaimsPrincipal user, params string[] roles);
}
