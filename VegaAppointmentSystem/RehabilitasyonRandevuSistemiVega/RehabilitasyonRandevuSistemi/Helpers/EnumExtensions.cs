using System;
using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace RehabilitasyonRandevuSistemi.Helpers
{
    public static class EnumExtensions
    {
        /// <summary>
        /// Enum sabitinin üzerinde tanımlı olan [Display(Name = "...")] değerini döner.
        /// Tanımlı değilse enum sabitinin adını döner.
        /// </summary>
        public static string GetDisplayName(this Enum enumValue)
        {
            if (enumValue == null)
                return string.Empty;
                
            var memberInfo = enumValue.GetType().GetMember(enumValue.ToString());
            if (memberInfo.Length > 0)
            {
                var displayAttribute = memberInfo[0].GetCustomAttribute<DisplayAttribute>();
                if (displayAttribute?.Name != null)
                {
                    return displayAttribute.Name;
                }
            }
            return enumValue.ToString() ?? string.Empty;
        }
    }
}
