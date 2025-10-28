using System;

namespace RehabilitasyonRandevuSistemi.Helpers;

/// <summary>
/// 🌍 Timezone işlemleri için yardımcı sınıf
/// </summary>
public static class TimezoneHelper
{
    /// <summary>
    /// Türkiye timezone'u
    /// </summary>
    public static readonly TimeZoneInfo TurkeyTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Turkey Standard Time");
    
    /// <summary>
    /// UTC'den Türkiye timezone'una çevir
    /// </summary>
    /// <param name="utcDateTime">UTC DateTime</param>
    /// <returns>Türkiye timezone'unda DateTime</returns>
    public static DateTime ConvertFromUtc(DateTime utcDateTime)
    {
        if (utcDateTime.Kind == DateTimeKind.Utc)
        {
            return TimeZoneInfo.ConvertTimeFromUtc(utcDateTime, TurkeyTimeZone);
        }
        return utcDateTime;
    }
    
    /// <summary>
    /// Türkiye timezone'undan UTC'ye çevir
    /// </summary>
    /// <param name="localDateTime">Local DateTime</param>
    /// <returns>UTC DateTime</returns>
    public static DateTime ConvertToUtc(DateTime localDateTime)
    {
        if (localDateTime.Kind == DateTimeKind.Unspecified)
        {
            return TimeZoneInfo.ConvertTimeToUtc(localDateTime, TurkeyTimeZone);
        }
        return localDateTime.ToUniversalTime();
    }
    
    /// <summary>
    /// Şu anki Türkiye saati
    /// </summary>
    /// <returns>Türkiye timezone'unda DateTime</returns>
    public static DateTime Now => ConvertFromUtc(DateTime.UtcNow);
    
    /// <summary>
    /// Bugünün başlangıcı (00:00:00) Türkiye timezone'unda
    /// </summary>
    /// <returns>Türkiye timezone'unda bugünün başlangıcı</returns>
    public static DateTime Today => Now.Date;
    
    /// <summary>
    /// Timezone offset'ini dakika cinsinden döndür
    /// </summary>
    /// <returns>Timezone offset (dakika)</returns>
    public static int GetTimezoneOffsetMinutes()
    {
        return (int)TurkeyTimeZone.GetUtcOffset(Now).TotalMinutes;
    }
    
    /// <summary>
    /// Timezone offset'ini saat cinsinden döndür
    /// </summary>
    /// <returns>Timezone offset (saat)</returns>
    public static double GetTimezoneOffsetHours()
    {
        return TurkeyTimeZone.GetUtcOffset(Now).TotalHours;
    }
}
