using System.ComponentModel.DataAnnotations;

namespace RehabilitasyonRandevuSistemi.Models.ViewModels;

/// <summary>
/// 🔐 Giriş işlemleri için kullanılan ViewModel.
/// Kullanıcı adı, şifre ve opsiyonel olarak "beni hatırla" ve CAPTCHA doğrulaması içerir.
/// </summary>
public class LoginViewModel
{
    /// <summary>
    /// 🔐 Kullanıcı adı veya e-posta ile giriş.
    /// </summary>
    [Required(ErrorMessage = "Kullanıcı adı veya e-posta zorunludur.")]
    [StringLength(100, ErrorMessage = "Kullanıcı adı en fazla 100 karakter olabilir.")]
    [Display(Name = "Kullanıcı Adı veya E-Posta")]
    public string KullaniciAdi { get; set; } = string.Empty;

    /// <summary>
    /// 🔐 Giriş şifresi.
    /// </summary>
    [Required(ErrorMessage = "Şifre zorunludur.")]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "Şifre en az 8 karakter olmalıdır.")]
    [DataType(DataType.Password)]
    [Display(Name = "Şifre")]
    public string Sifre { get; set; } = string.Empty;

    /// <summary>
    /// 🔄 Oturumun hatırlanmasını sağlar.
    /// </summary>
    [Display(Name = "Beni Hatırla")]
    public bool BeniHatirla { get; set; } = false;

    /// <summary>
    /// 🛡️ CAPTCHA doğrulama anahtarı (Google reCAPTCHA v2/v3 için opsiyonel alan).
    /// </summary>
    [Display(Name = "Güvenlik Doğrulaması")]
    public string? RecaptchaToken { get; set; }
}
