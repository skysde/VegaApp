using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RehabilitasyonRandevuSistemi.Models.ViewModels;

/// <summary>
/// 📈 Danışan gelişim raporu için ViewModel
/// </summary>
public class DanisanGelisimRaporuViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Danışan seçimi zorunludur.")]
    [Display(Name = "Danışan")]
    public int DanisanId { get; set; }

    [Required(ErrorMessage = "Rapor tarihi zorunludur.")]
    [DataType(DataType.Date)]
    [Display(Name = "Rapor Tarihi")]
    public DateTime RaporTarihi { get; set; } = DateTime.Today;

    [Required(ErrorMessage = "Rapor dönemi zorunludur.")]
    [StringLength(200, ErrorMessage = "Rapor dönemi en fazla 200 karakter olabilir.")]
    [Display(Name = "Rapor Dönemi")]
    public string RaporDonemi { get; set; } = string.Empty;

    [Required(ErrorMessage = "Genel gelişim durumu zorunludur.")]
    [StringLength(1000, ErrorMessage = "Genel gelişim durumu en fazla 1000 karakter olabilir.")]
    [Display(Name = "Genel Gelişim Durumu")]
    public string GenelGelisimDurumu { get; set; } = string.Empty;

    [StringLength(1000, ErrorMessage = "Hedefler en fazla 1000 karakter olabilir.")]
    [Display(Name = "Hedefler")]
    public string? Hedefler { get; set; }

    [StringLength(1000, ErrorMessage = "Ulaşılan hedefler en fazla 1000 karakter olabilir.")]
    [Display(Name = "Ulaşılan Hedefler")]
    public string? UlasilanHedefler { get; set; }

    [StringLength(1000, ErrorMessage = "Devam eden hedefler en fazla 1000 karakter olabilir.")]
    [Display(Name = "Devam Eden Hedefler")]
    public string? DevamEdenHedefler { get; set; }

    [StringLength(1000, ErrorMessage = "Yeni hedefler en fazla 1000 karakter olabilir.")]
    [Display(Name = "Yeni Hedefler")]
    public string? YeniHedefler { get; set; }

    [StringLength(1000, ErrorMessage = "Öneriler en fazla 1000 karakter olabilir.")]
    [Display(Name = "Öneriler")]
    public string? Oneriler { get; set; }

    [StringLength(1000, ErrorMessage = "Veli önerileri en fazla 1000 karakter olabilir.")]
    [Display(Name = "Veli Önerileri")]
    public string? VeliOnerileri { get; set; }

    // Devamsızlık Özeti
    [Display(Name = "Toplam Seans Sayısı")]
    public int ToplamSeansSayisi { get; set; } = 0;

    [Display(Name = "Katıldığı Seans Sayısı")]
    public int KatildigiSeansSayisi { get; set; } = 0;

    [Display(Name = "Devamsızlık Sayısı")]
    public int DevamsizlikSayisi { get; set; } = 0;

    [Display(Name = "Mazeretli Devamsızlık")]
    public int MazeretliDevamsizlik { get; set; } = 0;

    [Display(Name = "Mazeretsiz Devamsızlık")]
    public int MazeretsizDevamsizlik { get; set; } = 0;

    [Display(Name = "Devam Oranı (%)")]
    [Range(0, 100)]
    public decimal DevamOrani { get; set; } = 0;

    // Gelişim Puanları kaldırıldı - Test sonuçlarından otomatik gelecek

    [StringLength(1000, ErrorMessage = "Gelişim notları en fazla 1000 karakter olabilir.")]
    [Display(Name = "Gelişim Notları")]
    public string? GelisimNotlari { get; set; }

    [Display(Name = "Ek Dosyalar")]
    public IFormFileCollection? EkDosyalar { get; set; }

    [Display(Name = "Mevcut Dosyalar")]
    public List<string> MevcutDosyalar { get; set; } = new List<string>();

    // Navigation Properties
    public string? DanisanAdi { get; set; }
    public string? TerapistAdi { get; set; }

    // Dropdown listesi
    public List<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem>? Danisanlar { get; set; }

    // Hesaplanan özellikler - Test sonuçlarından hesaplanacak

    public string DevamOraniFormatted => $"{DevamOrani:F1}%";

    [NotMapped]
    public bool EkDosyaVar => MevcutDosyalar.Any();
}
