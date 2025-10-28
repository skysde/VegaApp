using System.ComponentModel.DataAnnotations;

namespace RehabilitasyonRandevuSistemi.Models.ViewModels;

/// <summary>
/// 🔄 Randevu aktarım DTO'su
/// </summary>
public class RandevuAktarimDto
{
    public int RandevuId { get; set; }
    public string DanisanAdi { get; set; } = string.Empty;
    public DateTime TarihSaat { get; set; }
    public string UzmanlikAlani { get; set; } = string.Empty;
    public List<TerapistSecenekDto> UygunTerapistler { get; set; } = new List<TerapistSecenekDto>();
    public int? SecilenTerapistId { get; set; }
    public bool CakismaVar { get; set; }
}

/// <summary>
/// 👨‍⚕️ Terapist seçenek DTO'su
/// </summary>
public class TerapistSecenekDto
{
    public int Id { get; set; }
    public string AdSoyad { get; set; } = string.Empty;
    public string UzmanlikAlani { get; set; } = string.Empty;
    public bool MusaitMi { get; set; }
    /// <summary>
    /// Uzmanlık alanı eşleşiyor mu? (aynı uzmanlık alanı öncelik için)
    /// </summary>
    public bool UzmanlikAlaniEslesiyor { get; set; }
}

/// <summary>
/// 📋 Randevu aktarım log DTO'su
/// </summary>
public class RandevuAktarimLogDto
{
    public int Id { get; set; }
    public int RandevuId { get; set; }
    public string EskiTerapistAdi { get; set; } = string.Empty;
    public string YeniTerapistAdi { get; set; } = string.Empty;
    public string AktaranKullaniciAdi { get; set; } = string.Empty;
    public DateTime AktarimTarihi { get; set; }
    public DateTime? RandevuTarihi { get; set; }
}

/// <summary>
/// 📝 Randevu aktarım isteği
/// </summary>
public class RandevuAktarimRequest
{
    [Required(ErrorMessage = "İzin ID'si zorunludur")]
    public int IzinId { get; set; }
    
    [Required(ErrorMessage = "Aktarım listesi zorunludur")]
    public List<RandevuAktarimDto> Aktarimlar { get; set; } = new List<RandevuAktarimDto>();
}
