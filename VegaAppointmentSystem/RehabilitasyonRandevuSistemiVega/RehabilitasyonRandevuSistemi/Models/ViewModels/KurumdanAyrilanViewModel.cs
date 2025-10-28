using System.ComponentModel.DataAnnotations;
using RehabilitasyonRandevuSistemi.Models.Enums;

namespace RehabilitasyonRandevuSistemi.Models.ViewModels;

/// <summary>
/// 🚪 Kurumdan ayrılan kişilerin (danışan, terapist, personel) bilgilerini tutan ViewModel
/// </summary>
public class KurumdanAyrilanViewModel
{
    /// <summary>
    /// Kişi ID'si
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Ad Soyad
    /// </summary>
    [Display(Name = "Ad Soyad")]
    public string AdSoyad { get; set; } = string.Empty;

    /// <summary>
    /// Kişi tipi (Danışan, Terapist, Personel)
    /// </summary>
    [Display(Name = "Tip")]
    public string Tip { get; set; } = string.Empty;

    /// <summary>
    /// Telefon numarası
    /// </summary>
    [Display(Name = "Telefon")]
    public string? Telefon { get; set; }

    /// <summary>
    /// E-posta adresi
    /// </summary>
    [Display(Name = "E-posta")]
    public string? Email { get; set; }

    /// <summary>
    /// Ayrılma tarihi
    /// </summary>
    [Display(Name = "Ayrılma Tarihi")]
    public DateTime? AyrilmaTarihi { get; set; }

    /// <summary>
    /// Ayrılma nedeni kategorisi
    /// </summary>
    [Display(Name = "Ayrılma Nedeni")]
    public AyrilmaNedeni? AyrilmaNedeni { get; set; }

    /// <summary>
    /// Ayrılma nedeni detayı
    /// </summary>
    [Display(Name = "Ayrılma Detayı")]
    public string? AyrilmaDetayi { get; set; }

    /// <summary>
    /// Ek bilgi (uzmanlık alanı, personel kategorisi vb.)
    /// </summary>
    [Display(Name = "Ek Bilgi")]
    public string EkBilgi { get; set; } = string.Empty;

    /// <summary>
    /// Ek bilgi etiketi (Uzmanlık Alanı, Personel Kategorisi vb.)
    /// </summary>
    [Display(Name = "Ek Bilgi Etiketi")]
    public string EkBilgiLabel { get; set; } = string.Empty;
}
