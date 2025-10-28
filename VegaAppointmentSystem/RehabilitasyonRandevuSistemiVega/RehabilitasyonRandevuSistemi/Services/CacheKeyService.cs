using RehabilitasyonRandevuSistemi.Constants;
using RehabilitasyonRandevuSistemi.Models.Enums;

namespace RehabilitasyonRandevuSistemi.Services;

/// <summary>
/// 🔑 Cache key yönetimi için servis
/// </summary>
public interface ICacheKeyService
{
    // Devamsızlık Keys
    string GetDevamsizlikListKey(DevamsizlikTipi tip, int page);
    string GetDevamsizlikStatisticsKey();
    string GetDevamsizlikGrafikKey(DevamsizlikTipi tip);
    string GetDevamsizlikAuditKey(int userId);
    
    // Kullanıcı Keys
    string GetUserRoleKey(int userId, string role);
    string GetUserPermissionKey(int userId, string permission);
    string GetUserProfileKey(int userId);
    
    // Entity Keys
    string GetEntityAllKey(string entityName);
    string GetEntityByIdKey(string entityName, int id);
    string GetEntityListKey(string entityName, int page, int size);
    
    // Danışan Keys
    string GetDanisanListKey(int page, int size, string? searchTerm = null);
    string GetDanisanByIdKey(int id);
    string GetDanisanAllKey();
    
    // Terapist Keys
    string GetTerapistListKey(int page, int size, string? searchTerm = null);
    string GetTerapistByIdKey(int id);
    string GetTerapistAllKey();
    
    // Randevu Keys
    string GetRandevuListKey(int page, int size, string? searchTerm = null);
    string GetRandevuByIdKey(int id);
    string GetRandevuAllKey();
    
    // Uzmanlık Alanı Keys
    string GetUzmanlikAlaniListKey(int page, int size);
    string GetUzmanlikAlaniByIdKey(int id);
    string GetUzmanlikAlaniAllKey();
    
    // Kullanıcı Keys
    string GetKullaniciListKey(int page, int size, string? searchTerm = null);
    string GetKullaniciByIdKey(int id);
    string GetKullaniciAllKey();
    
    // Pattern Keys
    string[] GetPatternKeys(string pattern);
    string[] GetEntityRelatedKeys(string entityName, int? entityId = null);
}

public class CacheKeyService : ICacheKeyService
{
    // Devamsızlık Keys
    public string GetDevamsizlikListKey(DevamsizlikTipi tip, int page)
    {
        return string.Format(CacheKeyConstants.DevamsizlikList, tip, page);
    }

    public string GetDevamsizlikStatisticsKey()
    {
        return CacheKeyConstants.DevamsizlikStatistics;
    }

    public string GetDevamsizlikGrafikKey(DevamsizlikTipi tip)
    {
        return string.Format(CacheKeyConstants.DevamsizlikGrafik, tip);
    }


    public string GetDevamsizlikAuditKey(int userId)
    {
        return string.Format(CacheKeyConstants.DevamsizlikAudit, userId);
    }

    // Kullanıcı Keys
    public string GetUserRoleKey(int userId, string role)
    {
        return string.Format(CacheKeyConstants.UserRole, userId, role);
    }

    public string GetUserPermissionKey(int userId, string permission)
    {
        return string.Format(CacheKeyConstants.UserPermission, userId, permission);
    }

    public string GetUserProfileKey(int userId)
    {
        return string.Format(CacheKeyConstants.UserProfile, userId);
    }

    // Entity Keys
    public string GetEntityAllKey(string entityName)
    {
        return string.Format(CacheKeyConstants.EntityAll, entityName.ToLower());
    }

    public string GetEntityByIdKey(string entityName, int id)
    {
        return string.Format(CacheKeyConstants.EntityById, entityName.ToLower(), id);
    }

    public string GetEntityListKey(string entityName, int page, int size)
    {
        return string.Format(CacheKeyConstants.EntityList, entityName.ToLower(), page, size);
    }

    // Danışan Keys
    public string GetDanisanListKey(int page, int size, string? searchTerm = null)
    {
        var search = searchTerm ?? "null";
        return string.Format(CacheKeyConstants.DanisanList, page, size, search);
    }

    public string GetDanisanByIdKey(int id)
    {
        return string.Format(CacheKeyConstants.DanisanById, id);
    }

    public string GetDanisanAllKey()
    {
        return CacheKeyConstants.DanisanAll;
    }

    // Terapist Keys
    public string GetTerapistListKey(int page, int size, string? searchTerm = null)
    {
        var search = searchTerm ?? "null";
        return string.Format(CacheKeyConstants.TerapistList, page, size, search);
    }

    public string GetTerapistByIdKey(int id)
    {
        return string.Format(CacheKeyConstants.TerapistById, id);
    }

    public string GetTerapistAllKey()
    {
        return CacheKeyConstants.TerapistAll;
    }

    // Randevu Keys
    public string GetRandevuListKey(int page, int size, string? searchTerm = null)
    {
        var search = searchTerm ?? "null";
        return string.Format(CacheKeyConstants.RandevuList, page, size, search);
    }

    public string GetRandevuByIdKey(int id)
    {
        return string.Format(CacheKeyConstants.RandevuById, id);
    }

    public string GetRandevuAllKey()
    {
        return CacheKeyConstants.RandevuAll;
    }

    // Uzmanlık Alanı Keys
    public string GetUzmanlikAlaniListKey(int page, int size)
    {
        return string.Format(CacheKeyConstants.UzmanlikAlaniList, page, size);
    }

    public string GetUzmanlikAlaniByIdKey(int id)
    {
        return string.Format(CacheKeyConstants.UzmanlikAlaniById, id);
    }

    public string GetUzmanlikAlaniAllKey()
    {
        return CacheKeyConstants.UzmanlikAlaniAll;
    }

    // Kullanıcı Keys
    public string GetKullaniciListKey(int page, int size, string? searchTerm = null)
    {
        var search = searchTerm ?? "null";
        return string.Format(CacheKeyConstants.KullaniciList, page, size, search);
    }

    public string GetKullaniciByIdKey(int id)
    {
        return string.Format(CacheKeyConstants.KullaniciById, id);
    }

    public string GetKullaniciAllKey()
    {
        return CacheKeyConstants.KullaniciAll;
    }

    // Pattern Keys
    public string[] GetPatternKeys(string pattern)
    {
        return pattern switch
        {
            "danisan" => new[] { CacheKeyConstants.PatternDanisan },
            "terapist" => new[] { CacheKeyConstants.PatternTerapist },
            "randevu" => new[] { CacheKeyConstants.PatternRandevu },
            "uzmanlik_alani" => new[] { CacheKeyConstants.PatternUzmanlikAlani },
            "kullanici" => new[] { CacheKeyConstants.PatternKullanici },
            "user_role" => new[] { CacheKeyConstants.PatternUserRole },
            "user_permission" => new[] { CacheKeyConstants.PatternUserPermission },
            "error_count" => new[] { CacheKeyConstants.PatternErrorCount },
            _ => new[] { pattern }
        };
    }

    public string[] GetEntityRelatedKeys(string entityName, int? entityId = null)
    {
        var keys = new List<string>
        {
            GetEntityAllKey(entityName)
        };

        if (entityId.HasValue)
        {
            keys.Add(GetEntityByIdKey(entityName, entityId.Value));
        }

        return keys.ToArray();
    }
}
