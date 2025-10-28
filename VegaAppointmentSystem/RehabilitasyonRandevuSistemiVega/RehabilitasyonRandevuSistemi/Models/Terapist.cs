using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using RehabilitasyonRandevuSistemi.Models.Enums;
using RehabilitasyonRandevuSistemi.Models.Base;
using RehabilitasyonRandevuSistemi.Attributes;

namespace RehabilitasyonRandevuSistemi.Models;

/// <summary>
/// 👨‍⚕️ Rehabilitasyon merkezinde çalışan terapistlerin temel bilgilerini tutar.
/// Terapistler bireysel ve grup seansları düzenleyebilir.
/// </summary>
public class Terapist : AuditableEntity
{

    // 👤 Ad Soyad
    [Required(ErrorMessage = "Ad Soyad alanı zorunludur.")]
    [MaxLength(100)]
    [Display(Name = "Ad Soyad")]
    public string AdSoyad { get; set; } = string.Empty;

    // 🧠 Uzmanlık Alanı (Zorunlu)
    [Required(ErrorMessage = "Uzmanlık alanı zorunludur.")]
    [Display(Name = "Uzmanlık Alanı")]
    public int UzmanlikAlaniKategorisiId { get; set; }

    [ForeignKey(nameof(UzmanlikAlaniKategorisiId))]
    public virtual UzmanlikAlaniKategorisi? UzmanlikAlaniKategorisi { get; set; }


    // 📞 Telefon
    [MaxLength(20)]
    [TurkishPhone(ErrorMessage = "Geçerli bir telefon numarası giriniz.")]
    [Display(Name = "Telefon")]
    public string? Telefon { get; set; }

    // 📧 E-Posta
    [MaxLength(100)]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
    [Display(Name = "E-Posta")]
    public string? Email { get; set; }

    // 🆔 Özlük Bilgileri
    [MaxLength(11)]
    [Display(Name = "TC Kimlik No")]
    [TurkishTcKimlik(ErrorMessage = "Geçerli bir TC Kimlik No giriniz.")]
    public string? TcKimlikNo { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Doğum Tarihi")]
    public DateTime? DogumTarihi { get; set; }

    [MaxLength(50)]
    [Display(Name = "Doğum Yeri")]
    public string? DogumYeri { get; set; }

    [Display(Name = "Cinsiyet")]
    public Cinsiyet Cinsiyet { get; set; } = Cinsiyet.Belirtilmemis;

    // 🎓 Eğitim Bilgileri
    [MaxLength(200)]
    [Display(Name = "Mezun Olduğu Okul")]
    public string? MezunOlduguOkul { get; set; }

    [MaxLength(100)]
    [Display(Name = "Bölüm")]
    public string? Bolum { get; set; }

    [MaxLength(100)]
    [Display(Name = "Mezuniyet Yılı")]
    public string? MezuniyetYili { get; set; }

    [MaxLength(200)]
    [Display(Name = "Lisans Derecesi")]
    public string? LisansDerecesi { get; set; }

    [MaxLength(500)]
    [Display(Name = "Sertifikalar")]
    public string? Sertifikalar { get; set; }

    // 💼 İş Deneyimi
    [MaxLength(2000)]
    [Display(Name = "İş Deneyimi")]
    public string? CalistigiYerler { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "İşe Başlama Tarihi")]
    public DateTime? IseBaslamaTarihi { get; set; }

    [MaxLength(100)]
    [Display(Name = "Pozisyon")]
    public string? Pozisyon { get; set; }

    // 📍 Adres Bilgileri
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

    // 📸 Fotoğraf
    [MaxLength(500)]
    [Display(Name = "Fotoğraf")]
    public string? Fotograf { get; set; }

    // 💰 Maaş Bilgileri
    [Range(0, 100000, ErrorMessage = "Maaş 0 ile 100.000 TL arasında olmalıdır.")]
    [Precision(10, 2)]
    [Display(Name = "Maaş (₺)")]
    public decimal? Maas { get; set; }


    // 📝 Not / Açıklama
    [MaxLength(1000)]
    [Display(Name = "Not / Açıklama")]
    public string? Not { get; set; }

    // 🎯 Uzmanlık Alanı Seans Tipi Olarak Kullanılacak
    // SeansTipiId kaldırıldı - artık UzmanlikAlani direkt seans tipi olarak kullanılacak

    // ✅ Aktiflik
    [Display(Name = "Aktif Mi?")]
    public new bool AktifMi { get; set; } = true;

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

    // 📅 Sistem Bilgileri (moved to AuditableEntity)

    // 🔐 Kullanıcı bağlantısı (Opsiyonel)
    [MaxLength(450)]
    [Display(Name = "Kullanıcı ID")]
    public string? KullaniciId { get; set; }

    // Navigation Properties
    public virtual ICollection<Danisan> Danisanlar { get; set; } = new List<Danisan>();
    public virtual ICollection<Randevu> Randevular { get; set; } = new List<Randevu>();
    public virtual ICollection<SeansNotu> SeansNotlari { get; set; } = new List<SeansNotu>();
    public virtual ICollection<TerapistDevamsizlik> Devamsizliklar { get; set; } = new List<TerapistDevamsizlik>();
    public virtual ICollection<TerapistIzin> Izinler { get; set; } = new List<TerapistIzin>();
    public virtual ICollection<TerapistMaas> Maaslar { get; set; } = new List<TerapistMaas>();
    public virtual ICollection<EvOdevi> VerilenOdevler { get; set; } = new List<EvOdevi>();
    public virtual ICollection<DoktorRaporu> YazilanRaporlar { get; set; } = new List<DoktorRaporu>();
}
