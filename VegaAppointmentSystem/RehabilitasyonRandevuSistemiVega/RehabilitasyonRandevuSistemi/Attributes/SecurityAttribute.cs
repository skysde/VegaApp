using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using RehabilitasyonRandevuSistemi.Services;
using System.Security.Claims;

namespace RehabilitasyonRandevuSistemi.Attributes;

/// <summary>
/// 🔒 Güvenlik attribute'u - Enterprise Level
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false)]
public class SecurityAttribute : Attribute, IAsyncAuthorizationFilter
{
    private readonly string? _requiredPermission;
    private readonly string? _requiredRole;
    private readonly bool _requireAuthentication;
    private readonly bool _logAccess;

    public SecurityAttribute(
        string? requiredPermission = null,
        string? requiredRole = null,
        bool requireAuthentication = true,
        bool logAccess = true)
    {
        _requiredPermission = requiredPermission;
        _requiredRole = requiredRole;
        _requireAuthentication = requireAuthentication;
        _logAccess = logAccess;
    }

    public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        var httpContext = context.HttpContext;
        var services = httpContext.RequestServices;
        var securityService = services.GetRequiredService<ISecurityService>();
        var logger = services.GetRequiredService<ILogger<SecurityAttribute>>();

        try
        {
            // 🔐 Authentication kontrolü
            if (_requireAuthentication && !(httpContext.User.Identity?.IsAuthenticated ?? false))
            {
                await HandleUnauthorizedAsync(context, "Authentication required");
                return;
            }

            var userId = GetUserId(httpContext);
            var clientIp = GetClientIpAddress(httpContext);

            // 🎭 Role kontrolü
            if (!string.IsNullOrEmpty(_requiredRole))
            {
                if (!await securityService.HasRoleAsync(userId, _requiredRole))
                {
                    await LogSecurityEventAsync(securityService, userId, "UNAUTHORIZED_ROLE_ACCESS", clientIp);
                    await HandleUnauthorizedAsync(context, $"Role '{_requiredRole}' required");
                    return;
                }
            }

            // 🔑 Permission kontrolü
            if (!string.IsNullOrEmpty(_requiredPermission))
            {
                if (!await securityService.HasPermissionAsync(userId, _requiredPermission))
                {
                    await LogSecurityEventAsync(securityService, userId, "UNAUTHORIZED_PERMISSION_ACCESS", clientIp);
                    await HandleUnauthorizedAsync(context, $"Permission '{_requiredPermission}' required");
                    return;
                }
            }

            // 📝 Access logging
            if (_logAccess)
            {
                await LogAccessAsync(securityService, userId, httpContext, clientIp);
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Security authorization failed");
            await HandleUnauthorizedAsync(context, "Security check failed");
        }
    }

    /// <summary>
    /// 🚫 Unauthorized response'u işler
    /// </summary>
    private Task HandleUnauthorizedAsync(AuthorizationFilterContext context, string reason)
    {
        if (context.HttpContext.Request.Headers.Accept.Any(h => h?.Contains("application/json") == true))
        {
            // JSON response
            context.Result = new JsonResult(new
            {
                error = "Unauthorized",
                reason = reason,
                timestamp = DateTime.UtcNow
            })
            {
                StatusCode = 401
            };
        }
        else
        {
            // Redirect to login
            context.Result = new RedirectToActionResult("Login", "Account", new { returnUrl = context.HttpContext.Request.Path });
        }
        
        return Task.CompletedTask;
    }

    /// <summary>
    /// 🆔 User ID'yi alır
    /// </summary>
    private int GetUserId(HttpContext context)
    {
        var userIdClaim = context.User.FindFirst(ClaimTypes.NameIdentifier) ?? 
                         context.User.FindFirst("sub");
        return userIdClaim != null && int.TryParse(userIdClaim.Value, out int userId) ? userId : 0;
    }

    /// <summary>
    /// 🌐 Client IP adresini alır
    /// </summary>
    private string GetClientIpAddress(HttpContext context)
    {
        var forwardedFor = context.Request.Headers["X-Forwarded-For"].FirstOrDefault();
        if (!string.IsNullOrEmpty(forwardedFor))
        {
            return forwardedFor.Split(',')[0].Trim();
        }

        var realIp = context.Request.Headers["X-Real-IP"].FirstOrDefault();
        if (!string.IsNullOrEmpty(realIp))
        {
            return realIp;
        }

        return context.Connection.RemoteIpAddress?.ToString() ?? "Unknown";
    }

    /// <summary>
    /// 📝 Security event'i loglar
    /// </summary>
    private async Task LogSecurityEventAsync(ISecurityService securityService, int userId, string eventType, string clientIp)
    {
        try
        {
            await securityService.LogSecurityEventAsync(new SecurityEvent
            {
                UserId = userId,
                EventType = eventType,
                Description = $"Security violation: {eventType}",
                IpAddress = clientIp,
                Severity = "Medium",
                Timestamp = DateTime.Now
            });
        }
        catch (Exception ex)
        {
            // Log error but don't throw
            var logger = securityService.GetType().GetField("_logger", 
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.GetValue(securityService) as ILogger;
            logger?.LogError(ex, "Failed to log security event");
        }
    }

    /// <summary>
    /// 📝 Access'i loglar
    /// </summary>
    private async Task LogAccessAsync(ISecurityService securityService, int userId, HttpContext context, string clientIp)
    {
        try
        {
            await securityService.LogSecurityEventAsync(new SecurityEvent
            {
                UserId = userId,
                EventType = "ACCESS_GRANTED",
                Description = $"Access granted to {context.Request.Path}",
                IpAddress = clientIp,
                Severity = "Low",
                Timestamp = DateTime.Now
            });
        }
        catch (Exception ex)
        {
            // Log error but don't throw
            var logger = securityService.GetType().GetField("_logger", 
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.GetValue(securityService) as ILogger;
            logger?.LogError(ex, "Failed to log access");
        }
    }
}

/// <summary>
/// 🔒 Admin yetkisi gerektiren attribute
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false)]
public class RequireAdminAttribute : SecurityAttribute
{
    public RequireAdminAttribute() : base(requiredRole: "Admin") { }
}

/// <summary>
/// 🔒 Yetkili seviyesi gerektiren attribute
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false)]
public class RequireYetkiliAttribute : SecurityAttribute
{
    public RequireYetkiliAttribute() : base(requiredRole: "Yetkili") { }
}

/// <summary>
/// 🔒 Terapist seviyesi gerektiren attribute
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false)]
public class RequireTerapistAttribute : SecurityAttribute
{
    public RequireTerapistAttribute() : base(requiredRole: "Terapist") { }
}

/// <summary>
/// 🔒 Özel permission gerektiren attribute
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false)]
public class RequirePermissionAttribute : SecurityAttribute
{
    public RequirePermissionAttribute(string permission) : base(requiredPermission: permission) { }
}
