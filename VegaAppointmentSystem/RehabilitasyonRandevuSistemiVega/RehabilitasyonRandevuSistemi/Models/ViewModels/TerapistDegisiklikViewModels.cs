using System.ComponentModel.DataAnnotations;

namespace RehabilitasyonRandevuSistemi.Models.ViewModels;

/// <summary>
/// 🔄 Terapist değişikliği seçenekleri DTO'su
/// </summary>
public class TerapistDegisiklikSecenekDto
{
    /// <summary>
    /// Gelecek randevu sayısı
    /// </summary>
    public int GelecekRandevuSayisi { get; set; }

    /// <summary>
    /// Seçim gerekmez mi? (Gelecek randevu yoksa true)
    /// </summary>
    public bool SecimGerekmez { get; set; }

    /// <summary>
    /// Randevu müsaitlik durumları
    /// </summary>
    public List<RandevuMusaitlikDto> RandevuMusaitlikler { get; set; } = new();

    /// <summary>
    /// Kullanıcıya sunulacak seçenekler
    /// </summary>
    public List<string> Secenekler { get; set; } = new();

    /// <summary>
    /// Eski terapist ID
    /// </summary>
    public int EskiTerapistId { get; set; }

    /// <summary>
    /// Yeni terapist ID
    /// </summary>
    public int YeniTerapistId { get; set; }

    /// <summary>
    /// Eski terapist adı
    /// </summary>
    public string EskiTerapistAdi { get; set; } = string.Empty;

    /// <summary>
    /// Yeni terapist adı
    /// </summary>
    public string YeniTerapistAdi { get; set; } = string.Empty;
}

/// <summary>
/// 📅 Randevu müsaitlik durumu DTO'su
/// </summary>
public class RandevuMusaitlikDto
{
    /// <summary>
    /// Randevu ID
    /// </summary>
    public int RandevuId { get; set; }

    /// <summary>
    /// Randevu tarihi
    /// </summary>
    public DateTime Tarih { get; set; }

    /// <summary>
    /// Müsait mi?
    /// </summary>
    public bool MusaitMi { get; set; }

    /// <summary>
    /// Danışan adı
    /// </summary>
    public string DanisanAdi { get; set; } = string.Empty;

    /// <summary>
    /// Randevu süresi (dakika)
    /// </summary>
    public int Sure { get; set; }

    /// <summary>
    /// Çakışma nedeni (müsait değilse)
    /// </summary>
    public string? CakismaNedeni { get; set; }
}

/// <summary>
/// 🔄 Terapist değişikliği isteği DTO'su
/// </summary>
public class TerapistDegisiklikIstekDto
{
    /// <summary>
    /// Danışan ID
    /// </summary>
    [Required]
    public int DanisanId { get; set; }

    /// <summary>
    /// Yeni terapist ID
    /// </summary>
    [Required]
    public int YeniTerapistId { get; set; }

    /// <summary>
    /// Seçilen seçenek
    /// </summary>
    [Required]
    public string Secenek { get; set; } = string.Empty;

    /// <summary>
    /// Değişiklik notu
    /// </summary>
    [StringLength(500)]
    public string? Not { get; set; }

    /// <summary>
    /// İşlemi yapan kullanıcı ID
    /// </summary>
    [Required]
    public int KullaniciId { get; set; }
}

/// <summary>
/// 📊 Terapist değişikliği sonuç DTO'su
/// </summary>
public class TerapistDegisiklikSonucDto
{
    /// <summary>
    /// İşlem başarılı mı?
    /// </summary>
    public bool Basarili { get; set; }

    /// <summary>
    /// Mesaj
    /// </summary>
    public string Mesaj { get; set; } = string.Empty;

    /// <summary>
    /// Aktarılan randevu sayısı
    /// </summary>
    public int AktarilanRandevuSayisi { get; set; }

    /// <summary>
    /// İptal edilen randevu sayısı
    /// </summary>
    public int IptalEdilenRandevuSayisi { get; set; }

    /// <summary>
    /// Hata detayları
    /// </summary>
    public List<string> HataDetaylari { get; set; } = new();
}
