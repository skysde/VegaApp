using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using RehabilitasyonRandevuSistemi.Models.Enums;
using RehabilitasyonRandevuSistemi.Attributes;
using RehabilitasyonRandevuSistemi.Extensions;

namespace RehabilitasyonRandevuSistemi.Models;

/// <summary>
/// 📆 Bireysel veya grup seanslarını temsil eden randevu modelidir.
/// </summary>
public class Randevu
{
    [Key]
    public int Id { get; set; }

    // 👤 Danışan (grup seanslarında boş olabilir)
    [Display(Name = "Danışan")]
    public int? DanisanId { get; set; }

    // Navigation Properties
    public virtual Danisan? Danisan { get; set; }

    // 👨‍⚕️ Terapist (zorunlu)
    [Required(ErrorMessage = "Terapist seçilmelidir.")]
    [Display(Name = "Terapist")]
    public int TerapistId { get; set; }

    public virtual Terapist? Terapist { get; set; }

    // 🧠 Uzmanlık Alanı (Terapistin uzmanlık alanı)
    [Display(Name = "Uzmanlık Alanı")]
    public int? UzmanlikAlaniKategorisiId { get; set; } // ✅ Nullable yapıldı - eski randevularda NULL olabiliyor

    [ForeignKey(nameof(UzmanlikAlaniKategorisiId))]
    public virtual UzmanlikAlaniKategorisi? UzmanlikAlaniKategorisi { get; set; } // ✅ Nullable



    // 👥 Grup Seansı Özellikleri
    [Display(Name = "Grup Seansı mı?")]
    public bool GrupSeansiMi { get; set; } = false;

    [Display(Name = "Maksimum Katılımcı")]
    [Range(1, 50, ErrorMessage = "Maksimum katılımcı sayısı 1-50 arasında olmalıdır.")]
    public int? MaksimumKatilimci { get; set; }


    [Display(Name = "Grup Süresi (Dakika)")]
    [Range(15, 480, ErrorMessage = "Grup süresi 15-480 dakika arasında olmalıdır.")]
    public int? GrupSuresi { get; set; }

    // 👥 Grup Katılımcıları
    public virtual ICollection<GrupSeansiKatilimci> GrupKatilimcilar { get; set; } = new List<GrupSeansiKatilimci>();

    // 🔁 Tekrarlayan Randevu Bilgileri
    [Display(Name = "Tekrarlayan Randevu Grup ID")]
    public Guid? TekrarlayanRandevuGrupId { get; set; }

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

    [ForeignKey(nameof(AnaTekrarRandevuId))]
    public virtual Randevu? AnaTekrarRandevu { get; set; }

    [Display(Name = "Yerine Oluşturulan Randevu")]
    public int? YerineOlusturulanRandevuId { get; set; }

    [ForeignKey(nameof(YerineOlusturulanRandevuId))]
    public virtual Randevu? YerineOlusturulanRandevu { get; set; }

    // 📅 Zaman aralığı
    [Required(ErrorMessage = "Başlangıç zamanı girilmelidir.")]
    [Display(Name = "Başlangıç Zamanı")]
    public DateTime Baslangic { get; set; }

    [Required(ErrorMessage = "Bitiş zamanı girilmelidir.")]
    [Display(Name = "Bitiş Zamanı")]
    [DateRange("Baslangic", "Bitis", ErrorMessage = "Bitiş zamanı başlangıç zamanından sonra olmalıdır.")]
    public DateTime Bitis { get; set; }

    // 📌 Randevu Durumu
    [Required(ErrorMessage = "Randevu durumu seçilmelidir.")]
    [Display(Name = "Durum")]
    public Models.Enums.RandevuDurumu RandevuDurumu { get; set; } = Models.Enums.RandevuDurumu.Planlandi;

    // 🏷️ Randevu Türü (Değerlendirme vs Devamlı Takip)
    [Display(Name = "Randevu Türü")]
    public RandevuTuru RandevuTuru { get; set; } = RandevuTuru.DevamliTakip;

    // 📋 Değerlendirme Randevusu mu? (Computed property)
    [NotMapped]
    public bool DegerlendirmeMi => RandevuTuru == RandevuTuru.Degerlendirme;


    // 🎯 Okunabilir durum adı (UI için)
    [NotMapped]
    public string RandevuDurumuAdi => RandevuDurumu.ToDisplayString();

    // 🏷️ Okunabilir randevu türü adı (UI için)
    [NotMapped]
    public string RandevuTuruAdi => RandevuTuru.ToDisplayString();

    // 📋 Değerlendirme etiketi (UI için)
    [NotMapped]
    public string DegerlendirmeEtiketi => DegerlendirmeMi ? "📋 Değerlendirme" : "";

    // 📝 Terapist Notu
    [MaxLength(1000)]
    [Display(Name = "Seans Notu")]
    public string? Not { get; set; }

    // 📝 Randevu Kayıt Notu (randevu oluşturulurken sekreter tarafından girilir)
    [MaxLength(1000)]
    [Display(Name = "Randevu Kayıt Notu")]
    public string? OnKayitNotu { get; set; }

    [Display(Name = "Randevu Kayıt Notu Kullanıcı")] 
    public int? OnKayitNotuOlusturanKullaniciId { get; set; }

    [ForeignKey(nameof(OnKayitNotuOlusturanKullaniciId))]
    public virtual Kullanici? OnKayitNotuOlusturanKullanici { get; set; }

    [Display(Name = "Randevu Kayıt Notu Tarihi")] 
    public DateTime? OnKayitNotuTarihi { get; set; }

    // 🚫 İptal Edildiyse Açıklama
    [MaxLength(250)]
    [Display(Name = "İptal Nedeni")]
    public string? IptalNedeni { get; set; }

    // 💵 Ücret bilgisi
    [Range(0, 9999, ErrorMessage = "Geçerli bir ücret giriniz.")]
    [Display(Name = "Ücret (₺)")]
    [Precision(10, 2)]
    public decimal? Ucret { get; set; }

    // ✅ Ödeme Alındı mı?
    [Display(Name = "Ödeme Alındı mı?")]
    public bool OdemeAlindi { get; set; } = false;

    // 💰 Ödeme Durumu (UI için)
    [NotMapped]
    public string OdemeDurumu => OdemeAlindi ? "Ödendi" : "Ödenmedi";

    // 📅 Kayıt Zamanı
    [Display(Name = "Kayıt Tarihi")]
    public DateTime KayitTarihi { get; set; } = DateTime.Now;

    // 📅 Oluşturma Zamanı
    [Display(Name = "Oluşturma Tarihi")]
    public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

    // 👤 Oluşturan Kullanıcı
    [Display(Name = "Oluşturan Kullanıcı")]
    public int OlusturanKullaniciId { get; set; }

    public virtual Kullanici? OlusturanKullanici { get; set; }

    // 📅 Güncelleme Zamanı
    [Display(Name = "Güncelleme Tarihi")]
    public DateTime? GuncellenmeTarihi { get; set; }

    // 👤 Güncelleyen Kullanıcı
    [Display(Name = "Güncelleyen Kullanıcı")]
    public int? GuncelleyenKullaniciId { get; set; }

    public virtual Kullanici? GuncelleyenKullanici { get; set; }

    // 🧾 İşlem Logu
    [MaxLength(2000)]
    [Display(Name = "İşlem Geçmişi")]
    public string? DegisiklikLogu { get; set; }

    // 📝 Notlar
    [MaxLength(1000)]
    [Display(Name = "Notlar")]
    public string? Notlar { get; set; }

    // ⏹️ Randevu aktif mi?
    [Display(Name = "Aktif mi?")]
    public bool AktifMi { get; set; } = true;

    // 💰 Ödeme kayıtları
    public virtual ICollection<Odeme> Odemeler { get; set; } = new List<Odeme>();
    
    // 📝 Seans notu (1:1 ilişki)
    public virtual SeansNotu? SeansNotu { get; set; }

    // NotMapped property'ler (UI için)
    [NotMapped]
    public string Durum => RandevuDurumu.ToDisplayString();

    [NotMapped]
    public bool IptalMi => RandevuDurumu.IsCancelled();

    [NotMapped]
    public TimeSpan Saat => Baslangic.TimeOfDay;

    [NotMapped]
    public int GrupKatilimciSayisi => GrupKatilimcilar?.Count ?? 0;
}
