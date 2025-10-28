using RehabilitasyonRandevuSistemi.Models;
using RehabilitasyonRandevuSistemi.Models.Enums;

namespace RehabilitasyonRandevuSistemi.Services;

/// <summary>
/// 🎨 Renk ayarları yönetim servisi interface'i
/// </summary>
public interface IRenkAyarlariService
{
    /// <summary>
    /// Tüm renk ayarlarını getirir
    /// </summary>
    Task<List<RandevuRenkAyarlari>> GetAllAsync();

    /// <summary>
    /// Randevu durumu renklerini getirir
    /// </summary>
    Task<Dictionary<RandevuDurumu, string>> GetRandevuDurumuRenkleriAsync();

    /// <summary>
    /// Randevu türü renklerini getirir
    /// </summary>
    Task<Dictionary<RandevuTuru, string>> GetRandevuTuruRenkleriAsync();

    /// <summary>
    /// Belirli bir randevu durumu için renk kodu getirir
    /// </summary>
    Task<string> GetRandevuDurumuRenkAsync(RandevuDurumu durum);

    /// <summary>
    /// Belirli bir randevu türü için renk kodu getirir
    /// </summary>
    Task<string> GetRandevuTuruRenkAsync(RandevuTuru tur);

    /// <summary>
    /// 🚀 Bulk renk lookup - N+1 query'leri önlemek için
    /// </summary>
    Task<Dictionary<RandevuDurumu, string>> GetBulkRandevuDurumuRenkleriAsync(IEnumerable<RandevuDurumu> durumlar);

    /// <summary>
    /// 🚀 Bulk randevu türü renk lookup - N+1 query'leri önlemek için
    /// </summary>
    Task<Dictionary<RandevuTuru, string>> GetBulkRandevuTuruRenkleriAsync(IEnumerable<RandevuTuru> turler);

    /// <summary>
    /// Renk ayarlarını günceller
    /// </summary>
    Task<bool> UpdateRenkAyarlariAsync(List<RandevuRenkAyarlari> renkAyarlari);

    /// <summary>
    /// Belirli bir renk ayarını günceller
    /// </summary>
    Task<bool> UpdateRenkAyarAsync(int id, string renkKodu);

    /// <summary>
    /// Varsayılan renkleri geri yükler
    /// </summary>
    Task<bool> ResetToDefaultsAsync();

    /// <summary>
    /// Renk ayarlarını cache'den temizler
    /// </summary>
    Task InvalidateCacheAsync();

    /// <summary>
    /// Tüm renk ayarlarını getirir (Controller için)
    /// </summary>
    Task<List<RandevuRenkAyarlari>> GetAllRenkAyarlariAsync();

    /// <summary>
    /// Belirli bir renk ayarını günceller (Controller için)
    /// </summary>
    Task<bool> UpdateRenkAyariAsync(int id, string renkKodu, int? guncelleyenKullaniciId);

    /// <summary>
    /// Renk ayarlarını varsayılanlara sıfırlar (Controller için)
    /// </summary>
    Task<bool> ResetRenkAyarlariToDefaultsAsync(int? guncelleyenKullaniciId);
}
