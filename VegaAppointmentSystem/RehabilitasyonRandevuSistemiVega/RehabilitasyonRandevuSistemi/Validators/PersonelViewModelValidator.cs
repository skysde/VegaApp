using FluentValidation;
using RehabilitasyonRandevuSistemi.Models.ViewModels;

namespace RehabilitasyonRandevuSistemi.Validators
{
    public class PersonelViewModelValidator : AbstractValidator<PersonelViewModel>
    {
        public PersonelViewModelValidator()
        {
            // Temel Bilgiler
            RuleFor(x => x.Ad)
                .NotEmpty().WithMessage("Ad alanı zorunludur.")
                .MaximumLength(50).WithMessage("Ad en fazla 50 karakter olabilir.");

            RuleFor(x => x.Soyad)
                .NotEmpty().WithMessage("Soyad alanı zorunludur.")
                .MaximumLength(50).WithMessage("Soyad en fazla 50 karakter olabilir.");

            RuleFor(x => x.TcKimlikNo)
                .Length(11).WithMessage("TC Kimlik No 11 karakter olmalıdır.")
                .When(x => !string.IsNullOrEmpty(x.TcKimlikNo));

            RuleFor(x => x.DogumTarihi)
                .LessThan(DateTime.Today).WithMessage("Doğum tarihi bugünden önce olmalıdır.")
                .When(x => x.DogumTarihi.HasValue);

            RuleFor(x => x.DogumYeri)
                .MaximumLength(100).WithMessage("Doğum yeri en fazla 100 karakter olabilir.")
                .When(x => !string.IsNullOrEmpty(x.DogumYeri));

            RuleFor(x => x.Cinsiyet)
                .MaximumLength(10).WithMessage("Cinsiyet en fazla 10 karakter olabilir.")
                .When(x => !string.IsNullOrEmpty(x.Cinsiyet));

            RuleFor(x => x.Telefon)
                .MaximumLength(20).WithMessage("Telefon en fazla 20 karakter olabilir.")
                .When(x => !string.IsNullOrEmpty(x.Telefon));

            RuleFor(x => x.Eposta)
                .EmailAddress().WithMessage("Geçerli bir e-posta adresi giriniz.")
                .MaximumLength(100).WithMessage("E-posta en fazla 100 karakter olabilir.")
                .When(x => !string.IsNullOrEmpty(x.Eposta));

            RuleFor(x => x.Adres)
                .MaximumLength(500).WithMessage("Adres en fazla 500 karakter olabilir.")
                .When(x => !string.IsNullOrEmpty(x.Adres));

            RuleFor(x => x.Sehir)
                .MaximumLength(50).WithMessage("Şehir en fazla 50 karakter olabilir.")
                .When(x => !string.IsNullOrEmpty(x.Sehir));

            RuleFor(x => x.Ilce)
                .MaximumLength(50).WithMessage("İlçe en fazla 50 karakter olabilir.")
                .When(x => !string.IsNullOrEmpty(x.Ilce));

            RuleFor(x => x.PostaKodu)
                .MaximumLength(10).WithMessage("Posta kodu en fazla 10 karakter olabilir.")
                .When(x => !string.IsNullOrEmpty(x.PostaKodu));

            // İş Bilgileri
            RuleFor(x => x.PersonelKategorisi)
                .NotEmpty().WithMessage("Personel kategorisi zorunludur.")
                .MaximumLength(50).WithMessage("Personel kategorisi en fazla 50 karakter olabilir.");

            RuleFor(x => x.Pozisyon)
                .MaximumLength(100).WithMessage("Pozisyon en fazla 100 karakter olabilir.")
                .When(x => !string.IsNullOrEmpty(x.Pozisyon));

            RuleFor(x => x.Departman)
                .MaximumLength(100).WithMessage("Departman en fazla 100 karakter olabilir.")
                .When(x => !string.IsNullOrEmpty(x.Departman));

            RuleFor(x => x.IseBaslamaTarihi)
                .LessThanOrEqualTo(DateTime.Today).WithMessage("İşe başlama tarihi bugünden sonra olamaz.")
                .When(x => x.IseBaslamaTarihi.HasValue);

            RuleFor(x => x.AyrilmaTarihi)
                .GreaterThan(x => x.IseBaslamaTarihi).WithMessage("Ayrılma tarihi işe başlama tarihinden sonra olmalıdır.")
                .When(x => x.AyrilmaTarihi.HasValue && x.IseBaslamaTarihi.HasValue);

            RuleFor(x => x.AyrilmaNedeni)
                .MaximumLength(500).WithMessage("Ayrılma nedeni en fazla 500 karakter olabilir.")
                .When(x => !string.IsNullOrEmpty(x.AyrilmaNedeni));

            // Maaş Bilgileri
            RuleFor(x => x.Maas)
                .GreaterThan(0).WithMessage("Maaş 0'dan büyük olmalıdır.")
                .When(x => x.Maas.HasValue);


            // Çalışma Bilgileri
            RuleFor(x => x.CalismaSekli)
                .MaximumLength(50).WithMessage("Çalışma şekli en fazla 50 karakter olabilir.")
                .When(x => !string.IsNullOrEmpty(x.CalismaSekli));

            RuleFor(x => x.HaftalikCalismaSaati)
                .GreaterThan(0).WithMessage("Haftalık çalışma saati 0'dan büyük olmalıdır.")
                .LessThanOrEqualTo(168).WithMessage("Haftalık çalışma saati 168 saatten fazla olamaz.")
                .When(x => x.HaftalikCalismaSaati.HasValue);

            RuleFor(x => x.CalismaSaatleri)
                .MaximumLength(20).WithMessage("Çalışma saatleri en fazla 20 karakter olabilir.")
                .When(x => !string.IsNullOrEmpty(x.CalismaSaatleri));

            RuleFor(x => x.CalismaGunleri)
                .MaximumLength(100).WithMessage("Çalışma günleri en fazla 100 karakter olabilir.")
                .When(x => !string.IsNullOrEmpty(x.CalismaGunleri));

            // Devamsızlık Takibi
            RuleFor(x => x.ToplamDevamsizlik)
                .GreaterThanOrEqualTo(0).WithMessage("Toplam devamsızlık 0'dan küçük olamaz.");

            RuleFor(x => x.ToplamGecikme)
                .GreaterThanOrEqualTo(0).WithMessage("Toplam gecikme 0'dan küçük olamaz.");

            RuleFor(x => x.SonDevamsizlikNedeni)
                .MaximumLength(500).WithMessage("Son devamsızlık nedeni en fazla 500 karakter olabilir.")
                .When(x => !string.IsNullOrEmpty(x.SonDevamsizlikNedeni));

            // İzin Takibi
            RuleFor(x => x.ToplamIzinHakki)
                .GreaterThanOrEqualTo(0).WithMessage("Toplam izin hakkı 0'dan küçük olamaz.");

            RuleFor(x => x.KullanilanIzin)
                .GreaterThanOrEqualTo(0).WithMessage("Kullanılan izin 0'dan küçük olamaz.");

            RuleFor(x => x.KalanIzin)
                .GreaterThanOrEqualTo(0).WithMessage("Kalan izin 0'dan küçük olamaz.");

            RuleFor(x => x.SonIzinNedeni)
                .MaximumLength(500).WithMessage("Son izin nedeni en fazla 500 karakter olabilir.")
                .When(x => !string.IsNullOrEmpty(x.SonIzinNedeni));

            // Sistem Bilgileri
            RuleFor(x => x.Not)
                .MaximumLength(1000).WithMessage("Not en fazla 1000 karakter olabilir.")
                .When(x => !string.IsNullOrEmpty(x.Not));
        }
    }
}
