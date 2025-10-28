using FluentValidation;
using RehabilitasyonRandevuSistemi.Models.ViewModels;

namespace RehabilitasyonRandevuSistemi.Validators;

/// <summary>
/// 👤 Kullanıcı ViewModel validation kuralları
/// </summary>
public class KullaniciViewModelValidator : AbstractValidator<KullaniciViewModel>
{
    public KullaniciViewModelValidator()
    {
        RuleFor(x => x.KullaniciAdi)
            .NotEmpty().WithMessage("Kullanıcı adı zorunludur.")
            .Length(3, 50).WithMessage("Kullanıcı adı 3-50 karakter arasında olmalıdır.")
            .Matches(@"^[a-zA-Z0-9_]+$").WithMessage("Kullanıcı adı sadece harf, rakam ve alt çizgi içerebilir.");

        RuleFor(x => x.AdSoyad)
            .NotEmpty().WithMessage("Ad soyad zorunludur.")
            .Length(2, 100).WithMessage("Ad soyad 2-100 karakter arasında olmalıdır.")
            .Matches(@"^[a-zA-ZğüşıöçĞÜŞİÖÇ\s]+$").WithMessage("Ad soyad sadece harf içerebilir.");




        RuleFor(x => x.RolId)
            .NotEmpty().WithMessage("Rol seçimi zorunludur.")
            .GreaterThan(0).WithMessage("Geçerli bir rol seçiniz.");

        RuleFor(x => x.Sifre)
            .NotEmpty().WithMessage("Şifre zorunludur.")
            .When(x => x.Id == 0) // Sadece yeni kullanıcı oluştururken
            .MinimumLength(6).WithMessage("Şifre en az 6 karakter olmalıdır.")
            .When(x => !string.IsNullOrEmpty(x.Sifre)) // Şifre girilmişse kontrol et
            .Matches(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).{6,}$")
            .WithMessage("Şifre en az bir küçük harf, bir büyük harf ve bir rakam içermelidir.")
            .When(x => !string.IsNullOrEmpty(x.Sifre)); // Şifre girilmişse kontrol et

        RuleFor(x => x.SifreTekrar)
            .NotEmpty().WithMessage("Şifre tekrarı zorunludur.")
            .When(x => !string.IsNullOrEmpty(x.Sifre)) // Şifre girilmişse şifre tekrarı da zorunlu
            .Equal(x => x.Sifre).WithMessage("Şifreler eşleşmiyor.")
            .When(x => !string.IsNullOrEmpty(x.Sifre));

        RuleFor(x => x.AktifMi)
            .NotNull().WithMessage("Aktiflik durumu belirtilmelidir.");
    }
} 