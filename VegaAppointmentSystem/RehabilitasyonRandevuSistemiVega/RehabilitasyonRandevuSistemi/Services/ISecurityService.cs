using System.Security.Claims;

namespace RehabilitasyonRandevuSistemi.Services;

/// <summary>
/// 🔒 Güvenlik servisi - Enterprise Level
/// </summary>
public interface ISecurityService
{
    #region 🔐 Authentication & Authorization
    
    /// <summary>
    /// Kullanıcı kimlik doğrulaması
    /// </summary>
    Task<bool> AuthenticateUserAsync(string username, string password);
    
    /// <summary>
    /// Kullanıcı yetkilendirmesi
    /// </summary>
    Task<bool> AuthorizeUserAsync(int userId, string resource, string action);
    
    /// <summary>
    /// Role-based yetkilendirme
    /// </summary>
    Task<bool> HasRoleAsync(int userId, string role);
    
    /// <summary>
    /// Permission-based yetkilendirme
    /// </summary>
    Task<bool> HasPermissionAsync(int userId, string permission);
    
    #endregion

    #region 🛡️ Data Protection
    
    /// <summary>
    /// Hassas veriyi şifreler
    /// </summary>
    Task<string> EncryptSensitiveDataAsync(string data);
    
    /// <summary>
    /// Şifrelenmiş veriyi çözer
    /// </summary>
    Task<string> DecryptSensitiveDataAsync(string encryptedData);
    
    /// <summary>
    /// Veri maskeleme
    /// </summary>
    string MaskSensitiveData(string data, string dataType);
    
    /// <summary>
    /// Veri anonimleştirme
    /// </summary>
    Task<string> AnonymizeDataAsync(string data, string dataType);
    
    #endregion

    #region 🔍 Security Monitoring
    
    /// <summary>
    /// Güvenlik olaylarını loglar
    /// </summary>
    Task LogSecurityEventAsync(SecurityEvent securityEvent);
    
    /// <summary>
    /// Şüpheli aktivite tespit eder
    /// </summary>
    Task<bool> DetectSuspiciousActivityAsync(int userId, string action);
    
    /// <summary>
    /// Brute force saldırı tespit eder
    /// </summary>
    Task<bool> DetectBruteForceAttackAsync(string ipAddress);
    
    /// <summary>
    /// Güvenlik raporu oluşturur
    /// </summary>
    Task<SecurityReport> GenerateSecurityReportAsync();
    
    #endregion

    #region 🔐 Password Security
    
    /// <summary>
    /// Şifre güvenliği kontrol eder
    /// </summary>
    Task<PasswordSecurityResult> ValidatePasswordSecurityAsync(string password);
    
    /// <summary>
    /// Şifre hash'ler
    /// </summary>
    Task<string> HashPasswordAsync(string password);
    
    /// <summary>
    /// Şifre doğrular
    /// </summary>
    Task<bool> VerifyPasswordAsync(string password, string hash);
    
    /// <summary>
    /// Şifre sıfırlama token'ı oluşturur
    /// </summary>
    Task<string> GeneratePasswordResetTokenAsync(int userId);
    
    #endregion

    #region 🚨 Threat Detection
    
    /// <summary>
    /// SQL Injection tespit eder
    /// </summary>
    Task<bool> DetectSqlInjectionAsync(string input);
    
    /// <summary>
    /// XSS saldırısı tespit eder
    /// </summary>
    Task<bool> DetectXssAttackAsync(string input);
    
    /// <summary>
    /// CSRF token doğrular
    /// </summary>
    Task<bool> ValidateCsrfTokenAsync(string token);
    
    /// <summary>
    /// Rate limiting kontrol eder
    /// </summary>
    Task<bool> CheckRateLimitAsync(string identifier, string action);
    
    #endregion
}

/// <summary>
/// 🔒 Güvenlik olayı
/// </summary>
public class SecurityEvent
{
    public int UserId { get; set; }
    public string EventType { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string IpAddress { get; set; } = string.Empty;
    public string UserAgent { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
    public string Severity { get; set; } = "Medium";
    public Dictionary<string, object> AdditionalData { get; set; } = new();
}

/// <summary>
/// 🔐 Şifre güvenlik sonucu
/// </summary>
public class PasswordSecurityResult
{
    public bool IsSecure { get; set; }
    public List<string> Issues { get; set; } = new();
    public int StrengthScore { get; set; }
    public List<string> Recommendations { get; set; } = new();
}

/// <summary>
/// 📊 Güvenlik raporu
/// </summary>
public class SecurityReport
{
    public DateTime GeneratedAt { get; set; }
    public int TotalSecurityEvents { get; set; }
    public int FailedLoginAttempts { get; set; }
    public int SuspiciousActivities { get; set; }
    public List<SecurityEvent> RecentEvents { get; set; } = new();
    public List<string> SecurityRecommendations { get; set; } = new();
    public Dictionary<string, int> EventTypeCounts { get; set; } = new();
}
