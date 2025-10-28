using FluentValidation;
using RehabilitasyonRandevuSistemi.Models.ViewModels;

namespace RehabilitasyonRandevuSistemi.Validators
{
    public class RandevuDurumuViewModelValidator : AbstractValidator<RandevuDurumuViewModel>
    {
        public RandevuDurumuViewModelValidator()
        {
            RuleFor(x => x.Ad)
                .NotEmpty().WithMessage("Durum adı boş olamaz.")
                .MaximumLength(50).WithMessage("Durum adı en fazla 50 karakter olabilir.")
                .Matches(@"^[a-zA-ZğüşıöçĞÜŞİÖÇ\s]+$").WithMessage("Durum adı sadece harf ve boşluk içerebilir.");

            RuleFor(x => x.Aciklama)
                .MaximumLength(200).WithMessage("Açıklama en fazla 200 karakter olabilir.");

            RuleFor(x => x.Renk)
                .Matches(@"^#[0-9A-Fa-f]{6}$").WithMessage("Geçerli bir renk kodu giriniz (örn: #6c757d)");

            RuleFor(x => x.Siralama)
                .GreaterThanOrEqualTo(0).WithMessage("Sıralama 0 veya daha büyük olmalıdır.");

            RuleFor(x => x.OlusturulmaTarihi)
                .LessThanOrEqualTo(DateTime.Now).WithMessage("Oluşturulma tarihi gelecek bir tarih olamaz.");
        }
    }
} 