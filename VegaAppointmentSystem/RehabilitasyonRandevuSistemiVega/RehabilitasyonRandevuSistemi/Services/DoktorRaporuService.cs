using Microsoft.EntityFrameworkCore;
using RehabilitasyonRandevuSistemi.Data;
using RehabilitasyonRandevuSistemi.Models;
using RehabilitasyonRandevuSistemi.Models.Enums;
using RehabilitasyonRandevuSistemi.Models.ViewModels;
using RehabilitasyonRandevuSistemi.Services;
using RehabilitasyonRandevuSistemi.Extensions;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace RehabilitasyonRandevuSistemi.Services;

/// <summary>
/// 🏥 Doktor raporu işlemleri için service implementasyonu - Sadeleştirilmiş versiyon
/// </summary>
public class DoktorRaporuService : IDoktorRaporuService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<DoktorRaporuService> _logger;
    private readonly IDoktorOneriService _doktorOneriService;

    public DoktorRaporuService(ApplicationDbContext context, ILogger<DoktorRaporuService> logger, IDoktorOneriService doktorOneriService)
    {
        _context = context;
        _logger = logger;
        _doktorOneriService = doktorOneriService;
    }

    /// <summary>
    /// Tüm doktor raporlarını getirir
    /// </summary>
    public async Task<List<DoktorRaporuListViewModel>> GetAllAsync()
    {
        try
        {
            var raporlar = await _context.DoktorRaporlari
                .Include(dr => dr.Danisan)
                .Include(dr => dr.Terapist)
                .Where(dr => dr.AktifMi)
                .OrderByDescending(dr => dr.RaporTarihi)
                .Select(dr => new DoktorRaporuListViewModel
                {
                    Id = dr.Id,
                    RaporNumarasi = dr.RaporNumarasi,
                    DanisanAdi = dr.Danisan!.AdSoyad,
                    TerapistAdi = dr.Terapist!.AdSoyad,
                    RaporTarihi = dr.RaporTarihi,
                    KatilimOrani = dr.KatilimOrani,
                    OlusturmaTarihi = dr.OlusturmaTarihi
                })
                .ToListAsync();

            _logger.LogInformation("✅ {Count} doktor raporu getirildi", raporlar.Count);
            return raporlar;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Doktor raporları getirilirken hata oluştu");
            throw;
        }
    }

    /// <summary>
    /// Sayfalama ile doktor raporlarını getirir
    /// </summary>
    public async Task<(List<DoktorRaporuListViewModel> Raporlar, int ToplamSayfa, int ToplamKayit)> GetPagedAsync(
        int page = 1, int pageSize = 10, string? searchTerm = null)
    {
        try
        {
            var query = _context.DoktorRaporlari
                .Include(dr => dr.Danisan)
                .Include(dr => dr.Terapist)
                .Where(dr => dr.AktifMi);

            // Arama filtresi
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(dr =>
                    dr.RaporNumarasi.Contains(searchTerm) ||
                    dr.Danisan!.AdSoyad.Contains(searchTerm) ||
                    dr.Terapist!.AdSoyad.Contains(searchTerm));
            }

            var toplamKayit = await query.CountAsync();
            var toplamSayfa = (int)Math.Ceiling((double)toplamKayit / pageSize);

            var raporlar = await query
                .OrderByDescending(dr => dr.RaporTarihi)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(dr => new DoktorRaporuListViewModel
                {
                    Id = dr.Id,
                    RaporNumarasi = dr.RaporNumarasi,
                    DanisanAdi = dr.Danisan!.AdSoyad,
                    TerapistAdi = dr.Terapist!.AdSoyad,
                    RaporTarihi = dr.RaporTarihi,
                    KatilimOrani = dr.KatilimOrani,
                    OlusturmaTarihi = dr.OlusturmaTarihi
                })
                .ToListAsync();

            _logger.LogInformation("✅ Sayfa {Page} için {Count} doktor raporu getirildi", page, raporlar.Count);
            return (raporlar, toplamSayfa, toplamKayit);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Sayfalama ile doktor raporları getirilirken hata oluştu");
            throw;
        }
    }


    /// <summary>
    /// Doktor raporu detayını getirir
    /// </summary>
    public async Task<DoktorRaporuDetayViewModel?> GetDetayByIdAsync(int id)
    {
        try
        {
            var rapor = await _context.DoktorRaporlari
                .Include(dr => dr.Danisan)
                .Include(dr => dr.Terapist)
                .Include(dr => dr.OlusturanKullanici)
                .Include(dr => dr.GuncelleyenKullanici)
                .FirstOrDefaultAsync(dr => dr.Id == id && dr.AktifMi);

            if (rapor == null)
            {
                _logger.LogWarning("⚠️ ID {Id} doktor raporu bulunamadı", id);
                return null;
            }

            var detayViewModel = new DoktorRaporuDetayViewModel
            {
                Id = rapor.Id,
                DanisanId = rapor.DanisanId,
                TerapistId = rapor.TerapistId,
                RaporNumarasi = rapor.RaporNumarasi,
                RaporTarihi = rapor.RaporTarihi,
                RaporIcerigi = rapor.RaporIcerigi,
                KullanilanIlaclar = rapor.KullanilanIlaclar,
                ToplamSeansSayisi = rapor.ToplamSeansSayisi,
                KatilimSaglananSeansSayisi = rapor.KatilimSaglananSeansSayisi,
                KatilimOrani = rapor.KatilimOrani,
                Notlar = rapor.Notlar,
                AktifMi = rapor.AktifMi,
                OlusturmaTarihi = rapor.OlusturmaTarihi,
                GuncellenmeTarihi = rapor.GuncellenmeTarihi,
                // Danışan bilgileri
                DanisanAdi = rapor.Danisan?.AdSoyad ?? "Bilinmeyen",
                DanisanDogumTarihi = rapor.Danisan?.DogumTarihi,
                DanisanCinsiyet = rapor.Danisan?.Cinsiyet.ToString(),
                DanisanTcKimlikNo = rapor.Danisan?.TcKimlikNo,
                DanisanVeliAdi = rapor.Danisan?.VeliAdi,
                DanisanTelefon = rapor.Danisan?.Telefon,
                DanisanAdres = rapor.Danisan?.Adres,
                DanisanSehir = rapor.Danisan?.Sehir,
                // Terapist bilgileri
                TerapistAdi = rapor.Terapist?.AdSoyad ?? "Bilinmeyen",
                TerapistUzmanlikAlani = rapor.Terapist?.UzmanlikAlaniKategorisi != null ? rapor.Terapist.UzmanlikAlaniKategorisi.Ad : null,
                TerapistTelefon = rapor.Terapist?.Telefon,
                TerapistEposta = rapor.Terapist?.Email
            };

            // Randevu katılım istatistiklerini hesapla
            await CalculateAttendanceStatisticsAsync(detayViewModel);

            _logger.LogInformation("✅ ID {Id} doktor raporu detayı getirildi", id);
            return detayViewModel;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ ID {Id} doktor raporu detayı getirilirken hata oluştu", id);
            throw;
        }
    }

    /// <summary>
    /// Yeni doktor raporu oluşturur
    /// </summary>
    public async Task<bool> CreateAsync(DoktorRaporuViewModel model, int currentUserId)
    {
        try
        {
            var rapor = new DoktorRaporu
            {
                DanisanId = model.DanisanId,
                TerapistId = model.TerapistId,
                RaporNumarasi = model.RaporNumarasi,
                RaporTarihi = model.RaporTarihi,
                RaporIcerigi = model.RaporIcerigi,
                KullanilanIlaclar = model.KullanilanIlaclar,
                ToplamSeansSayisi = model.ToplamSeansSayisi,
                KatilimSaglananSeansSayisi = model.KatilimSaglananSeansSayisi,
                KatilimOrani = model.KatilimOrani,
                Notlar = model.Notlar,
                AktifMi = true,
                OlusturmaTarihi = DateTime.Now,
                OlusturanKullaniciId = currentUserId
            };

            _context.DoktorRaporlari.Add(rapor);
            await _context.SaveChangesAsync();

            _logger.LogInformation("✅ Yeni doktor raporu oluşturuldu: {RaporNo}", rapor.RaporNumarasi);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Doktor raporu oluşturulurken hata oluştu");
            return false;
        }
    }

    /// <summary>
    /// Doktor raporu günceller
    /// </summary>
    public async Task<bool> UpdateAsync(DoktorRaporuViewModel model, int currentUserId)
    {
        try
        {
            var rapor = await _context.DoktorRaporlari
                .FirstOrDefaultAsync(dr => dr.Id == model.Id && dr.AktifMi);

            if (rapor == null)
            {
                _logger.LogWarning("⚠️ ID {Id} doktor raporu bulunamadı", model.Id);
                return false;
            }

            rapor.DanisanId = model.DanisanId;
            rapor.TerapistId = model.TerapistId;
            rapor.RaporNumarasi = model.RaporNumarasi;
            rapor.RaporTarihi = model.RaporTarihi;
            rapor.RaporIcerigi = model.RaporIcerigi;
            rapor.KullanilanIlaclar = model.KullanilanIlaclar;
            rapor.ToplamSeansSayisi = model.ToplamSeansSayisi;
            rapor.KatilimSaglananSeansSayisi = model.KatilimSaglananSeansSayisi;
            rapor.KatilimOrani = model.KatilimOrani;
            rapor.Notlar = model.Notlar;
            rapor.GuncellenmeTarihi = DateTime.Now;
            rapor.GuncelleyenKullaniciId = currentUserId;

            await _context.SaveChangesAsync();

            _logger.LogInformation("✅ ID {Id} doktor raporu güncellendi", model.Id);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ ID {Id} doktor raporu güncellenirken hata oluştu", model.Id);
            return false;
        }
    }

    /// <summary>
    /// Doktor raporu siler (soft delete)
    /// </summary>
    public async Task<bool> DeleteAsync(int id, int currentUserId)
    {
        try
        {
            var rapor = await _context.DoktorRaporlari
                .FirstOrDefaultAsync(dr => dr.Id == id && dr.AktifMi);

            if (rapor == null)
            {
                _logger.LogWarning("⚠️ ID {Id} doktor raporu bulunamadı", id);
                return false;
            }

            rapor.AktifMi = false;
            rapor.GuncellenmeTarihi = DateTime.Now;
            rapor.GuncelleyenKullaniciId = currentUserId;

            await _context.SaveChangesAsync();

            _logger.LogInformation("✅ ID {Id} doktor raporu silindi", id);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ ID {Id} doktor raporu silinirken hata oluştu", id);
            return false;
        }
    }


    /// <summary>
    /// Rapor numarası oluşturur
    /// </summary>
    public async Task<string> GenerateRaporNumarasiAsync()
    {
        try
        {
            var today = DateTime.Today;
            var year = today.Year;
            var month = today.Month.ToString("D2");
            var day = today.Day.ToString("D2");

            // Bugünkü rapor sayısını bul
            var bugunkuRaporSayisi = await _context.DoktorRaporlari
                .Where(dr => dr.RaporTarihi.Date == today)
                .CountAsync();

            var siraNo = (bugunkuRaporSayisi + 1).ToString("D3");
            var raporNo = $"DR{year}{month}{day}{siraNo}";

            _logger.LogInformation("✅ Yeni rapor numarası oluşturuldu: {RaporNo}", raporNo);
            return raporNo;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Rapor numarası oluşturulurken hata oluştu");
            throw;
        }
    }


    /// <summary>
    /// Danışan verilerini getirir (AJAX için)
    /// </summary>
    public async Task<object> GetDanisanDataAsync(int danisanId)
    {
        try
        {
            var danisan = await _context.Danisanlar
                .FirstOrDefaultAsync(d => d.Id == danisanId && d.AktifMi);

            if (danisan == null)
            {
                return new { success = false, message = "Danışan bulunamadı" };
            }

            // ✅ Randevu servisinden seans istatistiklerini al
            var seansIstatistikleri = await GetSeansIstatistikleriAsync(danisanId);

            // ✅ Danışan modelinden ilaç bilgilerini al
            var kullanilanIlaclar = await GetKullanilanIlaclarAsync(danisanId);

            return new
            {
                success = true,
                kullanilanIlaclar = kullanilanIlaclar,
                seansIstatistikleri = seansIstatistikleri
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Danışan verileri getirilirken hata oluştu: {DanisanId}", danisanId);
            return new { success = false, message = "Veri getirilirken hata oluştu" };
        }
    }

    /// <summary>
    /// Seans istatistiklerini getirir
    /// </summary>
    public async Task<SeansIstatistikViewModel> GetSeansIstatistikleriAsync(int danisanId)
    {
        try
        {
            // Son 1 yıl içindeki randevuları getir
            var birYilOnce = DateTime.Now.AddYears(-1);
            
            var randevular = await _context.Randevular
                .Where(r => r.DanisanId == danisanId && 
                           r.Baslangic >= birYilOnce &&
                           r.AktifMi)
                .ToListAsync();

            var toplamSeans = randevular.Count;
            var katilimSaglananSeans = randevular.Count(r => r.RandevuDurumu == Models.Enums.RandevuDurumu.Geldi);
            var katilimOrani = toplamSeans > 0 ? (decimal)katilimSaglananSeans / toplamSeans * 100 : 0;

            return new SeansIstatistikViewModel
            {
                ToplamSeans = toplamSeans,
                KatilimSaglananSeans = katilimSaglananSeans,
                KatilimOrani = Math.Round(katilimOrani, 2)
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ 1 yıllık seans istatistikleri hesaplanırken hata oluştu: {DanisanId}", danisanId);
            return new SeansIstatistikViewModel
            {
                ToplamSeans = 0,
                KatilimSaglananSeans = 0,
                KatilimOrani = 0.0m
            };
        }
    }

    /// <summary>
    /// Kullanılan ilaçları getirir
    /// </summary>
    private async Task<string> GetKullanilanIlaclarAsync(int danisanId)
    {
        try
        {
            // Danışanın ilaç bilgilerini getir (eğer model varsa)
            var danisan = await _context.Danisanlar
                .FirstOrDefaultAsync(d => d.Id == danisanId && d.AktifMi);

            if (danisan == null)
            {
                return "Belirtilmemiş";
            }

            // Şimdilik basit bir implementasyon
            // Gelecekte ayrı bir Ilac modeli eklenebilir
            return !string.IsNullOrEmpty(danisan.Not) && danisan.Not.Contains("ilaç") 
                ? danisan.Not 
                : "Belirtilmemiş";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Kullanılan ilaçlar getirilirken hata oluştu: {DanisanId}", danisanId);
            return "Belirtilmemiş";
        }
    }

    /// <summary>
    /// Randevu katılım istatistiklerini hesaplar
    /// </summary>
    private async Task CalculateAttendanceStatisticsAsync(DoktorRaporuDetayViewModel model)
    {
        try
        {
            // Danışanın randevularını getir (son 6 ay)
            var baslangicTarihi = DateTime.Today.AddMonths(-6);
            var randevular = await _context.Randevular
                .Where(r => r.DanisanId == model.DanisanId && 
                           r.Baslangic >= baslangicTarihi && 
                           r.AktifMi)
                .ToListAsync();

            // İstatistikleri hesapla
            var toplamSeans = randevular.Count;
            var tamamlananSeans = randevular.Count(r => r.RandevuDurumu == Models.Enums.RandevuDurumu.Geldi);
            var katilimOrani = toplamSeans > 0 ? (decimal)tamamlananSeans / toplamSeans * 100 : 0;

            // Model'i güncelle
            model.ToplamSeansSayisi = toplamSeans;
            model.KatilimSaglananSeansSayisi = tamamlananSeans;
            model.KatilimOrani = Math.Round(katilimOrani, 2);

            _logger.LogInformation("✅ Danışan {DanisanId} için katılım istatistikleri hesaplandı: {Toplam}/{Katilim} (%{Oran})", 
                model.DanisanId, toplamSeans, tamamlananSeans, katilimOrani);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Danışan {DanisanId} katılım istatistikleri hesaplanırken hata oluştu", model.DanisanId);
            // Hata durumunda varsayılan değerleri kullan
            model.ToplamSeansSayisi = 0;
            model.KatilimSaglananSeansSayisi = 0;
            model.KatilimOrani = 0;
        }
    }

    /// <summary>
    /// ID'ye göre doktor raporu getirir
    /// </summary>
    public async Task<DoktorRaporuDetayViewModel?> GetByIdAsync(int id)
    {
        try
        {
            var rapor = await _context.DoktorRaporlari
                .Include(dr => dr.Danisan)
                .Include(dr => dr.Terapist)
                .FirstOrDefaultAsync(dr => dr.Id == id && dr.AktifMi);

            if (rapor == null)
            {
                _logger.LogWarning("⚠️ Doktor raporu bulunamadı: {Id}", id);
                return null;
            }

            var model = new DoktorRaporuDetayViewModel
            {
                Id = rapor.Id,
                RaporNumarasi = rapor.RaporNumarasi,
                DanisanId = rapor.DanisanId,
                DanisanAdi = rapor.Danisan!.AdSoyad,
                TerapistId = rapor.TerapistId,
                TerapistAdi = rapor.Terapist!.AdSoyad,
                RaporTarihi = rapor.RaporTarihi,
                KatilimOrani = rapor.KatilimOrani,
                OlusturmaTarihi = rapor.OlusturmaTarihi
            };

            await CalculateAttendanceStatisticsAsync(model);

            _logger.LogInformation("✅ Doktor raporu getirildi: {Id}", id);
            return model;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Doktor raporu getirilirken hata oluştu: {Id}", id);
            return null;
        }
    }

    /// <summary>
    /// Danışan ID'sine göre doktor raporlarını getirir
    /// </summary>
    public async Task<List<DoktorRaporuListViewModel>> GetByDanisanIdAsync(int danisanId)
    {
        try
        {
            var raporlar = await _context.DoktorRaporlari
                .Include(dr => dr.Danisan)
                .Include(dr => dr.Terapist)
                .Where(dr => dr.DanisanId == danisanId && dr.AktifMi)
                .OrderByDescending(dr => dr.RaporTarihi)
                .Select(dr => new DoktorRaporuListViewModel
                {
                    Id = dr.Id,
                    RaporNumarasi = dr.RaporNumarasi,
                    DanisanAdi = dr.Danisan!.AdSoyad,
                    TerapistAdi = dr.Terapist!.AdSoyad,
                    RaporTarihi = dr.RaporTarihi,
                    KatilimOrani = dr.KatilimOrani,
                    OlusturmaTarihi = dr.OlusturmaTarihi
                })
                .ToListAsync();

            _logger.LogInformation("✅ Danışan {DanisanId} için {Count} doktor raporu getirildi", danisanId, raporlar.Count);
            return raporlar;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Danışan {DanisanId} doktor raporları getirilirken hata oluştu", danisanId);
            return new List<DoktorRaporuListViewModel>();
        }
    }

    /// <summary>
    /// Terapist ID'sine göre doktor raporlarını getirir
    /// </summary>
    public async Task<List<DoktorRaporuListViewModel>> GetByTerapistIdAsync(int terapistId)
    {
        try
        {
            var raporlar = await _context.DoktorRaporlari
                .Include(dr => dr.Danisan)
                .Include(dr => dr.Terapist)
                .Where(dr => dr.TerapistId == terapistId && dr.AktifMi)
                .OrderByDescending(dr => dr.RaporTarihi)
                .Select(dr => new DoktorRaporuListViewModel
                {
                    Id = dr.Id,
                    RaporNumarasi = dr.RaporNumarasi,
                    DanisanAdi = dr.Danisan!.AdSoyad,
                    TerapistAdi = dr.Terapist!.AdSoyad,
                    RaporTarihi = dr.RaporTarihi,
                    KatilimOrani = dr.KatilimOrani,
                    OlusturmaTarihi = dr.OlusturmaTarihi
                })
                .ToListAsync();

            _logger.LogInformation("✅ Terapist {TerapistId} için {Count} doktor raporu getirildi", terapistId, raporlar.Count);
            return raporlar;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Terapist {TerapistId} doktor raporları getirilirken hata oluştu", terapistId);
            return new List<DoktorRaporuListViewModel>();
        }
    }

    /// <summary>
    /// Rapor durumuna göre doktor raporlarını getirir
    /// </summary>
    public async Task<List<DoktorRaporuListViewModel>> GetByRaporDurumuAsync(RaporDurumu raporDurumu)
    {
        try
        {
            var raporlar = await _context.DoktorRaporlari
                .Include(dr => dr.Danisan)
                .Include(dr => dr.Terapist)
                .Where(dr => dr.RaporDurumu == raporDurumu && dr.AktifMi)
                .OrderByDescending(dr => dr.RaporTarihi)
                .Select(dr => new DoktorRaporuListViewModel
                {
                    Id = dr.Id,
                    RaporNumarasi = dr.RaporNumarasi,
                    DanisanAdi = dr.Danisan!.AdSoyad,
                    TerapistAdi = dr.Terapist!.AdSoyad,
                    RaporTarihi = dr.RaporTarihi,
                    KatilimOrani = dr.KatilimOrani,
                    OlusturmaTarihi = dr.OlusturmaTarihi
                })
                .ToListAsync();

            _logger.LogInformation("✅ {RaporDurumu} durumunda {Count} doktor raporu getirildi", raporDurumu, raporlar.Count);
            return raporlar;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ {RaporDurumu} durumundaki doktor raporları getirilirken hata oluştu", raporDurumu);
            return new List<DoktorRaporuListViewModel>();
        }
    }

    /// <summary>
    /// Rapor durumunu günceller
    /// </summary>
    public async Task<bool> UpdateRaporDurumuAsync(int id, RaporDurumu yeniDurum, int currentUserId)
    {
        try
        {
            var rapor = await _context.DoktorRaporlari
                .FirstOrDefaultAsync(dr => dr.Id == id && dr.AktifMi);

            if (rapor == null)
            {
                _logger.LogWarning("⚠️ Güncellenecek doktor raporu bulunamadı: {Id}", id);
                return false;
            }

            rapor.RaporDurumu = yeniDurum;
            rapor.GuncellenmeTarihi = DateTime.Now;
            rapor.GuncelleyenKullaniciId = currentUserId;

            await _context.SaveChangesAsync();

            _logger.LogInformation("✅ Doktor raporu durumu güncellendi: {Id} -> {YeniDurum}", id, yeniDurum);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Doktor raporu durumu güncellenirken hata oluştu: {Id}", id);
            return false;
        }
    }

    /// <summary>
    /// Danışan bilgilerini otomatik doldurur
    /// </summary>
    public async Task<DoktorRaporuViewModel> FillDanisanBilgileriAsync(int danisanId)
    {
        try
        {
            var danisan = await _context.Danisanlar
                .FirstOrDefaultAsync(d => d.Id == danisanId && d.AktifMi);

            if (danisan == null)
            {
                _logger.LogWarning("⚠️ Danışan bulunamadı: {DanisanId}", danisanId);
                return new DoktorRaporuViewModel();
            }

            var model = new DoktorRaporuViewModel
            {
                DanisanId = danisan.Id,
                DanisanAdi = danisan.AdSoyad,
                DogumTarihi = danisan.DogumTarihi,
                TcKimlikNo = danisan.TcKimlikNo,
                Telefon = danisan.Telefon,
                Eposta = danisan.Email,
                Adres = danisan.Adres,
                RaporTarihi = DateTime.Today,
                
                // 🏥 Tıbbi bilgileri otomatik doldur
                AnaTani = danisan.AnaTani ?? string.Empty,
                TaniDetaylari = danisan.TaniDetaylari ?? string.Empty,
                TaniTarihi = danisan.TaniTarihi,
                EngelTuru = danisan.EngelTuru ?? string.Empty,
                EngelOrani = danisan.EngelOrani,
                KullandigiIlaclar = danisan.KullandigiIlaclar ?? string.Empty,
                IlacDozlari = danisan.IlacDozlari ?? string.Empty,
                
                // 📅 Rehabilitasyon başlangıç tarihi (devamlı danışan olma tarihi)
                RehabilitasyonBaslangicTarihi = danisan.DevamliDanisanOlmaTarihi ?? danisan.OlusturmaTarihi
            };

            _logger.LogInformation("✅ Danışan bilgileri dolduruldu: {DanisanId}", danisanId);
            return model;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Danışan bilgileri doldurulurken hata oluştu: {DanisanId}", danisanId);
            return new DoktorRaporuViewModel();
        }
    }

    /// <summary>
    /// Arama yapar
    /// </summary>
    public async Task<List<DoktorRaporuListViewModel>> SearchAsync(string searchTerm)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return await GetAllAsync();
            }

            var raporlar = await _context.DoktorRaporlari
                .Include(dr => dr.Danisan)
                .Include(dr => dr.Terapist)
                .Where(dr => dr.AktifMi && 
                           (dr.RaporNumarasi.Contains(searchTerm) ||
                            dr.Danisan!.AdSoyad.Contains(searchTerm) ||
                            dr.Terapist!.AdSoyad.Contains(searchTerm)))
                .OrderByDescending(dr => dr.RaporTarihi)
                .Select(dr => new DoktorRaporuListViewModel
                {
                    Id = dr.Id,
                    RaporNumarasi = dr.RaporNumarasi,
                    DanisanAdi = dr.Danisan!.AdSoyad,
                    TerapistAdi = dr.Terapist!.AdSoyad,
                    RaporTarihi = dr.RaporTarihi,
                    KatilimOrani = dr.KatilimOrani,
                    OlusturmaTarihi = dr.OlusturmaTarihi
                })
                .ToListAsync();

            _logger.LogInformation("✅ '{SearchTerm}' araması için {Count} doktor raporu bulundu", searchTerm, raporlar.Count);
            return raporlar;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Doktor raporu araması yapılırken hata oluştu: {SearchTerm}", searchTerm);
            return new List<DoktorRaporuListViewModel>();
        }
    }

    /// <summary>
    /// Sayfalama ile raporları getirir
    /// </summary>
    public async Task<(List<DoktorRaporuListViewModel> Items, int TotalCount, int PageCount)> GetPaginatedAsync(
        int page, int pageSize, string? searchTerm = null, RaporDurumu? raporDurumu = null)
    {
        try
        {
            var query = _context.DoktorRaporlari
                .Include(dr => dr.Danisan)
                .Include(dr => dr.Terapist)
                .Where(dr => dr.AktifMi);

            // Arama filtresi
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(dr => dr.RaporNumarasi.Contains(searchTerm) ||
                                        dr.Danisan!.AdSoyad.Contains(searchTerm) ||
                                        dr.Terapist!.AdSoyad.Contains(searchTerm));
            }

            // Durum filtresi
            if (raporDurumu.HasValue)
            {
                query = query.Where(dr => dr.RaporDurumu == raporDurumu.Value);
            }

            var totalCount = await query.CountAsync();
            var pageCount = (int)Math.Ceiling((double)totalCount / pageSize);

            var items = await query
                .OrderByDescending(dr => dr.RaporTarihi)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(dr => new DoktorRaporuListViewModel
                {
                    Id = dr.Id,
                    RaporNumarasi = dr.RaporNumarasi,
                    DanisanAdi = dr.Danisan!.AdSoyad,
                    TerapistAdi = dr.Terapist!.AdSoyad,
                    RaporTarihi = dr.RaporTarihi,
                    KatilimOrani = dr.KatilimOrani,
                    OlusturmaTarihi = dr.OlusturmaTarihi
                })
                .ToListAsync();

            _logger.LogInformation("✅ Sayfalama ile {Count} doktor raporu getirildi (Sayfa: {Page}/{PageCount})", 
                items.Count, page, pageCount);
            return (items, totalCount, pageCount);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Sayfalama ile doktor raporları getirilirken hata oluştu");
            return (new List<DoktorRaporuListViewModel>(), 0, 0);
        }
    }

    /// <summary>
    /// Rapor PDF'ini oluşturur
    /// </summary>
    public async Task<byte[]> GeneratePdfAsync(int id)
    {
        try
        {
            var rapor = await GetByIdAsync(id);
            if (rapor == null)
            {
                _logger.LogWarning("⚠️ PDF oluşturulacak doktor raporu bulunamadı: {Id}", id);
                return Array.Empty<byte>();
            }

            // ✅ PDF oluşturma implementasyonu
            var pdfBytes = await CreatePdfDocumentAsync(rapor);
            
            _logger.LogInformation("✅ Doktor raporu PDF'i oluşturuldu: {Id}", id);
            return pdfBytes;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Doktor raporu PDF'i oluşturulurken hata oluştu: {Id}", id);
            return Array.Empty<byte>();
        }
    }

    /// <summary>
    /// Rapor onaylar
    /// </summary>
    public async Task<bool> ApproveAsync(int id, int currentUserId)
    {
        try
        {
            var rapor = await _context.DoktorRaporlari
                .FirstOrDefaultAsync(dr => dr.Id == id && dr.AktifMi);

            if (rapor == null)
            {
                _logger.LogWarning("⚠️ Onaylanacak doktor raporu bulunamadı: {Id}", id);
                return false;
            }

            rapor.RaporDurumu = RaporDurumu.Onaylandi;
            rapor.GuncellenmeTarihi = DateTime.Now;
            rapor.GuncelleyenKullaniciId = currentUserId;

            await _context.SaveChangesAsync();

            _logger.LogInformation("✅ Doktor raporu onaylandı: {Id}", id);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Doktor raporu onaylanırken hata oluştu: {Id}", id);
            return false;
        }
    }

    /// <summary>
    /// PDF dokümanı oluşturur - QuestPDF ile
    /// </summary>
    private Task<byte[]> CreatePdfDocumentAsync(DoktorRaporuDetayViewModel rapor)
    {
        try
        {
            QuestPDF.Settings.License = LicenseType.Community;
            
            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(12));

                    // Başlık
                    page.Header()
                        .AlignCenter()
                        .Text("DOKTOR RAPORU")
                        .SemiBold().FontSize(20).FontColor(Colors.Blue.Medium);

                    // İçerik
                    page.Content()
                        .PaddingVertical(1, Unit.Centimetre)
                        .Column(x =>
                        {
                            // Rapor bilgileri
                            x.Item().Text($"Rapor Numarası: {rapor.RaporNumarasi}")
                                .FontSize(14).SemiBold();
                            
                            x.Item().Text($"Rapor Tarihi: {rapor.RaporTarihi:dd.MM.yyyy}")
                                .FontSize(12);
                            
                            x.Item().Text($"Danışan: {rapor.DanisanAdi}")
                                .FontSize(12);
                            
                            x.Item().Text($"Terapist: {rapor.TerapistAdi}")
                                .FontSize(12);
                            
                            x.Item().Text($"Durum: {rapor.RaporDurumu}")
                                .FontSize(12);

                            // Rapor içeriği
                            if (!string.IsNullOrEmpty(rapor.RaporIcerigi))
                            {
                                x.Item().PaddingTop(20).Text("RAPOR İÇERİĞİ")
                                    .FontSize(16).SemiBold().FontColor(Colors.Blue.Medium);
                                
                                x.Item().PaddingTop(5).Text(rapor.RaporIcerigi)
                                    .FontSize(12);
                            }

                            // Öneriler
                            if (!string.IsNullOrEmpty(rapor.Oneriler))
                            {
                                x.Item().PaddingTop(15).Text("ÖNERİLER")
                                    .FontSize(16).SemiBold().FontColor(Colors.Green.Medium);
                                
                                x.Item().PaddingTop(5).Text(rapor.Oneriler)
                                    .FontSize(12);
                            }

                            // Notlar
                            if (!string.IsNullOrEmpty(rapor.Notlar))
                            {
                                x.Item().PaddingTop(15).Text("NOTLAR")
                                    .FontSize(16).SemiBold().FontColor(Colors.Orange.Medium);
                                
                                x.Item().PaddingTop(5).Text(rapor.Notlar)
                                    .FontSize(12);
                            }
                        });

                    // Alt bilgi
                    page.Footer()
                        .AlignCenter()
                        .Text(x =>
                        {
                            x.Span("Rapor Oluşturma Tarihi: ");
                            x.Span(DateTime.Now.ToString("dd.MM.yyyy HH:mm"));
                        });
                });
            });

            return Task.FromResult(document.GeneratePdf());
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ PDF dokümanı oluşturulurken hata oluştu");
            return Task.FromResult(Array.Empty<byte>());
        }
    }

    /// <summary>
    /// Rapor reddeder
    /// </summary>
    public async Task<bool> RejectAsync(int id, string reason, int currentUserId)
    {
        try
        {
            var rapor = await _context.DoktorRaporlari
                .FirstOrDefaultAsync(dr => dr.Id == id && dr.AktifMi);

            if (rapor == null)
            {
                _logger.LogWarning("⚠️ Reddedilecek doktor raporu bulunamadı: {Id}", id);
                return false;
            }

            rapor.RaporDurumu = RaporDurumu.Reddedildi;
            rapor.RedNedeni = reason;
            rapor.GuncellenmeTarihi = DateTime.Now;
            rapor.GuncelleyenKullaniciId = currentUserId;

            await _context.SaveChangesAsync();

            _logger.LogInformation("✅ Doktor raporu reddedildi: {Id} - {Reason}", id, reason);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Doktor raporu reddedilirken hata oluştu: {Id}", id);
            return false;
        }
    }

    /// <summary>
    /// Rapor yayınlar
    /// </summary>
    public async Task<bool> PublishAsync(int id, int currentUserId)
    {
        try
        {
            var rapor = await _context.DoktorRaporlari
                .FirstOrDefaultAsync(dr => dr.Id == id && dr.AktifMi);

            if (rapor == null)
            {
                _logger.LogWarning("⚠️ Yayınlanacak doktor raporu bulunamadı: {Id}", id);
                return false;
            }

            rapor.RaporDurumu = RaporDurumu.Yayinlandi;
            rapor.GuncellenmeTarihi = DateTime.Now;
            rapor.GuncelleyenKullaniciId = currentUserId;

            await _context.SaveChangesAsync();

            _logger.LogInformation("✅ Doktor raporu yayınlandı: {Id}", id);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Doktor raporu yayınlanırken hata oluştu: {Id}", id);
            return false;
        }
    }

    /// <summary>
    /// Danışan için doktor önerilerini getirir
    /// </summary>
    public async Task<List<DoktorOneriViewModel>> GetDoktorOnerileriAsync(int danisanId)
    {
        try
        {
            _logger.LogInformation("🔍 Doktor önerileri getiriliyor: {DanisanId}", danisanId);
            return await _doktorOneriService.GetDoktorOnerileriAsync(danisanId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Doktor önerileri getirilirken hata oluştu: {DanisanId}", danisanId);
            return new List<DoktorOneriViewModel>();
        }
    }

    /// <summary>
    /// Doktor arama yapar
    /// </summary>
    public async Task<List<DoktorOneriViewModel>> SearchDoktorlarAsync(string searchTerm)
    {
        try
        {
            _logger.LogInformation("🔍 Doktor arama yapılıyor: {SearchTerm}", searchTerm);
            return await _doktorOneriService.SearchDoktorlarAsync(searchTerm);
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
            _logger.LogInformation("🔍 Doktor bilgileri getiriliyor: {DoktorId}", doktorId);
            return await _doktorOneriService.GetDoktorBilgileriAsync(doktorId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Doktor bilgileri getirilirken hata oluştu: {DoktorId}", doktorId);
            return null;
        }
    }

}