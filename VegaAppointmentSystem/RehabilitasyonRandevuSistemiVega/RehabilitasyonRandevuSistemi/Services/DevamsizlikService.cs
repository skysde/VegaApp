using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using RehabilitasyonRandevuSistemi.Models.Enums;
using Microsoft.Extensions.Logging;
using RehabilitasyonRandevuSistemi.Data;
using RehabilitasyonRandevuSistemi.Models;
using RehabilitasyonRandevuSistemi.Models.Common;
using RehabilitasyonRandevuSistemi.Models.ViewModels;

namespace RehabilitasyonRandevuSistemi.Services;

/// <summary>
/// 📅 Devamsızlık yönetimi servisi implementasyonu
/// </summary>
public class DevamsizlikService : IDevamsizlikService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<DevamsizlikService> _logger;
    private readonly IMemoryCache _cache;
    private readonly ICacheService _cacheService;
    private readonly IBildirimService _bildirimService;
    private readonly ISystemHubService _systemHubService;

    public DevamsizlikService(ApplicationDbContext context, ILogger<DevamsizlikService> logger, IMemoryCache cache, ICacheService cacheService, IBildirimService bildirimService, ISystemHubService systemHubService)
    {
        _context = context;
        _logger = logger;
        _cache = cache;
        _cacheService = cacheService;
        _bildirimService = bildirimService;
        _systemHubService = systemHubService;
    }

    /// <summary>
    /// Tüm devamsızlık kayıtlarını getirir (tip bazlı)
    /// </summary>
    public async Task<object> GetAllAsync(DevamsizlikTipi tip)
    {
        try
        {
            switch (tip)
            {
                case DevamsizlikTipi.Terapist:
                    var terapistDevamsizliklar = await _context.TerapistDevamsizliklar
                        .IgnoreQueryFilters()
                        .Include(td => td.Terapist)
                        .Where(td => td.AktifMi)
                        .OrderByDescending(td => td.Tarih)
                        .ToListAsync();
                    return terapistDevamsizliklar;

                case DevamsizlikTipi.Personel:
                    var personelDevamsizliklar = await _context.PersonelDevamsizliklar
                        .IgnoreQueryFilters()
                        .Include(pd => pd.Personel)
                        .Where(pd => pd.AktifMi)
                        .OrderByDescending(pd => pd.Tarih)
                        .ToListAsync();
                    return personelDevamsizliklar;

                default: // DevamsizlikTipi.Danisan
                    var danisanDevamsizliklar = await _context.DanisanDevamsizliklar
                        .IgnoreQueryFilters()
                        .Include(dd => dd.Danisan)
                        .Where(dd => dd.AktifMi)
                        .OrderByDescending(dd => dd.Tarih)
                        .ToListAsync();
                    return danisanDevamsizliklar;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Devamsızlık kayıtları getirilirken hata oluştu. Tip: {Tip}", tip);
            throw;
        }
    }

    /// <summary>
    /// ❌ Manuel devamsızlık kaydı kaldırıldı - Sadece otomatik devamsızlık sistemi kullanılıyor
    /// </summary>
    public Task<Result<int>> CreateAsync(DevamsizlikTipi tip, int id, DateTime tarih, string devamsizlikTuru, 
        string? aciklama, bool mazeretliMi, string? not, int? olusturanKullaniciId)
    {
        _logger.LogWarning("Manuel devamsızlık kaydı denemesi yapıldı. Sadece otomatik devamsızlık sistemi kullanılıyor.");
        return Task.FromResult(Result<int>.Failure("Manuel devamsızlık sistemi kaldırıldı. Devamsızlık kayıtları sadece randevu iptal durumunda otomatik oluşturulur.", "MANUAL_SYSTEM_REMOVED"));
    }

    /// <summary>
    /// ❌ Manuel devamsızlık silme kaldırıldı - Sadece otomatik devamsızlık sistemi kullanılıyor
    /// </summary>
    public Task<Result> DeleteAsync(DevamsizlikTipi tip, int id, int? guncelleyenKullaniciId)
    {
        _logger.LogWarning("Manuel devamsızlık silme denemesi yapıldı. Sadece otomatik devamsızlık sistemi kullanılıyor.");
        return Task.FromResult(Result.Failure("Manuel devamsızlık sistemi kaldırıldı. Devamsızlık kayıtları sadece randevu iptal durumunda otomatik oluşturulur.", "MANUAL_SYSTEM_REMOVED"));
    }

    /// <summary>
    /// Danışan devamsızlık kaydı oluşturur (otomatik)
    /// </summary>
    public async Task<bool> CreateDanisanDevamsizlikAsync(int danisanId, DateTime tarih, string devamsizlikTuru, 
        string? aciklama, bool mazeretliMi, string? not, int? olusturanKullaniciId, int? randevuId = null)
    {
        try
        {
            // Duplicate kontrolü - aynı danışan için aynı tarihte kayıt var mı?
            var existingDevamsizlik = await _context.DanisanDevamsizliklar
                .IgnoreQueryFilters()
                .Where(dd => dd.DanisanId == danisanId && 
                           dd.Tarih.Date == tarih.Date && 
                           dd.AktifMi)
                .FirstOrDefaultAsync();

            if (existingDevamsizlik != null)
            {
                _logger.LogWarning("Duplicate devamsızlık kaydı tespit edildi. Danışan ID: {DanisanId}, Tarih: {Tarih}", 
                    danisanId, tarih);
                return false;
            }

            var danisanDevamsizlik = new DanisanDevamsizlik
            {
                DanisanId = danisanId,
                Tarih = tarih,
                DevamsizlikTuru = Enum.Parse<DevamsizlikTuru>(devamsizlikTuru),
                Aciklama = aciklama,
                MazeretliMi = mazeretliMi,
                Not = not,
                RandevuId = randevuId,
                OlusturanKullaniciId = olusturanKullaniciId,
                AktifMi = true
            };

            _context.DanisanDevamsizliklar.Add(danisanDevamsizlik);
            await _context.SaveChangesAsync();

            // Cache invalidation
            await InvalidateCacheAsync();

            _logger.LogInformation("Danışan devamsızlık kaydı oluşturuldu. Danışan ID: {DanisanId}, Tarih: {Tarih}, Randevu ID: {RandevuId}", 
                danisanId, tarih, randevuId);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Danışan devamsızlık kaydı oluşturulurken hata oluştu. Danışan ID: {DanisanId}", danisanId);
            return false;
        }
    }

    /// <summary>
    /// Randevu iptal edildiğinde otomatik devamsızlık kaydı oluşturur
    /// </summary>
    public async Task<bool> CreateFromRandevuIptalAsync(int randevuId, DevamsizlikTuru mazeretTuru, 
        string? mazeretAciklama, bool mazeretliMi, int? olusturanKullaniciId)
    {
        try
        {
            // Randevu bilgilerini getir
            var randevu = await _context.Randevular
                .Include(r => r.Danisan)
                .Include(r => r.Terapist)
                .FirstOrDefaultAsync(r => r.Id == randevuId);

            if (randevu == null)
            {
                _logger.LogWarning("Randevu bulunamadı: {RandevuId}", randevuId);
                return false;
            }

            // Danışan devamsızlık kaydı oluştur
            if (randevu.DanisanId.HasValue)
            {
                var danisanDevamsizlik = new DanisanDevamsizlik
                {
                    DanisanId = randevu.DanisanId.Value,
                    Tarih = randevu.Baslangic.Date,
                    DevamsizlikTuru = mazeretTuru,
                    Aciklama = mazeretAciklama ?? $"Randevu iptal edildi. Randevu ID: {randevuId}",
                    MazeretliMi = mazeretliMi,
                    Not = $"Otomatik oluşturuldu - Randevu iptal edildi. Randevu ID: {randevuId}",
                    RandevuId = randevuId,
                    OlusturanKullaniciId = olusturanKullaniciId,
                    AktifMi = true
                };

                _context.DanisanDevamsizliklar.Add(danisanDevamsizlik);
            }

            // Terapist devamsızlık kaydı oluştur (terapist de devamsız sayılabilir)
            var terapistDevamsizlik = new TerapistDevamsizlik
            {
                TerapistId = randevu.TerapistId,
                Tarih = randevu.Baslangic.Date,
                DevamsizlikTuru = mazeretTuru,
                Aciklama = mazeretAciklama ?? $"Randevu iptal edildi. Randevu ID: {randevuId}",
                MazeretliMi = mazeretliMi,
                Not = $"Otomatik oluşturuldu - Randevu iptal edildi. Randevu ID: {randevuId}",
                RandevuId = randevuId,
                OlusturanKullaniciId = olusturanKullaniciId,
                AktifMi = true
            };

            _context.TerapistDevamsizliklar.Add(terapistDevamsizlik);
            await _context.SaveChangesAsync();

            // Cache invalidation
            await InvalidateCacheAsync();

            _logger.LogInformation("Randevu iptal devamsızlık kaydı oluşturuldu. Randevu ID: {RandevuId}, Danışan ID: {DanisanId}, Terapist ID: {TerapistId}", 
                randevuId, randevu.DanisanId, randevu.TerapistId);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Randevu iptal devamsızlık kaydı oluşturulurken hata oluştu. Randevu ID: {RandevuId}", randevuId);
            return false;
        }
    }

    /// <summary>
    /// Terapist devamsızlık kaydı oluşturur (otomatik)
    /// </summary>
    public async Task<bool> CreateTerapistDevamsizlikAsync(int terapistId, DateTime tarih, string devamsizlikTuru, 
        string? aciklama, bool mazeretliMi, string? not, int? olusturanKullaniciId)
    {
        try
        {
            var terapistDevamsizlik = new TerapistDevamsizlik
            {
                TerapistId = terapistId,
                Tarih = tarih,
                DevamsizlikTuru = Enum.Parse<DevamsizlikTuru>(devamsizlikTuru),
                Aciklama = aciklama,
                MazeretliMi = mazeretliMi,
                Not = not,
                OlusturanKullaniciId = olusturanKullaniciId,
                AktifMi = true
            };

            _context.TerapistDevamsizliklar.Add(terapistDevamsizlik);
            await _context.SaveChangesAsync();

            // Cache invalidation
            await InvalidateCacheAsync();

            _logger.LogInformation("Terapist devamsızlık kaydı oluşturuldu. Terapist ID: {TerapistId}, Tarih: {Tarih}", 
                terapistId, tarih);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Terapist devamsızlık kaydı oluşturulurken hata oluştu. Terapist ID: {TerapistId}", terapistId);
            return false;
        }
    }

    /// <summary>
    /// Personel devamsızlık kaydı oluşturur (otomatik)
    /// </summary>
    public async Task<bool> CreatePersonelDevamsizlikAsync(int personelId, DateTime tarih, string devamsizlikTuru, 
        string? aciklama, bool mazeretliMi, string? not, int? olusturanKullaniciId)
    {
        try
        {
            var personelDevamsizlik = new PersonelDevamsizlik
            {
                PersonelId = personelId,
                Tarih = tarih,
                DevamsizlikTuru = Enum.Parse<DevamsizlikTuru>(devamsizlikTuru),
                Aciklama = aciklama, // PersonelDevamsizlik'te Aciklama field'ı kullanılıyor
                MazeretliMi = mazeretliMi,
                Not = not,
                OlusturanKullaniciId = olusturanKullaniciId,
                AktifMi = true
            };

            _context.PersonelDevamsizliklar.Add(personelDevamsizlik);
            await _context.SaveChangesAsync();

            // Cache invalidation
            await InvalidateCacheAsync();

            _logger.LogInformation("Personel devamsızlık kaydı oluşturuldu. Personel ID: {PersonelId}, Tarih: {Tarih}", 
                personelId, tarih);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Personel devamsızlık kaydı oluşturulurken hata oluştu. Personel ID: {PersonelId}", personelId);
            return false;
        }
    }

    /// <summary>
    /// Devamsızlık istatistiklerini getirir (cached)
    /// </summary>
    public async Task<object> GetStatisticsAsync()
    {
        const string cacheKey = "devamsizlik_statistics";
        
        if (_cache.TryGetValue(cacheKey, out object? cachedResult))
        {
            _logger.LogDebug("Devamsızlık istatistikleri cache'den getirildi");
            return cachedResult!;
        }

        try
        {
            // Toplam devamsızlık sayıları
            var danisanDevamsizliklar = await _context.DanisanDevamsizliklar
                .IgnoreQueryFilters()
                .Where(d => d.AktifMi)
                .CountAsync();

            var terapistDevamsizliklar = await _context.TerapistDevamsizliklar
                .IgnoreQueryFilters()
                .Where(d => d.AktifMi)
                .CountAsync();

            var personelDevamsizliklar = await _context.PersonelDevamsizliklar
                .IgnoreQueryFilters()
                .Where(d => d.AktifMi)
                .CountAsync();

            // Mazeretli/mazeretsiz hesaplamaları
            var danisanMazeretli = await _context.DanisanDevamsizliklar
                .IgnoreQueryFilters()
                .Where(d => d.AktifMi && d.MazeretliMi)
                .CountAsync();

            var danisanMazeretsiz = await _context.DanisanDevamsizliklar
                .IgnoreQueryFilters()
                .Where(d => d.AktifMi && !d.MazeretliMi)
                .CountAsync();

            var terapistMazeretli = await _context.TerapistDevamsizliklar
                .IgnoreQueryFilters()
                .Where(d => d.AktifMi && d.MazeretliMi)
                .CountAsync();

            var terapistMazeretsiz = await _context.TerapistDevamsizliklar
                .IgnoreQueryFilters()
                .Where(d => d.AktifMi && !d.MazeretliMi)
                .CountAsync();

            var personelMazeretli = await _context.PersonelDevamsizliklar
                .IgnoreQueryFilters()
                .Where(d => d.AktifMi && d.MazeretliMi)
                .CountAsync();

            var personelMazeretsiz = await _context.PersonelDevamsizliklar
                .IgnoreQueryFilters()
                .Where(d => d.AktifMi && !d.MazeretliMi)
                .CountAsync();

            // Toplam mazeretli/mazeretsiz
            var toplamMazeretli = danisanMazeretli + terapistMazeretli + personelMazeretli;
            var toplamMazeretsiz = danisanMazeretsiz + terapistMazeretsiz + personelMazeretsiz;

            var result = new
            {
                DanisanDevamsizlikSayisi = danisanDevamsizliklar,
                TerapistDevamsizlikSayisi = terapistDevamsizliklar,
                PersonelDevamsizlikSayisi = personelDevamsizliklar,
                ToplamDevamsizlik = danisanDevamsizliklar + terapistDevamsizliklar + personelDevamsizliklar,
                MazeretliDevamsizlik = toplamMazeretli,
                MazeretsizDevamsizlik = toplamMazeretsiz,
                // Detaylı mazeretli/mazeretsiz dağılımı
                DanisanMazeretli = danisanMazeretli,
                DanisanMazeretsiz = danisanMazeretsiz,
                TerapistMazeretli = terapistMazeretli,
                TerapistMazeretsiz = terapistMazeretsiz,
                PersonelMazeretli = personelMazeretli,
                PersonelMazeretsiz = personelMazeretsiz
            };

            // Cache for 5 minutes
            _cache.Set(cacheKey, result, TimeSpan.FromMinutes(5));
            _logger.LogDebug("Devamsızlık istatistikleri cache'e kaydedildi");

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Devamsızlık istatistikleri getirilirken hata oluştu");
            throw;
        }
    }

    /// <summary>
    /// Danışan devamsızlık verilerini randevu verileri ile birleştirir
    /// </summary>
    public async Task<object> GetDanisanDevamsizlikWithAppointmentsAsync(DateTime? baslangic, DateTime? bitis)
    {
        try
        {
            var startDate = baslangic ?? DateTime.Today.AddDays(-30);
            var endDate = bitis ?? DateTime.Today;

            // Manuel devamsızlık kayıtları
            var manuelDevamsizliklar = await _context.DanisanDevamsizliklar
                .IgnoreQueryFilters()
                .Include(dd => dd.Danisan)
                .Where(dd => dd.AktifMi && dd.Tarih >= startDate && dd.Tarih <= endDate)
                .ToListAsync();

            // Randevu durumundan devamsızlık verileri
            var randevuDevamsizliklar = await _context.Randevular
                .IgnoreQueryFilters()
                .Include(r => r.Danisan)
                .Where(r => r.AktifMi && 
                           r.Baslangic >= startDate && r.Baslangic <= endDate &&
                           r.RandevuDurumu == Models.Enums.RandevuDurumu.Gelmedi)
                .ToListAsync();

            return new
            {
                ManuelDevamsizliklar = manuelDevamsizliklar,
                RandevuDevamsizliklar = randevuDevamsizliklar,
                ToplamDevamsizlik = manuelDevamsizliklar.Count + randevuDevamsizliklar.Count,
                ManuelDevamsizlikSayisi = manuelDevamsizliklar.Count,
                RandevuDevamsizlikSayisi = randevuDevamsizliklar.Count
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Danışan devamsızlık verileri birleştirilirken hata oluştu");
            throw;
        }
    }

    /// <summary>
    /// Raporlama için optimize edilmiş devamsızlık verilerini getirir
    /// </summary>
    public async Task<object> GetDevamsizlikForReportsAsync(string tip, DateTime? baslangic, DateTime? bitis)
    {
        try
        {
            var startDate = baslangic ?? DateTime.Today.AddDays(-30);
            var endDate = bitis ?? DateTime.Today;

            switch (tip?.ToLower())
            {
                case "danisan":
                    return await GetDanisanDevamsizlikWithAppointmentsAsync(startDate, endDate);

                case "terapist":
                    var terapistDevamsizliklar = await _context.TerapistDevamsizliklar
                        .IgnoreQueryFilters()
                        .Include(td => td.Terapist)
                        .Where(td => td.AktifMi && td.Tarih >= startDate && td.Tarih <= endDate)
                        .ToListAsync();

                    return new
                    {
                        Devamsizliklar = terapistDevamsizliklar,
                        ToplamDevamsizlik = terapistDevamsizliklar.Count,
                        MazeretliDevamsizlik = terapistDevamsizliklar.Count(d => d.MazeretliMi),
                        MazeretsizDevamsizlik = terapistDevamsizliklar.Count(d => !d.MazeretliMi)
                    };

                case "personel":
                    var personelDevamsizliklar = await _context.PersonelDevamsizliklar
                        .IgnoreQueryFilters()
                        .Include(pd => pd.Personel)
                        .Where(pd => pd.AktifMi && pd.Tarih >= startDate && pd.Tarih <= endDate)
                        .ToListAsync();

                    return new
                    {
                        Devamsizliklar = personelDevamsizliklar,
                        ToplamDevamsizlik = personelDevamsizliklar.Count,
                        MazeretliDevamsizlik = personelDevamsizliklar.Count(d => d.MazeretliMi),
                        MazeretsizDevamsizlik = personelDevamsizliklar.Count(d => !d.MazeretliMi)
                    };

                default:
                    throw new ArgumentException("Geçersiz tip parametresi", nameof(tip));
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Raporlama devamsızlık verileri getirilirken hata oluştu. Tip: {Tip}", tip);
            throw;
        }
    }

    /// <summary>
    /// ❌ Manuel devamsızlık güncelleme kaldırıldı - Sadece otomatik devamsızlık sistemi kullanılıyor
    /// </summary>
    public Task<Result> UpdateAsync(DevamsizlikTipi tip, int id, DateTime tarih, string devamsizlikTuru, 
        string? aciklama, bool mazeretliMi, string? not, int? guncelleyenKullaniciId)
    {
        _logger.LogWarning("Manuel devamsızlık güncelleme denemesi yapıldı. Sadece otomatik devamsızlık sistemi kullanılıyor.");
        return Task.FromResult(Result.Failure("Manuel devamsızlık sistemi kaldırıldı. Devamsızlık kayıtları sadece randevu iptal durumunda otomatik oluşturulur.", "MANUAL_SYSTEM_REMOVED"));
    }

    /// <summary>
    /// Sayfalanmış devamsızlık kayıtlarını getirir (generic pattern)
    /// </summary>
    public async Task<PagedResult<object>> GetPagedAsync(string tip, int page, int pageSize, 
        DateTime? baslangicTarihi, DateTime? bitisTarihi, 
        DevamsizlikTuru? devamsizlikTuru, bool? mazeretliMi, string? searchTerm)
    {
        try
        {
            var devamsizlikTipi = ParseDevamsizlikTipi(tip);
            return devamsizlikTipi switch
            {
                DevamsizlikTipi.Terapist => await GetPagedGenericAsync<TerapistDevamsizlik>(devamsizlikTipi, page, pageSize, baslangicTarihi, bitisTarihi, devamsizlikTuru, mazeretliMi, searchTerm),
                DevamsizlikTipi.Personel => await GetPagedGenericAsync<PersonelDevamsizlik>(devamsizlikTipi, page, pageSize, baslangicTarihi, bitisTarihi, devamsizlikTuru, mazeretliMi, searchTerm),
                _ => await GetPagedGenericAsync<DanisanDevamsizlik>(devamsizlikTipi, page, pageSize, baslangicTarihi, bitisTarihi, devamsizlikTuru, mazeretliMi, searchTerm)
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Sayfalanmış devamsızlık kayıtları getirilirken hata oluştu. Tip: {Tip}", tip);
            return new PagedResult<object>();
        }
    }

    // ❌ GetPagedDanisanDevamsizlikAsync kaldırıldı - Generic pattern kullanılıyor

    // ❌ GetPagedTerapistDevamsizlikAsync kaldırıldı - Generic pattern kullanılıyor

    // ❌ GetPagedPersonelDevamsizlikAsync kaldırıldı - Generic pattern kullanılıyor

    /// <summary>
    /// Duplicate kayıt kontrolü yapar (generic pattern)
    /// </summary>
    public async Task<bool> IsDuplicateAsync(string tip, int entityId, DateTime tarih, int? excludeId = null)
    {
        try
        {
            var devamsizlikTipi = ParseDevamsizlikTipi(tip);
            return devamsizlikTipi switch
            {
                DevamsizlikTipi.Terapist => await IsDuplicateGenericAsync<TerapistDevamsizlik>(devamsizlikTipi, entityId, tarih, excludeId),
                DevamsizlikTipi.Personel => await IsDuplicateGenericAsync<PersonelDevamsizlik>(devamsizlikTipi, entityId, tarih, excludeId),
                _ => await IsDuplicateGenericAsync<DanisanDevamsizlik>(devamsizlikTipi, entityId, tarih, excludeId)
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Duplicate kontrolü yapılırken hata oluştu. Tip: {Tip}, EntityId: {EntityId}", tip, entityId);
            return false; // Hata durumunda duplicate değil kabul et
        }
    }


    /// <summary>
    /// ❌ Toplu manuel devamsızlık kaydı kaldırıldı - Sadece otomatik devamsızlık sistemi kullanılıyor
    /// </summary>
    public Task<DevamsizlikTopluIslemSonucViewModel> CreateBulkAsync(DevamsizlikTopluIslemViewModel model)
    {
        _logger.LogWarning("Toplu manuel devamsızlık kaydı denemesi yapıldı. Sadece otomatik devamsızlık sistemi kullanılıyor.");
        
        return Task.FromResult(new DevamsizlikTopluIslemSonucViewModel
        {
            BasariliIslemSayisi = 0,
            BasarisizIslemSayisi = 1,
            ToplamIslemSayisi = 1,
            Hatalar = new List<DevamsizlikTopluIslemHataViewModel>
            {
                new DevamsizlikTopluIslemHataViewModel
                {
                    EntityId = 0,
                    EntityAdi = "Sistem",
                    Tarih = DateTime.Today,
                    HataMesaji = "Manuel devamsızlık sistemi kaldırıldı. Devamsızlık kayıtları sadece randevu iptal durumunda otomatik oluşturulur.",
                    HataKodu = "MANUAL_SYSTEM_REMOVED"
                }
            }
        });
    }

    /// <summary>
    /// ❌ Toplu manuel devamsızlık silme kaldırıldı - Sadece otomatik devamsızlık sistemi kullanılıyor
    /// </summary>
    public Task<DevamsizlikTopluIslemSonucViewModel> DeleteBulkAsync(DevamsizlikTipi tip, List<int> devamsizlikIds)
    {
        _logger.LogWarning("Toplu manuel devamsızlık silme denemesi yapıldı. Sadece otomatik devamsızlık sistemi kullanılıyor.");
        
        return Task.FromResult(new DevamsizlikTopluIslemSonucViewModel
        {
            BasariliIslemSayisi = 0,
            BasarisizIslemSayisi = 1,
            ToplamIslemSayisi = 1,
            Hatalar = new List<DevamsizlikTopluIslemHataViewModel>
            {
                new DevamsizlikTopluIslemHataViewModel
                {
                    EntityId = 0,
                    EntityAdi = "Sistem",
                    Tarih = DateTime.Today,
                    HataMesaji = "Manuel devamsızlık sistemi kaldırıldı. Devamsızlık kayıtları sadece randevu iptal durumunda otomatik oluşturulur.",
                    HataKodu = "MANUAL_SYSTEM_REMOVED"
                }
            }
        });
    }

    /// <summary>
    /// ❌ Excel'den manuel devamsızlık import kaldırıldı - Sadece otomatik devamsızlık sistemi kullanılıyor
    /// </summary>
    public Task<DevamsizlikTopluIslemSonucViewModel> ImportFromExcelAsync(DevamsizlikExcelImportViewModel model)
    {
        _logger.LogWarning("Excel'den manuel devamsızlık import denemesi yapıldı. Sadece otomatik devamsızlık sistemi kullanılıyor.");
        
        return Task.FromResult(new DevamsizlikTopluIslemSonucViewModel
        {
            BasariliIslemSayisi = 0,
            BasarisizIslemSayisi = 1,
            ToplamIslemSayisi = 1,
            Hatalar = new List<DevamsizlikTopluIslemHataViewModel>
            {
                new DevamsizlikTopluIslemHataViewModel
                {
                    EntityId = 0,
                    EntityAdi = "Sistem",
                    Tarih = DateTime.Today,
                    HataMesaji = "Manuel devamsızlık sistemi kaldırıldı. Devamsızlık kayıtları sadece randevu iptal durumunda otomatik oluşturulur.",
                    HataKodu = "MANUAL_SYSTEM_REMOVED"
                }
            }
        });
    }

    /// <summary>
    /// Tarih aralığı oluşturur
    /// </summary>
    private List<DateTime> GenerateDateRange(DateTime baslangic, DateTime bitis, bool sadeceIsGunleri, bool haftaSonlariDahil)
    {
        var tarihler = new List<DateTime>();
        var current = baslangic;

        while (current <= bitis)
        {
            if (sadeceIsGunleri)
            {
                if (current.DayOfWeek != DayOfWeek.Saturday && current.DayOfWeek != DayOfWeek.Sunday)
                {
                    tarihler.Add(current);
                }
            }
            else if (haftaSonlariDahil)
            {
                tarihler.Add(current);
            }
            else
            {
                if (current.DayOfWeek != DayOfWeek.Saturday && current.DayOfWeek != DayOfWeek.Sunday)
                {
                    tarihler.Add(current);
                }
            }

            current = current.AddDays(1);
        }

        return tarihler;
    }

    /// <summary>
    /// Entity adını getirir
    /// </summary>
    private async Task<string> GetEntityNameAsync(DevamsizlikTipi tip, int entityId)
    {
        try
        {
            return tip switch
            {
                DevamsizlikTipi.Terapist => await _context.Terapistler
                .IgnoreQueryFilters()
                    .Where(t => t.Id == entityId)
                    .Select(t => t.AdSoyad)
                    .FirstOrDefaultAsync() ?? "Bilinmiyor",
                DevamsizlikTipi.Personel => await _context.Personeller
                    .IgnoreQueryFilters()
                    .Where(p => p.Id == entityId)
                    .Select(p => p.Ad + " " + p.Soyad)
                    .FirstOrDefaultAsync() ?? "Bilinmiyor",
                _ => await _context.Danisanlar
                    .IgnoreQueryFilters()
                    .Where(d => d.Id == entityId)
                    .Select(d => d.AdSoyad)
                    .FirstOrDefaultAsync() ?? "Bilinmiyor"
            };
        }
        catch
        {
            return "Bilinmiyor";
        }
    }

    /// <summary>
    /// Grafik verilerini getirir
    /// </summary>
    public async Task<DevamsizlikGrafikViewModel> GetGrafikVerileriAsync(DateTime? baslangic = null, DateTime? bitis = null)
    {
        try
        {
            var baslangicTarihi = baslangic ?? DateTime.Today.AddMonths(-12);
            var bitisTarihi = bitis ?? DateTime.Today;

            var aylikTrend = await GetAylikTrendVerileriAsync(baslangicTarihi, bitisTarihi);
            var turDagilimi = await GetTurDagilimVerileriAsync(baslangicTarihi, bitisTarihi);
            var kisiBazliKarsilastirma = await GetKisiBazliKarsilastirmaVerileriAsync(baslangicTarihi, bitisTarihi);
            var mazeretDagilimi = await GetMazeretDagilimVerileriAsync(baslangicTarihi, bitisTarihi);
            var haftalikDagilim = await GetHaftalikDagilimVerileriAsync(baslangicTarihi, bitisTarihi);

            return new DevamsizlikGrafikViewModel
            {
                AylikTrend = aylikTrend,
                TurDagilimi = turDagilimi,
                KisiBazliKarsilastirma = kisiBazliKarsilastirma,
                MazeretDagilimi = mazeretDagilimi,
                HaftalikDagilim = haftalikDagilim
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Grafik verileri getirilirken hata oluştu");
            return new DevamsizlikGrafikViewModel();
        }
    }

    /// <summary>
    /// Dashboard widget verilerini getirir
    /// </summary>
    public async Task<List<DashboardWidgetVerisi>> GetDashboardWidgetVerileriAsync()
    {
        try
        {
            var bugun = DateTime.Today;
            var buHafta = bugun.AddDays(-7);
            var buAy = bugun.AddDays(-30);

            var bugunDevamsizlik = await GetGunlukDevamsizlikSayisiAsync(bugun);
            var buHaftaDevamsizlik = await GetHaftalikDevamsizlikSayisiAsync(buHafta, bugun);
            var buAyDevamsizlik = await GetAylikDevamsizlikSayisiAsync(buAy, bugun);
            var mazeretOrani = await GetMazeretOraniAsync();

            return new List<DashboardWidgetVerisi>
            {
                new DashboardWidgetVerisi
                {
                    Baslik = "Bugünkü Devamsızlık",
                    Deger = bugunDevamsizlik.ToString(),
                    Icon = "fas fa-calendar-day",
                    Renk = "primary",
                    Trend = bugunDevamsizlik > 0 ? "up" : "stable",
                    TrendYuzde = 0,
                    Aciklama = "Bugün kayıtlı devamsızlık sayısı"
                },
                new DashboardWidgetVerisi
                {
                    Baslik = "Bu Hafta",
                    Deger = buHaftaDevamsizlik.ToString(),
                    Icon = "fas fa-calendar-week",
                    Renk = "info",
                    Trend = "stable",
                    TrendYuzde = 0,
                    Aciklama = "Son 7 gündeki devamsızlık sayısı"
                },
                new DashboardWidgetVerisi
                {
                    Baslik = "Bu Ay",
                    Deger = buAyDevamsizlik.ToString(),
                    Icon = "fas fa-calendar-alt",
                    Renk = "success",
                    Trend = "stable",
                    TrendYuzde = 0,
                    Aciklama = "Son 30 gündeki devamsızlık sayısı"
                },
                new DashboardWidgetVerisi
                {
                    Baslik = "Mazeret Oranı",
                    Deger = $"%{mazeretOrani:F1}",
                    Icon = "fas fa-percentage",
                    Renk = "warning",
                    Trend = mazeretOrani > 70 ? "up" : "down",
                    TrendYuzde = mazeretOrani,
                    Aciklama = "Mazeretli devamsızlık oranı"
                }
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Dashboard widget verileri getirilirken hata oluştu");
            return new List<DashboardWidgetVerisi>();
        }
    }

    /// <summary>
    /// Aylık trend verilerini getirir
    /// </summary>
    private async Task<List<AylikTrendVerisi>> GetAylikTrendVerileriAsync(DateTime baslangic, DateTime bitis)
    {
        var aylikVeriler = new List<AylikTrendVerisi>();
        var current = new DateTime(baslangic.Year, baslangic.Month, 1);

        while (current <= bitis)
        {
            var ayBaslangic = current;
            var ayBitis = current.AddMonths(1).AddDays(-1);

            var danisanDevamsizlik = await _context.DanisanDevamsizliklar
                .IgnoreQueryFilters()
                .Where(dd => dd.AktifMi && dd.Tarih >= ayBaslangic && dd.Tarih <= ayBitis)
                .CountAsync();

            var terapistDevamsizlik = await _context.TerapistDevamsizliklar
                .IgnoreQueryFilters()
                .Where(td => td.AktifMi && td.Tarih >= ayBaslangic && td.Tarih <= ayBitis)
                .CountAsync();

            var personelDevamsizlik = await _context.PersonelDevamsizliklar
                .IgnoreQueryFilters()
                .Where(pd => pd.AktifMi && pd.Tarih >= ayBaslangic && pd.Tarih <= ayBitis)
                .CountAsync();

            aylikVeriler.Add(new AylikTrendVerisi
            {
                Ay = current.ToString("MMM yyyy"),
                DanisanDevamsizlik = danisanDevamsizlik,
                TerapistDevamsizlik = terapistDevamsizlik,
                PersonelDevamsizlik = personelDevamsizlik,
                Toplam = danisanDevamsizlik + terapistDevamsizlik + personelDevamsizlik
            });

            current = current.AddMonths(1);
        }

        return aylikVeriler;
    }

    /// <summary>
    /// Tür dağılımı verilerini getirir
    /// </summary>
    private async Task<List<TurDagilimVerisi>> GetTurDagilimVerileriAsync(DateTime baslangic, DateTime bitis)
    {
        var turDagilimi = new List<TurDagilimVerisi>();
        var renkler = new[] { "#FF6384", "#36A2EB", "#FFCE56", "#4BC0C0", "#9966FF", "#FF9F40" };

        var toplamDevamsizlik = await _context.DanisanDevamsizliklar
                .IgnoreQueryFilters()
            .Where(dd => dd.AktifMi && dd.Tarih >= baslangic && dd.Tarih <= bitis)
            .CountAsync() +
            await _context.TerapistDevamsizliklar
            .IgnoreQueryFilters()
            .Where(td => td.AktifMi && td.Tarih >= baslangic && td.Tarih <= bitis)
            .CountAsync() +
            await _context.PersonelDevamsizliklar
            .IgnoreQueryFilters()
            .Where(pd => pd.AktifMi && pd.Tarih >= baslangic && pd.Tarih <= bitis)
            .CountAsync();

        var turler = Enum.GetValues<DevamsizlikTuru>();
        for (int i = 0; i < turler.Length; i++)
        {
            var tur = turler[i];
            var sayi = await GetDevamsizlikSayisiByTurAsync(tur, baslangic, bitis);
            var yuzde = toplamDevamsizlik > 0 ? (double)sayi / toplamDevamsizlik * 100 : 0;

            turDagilimi.Add(new TurDagilimVerisi
            {
                Tur = tur.ToDisplayString(),
                Sayi = sayi,
                Yuzde = yuzde,
                Renk = renkler[i % renkler.Length]
            });
        }

        return turDagilimi.Where(t => t.Sayi > 0).ToList();
    }

    /// <summary>
    /// Kişi bazlı karşılaştırma verilerini getirir
    /// </summary>
    private async Task<List<KisiBazliVeri>> GetKisiBazliKarsilastirmaVerileriAsync(DateTime baslangic, DateTime bitis)
    {
        var kisiBazliVeriler = new List<KisiBazliVeri>();

        // Danışanlar
        var danisanlar = await _context.Danisanlar
            .IgnoreQueryFilters()
            .Where(d => d.AktifMi)
            .Select(d => new { d.Id, d.AdSoyad })
            .ToListAsync();

        foreach (var danisan in danisanlar)
        {
            var devamsizliklar = await _context.DanisanDevamsizliklar
                .IgnoreQueryFilters()
                .Where(dd => dd.AktifMi && dd.DanisanId == danisan.Id && dd.Tarih >= baslangic && dd.Tarih <= bitis)
                .ToListAsync();

            var toplam = devamsizliklar.Count;
            var mazeretli = devamsizliklar.Count(d => d.MazeretliMi);
            var mazeretsiz = toplam - mazeretli;
            var mazeretOrani = toplam > 0 ? (double)mazeretli / toplam * 100 : 0;

            if (toplam > 0)
            {
                kisiBazliVeriler.Add(new KisiBazliVeri
                {
                    KisiAdi = danisan.AdSoyad,
                    ToplamDevamsizlik = toplam,
                    MazeretliDevamsizlik = mazeretli,
                    MazeretsizDevamsizlik = mazeretsiz,
                    MazeretOrani = mazeretOrani
                });
            }
        }

        return kisiBazliVeriler.OrderByDescending(k => k.ToplamDevamsizlik).Take(10).ToList();
    }

    /// <summary>
    /// Mazeret dağılımı verilerini getirir
    /// </summary>
    private async Task<List<MazeretDagilimVerisi>> GetMazeretDagilimVerileriAsync(DateTime baslangic, DateTime bitis)
    {
        var toplamDevamsizlik = await _context.DanisanDevamsizliklar
            .IgnoreQueryFilters()
            .Where(dd => dd.AktifMi && dd.Tarih >= baslangic && dd.Tarih <= bitis)
            .CountAsync() +
            await _context.TerapistDevamsizliklar
            .IgnoreQueryFilters()
            .Where(td => td.AktifMi && td.Tarih >= baslangic && td.Tarih <= bitis)
            .CountAsync() +
            await _context.PersonelDevamsizliklar
            .IgnoreQueryFilters()
            .Where(pd => pd.AktifMi && pd.Tarih >= baslangic && pd.Tarih <= bitis)
            .CountAsync();

        var mazeretli = await GetMazeretliDevamsizlikSayisiAsync(baslangic, bitis);
        var mazeretsiz = toplamDevamsizlik - mazeretli;

        return new List<MazeretDagilimVerisi>
        {
            new MazeretDagilimVerisi
            {
                Kategori = "Mazeretli",
                Sayi = mazeretli,
                Yuzde = toplamDevamsizlik > 0 ? (double)mazeretli / toplamDevamsizlik * 100 : 0,
                Renk = "#28a745"
            },
            new MazeretDagilimVerisi
            {
                Kategori = "Mazeretsiz",
                Sayi = mazeretsiz,
                Yuzde = toplamDevamsizlik > 0 ? (double)mazeretsiz / toplamDevamsizlik * 100 : 0,
                Renk = "#dc3545"
            }
        };
    }

    /// <summary>
    /// Haftalık dağılım verilerini getirir
    /// </summary>
    private async Task<List<HaftalikDagilimVerisi>> GetHaftalikDagilimVerileriAsync(DateTime baslangic, DateTime bitis)
    {
        var haftalikDagilim = new List<HaftalikDagilimVerisi>();
        var gunler = new[] { "Pazartesi", "Salı", "Çarşamba", "Perşembe", "Cuma", "Cumartesi", "Pazar" };

        for (int i = 0; i < 7; i++)
        {
            var gun = (DayOfWeek)((i + 1) % 7);
            var gunAdi = gunler[i];

            var pazartesi = await GetGunlukDevamsizlikSayisiByGunAsync(gun, baslangic, bitis);
            var sali = await GetGunlukDevamsizlikSayisiByGunAsync((DayOfWeek)((i + 1) % 7), baslangic, bitis);
            var carsamba = await GetGunlukDevamsizlikSayisiByGunAsync((DayOfWeek)((i + 2) % 7), baslangic, bitis);
            var persembe = await GetGunlukDevamsizlikSayisiByGunAsync((DayOfWeek)((i + 3) % 7), baslangic, bitis);
            var cuma = await GetGunlukDevamsizlikSayisiByGunAsync((DayOfWeek)((i + 4) % 7), baslangic, bitis);
            var cumartesi = await GetGunlukDevamsizlikSayisiByGunAsync((DayOfWeek)((i + 5) % 7), baslangic, bitis);
            var pazar = await GetGunlukDevamsizlikSayisiByGunAsync((DayOfWeek)((i + 6) % 7), baslangic, bitis);

            haftalikDagilim.Add(new HaftalikDagilimVerisi
            {
                Gun = gunAdi,
                Pazartesi = pazartesi,
                Sali = sali,
                Carsamba = carsamba,
                Persembe = persembe,
                Cuma = cuma,
                Cumartesi = cumartesi,
                Pazar = pazar
            });
        }

        return haftalikDagilim;
    }

    /// <summary>
    /// Belirli türdeki devamsızlık sayısını getirir
    /// </summary>
    private async Task<int> GetDevamsizlikSayisiByTurAsync(DevamsizlikTuru tur, DateTime baslangic, DateTime bitis)
    {
        return await _context.DanisanDevamsizliklar
            .IgnoreQueryFilters()
            .Where(dd => dd.AktifMi && dd.DevamsizlikTuru == tur && dd.Tarih >= baslangic && dd.Tarih <= bitis)
            .CountAsync() +
            await _context.TerapistDevamsizliklar
            .IgnoreQueryFilters()
            .Where(td => td.AktifMi && td.DevamsizlikTuru == tur && td.Tarih >= baslangic && td.Tarih <= bitis)
            .CountAsync() +
            await _context.PersonelDevamsizliklar
            .IgnoreQueryFilters()
            .Where(pd => pd.AktifMi && pd.DevamsizlikTuru == tur && pd.Tarih >= baslangic && pd.Tarih <= bitis)
            .CountAsync();
    }

    /// <summary>
    /// Günlük devamsızlık sayısını getirir
    /// </summary>
    private async Task<int> GetGunlukDevamsizlikSayisiAsync(DateTime tarih)
    {
        return await _context.DanisanDevamsizliklar
            .IgnoreQueryFilters()
            .Where(dd => dd.AktifMi && dd.Tarih.Date == tarih.Date)
            .CountAsync() +
            await _context.TerapistDevamsizliklar
            .IgnoreQueryFilters()
            .Where(td => td.AktifMi && td.Tarih.Date == tarih.Date)
            .CountAsync() +
            await _context.PersonelDevamsizliklar
            .IgnoreQueryFilters()
            .Where(pd => pd.AktifMi && pd.Tarih.Date == tarih.Date)
            .CountAsync();
    }

    /// <summary>
    /// Haftalık devamsızlık sayısını getirir
    /// </summary>
    private async Task<int> GetHaftalikDevamsizlikSayisiAsync(DateTime baslangic, DateTime bitis)
    {
        return await _context.DanisanDevamsizliklar
            .IgnoreQueryFilters()
            .Where(dd => dd.AktifMi && dd.Tarih >= baslangic && dd.Tarih <= bitis)
            .CountAsync() +
            await _context.TerapistDevamsizliklar
            .IgnoreQueryFilters()
            .Where(td => td.AktifMi && td.Tarih >= baslangic && td.Tarih <= bitis)
            .CountAsync() +
            await _context.PersonelDevamsizliklar
            .IgnoreQueryFilters()
            .Where(pd => pd.AktifMi && pd.Tarih >= baslangic && pd.Tarih <= bitis)
            .CountAsync();
    }

    /// <summary>
    /// Aylık devamsızlık sayısını getirir
    /// </summary>
    private async Task<int> GetAylikDevamsizlikSayisiAsync(DateTime baslangic, DateTime bitis)
    {
        return await GetHaftalikDevamsizlikSayisiAsync(baslangic, bitis);
    }

    /// <summary>
    /// Mazeret oranını getirir
    /// </summary>
    private async Task<double> GetMazeretOraniAsync()
    {
        var toplam = await _context.DanisanDevamsizliklar
            .IgnoreQueryFilters()
            .Where(dd => dd.AktifMi)
            .CountAsync() +
            await _context.TerapistDevamsizliklar
            .IgnoreQueryFilters()
            .Where(td => td.AktifMi)
            .CountAsync() +
            await _context.PersonelDevamsizliklar
            .IgnoreQueryFilters()
            .Where(pd => pd.AktifMi)
            .CountAsync();

        if (toplam == 0) return 0;

        var mazeretli = await GetMazeretliDevamsizlikSayisiAsync(DateTime.MinValue, DateTime.MaxValue);
        return (double)mazeretli / toplam * 100;
    }

    /// <summary>
    /// Mazeretli devamsızlık sayısını getirir
    /// </summary>
    private async Task<int> GetMazeretliDevamsizlikSayisiAsync(DateTime baslangic, DateTime bitis)
    {
        return await _context.DanisanDevamsizliklar
            .IgnoreQueryFilters()
            .Where(dd => dd.AktifMi && dd.MazeretliMi && dd.Tarih >= baslangic && dd.Tarih <= bitis)
            .CountAsync() +
            await _context.TerapistDevamsizliklar
            .IgnoreQueryFilters()
            .Where(td => td.AktifMi && td.MazeretliMi && td.Tarih >= baslangic && td.Tarih <= bitis)
            .CountAsync() +
            await _context.PersonelDevamsizliklar
            .IgnoreQueryFilters()
            .Where(pd => pd.AktifMi && pd.MazeretliMi && pd.Tarih >= baslangic && pd.Tarih <= bitis)
            .CountAsync();
    }

    /// <summary>
    /// Belirli günde devamsızlık sayısını getirir
    /// </summary>
    private async Task<int> GetGunlukDevamsizlikSayisiByGunAsync(DayOfWeek gun, DateTime baslangic, DateTime bitis)
    {
        return await _context.DanisanDevamsizliklar
            .IgnoreQueryFilters()
            .Where(dd => dd.AktifMi && dd.Tarih.DayOfWeek == gun && dd.Tarih >= baslangic && dd.Tarih <= bitis)
            .CountAsync() +
            await _context.TerapistDevamsizliklar
            .IgnoreQueryFilters()
            .Where(td => td.AktifMi && td.Tarih.DayOfWeek == gun && td.Tarih >= baslangic && td.Tarih <= bitis)
            .CountAsync() +
            await _context.PersonelDevamsizliklar
            .IgnoreQueryFilters()
            .Where(pd => pd.AktifMi && pd.Tarih.DayOfWeek == gun && pd.Tarih >= baslangic && pd.Tarih <= bitis)
            .CountAsync();
    }

    /// <summary>
    /// Cache'i temizler (Create, Update, Delete işlemlerinde)
    /// </summary>
    private async Task InvalidateCacheAsync()
    {
        try
        {
            // Eski memory cache temizleme
        _cache.Remove("devamsizlik_statistics");
            
            // Yeni cache service ile pattern temizleme
            await _cacheService.RemoveByPatternAsync("devamsizlik_");
            
        _logger.LogDebug("Devamsızlık cache temizlendi");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Cache temizleme sırasında hata oluştu");
        }
    }

    /// <summary>
    /// Mevcut kullanıcı ID'sini alır
    /// </summary>
    private int? GetCurrentUserId()
    {
        // Bu metod implementasyonu context'e bağlı
        // Şimdilik null döndürüyoruz
        return null;
    }

    /// <summary>
    /// Devamsızlık tipini string'den enum'a çevirir
    /// </summary>
    private DevamsizlikTipi ParseDevamsizlikTipi(string tip)
    {
        return Enum.TryParse<DevamsizlikTipi>(tip, true, out var result) ? result : DevamsizlikTipi.Danisan;
    }

    /// <summary>
    /// Generic devamsızlık sorgusu oluşturur
    /// </summary>
    private IQueryable<T> GetDevamsizlikQuery<T>(DevamsizlikTipi tip) where T : class
    {
        return tip switch
        {
            DevamsizlikTipi.Terapist => (_context.TerapistDevamsizliklar as IQueryable<T>) ?? throw new InvalidOperationException("TerapistDevamsizliklar DbSet bulunamadı"),
            DevamsizlikTipi.Personel => (_context.PersonelDevamsizliklar as IQueryable<T>) ?? throw new InvalidOperationException("PersonelDevamsizliklar DbSet bulunamadı"),
            _ => (_context.DanisanDevamsizliklar as IQueryable<T>) ?? throw new InvalidOperationException("DanisanDevamsizliklar DbSet bulunamadı")
        };
    }

    /// <summary>
    /// Generic filtreleme uygular
    /// </summary>
    private IQueryable<T> ApplyDevamsizlikFilters<T>(IQueryable<T> query, DateTime? baslangic, DateTime? bitis, 
        DevamsizlikTuru? tur, bool? mazeretli, string? searchTerm) where T : class
    {
        // Tarih filtreleri
        if (baslangic.HasValue)
            query = query.Where(d => GetTarih(d) >= baslangic.Value);
        
        if (bitis.HasValue)
            query = query.Where(d => GetTarih(d) <= bitis.Value);
        
        // Tür filtresi
        if (tur.HasValue)
            query = query.Where(d => GetDevamsizlikTuru(d) == tur.Value);
        
        // Mazeret filtresi
        if (mazeretli.HasValue)
            query = query.Where(d => GetMazeretliMi(d) == mazeretli.Value);
        
        // Arama filtresi
        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            query = query.Where(d => GetEntityAdi(d).Contains(searchTerm));
        }
        
        return query;
    }

    /// <summary>
    /// Generic sayfalama uygular
    /// </summary>
    private async Task<PagedResult<object>> GetPagedGenericAsync<T>(DevamsizlikTipi tip, int page, int pageSize, 
        DateTime? baslangic, DateTime? bitis, DevamsizlikTuru? tur, bool? mazeretli, string? searchTerm) 
        where T : class
    {
        var query = GetDevamsizlikQuery<T>(tip)
            .IgnoreQueryFilters()
            .Where(d => GetAktifMi(d));
        
        query = ApplyDevamsizlikFilters(query, baslangic, bitis, tur, mazeretli, searchTerm);
        
        var totalCount = await query.CountAsync();
        var items = await query
            .OrderByDescending(d => GetTarih(d))
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(d => new
            {
                Id = GetId(d),
                Tip = tip.ToString().ToLower(),
                EntityId = GetEntityId(d),
                EntityAdi = GetEntityAdi(d),
                Tarih = GetTarih(d),
                DevamsizlikTuru = GetDevamsizlikTuru(d),
                Aciklama = GetAciklama(d),
                MazeretliMi = GetMazeretliMi(d),
                Not = GetNot(d),
                OlusturmaTarihi = GetOlusturmaTarihi(d),
                GuncellenmeTarihi = GetGuncellenmeTarihi(d)
            })
            .ToListAsync();
        
        return new PagedResult<object>
        {
            Items = items.Cast<object>().ToList(),
            CurrentPage = page,
            PageSize = pageSize,
            TotalCount = totalCount,
            SearchTerm = searchTerm
        };
    }

    /// <summary>
    /// Generic duplicate kontrolü
    /// </summary>
    private async Task<bool> IsDuplicateGenericAsync<T>(DevamsizlikTipi tip, int entityId, DateTime tarih, int? excludeId = null) 
        where T : class
    {
        var query = GetDevamsizlikQuery<T>(tip)
            .IgnoreQueryFilters()
            .Where(d => GetEntityId(d) == entityId && GetTarih(d).Date == tarih.Date && GetAktifMi(d));
        
        if (excludeId.HasValue)
            query = query.Where(d => GetId(d) != excludeId.Value);
        
        return await query.AnyAsync();
    }

    // Generic property accessor metodları
    private int GetId<T>(T entity) where T : class
    {
        return entity switch
        {
            DanisanDevamsizlik dd => dd.Id,
            TerapistDevamsizlik td => td.Id,
            PersonelDevamsizlik pd => pd.Id,
            _ => 0
        };
    }

    private int GetEntityId<T>(T entity) where T : class
    {
        return entity switch
        {
            DanisanDevamsizlik dd => dd.DanisanId,
            TerapistDevamsizlik td => td.TerapistId,
            PersonelDevamsizlik pd => pd.PersonelId,
            _ => 0
        };
    }

    private string GetEntityAdi<T>(T entity) where T : class
    {
        return entity switch
        {
            DanisanDevamsizlik dd => dd.Danisan?.AdSoyad ?? "Bilinmiyor",
            TerapistDevamsizlik td => td.Terapist?.AdSoyad ?? "Bilinmiyor",
            PersonelDevamsizlik pd => $"{pd.Personel?.Ad} {pd.Personel?.Soyad}".Trim(),
            _ => "Bilinmiyor"
        };
    }

    private DateTime GetTarih<T>(T entity) where T : class
    {
        return entity switch
        {
            DanisanDevamsizlik dd => dd.Tarih,
            TerapistDevamsizlik td => td.Tarih,
            PersonelDevamsizlik pd => pd.Tarih,
            _ => DateTime.Today
        };
    }

    private DevamsizlikTuru GetDevamsizlikTuru<T>(T entity) where T : class
    {
        return entity switch
        {
            DanisanDevamsizlik dd => dd.DevamsizlikTuru,
            TerapistDevamsizlik td => td.DevamsizlikTuru,
            PersonelDevamsizlik pd => pd.DevamsizlikTuru,
            _ => DevamsizlikTuru.RandevuyaGelmedi
        };
    }

    private string? GetAciklama<T>(T entity) where T : class
    {
        return entity switch
        {
            DanisanDevamsizlik dd => dd.Aciklama,
            TerapistDevamsizlik td => td.Aciklama,
            PersonelDevamsizlik pd => pd.Aciklama,
            _ => null
        };
    }

    private bool GetMazeretliMi<T>(T entity) where T : class
    {
        return entity switch
        {
            DanisanDevamsizlik dd => dd.MazeretliMi,
            TerapistDevamsizlik td => td.MazeretliMi,
            PersonelDevamsizlik pd => pd.MazeretliMi,
            _ => false
        };
    }

    private string? GetNot<T>(T entity) where T : class
    {
        return entity switch
        {
            DanisanDevamsizlik dd => dd.Not,
            TerapistDevamsizlik td => td.Not,
            PersonelDevamsizlik pd => pd.Not,
            _ => null
        };
    }

    private DateTime GetOlusturmaTarihi<T>(T entity) where T : class
    {
        return entity switch
        {
            DanisanDevamsizlik dd => dd.OlusturmaTarihi,
            TerapistDevamsizlik td => td.OlusturmaTarihi,
            PersonelDevamsizlik pd => pd.OlusturmaTarihi,
            _ => DateTime.Now
        };
    }

    private DateTime? GetGuncellenmeTarihi<T>(T entity) where T : class
    {
        return entity switch
        {
            DanisanDevamsizlik dd => dd.GuncellenmeTarihi,
            TerapistDevamsizlik td => td.GuncellenmeTarihi,
            PersonelDevamsizlik pd => pd.GuncellenmeTarihi,
            _ => null
        };
    }

    private bool GetAktifMi<T>(T entity) where T : class
    {
        return entity switch
        {
            DanisanDevamsizlik dd => dd.AktifMi,
            TerapistDevamsizlik td => td.AktifMi,
            PersonelDevamsizlik pd => pd.AktifMi,
            _ => true
        };
    }
}
