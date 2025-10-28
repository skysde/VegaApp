using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using RehabilitasyonRandevuSistemi.Models.Enums;

namespace RehabilitasyonRandevuSistemi.Models;

/// <summary>
/// ⚙️ Kullanıcı bildirim ayarları - Her kullanıcının bildirim tercihleri
/// </summary>
public class BildirimAyarlari
{
    [Key]
    public int Id { get; set; }

    // 👤 Kullanıcı ilişkisi
    [Required(ErrorMessage = "Kullanıcı zorunludur.")]
    [Display(Name = "Kullanıcı")]
    public int KullaniciId { get; set; }

    [ForeignKey(nameof(KullaniciId))]
    public Kullanici Kullanici { get; set; } = null!;

    // 🔔 Bildirim tipi ayarları
    [Display(Name = "Devamsızlık Bildirimleri")]
    public bool DevamsizlikBildirimleri { get; set; } = true;

    [Display(Name = "Randevu Bildirimleri")]
    public bool RandevuBildirimleri { get; set; } = true;

    [Display(Name = "Ödeme Bildirimleri")]
    public bool OdemeBildirimleri { get; set; } = true;

    [Display(Name = "İzin Bildirimleri")]
    public bool IzinBildirimleri { get; set; } = true;

    [Display(Name = "Sistem Bildirimleri")]
    public bool SistemBildirimleri { get; set; } = true;

    [Display(Name = "Terapist Bildirimleri")]
    public bool TerapistBildirimleri { get; set; } = true;

    [Display(Name = "Danışan Bildirimleri")]
    public bool DanisanBildirimleri { get; set; } = true;

    [Display(Name = "Personel Bildirimleri")]
    public bool PersonelBildirimleri { get; set; } = true;

    // 📧 Gelecek için email bildirimleri
    [Display(Name = "Email Bildirimleri")]
    public bool EmailBildirimleri { get; set; } = false;

    // 📱 Gelecek için SMS bildirimleri
    [Display(Name = "SMS Bildirimleri")]
    public bool SmsBildirimleri { get; set; } = false;

    // 🔕 Sessiz saatler
    [Display(Name = "Sessiz Başlangıç Saati")]
    public TimeOnly? SessizBaslangicSaati { get; set; }

    [Display(Name = "Sessiz Bitiş Saati")]
    public TimeOnly? SessizBitisSaati { get; set; }

    // 📅 Hafta sonu bildirimleri
    [Display(Name = "Hafta Sonu Bildirimleri")]
    public bool HaftaSonuBildirimleri { get; set; } = false;

    // ⚡ Öncelik filtreleme
    [Display(Name = "Sadece Yüksek Öncelikli")]
    public bool SadeceYuksekOncelikli { get; set; } = false;

    // 📊 Bildirim sıklığı
    [Range(1, 60, ErrorMessage = "Bildirim sıklığı 1-60 dakika arasında olmalıdır.")]
    [Display(Name = "Bildirim Sıklığı (Dakika)")]
    public int BildirimSikligi { get; set; } = 5; // Dakika cinsinden

    // 📝 Audit alanları
    [Display(Name = "Oluşturma Tarihi")]
    public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

    [Display(Name = "Güncelleme Tarihi")]
    public DateTime? GuncellenmeTarihi { get; set; }

    [Display(Name = "Oluşturan Kullanıcı")]
    public int? OlusturanKullaniciId { get; set; }

    [ForeignKey(nameof(OlusturanKullaniciId))]
    public Kullanici? OlusturanKullanici { get; set; }

    // 🔧 Helper metodlar
    public bool IsBildirimTipiAktif(BildirimTipi tip)
    {
        return tip switch
        {
            BildirimTipi.Devamsizlik => DevamsizlikBildirimleri,
            BildirimTipi.Randevu => RandevuBildirimleri,
            BildirimTipi.Odeme => OdemeBildirimleri,
            BildirimTipi.Izin => IzinBildirimleri,
            BildirimTipi.Sistem => SistemBildirimleri,
            BildirimTipi.Terapist => TerapistBildirimleri,
            BildirimTipi.Danisan => DanisanBildirimleri,
            BildirimTipi.Personel => PersonelBildirimleri,
            _ => true
        };
    }

    public bool IsSessizSaat()
    {
        if (!SessizBaslangicSaati.HasValue || !SessizBitisSaati.HasValue)
            return false;

        var simdi = TimeOnly.FromDateTime(DateTime.Now);
        var baslangic = SessizBaslangicSaati.Value;
        var bitis = SessizBitisSaati.Value;

        // Gece yarısını geçen durumlar için
        if (baslangic > bitis)
        {
            return simdi >= baslangic || simdi <= bitis;
        }
        else
        {
            return simdi >= baslangic && simdi <= bitis;
        }
    }

    public bool IsHaftaSonuBildirimiIzinli()
    {
        if (DateTime.Now.DayOfWeek == DayOfWeek.Saturday || DateTime.Now.DayOfWeek == DayOfWeek.Sunday)
        {
            return HaftaSonuBildirimleri;
        }
        return true;
    }

    public void SetDefaultAyarlar()
    {
        DevamsizlikBildirimleri = true;
        RandevuBildirimleri = true;
        OdemeBildirimleri = true;
        IzinBildirimleri = true;
        SistemBildirimleri = true;
        TerapistBildirimleri = true;
        DanisanBildirimleri = true;
        PersonelBildirimleri = true;
        EmailBildirimleri = false;
        SmsBildirimleri = false;
        HaftaSonuBildirimleri = false;
        SadeceYuksekOncelikli = false;
        BildirimSikligi = 5;
    }
}
