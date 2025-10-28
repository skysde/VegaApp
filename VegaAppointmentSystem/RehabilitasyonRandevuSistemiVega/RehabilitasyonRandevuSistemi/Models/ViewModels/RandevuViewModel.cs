using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.Rendering;
using RehabilitasyonRandevuSistemi.Models.Enums;

namespace RehabilitasyonRandevuSistemi.Models.ViewModels;

/// <summary>
/// 📅 Randevu oluşturma ve düzenleme için ViewModel
/// </summary>
public class RandevuViewModel
{
    public int? Id { get; set; } // Düzenleme için

    [Required(ErrorMessage = "Danışan seçimi zorunludur")]
    [Display(Name = "Danışan")]
    public int DanisanId { get; set; }

    // 👥 Çoklu danışan seçimi (grup seansları için)
    [Display(Name = "Katılımcı Danışanlar")]
    public List<int> DanisanIdleri { get; set; } = new List<int>();

    // 🧠 Seans tipine göre grup/bireysel belirleme
    [Display(Name = "Grup Seansı mı?")]
    public bool GrupSeansiMi { get; set; } = false;

    // 👥 Grup Seansı Özellikleri
    [Display(Name = "Maksimum Katılımcı")]
    [Range(1, 50, ErrorMessage = "Maksimum katılımcı sayısı 1-50 arasında olmalıdır.")]
    public int? MaksimumKatilimci { get; set; }


    [Display(Name = "Grup Süresi (Dakika)")]
    [Range(15, 480, ErrorMessage = "Grup süresi 15-480 dakika arasında olmalıdır.")]
    public int? GrupSuresi { get; set; }

    // 👥 Grup Katılımcı Sayısı (UI için)
    [NotMapped]
    public int GrupKatilimciSayisi => DanisanIdleri?.Count ?? 0;

    // 👥 Grup Katılımcı İsimleri (UI için)
    [NotMapped]
    public List<string> GrupKatilimciIsimleri { get; set; } = new List<string>();

    [NotMapped]
    public string GrupKatilimciIsimleriText => string.Join(", ", GrupKatilimciIsimleri);

    [Required(ErrorMessage = "Terapist seçimi zorunludur")]
    [Display(Name = "Terapist")]
    public int TerapistId { get; set; }

    [Required(ErrorMessage = "Uzmanlık alanı belirtilmelidir")]
    [Display(Name = "Uzmanlık Alanı")]
    public int UzmanlikAlaniKategorisiId { get; set; }

    [Required(ErrorMessage = "Randevu durumu seçimi zorunludur")]
    [Display(Name = "Randevu Durumu")]
    public Models.Enums.RandevuDurumu RandevuDurumu { get; set; } = Models.Enums.RandevuDurumu.Geldi;

    // 📅 Başlangıç zamanı
    [Required(ErrorMessage = "Başlangıç zamanı zorunludur.")]
    [Display(Name = "Başlangıç Zamanı")]
    [DataType(DataType.DateTime)]
    [FutureDate(ErrorMessage = "Randevu tarihi gelecekte olmalıdır.")]
    public DateTime Baslangic { get; set; } = DateTime.Now.AddHours(1);

    // ⏱️ Seans Süresi (dakika)
    [Required(ErrorMessage = "Seans süresi belirtilmelidir.")]
    [Range(15, 480, ErrorMessage = "Seans süresi 15 ile 480 dakika arasında olmalıdır.")]
    [Display(Name = "Seans Süresi (Dakika)")]
    public int SureDakika { get; set; } = 40; // Varsayılan 40 dakika

    // 📅 Bitiş zamanı (otomatik hesaplanacak)
    [Display(Name = "Bitiş Zamanı")]
    [DataType(DataType.DateTime)]
    public DateTime Bitis { get; set; } = DateTime.Now.AddHours(2);

    [Display(Name = "Ücret (₺)")]
    [Range(0, 10000, ErrorMessage = "Ücret 0 ile 10.000 TL arasında olmalıdır")]
    [DataType(DataType.Currency)]
    public decimal? Ucret { get; set; }

    [Display(Name = "Seans Notu")]
    [StringLength(1000, ErrorMessage = "Not en fazla 1000 karakter olabilir")]
    public string? Not { get; set; }

    [Display(Name = "İptal Nedeni")]
    [StringLength(250, ErrorMessage = "İptal nedeni en fazla 250 karakter olabilir")]
    public string? IptalNedeni { get; set; }

    [Display(Name = "Ödeme Alındı")]
    public bool OdemeAlindi { get; set; }

    [Display(Name = "Grup Seansı")]
    public int? GrupId { get; set; }

    // 🏷️ Randevu Türü (Değerlendirme vs Devamlı Takip)
    [Display(Name = "Randevu Türü")]
    public RandevuTuru RandevuTuru { get; set; } = RandevuTuru.DevamliTakip;

    // 📋 Değerlendirme Randevusu mu? (UI'da etiket için)
    [Display(Name = "Değerlendirme Randevusu mu?")]
    public bool DegerlendirmeMi { get; set; } = false;

    // Navigation properties için display fields - Controller'da kullanılıyor
    public string? DanisanAdSoyad { get; set; }
    public string? TerapistAdSoyad { get; set; }
    public string? UzmanlikAlaniAd { get; set; }
    public string? DurumAd { get; set; }
    public string? DurumRenk { get; set; }
    
    // AutoMapper/Service'de kullanılan alternatif isimlendirmeler
    public string? DanisanAdi { get; set; }
    
    // 📊 Randevu durumu
    [Display(Name = "Aktif mi?")]
    public bool AktifMi { get; set; } = true;
    public string? TerapistAdi { get; set; }
    public string? UzmanlikAlaniAdi { get; set; }
    public string? RandevuDurumuAdi { get; set; }
    public string? RandevuDurumuRenk { get; set; }

    // Dropdown listesi - Controller'da set ediliyor
    public List<SelectListItem>? Danisanlar { get; set; }
    public List<SelectListItem>? Terapistler { get; set; }
    // SeansTipleri kaldırıldı - artık Terapist.UzmanlikAlani kullanılıyor
    public List<SelectListItem>? RandevuDurumlari { get; set; }
    
    // 🏷️ Randevu türü (filtreleme için) - Duplicate kaldırıldı

    // 🔁 Tekrarlayan Randevu Bilgileri
    [Display(Name = "Tekrarlayan mı?")]
    public bool TekrarlayanMi { get; set; } = false;

    [Display(Name = "Tekrar Periyodu")]
    public TekrarPeriyodu? TekrarPeriyodu { get; set; }

    [Display(Name = "Tekrar Sayısı")]
    public int? TekrarSayisi { get; set; }

    [Display(Name = "Sıra No")]
    public int? TekrarSiraNo { get; set; }

    [Display(Name = "Ana Randevu")]
    public int? AnaTekrarRandevuId { get; set; }

    [Display(Name = "Yerine Oluşturulan Randevu")]
    public int? YerineOlusturulanRandevuId { get; set; }

    // 📝 Randevu Kayıt Notu
    [Display(Name = "Randevu Kayıt Notu")]
    [StringLength(1000, ErrorMessage = "Randevu kayıt notu en fazla 1000 karakter olabilir")]
    public string? OnKayitNotu { get; set; }

    [Display(Name = "Randevu Kayıt Notu Kullanıcı")]
    public int? OnKayitNotuOlusturanKullaniciId { get; set; }

    [Display(Name = "Randevu Kayıt Notu Tarihi")]
    public DateTime? OnKayitNotuTarihi { get; set; }

    // 💰 Ödeme Durumu
    [Display(Name = "Ödeme Durumu")]
    public string? OdemeDurumu { get; set; }
}

/// <summary>
/// 🔍 Gelecek tarih validasyonu için custom attribute
/// </summary>
public class FutureDateAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is DateTime dateTime)
        {
            if (dateTime <= DateTime.Now)
            {
                return new ValidationResult(ErrorMessage ?? "Tarih gelecekte olmalıdır.");
            }
        }
        return ValidationResult.Success;
    }
}
