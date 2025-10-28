using System.ComponentModel.DataAnnotations;

namespace RehabilitasyonRandevuSistemi.Models.ViewModels;

/// <summary>
/// 💰 Ödeme ViewModel
/// </summary>
public class OdemeViewModel : BaseViewModel
{
    /// <summary>
    /// Danışan ID
    /// </summary>
    [Display(Name = "Danışan")]
    public int DanisanId { get; set; }

    /// <summary>
    /// Randevu ID
    /// </summary>
    [Display(Name = "Randevu")]
    public int? RandevuId { get; set; }

    /// <summary>
    /// Danışan adı soyadı
    /// </summary>
    [Display(Name = "Danışan")]
    public string DanisanAdSoyad { get; set; } = string.Empty;

    /// <summary>
    /// Ödeme tutarı
    /// </summary>
    [Display(Name = "Tutar")]
    [DataType(DataType.Currency)]
    public decimal Tutar { get; set; }

    /// <summary>
    /// Ödeme tarihi
    /// </summary>
    [Display(Name = "Tarih")]
    [DataType(DataType.Date)]
    public DateTime Tarih { get; set; }

    /// <summary>
    /// Ödeme açıklaması
    /// </summary>
    [Display(Name = "Açıklama")]
    public string? Aciklama { get; set; }


    /// <summary>
    /// Ödeme alındı mı?
    /// </summary>
    [Display(Name = "Ödeme Alındı")]
    public bool OdemeAlindi { get; set; }

    /// <summary>
    /// Oluşturan kullanıcı adı
    /// </summary>
    [Display(Name = "Oluşturan")]
    public string OlusturanKullaniciAdi { get; set; } = string.Empty;

    /// <summary>
    /// Danışanlar listesi (dropdown için)
    /// </summary>
    public List<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem> Danisanlar { get; set; } = new();
}