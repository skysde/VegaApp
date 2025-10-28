using System.ComponentModel.DataAnnotations;

namespace RehabilitasyonRandevuSistemi.Attributes;

/// <summary>
/// 📅 Geçmiş tarih validasyonu
/// </summary>
public class PastDateAttribute : ValidationAttribute
{
    public override bool IsValid(object? value)
    {
        if (value == null) return true; // Null değerler geçerli (Required attribute ile kontrol edilir)
        
        if (value is DateTime date)
        {
            return date <= DateTime.Today;
        }
        
        return false;
    }

    public override string FormatErrorMessage(string name)
    {
        return $"{name} geçmişte bir tarih olmalıdır.";
    }
}
