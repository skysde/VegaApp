using Microsoft.EntityFrameworkCore;
using RehabilitasyonRandevuSistemi.Data;
using RehabilitasyonRandevuSistemi.Models;
using RehabilitasyonRandevuSistemi.Models.ViewModels;
using RehabilitasyonRandevuSistemi.Helpers;

namespace RehabilitasyonRandevuSistemi.Services;

/// <summary>
/// 📝 Seans notları için service implementasyonu
/// </summary>
public class SeansNotuService : ISeansNotuService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<SeansNotuService> _logger;

    public SeansNotuService(ApplicationDbContext context, ILogger<SeansNotuService> logger)
    {
        _context = context;
        _logger = logger;
    }

    #region 📋 Seans Notu CRUD İşlemleri

    /// <summary>
    /// Tüm seans notlarını getirir
    /// </summary>
    public async Task<IEnumerable<SeansNotuViewModel>> GetAllAsync(int? danisanId = null, int? terapistId = null, DateTime? baslangic = null, DateTime? bitis = null)
    {
        try
        {
            var query = _context.SeansNotlari
                .Include(sn => sn.Randevu)
                    .ThenInclude(r => r!.Danisan)
                .Include(sn => sn.Terapist)
                .Where(sn => sn.AktifMi)
                .AsQueryable();

            // 🔍 Filtreler
            if (danisanId.HasValue)
                query = query.Where(sn => sn.Randevu != null && sn.Randevu.DanisanId == danisanId.Value);

            if (terapistId.HasValue)
                query = query.Where(sn => sn.TerapistId == terapistId.Value);

            if (baslangic.HasValue)
                query = query.Where(sn => sn.SeansTarihi >= baslangic.Value);

            if (bitis.HasValue)
                query = query.Where(sn => sn.SeansTarihi <= bitis.Value);

            var seansNotlari = await query
                .OrderByDescending(sn => sn.SeansTarihi)
                .ThenByDescending(sn => sn.KayitTarihi)
                .ToListAsync();

            return seansNotlari.Select(MapToViewModel).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Seans notları getirilirken hata oluştu");
            throw;
        }
    }

    /// <summary>
    /// Belirli bir seans notunu getirir
    /// </summary>
    public async Task<SeansNotuViewModel?> GetByIdAsync(int id)
    {
        try
        {
            var seansNotu = await _context.SeansNotlari
                .Include(sn => sn.Randevu)
                    .ThenInclude(r => r!.Danisan)
                .Include(sn => sn.Terapist)
                .FirstOrDefaultAsync(sn => sn.Id == id && sn.AktifMi);

            return seansNotu != null ? MapToViewModel(seansNotu) : null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Seans notu getirilirken hata oluştu. ID: {Id}", id);
            throw;
        }
    }

    /// <summary>
    /// Randevuya ait seans notlarını getirir
    /// </summary>
    public async Task<IEnumerable<SeansNotuViewModel>> GetByRandevuIdAsync(int randevuId)
    {
        try
        {
            var seansNotlari = await _context.SeansNotlari
                .Include(sn => sn.Terapist)
                .Where(sn => sn.RandevuId == randevuId && sn.AktifMi)
                .OrderByDescending(sn => sn.SeansTarihi)
                .ThenByDescending(sn => sn.KayitTarihi)
                .ToListAsync();

            return seansNotlari.Select(MapToViewModel).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Randevu seans notları getirilirken hata oluştu. RandevuId: {RandevuId}", randevuId);
            throw;
        }
    }

    /// <summary>
    /// Danışana ait seans notlarını getirir
    /// </summary>
    public async Task<IEnumerable<SeansNotuViewModel>> GetByDanisanIdAsync(int danisanId)
    {
        try
        {
            var seansNotlari = await _context.SeansNotlari
                .Include(sn => sn.Randevu)
                .Include(sn => sn.Terapist)
                .Where(sn => sn.Randevu != null && sn.Randevu.DanisanId == danisanId && sn.AktifMi)
                .OrderByDescending(sn => sn.SeansTarihi)
                .ThenByDescending(sn => sn.KayitTarihi)
                .ToListAsync();

            return seansNotlari.Select(MapToViewModel).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Danışan seans notları getirilirken hata oluştu. DanisanId: {DanisanId}", danisanId);
            throw;
        }
    }

    /// <summary>
    /// Terapiste ait seans notlarını getirir
    /// </summary>
    public async Task<IEnumerable<SeansNotuViewModel>> GetByTerapistIdAsync(int terapistId)
    {
        try
        {
            var seansNotlari = await _context.SeansNotlari
                .Include(sn => sn.Randevu)
                    .ThenInclude(r => r!.Danisan)
                .Where(sn => sn.TerapistId == terapistId && sn.AktifMi)
                .OrderByDescending(sn => sn.SeansTarihi)
                .ThenByDescending(sn => sn.KayitTarihi)
                .ToListAsync();

            return seansNotlari.Select(MapToViewModel).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Terapist seans notları getirilirken hata oluştu. TerapistId: {TerapistId}", terapistId);
            throw;
        }
    }

    /// <summary>
    /// Yeni seans notu oluşturur
    /// </summary>
    public async Task<(bool basarili, string mesaj, int? seansNotuId)> CreateAsync(SeansNotuViewModel model, int olusturanKullaniciId)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            // Validasyon
            var validationResult = await ValidateSeansNotuAsync(model);
            if (!validationResult.gecerli)
            {
                return (false, validationResult.mesaj, null);
            }

            var seansNotu = new SeansNotu
            {
                RandevuId = model.RandevuId,
                TerapistId = model.TerapistId,
                Not = model.Not,
                Hedefler = model.Hedefler,
                Ilerleme = model.Ilerleme,
                SonrakiPlan = model.SonrakiPlan,
                Etiketler = string.Join(",", model.Etiketler ?? new List<string>()),
                SeansDegerlendirmesi = model.SeansDegerlendirmesi,
                DanisanKatilimi = model.DanisanKatilimi,
                SeansTarihi = model.SeansTarihi,
                OlusturanKullaniciId = olusturanKullaniciId,
                KayitTarihi = DateTimeHelper.Now,
                AktifMi = true
            };

            _context.SeansNotlari.Add(seansNotu);
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            _logger.LogInformation("Seans notu oluşturuldu. ID: {Id}, TerapistId: {TerapistId}", seansNotu.Id, seansNotu.TerapistId);
            return (true, "Seans notu başarıyla oluşturuldu.", seansNotu.Id);
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            _logger.LogError(ex, "Seans notu oluşturulurken hata oluştu");
            return (false, "Seans notu oluşturulurken bir hata oluştu.", null);
        }
    }

    /// <summary>
    /// Seans notunu günceller
    /// </summary>
    public async Task<(bool basarili, string mesaj)> UpdateAsync(int id, SeansNotuViewModel model, int guncelleyenKullaniciId)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var seansNotu = await _context.SeansNotlari.FindAsync(id);
            if (seansNotu == null)
            {
                return (false, "Seans notu bulunamadı.");
            }

            // Validasyon
            var validationResult = await ValidateSeansNotuAsync(model);
            if (!validationResult.gecerli)
            {
                return (false, validationResult.mesaj);
            }

            seansNotu.RandevuId = model.RandevuId;
            seansNotu.TerapistId = model.TerapistId;
            seansNotu.Not = model.Not;
            seansNotu.Hedefler = model.Hedefler;
            seansNotu.Ilerleme = model.Ilerleme;
            seansNotu.SonrakiPlan = model.SonrakiPlan;
            seansNotu.Etiketler = string.Join(",", model.Etiketler ?? new List<string>());
            seansNotu.SeansDegerlendirmesi = model.SeansDegerlendirmesi;
            seansNotu.DanisanKatilimi = model.DanisanKatilimi;
            seansNotu.SeansTarihi = model.SeansTarihi;
            seansNotu.GuncelleyenKullaniciId = guncelleyenKullaniciId;
            seansNotu.GuncellenmeTarihi = DateTimeHelper.Now;

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            _logger.LogInformation("Seans notu güncellendi. ID: {Id}", id);
            return (true, "Seans notu başarıyla güncellendi.");
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            _logger.LogError(ex, "Seans notu güncellenirken hata oluştu. ID: {Id}", id);
            return (false, "Seans notu güncellenirken bir hata oluştu.");
        }
    }

    /// <summary>
    /// Seans notunu siler (soft delete)
    /// </summary>
    public async Task<(bool basarili, string mesaj)> DeleteAsync(int id, int silenKullaniciId)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var seansNotu = await _context.SeansNotlari.FindAsync(id);
            if (seansNotu == null)
            {
                return (false, "Seans notu bulunamadı.");
            }

            seansNotu.AktifMi = false;
            seansNotu.GuncelleyenKullaniciId = silenKullaniciId;
            seansNotu.GuncellenmeTarihi = DateTimeHelper.Now;

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            _logger.LogInformation("Seans notu silindi. ID: {Id}", id);
            return (true, "Seans notu başarıyla silindi.");
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            _logger.LogError(ex, "Seans notu silinirken hata oluştu. ID: {Id}", id);
            return (false, "Seans notu silinirken bir hata oluştu.");
        }
    }

    #endregion

    #region 📊 İstatistik ve Raporlama

    /// <summary>
    /// Danışanın seans istatistiklerini getirir
    /// </summary>
    public async Task<DanisanSeansAnaliziViewModel?> GetDanisanSeansAnaliziAsync(int danisanId)
    {
        try
        {
            var seansNotlari = await _context.SeansNotlari
                .Include(sn => sn.Randevu)
                .Where(sn => sn.Randevu != null && sn.Randevu.DanisanId == danisanId && sn.AktifMi)
                .ToListAsync();

            if (!seansNotlari.Any())
                return null;

            var analiz = new DanisanSeansAnaliziViewModel
            {
                DanisanId = danisanId,
                ToplamSeansSayisi = seansNotlari.Count,
                OrtalamaKatilim = seansNotlari.Where(sn => sn.DanisanKatilimi).Count() / (double)seansNotlari.Count * 100,
                SonSeansTarihi = seansNotlari.Max(sn => sn.SeansTarihi),
                IlkSeansTarihi = seansNotlari.Min(sn => sn.SeansTarihi),
                OrtalamaDegerlendirme = seansNotlari.Where(sn => sn.SeansDegerlendirmesi.HasValue)
                    .Average(sn => sn.SeansDegerlendirmesi!.Value)
            };

            return analiz;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Danışan seans analizi oluşturulurken hata oluştu. DanisanId: {DanisanId}", danisanId);
            throw;
        }
    }

    /// <summary>
    /// Terapistin seans istatistiklerini getirir
    /// </summary>
    public async Task<TerapistSeansAnaliziViewModel?> GetTerapistSeansAnaliziAsync(int terapistId)
    {
        try
        {
            var seansNotlari = await _context.SeansNotlari
                .Include(sn => sn.Randevu)
                .Where(sn => sn.TerapistId == terapistId && sn.AktifMi)
                .ToListAsync();

            if (!seansNotlari.Any())
                return null;

            var analiz = new TerapistSeansAnaliziViewModel
            {
                TerapistId = terapistId,
                ToplamSeansSayisi = seansNotlari.Count,
                OrtalamaKatilim = seansNotlari.Where(sn => sn.DanisanKatilimi).Count() / (double)seansNotlari.Count * 100,
                SonSeansTarihi = seansNotlari.Max(sn => sn.SeansTarihi),
                IlkSeansTarihi = seansNotlari.Min(sn => sn.SeansTarihi),
                OrtalamaDegerlendirme = seansNotlari.Where(sn => sn.SeansDegerlendirmesi.HasValue)
                    .Average(sn => sn.SeansDegerlendirmesi!.Value)
            };

            return analiz;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Terapist seans analizi oluşturulurken hata oluştu. TerapistId: {TerapistId}", terapistId);
            throw;
        }
    }

    /// <summary>
    /// Seans notlarında arama yapar
    /// </summary>
    public async Task<IEnumerable<SeansNotuViewModel>> SearchAsync(string searchTerm, int? terapistId = null)
    {
        try
        {
            var query = _context.SeansNotlari
                .Include(sn => sn.Randevu)
                    .ThenInclude(r => r!.Danisan)
                .Include(sn => sn.Terapist)
                .Where(sn => sn.AktifMi)
                .AsQueryable();

            if (terapistId.HasValue)
                query = query.Where(sn => sn.TerapistId == terapistId.Value);

            var seansNotlari = await query
                .Where(sn => (sn.Not ?? "").Contains(searchTerm) || 
                           (sn.Hedefler ?? "").Contains(searchTerm) || 
                           (sn.Ilerleme ?? "").Contains(searchTerm) ||
                           (sn.SonrakiPlan ?? "").Contains(searchTerm) ||
                           (sn.Etiketler ?? "").Contains(searchTerm))
                .OrderByDescending(sn => sn.SeansTarihi)
                .ThenByDescending(sn => sn.KayitTarihi)
                .ToListAsync();

            return seansNotlari.Select(MapToViewModel).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Seans notları arama yapılırken hata oluştu. SearchTerm: {SearchTerm}", searchTerm);
            throw;
        }
    }

    #endregion

    #region ✅ Validasyon

    /// <summary>
    /// Randevu için seans notu var mı kontrol eder
    /// </summary>
    public async Task<bool> HasSeansNotuAsync(int randevuId)
    {
        try
        {
            return await _context.SeansNotlari
                .AnyAsync(sn => sn.RandevuId == randevuId && sn.AktifMi);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Seans notu kontrolü yapılırken hata oluştu. RandevuId: {RandevuId}", randevuId);
            throw;
        }
    }

    /// <summary>
    /// Seans notu oluşturulabilir mi kontrol eder
    /// </summary>
    public async Task<(bool gecerli, string mesaj)> ValidateSeansNotuAsync(SeansNotuViewModel model)
    {
        try
        {
            // Randevu kontrolü
            if (model.RandevuId > 0)
            {
                var randevu = await _context.Randevular
                    .FirstOrDefaultAsync(r => r.Id == model.RandevuId && r.AktifMi);
                
                if (randevu == null)
                    return (false, "Geçersiz randevu seçimi.");
            }

            // Terapist kontrolü
            var terapist = await _context.Terapistler
                .FirstOrDefaultAsync(t => t.Id == model.TerapistId && t.AktifMi);
            
            if (terapist == null)
                return (false, "Geçersiz terapist seçimi.");

            // Tarih kontrolü
            if (model.SeansTarihi > DateTimeHelper.Now)
                return (false, "Seans tarihi gelecekte olamaz.");

            return (true, "Validasyon başarılı.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Seans notu validasyonu yapılırken hata oluştu");
            return (false, "Validasyon sırasında bir hata oluştu.");
        }
    }

    #endregion

    #region 🔧 Helper Methods

    /// <summary>
    /// SeansNotu entity'sini ViewModel'e dönüştürür
    /// </summary>
    private static SeansNotuViewModel MapToViewModel(SeansNotu seansNotu)
    {
        return new SeansNotuViewModel
        {
            Id = seansNotu.Id,
            RandevuId = seansNotu.RandevuId,
            TerapistId = seansNotu.TerapistId,
            Not = seansNotu.Not,
            Hedefler = seansNotu.Hedefler,
            Ilerleme = seansNotu.Ilerleme,
            SonrakiPlan = seansNotu.SonrakiPlan,
            Etiketler = seansNotu.EtiketListesi,
            SeansDegerlendirmesi = seansNotu.SeansDegerlendirmesi,
            DanisanKatilimi = seansNotu.DanisanKatilimi,
            SeansTarihi = seansNotu.SeansTarihi,
            DanisanAdi = seansNotu.DanisanAdi,
            TerapistAdi = seansNotu.TerapistAdi,
            UzmanlikAlani = seansNotu.Randevu?.UzmanlikAlaniKategorisi?.Ad ?? "",
            RandevuTarihi = seansNotu.Randevu?.Baslangic,
            RandevuSaati = seansNotu.Randevu?.Baslangic.ToString("HH:mm")
        };
    }

    #endregion
}
