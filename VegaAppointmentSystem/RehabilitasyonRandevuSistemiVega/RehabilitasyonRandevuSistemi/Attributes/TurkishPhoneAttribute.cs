using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace RehabilitasyonRandevuSistemi.Attributes;

/// <summary>
/// 📱 Türk telefon numarası validasyonu için custom attribute
/// </summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
public class TurkishPhoneAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value == null || string.IsNullOrEmpty(value.ToString()))
        {
            return ValidationResult.Success; // Null değerler için geçerli
        }

        var phone = value.ToString()!.Trim();

        // Boşluk, tire, parantez gibi karakterleri temizle
        phone = Regex.Replace(phone, @"[\s\-\(\)]", "");

        // Türk telefon numarası formatları:
        // 5XX XXX XX XX (başında 0 olmadan)
        // 0 5XX XXX XX XX (başında 0 ile)
        // +90 5XX XXX XX XX (uluslararası format)

        // Uluslararası format kontrolü
        if (phone.StartsWith("+90"))
        {
            phone = phone.Substring(3);
        }

        // Başında 0 varsa kaldır
        if (phone.StartsWith("0"))
        {
            phone = phone.Substring(1);
        }

        // Sadece rakam kontrolü
        if (!phone.All(char.IsDigit))
        {
            return new ValidationResult(ErrorMessage ?? "Telefon numarası sadece rakam içermelidir.");
        }

        // Uzunluk kontrolü (10 hane)
        if (phone.Length != 10)
        {
            return new ValidationResult(ErrorMessage ?? "Telefon numarası 10 haneli olmalıdır.");
        }

        // İlk hane 5 olmalı (mobil numara)
        if (phone[0] != '5')
        {
            return new ValidationResult(ErrorMessage ?? "Telefon numarası 5 ile başlamalıdır.");
        }

        // İkinci hane 0-9 arasında olmalı
        if (phone[1] < '0' || phone[1] > '9')
        {
            return new ValidationResult(ErrorMessage ?? "Geçersiz telefon numarası formatı.");
        }

        return ValidationResult.Success;
    }
}