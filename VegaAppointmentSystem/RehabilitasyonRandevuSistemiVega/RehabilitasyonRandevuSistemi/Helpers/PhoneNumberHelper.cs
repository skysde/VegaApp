using System.Text.RegularExpressions;

namespace RehabilitasyonRandevuSistemi.Helpers;

/// <summary>
/// 📞 Telefon numarası formatlama ve doğrulama helper'ı
/// </summary>
public static class PhoneNumberHelper
{
    /// <summary>
    /// Türk telefon numarasını formatlar
    /// </summary>
    /// <param name="phoneNumber">Formatlanacak telefon numarası</param>
    /// <returns>Formatlanmış telefon numarası</returns>
    public static string FormatTurkishPhone(string? phoneNumber)
    {
        if (string.IsNullOrEmpty(phoneNumber))
            return "-";

        // Tüm boşluk ve tire karakterlerini temizle
        var cleanPhone = new string(phoneNumber.Where(char.IsDigit).ToArray());

        // 10 haneli telefon numarası (5XXXXXXXXX)
        if (cleanPhone.Length == 10 && cleanPhone.StartsWith("5"))
        {
            return $"0{cleanPhone.Substring(0, 3)} {cleanPhone.Substring(3, 3)} {cleanPhone.Substring(6, 2)} {cleanPhone.Substring(8, 2)}";
        }
        // 11 haneli telefon numarası (05XXXXXXXXX)
        else if (cleanPhone.Length == 11 && cleanPhone.StartsWith("05"))
        {
            return $"{cleanPhone.Substring(0, 4)} {cleanPhone.Substring(4, 3)} {cleanPhone.Substring(7, 2)} {cleanPhone.Substring(9, 2)}";
        }

        // Biçimlendirilemiyorsa olduğu gibi döndür
        return phoneNumber;
    }

    /// <summary>
    /// Telefon numarasının geçerli olup olmadığını kontrol eder
    /// </summary>
    /// <param name="phoneNumber">Kontrol edilecek telefon numarası</param>
    /// <returns>Geçerli ise true</returns>
    public static bool IsValidTurkishPhone(string? phoneNumber)
    {
        if (string.IsNullOrEmpty(phoneNumber))
            return false;

        var cleanPhone = new string(phoneNumber.Where(char.IsDigit).ToArray());
        
        // 10 haneli (5XXXXXXXXX) veya 11 haneli (05XXXXXXXXX) olmalı
        return (cleanPhone.Length == 10 && cleanPhone.StartsWith("5")) ||
               (cleanPhone.Length == 11 && cleanPhone.StartsWith("05"));
    }

    /// <summary>
    /// Telefon numarasını temizler (sadece rakamlar)
    /// </summary>
    /// <param name="phoneNumber">Temizlenecek telefon numarası</param>
    /// <returns>Temizlenmiş telefon numarası</returns>
    public static string CleanPhoneNumber(string? phoneNumber)
    {
        if (string.IsNullOrEmpty(phoneNumber))
            return string.Empty;

        return new string(phoneNumber.Where(char.IsDigit).ToArray());
    }

    /// <summary>
    /// Telefon numarasını maskeler (güvenlik için)
    /// </summary>
    /// <param name="phoneNumber">Maskelenecek telefon numarası</param>
    /// <returns>Maskelenmiş telefon numarası</returns>
    public static string MaskPhoneNumber(string? phoneNumber)
    {
        if (string.IsNullOrEmpty(phoneNumber))
            return "-";

        var cleanPhone = CleanPhoneNumber(phoneNumber);
        
        if (cleanPhone.Length >= 6)
        {
            var start = cleanPhone.Substring(0, 3);
            var end = cleanPhone.Substring(cleanPhone.Length - 2);
            var middle = new string('*', cleanPhone.Length - 5);
            return $"{start}{middle}{end}";
        }

        return "***";
    }
}
