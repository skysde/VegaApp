using Microsoft.EntityFrameworkCore;
using RehabilitasyonRandevuSistemi.Data;
using RehabilitasyonRandevuSistemi.Models;
using RehabilitasyonRandevuSistemi.Models.ViewModels;

namespace RehabilitasyonRandevuSistemi.Services;

/// <summary>
/// 🎯 Doktor öneri sistemi servisi
/// Akıllı doktor seçimi için öneriler üretir
/// </summary>
public class DoktorOneriService : IDoktorOneriService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<DoktorOneriService> _logger;

    public DoktorOneriService(ApplicationDbContext context, ILogger<DoktorOneriService> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// Danışan için doktor önerilerini getirir
    /// </summary>
    public async Task<List<DoktorOneriViewModel>> GetDoktorOnerileriAsync(int danisanId)
    {
        try
        {
            _logger.LogInformation("🔍 Doktor önerileri getiriliyor: {DanisanId}", danisanId);

            var oneriler = new List<DoktorOneriViewModel>();

            // 1. Danışanın aktif doktorları (En yüksek öncelik)
            var aktifDoktorlar = await GetAktifDoktorlarAsync(danisanId);
            oneriler.AddRange(aktifDoktorlar.Select(d => new DoktorOneriViewModel
            {
                DoktorId = d.Id,
                AdSoyad = d.AdSoyad,
                Uzmanlik = d.UzmanlikAlani,
                Kurum = d.HastaneKurum,
                SicilNo = "",
                Tip = DoktorTipi.AktifTakip,
                Oncelik = 1,
                Aciklama = "Aktif takip eden doktor",
                Renk = "success",
                Icon = "fas fa-user-md"
            }));

            // 2. Geçmiş raporlardaki doktorlar
            var gecmisDoktorlar = await GetGecmisRaporDoktorlariAsync(danisanId);
            oneriler.AddRange(gecmisDoktorlar.Select(d => new DoktorOneriViewModel
            {
                DoktorId = d.Id,
                AdSoyad = d.AdSoyad,
                Uzmanlik = d.UzmanlikAlani,
                Kurum = d.HastaneKurum,
                SicilNo = "",
                Tip = DoktorTipi.GecmisRapor,
                Oncelik = 2,
                Aciklama = "Geçmiş raporlarda kullanılan",
                Renk = "info",
                Icon = "fas fa-history"
            }));

            // 3. En çok kullanılan doktorlar (sistem geneli)
            var populerDoktorlar = await GetPopulerDoktorlarAsync();
            oneriler.AddRange(populerDoktorlar.Select(d => new DoktorOneriViewModel
            {
                DoktorId = d.Id,
                AdSoyad = d.AdSoyad,
                Uzmanlik = d.UzmanlikAlani,
                Kurum = d.HastaneKurum,
                SicilNo = "",
                Tip = DoktorTipi.Sistem,
                Oncelik = 3,
                Aciklama = "Sık kullanılan doktor",
                Renk = "warning",
                Icon = "fas fa-star"
            }));

            // Öncelik sırasına göre sırala ve en fazla 10 tane döndür
            var sonuc = oneriler
                .OrderBy(o => o.Oncelik)
                .Take(10)
                .ToList();

            _logger.LogInformation("✅ {Count} doktor önerisi bulundu", sonuc.Count);
            return sonuc;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Doktor önerileri getirilirken hata oluştu: {DanisanId}", danisanId);
            return new List<DoktorOneriViewModel>();
        }
    }

    /// <summary>
    /// Danışanın aktif doktorlarını getirir
    /// </summary>
    private async Task<List<Doktor>> GetAktifDoktorlarAsync(int danisanId)
    {
        return await _context.DanisanDoktorlar
            .Include(dd => dd.Doktor)
            .Where(dd => dd.DanisanId == danisanId && 
                        dd.AktifMi && 
                        dd.BitisTarihi == null)
            .Select(dd => dd.Doktor)
            .ToListAsync();
    }

    /// <summary>
    /// Geçmiş raporlardaki doktorları getirir
    /// </summary>
    private async Task<List<Doktor>> GetGecmisRaporDoktorlariAsync(int danisanId)
    {
        return await _context.DoktorRaporlari
            .Include(dr => dr.Doktor)
            .Where(dr => dr.DanisanId == danisanId && 
                        dr.AktifMi && 
                        dr.DoktorId.HasValue)
            .Select(dr => dr.Doktor!)
            .Distinct()
            .OrderByDescending(d => d.OlusturmaTarihi)
            .Take(5)
            .ToListAsync();
    }

    /// <summary>
    /// En çok kullanılan doktorları getirir
    /// </summary>
    private async Task<List<Doktor>> GetPopulerDoktorlarAsync()
    {
        return await _context.DoktorRaporlari
            .Include(dr => dr.Doktor)
            .Where(dr => dr.AktifMi && dr.DoktorId.HasValue)
            .GroupBy(dr => dr.DoktorId)
            .Select(g => new { Doktor = g.First().Doktor!, KullanımSayisi = g.Count() })
            .OrderByDescending(x => x.KullanımSayisi)
            .Take(5)
            .Select(x => x.Doktor)
            .ToListAsync();
    }

    /// <summary>
    /// Doktor arama yapar
    /// </summary>
    public async Task<List<DoktorOneriViewModel>> SearchDoktorlarAsync(string searchTerm)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return new List<DoktorOneriViewModel>();

            var doktorlar = await _context.Doktorlar
                .Where(d => d.AktifMi && 
                           (d.AdSoyad.Contains(searchTerm) ||
                            d.UzmanlikAlani.Contains(searchTerm) ||
                            d.HastaneKurum.Contains(searchTerm)))
                .OrderBy(d => d.AdSoyad)
                .Take(10)
                .ToListAsync();

            return doktorlar.Select(d => new DoktorOneriViewModel
            {
                DoktorId = d.Id,
                AdSoyad = d.AdSoyad,
                Uzmanlik = d.UzmanlikAlani,
                Kurum = d.HastaneKurum,
                SicilNo = "",
                Tip = DoktorTipi.Sistem,
                Oncelik = 4,
                Aciklama = "Arama sonucu",
                Renk = "secondary",
                Icon = "fas fa-search"
            }).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Doktor arama sırasında hata oluştu: {SearchTerm}", searchTerm);
            return new List<DoktorOneriViewModel>();
        }
    }

    /// <summary>
    /// Doktor bilgilerini getirir
    /// </summary>
    public async Task<DoktorOneriViewModel?> GetDoktorBilgileriAsync(int doktorId)
    {
        try
        {
            var doktor = await _context.Doktorlar
                .FirstOrDefaultAsync(d => d.Id == doktorId && d.AktifMi);

            if (doktor == null)
                return null;

            return new DoktorOneriViewModel
            {
                DoktorId = doktor.Id,
                AdSoyad = doktor.AdSoyad,
                Uzmanlik = doktor.UzmanlikAlani,
                Kurum = doktor.HastaneKurum,
                SicilNo = "",
                Tip = DoktorTipi.Sistem,
                Oncelik = 1,
                Aciklama = "Seçilen doktor",
                Renk = "primary",
                Icon = "fas fa-user-md"
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Doktor bilgileri getirilirken hata oluştu: {DoktorId}", doktorId);
            return null;
        }
    }
}
