using FluentValidation;
using RehabilitasyonRandevuSistemi.Models.ViewModels;

namespace RehabilitasyonRandevuSistemi.Validators;

/// <summary>
/// 🔍 DanisanViewModel için FluentValidation kuralları
/// </summary>
public class DanisanViewModelValidator : AbstractValidator<DanisanViewModel>
{
    public DanisanViewModelValidator()
    {
        RuleFor(x => x.AdSoyad)
            .NotEmpty().WithMessage("Ad Soyad zorunludur.")
            .MaximumLength(100).WithMessage("Ad Soyad en fazla 100 karakter olabilir.")
            .Matches(@"^[a-zA-ZğüşıöçĞÜŞİÖÇ\s]+$").WithMessage("Ad Soyad sadece harf içerebilir.");

        RuleFor(x => x.DogumTarihi)
            .NotEmpty().WithMessage("Doğum tarihi zorunludur.")
            .LessThan(DateTime.Now.AddYears(-1)).WithMessage("Doğum tarihi geçmişte olmalıdır.")
            .GreaterThan(DateTime.Now.AddYears(-120)).WithMessage("Geçerli bir doğum tarihi giriniz.");

        RuleFor(x => x.Cinsiyet)
            .IsInEnum().WithMessage("Geçerli bir cinsiyet seçiniz.");

        // 🆔 Özlük Bilgileri
        RuleFor(x => x.TcKimlikNo)
            .Matches(@"^\d{11}$").WithMessage("TC Kimlik No 11 haneli olmalıdır.")
            .When(x => !string.IsNullOrEmpty(x.TcKimlikNo));

        RuleFor(x => x.DogumYeri)
            .MaximumLength(50).WithMessage("Doğum yeri en fazla 50 karakter olabilir.")
            .When(x => !string.IsNullOrEmpty(x.DogumYeri));

        RuleFor(x => x.EgitimDurumu)
            .MaximumLength(100).WithMessage("Eğitim durumu en fazla 100 karakter olabilir.")
            .When(x => !string.IsNullOrEmpty(x.EgitimDurumu));

        RuleFor(x => x.Okul)
            .MaximumLength(200).WithMessage("Okul en fazla 200 karakter olabilir.")
            .When(x => !string.IsNullOrEmpty(x.Okul));

        // 👪 Aile / Veli Bilgileri
        RuleFor(x => x.AnneAdi)
            .MaximumLength(50).WithMessage("Anne adı en fazla 50 karakter olabilir.")
            .When(x => !string.IsNullOrEmpty(x.AnneAdi));

        RuleFor(x => x.BabaAdi)
            .MaximumLength(50).WithMessage("Baba adı en fazla 50 karakter olabilir.")
            .When(x => !string.IsNullOrEmpty(x.BabaAdi));

        RuleFor(x => x.VeliAdi)
            .MaximumLength(100).WithMessage("Veli adı en fazla 100 karakter olabilir.")
            .When(x => !string.IsNullOrEmpty(x.VeliAdi));

        RuleFor(x => x.Telefon)
            .NotEmpty().WithMessage("Veli telefon numarası zorunludur.")
            .Matches(@"^05[0-9]{2}\s?[0-9]{3}\s?[0-9]{2}\s?[0-9]{2}$").WithMessage("Telefon numarası 05XX XXX XX XX formatında olmalıdır.")
            .Length(10, 15).WithMessage("Telefon numarası 10-15 karakter olmalıdır.");

        RuleFor(x => x.IkinciTelefon)
            .Matches(@"^05[0-9]{2}\s?[0-9]{3}\s?[0-9]{2}\s?[0-9]{2}$").WithMessage("İkinci telefon numarası 05XX XXX XX XX formatında olmalıdır.")
            .When(x => !string.IsNullOrEmpty(x.IkinciTelefon));

        RuleFor(x => x.Email)
            .EmailAddress().WithMessage("Geçerli bir e-posta adresi giriniz.")
            .MaximumLength(100).WithMessage("E-posta en fazla 100 karakter olabilir.")
            .When(x => !string.IsNullOrEmpty(x.Email));

        RuleFor(x => x.Adres)
            .MaximumLength(500).WithMessage("Adres en fazla 500 karakter olabilir.")
            .When(x => !string.IsNullOrEmpty(x.Adres));

        RuleFor(x => x.Sehir)
            .MaximumLength(100).WithMessage("Şehir en fazla 100 karakter olabilir.")
            .When(x => !string.IsNullOrEmpty(x.Sehir));

        RuleFor(x => x.Ilce)
            .MaximumLength(100).WithMessage("İlçe en fazla 100 karakter olabilir.")
            .When(x => !string.IsNullOrEmpty(x.Ilce));

        // 🏥 Tanı Bilgileri
        RuleFor(x => x.AnaTani)
            .MaximumLength(500).WithMessage("Ana tanı en fazla 500 karakter olabilir.")
            .When(x => !string.IsNullOrEmpty(x.AnaTani));

        RuleFor(x => x.TaniDetaylari)
            .MaximumLength(1000).WithMessage("Tanı detayları en fazla 1000 karakter olabilir.")
            .When(x => !string.IsNullOrEmpty(x.TaniDetaylari));

        RuleFor(x => x.TaniTarihi)
            .LessThan(DateTime.Today).WithMessage("Tanı tarihi bugünden önce olmalıdır.")
            .When(x => x.TaniTarihi.HasValue);

        RuleFor(x => x.EkSaglikBilgileri)
            .MaximumLength(1000).WithMessage("Ek sağlık bilgileri en fazla 1000 karakter olabilir.")
            .When(x => !string.IsNullOrEmpty(x.EkSaglikBilgileri));

        RuleFor(x => x.EngelTuru)
            .MaximumLength(200).WithMessage("Engel türü en fazla 200 karakter olabilir.")
            .When(x => !string.IsNullOrEmpty(x.EngelTuru));

        RuleFor(x => x.EngelOrani)
            .InclusiveBetween(0, 100).WithMessage("Engel oranı 0-100 arasında olmalıdır.")
            .When(x => x.EngelOrani.HasValue);

        // 💊 İlaç Bilgileri
        RuleFor(x => x.KullandigiIlaclar)
            .MaximumLength(1000).WithMessage("Kullandığı ilaçlar en fazla 1000 karakter olabilir.")
            .When(x => !string.IsNullOrEmpty(x.KullandigiIlaclar));

        RuleFor(x => x.IlacDozlari)
            .MaximumLength(500).WithMessage("İlaç dozları en fazla 500 karakter olabilir.")
            .When(x => !string.IsNullOrEmpty(x.IlacDozlari));

        RuleFor(x => x.IlacYanEtkileri)
            .MaximumLength(1000).WithMessage("İlaç yan etkileri en fazla 1000 karakter olabilir.")
            .When(x => !string.IsNullOrEmpty(x.IlacYanEtkileri));

        RuleFor(x => x.AlerjikReaksiyonlar)
            .MaximumLength(500).WithMessage("Alerjik reaksiyonlar en fazla 500 karakter olabilir.")
            .When(x => !string.IsNullOrEmpty(x.AlerjikReaksiyonlar));

        // 📸 Fotoğraf Validasyonu
        RuleFor(x => x.Fotograf)
            .MaximumLength(500).WithMessage("Fotoğraf yolu en fazla 500 karakter olabilir.")
            .When(x => !string.IsNullOrEmpty(x.Fotograf));

        RuleFor(x => x.Not)
            .MaximumLength(1000).WithMessage("Not en fazla 1000 karakter olabilir.")
            .When(x => !string.IsNullOrEmpty(x.Not));


        // 🚪 Kurumdan Ayrılma Validasyonları
        When(x => x.KurumdanAyrildiMi, () =>
        {
            RuleFor(x => x.AyrilmaTarihi)
                .NotNull()
                .WithMessage("Kurumdan ayrıldığında ayrılma tarihi zorunludur.");

            RuleFor(x => x.AyrilmaTarihi)
                .LessThanOrEqualTo(DateTime.Today)
                .When(x => x.AyrilmaTarihi.HasValue)
                .WithMessage("Ayrılma tarihi bugünden ileri olamaz.");

            RuleFor(x => x.AyrilmaTarihi)
                .GreaterThanOrEqualTo(DateTime.Today.AddYears(-10))
                .When(x => x.AyrilmaTarihi.HasValue)
                .WithMessage("Ayrılma tarihi 10 yıldan daha eski olamaz.");

            RuleFor(x => x.AyrilmaNedeni)
                .NotEmpty()
                .WithMessage("Kurumdan ayrılma nedeni zorunludur.");

            RuleFor(x => x.AyrilmaNedeni)
                .MaximumLength(1000)
                .WithMessage("Ayrılma nedeni en fazla 1000 karakter olabilir.");
        });

        // Eğer kurumdan ayrılmadıysa, ayrılma bilgileri boş olmalı
        When(x => !x.KurumdanAyrildiMi, () =>
        {
            RuleFor(x => x.AyrilmaTarihi)
                .Null()
                .WithMessage("Aktif danışan için ayrılma tarihi belirtilemez.");

            RuleFor(x => x.AyrilmaNedeni)
                .Null()
                .WithMessage("Aktif danışan için ayrılma nedeni belirtilemez.");
        });
    }
} 