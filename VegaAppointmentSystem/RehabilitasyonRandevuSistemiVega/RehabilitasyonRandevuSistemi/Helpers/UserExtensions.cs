using System.Security.Claims;
using System.Security.Principal;

namespace RehabilitasyonRandevuSistemi.Helpers;

/// <summary>
/// 🔐 User nesnesi için yetkilendirme extension methodları.
/// View'larda ve controller'larda kullanılabilir.
/// </summary>
public static class UserExtensions
{
    /// <summary>
    /// 🆔 Oturum açmış kullanıcının ID'sini döner.
    /// </summary>
    public static int GetUserId(this ClaimsPrincipal user)
    {
        var userIdClaim = user.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(userIdClaim, out int userId) ? userId : 0;
    }

    /// <summary>
    /// 👤 Oturum açmış kullanıcının adını döner.
    /// </summary>
    public static string GetUserName(this ClaimsPrincipal user)
    {
        return user.FindFirstValue(ClaimTypes.Name) ?? "Bilinmeyen Kullanıcı";
    }

    /// <summary>
    /// 🎭 Oturum açmış kullanıcının rolünü döner.
    /// </summary>
    public static string GetUserRole(this ClaimsPrincipal user)
    {
        return user.FindFirstValue(ClaimTypes.Role) ?? "Kullanici";
    }

    /// <summary>
    /// 👑 Kullanıcının admin yetkisi var mı?
    /// </summary>
    public static bool IsAdmin(this ClaimsPrincipal user)
    {
        return user.IsInRole("Admin");
    }

    /// <summary>
    /// 👑 Kullanıcının yetkili seviyesi var mı? (Admin veya Yetkili)
    /// </summary>
    public static bool IsYetkili(this ClaimsPrincipal user)
    {
        return user.IsInRole("Admin") || user.IsInRole("Yetkili");
    }

    /// <summary>
    /// 🩺 Kullanıcının terapist yetkisi var mı? (Herhangi bir seviye)
    /// </summary>
    public static bool IsTerapist(this ClaimsPrincipal user)
    {
        return user.IsInRole("Terapist") || user.IsYetkili();
    }

    /// <summary>
    /// 🔒 Sadece terapist mi? (Admin veya Yetkili değil)
    /// </summary>
    public static bool IsOnlyTerapist(this ClaimsPrincipal user)
    {
        return user.IsInRole("Terapist") && !user.IsYetkili();
    }

    /// <summary>
    /// 📊 Kullanıcının tüm verileri görme yetkisi var mı?
    /// </summary>
    public static bool CanViewAllData(this ClaimsPrincipal user)
    {
        return user.IsYetkili(); // Admin ve Yetkili
    }

    /// <summary>
    /// ✏️ Kullanıcının tüm verileri düzenleme yetkisi var mı?
    /// </summary>
    public static bool CanEditAllData(this ClaimsPrincipal user)
    {
        return user.IsYetkili(); // Admin ve Yetkili
    }

    /// <summary>
    /// 🎯 Terapist kullanıcının sadece kendi verilerini görmesi gerekiyor mu?
    /// </summary>
    public static bool ShouldFilterByCurrentUser(this ClaimsPrincipal user)
    {
        return user.IsOnlyTerapist();
    }

    /// <summary>
    /// 📝 Kullanıcının randevulara not ekleme yetkisi var mı?
    /// </summary>
    public static bool CanAddNotes(this ClaimsPrincipal user)
    {
        return user.IsTerapist(); // Tüm terapist seviyeleri
    }

    /// <summary>
    /// 🗑️ Kullanıcının veri silme yetkisi var mı?
    /// </summary>
    public static bool CanDeleteData(this ClaimsPrincipal user)
    {
        return user.IsAdmin(); // Sadece Admin
    }

    /// <summary>
    /// 👥 Kullanıcının kullanıcı yönetimi yetkisi var mı?
    /// </summary>
    public static bool CanManageUsers(this ClaimsPrincipal user)
    {
        return user.IsAdmin(); // Sadece Admin
    }

    /// <summary>
    /// 📊 Kullanıcının raporlama yetkisi var mı?
    /// </summary>
    public static bool CanViewReports(this ClaimsPrincipal user)
    {
        return user.IsYetkili(); // Admin ve Yetkili
    }

    /// <summary>
    /// 💰 Kullanıcının ödeme yönetimi yetkisi var mı?
    /// </summary>
    public static bool CanManagePayments(this ClaimsPrincipal user)
    {
        return user.IsYetkili(); // Admin ve Yetkili (Ufuk Bey için önemli!)
    }
} 