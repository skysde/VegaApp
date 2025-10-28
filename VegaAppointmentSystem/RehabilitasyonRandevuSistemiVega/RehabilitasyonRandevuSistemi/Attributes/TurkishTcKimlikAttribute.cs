using System.ComponentModel.DataAnnotations;

namespace RehabilitasyonRandevuSistemi.Attributes;

/// <summary>
/// 🆔 Türk TC Kimlik No validasyonu için custom attribute
/// </summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
public class TurkishTcKimlikAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value == null || string.IsNullOrEmpty(value.ToString()))
        {
            return ValidationResult.Success; // Null değerler için geçerli
        }

        var tcKimlikNo = value.ToString()!;

        // Temel format kontrolü
        if (tcKimlikNo.Length != 11 || !tcKimlikNo.All(char.IsDigit))
        {
            return new ValidationResult(ErrorMessage ?? "TC Kimlik No 11 haneli sayı olmalıdır.");
        }

        // İlk hane 0 olamaz
        if (tcKimlikNo[0] == '0')
        {
            return new ValidationResult(ErrorMessage ?? "TC Kimlik No 0 ile başlayamaz.");
        }

        // TC Kimlik algoritması kontrolü
        var digits = tcKimlikNo.Select(x => int.Parse(x.ToString())).ToArray();

        // 10. hane kontrolü: (1+3+5+7+9)*7 - (2+4+6+8) mod 10
        var oddSum = digits[0] + digits[2] + digits[4] + digits[6] + digits[8];
        var evenSum = digits[1] + digits[3] + digits[5] + digits[7];
        
        if ((oddSum * 7 - evenSum) % 10 != digits[9])
        {
            return new ValidationResult(ErrorMessage ?? "TC Kimlik No geçersiz.");
        }

        // 11. hane kontrolü: İlk 10 hanenin toplamı mod 10
        var sum = digits.Take(10).Sum();
        if (sum % 10 != digits[10])
        {
            return new ValidationResult(ErrorMessage ?? "TC Kimlik No geçersiz.");
        }

        return ValidationResult.Success;
    }
}