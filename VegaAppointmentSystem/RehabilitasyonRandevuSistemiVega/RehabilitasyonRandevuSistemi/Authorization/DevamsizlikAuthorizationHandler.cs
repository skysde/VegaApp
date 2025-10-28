using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using RehabilitasyonRandevuSistemi.Data;
using RehabilitasyonRandevuSistemi.Models.Enums;
using System.Security.Claims;

namespace RehabilitasyonRandevuSistemi.Authorization;

/// <summary>
/// 🔐 Devamsızlık yetkilendirme gereksinimleri
/// </summary>
public class DevamsizlikAuthorizationRequirement : IAuthorizationRequirement
{
    public string Permission { get; }
    public DevamsizlikTipi? Tip { get; }

    public DevamsizlikAuthorizationRequirement(string permission, DevamsizlikTipi? tip = null)
    {
        Permission = permission;
        Tip = tip;
    }
}

/// <summary>
/// 🔐 Devamsızlık yetkilendirme handler'ı
/// </summary>
public class DevamsizlikAuthorizationHandler : AuthorizationHandler<DevamsizlikAuthorizationRequirement>
{
    private readonly ApplicationDbContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public DevamsizlikAuthorizationHandler(ApplicationDbContext context, IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;
    }

    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        DevamsizlikAuthorizationRequirement requirement)
    {
        var user = context.User;
        var httpContext = _httpContextAccessor.HttpContext;

        if (user == null || httpContext == null)
        {
            context.Fail();
            return;
        }

        var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
        {
            context.Fail();
            return;
        }

        // Admin ve Yetkili rolleri her şeyi yapabilir
        if (user.IsInRole("Admin") || user.IsInRole("Yetkili"))
        {
            context.Succeed(requirement);
            return;
        }

        // Kişi bazlı yetkilendirme
        if (await CanAccessDevamsizlikAsync(userId, requirement.Permission, requirement.Tip))
        {
            context.Succeed(requirement);
        }
        else
        {
            context.Fail();
        }
    }

    /// <summary>
    /// Kullanıcının devamsızlık kaydına erişim yetkisi var mı kontrol eder
    /// </summary>
    private async Task<bool> CanAccessDevamsizlikAsync(string userId, string permission, DevamsizlikTipi? tip)
    {
        try
        {
            var user = await _context.Kullanicilar
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(k => k.Id.ToString() == userId);

            if (user == null) return false;

            // Terapist ise sadece kendi devamsızlıklarını görebilir
            if (user.Rol.ToString() == "Terapist")
            {
                return await CanTerapistAccessAsync(userId, permission, tip);
            }

            // Danışan ise sadece kendi devamsızlıklarını görebilir
            if (user.Rol.ToString() == "Danisan")
            {
                return await CanDanisanAccessAsync(userId, permission, tip);
            }

            // Personel ise sadece kendi devamsızlıklarını görebilir
            if (user.Rol.ToString() == "Personel")
            {
                return await CanPersonelAccessAsync(userId, permission, tip);
            }

            return false;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// Terapist erişim kontrolü
    /// </summary>
    private Task<bool> CanTerapistAccessAsync(string userId, string permission, DevamsizlikTipi? tip)
    {
        if (tip == DevamsizlikTipi.Terapist)
        {
            // Terapist sadece kendi devamsızlıklarını görebilir
            return Task.FromResult(true);
        }

        // Terapist diğer tiplere erişemez
        return Task.FromResult(false);
    }

    /// <summary>
    /// Danışan erişim kontrolü
    /// </summary>
    private Task<bool> CanDanisanAccessAsync(string userId, string permission, DevamsizlikTipi? tip)
    {
        if (tip == DevamsizlikTipi.Danisan)
        {
            // Danışan sadece kendi devamsızlıklarını görebilir
            return Task.FromResult(true);
        }

        // Danışan diğer tiplere erişemez
        return Task.FromResult(false);
    }

    /// <summary>
    /// Personel erişim kontrolü
    /// </summary>
    private Task<bool> CanPersonelAccessAsync(string userId, string permission, DevamsizlikTipi? tip)
    {
        if (tip == DevamsizlikTipi.Personel)
        {
            // Personel sadece kendi devamsızlıklarını görebilir
            return Task.FromResult(true);
        }

        // Personel diğer tiplere erişemez
        return Task.FromResult(false);
    }
}

/// <summary>
/// 🔐 Devamsızlık kaydı sahiplik kontrolü
/// </summary>
public class DevamsizlikOwnershipRequirement : IAuthorizationRequirement
{
    public int DevamsizlikId { get; }
    public DevamsizlikTipi Tip { get; }

    public DevamsizlikOwnershipRequirement(int devamsizlikId, DevamsizlikTipi tip)
    {
        DevamsizlikId = devamsizlikId;
        Tip = tip;
    }
}

/// <summary>
/// 🔐 Devamsızlık kaydı sahiplik handler'ı
/// </summary>
public class DevamsizlikOwnershipHandler : AuthorizationHandler<DevamsizlikOwnershipRequirement>
{
    private readonly ApplicationDbContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public DevamsizlikOwnershipHandler(ApplicationDbContext context, IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;
    }

    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        DevamsizlikOwnershipRequirement requirement)
    {
        var user = context.User;
        var httpContext = _httpContextAccessor.HttpContext;

        if (user == null || httpContext == null)
        {
            context.Fail();
            return;
        }

        var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
        {
            context.Fail();
            return;
        }

        // Admin ve Yetkili rolleri her şeyi yapabilir
        if (user.IsInRole("Admin") || user.IsInRole("Yetkili"))
        {
            context.Succeed(requirement);
            return;
        }

        // Kayıt sahiplik kontrolü
        if (await IsOwnerOfDevamsizlikAsync(userId, requirement.DevamsizlikId, requirement.Tip))
        {
            context.Succeed(requirement);
        }
        else
        {
            context.Fail();
        }
    }

    /// <summary>
    /// Kullanıcı devamsızlık kaydının sahibi mi kontrol eder
    /// </summary>
    private async Task<bool> IsOwnerOfDevamsizlikAsync(string userId, int devamsizlikId, DevamsizlikTipi tip)
    {
        try
        {
            switch (tip)
            {
                case DevamsizlikTipi.Danisan:
                    var danisanDevamsizlik = await _context.DanisanDevamsizliklar
                        .IgnoreQueryFilters()
                        .FirstOrDefaultAsync(dd => dd.Id == devamsizlikId);
                    
                    if (danisanDevamsizlik == null) return false;
                    
                    // Danışan kendi devamsızlığını görebilir
                    return danisanDevamsizlik.DanisanId.ToString() == userId;

                case DevamsizlikTipi.Terapist:
                    var terapistDevamsizlik = await _context.TerapistDevamsizliklar
                        .IgnoreQueryFilters()
                        .FirstOrDefaultAsync(td => td.Id == devamsizlikId);
                    
                    if (terapistDevamsizlik == null) return false;
                    
                    // Terapist kendi devamsızlığını görebilir
                    return terapistDevamsizlik.TerapistId.ToString() == userId;

                case DevamsizlikTipi.Personel:
                    var personelDevamsizlik = await _context.PersonelDevamsizliklar
                        .IgnoreQueryFilters()
                        .FirstOrDefaultAsync(pd => pd.Id == devamsizlikId);
                    
                    if (personelDevamsizlik == null) return false;
                    
                    // Personel kendi devamsızlığını görebilir
                    return personelDevamsizlik.PersonelId.ToString() == userId;

                default:
                    return false;
            }
        }
        catch
        {
            return false;
        }
    }
}
