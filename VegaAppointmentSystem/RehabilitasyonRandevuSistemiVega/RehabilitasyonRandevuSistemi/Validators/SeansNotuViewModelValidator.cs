using FluentValidation;
using RehabilitasyonRandevuSistemi.Models.ViewModels;

namespace RehabilitasyonRandevuSistemi.Validators;

/// <summary>
/// 📝 SeansNotuViewModel için FluentValidation
/// </summary>
public class SeansNotuViewModelValidator : AbstractValidator<SeansNotuViewModel>
{
    public SeansNotuViewModelValidator()
    {
        RuleFor(x => x.RandevuId)
            .GreaterThan(0)
            .WithMessage("Geçerli bir randevu seçmelisiniz.");

        RuleFor(x => x.TerapistId)
            .GreaterThan(0)
            .WithMessage("Geçerli bir terapist seçmelisiniz.");

        RuleFor(x => x.Not)
            .NotEmpty()
            .WithMessage("Seans notu boş olamaz.")
            .MaximumLength(2000)
            .WithMessage("Seans notu en fazla 2000 karakter olabilir.");

        RuleFor(x => x.Hedefler)
            .MaximumLength(1000)
            .WithMessage("Hedefler en fazla 1000 karakter olabilir.");

        RuleFor(x => x.Ilerleme)
            .MaximumLength(1000)
            .WithMessage("İlerleme en fazla 1000 karakter olabilir.");

        RuleFor(x => x.SonrakiPlan)
            .MaximumLength(1000)
            .WithMessage("Sonraki plan en fazla 1000 karakter olabilir.");

        RuleFor(x => x.SeansDegerlendirmesi)
            .InclusiveBetween(1, 5)
            .When(x => x.SeansDegerlendirmesi.HasValue)
            .WithMessage("Seans değerlendirmesi 1-5 arasında olmalıdır.");

        RuleFor(x => x.SeansTarihi)
            .NotEmpty()
            .WithMessage("Seans tarihi zorunludur.")
            .LessThanOrEqualTo(DateTime.Today.AddDays(1))
            .WithMessage("Seans tarihi gelecek bir tarih olamaz.");

        RuleFor(x => x.Etiketler)
            .Must(x => x.Count <= 10)
            .WithMessage("En fazla 10 etiket seçebilirsiniz.");
    }
} 