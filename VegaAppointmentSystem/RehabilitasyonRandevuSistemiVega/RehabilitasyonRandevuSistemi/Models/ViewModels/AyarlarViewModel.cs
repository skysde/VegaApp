using System.ComponentModel.DataAnnotations;

namespace RehabilitasyonRandevuSistemi.Models.ViewModels;

/// <summary>
/// ⚙️ Sistem ayarları için ViewModel
/// </summary>
public class AyarlarViewModel
{
    /// <summary>
    /// Randevu durumu renk ayarları
    /// </summary>
    public List<RandevuDurumuRenkViewModel> RandevuDurumlari { get; set; } = new();

    /// <summary>
    /// Randevu türü renk ayarları
    /// </summary>
    public List<RandevuTuruRenkViewModel> RandevuTurleri { get; set; } = new();
}

/// <summary>
/// 🎨 Randevu durumu renk ayarı
/// </summary>
public class RandevuDurumuRenkViewModel
{
    public int Id { get; set; }
    public string Durum { get; set; } = string.Empty;
    public string RenkKodu { get; set; } = string.Empty;
    public string? Aciklama { get; set; }
}

/// <summary>
/// 🎨 Randevu türü renk ayarı
/// </summary>
public class RandevuTuruRenkViewModel
{
    public int Id { get; set; }
    public string Tur { get; set; } = string.Empty;
    public string RenkKodu { get; set; } = string.Empty;
    public string? Aciklama { get; set; }
}