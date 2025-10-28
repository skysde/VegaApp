using System.ComponentModel.DataAnnotations;
using RehabilitasyonRandevuSistemi.Models.Enums;

namespace RehabilitasyonRandevuSistemi.Models.ViewModels;

/// <summary>
/// 👥 Grup seansı oluşturma/düzenleme için ViewModel
/// </summary>
public class GrupSeansiViewModel
{
    public int Id { get; set; }
    
    [Required(ErrorMessage = "Terapist seçilmelidir.")]
    [Display(Name = "Terapist")]
    public int TerapistId { get; set; }
    
    [Display(Name = "Danışan ID")]
    public int? DanisanId { get; set; }
    
    [Required(ErrorMessage = "Uzmanlık alanı seçilmelidir.")]
    [Display(Name = "Uzmanlık Alanı")]
    public int UzmanlikAlaniKategorisiId { get; set; }
    
    [Required(ErrorMessage = "Başlangıç zamanı girilmelidir.")]
    [Display(Name = "Başlangıç Zamanı")]
    public DateTime Baslangic { get; set; }
    
    [Required(ErrorMessage = "Bitiş zamanı girilmelidir.")]
    [Display(Name = "Bitiş Zamanı")]
    public DateTime Bitis { get; set; }
    
    [Required(ErrorMessage = "Maksimum katılımcı sayısı belirtilmelidir.")]
    [Range(2, 50, ErrorMessage = "Maksimum katılımcı sayısı 2-50 arasında olmalıdır.")]
    [Display(Name = "Maksimum Katılımcı")]
    public int MaksimumKatilimci { get; set; } = 5;
    
    [StringLength(1000, ErrorMessage = "Not en fazla 1000 karakter olabilir.")]
    [Display(Name = "Not")]
    public string? Not { get; set; }
    
    [Range(0.01, 99999.99, ErrorMessage = "Ücret 0.01 ile 99.999,99 TL arasında olmalıdır.")]
    [Display(Name = "Grup Seansı Ücreti (₺)")]
    public decimal? Ucret { get; set; }
    
    [Required(ErrorMessage = "En az 2 katılımcı seçilmelidir.")]
    [MinLength(2, ErrorMessage = "En az 2 katılımcı seçilmelidir.")]
    [Display(Name = "Katılımcılar")]
    public List<GrupSeansiKatilimciInput> Katilimcilar { get; set; } = new();
    
    // Navigation properties for dropdowns
    public List<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem> Terapistler { get; set; } = new();
    public List<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem> UzmanlikAlanlari { get; set; } = new();
    public List<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem> Danisanlar { get; set; } = new();
    
    // Computed properties
    [Display(Name = "Süre (Dakika)")]
    public int SureDakika => (int)(Bitis - Baslangic).TotalMinutes;
    
    [Display(Name = "Toplam Ücret")]
    public decimal ToplamUcret => Katilimcilar?.Sum(k => k.Ucret) ?? 0;
    
    [Display(Name = "Toplam Ödenen")]
    public decimal ToplamOdenen => 0; // Ödeme takibi Odeme tablosundan yapılacak
    
    [Display(Name = "Toplam Borç")]
    public decimal ToplamBorc => ToplamUcret - ToplamOdenen;
}

/// <summary>
/// 👤 Grup seansı katılımcı girişi için ViewModel
/// </summary>
public class GrupSeansiKatilimciInput
{
    [Required(ErrorMessage = "Danışan seçilmelidir.")]
    [Display(Name = "Danışan")]
    public int DanisanId { get; set; }
    
    [Required(ErrorMessage = "Ücret belirtilmelidir.")]
    [Range(0.01, 99999.99, ErrorMessage = "Ücret 0.01 ile 99.999,99 TL arasında olmalıdır.")]
    [Display(Name = "Ücret (₺)")]
    public decimal Ucret { get; set; }
    
    
    [StringLength(500, ErrorMessage = "Not en fazla 500 karakter olabilir.")]
    [Display(Name = "Katılım Notu")]
    public string? Not { get; set; }
    
    // Computed properties
    public string DanisanAdi { get; set; } = string.Empty;
}

/// <summary>
/// 👤 Grup seansı katılımcı görüntüleme için ViewModel
/// </summary>
public class GrupSeansiKatilimciViewModel
{
    public int Id { get; set; }
    public int DanisanId { get; set; }
    public string DanisanAdi { get; set; } = string.Empty;
    public decimal Ucret { get; set; }
    public RandevuDurumu KatilimDurumu { get; set; }
    public DateTime KatilimTarihi { get; set; }
    public string? Not { get; set; }

    // Computed properties
    public bool KatildiMi => KatilimDurumu == RandevuDurumu.Geldi;
    public string KatilimDurumuText => KatilimDurumu switch
    {
        RandevuDurumu.Planlandi => "Planlandı",
        RandevuDurumu.Geldi => "Katıldı",
        RandevuDurumu.Gelmedi => "Katılmadı",
        RandevuDurumu.Iptal => "İptal",
        _ => "Bilinmiyor"
    };
    public string KatilimDurumuRenk => KatilimDurumu switch
    {
        RandevuDurumu.Planlandi => "primary",
        RandevuDurumu.Geldi => "success",
        RandevuDurumu.Gelmedi => "warning",
        RandevuDurumu.Iptal => "danger",
        _ => "secondary"
    };
}
