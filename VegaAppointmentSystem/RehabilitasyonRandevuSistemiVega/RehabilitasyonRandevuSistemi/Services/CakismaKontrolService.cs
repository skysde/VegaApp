using Microsoft.EntityFrameworkCore;
using RehabilitasyonRandevuSistemi.Data;
using RehabilitasyonRandevuSistemi.Models;
using RehabilitasyonRandevuSistemi.Models.Enums;

namespace RehabilitasyonRandevuSistemi.Services;

/// <summary>
/// ⚠️ Çakışma kontrolü için merkezi service
/// </summary>
public class CakismaKontrolService : ICakismaKontrolService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<CakismaKontrolService> _logger;

    public CakismaKontrolService(ApplicationDbContext context, ILogger<CakismaKontrolService> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// Terapist çakışması kontrol eder
    /// </summary>
    public async Task<(bool cakisiyor, List<Randevu> cakisanRandevular)> CheckTerapistCakismasiAsync(
        int terapistId, DateTime baslangic, DateTime bitis, int? haricTutulacakRandevuId = null)
    {
        try
        {
            var query = _context.Randevular
                .Include(r => r.Danisan)
                .Include(r => r.Terapist)
                .Where(r => r.TerapistId == terapistId &&
                           r.AktifMi &&
                           r.RandevuDurumu != RandevuDurumu.Iptal &&
                           (r.Baslangic < bitis && r.Bitis > baslangic));

            if (haricTutulacakRandevuId.HasValue)
            {
                query = query.Where(r => r.Id != haricTutulacakRandevuId.Value);
            }

            var cakisanRandevular = await query.ToListAsync();
            return (cakisanRandevular.Any(), cakisanRandevular);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Terapist çakışma kontrolü yapılırken hata oluştu. Terapist ID: {TerapistId}", terapistId);
            return (false, new List<Randevu>());
        }
    }

    /// <summary>
    /// Danışan çakışması kontrol eder
    /// </summary>
    public async Task<(bool cakisiyor, List<Randevu> cakisanRandevular)> CheckDanisanCakismasiAsync(
        int danisanId, DateTime baslangic, DateTime bitis, int? haricTutulacakRandevuId = null)
    {
        try
        {
            var query = _context.Randevular
                .Include(r => r.Danisan)
                .Include(r => r.Terapist)
                .Where(r => r.DanisanId == danisanId &&
                           r.AktifMi &&
                           r.RandevuDurumu != RandevuDurumu.Iptal &&
                           (r.Baslangic < bitis && r.Bitis > baslangic));

            if (haricTutulacakRandevuId.HasValue)
            {
                query = query.Where(r => r.Id != haricTutulacakRandevuId.Value);
            }

            var cakisanRandevular = await query.ToListAsync();
            return (cakisanRandevular.Any(), cakisanRandevular);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Danışan çakışma kontrolü yapılırken hata oluştu. Danışan ID: {DanisanId}", danisanId);
            return (false, new List<Randevu>());
        }
    }

    /// <summary>
    /// Kapsamlı çakışma kontrolü - Hem terapist hem danışan bazlı
    /// </summary>
    public async Task<(bool cakisiyor, List<Randevu> cakisanRandevular, string cakismaTuru)> CheckKapsamliCakismaAsync(
        int danisanId, int terapistId, DateTime baslangic, DateTime bitis, int? haricTutulacakRandevuId = null)
    {
        try
        {
            // 1. Terapist çakışması kontrol et
            var (terapistCakisiyor, terapistCakisanRandevular) = await CheckTerapistCakismasiAsync(
                terapistId, baslangic, bitis, haricTutulacakRandevuId);
            
            if (terapistCakisiyor)
            {
                return (true, terapistCakisanRandevular, "Terapist");
            }

            // 2. Danışan çakışması kontrol et
            var (danisanCakisiyor, danisanCakisanRandevular) = await CheckDanisanCakismasiAsync(
                danisanId, baslangic, bitis, haricTutulacakRandevuId);
            
            if (danisanCakisiyor)
            {
                return (true, danisanCakisanRandevular, "Danışan");
            }

            return (false, new List<Randevu>(), "");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Kapsamlı çakışma kontrolü yapılırken hata oluştu");
            return (false, new List<Randevu>(), "");
        }
    }

    /// <summary>
    /// Grup seansı katılımcı çakışması kontrol eder
    /// </summary>
    public async Task<(bool cakisiyor, List<Randevu> cakisanRandevular)> CheckGrupKatilimciCakismasiAsync(
        int danisanId, DateTime baslangic, DateTime bitis, int? haricTutulacakRandevuId = null)
    {
        try
        {
            var query = _context.Randevular
                .Include(r => r.Danisan)
                .Include(r => r.Terapist)
                .Where(r => r.DanisanId == danisanId &&
                           r.AktifMi &&
                           r.RandevuDurumu != RandevuDurumu.Iptal &&
                           (r.Baslangic < bitis && r.Bitis > baslangic));

            if (haricTutulacakRandevuId.HasValue)
            {
                query = query.Where(r => r.Id != haricTutulacakRandevuId.Value);
            }

            var cakisanRandevular = await query.ToListAsync();
            return (cakisanRandevular.Any(), cakisanRandevular);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Grup katılımcı çakışma kontrolü yapılırken hata oluştu. Danışan ID: {DanisanId}", danisanId);
            return (false, new List<Randevu>());
        }
    }

    /// <summary>
    /// İzin çakışması kontrol eder
    /// </summary>
    public async Task<(bool cakisiyor, string cakismaTuru)> CheckIzinCakismasiAsync(
        int personelId, DateTime baslangicTarihi, DateTime bitisTarihi, string tip)
    {
        try
        {
            if (tip?.ToLower() == "terapist")
            {
                var terapistIzinCakismasi = await _context.TerapistIzinler
                    .AnyAsync(ti => ti.TerapistId == personelId &&
                                  ti.AktifMi &&
                                  ti.Durum == IzinDurumu.Aktif &&
                                  ((ti.BaslangicTarihi <= bitisTarihi && ti.BitisTarihi >= baslangicTarihi)));

                if (terapistIzinCakismasi)
                {
                    return (true, "Terapist");
                }
            }
            else if (tip?.ToLower() == "personel")
            {
                var personelIzinCakismasi = await _context.PersonelIzinler
                    .AnyAsync(pi => pi.PersonelId == personelId &&
                                  pi.AktifMi &&
                                  pi.Durum == IzinDurumu.Aktif &&
                                  ((pi.BaslangicTarihi <= bitisTarihi && pi.BitisTarihi >= baslangicTarihi)));

                if (personelIzinCakismasi)
                {
                    return (true, "Personel");
                }
            }

            return (false, "");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "İzin çakışma kontrolü yapılırken hata oluştu. Personel ID: {PersonelId}", personelId);
            return (false, "");
        }
    }
}
