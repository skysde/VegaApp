using FluentValidation;
using RehabilitasyonRandevuSistemi.Models.ViewModels;
using RehabilitasyonRandevuSistemi.Models.Enums;

namespace RehabilitasyonRandevuSistemi.Validators;

/// <summary>
/// 🔒 Enhanced Randevu Validator - Senior Developer Security Standard
/// </summary>
public class EnhancedRandevuValidator : AbstractValidator<RandevuViewModel>
{
    public EnhancedRandevuValidator()
    {
        // Danışan validasyonu
        RuleFor(x => x.DanisanId)
            .GreaterThan(0).WithMessage("Geçerli bir danışan seçiniz.")
            .When(x => !x.GrupSeansiMi);

        // Terapist validasyonu
        RuleFor(x => x.TerapistId)
            .GreaterThan(0).WithMessage("Geçerli bir terapist seçiniz.");

        // Uzmanlık alanı validasyonu
        RuleFor(x => x.UzmanlikAlaniKategorisiId)
            .GreaterThan(0).WithMessage("Uzmanlık alanı belirtilmelidir.");

        // Başlangıç zamanı validasyonu
        RuleFor(x => x.Baslangic)
            .NotEmpty().WithMessage("Başlangıç zamanı zorunludur.");
            // ✅ GEÇMİŞ TARİH KISITLAMASI KALDIRILDI - Sistem geçmiş tarihli randevuları destekliyor
            // ✅ ÇALIŞMA SAATLERİ KISITLAMASI KALDIRILDI - Sistem 24 saat randevu destekliyor

        // Bitiş zamanı validasyonu
        RuleFor(x => x.Bitis)
            .NotEmpty().WithMessage("Bitiş zamanı zorunludur.")
            .GreaterThan(x => x.Baslangic).WithMessage("Bitiş zamanı başlangıç zamanından sonra olmalıdır.")
            .Must(BeValidDuration).WithMessage("Randevu süresi 15-480 dakika arasında olmalıdır.");

        // Grup seansı validasyonu
        RuleFor(x => x.MaksimumKatilimci)
            .InclusiveBetween(2, 50).WithMessage("Maksimum katılımcı sayısı 2-50 arasında olmalıdır.")
            .When(x => x.GrupSeansiMi);


        // Ücret validasyonu
        RuleFor(x => x.Ucret)
            .GreaterThan(0).WithMessage("Ücret 0'dan büyük olmalıdır.")
            .LessThanOrEqualTo(10000).WithMessage("Ücret 10.000 TL'den fazla olamaz.")
            .When(x => x.Ucret.HasValue);

        // Not validasyonu
        RuleFor(x => x.Not)
            .MaximumLength(1000).WithMessage("Sekreter ön-kayıt notu 1000 karakteri aşamaz.")
            .Must(NotContainScripts).WithMessage("Geçersiz karakterler tespit edildi.")
            .When(x => !string.IsNullOrEmpty(x.Not));

        // Durum validasyonu - artık zorunlu değil, varsayılan Planlandi
        RuleFor(x => x.RandevuDurumu)
            .IsInEnum().WithMessage("Geçerli bir durum seçiniz.")
            .When(x => x.RandevuDurumu != Models.Enums.RandevuDurumu.Planlandi);

        // İptal nedeni validasyonu
        RuleFor(x => x.IptalNedeni)
            .NotEmpty().WithMessage("İptal nedeni belirtilmelidir.")
            .MaximumLength(250).WithMessage("İptal nedeni 250 karakterden fazla olamaz.")
            .When(x => x.RandevuDurumu == Models.Enums.RandevuDurumu.Iptal);

        // XSS koruması
        RuleFor(x => x.Not)
            .Must(NotContainScripts).WithMessage("Geçersiz karakterler tespit edildi.")
            .When(x => !string.IsNullOrEmpty(x.Not));

        RuleFor(x => x.IptalNedeni)
            .Must(NotContainScripts).WithMessage("Geçersiz karakterler tespit edildi.")
            .When(x => !string.IsNullOrEmpty(x.IptalNedeni));
    }

    // ❌ KALDIRILDI: BeInFuture metodu artık kullanılmıyor
    // Sistem geçmiş tarihli randevuları destekliyor

    // ❌ KALDIRILDI: BeInWorkingHours metodu artık kullanılmıyor
    // Sistem 24 saat randevu destekliyor, çalışma saatleri kısıtlaması yok

    /// <summary>
    /// Geçerli süre kontrolü (15-480 dakika)
    /// </summary>
    private bool BeValidDuration(RandevuViewModel randevu, DateTime bitis)
    {
        if (randevu.Baslangic == default) return false;
        
        var duration = bitis - randevu.Baslangic;
        return duration.TotalMinutes >= 15 && duration.TotalMinutes <= 480;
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
