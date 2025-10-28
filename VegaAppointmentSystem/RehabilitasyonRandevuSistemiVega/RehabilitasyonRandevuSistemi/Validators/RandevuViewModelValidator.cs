using FluentValidation;
using RehabilitasyonRandevuSistemi.Models.ViewModels;

namespace RehabilitasyonRandevuSistemi.Validators;

/// <summary>
/// 🔍 RandevuViewModel için FluentValidation kuralları
/// </summary>
public class RandevuViewModelValidator : AbstractValidator<RandevuViewModel>
{
    public RandevuViewModelValidator()
    {
        // 👤 Bireysel seans için danışan validasyonu
        RuleFor(x => x.DanisanId)
            .GreaterThan(0)
            .When(x => !x.GrupSeansiMi)
            .WithMessage("Bireysel seans için bir danışan seçmelisiniz.");

        // 👥 Grup seansı için çoklu danışan validasyonu
        RuleFor(x => x.DanisanIdleri)
            .NotEmpty()
            .When(x => x.GrupSeansiMi)
            .WithMessage("Grup seansı için en az 2 danışan seçmelisiniz.");

        RuleFor(x => x.DanisanIdleri)
            .Must(list => list != null && list.Count >= 2)
            .When(x => x.GrupSeansiMi)
            .WithMessage("Grup seansı için en az 2 danışan seçmelisiniz.");

        RuleFor(x => x.DanisanIdleri)
            .Must(list => list == null || list.Count <= 10)
            .When(x => x.GrupSeansiMi)
            .WithMessage("Grup seansı için en fazla 10 danışan seçebilirsiniz.");

        RuleFor(x => x.TerapistId)
            .GreaterThan(0).WithMessage("Terapist seçilmelidir.");

        RuleFor(x => x.UzmanlikAlaniKategorisiId)
            .GreaterThan(0).WithMessage("Uzmanlık alanı belirtilmelidir.");

        RuleFor(x => x.Baslangic)
            .NotEmpty().WithMessage("Başlangıç zamanı zorunludur.")
            .GreaterThan(DateTime.Now).WithMessage("Başlangıç zamanı gelecekte olmalıdır.");

        RuleFor(x => x.Bitis)
            .NotEmpty().WithMessage("Bitiş zamanı zorunludur.")
            .GreaterThan(x => x.Baslangic).WithMessage("Bitiş zamanı başlangıçtan sonra olmalıdır.");

        RuleFor(x => x.RandevuDurumu)
            .IsInEnum().WithMessage("Geçerli bir randevu durumu seçilmelidir.");

        RuleFor(x => x.Ucret)
            .GreaterThanOrEqualTo(0).When(x => x.Ucret.HasValue)
            .WithMessage("Ücret 0'dan küçük olamaz.")
            .LessThanOrEqualTo(9999).When(x => x.Ucret.HasValue)
            .WithMessage("Ücret 9999'dan büyük olamaz.");

        RuleFor(x => x.Not)
            .MaximumLength(1000).When(x => !string.IsNullOrEmpty(x.Not))
            .WithMessage("Not en fazla 1000 karakter olabilir.");

        RuleFor(x => x.IptalNedeni)
            .MaximumLength(250).When(x => !string.IsNullOrEmpty(x.IptalNedeni))
            .WithMessage("İptal nedeni en fazla 250 karakter olabilir.");

        // Özel kural: Randevu süresi minimum 15 dakika olmalı
        RuleFor(x => x)
            .Must(x => (x.Bitis - x.Baslangic).TotalMinutes >= 15)
            .WithMessage("Randevu süresi en az 15 dakika olmalıdır.");

        // Özel kural: Randevu süresi maksimum 4 saat olmalı
        RuleFor(x => x)
            .Must(x => (x.Bitis - x.Baslangic).TotalHours <= 4)
            .WithMessage("Randevu süresi en fazla 4 saat olabilir.");
    }
} 