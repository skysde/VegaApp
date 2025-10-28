using FluentValidation;
using RehabilitasyonRandevuSistemi.Models.ViewModels;

namespace RehabilitasyonRandevuSistemi.Validators
{
    public class RolViewModelValidator : AbstractValidator<RolViewModel>
    {
        public RolViewModelValidator()
        {
            RuleFor(x => x.Ad)
                .NotEmpty().WithMessage("Rol adı boş olamaz.")
                .MaximumLength(50).WithMessage("Rol adı en fazla 50 karakter olabilir.")
                .Matches(@"^[a-zA-ZğüşıöçĞÜŞİÖÇ\s]+$").WithMessage("Rol adı sadece harf ve boşluk içerebilir.");

            RuleFor(x => x.Aciklama)
                .MaximumLength(200).WithMessage("Açıklama en fazla 200 karakter olabilir.");

            RuleFor(x => x.OlusturmaTarihi)
                .LessThanOrEqualTo(DateTime.Now).WithMessage("Oluşturulma tarihi gelecek bir tarih olamaz.");
        }
    }
} 