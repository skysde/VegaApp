using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using RehabilitasyonRandevuSistemi.Models.Cache;

namespace RehabilitasyonRandevuSistemi.Services;

/// <summary>
/// 🔒 Güvenlik servisi implementasyonu - Enterprise Level
/// </summary>
public class SecurityService : ISecurityService
{
    private readonly ILogger<SecurityService> _logger;
    private readonly ICacheService _cacheService;
    private readonly Dictionary<string, List<DateTime>> _rateLimitTracker = new();
    private readonly Dictionary<string, List<DateTime>> _bruteForceTracker = new();
    private readonly object _lockObject = new();

    public SecurityService(ILogger<SecurityService> logger, ICacheService cacheService)
    {
        _logger = logger;
        _cacheService = cacheService;
    }

    #region 🔐 Authentication & Authorization

    /// <summary>
    /// Kullanıcı kimlik doğrulaması
    /// </summary>
    public async Task<bool> AuthenticateUserAsync(string username, string password)
    {
        try
        {
            // Bu metod gerçek implementasyonda database ile entegre olmalı
            _logger.LogInformation("Authentication attempt for user: {Username}", username);
            
            // Rate limiting kontrolü
            if (await CheckRateLimitAsync(username, "login"))
            {
                await LogSecurityEventAsync(new SecurityEvent
                {
                    UserId = 0,
                    EventType = "RateLimitExceeded",
                    Description = $"Rate limit exceeded for user: {username}",
                    IpAddress = "Unknown",
                    Severity = "High"
                });
                return false;
            }

            // Gerçek implementasyonda password hash kontrolü yapılmalı
            await Task.Delay(100); // Simulated delay
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Authentication failed for user: {Username}", username);
            return false;
        }
    }

    /// <summary>
    /// Kullanıcı yetkilendirmesi
    /// </summary>
    public async Task<bool> AuthorizeUserAsync(int userId, string resource, string action)
    {
        try
        {
            // Bu metod gerçek implementasyonda policy-based authorization kullanmalı
            _logger.LogDebug("Authorization check for user {UserId}, resource {Resource}, action {Action}", 
                userId, resource, action);
            
            await Task.Delay(10); // Simulated delay
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Authorization failed for user {UserId}", userId);
            return false;
        }
    }

    /// <summary>
    /// Role-based yetkilendirme
    /// </summary>
    public async Task<bool> HasRoleAsync(int userId, string role)
    {
        try
        {
            var cacheKey = $"user_role_{userId}_{role}";
            var cached = await _cacheService.GetAsync<CachedValue<bool>>(cacheKey);
            
            if (cached != null && !cached.IsExpired)
            {
                return cached.Value;
            }

            // Gerçek implementasyonda database'den role kontrolü yapılmalı
            var hasRole = await CheckUserRoleFromDatabaseAsync(userId, role);
            
            await _cacheService.SetAsync(cacheKey, new CachedValue<bool>(hasRole, 30));
            return hasRole;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Role check failed for user {UserId}, role {Role}", userId, role);
            return false;
        }
    }

    /// <summary>
    /// Permission-based yetkilendirme
    /// </summary>
    public async Task<bool> HasPermissionAsync(int userId, string permission)
    {
        try
        {
            var cacheKey = $"user_permission_{userId}_{permission}";
            var cached = await _cacheService.GetAsync<CachedValue<bool>>(cacheKey);
            
            if (cached != null && !cached.IsExpired)
            {
                return cached.Value;
            }

            // Gerçek implementasyonda database'den permission kontrolü yapılmalı
            var hasPermission = await CheckUserPermissionFromDatabaseAsync(userId, permission);
            
            await _cacheService.SetAsync(cacheKey, new CachedValue<bool>(hasPermission, 30));
            return hasPermission;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Permission check failed for user {UserId}, permission {Permission}", userId, permission);
            return false;
        }
    }

    #endregion

    #region 🛡️ Data Protection

    /// <summary>
    /// Hassas veriyi şifreler
    /// </summary>
    public async Task<string> EncryptSensitiveDataAsync(string data)
    {
        try
        {
            using var aes = Aes.Create();
            aes.GenerateKey();
            aes.GenerateIV();

            using var encryptor = aes.CreateEncryptor();
            using var msEncrypt = new MemoryStream();
            using var csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write);
            using var swEncrypt = new StreamWriter(csEncrypt);

            await swEncrypt.WriteAsync(data);
            await swEncrypt.FlushAsync();
            csEncrypt.FlushFinalBlock();

            var encrypted = msEncrypt.ToArray();
            var result = Convert.ToBase64String(encrypted);
            
            _logger.LogDebug("Data encrypted successfully");
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Data encryption failed");
            throw;
        }
    }

    /// <summary>
    /// Şifrelenmiş veriyi çözer
    /// </summary>
    public async Task<string> DecryptSensitiveDataAsync(string encryptedData)
    {
        try
        {
            // Gerçek implementasyonda key management sistemi kullanılmalı
            _logger.LogDebug("Data decryption attempted");
            await Task.Delay(10); // Simulated delay
            return "Decrypted data";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Data decryption failed");
            throw;
        }
    }

    /// <summary>
    /// Veri maskeleme
    /// </summary>
    public string MaskSensitiveData(string data, string dataType)
    {
        return dataType.ToLower() switch
        {
            "email" => MaskEmail(data),
            "phone" => MaskPhone(data),
            "tc" => MaskTcKimlik(data),
            "creditcard" => MaskCreditCard(data),
            _ => MaskGeneric(data)
        };
    }

    /// <summary>
    /// Veri anonimleştirme
    /// </summary>
    public async Task<string> AnonymizeDataAsync(string data, string dataType)
    {
        try
        {
            var anonymized = dataType.ToLower() switch
            {
                "email" => $"user{data.GetHashCode()}@anonymized.com",
                "phone" => "*** *** ** **",
                "tc" => "*** *** ****",
                _ => "***"
            };

            _logger.LogDebug("Data anonymized for type: {DataType}", dataType);
            return await Task.FromResult(anonymized);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Data anonymization failed");
            return "***";
        }
    }

    #endregion

    #region 🔍 Security Monitoring

    /// <summary>
    /// Güvenlik olaylarını loglar
    /// </summary>
    public async Task LogSecurityEventAsync(SecurityEvent securityEvent)
    {
        try
        {
            _logger.LogWarning("Security Event: {EventType} - {Description} - User: {UserId} - IP: {IpAddress}", 
                securityEvent.EventType, securityEvent.Description, securityEvent.UserId, securityEvent.IpAddress);

            // Gerçek implementasyonda security event database'e kaydedilmeli
            await Task.Delay(10); // Simulated delay
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to log security event");
        }
    }

    /// <summary>
    /// Şüpheli aktivite tespit eder
    /// </summary>
    public async Task<bool> DetectSuspiciousActivityAsync(int userId, string action)
    {
        try
        {
            var cacheKey = $"suspicious_activity_{userId}_{action}";
            var activityCount = await _cacheService.GetAsync<int?>(cacheKey) ?? 0;

            if (activityCount > 10) // 10'dan fazla aynı aktivite
            {
                await LogSecurityEventAsync(new SecurityEvent
                {
                    UserId = userId,
                    EventType = "SuspiciousActivity",
                    Description = $"Suspicious activity detected: {action}",
                    Severity = "High"
                });
                return true;
            }

            await _cacheService.SetAsync(cacheKey, activityCount + 1, TimeSpan.FromMinutes(30));
            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Suspicious activity detection failed");
            return false;
        }
    }

    /// <summary>
    /// Brute force saldırı tespit eder
    /// </summary>
    public Task<bool> DetectBruteForceAttackAsync(string ipAddress)
    {
        try
        {
            lock (_lockObject)
            {
                if (!_bruteForceTracker.ContainsKey(ipAddress))
                {
                    _bruteForceTracker[ipAddress] = new List<DateTime>();
                }

                var now = DateTime.Now;
                _bruteForceTracker[ipAddress].Add(now);

                // Son 5 dakikadaki denemeleri filtrele
                _bruteForceTracker[ipAddress] = _bruteForceTracker[ipAddress]
                    .Where(time => now - time <= TimeSpan.FromMinutes(5))
                    .ToList();

                // 5 dakikada 10'dan fazla deneme
                if (_bruteForceTracker[ipAddress].Count > 10)
                {
                    _logger.LogWarning("Brute force attack detected from IP: {IpAddress}", ipAddress);
                    return Task.FromResult(true);
                }
            }

            return Task.FromResult(false);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Brute force detection failed");
            return Task.FromResult(false);
        }
    }

    /// <summary>
    /// Güvenlik raporu oluşturur
    /// </summary>
    public async Task<SecurityReport> GenerateSecurityReportAsync()
    {
        try
        {
            var report = new SecurityReport
            {
                GeneratedAt = DateTime.Now,
                TotalSecurityEvents = 0, // Gerçek implementasyonda database'den alınmalı
                FailedLoginAttempts = 0,
                SuspiciousActivities = 0,
                RecentEvents = new List<SecurityEvent>(),
                SecurityRecommendations = new List<string>
                {
                    "Implement multi-factor authentication",
                    "Regular security audits",
                    "Update security policies"
                },
                EventTypeCounts = new Dictionary<string, int>()
            };

            _logger.LogInformation("Security report generated");
            return await Task.FromResult(report);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Security report generation failed");
            throw;
        }
    }

    #endregion

    #region 🔐 Password Security

    /// <summary>
    /// Şifre güvenliği kontrol eder
    /// </summary>
    public async Task<PasswordSecurityResult> ValidatePasswordSecurityAsync(string password)
    {
        var result = new PasswordSecurityResult();
        var issues = new List<string>();
        var recommendations = new List<string>();
        var strengthScore = 0;

        try
        {
            // Uzunluk kontrolü
            if (password.Length < 8)
            {
                issues.Add("Password must be at least 8 characters long");
            }
            else
            {
                strengthScore += 20;
            }

            // Büyük harf kontrolü
            if (!password.Any(char.IsUpper))
            {
                issues.Add("Password must contain at least one uppercase letter");
            }
            else
            {
                strengthScore += 20;
            }

            // Küçük harf kontrolü
            if (!password.Any(char.IsLower))
            {
                issues.Add("Password must contain at least one lowercase letter");
            }
            else
            {
                strengthScore += 20;
            }

            // Rakam kontrolü
            if (!password.Any(char.IsDigit))
            {
                issues.Add("Password must contain at least one digit");
            }
            else
            {
                strengthScore += 20;
            }

            // Özel karakter kontrolü
            if (!password.Any(c => !char.IsLetterOrDigit(c)))
            {
                issues.Add("Password must contain at least one special character");
            }
            else
            {
                strengthScore += 20;
            }

            result.IsSecure = issues.Count == 0;
            result.Issues = issues;
            result.StrengthScore = strengthScore;
            result.Recommendations = recommendations;

            _logger.LogDebug("Password security validation completed. Score: {Score}", strengthScore);
            return await Task.FromResult(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Password security validation failed");
            result.IsSecure = false;
            result.Issues.Add("Password validation failed");
            return result;
        }
    }

    /// <summary>
    /// Şifre hash'ler
    /// </summary>
    public async Task<string> HashPasswordAsync(string password)
    {
        try
        {
            using var rng = RandomNumberGenerator.Create();
            var salt = new byte[32];
            rng.GetBytes(salt);

            using var pbkdf2 = new Rfc2898DeriveBytes(password, salt, 100000, HashAlgorithmName.SHA256);
            var hash = pbkdf2.GetBytes(32);

            var result = Convert.ToBase64String(salt) + ":" + Convert.ToBase64String(hash);
            
            _logger.LogDebug("Password hashed successfully");
            return await Task.FromResult(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Password hashing failed");
            throw;
        }
    }

    /// <summary>
    /// Şifre doğrular
    /// </summary>
    public async Task<bool> VerifyPasswordAsync(string password, string hash)
    {
        try
        {
            var parts = hash.Split(':');
            if (parts.Length != 2)
            {
                return false;
            }

            var salt = Convert.FromBase64String(parts[0]);
            var storedHash = Convert.FromBase64String(parts[1]);

            using var pbkdf2 = new Rfc2898DeriveBytes(password, salt, 100000, HashAlgorithmName.SHA256);
            var computedHash = pbkdf2.GetBytes(32);

            var isValid = computedHash.SequenceEqual(storedHash);
            
            _logger.LogDebug("Password verification completed. Valid: {IsValid}", isValid);
            return await Task.FromResult(isValid);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Password verification failed");
            return false;
        }
    }

    /// <summary>
    /// Şifre sıfırlama token'ı oluşturur
    /// </summary>
    public async Task<string> GeneratePasswordResetTokenAsync(int userId)
    {
        try
        {
            var token = Guid.NewGuid().ToString();
            var cacheKey = $"password_reset_{userId}";
            
            await _cacheService.SetAsync(cacheKey, token, TimeSpan.FromHours(1));
            
            _logger.LogInformation("Password reset token generated for user: {UserId}", userId);
            return await Task.FromResult(token);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Password reset token generation failed");
            throw;
        }
    }

    #endregion

    #region 🚨 Threat Detection

    /// <summary>
    /// SQL Injection tespit eder
    /// </summary>
    public Task<bool> DetectSqlInjectionAsync(string input)
    {
        try
        {
            var sqlPatterns = new[]
            {
                @"(\b(SELECT|INSERT|UPDATE|DELETE|DROP|CREATE|ALTER|EXEC|UNION)\b)",
                @"(\b(OR|AND)\b.*\b(OR|AND)\b)",
                @"(--|#|\/\*|\*\/)",
                @"(\b(SCRIPT|JAVASCRIPT|VBSCRIPT)\b)"
            };

            foreach (var pattern in sqlPatterns)
            {
                if (Regex.IsMatch(input, pattern, RegexOptions.IgnoreCase))
                {
                    _logger.LogWarning("SQL injection attempt detected: {Input}", input);
                    return Task.FromResult(true);
                }
            }

            return Task.FromResult(false);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "SQL injection detection failed");
            return Task.FromResult(false);
        }
    }

    /// <summary>
    /// XSS saldırısı tespit eder
    /// </summary>
    public Task<bool> DetectXssAttackAsync(string input)
    {
        try
        {
            var xssPatterns = new[]
            {
                @"<script[^>]*>.*?</script>",
                @"javascript:",
                @"on\w+\s*=",
                @"<iframe[^>]*>",
                @"<object[^>]*>",
                @"<embed[^>]*>"
            };

            foreach (var pattern in xssPatterns)
            {
                if (Regex.IsMatch(input, pattern, RegexOptions.IgnoreCase))
                {
                    _logger.LogWarning("XSS attack attempt detected: {Input}", input);
                    return Task.FromResult(true);
                }
            }

            return Task.FromResult(false);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "XSS detection failed");
            return Task.FromResult(false);
        }
    }

    /// <summary>
    /// CSRF token doğrular
    /// </summary>
    public async Task<bool> ValidateCsrfTokenAsync(string token)
    {
        try
        {
            // Gerçek implementasyonda session'dan token kontrolü yapılmalı
            _logger.LogDebug("CSRF token validation attempted");
            return await Task.FromResult(!string.IsNullOrEmpty(token));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "CSRF token validation failed");
            return false;
        }
    }

    /// <summary>
    /// Rate limiting kontrol eder
    /// </summary>
    public async Task<bool> CheckRateLimitAsync(string identifier, string action)
    {
        try
        {
            var cacheKey = $"rate_limit_{identifier}_{action}";
            var attempts = await _cacheService.GetAsync<int?>(cacheKey) ?? 0;

            var maxAttempts = action switch
            {
                "login" => 5,
                "password_reset" => 3,
                "api_call" => 100,
                _ => 10
            };

            if (attempts >= maxAttempts)
            {
                _logger.LogWarning("Rate limit exceeded for {Identifier}, action {Action}", identifier, action);
                return true;
            }

            await _cacheService.SetAsync(cacheKey, attempts + 1, TimeSpan.FromMinutes(15));
            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Rate limit check failed");
            return false;
        }
    }

    #endregion

    #region 🔧 Helper Methods

    private async Task<bool> CheckUserRoleFromDatabaseAsync(int userId, string role)
    {
        // Gerçek implementasyonda database'den role kontrolü yapılmalı
        await Task.Delay(10);
        return true;
    }

    private async Task<bool> CheckUserPermissionFromDatabaseAsync(int userId, string permission)
    {
        // Gerçek implementasyonda database'den permission kontrolü yapılmalı
        await Task.Delay(10);
        return true;
    }

    private string MaskEmail(string email)
    {
        if (string.IsNullOrEmpty(email) || !email.Contains("@"))
            return "***@***.***";

        var parts = email.Split('@');
        var username = parts[0];
        var domain = parts[1];

        var maskedUsername = username.Length > 2 
            ? username[0] + new string('*', username.Length - 2) + username[^1]
            : "**";

        return $"{maskedUsername}@{domain}";
    }

    private string MaskPhone(string phone)
    {
        if (string.IsNullOrEmpty(phone))
            return "*** *** ** **";

        var digits = new string(phone.Where(char.IsDigit).ToArray());
        if (digits.Length < 10)
            return "*** *** ** **";

        return $"*** *** {digits[^4..^2]} {digits[^2..]}";
    }

    private string MaskTcKimlik(string tc)
    {
        if (string.IsNullOrEmpty(tc) || tc.Length != 11)
            return "*** *** ****";

        return $"*** *** {tc[^4..]}";
    }

    private string MaskCreditCard(string card)
    {
        if (string.IsNullOrEmpty(card))
            return "**** **** **** ****";

        var digits = new string(card.Where(char.IsDigit).ToArray());
        if (digits.Length < 16)
            return "**** **** **** ****";

        return $"**** **** **** {digits[^4..]}";
    }

    private string MaskGeneric(string data)
    {
        if (string.IsNullOrEmpty(data))
            return "***";

        return data.Length > 4 
            ? data[..2] + new string('*', data.Length - 4) + data[^2..]
            : "***";
    }

    #endregion
}
