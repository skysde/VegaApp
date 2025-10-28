namespace RehabilitasyonRandevuSistemi.Configuration;

/// <summary>
/// 🔒 Güvenlik ayarları - Enterprise Level
/// </summary>
public class SecuritySettings
{
    public const string SectionName = "Security";
    public bool RequireHttps { get; set; } = true;
    public string CookieSecurePolicy { get; set; } = "Always";
    public bool EnableHsts { get; set; } = true;
    
    // Password Security
    public int PasswordMinLength { get; set; } = 8;
    public bool PasswordRequireDigit { get; set; } = true;
    public bool PasswordRequireLowercase { get; set; } = true;
    public bool PasswordRequireUppercase { get; set; } = true;
    public bool PasswordRequireNonAlphanumeric { get; set; } = true;
    
    // Account Lockout
    public int MaxFailedLoginAttempts { get; set; } = 5;
    public int AccountLockoutDuration { get; set; } = 15; // minutes
    
    // Rate Limiting
    public bool EnableRateLimiting { get; set; } = true;
    public int RateLimitRequestsPerMinute { get; set; } = 60;
    
    // Brute Force Protection
    public bool EnableBruteForceProtection { get; set; } = true;
    public int BruteForceMaxAttempts { get; set; } = 5;
    public int BruteForceLockoutDuration { get; set; } = 15; // minutes
    
    // Threat Protection
    public bool EnableSqlInjectionProtection { get; set; } = true;
    public bool EnableXssProtection { get; set; } = true;
    public bool EnableSuspiciousActivityDetection { get; set; } = true;
    
    // Logging
    public bool LogSecurityEvents { get; set; } = true;
    public int SecurityEventRetentionDays { get; set; } = 90;
}
