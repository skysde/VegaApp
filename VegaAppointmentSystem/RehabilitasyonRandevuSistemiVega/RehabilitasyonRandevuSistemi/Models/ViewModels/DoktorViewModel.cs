using System.ComponentModel.DataAnnotations;
using RehabilitasyonRandevuSistemi.Attributes;

namespace RehabilitasyonRandevuSistemi.Models.ViewModels;

/// <summary>
/// 👨‍⚕️ Doktor ViewModel sınıfı
/// </summary>
public class DoktorViewModel : BaseViewModel
{
    [Required(ErrorMessage = "Ad Soyad zorunludur.")]
    [MaxLength(100)]
    [Display(Name = "Ad Soyad")]
    public string AdSoyad { get; set; } = string.Empty;

    [MaxLength(200)]
    [Display(Name = "Uzmanlık Alanı")]
    public string? UzmanlikAlani { get; set; }

    [MaxLength(20)]
    [TurkishPhone(ErrorMessage = "Geçerli bir telefon numarası giriniz.")]
    [Display(Name = "Telefon")]
    public string? Telefon { get; set; }

    [MaxLength(100)]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
    [Display(Name = "E-posta")]
    public string? Email { get; set; }

    [MaxLength(200)]
    [Display(Name = "Hastane/Kurum")]
    public string? HastaneKurum { get; set; }

    [MaxLength(11)]
    [Display(Name = "TC Kimlik No")]
    [TurkishTcKimlik(ErrorMessage = "Geçerli bir TC Kimlik No giriniz.")]
    public string? TcKimlikNo { get; set; }

    [MaxLength(500)]
    [Display(Name = "Adres")]
    public string? Adres { get; set; }

    [MaxLength(100)]
    [Display(Name = "Şehir")]
    public string? Sehir { get; set; }

    [MaxLength(100)]
    [Display(Name = "İlçe")]
    public string? Ilce { get; set; }

    [MaxLength(10)]
    [Display(Name = "Posta Kodu")]
    public string? PostaKodu { get; set; }

    [MaxLength(500)]
    [Display(Name = "Fotoğraf")]
    public string? Fotograf { get; set; }

    [MaxLength(1000)]
    [Display(Name = "Notlar")]
    public string? Not { get; set; }

    // NotMapped Properties
    public string TamAdres => $"{Adres}, {Ilce}, {Sehir}".TrimEnd(',', ' ');
    public string IletisimBilgileri => $"{Telefon} | {Email}".TrimEnd('|', ' ');
}
