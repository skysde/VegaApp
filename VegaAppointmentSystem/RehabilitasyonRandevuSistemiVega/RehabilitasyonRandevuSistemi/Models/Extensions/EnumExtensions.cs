using System.ComponentModel;
using System.Reflection;

namespace RehabilitasyonRandevuSistemi.Models.Extensions;

/// <summary>
/// 🔧 Enum extension metodları
/// </summary>
public static class EnumExtensions
{
    /// <summary>
    /// Enum değerinin DisplayName attribute'unu döndürür
    /// </summary>
    public static string GetDisplayName(this Enum value)
    {
        var field = value.GetType().GetField(value.ToString());
        var attribute = field?.GetCustomAttribute<DisplayNameAttribute>();
        return attribute?.DisplayName ?? value.ToString();
    }
}
