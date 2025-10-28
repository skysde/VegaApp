using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using RehabilitasyonRandevuSistemi.Models.Enums;

namespace RehabilitasyonRandevuSistemi.Models;

/// <summary>
/// 🏥 Danışanlar için doktor raporu modeli
/// Otizmli danışanların başka hastanelere gittiklerinde sunabilecekleri resmi rapor
/// </summary>
public class DoktorRaporu
{
    [Key]
    public int Id { get; set; }

    // 👤 Danışan Bilgileri (Foreign Key)
    [Required(ErrorMessage = "Danışan seçilmelidir.")]
    [Display(Name = "Danışan")]
    public int DanisanId { get; set; }

    [ForeignKey(nameof(DanisanId))]
    public virtual Danisan? Danisan { get; set; }

    // 👨‍⚕️ Terapist Bilgileri (Raporu yazan)
    [Required(ErrorMessage = "Terapist seçilmelidir.")]
    [Display(Name = "Raporu Yazan Terapist")]
    public int TerapistId { get; set; }

    [ForeignKey(nameof(TerapistId))]
    public virtual Terapist? Terapist { get; set; }

    // 📋 Rapor Bilgileri
    [Required(ErrorMessage = "Rapor numarası zorunludur.")]
    [MaxLength(50, ErrorMessage = "Rapor numarası en fazla 50 karakter olabilir.")]
    [Display(Name = "Rapor Numarası")]
    public string RaporNumarasi { get; set; } = string.Empty;

    [Required(ErrorMessage = "Rapor tarihi zorunludur.")]
    [DataType(DataType.Date)]
    [Display(Name = "Rapor Tarihi")]
    public DateTime RaporTarihi { get; set; } = DateTime.Today;

    [MaxLength(200, ErrorMessage = "Rapor türü en fazla 200 karakter olabilir.")]
    [Display(Name = "Rapor Türü")]
    public string? RaporTuru { get; set; } = "Otizm Tanı ve Rehabilitasyon Raporu";

    // 🏥 Tıbbi Bilgiler
    [Required(ErrorMessage = "Ana tanı zorunludur.")]
    [MaxLength(500, ErrorMessage = "Ana tanı en fazla 500 karakter olabilir.")]
    [Display(Name = "Ana Tanı")]
    public string AnaTani { get; set; } = string.Empty;

    [MaxLength(1000, ErrorMessage = "Tanı detayları en fazla 1000 karakter olabilir.")]
    [Display(Name = "Tanı Detayları")]
    public string? TaniDetaylari { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Tanı Tarihi")]
    public DateTime? TaniTarihi { get; set; }

    [MaxLength(200, ErrorMessage = "Engel türü en fazla 200 karakter olabilir.")]
    [Display(Name = "Engel Türü")]
    public string? EngelTuru { get; set; }

    [Range(0, 100, ErrorMessage = "Engel oranı 0-100 arasında olmalıdır.")]
    [Display(Name = "Engel Oranı (%)")]
    public int? EngelOrani { get; set; }

    // 🏥 Rehabilitasyon Süreci
    [Required(ErrorMessage = "Rehabilitasyon başlangıç tarihi zorunludur.")]
    [DataType(DataType.Date)]
    [Display(Name = "Rehabilitasyon Başlangıç Tarihi")]
    public DateTime RehabilitasyonBaslangicTarihi { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Rehabilitasyon Bitiş Tarihi")]
    public DateTime? RehabilitasyonBitisTarihi { get; set; }

    [MaxLength(1000, ErrorMessage = "Uygulanan terapiler en fazla 1000 karakter olabilir.")]
    [Display(Name = "Uygulanan Terapiler")]
    public string? UygulananTerapiler { get; set; }

    [MaxLength(500, ErrorMessage = "Kullanılan ilaçlar en fazla 500 karakter olabilir.")]
    [Display(Name = "Kullanılan İlaçlar")]
    public string? KullanilanIlaclar { get; set; }

    [MaxLength(1000, ErrorMessage = "Seans sayısı ve sıklığı en fazla 1000 karakter olabilir.")]
    [Display(Name = "Seans Sayısı ve Sıklığı")]
    public string? SeansSayisiVeSikligi { get; set; }

    // 📊 Mevcut Durum
    [Required(ErrorMessage = "Mevcut durum değerlendirmesi zorunludur.")]
    [MaxLength(2000, ErrorMessage = "Mevcut durum en fazla 2000 karakter olabilir.")]
    [Display(Name = "Mevcut Durum Değerlendirmesi")]
    public string MevcutDurumDegerlendirmesi { get; set; } = string.Empty;

    [MaxLength(1000, ErrorMessage = "Gelişim alanları en fazla 1000 karakter olabilir.")]
    [Display(Name = "Gelişim Alanları")]
    public string? GelisimAlanlari { get; set; }

    [MaxLength(1000, ErrorMessage = "Zorluk alanları en fazla 1000 karakter olabilir.")]
    [Display(Name = "Zorluk Alanları")]
    public string? ZorlukAlanlari { get; set; }

    // 💊 İlaç ve Tedavi Bilgileri
    [MaxLength(1000, ErrorMessage = "Kullandığı ilaçlar en fazla 1000 karakter olabilir.")]
    [Display(Name = "Kullandığı İlaçlar")]
    public string? KullandigiIlaclar { get; set; }

    [MaxLength(500, ErrorMessage = "İlaç dozları en fazla 500 karakter olabilir.")]
    [Display(Name = "İlaç Dozları")]
    public string? IlacDozlari { get; set; }

    [MaxLength(1000, ErrorMessage = "Diğer tedaviler en fazla 1000 karakter olabilir.")]
    [Display(Name = "Diğer Tedaviler")]
    public string? DigerTedaviler { get; set; }

    // 🎯 Öneriler ve Sonuç
    [Required(ErrorMessage = "Öneriler zorunludur.")]
    [MaxLength(2000, ErrorMessage = "Öneriler en fazla 2000 karakter olabilir.")]
    [Display(Name = "Öneriler")]
    public string Oneriler { get; set; } = string.Empty;

    [MaxLength(1000, ErrorMessage = "Takip önerileri en fazla 1000 karakter olabilir.")]
    [Display(Name = "Takip Önerileri")]
    public string? TakipOnerileri { get; set; }

    [MaxLength(1000, ErrorMessage = "Aile önerileri en fazla 1000 karakter olabilir.")]
    [Display(Name = "Aile Önerileri")]
    public string? AileOnerileri { get; set; }

    // 📄 Rapor Durumu
    [Display(Name = "Rapor Durumu")]
    public RaporDurumu RaporDurumu { get; set; } = RaporDurumu.Taslak;

    [MaxLength(500, ErrorMessage = "Notlar en fazla 500 karakter olabilir.")]
    [Display(Name = "Notlar")]
    public string? Notlar { get; set; }

    // 📅 Sistem Bilgileri
    [Display(Name = "Oluşturma Tarihi")]
    public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

    [Display(Name = "Güncelleme Tarihi")]
    public DateTime? GuncellenmeTarihi { get; set; }

    [Display(Name = "Oluşturan Kullanıcı")]
    public int OlusturanKullaniciId { get; set; }

    [ForeignKey(nameof(OlusturanKullaniciId))]
    public virtual Kullanici? OlusturanKullanici { get; set; }

    [Display(Name = "Güncelleyen Kullanıcı")]
    public int? GuncelleyenKullaniciId { get; set; }

    [ForeignKey(nameof(GuncelleyenKullaniciId))]
    public virtual Kullanici? GuncelleyenKullanici { get; set; }

    [Display(Name = "Aktif mi?")]
    public bool AktifMi { get; set; } = true;

    // NotMapped Properties
    [NotMapped]
    public string DanisanAdi => Danisan?.AdSoyad ?? "";

    [NotMapped]
    public string TerapistAdi => Terapist?.AdSoyad ?? "";

    [NotMapped]
    public string RaporDurumuAdi => RaporDurumu.ToDisplayString();

    [NotMapped]
    public string RaporDurumuRenk => RaporDurumu.GetBadgeClass();

    [NotMapped]
    public string RaporDurumuIcon => RaporDurumu.GetIcon();

    [NotMapped]
    public bool RaporYayinlanabilirMi => RaporDurumu.IsYayinlanabilir();

    [NotMapped]
    public bool RaporDuzenlenebilirMi => RaporDurumu.IsDuzenlenebilir();

    // Eksik property'ler
    [MaxLength(2000, ErrorMessage = "Rapor içeriği en fazla 2000 karakter olabilir.")]
    [Display(Name = "Rapor İçeriği")]
    public string? RaporIcerigi { get; set; }

    [Display(Name = "Toplam Seans Sayısı")]
    public int ToplamSeansSayisi { get; set; }

    [Display(Name = "Katılım Sağlanan Seans Sayısı")]
    public int KatilimSaglananSeansSayisi { get; set; }

    [Display(Name = "Katılım Oranı")]
    public decimal KatilimOrani { get; set; }

    [MaxLength(500, ErrorMessage = "Red nedeni en fazla 500 karakter olabilir.")]
    [Display(Name = "Red Nedeni")]
    public string? RedNedeni { get; set; }

    // 👨‍⚕️ Doktor Referansı (Yeni)
    [Display(Name = "Doktor")]
    public int? DoktorId { get; set; }

    [ForeignKey(nameof(DoktorId))]
    public virtual Doktor? Doktor { get; set; }

    // Fallback Doktor Bilgileri (DoktorId null ise kullanılır)
    [MaxLength(200, ErrorMessage = "Doktor adı en fazla 200 karakter olabilir.")]
    [Display(Name = "Doktor Adı Soyadı")]
    public string? DoktorAdi { get; set; }

    [MaxLength(50, ErrorMessage = "Doktor sicil no en fazla 50 karakter olabilir.")]
    [Display(Name = "Doktor Sicil No")]
    public string? DoktorSicilNo { get; set; }

    [MaxLength(100, ErrorMessage = "Doktor uzmanlık alanı en fazla 100 karakter olabilir.")]
    [Display(Name = "Doktor Uzmanlık Alanı")]
    public string? DoktorUzmanlik { get; set; }

    [MaxLength(200, ErrorMessage = "Doktor kurum en fazla 200 karakter olabilir.")]
    [Display(Name = "Doktor Kurum")]
    public string? DoktorKurum { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Doktor İmza Tarihi")]
    public DateTime? DoktorImzaTarihi { get; set; }

    // Computed Properties
    [NotMapped]
    public bool DoktorBilgileriReferansMi => DoktorId.HasValue;

    [NotMapped]
    public string DoktorAdiGosterim => DoktorBilgileriReferansMi ? (Doktor?.AdSoyad ?? "") : (DoktorAdi ?? "");

    [NotMapped]
    public string DoktorUzmanlikGosterim => DoktorBilgileriReferansMi ? (Doktor?.UzmanlikAlani ?? "") : (DoktorUzmanlik ?? "");

    [NotMapped]
    public string DoktorKurumGosterim => DoktorBilgileriReferansMi ? (Doktor?.HastaneKurum ?? "") : (DoktorKurum ?? "");

    // Navigation Properties
    public virtual ICollection<DanisanDoktor> TakipEdenDoktorlar { get; set; } = new List<DanisanDoktor>();
}

