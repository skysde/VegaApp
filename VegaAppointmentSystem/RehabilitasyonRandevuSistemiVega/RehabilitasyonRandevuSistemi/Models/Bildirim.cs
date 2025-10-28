using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using RehabilitasyonRandevuSistemi.Models.Enums;

namespace RehabilitasyonRandevuSistemi.Models;

/// <summary>
/// 🔔 Sistem bildirimleri - Real-time bildirim sistemi için ana model
/// </summary>
public class Bildirim
{
    [Key]
    public int Id { get; set; }

    // 👤 Alıcı kullanıcı
    [Required(ErrorMessage = "Alıcı kullanıcı zorunludur.")]
    [Display(Name = "Alıcı Kullanıcı")]
    public int AliciKullaniciId { get; set; }

    [ForeignKey(nameof(AliciKullaniciId))]
    public Kullanici AliciKullanici { get; set; } = null!;

    // 📝 Bildirim içeriği
    [Required(ErrorMessage = "Başlık zorunludur.")]
    [StringLength(200, MinimumLength = 3, ErrorMessage = "Başlık 3-200 karakter arasında olmalıdır.")]
    [Display(Name = "Başlık")]
    public string Baslik { get; set; } = string.Empty;

    [Required(ErrorMessage = "Mesaj zorunludur.")]
    [StringLength(1000, MinimumLength = 5, ErrorMessage = "Mesaj 5-1000 karakter arasında olmalıdır.")]
    [Display(Name = "Mesaj")]
    public string Mesaj { get; set; } = string.Empty;

    // 🏷️ Bildirim kategorisi ve öncelik
    [Required(ErrorMessage = "Bildirim tipi zorunludur.")]
    [Display(Name = "Bildirim Tipi")]
    public BildirimTipi Tip { get; set; }

    [Required(ErrorMessage = "Öncelik zorunludur.")]
    [Display(Name = "Öncelik")]
    public BildirimOnceligi Oncelik { get; set; } = BildirimOnceligi.Normal;

    // ✅ Okunma durumu
    [Display(Name = "Okundu mu?")]
    public bool OkunduMu { get; set; } = false;

    // ⏰ Tarih bilgileri
    [Display(Name = "Oluşturma Tarihi")]
    public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

    [Display(Name = "Okunma Tarihi")]
    public DateTime? OkunmaTarihi { get; set; }

    // 🔗 İlgili entity bilgileri
    [StringLength(50, ErrorMessage = "Entity tipi en fazla 50 karakter olabilir.")]
    [Display(Name = "İlgili Entity Tipi")]
    public string? IlgiliEntityTipi { get; set; } // "Randevu", "Devamsizlik" vb.

    [Display(Name = "İlgili Entity ID")]
    public int? IlgiliEntityId { get; set; }

    // 🎯 Action bilgileri
    [StringLength(500, ErrorMessage = "Action URL en fazla 500 karakter olabilir.")]
    [Display(Name = "Action URL")]
    public string? ActionUrl { get; set; } // Tıklanınca gidilecek URL

    [StringLength(50, ErrorMessage = "Icon class en fazla 50 karakter olabilir.")]
    [Display(Name = "Icon Class")]
    public string? IconClass { get; set; } = "fas fa-bell"; // Font Awesome icon class

    // 🎨 Görsel özellikler
    [StringLength(20, ErrorMessage = "Renk kodu en fazla 20 karakter olabilir.")]
    [Display(Name = "Renk Kodu")]
    public string? RenkKodu { get; set; } // Bootstrap renk sınıfı (primary, success, warning, danger)

    // 📊 Ekstra veriler (JSON format)
    [Column(TypeName = "nvarchar(max)")]
    [Display(Name = "Ekstra Veriler")]
    public string? EkstraVeriler { get; set; } // JSON formatında ek bilgiler

    // 📝 Audit alanları
    [Display(Name = "Oluşturan Kullanıcı")]
    public int? OlusturanKullaniciId { get; set; }

    [ForeignKey(nameof(OlusturanKullaniciId))]
    public Kullanici? OlusturanKullanici { get; set; }

    // 🔧 Helper metodlar
    public string GetTipDisplayName()
    {
        return Tip switch
        {
            BildirimTipi.Devamsizlik => "Devamsızlık",
            BildirimTipi.Randevu => "Randevu",
            BildirimTipi.Odeme => "Ödeme",
            BildirimTipi.Izin => "İzin",
            BildirimTipi.Sistem => "Sistem",
            BildirimTipi.Terapist => "Terapist",
            BildirimTipi.Danisan => "Danışan",
            BildirimTipi.Personel => "Personel",
            _ => "Bilinmeyen"
        };
    }

    public string GetOncelikDisplayName()
    {
        return Oncelik switch
        {
            BildirimOnceligi.Dusuk => "Düşük",
            BildirimOnceligi.Normal => "Normal",
            BildirimOnceligi.Yuksek => "Yüksek",
            BildirimOnceligi.Kritik => "Kritik",
            _ => "Normal"
        };
    }

    public string GetOncelikRenkKodu()
    {
        return Oncelik switch
        {
            BildirimOnceligi.Dusuk => "secondary",
            BildirimOnceligi.Normal => "primary",
            BildirimOnceligi.Yuksek => "warning",
            BildirimOnceligi.Kritik => "danger",
            _ => "primary"
        };
    }

    public string GetTipIconClass()
    {
        return Tip switch
        {
            BildirimTipi.Devamsizlik => "fas fa-user-times",
            BildirimTipi.Randevu => "fas fa-calendar-alt",
            BildirimTipi.Odeme => "fas fa-money-bill-wave",
            BildirimTipi.Izin => "fas fa-calendar-check",
            BildirimTipi.Sistem => "fas fa-cog",
            BildirimTipi.Terapist => "fas fa-user-md",
            BildirimTipi.Danisan => "fas fa-user",
            BildirimTipi.Personel => "fas fa-users",
            _ => "fas fa-bell"
        };
    }
}
