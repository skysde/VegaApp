using Microsoft.EntityFrameworkCore;
using RehabilitasyonRandevuSistemi.Data;
using RehabilitasyonRandevuSistemi.Models;
using RehabilitasyonRandevuSistemi.Models.Enums;
using RehabilitasyonRandevuSistemi.Models.ViewModels;
using RehabilitasyonRandevuSistemi.Helpers;

namespace RehabilitasyonRandevuSistemi.Services;

/// <summary>
/// 🔁 Tekrarlayan randevu yönetimi için servis implementasyonu
/// </summary>
public class TekrarlayanRandevuService : ITekrarlayanRandevuService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<TekrarlayanRandevuService> _logger;
    private readonly IUnitOfWork _unitOfWork;

    public TekrarlayanRandevuService(
        ApplicationDbContext context, 
        ILogger<TekrarlayanRandevuService> logger,
        IUnitOfWork unitOfWork)
    {
        _context = context;
        _logger = logger;
        _unitOfWork = unitOfWork;
    }

    /// <summary>
    /// Tekrarlayan randevu serisini getirir
    /// </summary>
    public async Task<List<Randevu>> GetTekrarlayanRandevuSerisiAsync(Guid grupId)
    {
        try
        {
            var randevular = await _context.Randevular
                .Include(r => r.Danisan)
                .Include(r => r.Terapist)
                .Include(r => r.UzmanlikAlaniKategorisi)
                .Where(r => r.TekrarlayanRandevuGrupId == grupId && r.AktifMi)
                .OrderBy(r => r.Baslangic)
                .ToListAsync();

            _logger.LogInformation("Tekrarlayan randevu serisi getirildi. Grup ID: {GrupId}, Randevu Sayısı: {Sayi}", 
                grupId, randevular.Count);

            return randevular;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Tekrarlayan randevu serisi getirilirken hata oluştu. Grup ID: {GrupId}", grupId);
            return new List<Randevu>();
        }
    }

    /// <summary>
    /// Tekrarlayan randevu serisini siler (soft delete)
    /// </summary>
    public async Task<(bool basarili, string mesaj)> DeleteTekrarlayanRandevuSerisiAsync(Guid grupId)
    {
        try
        {
            var randevular = await _context.Randevular
                .Where(r => r.TekrarlayanRandevuGrupId == grupId && r.AktifMi)
                .ToListAsync();

            if (!randevular.Any())
            {
                return (false, "Tekrarlayan randevu serisi bulunamadı.");
            }

            var silinenSayisi = 0;
            foreach (var randevu in randevular)
            {
                randevu.AktifMi = false;
                randevu.GuncellenmeTarihi = DateTimeHelper.Now;
                silinenSayisi++;
            }

            await _context.SaveChangesAsync();

            _logger.LogInformation("Tekrarlayan randevu serisi silindi. Grup ID: {GrupId}, Silinen: {Sayi}", 
                grupId, silinenSayisi);

            return (true, $"Tekrarlayan randevu serisi başarıyla silindi. ({silinenSayisi} randevu)");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Tekrarlayan randevu serisi silinirken hata oluştu. Grup ID: {GrupId}", grupId);
            return (false, "Tekrarlayan randevu serisi silinirken bir hata oluştu.");
        }
    }

    /// <summary>
    /// Tekrarlayan randevu serisini günceller
    /// </summary>
    public async Task<(bool basarili, string mesaj)> UpdateTekrarlayanRandevuSerisiAsync(Guid grupId, RandevuViewModel yeniModel)
    {
        try
        {
            var randevular = await _context.Randevular
                .Where(r => r.TekrarlayanRandevuGrupId == grupId && r.AktifMi)
                .ToListAsync();

            if (!randevular.Any())
            {
                return (false, "Tekrarlayan randevu serisi bulunamadı.");
            }

            var guncellenenSayisi = 0;
            foreach (var randevu in randevular)
            {
                // Sadece gelecekteki randevuları güncelle
                if (randevu.Baslangic > DateTime.Now)
                {
                    randevu.TerapistId = yeniModel.TerapistId;
                    randevu.UzmanlikAlaniKategorisiId = yeniModel.UzmanlikAlaniKategorisiId;
                    randevu.Ucret = yeniModel.Ucret;
                    randevu.Not = yeniModel.Not;
                    randevu.GuncellenmeTarihi = DateTimeHelper.Now;
                    guncellenenSayisi++;
                }
            }

            await _context.SaveChangesAsync();

            _logger.LogInformation("Tekrarlayan randevu serisi güncellendi. Grup ID: {GrupId}, Güncellenen: {Sayi}", 
                grupId, guncellenenSayisi);

            return (true, $"Tekrarlayan randevu serisi güncellendi. ({guncellenenSayisi} gelecekteki randevu)");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Tekrarlayan randevu serisi güncellenirken hata oluştu. Grup ID: {GrupId}", grupId);
            return (false, "Tekrarlayan randevu serisi güncellenirken bir hata oluştu.");
        }
    }

    /// <summary>
    /// Gelecekteki tekrarlayan randevuları günceller
    /// </summary>
    public async Task<(bool basarili, string mesaj)> UpdateFutureTekrarlayanRandevularAsync(Guid grupId, RandevuViewModel yeniModel)
    {
        try
        {
            var gelecektekiRandevular = await _context.Randevular
                .Where(r => r.TekrarlayanRandevuGrupId == grupId && 
                           r.Baslangic > DateTime.Now && 
                           r.AktifMi)
                .ToListAsync();

            if (!gelecektekiRandevular.Any())
            {
                return (false, "Güncellenecek gelecekteki randevu bulunamadı.");
            }

            var guncellenenSayisi = 0;
            foreach (var randevu in gelecektekiRandevular)
            {
                randevu.TerapistId = yeniModel.TerapistId;
                randevu.UzmanlikAlaniKategorisiId = yeniModel.UzmanlikAlaniKategorisiId;
                randevu.Ucret = yeniModel.Ucret;
                randevu.Not = yeniModel.Not;
                randevu.GuncellenmeTarihi = DateTimeHelper.Now;
                guncellenenSayisi++;
            }

            await _context.SaveChangesAsync();

            _logger.LogInformation("Gelecekteki tekrarlayan randevular güncellendi. Grup ID: {GrupId}, Güncellenen: {Sayi}", 
                grupId, guncellenenSayisi);

            return (true, $"Gelecekteki tekrarlayan randevular güncellendi. ({guncellenenSayisi} randevu)");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Gelecekteki tekrarlayan randevular güncellenirken hata oluştu. Grup ID: {GrupId}", grupId);
            return (false, "Gelecekteki tekrarlayan randevular güncellenirken bir hata oluştu.");
        }
    }

    /// <summary>
    /// Gelecekteki tekrarlayan randevuları iptal eder
    /// </summary>
    public async Task<(bool basarili, string mesaj)> CancelFutureTekrarlayanRandevularAsync(Guid grupId, string iptalNedeni)
    {
        try
        {
            var gelecektekiRandevular = await _context.Randevular
                .Where(r => r.TekrarlayanRandevuGrupId == grupId && 
                           r.Baslangic > DateTime.Now && 
                           r.AktifMi)
                .ToListAsync();

            if (!gelecektekiRandevular.Any())
            {
                return (false, "İptal edilecek gelecekteki randevu bulunamadı.");
            }

            var iptalEdilenSayisi = 0;
            foreach (var randevu in gelecektekiRandevular)
            {
                randevu.RandevuDurumu = RandevuDurumu.Iptal;
                randevu.IptalNedeni = iptalNedeni;
                randevu.GuncellenmeTarihi = DateTimeHelper.Now;
                iptalEdilenSayisi++;
            }

            await _context.SaveChangesAsync();

            _logger.LogInformation("Gelecekteki tekrarlayan randevular iptal edildi. Grup ID: {GrupId}, İptal Edilen: {Sayi}", 
                grupId, iptalEdilenSayisi);

            return (true, $"Gelecekteki tekrarlayan randevular iptal edildi. ({iptalEdilenSayisi} randevu)");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Gelecekteki tekrarlayan randevular iptal edilirken hata oluştu. Grup ID: {GrupId}", grupId);
            return (false, "Gelecekteki tekrarlayan randevular iptal edilirken bir hata oluştu.");
        }
    }

    /// <summary>
    /// Tekrarlayan randevu istatistiklerini getirir
    /// </summary>
    public async Task<object> GetTekrarlayanRandevuIstatistikleriAsync()
    {
        try
        {
            var tekrarlayanRandevular = await _context.Randevular
                .Where(r => r.TekrarlayanMi && r.AktifMi)
                .ToListAsync();

            var istatistikler = new
            {
                ToplamSeri = tekrarlayanRandevular.GroupBy(r => r.TekrarlayanRandevuGrupId).Count(),
                ToplamRandevu = tekrarlayanRandevular.Count,
                EnPopulerPeriyod = tekrarlayanRandevular
                    .Where(r => r.TekrarPeriyodu.HasValue)
                    .GroupBy(r => r.TekrarPeriyodu)
                    .OrderByDescending(g => g.Count())
                    .Select(g => g.Key?.GetDisplayName())
                    .FirstOrDefault(),
                OrtalamaSeriUzunlugu = tekrarlayanRandevular
                    .GroupBy(r => r.TekrarlayanRandevuGrupId)
                    .Average(g => g.Count()),
                TamamlananSeriler = tekrarlayanRandevular
                    .GroupBy(r => r.TekrarlayanRandevuGrupId)
                    .Count(g => g.All(r => r.RandevuDurumu == RandevuDurumu.Geldi)),
                AktifSeriler = tekrarlayanRandevular
                    .GroupBy(r => r.TekrarlayanRandevuGrupId)
                    .Count(g => g.Any(r => r.Baslangic > DateTime.Now))
            };

            _logger.LogInformation("Tekrarlayan randevu istatistikleri getirildi. Toplam Seri: {Seri}, Toplam Randevu: {Randevu}", 
                istatistikler.ToplamSeri, istatistikler.ToplamRandevu);

            return istatistikler;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Tekrarlayan randevu istatistikleri getirilirken hata oluştu");
            return new { Hata = "İstatistikler getirilemedi." };
        }
    }

    /// <summary>
    /// Tekrarlayan randevu serisinin durumunu kontrol eder
    /// </summary>
    public async Task<(bool tamamlandi, int tamamlananSayisi, int toplamSayisi)> GetTekrarlayanRandevuSerisiDurumuAsync(Guid grupId)
    {
        try
        {
            var randevular = await _context.Randevular
                .Where(r => r.TekrarlayanRandevuGrupId == grupId && r.AktifMi)
                .ToListAsync();

            if (!randevular.Any())
            {
                return (false, 0, 0);
            }

            var toplamSayisi = randevular.Count;
            var tamamlananSayisi = randevular.Count(r => r.RandevuDurumu == RandevuDurumu.Geldi);
            var tamamlandi = tamamlananSayisi == toplamSayisi;

            _logger.LogInformation("Tekrarlayan randevu serisi durumu kontrol edildi. Grup ID: {GrupId}, Tamamlanan: {Tamamlanan}/{Toplam}", 
                grupId, tamamlananSayisi, toplamSayisi);

            return (tamamlandi, tamamlananSayisi, toplamSayisi);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Tekrarlayan randevu serisi durumu kontrol edilirken hata oluştu. Grup ID: {GrupId}", grupId);
            return (false, 0, 0);
        }
    }
}
