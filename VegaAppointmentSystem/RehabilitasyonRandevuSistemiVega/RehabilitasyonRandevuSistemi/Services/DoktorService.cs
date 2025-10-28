using Microsoft.EntityFrameworkCore;
using RehabilitasyonRandevuSistemi.Data;
using RehabilitasyonRandevuSistemi.Models;
using RehabilitasyonRandevuSistemi.Models.ViewModels;

namespace RehabilitasyonRandevuSistemi.Services;

/// <summary>
/// 👨‍⚕️ Doktor işlemleri servisi
/// </summary>
public class DoktorService : BaseService<Doktor, DoktorViewModel>, IDoktorService
{
    public DoktorService(ApplicationDbContext context, ILogger<DoktorService> logger, ICacheService cacheService)
        : base(context, logger, cacheService)
    {
    }

    public new async Task<List<Doktor>> GetAllAsync()
    {
        return await _context.Doktorlar
            .Where(d => d.AktifMi)
            .OrderBy(d => d.AdSoyad)
            .ToListAsync();
    }

    public new async Task<Doktor?> GetByIdAsync(int id)
    {
        return await _context.Doktorlar
            .Include(d => d.DanisanDoktorlar)
                .ThenInclude(dd => dd.Danisan)
            .FirstOrDefaultAsync(d => d.Id == id && d.AktifMi);
    }

    public new async Task<bool> AddAsync(Doktor doktor)
    {
        try
        {
            _context.Doktorlar.Add(doktor);
            await _context.SaveChangesAsync();
            
            // Cache temizle
            await _cacheService.RemoveByPatternAsync("doktorlar_");
            
            _logger.LogInformation("✅ Yeni doktor eklendi: {DoktorAdi}", doktor.AdSoyad);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Doktor eklenirken hata oluştu");
            return false;
        }
    }

    public new async Task<bool> UpdateAsync(Doktor doktor)
    {
        try
        {
            _context.Doktorlar.Update(doktor);
            await _context.SaveChangesAsync();
            
            // Cache temizle
            await _cacheService.RemoveByPatternAsync("doktorlar_");
            
            _logger.LogInformation("✅ Doktor güncellendi: {DoktorAdi}", doktor.AdSoyad);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Doktor güncellenirken hata oluştu");
            return false;
        }
    }

    public new async Task<bool> DeleteAsync(int id)
    {
        try
        {
            var doktor = await _context.Doktorlar.FindAsync(id);
            if (doktor == null) return false;

            doktor.AktifMi = false;
            doktor.GuncellenmeTarihi = DateTime.Now;
            
            await _context.SaveChangesAsync();
            
            // Cache temizle
            await _cacheService.RemoveByPatternAsync("doktorlar_");
            
            _logger.LogInformation("✅ Doktor silindi: {DoktorAdi}", doktor.AdSoyad);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Doktor silinirken hata oluştu");
            return false;
        }
    }

    public async Task<bool> AssignToDanisanAsync(int danisanId, int doktorId, DateTime? baslangicTarihi = null, string? takipNotu = null)
    {
        try
        {
            // Mevcut atama var mı kontrol et
            var mevcutAtama = await _context.DanisanDoktorlar
                .FirstOrDefaultAsync(dd => dd.DanisanId == danisanId && dd.DoktorId == doktorId && dd.AktifMi);

            if (mevcutAtama != null)
            {
                _logger.LogWarning("⚠️ Bu doktor zaten danışana atanmış: {DanisanId} - {DoktorId}", danisanId, doktorId);
                return false;
            }

            var danisanDoktor = new DanisanDoktor
            {
                DanisanId = danisanId,
                DoktorId = doktorId,
                BaslangicTarihi = baslangicTarihi ?? DateTime.Today,
                TakipNotu = takipNotu,
                AktifMi = true,
                OlusturmaTarihi = DateTime.Now
            };

            _context.DanisanDoktorlar.Add(danisanDoktor);
            await _context.SaveChangesAsync();

            _logger.LogInformation("✅ Doktor danışana atandı: {DoktorId} - {DanisanId}", doktorId, danisanId);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Doktor atanırken hata oluştu");
            return false;
        }
    }

    public async Task<bool> RemoveFromDanisanAsync(int danisanId, int doktorId, DateTime bitisTarihi)
    {
        try
        {
            var atama = await _context.DanisanDoktorlar
                .FirstOrDefaultAsync(dd => dd.DanisanId == danisanId && dd.DoktorId == doktorId && dd.AktifMi);

            if (atama == null) return false;

            atama.BitisTarihi = bitisTarihi;
            atama.GuncellenmeTarihi = DateTime.Now;

            await _context.SaveChangesAsync();

            _logger.LogInformation("✅ Doktor ataması kaldırıldı: {DoktorId} - {DanisanId}", doktorId, danisanId);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Doktor ataması kaldırılırken hata oluştu");
            return false;
        }
    }

    public async Task<List<Doktor>> GetDanisanDoktorlariAsync(int danisanId)
    {
        return await _context.DanisanDoktorlar
            .Include(dd => dd.Doktor)
            .Where(dd => dd.DanisanId == danisanId && dd.AktifMi && dd.BitisTarihi == null)
            .Select(dd => dd.Doktor)
            .ToListAsync();
    }

    public async Task<List<Danisan>> GetDoktorDanisanlariAsync(int doktorId)
    {
        return await _context.DanisanDoktorlar
            .Include(dd => dd.Danisan)
            .Where(dd => dd.DoktorId == doktorId && dd.AktifMi && dd.BitisTarihi == null)
            .Select(dd => dd.Danisan)
            .ToListAsync();
    }

    public async Task<object> GetStatisticsAsync()
    {
        var toplamDoktor = await _context.Doktorlar.CountAsync(d => d.AktifMi);
        var aktifAtamalar = await _context.DanisanDoktorlar.CountAsync(dd => dd.AktifMi && dd.BitisTarihi == null);
        var sonEklenenDoktor = await _context.Doktorlar
            .Where(d => d.AktifMi)
            .OrderByDescending(d => d.OlusturmaTarihi)
            .FirstOrDefaultAsync();

        return new
        {
            ToplamDoktor = toplamDoktor,
            AktifAtamalar = aktifAtamalar,
            SonEklenenDoktor = sonEklenenDoktor?.AdSoyad ?? "Yok"
        };
    }

    /// <summary>
    /// 🚀 Hızlı doktor ekleme - doktoru oluştur veya mevcut olanı getir
    /// </summary>
    public async Task<Doktor> GetOrCreateDoktorAsync(string adSoyad, string? uzmanlikAlani, string? hastaneKurum)
    {
        try
        {
            // Önce mevcut doktoru ara (ad soyad ile)
            var mevcutDoktor = await _context.Doktorlar
                .FirstOrDefaultAsync(d => d.AdSoyad.ToLower() == adSoyad.ToLower() && d.AktifMi);

            if (mevcutDoktor != null)
            {
                _logger.LogInformation("✅ Mevcut doktor bulundu: {AdSoyad}", adSoyad);
                return mevcutDoktor;
            }

            // Yeni doktor oluştur
            var yeniDoktor = new Doktor
            {
                AdSoyad = adSoyad.Trim(),
                UzmanlikAlani = uzmanlikAlani?.Trim(),
                HastaneKurum = hastaneKurum?.Trim(),
                AktifMi = true,
                OlusturmaTarihi = DateTime.Now
            };

            _context.Doktorlar.Add(yeniDoktor);
            await _context.SaveChangesAsync();

            _logger.LogInformation("✅ Yeni doktor oluşturuldu: {AdSoyad}", adSoyad);
            return yeniDoktor;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Doktor oluşturma/getirme hatası: {AdSoyad}", adSoyad);
            throw;
        }
    }
}
