namespace RehabilitasyonRandevuSistemi.Constants;

/// <summary>
/// 🗄️ Cache key sabitleri - Merkezi key yönetimi
/// </summary>
public static class CacheKeyConstants
{
    // Devamsızlık Cache Keys
    public const string DevamsizlikStatistics = "devamsizlik_statistics";
    public const string DevamsizlikList = "devamsizlik_list_{0}_{1}"; // tip, page
    public const string DevamsizlikGrafik = "devamsizlik_grafik_{0}"; // tip
    public const string DevamsizlikExport = "devamsizlik_export_{0}"; // format
    public const string DevamsizlikAudit = "devamsizlik_audit_{0}"; // userId
    
    // Kullanıcı Cache Keys
    public const string UserRole = "user_role_{0}_{1}"; // userId, role
    public const string UserPermission = "user_permission_{0}_{1}"; // userId, permission
    public const string UserProfile = "user_profile_{0}"; // userId
    
    // Entity Cache Keys
    public const string EntityAll = "all_{0}"; // entityName
    public const string EntityById = "{0}_id_{1}"; // entityName, id
    public const string EntityList = "{0}_list_{1}_{2}"; // entityName, page, size
    
    // Danışan Cache Keys
    public const string DanisanList = "danisanlar_list_{0}_{1}_{2}"; // page, size, search
    public const string DanisanById = "danisan_id_{0}"; // id
    public const string DanisanAll = "all_danisan";
    
    // Terapist Cache Keys
    public const string TerapistList = "terapistler_list_{0}_{1}_{2}"; // page, size, search
    public const string TerapistById = "terapist_id_{0}"; // id
    public const string TerapistAll = "all_terapist";
    
    // Randevu Cache Keys
    public const string RandevuList = "randevular_list_{0}_{1}_{2}"; // page, size, search
    public const string RandevuById = "randevu_id_{0}"; // id
    public const string RandevuAll = "all_randevu";
    
    // Uzmanlık Alanı Cache Keys
    public const string UzmanlikAlaniList = "uzmanlik_alani_list_{0}_{1}"; // page, size
    public const string UzmanlikAlaniById = "uzmanlik_alani_id_{0}"; // id
    public const string UzmanlikAlaniAll = "all_uzmanlik_alani";
    
    // Kullanıcı Cache Keys
    public const string KullaniciList = "kullanicilar_list_{0}_{1}_{2}"; // page, size, search
    public const string KullaniciById = "kullanici_id_{0}"; // id
    public const string KullaniciAll = "all_kullanici";
    
    // Cache Patterns
    public const string PatternDanisan = "danisanlar_*";
    public const string PatternTerapist = "terapistler_*";
    public const string PatternRandevu = "randevular_*";
    public const string PatternUzmanlikAlani = "uzmanlik_alani_*";
    public const string PatternKullanici = "kullanicilar_*";
    public const string PatternUserRole = "user_role_*";
    public const string PatternUserPermission = "user_permission_*";
    public const string PatternErrorCount = "error_count_*";
    
    // Cache Durations (minutes)
    public const int DurationShort = 5; // 5 dakika
    public const int DurationMedium = 15; // 15 dakika
    public const int DurationLong = 30; // 30 dakika
    public const int DurationVeryLong = 60; // 1 saat
    public const int DurationDaily = 1440; // 24 saat
}
