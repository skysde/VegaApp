using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Http;

namespace RehabilitasyonRandevuSistemi.Helpers;

/// <summary>
/// 🔒 Basit güvenlik yardımcı sınıfı
/// </summary>
public static class SecurityHelper
{
    /// <summary>
    /// Email formatını kontrol et
    /// </summary>
    public static bool IsValidEmail(string email)
    {
        if (string.IsNullOrEmpty(email))
            return false;

        try
        {
            var emailRegex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
            return emailRegex.IsMatch(email);
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// Telefon numarası formatını kontrol et
    /// </summary>
    public static bool IsValidPhoneNumber(string phone)
    {
        if (string.IsNullOrEmpty(phone))
            return false;

        // Türkiye telefon numarası formatı: 05XX XXX XX XX
        var phoneRegex = new Regex(@"^05[0-9]{2}\s?[0-9]{3}\s?[0-9]{2}\s?[0-9]{2}$");
        return phoneRegex.IsMatch(phone.Replace(" ", ""));
    }

    /// <summary>
    /// Güçlü şifre kontrolü
    /// </summary>
    public static bool IsStrongPassword(string password)
    {
        if (string.IsNullOrEmpty(password) || password.Length < 8)
            return false;

        var hasDigit = password.Any(char.IsDigit);
        var hasLower = password.Any(char.IsLower);
        var hasUpper = password.Any(char.IsUpper);
        var hasSpecial = password.Any(c => !char.IsLetterOrDigit(c));

        return hasDigit && hasLower && hasUpper && hasSpecial;
    }

    /// <summary>
    /// Dosya uzantısını kontrol et
    /// </summary>
    public static bool IsAllowedFileExtension(string fileName, string[] allowedExtensions)
    {
        if (string.IsNullOrEmpty(fileName))
            return false;

        var extension = Path.GetExtension(fileName).ToLowerInvariant();
        return allowedExtensions.Contains(extension);
    }

    /// <summary>
    /// Dosya boyutunu kontrol et
    /// </summary>
    public static bool IsValidFileSize(long fileSize, long maxSizeInBytes)
    {
        return fileSize > 0 && fileSize <= maxSizeInBytes;
    }

    /// <summary>
    /// Güvenli dosya adı oluştur
    /// </summary>
    public static string GenerateSafeFileName(string originalFileName)
    {
        if (string.IsNullOrEmpty(originalFileName))
            return string.Empty;

        var extension = Path.GetExtension(originalFileName);
        var nameWithoutExtension = Path.GetFileNameWithoutExtension(originalFileName);
        
        // Sadece alfanumerik karakterler ve tire/alt çizgi
        var safeName = Regex.Replace(nameWithoutExtension, @"[^a-zA-Z0-9\-_]", "_");
        
        // Maksimum uzunluk kontrolü
        if (safeName.Length > 50)
            safeName = safeName.Substring(0, 50);

        return $"{safeName}_{DateTime.Now:yyyyMMdd_HHmmss}{extension}";
    }
} 