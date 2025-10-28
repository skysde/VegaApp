using System;
using System.Collections.Generic;
using System.Linq;

namespace RehabilitasyonRandevuSistemi.Extensions;

/// <summary>
/// ✅ Validasyon işlemleri için extension methods
/// </summary>
public static class ValidationExtensions
{
    /// <summary>
    /// Geçmiş tarih kontrolü
    /// </summary>
    public static bool IsPastDate(this DateTime date)
    {
        return date < DateTime.Today;
    }

    /// <summary>
    /// Gelecek tarih kontrolü
    /// </summary>
    public static bool IsFutureDate(this DateTime date)
    {
        return date > DateTime.Today;
    }

    /// <summary>
    /// Tarih aralığı geçerli mi kontrol eder
    /// </summary>
    public static bool IsValidDateRange(this DateTime startDate, DateTime endDate)
    {
        return startDate <= endDate;
    }

    /// <summary>
    /// Tarih belirtilen aralıkta mı kontrol eder
    /// </summary>
    public static bool IsInRange(this DateTime date, DateTime startDate, DateTime endDate)
    {
        return date >= startDate && date <= endDate;
    }

    /// <summary>
    /// Hafta sonu kontrolü
    /// </summary>
    public static bool IsWeekend(this DateTime date)
    {
        return date.DayOfWeek == DayOfWeek.Saturday || date.DayOfWeek == DayOfWeek.Sunday;
    }

    /// <summary>
    /// İş günü kontrolü
    /// </summary>
    public static bool IsBusinessDay(this DateTime date)
    {
        return !date.IsWeekend();
    }

    /// <summary>
    /// Saat aralığı geçerli mi kontrol eder
    /// </summary>
    public static bool IsValidTimeRange(this TimeSpan startTime, TimeSpan endTime)
    {
        return startTime < endTime;
    }

    /// <summary>
    /// Saat çalışma saatleri içinde mi kontrol eder
    /// </summary>
    public static bool IsWithinBusinessHours(this TimeSpan time, TimeSpan startHour = default, TimeSpan endHour = default)
    {
        if (startHour == default) startHour = new TimeSpan(9, 0, 0); // 09:00
        if (endHour == default) endHour = new TimeSpan(18, 0, 0); // 18:00
        
        return time >= startHour && time <= endHour;
    }

    /// <summary>
    /// String boş veya null mı kontrol eder
    /// </summary>
    public static bool IsNullOrEmpty(this string value)
    {
        return string.IsNullOrEmpty(value);
    }

    /// <summary>
    /// String boş, null veya sadece boşluk mu kontrol eder
    /// </summary>
    public static bool IsNullOrWhiteSpace(this string value)
    {
        return string.IsNullOrWhiteSpace(value);
    }

    /// <summary>
    /// Pozitif sayı kontrolü
    /// </summary>
    public static bool IsPositive(this decimal value)
    {
        return value > 0;
    }

    /// <summary>
    /// Negatif sayı kontrolü
    /// </summary>
    public static bool IsNegative(this decimal value)
    {
        return value < 0;
    }

    /// <summary>
    /// Sıfır veya pozitif sayı kontrolü
    /// </summary>
    public static bool IsNonNegative(this decimal value)
    {
        return value >= 0;
    }

    /// <summary>
    /// Email formatı kontrolü
    /// </summary>
    public static bool IsValidEmail(this string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return false;

        try
        {
            var addr = new System.Net.Mail.MailAddress(email);
            return addr.Address == email;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// Telefon numarası formatı kontrolü (Türkiye)
    /// </summary>
    public static bool IsValidTurkishPhone(this string phone)
    {
        if (string.IsNullOrWhiteSpace(phone))
            return false;

        // Türkiye telefon numarası formatı: +90XXXXXXXXXX veya 0XXXXXXXXXX
        var cleanPhone = phone.Replace(" ", "").Replace("-", "").Replace("(", "").Replace(")", "");
        
        return cleanPhone.Length == 11 && cleanPhone.StartsWith("0") ||
               cleanPhone.Length == 13 && cleanPhone.StartsWith("+90");
    }

    /// <summary>
    /// TC Kimlik numarası formatı kontrolü
    /// </summary>
    public static bool IsValidTurkishId(this string tcKimlik)
    {
        if (string.IsNullOrWhiteSpace(tcKimlik) || tcKimlik.Length != 11)
            return false;

        // Sadece rakam kontrolü
        if (!tcKimlik.All(char.IsDigit))
            return false;

        // TC Kimlik algoritması kontrolü
        var digits = tcKimlik.Select(c => int.Parse(c.ToString())).ToArray();
        
        // İlk hane 0 olamaz
        if (digits[0] == 0)
            return false;

        // 10. hane kontrolü
        var sum1 = digits[0] + digits[2] + digits[4] + digits[6] + digits[8];
        var sum2 = digits[1] + digits[3] + digits[5] + digits[7];
        var check1 = (sum1 * 7 - sum2) % 10;
        
        if (check1 != digits[9])
            return false;

        // 11. hane kontrolü
        var sumAll = digits.Take(10).Sum();
        var check2 = sumAll % 10;
        
        return check2 == digits[10];
    }

    /// <summary>
    /// Liste boş mu kontrol eder
    /// </summary>
    public static bool IsEmpty<T>(this IEnumerable<T> collection)
    {
        return collection == null || !collection.Any();
    }

    /// <summary>
    /// Liste dolu mu kontrol eder
    /// </summary>
    public static bool IsNotEmpty<T>(this IEnumerable<T> collection)
    {
        return collection != null && collection.Any();
    }
}
