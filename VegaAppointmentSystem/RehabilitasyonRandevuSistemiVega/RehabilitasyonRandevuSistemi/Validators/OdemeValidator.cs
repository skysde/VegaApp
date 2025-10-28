using FluentValidation;
using RehabilitasyonRandevuSistemi.Models.ViewModels;

namespace RehabilitasyonRandevuSistemi.Validators;

/// <summary>
/// 💰 Ödeme doğrulama kuralları
/// </summary>
public class OdemeValidator : AbstractValidator<OdemeViewModel>
{
    public OdemeValidator()
    {
        // Danışan seçimi zorunlu
        RuleFor(x => x.DanisanId)
            .GreaterThan(0)
            .WithMessage("Danışan seçimi zorunludur.");

        // Tutar pozitif olmalı
        RuleFor(x => x.Tutar)
            .GreaterThan(0)
            .WithMessage("Tutar 0'dan büyük olmalıdır.")
            .LessThanOrEqualTo(99999.99m)
            .WithMessage("Tutar 99.999,99 TL'den fazla olamaz.");

        // Tarih geçmişte olmamalı (bugünden ileri olabilir)
        RuleFor(x => x.Tarih)
            .NotEmpty()
            .WithMessage("Tarih seçimi zorunludur.");

        // Açıklama uzunluğu kontrolü
        RuleFor(x => x.Aciklama)
            .MaximumLength(500)
            .WithMessage("Açıklama en fazla 500 karakter olabilir.");

        // Özel kurallar
        RuleFor(x => x)
            .Must(BeValidPaymentDate)
            .WithMessage("Ödeme tarihi çok eski olamaz (1 yıldan fazla).");

        RuleFor(x => x)
            .Must(HaveValidAmount)
            .WithMessage("Tutar çok küçük olamaz (minimum 0.01 TL).");
    }

    /// <summary>
    /// Ödeme tarihi 1 yıldan eski olamaz
    /// </summary>
    private bool BeValidPaymentDate(OdemeViewModel model)
    {
        if (model.Tarih == default)
            return true;

        var oneYearAgo = DateTime.Today.AddYears(-1);
        return model.Tarih >= oneYearAgo;
    }

    /// <summary>
    /// Tutar minimum 0.01 TL olmalı
    /// </summary>
    private bool HaveValidAmount(OdemeViewModel model)
    {
        return model.Tutar >= 0.01m;
    }
}
