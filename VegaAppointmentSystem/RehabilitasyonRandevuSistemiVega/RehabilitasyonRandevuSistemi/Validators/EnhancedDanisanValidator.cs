using FluentValidation;
using RehabilitasyonRandevuSistemi.Models;
using RehabilitasyonRandevuSistemi.Models.Enums;
using RehabilitasyonRandevuSistemi.Models.ViewModels;

namespace RehabilitasyonRandevuSistemi.Validators;

/// <summary>
/// 🔒 Enhanced Danışan Validator - Senior Developer Security Standard
/// </summary>
public class EnhancedDanisanValidator : AbstractValidator<DanisanViewModel>
{
    public EnhancedDanisanValidator()
    {
        // Ad Soyad validasyonu
        RuleFor(x => x.AdSoyad)
            .NotEmpty().WithMessage("Ad Soyad zorunludur.")
            .Length(2, 100).WithMessage("Ad Soyad 2-100 karakter arasında olmalıdır.")
            .Matches(@"^[a-zA-ZçÇğĞıİöÖşŞüÜ\s]+$").WithMessage("Ad Soyad sadece harf ve boşluk içerebilir.")
            .Must(BeValidName).WithMessage("Geçersiz ad soyad formatı.");

        // Doğum tarihi validasyonu
        RuleFor(x => x.DogumTarihi)
            .NotEmpty().WithMessage("Doğum tarihi zorunludur.")
            .LessThan(DateTime.Today).WithMessage("Doğum tarihi bugünden önce olmalıdır.")
            .GreaterThan(DateTime.Today.AddYears(-120)).WithMessage("Geçersiz doğum tarihi.");

        // Cinsiyet validasyonu
        RuleFor(x => x.Cinsiyet)
            .IsInEnum().WithMessage("Geçerli bir cinsiyet seçiniz.");

        // TC Kimlik No validasyonu
        RuleFor(x => x.TcKimlikNo)
            .Must(BeValidTcKimlikNo).WithMessage("Geçersiz TC Kimlik No.")
            .When(x => !string.IsNullOrEmpty(x.TcKimlikNo));

        // Telefon validasyonu
        RuleFor(x => x.Telefon)
            .Must(BeValidPhoneNumber).WithMessage("Geçersiz telefon numarası.")
            .When(x => !string.IsNullOrEmpty(x.Telefon));

        // Email validasyonu
        RuleFor(x => x.Email)
            .EmailAddress().WithMessage("Geçerli bir e-posta adresi giriniz.")
            .When(x => !string.IsNullOrEmpty(x.Email));


        // Engel oranı validasyonu
        RuleFor(x => x.EngelOrani)
            .InclusiveBetween(0, 100).WithMessage("Engel oranı 0-100 arasında olmalıdır.")
            .When(x => x.EngelOrani.HasValue);

        // Adres validasyonu
        RuleFor(x => x.Adres)
            .MaximumLength(500).WithMessage("Adres 500 karakterden fazla olamaz.")
            .When(x => !string.IsNullOrEmpty(x.Adres));

        // Not validasyonu
        RuleFor(x => x.Not)
            .MaximumLength(1000).WithMessage("Not 1000 karakterden fazla olamaz.")
            .When(x => !string.IsNullOrEmpty(x.Not));

        // XSS koruması
        RuleFor(x => x.AdSoyad)
            .Must(NotContainScripts).WithMessage("Geçersiz karakterler tespit edildi.");

        RuleFor(x => x.Not)
            .Must(NotContainScripts).WithMessage("Geçersiz karakterler tespit edildi.")
            .When(x => !string.IsNullOrEmpty(x.Not));
    }

    /// <summary>
    /// Ad soyad format kontrolü
    /// </summary>
    private bool BeValidName(string name)
    {
        if (string.IsNullOrWhiteSpace(name)) return false;
        
        // En az 2 kelime olmalı
        var words = name.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (words.Length < 2) return false;

        // Her kelime en az 2 karakter olmalı
        return words.All(word => word.Length >= 2);
    }

    /// <summary>
    /// TC Kimlik No algoritması kontrolü
    /// </summary>
    private bool BeValidTcKimlikNo(string? tcKimlikNo)
    {
        if (string.IsNullOrEmpty(tcKimlikNo)) return true;

        if (tcKimlikNo.Length != 11 || !tcKimlikNo.All(char.IsDigit))
            return false;

        if (tcKimlikNo[0] == '0')
            return false;

        var digits = tcKimlikNo.Select(x => int.Parse(x.ToString())).ToArray();

        var oddSum = digits[0] + digits[2] + digits[4] + digits[6] + digits[8];
        var evenSum = digits[1] + digits[3] + digits[5] + digits[7];

        if ((oddSum * 7 - evenSum) % 10 != digits[9])
            return false;

        var sum = digits.Take(10).Sum();
        return sum % 10 == digits[10];
    }

    /// <summary>
    /// Telefon numarası format kontrolü
    /// </summary>
    private bool BeValidPhoneNumber(string? phone)
    {
        if (string.IsNullOrEmpty(phone)) return true;

        // Türkiye telefon numarası formatları
        var patterns = new[]
        {
            @"^0[5][0-9]{9}$", // 05xxxxxxxxx
            @"^\+90[5][0-9]{9}$", // +905xxxxxxxxx
            @"^90[5][0-9]{9}$" // 905xxxxxxxxx
        };

        return patterns.Any(pattern => System.Text.RegularExpressions.Regex.IsMatch(phone, pattern));
    }

    /// <summary>
    /// XSS koruması
    /// </summary>
    private bool NotContainScripts(string? input)
    {
        if (string.IsNullOrEmpty(input)) return true;

        var dangerousPatterns = new[]
        {
            @"<script",
            @"javascript:",
            @"on\w+\s*=",
            @"<iframe",
            @"<object",
            @"<embed",
            @"<link",
            @"<meta"
        };

        return !dangerousPatterns.Any(pattern => 
            System.Text.RegularExpressions.Regex.IsMatch(input, pattern, 
                System.Text.RegularExpressions.RegexOptions.IgnoreCase));
    }

}
