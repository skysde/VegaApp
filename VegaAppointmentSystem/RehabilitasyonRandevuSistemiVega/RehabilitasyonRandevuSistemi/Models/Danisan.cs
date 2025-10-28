using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using RehabilitasyonRandevuSistemi.Models.Enums;
using RehabilitasyonRandevuSistemi.Models.Base;
using RehabilitasyonRandevuSistemi.Attributes;

namespace RehabilitasyonRandevuSistemi.Models;

/// <summary>
/// 🧍 Rehabilitasyon merkezine kayıtlı danışan bilgilerini tutar.
/// Kimlik, iletişim, veli, terapist, ücret ve ilişkili kayıtları içerir.
/// </summary>
public class Danisan : AuditableEntity
{

    // 👤 Danışan Bilgileri
    [Required(ErrorMessage = "Ad Soyad zorunludur.")]
    [MaxLength(100)]
    [Display(Name = "Ad Soyad")]
    public string AdSoyad { get; set; } = string.Empty;

    [Required(ErrorMessage = "Doğum tarihi zorunludur.")]
    [DataType(DataType.Date)]
    [Display(Name = "Doğum Tarihi")]
    [CustomValidation(typeof(Danisan), nameof(ValidateDogumTarihi))]
    public DateTime DogumTarihi { get; set; }

    [Required(ErrorMessage = "Cinsiyet zorunludur.")]
    [Display(Name = "Cinsiyet")]
    public Cinsiyet Cinsiyet { get; set; } = Cinsiyet.Belirtilmemis;

    // 🆔 Özlük Bilgileri
    [MaxLength(11)]
    [Display(Name = "TC Kimlik No")]
    [TurkishTcKimlik(ErrorMessage = "Geçerli bir TC Kimlik No giriniz.")]
    public string? TcKimlikNo { get; set; }

    [MaxLength(50)]
    [Display(Name = "Doğum Yeri")]
    public string? DogumYeri { get; set; }

    [MaxLength(100)]
    [Display(Name = "Eğitim Durumu")]
    public string? EgitimDurumu { get; set; }

    [MaxLength(200)]
    [Display(Name = "Okul")]
    public string? Okul { get; set; }

    // 👪 Aile / Veli Bilgileri
    [MaxLength(50)]
    [Display(Name = "Anne Adı")]
    public string? AnneAdi { get; set; }

    [MaxLength(50)]
    [Display(Name = "Baba Adı")]
    public string? BabaAdi { get; set; }

    [MaxLength(100)]
    [Display(Name = "Veli Adı Soyadı")]
    public string? VeliAdi { get; set; }

    [MaxLength(20)]
    [TurkishPhone(ErrorMessage = "Geçerli bir telefon numarası giriniz.")]
    [Display(Name = "Veli Telefonu")]
    public string? Telefon { get; set; }

    [MaxLength(20)]
    [TurkishPhone(ErrorMessage = "Geçerli bir telefon numarası giriniz.")]
    [Display(Name = "İkinci Telefon")]
    public string? IkinciTelefon { get; set; }

    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
    [MaxLength(100)]
    [Display(Name = "E-posta")]
    public string? Email { get; set; }

    [MaxLength(500)]
    [Display(Name = "Adres")]
    public string? Adres { get; set; }

    [MaxLength(100)]
    [Display(Name = "Şehir")]
    public string? Sehir { get; set; }

    [MaxLength(100)]
    [Display(Name = "İlçe")]
    public string? Ilce { get; set; }

    // 🏥 Tanı Bilgileri
    [MaxLength(500)]
    [Display(Name = "Ana Tanı")]
    public string? AnaTani { get; set; }

    [MaxLength(1000)]
    [Display(Name = "Tanı Detayları")]
    public string? TaniDetaylari { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Tanı Tarihi")]
    public DateTime? TaniTarihi { get; set; }

    [MaxLength(1000)]
    [Display(Name = "Ek Sağlık Bilgileri")]
    public string? EkSaglikBilgileri { get; set; }

    [Display(Name = "Engel Durumu")]
    public bool EngelDurumu { get; set; } = false;

    [MaxLength(200)]
    [Display(Name = "Engel Türü")]
    public string? EngelTuru { get; set; }

    [Display(Name = "Engel Oranı (%)")]
    [Range(0, 100, ErrorMessage = "Engel oranı 0-100 arasında olmalıdır.")]
    public int? EngelOrani { get; set; }

    // 💊 İlaç Bilgileri
    [MaxLength(1000)]
    [Display(Name = "Kullandığı İlaçlar")]
    public string? KullandigiIlaclar { get; set; }

    [MaxLength(500)]
    [Display(Name = "İlaç Dozları")]
    public string? IlacDozlari { get; set; }

    [MaxLength(1000)]
    [Display(Name = "İlaç Yan Etkileri")]
    public string? IlacYanEtkileri { get; set; }

    [MaxLength(500)]
    [Display(Name = "Alerjik Reaksiyonlar")]
    public string? AlerjikReaksiyonlar { get; set; }

    [Display(Name = "İlaç Kullanımı Aktif mi?")]
    public bool IlacKullanimiAktifMi { get; set; } = false;

    // 📸 Fotoğraf
    [MaxLength(500)]
    [Display(Name = "Fotoğraf")]
    public string? Fotograf { get; set; }

    // 📄 Ek Bilgiler
    [MaxLength(1000)]
    [Display(Name = "Notlar")]
    public string? Not { get; set; }


    [Range(0, 100000, ErrorMessage = "Bakiye 0 ile 100.000 TL arasında olmalıdır.")]
    [Precision(10, 2)]
    [Display(Name = "Bakiye (₺)")]
    public decimal Bakiye { get; set; } = 0;

    // 📅 Sistem Bilgileri (moved to AuditableEntity)

    // 🚪 Kurumdan Ayrılma Bilgileri
    [Display(Name = "Kurumdan Ayrıldı mı?")]
    public bool KurumdanAyrildiMi { get; set; } = false;

    [DataType(DataType.Date)]
    [Display(Name = "Ayrılma Tarihi")]
    public DateTime? AyrilmaTarihi { get; set; }

    [Display(Name = "Ayrılma Nedeni Kategorisi")]
    public AyrilmaNedeni? AyrilmaNedeniKategorisi { get; set; }

    [MaxLength(1000)]
    [Display(Name = "Ayrılma Nedeni Detayı")]
    public string? AyrilmaDetayi { get; set; }

    // 🔍 Audit Alanları
    [Display(Name = "Ayrılma İşlemini Yapan Kullanıcı")]
    public int? AyrilmaIsleminiYapanKullaniciId { get; set; }

    [ForeignKey(nameof(AyrilmaIsleminiYapanKullaniciId))]
    public virtual Kullanici? AyrilmaIsleminiYapanKullanici { get; set; }

    [DataType(DataType.DateTime)]
    [Display(Name = "Ayrılma İşlem Tarihi")]
    public DateTime? AyrilmaIslemTarihi { get; set; }


    // 🏷️ Varsayılan Randevu Türü
    [Display(Name = "Varsayılan Randevu Türü")]
    public RandevuTuru VarsayilanRandevuTuru { get; set; } = RandevuTuru.DevamliTakip;

    // 📅 Devamlı Danışan Olma Tarihi
    [Display(Name = "Devamlı Danışan Olma Tarihi")]
    [DataType(DataType.DateTime)]
    public DateTime? DevamliDanisanOlmaTarihi { get; set; }

    // 📝 Değerlendirme Notları
    [MaxLength(1000)]
    [Display(Name = "Değerlendirme Notları")]
    public string? DegerlendirmeNotlari { get; set; }

    // Navigation Properties
    public virtual ICollection<Randevu> Randevular { get; set; } = new List<Randevu>();
    public virtual ICollection<Odeme> Odemeler { get; set; } = new List<Odeme>();
    public virtual ICollection<SeansNotu> SeansNotlari { get; set; } = new List<SeansNotu>();
    public virtual ICollection<GrupSeansiKatilimci> GrupKatilimlari { get; set; } = new List<GrupSeansiKatilimci>();
    public virtual ICollection<AileToplantisi> AileToplantilari { get; set; } = new List<AileToplantisi>();
    public virtual ICollection<DanisanGelisimRaporu> GelisimRaporlari { get; set; } = new List<DanisanGelisimRaporu>();
    public virtual ICollection<DanisanDevamsizlik> Devamsizliklar { get; set; } = new List<DanisanDevamsizlik>();
    public virtual ICollection<EvOdevi> EvOdevleri { get; set; } = new List<EvOdevi>();
    public virtual ICollection<DoktorRaporu> DoktorRaporlari { get; set; } = new List<DoktorRaporu>();
    public virtual ICollection<DanisanDoktor> DanisanDoktorlar { get; set; } = new List<DanisanDoktor>();

    // 🔒 Concurrent Update Protection - RowVersion
    [Timestamp]
    public byte[] RowVersion { get; set; } = Array.Empty<byte>();

    // ✅ Doğum Tarihi Validasyonu
    public static ValidationResult? ValidateDogumTarihi(DateTime dogumTarihi, ValidationContext context)
    {
        return dogumTarihi > DateTime.Today
            ? new ValidationResult("Doğum tarihi bugünden ileri olamaz.")
            : ValidationResult.Success;
    }

    // ✅ TC Kimlik No Validasyonu
    public static ValidationResult? ValidateTcKimlikNo(string? tcKimlikNo, ValidationContext context)
    {
        if (string.IsNullOrEmpty(tcKimlikNo))
            return ValidationResult.Success;

        if (tcKimlikNo.Length != 11 || !tcKimlikNo.All(char.IsDigit))
            return new ValidationResult("TC Kimlik No 11 haneli sayı olmalıdır.");

        // TC Kimlik algoritması kontrolü
        var digits = tcKimlikNo.Select(x => int.Parse(x.ToString())).ToArray();
        
        if (digits[0] == 0)
            return new ValidationResult("TC Kimlik No 0 ile başlayamaz.");

        var oddSum = digits[0] + digits[2] + digits[4] + digits[6] + digits[8];
        var evenSum = digits[1] + digits[3] + digits[5] + digits[7];
        
        if ((oddSum * 7 - evenSum) % 10 != digits[9])
            return new ValidationResult("TC Kimlik No geçersiz.");

        var sum = digits.Take(10).Sum();
        if (sum % 10 != digits[10])
            return new ValidationResult("TC Kimlik No geçersiz.");

        return ValidationResult.Success;
    }

    // 🎯 Computed Properties
    [NotMapped]
    public string RandevuTuruText => VarsayilanRandevuTuru.ToDisplayString();

    [NotMapped]
    public string RandevuTuruBadge => VarsayilanRandevuTuru.GetBadgeClass();

    [NotMapped]
    public string RandevuTuruIcon => VarsayilanRandevuTuru.GetIcon();

    [NotMapped]
    public bool DegerlendirmeDanisaniMi => VarsayilanRandevuTuru == RandevuTuru.Degerlendirme;
}
