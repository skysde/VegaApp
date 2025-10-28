using FluentValidation;
using RehabilitasyonRandevuSistemi.Models.ViewModels;

namespace RehabilitasyonRandevuSistemi.Validators;

/// <summary>
/// 🔒 Grup Seansı ViewModel Validator - Professional Validation Rules
/// </summary>
public class GrupSeansiViewModelValidator : AbstractValidator<GrupSeansiViewModel>
{
    public GrupSeansiViewModelValidator()
    {
        // Terapist validasyonu
        RuleFor(x => x.TerapistId)
            .GreaterThan(0)
            .WithMessage("Geçerli bir terapist seçiniz.");

        // Uzmanlık alanı validasyonu
        RuleFor(x => x.UzmanlikAlaniKategorisiId)
            .GreaterThan(0)
            .WithMessage("Geçerli bir uzmanlık alanı seçiniz.");

        // Başlangıç zamanı validasyonu
        RuleFor(x => x.Baslangic)
            .NotEmpty()
            .WithMessage("Başlangıç zamanı zorunludur.")
            .Must(BeInFuture)
            .WithMessage("Randevu tarihi gelecekte olmalıdır.")
            .Must(BeInWorkingHours)
            .WithMessage("Randevu çalışma saatleri içinde olmalıdır.");

        // Bitiş zamanı validasyonu
        RuleFor(x => x.Bitis)
            .NotEmpty()
            .WithMessage("Bitiş zamanı zorunludur.")
            .GreaterThan(x => x.Baslangic)
            .WithMessage("Bitiş zamanı başlangıç zamanından sonra olmalıdır.")
            .Must(BeValidDuration)
            .WithMessage("Randevu süresi 15-480 dakika arasında olmalıdır.");

        // Maksimum katılımcı validasyonu
        RuleFor(x => x.MaksimumKatilimci)
            .InclusiveBetween(2, 50)
            .WithMessage("Maksimum katılımcı sayısı 2-50 arasında olmalıdır.");

        // Katılımcı listesi validasyonu
        RuleFor(x => x.Katilimcilar)
            .NotEmpty()
            .WithMessage("En az bir katılımcı seçilmelidir.")
            .Must(HaveMinimumParticipants)
            .WithMessage("En az 2 katılımcı seçilmelidir.")
            .Must(NotExceedMaximumCapacity)
            .WithMessage("Katılımcı sayısı maksimum kapasiteyi aşamaz.")
            .Must(HaveUniqueParticipants)
            .WithMessage("Aynı danışan birden fazla kez seçilemez.");

        // Her katılımcı için validasyon
        RuleForEach(x => x.Katilimcilar)
            .SetValidator(new GrupSeansiKatilimciInputValidator());

        // Not validasyonu
        RuleFor(x => x.Not)
            .MaximumLength(1000)
            .WithMessage("Not en fazla 1000 karakter olabilir.");
    }

    /// <summary>
    /// Gelecek tarih kontrolü
    /// </summary>
    private static bool BeInFuture(DateTime dateTime)
    {
        return dateTime > DateTime.Now;
    }

    /// <summary>
    /// Çalışma saatleri kontrolü (08:00 - 20:00)
    /// </summary>
    private static bool BeInWorkingHours(DateTime dateTime)
    {
        var hour = dateTime.Hour;
        return hour >= 8 && hour <= 20;
    }

    /// <summary>
    /// Geçerli süre kontrolü (15-480 dakika)
    /// </summary>
    private static bool BeValidDuration(GrupSeansiViewModel model, DateTime bitis)
    {
        if (model.Baslangic == default) return false;
        
        var duration = (int)(bitis - model.Baslangic).TotalMinutes;
        return duration >= 15 && duration <= 480;
    }

    /// <summary>
    /// Minimum katılımcı kontrolü
    /// </summary>
    private static bool HaveMinimumParticipants(GrupSeansiViewModel model, List<GrupSeansiKatilimciInput> katilimcilar)
    {
        return katilimcilar != null && katilimcilar.Count >= 2;
    }

    /// <summary>
    /// Maksimum kapasite kontrolü
    /// </summary>
    private static bool NotExceedMaximumCapacity(GrupSeansiViewModel model, List<GrupSeansiKatilimciInput> katilimcilar)
    {
        return katilimcilar == null || katilimcilar.Count <= model.MaksimumKatilimci;
    }

    /// <summary>
    /// Benzersiz katılımcı kontrolü
    /// </summary>
    private static bool HaveUniqueParticipants(GrupSeansiViewModel model, List<GrupSeansiKatilimciInput> katilimcilar)
    {
        if (katilimcilar == null) return true;
        
        var danisanIds = katilimcilar.Select(k => k.DanisanId).ToList();
        return danisanIds.Count == danisanIds.Distinct().Count();
    }
}

/// <summary>
/// 🔒 Grup Seansı Katılımcı Input Validator
/// </summary>
public class GrupSeansiKatilimciInputValidator : AbstractValidator<GrupSeansiKatilimciInput>
{
    public GrupSeansiKatilimciInputValidator()
    {
        // Danışan ID validasyonu
        RuleFor(x => x.DanisanId)
            .GreaterThan(0)
            .WithMessage("Geçerli bir danışan seçiniz.");

        // Ücret validasyonu
        RuleFor(x => x.Ucret)
            .GreaterThan(0)
            .WithMessage("Ücret 0'dan büyük olmalıdır.")
            .LessThanOrEqualTo(99999.99m)
            .WithMessage("Ücret 99.999,99 TL'den fazla olamaz.");

        // Not validasyonu
        RuleFor(x => x.Not)
            .MaximumLength(500)
            .WithMessage("Katılım notu en fazla 500 karakter olabilir.");
    }
}
