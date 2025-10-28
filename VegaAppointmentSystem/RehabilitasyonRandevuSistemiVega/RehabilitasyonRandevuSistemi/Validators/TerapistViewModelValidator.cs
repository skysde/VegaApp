using FluentValidation;
using RehabilitasyonRandevuSistemi.Models.ViewModels;

namespace RehabilitasyonRandevuSistemi.Validators;

/// <summary>
/// 🧑‍⚕️ Terapist ViewModel validation kuralları
/// </summary>
public class TerapistViewModelValidator : AbstractValidator<TerapistViewModel>
{
    public TerapistViewModelValidator()
    {
        RuleFor(x => x.AdSoyad)
            .NotEmpty().WithMessage("Ad soyad zorunludur.")
            .Length(2, 100).WithMessage("Ad soyad 2-100 karakter arasında olmalıdır.")
            .Matches(@"^[a-zA-ZğüşıöçĞÜŞİÖÇ\s]+$").WithMessage("Ad soyad sadece harf içerebilir.");

        RuleFor(x => x.UzmanlikAlaniKategorisiId)
            .NotEmpty().WithMessage("Uzmanlık alanı seçimi zorunludur.")
            .GreaterThan(0).WithMessage("Geçerli bir uzmanlık alanı seçiniz.");

        RuleFor(x => x.Telefon)
            .Matches(@"^5[0-9]{9}$").WithMessage("Telefon numarası 5XXXXXXXXX formatında olmalıdır (10 haneli, başında 0 olmadan).")
            .When(x => !string.IsNullOrEmpty(x.Telefon));

        RuleFor(x => x.Email)
            .EmailAddress().WithMessage("Geçerli bir e-posta adresi giriniz.")
            .MaximumLength(100).WithMessage("E-posta adresi en fazla 100 karakter olabilir.")
            .When(x => !string.IsNullOrEmpty(x.Email));

        // 🆔 Özlük Bilgileri Validasyonu
        RuleFor(x => x.TcKimlikNo)
            .Matches(@"^\d{11}$").When(x => !string.IsNullOrEmpty(x.TcKimlikNo))
            .WithMessage("TC Kimlik No 11 haneli sayı olmalıdır.");

        RuleFor(x => x.DogumTarihi)
            .LessThan(DateTime.Today).When(x => x.DogumTarihi.HasValue)
            .WithMessage("Doğum tarihi bugünden önce olmalıdır.");

        RuleFor(x => x.DogumYeri)
            .MaximumLength(50).When(x => !string.IsNullOrEmpty(x.DogumYeri))
            .WithMessage("Doğum yeri en fazla 50 karakter olabilir.");

        RuleFor(x => x.Cinsiyet)
            .IsInEnum()
            .WithMessage("Geçerli bir cinsiyet seçiniz.");

        // 🎓 Eğitim Bilgileri Validasyonu
        RuleFor(x => x.MezunOlduguOkul)
            .MaximumLength(200).When(x => !string.IsNullOrEmpty(x.MezunOlduguOkul))
            .WithMessage("Mezun olduğu okul en fazla 200 karakter olabilir.");

        RuleFor(x => x.Bolum)
            .MaximumLength(100).When(x => !string.IsNullOrEmpty(x.Bolum))
            .WithMessage("Bölüm en fazla 100 karakter olabilir.");

        RuleFor(x => x.MezuniyetYili)
            .MaximumLength(100).When(x => !string.IsNullOrEmpty(x.MezuniyetYili))
            .WithMessage("Mezuniyet yılı en fazla 100 karakter olabilir.");

        RuleFor(x => x.LisansDerecesi)
            .MaximumLength(200).When(x => !string.IsNullOrEmpty(x.LisansDerecesi))
            .WithMessage("Lisans derecesi en fazla 200 karakter olabilir.");

        RuleFor(x => x.Sertifikalar)
            .MaximumLength(500).When(x => !string.IsNullOrEmpty(x.Sertifikalar))
            .WithMessage("Sertifikalar en fazla 500 karakter olabilir.");

        // 💼 İş Deneyimi Validasyonu
        RuleFor(x => x.CalistigiYerler)
            .MaximumLength(1000).When(x => !string.IsNullOrEmpty(x.CalistigiYerler))
            .WithMessage("Çalıştığı yerler en fazla 1000 karakter olabilir.");

        RuleFor(x => x.IseBaslamaTarihi)
            .LessThan(DateTime.Today).When(x => x.IseBaslamaTarihi.HasValue)
            .WithMessage("İşe başlama tarihi bugünden önce olmalıdır.");

        RuleFor(x => x.Pozisyon)
            .MaximumLength(100).When(x => !string.IsNullOrEmpty(x.Pozisyon))
            .WithMessage("Pozisyon en fazla 100 karakter olabilir.");


        // 📍 Adres Bilgileri Validasyonu
        RuleFor(x => x.Adres)
            .MaximumLength(500).When(x => !string.IsNullOrEmpty(x.Adres))
            .WithMessage("Adres en fazla 500 karakter olabilir.");

        RuleFor(x => x.Sehir)
            .MaximumLength(100).When(x => !string.IsNullOrEmpty(x.Sehir))
            .WithMessage("Şehir en fazla 100 karakter olabilir.");

        RuleFor(x => x.Ilce)
            .MaximumLength(100).When(x => !string.IsNullOrEmpty(x.Ilce))
            .WithMessage("İlçe en fazla 100 karakter olabilir.");

        RuleFor(x => x.PostaKodu)
            .MaximumLength(10).When(x => !string.IsNullOrEmpty(x.PostaKodu))
            .WithMessage("Posta kodu en fazla 10 karakter olabilir.");

        // 📸 Fotoğraf Validasyonu
        RuleFor(x => x.Fotograf)
            .MaximumLength(500).When(x => !string.IsNullOrEmpty(x.Fotograf))
            .WithMessage("Fotoğraf yolu en fazla 500 karakter olabilir.");

        // 💰 Maaş Bilgileri Validasyonu
        RuleFor(x => x.Maas)
            .InclusiveBetween(0, 100000).When(x => x.Maas.HasValue)
            .WithMessage("Maaş 0 ile 100.000 TL arasında olmalıdır.");


        RuleFor(x => x.Not)
            .MaximumLength(1000).When(x => !string.IsNullOrEmpty(x.Not))
            .WithMessage("Not en fazla 1000 karakter olabilir.");

        // 🚪 Kurumdan Ayrılma Validasyonu
        When(x => x.KurumdanAyrildiMi, () =>
        {
            RuleFor(x => x.AyrilmaTarihi).NotNull().WithMessage("Kurumdan ayrıldığında ayrılma tarihi zorunludur.");
            RuleFor(x => x.AyrilmaTarihi).LessThanOrEqualTo(DateTime.Today).When(x => x.AyrilmaTarihi.HasValue).WithMessage("Ayrılma tarihi bugünden ileri olamaz.");
            RuleFor(x => x.AyrilmaTarihi).GreaterThanOrEqualTo(DateTime.Today.AddYears(-10)).When(x => x.AyrilmaTarihi.HasValue).WithMessage("Ayrılma tarihi 10 yıldan daha eski olamaz.");
            RuleFor(x => x.AyrilmaNedeni).NotEmpty().WithMessage("Kurumdan ayrılma nedeni zorunludur.");
            RuleFor(x => x.AyrilmaNedeni).MaximumLength(1000).WithMessage("Ayrılma nedeni en fazla 1000 karakter olabilir.");
        });

        When(x => !x.KurumdanAyrildiMi, () =>
        {
            RuleFor(x => x.AyrilmaTarihi).Null().WithMessage("Aktif terapist için ayrılma tarihi belirtilemez.");
            RuleFor(x => x.AyrilmaNedeni).Null().WithMessage("Aktif terapist için ayrılma nedeni belirtilemez.");
        });
    }
} 