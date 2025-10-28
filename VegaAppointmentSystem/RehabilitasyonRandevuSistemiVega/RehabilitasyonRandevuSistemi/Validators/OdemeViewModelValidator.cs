using FluentValidation;
using RehabilitasyonRandevuSistemi.Models.ViewModels;

namespace RehabilitasyonRandevuSistemi.Validators;

/// <summary>
/// 🔍 OdemeViewModel için FluentValidation kuralları
/// </summary>
public class OdemeViewModelValidator : AbstractValidator<OdemeViewModel>
{
    public OdemeViewModelValidator()
    {
        RuleFor(x => x.DanisanId)
            .GreaterThan(0).WithMessage("Danışan seçilmelidir.");

        RuleFor(x => x.Tutar)
            .GreaterThan(0)
            .WithMessage("Tutar 0'dan büyük olmalıdır.");

        RuleFor(x => x.Tarih)
            .NotEmpty()
            .WithMessage("Ödeme tarihi gereklidir.");

        RuleFor(x => x.Aciklama)
            .MaximumLength(250).When(x => !string.IsNullOrEmpty(x.Aciklama))
            .WithMessage("Açıklama en fazla 250 karakter olabilir.");

        RuleFor(x => x.RandevuId)
            .GreaterThan(0).When(x => x.RandevuId.HasValue)
            .WithMessage("Geçerli bir randevu seçiniz.");

        // Özel kural: Ödeme tutarı mantıklı olmalı
        RuleFor(x => x.Tutar)
            .Must(tutar => tutar >= 1 && tutar <= 99999.99m)
            .WithMessage("Ödeme tutarı 1-99.999,99 TL arasında olmalıdır.");
    }
} 