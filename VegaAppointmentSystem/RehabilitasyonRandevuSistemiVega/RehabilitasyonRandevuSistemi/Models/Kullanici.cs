using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RehabilitasyonRandevuSistemi.Models;

/// <summary>
/// 🔐 Sisteme giriş yapabilen kullanıcıyı temsil eder.
/// Kimlik, parola, rol, güvenlik ve hesap bilgilerini içerir.
/// </summary>
public class Kullanici
{
    [Key]
    public int Id { get; set; }

    // 👤 Giriş için kullanıcı adı
    [Required(ErrorMessage = "Kullanıcı adı zorunludur.")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "Kullanıcı adı 3-50 karakter arasında olmalıdır.")]
    [RegularExpression(@"^[a-zA-Z0-9_]+$", ErrorMessage = "Kullanıcı adı sadece harf, rakam ve alt çizgi içerebilir.")]
    [Display(Name = "Kullanıcı Adı")]
    public string KullaniciAdi { get; set; } = string.Empty;

    // 🔐 Parola BCrypt hash olarak saklanır
    [Required(ErrorMessage = "Parola zorunludur.")]
    [StringLength(255, MinimumLength = 60, ErrorMessage = "Parola hash geçersiz.")]
    [Display(Name = "Parola (Hash)")]
    public string ParolaHash { get; set; } = string.Empty;

    // 🧑‍💼 Ad Soyad
    [Required(ErrorMessage = "Ad Soyad zorunludur.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Ad Soyad 2-100 karakter arasında olmalıdır.")]
    [RegularExpression(@"^[a-zA-ZğüşıöçĞÜŞİÖÇ\s]+$", ErrorMessage = "Ad Soyad sadece harf içerebilir.")]
    [Display(Name = "Ad Soyad")]
    public string AdSoyad { get; set; } = string.Empty;



    // 🔐 Rol ilişkisi
    [Required(ErrorMessage = "Rol seçilmelidir.")]
    [Range(1, int.MaxValue, ErrorMessage = "Geçerli bir rol seçilmelidir.")]
    [Display(Name = "Rol")]
    public int RolId { get; set; }

    [ForeignKey(nameof(RolId))]
    public Rol Rol { get; set; } = null!;

    // 🖼️ Profil resmi yolu
    [StringLength(255, ErrorMessage = "Profil resmi yolu en fazla 255 karakter olabilir.")]
    [RegularExpression(@"^[a-zA-Z0-9\/\-_\.]+$", ErrorMessage = "Geçersiz dosya yolu.")]
    [Display(Name = "Profil Resmi")]
    public string? ProfilResmiYolu { get; set; }

    // 🔐 Hesap durumu ve güvenlik
    [Display(Name = "Hesap Aktif mi?")]
    public bool AktifMi { get; set; } = true;

    [Display(Name = "Hesap Kilitli mi?")]
    public bool KilitliMi { get; set; } = false;

    [Range(0, 10, ErrorMessage = "Hatalı giriş sayısı 0 ile 10 arasında olmalıdır.")]
    [Display(Name = "Hatalı Giriş Sayısı")]
    public int HataliGirisSayisi { get; set; } = 0;

    // ⏱️ Tarih bilgileri
    [Display(Name = "Kayıt Tarihi")]
    public DateTime KayitTarihi { get; set; } = DateTime.Now;

    [Display(Name = "Son Giriş Tarihi")]
    public DateTime? SonGirisTarihi { get; set; }

    // 🆔 Kullanıcıya özel tanımlayıcı
    [Display(Name = "GUID")]
    public Guid KullaniciGuid { get; set; } = Guid.NewGuid();

    // 📝 Audit alanları
    [Display(Name = "Oluşturma Tarihi")]
    public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

    [Display(Name = "Güncelleme Tarihi")]
    public DateTime? GuncellenmeTarihi { get; set; }

    [Display(Name = "Oluşturan Kullanıcı")]
    public int? OlusturanKullaniciId { get; set; }

    [Display(Name = "Güncelleyen Kullanıcı")]
    public int? GuncelleyenKullaniciId { get; set; }

    // 🔗 Navigasyonlar (NotMapped - EF Core tarafından yönetilmiyor)
    [NotMapped]
    public ICollection<Randevu> OlusturulanRandevular { get; set; } = new List<Randevu>();
    
    [NotMapped]
    public ICollection<Randevu> GuncellenenRandevular { get; set; } = new List<Randevu>();

    // ✅ Custom Validations
    public static ValidationResult? ValidateKullaniciAdi(string kullaniciAdi, ValidationContext context)
    {
        if (string.IsNullOrWhiteSpace(kullaniciAdi))
            return new ValidationResult("Kullanıcı adı boş olamaz.");

        if (kullaniciAdi.Length < 3)
            return new ValidationResult("Kullanıcı adı en az 3 karakter olmalıdır.");

        if (kullaniciAdi.Length > 50)
            return new ValidationResult("Kullanıcı adı en fazla 50 karakter olabilir.");

        if (!System.Text.RegularExpressions.Regex.IsMatch(kullaniciAdi, @"^[a-zA-Z0-9_]+$"))
            return new ValidationResult("Kullanıcı adı sadece harf, rakam ve alt çizgi içerebilir.");

        return ValidationResult.Success;
    }

}
