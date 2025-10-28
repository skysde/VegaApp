using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using RehabilitasyonRandevuSistemi.Data;
using RehabilitasyonRandevuSistemi.Models;
using RehabilitasyonRandevuSistemi.Models.Enums;

namespace RehabilitasyonRandevuSistemi.Services;

/// <summary>
/// 🎨 Renk ayarları yönetim servisi
/// </summary>
public class RenkAyarlariService : IRenkAyarlariService
{
    private readonly ApplicationDbContext _context;
    private readonly IMemoryCache _cache;
    private readonly ILogger<RenkAyarlariService> _logger;

    private const string CACHE_KEY_RANDEVU_DURUMU = "randevu_durumu_renkleri";
    private const string CACHE_KEY_RANDEVU_TURU = "randevu_turu_renkleri";
    private const string CACHE_KEY_ALL_COLORS = "tum_renk_ayarlari";
    private const int CACHE_DURATION_MINUTES = 30;

    public RenkAyarlariService(
        ApplicationDbContext context,
        IMemoryCache cache,
        ILogger<RenkAyarlariService> logger)
    {
        _context = context;
        _cache = cache;
        _logger = logger;
    }

    /// <summary>
    /// Tüm renk ayarlarını getirir
    /// </summary>
    public async Task<List<RandevuRenkAyarlari>> GetAllAsync()
    {
        const string cacheKey = CACHE_KEY_ALL_COLORS;
        
        if (_cache.TryGetValue(cacheKey, out List<RandevuRenkAyarlari>? cachedColors))
        {
            return cachedColors!;
        }

        var renkAyarlari = await _context.RandevuRenkAyarlari
            .Where(ra => ra.AktifMi)
            .OrderBy(ra => ra.RenkTipi)
            .ThenBy(ra => ra.DegerId)
            .ToListAsync();

        _cache.Set(cacheKey, renkAyarlari, TimeSpan.FromMinutes(CACHE_DURATION_MINUTES));
        
        _logger.LogDebug("Renk ayarları cache'den yüklendi: {Count} adet", renkAyarlari.Count);
        
        return renkAyarlari;
    }

    /// <summary>
    /// Randevu durumu renklerini getirir
    /// </summary>
    public async Task<Dictionary<RandevuDurumu, string>> GetRandevuDurumuRenkleriAsync()
    {
        const string cacheKey = CACHE_KEY_RANDEVU_DURUMU;
        
        if (_cache.TryGetValue(cacheKey, out Dictionary<RandevuDurumu, string>? cachedColors))
        {
            return cachedColors!;
        }

        var renkAyarlari = await _context.RandevuRenkAyarlari
            .Where(ra => ra.RenkTipi == "RandevuDurumu" && ra.AktifMi)
            .ToListAsync();

        var renkler = renkAyarlari.ToDictionary(
            ra => (RandevuDurumu)ra.DegerId,
            ra => ra.RenkKodu
        );

        _cache.Set(cacheKey, renkler, TimeSpan.FromMinutes(CACHE_DURATION_MINUTES));
        
        _logger.LogDebug("Randevu durumu renkleri cache'den yüklendi: {Count} adet", renkler.Count);
        
        return renkler;
    }

    /// <summary>
    /// Randevu türü renklerini getirir
    /// </summary>
    public async Task<Dictionary<RandevuTuru, string>> GetRandevuTuruRenkleriAsync()
    {
        const string cacheKey = CACHE_KEY_RANDEVU_TURU;
        
        if (_cache.TryGetValue(cacheKey, out Dictionary<RandevuTuru, string>? cachedColors))
        {
            return cachedColors!;
        }

        var renkAyarlari = await _context.RandevuRenkAyarlari
            .Where(ra => ra.RenkTipi == "RandevuTuru" && ra.AktifMi)
            .ToListAsync();

        var renkler = renkAyarlari.ToDictionary(
            ra => (RandevuTuru)ra.DegerId,
            ra => ra.RenkKodu
        );

        _cache.Set(cacheKey, renkler, TimeSpan.FromMinutes(CACHE_DURATION_MINUTES));
        
        _logger.LogDebug("Danışan tipi renkleri cache'den yüklendi: {Count} adet", renkler.Count);
        
        return renkler;
    }

    /// <summary>
    /// Belirli bir randevu durumu için renk kodu getirir
    /// </summary>
    public async Task<string> GetRandevuDurumuRenkAsync(RandevuDurumu durum)
    {
        var renkler = await GetRandevuDurumuRenkleriAsync();
        
        if (renkler.TryGetValue(durum, out string? renk))
        {
            return renk;
        }

        // Varsayılan renk
        return "#6c757d";
    }

    /// <summary>
    /// Belirli bir randevu türü için renk kodu getirir
    /// </summary>
    public async Task<string> GetRandevuTuruRenkAsync(RandevuTuru tur)
    {
        var renkler = await GetRandevuTuruRenkleriAsync();
        
        if (renkler.TryGetValue(tur, out string? renk))
        {
            return renk;
        }

        // Varsayılan renk
        return "#6c757d";
    }

    /// <summary>
    /// 🚀 Bulk renk lookup - N+1 query'leri önlemek için
    /// </summary>
    public async Task<Dictionary<RandevuDurumu, string>> GetBulkRandevuDurumuRenkleriAsync(IEnumerable<RandevuDurumu> durumlar)
    {
        var renkler = await GetRandevuDurumuRenkleriAsync();
        var result = new Dictionary<RandevuDurumu, string>();
        
        foreach (var durum in durumlar.Distinct())
        {
            result[durum] = renkler.GetValueOrDefault(durum, "#6c757d");
        }
        
        return result;
    }

    /// <summary>
    /// 🚀 Bulk randevu türü renk lookup - N+1 query'leri önlemek için
    /// </summary>
    public async Task<Dictionary<RandevuTuru, string>> GetBulkRandevuTuruRenkleriAsync(IEnumerable<RandevuTuru> turler)
    {
        var renkler = await GetRandevuTuruRenkleriAsync();
        var result = new Dictionary<RandevuTuru, string>();
        
        foreach (var tur in turler.Distinct())
        {
            result[tur] = renkler.GetValueOrDefault(tur, "#6c757d");
        }
        
        return result;
    }

    /// <summary>
    /// Renk ayarlarını günceller
    /// </summary>
    public async Task<bool> UpdateRenkAyarlariAsync(List<RandevuRenkAyarlari> renkAyarlari)
    {
        try
        {
            foreach (var renkAyar in renkAyarlari)
            {
                var mevcutAyar = await _context.RandevuRenkAyarlari
                    .FirstOrDefaultAsync(ra => ra.Id == renkAyar.Id);

                if (mevcutAyar != null)
                {
                    mevcutAyar.RenkKodu = renkAyar.RenkKodu;
                    mevcutAyar.Aciklama = renkAyar.Aciklama;
                    mevcutAyar.GuncellenmeTarihi = DateTime.Now;
                }
            }

            await _context.SaveChangesAsync();
            
            // Cache'i temizle
            await InvalidateCacheAsync();
            
            _logger.LogInformation("Renk ayarları güncellendi: {Count} adet", renkAyarlari.Count);
            
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Renk ayarları güncellenirken hata oluştu");
            return false;
        }
    }

    /// <summary>
    /// Belirli bir renk ayarını günceller
    /// </summary>
    public async Task<bool> UpdateRenkAyarAsync(int id, string renkKodu)
    {
        try
        {
            var renkAyar = await _context.RandevuRenkAyarlari
                .FirstOrDefaultAsync(ra => ra.Id == id);

            if (renkAyar == null)
            {
                _logger.LogWarning("Renk ayarı bulunamadı: {Id}", id);
                return false;
            }

            renkAyar.RenkKodu = renkKodu;
            renkAyar.GuncellenmeTarihi = DateTime.Now;

            await _context.SaveChangesAsync();
            
            // Cache'i temizle
            await InvalidateCacheAsync();
            
            _logger.LogInformation("Renk ayarı güncellendi: {Id} -> {RenkKodu}", id, renkKodu);
            
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Renk ayarı güncellenirken hata oluştu: {Id}", id);
            return false;
        }
    }

    /// <summary>
    /// Varsayılan renkleri geri yükler
    /// </summary>
    public async Task<bool> ResetToDefaultsAsync()
    {
        try
        {
            // Sistem varsayılanı olan kayıtları bul
            var sistemVarsayilanlari = await _context.RandevuRenkAyarlari
                .Where(ra => ra.SistemVarsayilanMi)
                .ToListAsync();

            foreach (var ayar in sistemVarsayilanlari)
            {
                // Varsayılan renkleri geri yükle
                ayar.RenkKodu = GetDefaultColor(ayar.RenkTipi, ayar.DegerId);
                ayar.GuncellenmeTarihi = DateTime.Now;
            }

            await _context.SaveChangesAsync();
            
            // Cache'i temizle
            await InvalidateCacheAsync();
            
            _logger.LogInformation("Renk ayarları varsayılanlara geri yüklendi: {Count} adet", sistemVarsayilanlari.Count);
            
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Renk ayarları varsayılanlara geri yüklenirken hata oluştu");
            return false;
        }
    }

    /// <summary>
    /// Renk ayarlarını cache'den temizler
    /// </summary>
    public async Task InvalidateCacheAsync()
    {
        _cache.Remove(CACHE_KEY_ALL_COLORS);
        _cache.Remove(CACHE_KEY_RANDEVU_DURUMU);
        _cache.Remove(CACHE_KEY_RANDEVU_TURU);
        
        _logger.LogDebug("Renk ayarları cache'i temizlendi");
        
        await Task.CompletedTask;
    }

    /// <summary>
    /// Varsayılan renk kodunu döndürür
    /// </summary>
    private string GetDefaultColor(string renkTipi, int degerId)
    {
        if (renkTipi == "RandevuDurumu")
        {
            return (RandevuDurumu)degerId switch
            {
                RandevuDurumu.Planlandi => "#007bff",
                RandevuDurumu.Geldi => "#28a745",
                RandevuDurumu.Gelmedi => "#dc3545",
                RandevuDurumu.Iptal => "#ffc107",
                _ => "#6c757d"
            };
        }
        else if (renkTipi == "RandevuTuru")
        {
            return (RandevuTuru)degerId switch
            {
                RandevuTuru.Degerlendirme => "#FFA726",
                RandevuTuru.DevamliTakip => "#66BB6A",
                _ => "#6c757d"
            };
        }

        return "#6c757d";
    }

    /// <summary>
    /// Tüm renk ayarlarını getirir (Controller için)
    /// </summary>
    public async Task<List<RandevuRenkAyarlari>> GetAllRenkAyarlariAsync()
    {
        return await GetAllAsync();
    }

    /// <summary>
    /// Belirli bir renk ayarını günceller (Controller için)
    /// </summary>
    public async Task<bool> UpdateRenkAyariAsync(int id, string renkKodu, int? guncelleyenKullaniciId)
    {
        try
        {
            var renkAyari = await _context.RandevuRenkAyarlari.FindAsync(id);
            if (renkAyari == null)
            {
                _logger.LogWarning("Renk ayarı bulunamadı. ID: {Id}", id);
                return false;
            }

            renkAyari.RenkKodu = renkKodu;
            renkAyari.GuncellenmeTarihi = DateTime.Now;
            renkAyari.GuncelleyenKullaniciId = guncelleyenKullaniciId;

            await _context.SaveChangesAsync();
            await InvalidateCacheAsync();
            
            _logger.LogInformation("Renk ayarı güncellendi. ID: {Id}, Renk: {Renk}", id, renkKodu);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Renk ayarı güncellenirken hata oluştu. ID: {Id}", id);
            return false;
        }
    }

    /// <summary>
    /// Renk ayarlarını varsayılanlara sıfırlar (Controller için)
    /// </summary>
    public async Task<bool> ResetRenkAyarlariToDefaultsAsync(int? guncelleyenKullaniciId)
    {
        try
        {
            // Varsayılan renkleri tanımla
            var defaultColors = new Dictionary<string, Dictionary<int, string>>
            {
                ["RandevuDurumu"] = new Dictionary<int, string>
                {
                    [(int)RandevuDurumu.Planlandi] = "#007bff",
                    [(int)RandevuDurumu.Geldi] = "#28a745",
                    [(int)RandevuDurumu.Gelmedi] = "#dc3545",
                    [(int)RandevuDurumu.Iptal] = "#ffc107"
                },
                ["RandevuTuru"] = new Dictionary<int, string>
                {
                    [(int)RandevuTuru.Degerlendirme] = "#FFA726",
                    [(int)RandevuTuru.DevamliTakip] = "#66BB6A"
                }
            };

            // Mevcut renk ayarlarını güncelle
            var existingColors = await _context.RandevuRenkAyarlari.ToListAsync();
            
            foreach (var colorType in defaultColors)
            {
                foreach (var colorValue in colorType.Value)
                {
                    var existingColor = existingColors.FirstOrDefault(c => 
                        c.RenkTipi == colorType.Key && c.DegerId == colorValue.Key);
                    
                    if (existingColor != null)
                    {
                        existingColor.RenkKodu = colorValue.Value;
                        existingColor.GuncellenmeTarihi = DateTime.Now;
                        existingColor.GuncelleyenKullaniciId = guncelleyenKullaniciId;
                    }
                }
            }

            await _context.SaveChangesAsync();
            await InvalidateCacheAsync();
            
            _logger.LogInformation("Renk ayarları varsayılan değerlere sıfırlandı");
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Renk ayarları sıfırlanırken hata oluştu");
            return false;
        }
    }
}
