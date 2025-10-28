using Microsoft.EntityFrameworkCore;
using RehabilitasyonRandevuSistemi.Data;
using RehabilitasyonRandevuSistemi.Models;
using RehabilitasyonRandevuSistemi.Models.ViewModels;
using RehabilitasyonRandevuSistemi.Models.Enums;
using DegerlendirmeDurumu = RehabilitasyonRandevuSistemi.Models.Enums.DegerlendirmeDurumu;
using ModelsDegerlendirmeDurumu = RehabilitasyonRandevuSistemi.Models.DegerlendirmeDurumu;

namespace RehabilitasyonRandevuSistemi.Services;

/// <summary>
/// 📋 Değerlendirme formu servisi
/// </summary>
public class DegerlendirmeFormuService : IDegerlendirmeFormuService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<DegerlendirmeFormuService> _logger;

    public DegerlendirmeFormuService(ApplicationDbContext context, ILogger<DegerlendirmeFormuService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<DegerlendirmeFormu?> GetByIdAsync(int id)
    {
        return await _context.DegerlendirmeFormlari
            .Include(d => d.Danisan)
            .Include(d => d.Terapist)
            .FirstOrDefaultAsync(d => d.Id == id && d.AktifMi);
    }

    public async Task<IEnumerable<DegerlendirmeFormu>> GetAllAsync()
    {
        return await _context.DegerlendirmeFormlari
            .Include(d => d.Danisan)
            .Include(d => d.Terapist)
            .Where(d => d.AktifMi)
            .OrderByDescending(d => d.DegerlendirmeTarihi)
            .ToListAsync();
    }

    public async Task<IEnumerable<DegerlendirmeFormu>> GetByDanisanIdAsync(int danisanId)
    {
        return await _context.DegerlendirmeFormlari
            .Include(d => d.Danisan)
            .Include(d => d.Terapist)
            .Where(d => d.DanisanId == danisanId && d.AktifMi)
            .OrderByDescending(d => d.DegerlendirmeTarihi)
            .ToListAsync();
    }

    public async Task<IEnumerable<DegerlendirmeFormu>> GetByTerapistIdAsync(int terapistId)
    {
        return await _context.DegerlendirmeFormlari
            .Include(d => d.Danisan)
            .Include(d => d.Terapist)
            .Where(d => d.TerapistId == terapistId && d.AktifMi)
            .OrderByDescending(d => d.DegerlendirmeTarihi)
            .ToListAsync();
    }

    public async Task<DegerlendirmeFormu> AddAsync(DegerlendirmeFormuViewModel model)
    {
        var degerlendirmeFormu = new DegerlendirmeFormu
        {
            DanisanId = model.DanisanId,
            TerapistId = model.TerapistId,
            DegerlendirmeTarihi = model.DegerlendirmeTarihi,
            DegerlendirmeTuru = model.DegerlendirmeTuru,
            GozlemNotlari = model.GozlemNotlari,
            GucluYonler = model.GucluYonler,
            GelismeAlanlari = model.GelismeAlanlari,
            OnerilerVeHedefler = model.OnerilerVeHedefler,
            AileBilgilendirme = model.AileBilgilendirme,
            SonrakiAdimlar = model.SonrakiAdimlar,
            DevamliDanisanOlabilirMi = model.DevamliDanisanOlabilirMi,
            GenelPuan = model.GenelPuan,
            Durum = model.Durum,
            EkNotlar = model.EkNotlar
        };

        _context.DegerlendirmeFormlari.Add(degerlendirmeFormu);
        await _context.SaveChangesAsync();

        // Eğer devamlı danışan yapılabilir işaretlendiyse, danışanı güncelle
        if (model.DevamliDanisanOlabilirMi && model.DevamliDanisanYapilmaTarihi.HasValue)
        {
            await DevamliDanisanYapAsync(degerlendirmeFormu.Id);
        }

        return degerlendirmeFormu;
    }

    public async Task<DegerlendirmeFormu> UpdateAsync(int id, DegerlendirmeFormuViewModel model)
    {
        var degerlendirmeFormu = await GetByIdAsync(id);
        if (degerlendirmeFormu == null)
        {
            throw new ArgumentException("Değerlendirme formu bulunamadı.");
        }

        degerlendirmeFormu.DanisanId = model.DanisanId;
        degerlendirmeFormu.TerapistId = model.TerapistId;
        degerlendirmeFormu.DegerlendirmeTarihi = model.DegerlendirmeTarihi;
        degerlendirmeFormu.DegerlendirmeTuru = model.DegerlendirmeTuru;
        degerlendirmeFormu.GozlemNotlari = model.GozlemNotlari;
        degerlendirmeFormu.GucluYonler = model.GucluYonler;
        degerlendirmeFormu.GelismeAlanlari = model.GelismeAlanlari;
        degerlendirmeFormu.OnerilerVeHedefler = model.OnerilerVeHedefler;
        degerlendirmeFormu.AileBilgilendirme = model.AileBilgilendirme;
        degerlendirmeFormu.SonrakiAdimlar = model.SonrakiAdimlar;
        degerlendirmeFormu.DevamliDanisanOlabilirMi = model.DevamliDanisanOlabilirMi;
        degerlendirmeFormu.GenelPuan = model.GenelPuan;
        degerlendirmeFormu.Durum = model.Durum;
        degerlendirmeFormu.EkNotlar = model.EkNotlar;

        await _context.SaveChangesAsync();

        // Eğer devamlı danışan yapılabilir işaretlendiyse, danışanı güncelle
        if (model.DevamliDanisanOlabilirMi && model.DevamliDanisanYapilmaTarihi.HasValue)
        {
            await DevamliDanisanYapAsync(degerlendirmeFormu.Id);
        }

        return degerlendirmeFormu;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var degerlendirmeFormu = await GetByIdAsync(id);
        if (degerlendirmeFormu == null)
        {
            return false;
        }

        degerlendirmeFormu.AktifMi = false;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DevamliDanisanYapAsync(int degerlendirmeFormuId)
    {
        try
        {
            var degerlendirmeFormu = await GetByIdAsync(degerlendirmeFormuId);
            if (degerlendirmeFormu == null)
            {
                return false;
            }

            // Danışanı devamlı danışan yap
            var danisan = await _context.Danisanlar.FindAsync(degerlendirmeFormu.DanisanId);
            if (danisan != null)
            {
                danisan.VarsayilanRandevuTuru = RandevuTuru.DevamliTakip;
                danisan.DevamliDanisanOlmaTarihi = DateTime.Today;
            }

            // Değerlendirme formunu güncelle
            degerlendirmeFormu.DevamliDanisanYapilmaTarihi = DateTime.Today;
            degerlendirmeFormu.Durum = ModelsDegerlendirmeDurumu.Onaylandi;

            await _context.SaveChangesAsync();
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Devamlı danışan yapma işlemi başarısız");
            return false;
        }
    }

    public async Task<IEnumerable<DegerlendirmeFormu>> GetBekleyenDegerlendirmelerAsync()
    {
        return await _context.DegerlendirmeFormlari
            .Include(d => d.Danisan)
            .Include(d => d.Terapist)
            .Where(d => d.AktifMi && d.Durum == ModelsDegerlendirmeDurumu.Beklemede)
            .OrderBy(d => d.DegerlendirmeTarihi)
            .ToListAsync();
    }
}
