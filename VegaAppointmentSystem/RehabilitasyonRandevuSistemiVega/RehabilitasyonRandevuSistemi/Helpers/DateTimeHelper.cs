using System;

namespace RehabilitasyonRandevuSistemi.Helpers;

/// <summary>
/// 🌍 DateTime timezone yönetimi için helper sınıfı
/// </summary>
public static class DateTimeHelper
{
    /// <summary>
    /// Türkiye timezone'u
    /// </summary>
    private static readonly TimeZoneInfo TurkeyTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Turkey Standard Time");

    /// <summary>
    /// Şu anki UTC zamanını Türkiye saatine çevirir
    /// </summary>
    public static DateTime Now => TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, TurkeyTimeZone);

    /// <summary>
    /// Şu anki UTC tarihini Türkiye tarihine çevirir (sadece tarih kısmı)
    /// </summary>
    public static DateTime Today => Now.Date;

    /// <summary>
    /// UTC DateTime'ı Türkiye saatine çevirir
    /// </summary>
    public static DateTime ToTurkeyTime(DateTime utcDateTime)
    {
        return TimeZoneInfo.ConvertTimeFromUtc(utcDateTime, TurkeyTimeZone);
    }

    /// <summary>
    /// Türkiye saatini UTC'ye çevirir
    /// </summary>
    public static DateTime ToUtc(DateTime turkeyDateTime)
    {
        return TimeZoneInfo.ConvertTimeToUtc(turkeyDateTime, TurkeyTimeZone);
    }

    /// <summary>
    /// DateTime'ı veritabanına kaydetmek için UTC'ye çevirir
    /// </summary>
    public static DateTime ToUtcForDatabase(DateTime localDateTime)
    {
        // Eğer DateTime zaten UTC ise, olduğu gibi döndür
        if (localDateTime.Kind == DateTimeKind.Utc)
            return localDateTime;

        // Eğer DateTime Türkiye saatinde ise, UTC'ye çevir
        if (localDateTime.Kind == DateTimeKind.Local || localDateTime.Kind == DateTimeKind.Unspecified)
            return ToUtc(localDateTime);

        return localDateTime;
    }

    /// <summary>
    /// Veritabanından gelen UTC DateTime'ı Türkiye saatine çevirir
    /// </summary>
    public static DateTime FromUtcToTurkey(DateTime utcDateTime)
    {
        return ToTurkeyTime(utcDateTime);
    }

    /// <summary>
    /// İki tarih arasındaki gün sayısını hesaplar
    /// </summary>
    public static int DaysBetween(DateTime startDate, DateTime endDate)
    {
        return (int)(endDate.Date - startDate.Date).TotalDays;
    }

    /// <summary>
    /// Tarih aralığı string'ini parse eder (örn: "2024-01-15" - "2024-01-20")
    /// </summary>
    public static (DateTime start, DateTime end) ParseDateRange(string dateRange)
    {
        if (string.IsNullOrEmpty(dateRange))
            throw new ArgumentException("Date range cannot be null or empty");

        var parts = dateRange.Split(" - ");
        if (parts.Length != 2)
            throw new ArgumentException("Invalid date range format. Expected: 'YYYY-MM-DD - YYYY-MM-DD'");

        var startDate = DateTime.Parse(parts[0].Trim());
        var endDate = DateTime.Parse(parts[1].Trim());

        return (startDate, endDate);
    }

    /// <summary>
    /// Haftanın başlangıç ve bitiş tarihlerini hesaplar
    /// </summary>
    public static (DateTime start, DateTime end) GetWeekRange(DateTime date)
    {
        var startOfWeek = date.Date.AddDays(-(int)date.DayOfWeek);
        var endOfWeek = startOfWeek.AddDays(6);
        return (startOfWeek, endOfWeek);
    }

    /// <summary>
    /// Ayın başlangıç ve bitiş tarihlerini hesaplar
    /// </summary>
    public static (DateTime start, DateTime end) GetMonthRange(DateTime date)
    {
        var startOfMonth = new DateTime(date.Year, date.Month, 1);
        var endOfMonth = startOfMonth.AddMonths(1).AddDays(-1);
        return (startOfMonth, endOfMonth);
    }
}
