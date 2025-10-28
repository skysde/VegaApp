namespace RehabilitasyonRandevuSistemi.Models.Cache;

/// <summary>
/// 🗄️ Value type'lar için cache wrapper
/// </summary>
/// <typeparam name="T">Cache edilecek value type</typeparam>
public class CachedValue<T>
{
    /// <summary>
    /// Cache edilen değer
    /// </summary>
    public T Value { get; set; }

    /// <summary>
    /// Cache edilme zamanı
    /// </summary>
    public DateTime CachedAt { get; set; }

    /// <summary>
    /// Cache süresi (dakika)
    /// </summary>
    public int DurationMinutes { get; set; }

    /// <summary>
    /// Cache süresi doldu mu?
    /// </summary>
    public bool IsExpired => DateTime.UtcNow > CachedAt.AddMinutes(DurationMinutes);

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="value">Cache edilecek değer</param>
    /// <param name="durationMinutes">Cache süresi (dakika)</param>
    public CachedValue(T value, int durationMinutes = 30)
    {
        Value = value;
        CachedAt = DateTime.UtcNow;
        DurationMinutes = durationMinutes;
    }

    /// <summary>
    /// Implicit conversion
    /// </summary>
    public static implicit operator T(CachedValue<T> cachedValue)
    {
        return cachedValue.Value;
    }
}
