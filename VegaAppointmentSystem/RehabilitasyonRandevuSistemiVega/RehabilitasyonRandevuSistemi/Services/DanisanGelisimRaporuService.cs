using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using RehabilitasyonRandevuSistemi.Data;
using RehabilitasyonRandevuSistemi.Models;
using RehabilitasyonRandevuSistemi.Models.ViewModels;

namespace RehabilitasyonRandevuSistemi.Services;

/// <summary>
/// 📈 Danışan gelişim raporu için servis implementasyonu
/// </summary>
public class DanisanGelisimRaporuService : IDanisanGelisimRaporuService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<DanisanGelisimRaporuService> _logger;

    public DanisanGelisimRaporuService(ApplicationDbContext context, ILogger<DanisanGelisimRaporuService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<List<DanisanGelisimRaporu>> GetAllAsync()
    {
        try
        {
            return await _context.DanisanGelisimRaporlari
                .Include(dgr => dgr.Danisan)
                .Include(dgr => dgr.OlusturanKullanici)
                .Where(dgr => dgr.AktifMi)
                .OrderByDescending(dgr => dgr.RaporTarihi)
                .AsNoTracking() // 🚀 Performance: Read-only operations için AsNoTracking
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Danışan gelişim raporları listesi alınırken hata oluştu");
            return new List<DanisanGelisimRaporu>();
        }
    }

    public async Task<List<DanisanGelisimRaporu>> GetByDanisanIdAsync(int danisanId)
    {
        try
        {
            return await _context.DanisanGelisimRaporlari
                .Include(dgr => dgr.Danisan)
                .Include(dgr => dgr.OlusturanKullanici)
                .Where(dgr => dgr.AktifMi && dgr.DanisanId == danisanId)
                .OrderByDescending(dgr => dgr.RaporTarihi)
                .AsNoTracking() // 🚀 Performance: Read-only operations için AsNoTracking
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Danışan gelişim raporları alınırken hata oluştu: {DanisanId}", danisanId);
            return new List<DanisanGelisimRaporu>();
        }
    }

    public async Task<List<DanisanGelisimRaporu>> GetByDateRangeAsync(DateTime baslangic, DateTime bitis)
    {
        try
        {
            return await _context.DanisanGelisimRaporlari
                .Include(dgr => dgr.Danisan)
                .Include(dgr => dgr.OlusturanKullanici)
                .Where(dgr => dgr.AktifMi && dgr.RaporTarihi >= baslangic && dgr.RaporTarihi <= bitis)
                .OrderByDescending(dgr => dgr.RaporTarihi)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Tarih aralığındaki gelişim raporları alınırken hata oluştu: {Baslangic} - {Bitis}", baslangic, bitis);
            return new List<DanisanGelisimRaporu>();
        }
    }

    public async Task<DanisanGelisimRaporu?> GetByIdAsync(int id)
    {
        try
        {
            return await _context.DanisanGelisimRaporlari
                .Include(dgr => dgr.Danisan)
                .Include(dgr => dgr.OlusturanKullanici)
                .Include(dgr => dgr.GuncelleyenKullanici)
                .FirstOrDefaultAsync(dgr => dgr.Id == id && dgr.AktifMi);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Gelişim raporu alınırken hata oluştu: {Id}", id);
            return null;
        }
    }

    public async Task<DanisanGelisimRaporu> CreateAsync(DanisanGelisimRaporuViewModel model, int? kullaniciId = null)
    {
        try
        {
            // Kullanıcı ID'si null ise admin kullanıcısını bul
            if (!kullaniciId.HasValue)
            {
                var adminUser = await _context.Kullanicilar
                    .FirstOrDefaultAsync(k => k.KullaniciAdi == "admin");
                kullaniciId = adminUser?.Id ?? 1; // Varsayılan olarak 1 kullan
            }

            var gelisimRaporu = new DanisanGelisimRaporu
            {
                DanisanId = model.DanisanId,
                RaporTarihi = model.RaporTarihi,
                RaporDonemi = model.RaporDonemi,
                GenelGelisimDurumu = model.GenelGelisimDurumu,
                Hedefler = model.Hedefler,
                UlasilanHedefler = model.UlasilanHedefler,
                DevamEdenHedefler = model.DevamEdenHedefler,
                YeniHedefler = model.YeniHedefler,
                Oneriler = model.Oneriler,
                VeliOnerileri = model.VeliOnerileri,
                ToplamSeansSayisi = model.ToplamSeansSayisi,
                KatildigiSeansSayisi = model.KatildigiSeansSayisi,
                DevamsizlikSayisi = model.DevamsizlikSayisi,
                MazeretliDevamsizlik = model.MazeretliDevamsizlik,
                MazeretsizDevamsizlik = model.MazeretsizDevamsizlik,
                DevamOrani = model.DevamOrani,
                // Gelişim puanları kaldırıldı - Test sonuçlarından otomatik gelecek
                GelisimNotlari = model.GelisimNotlari,
                EkDosyalar = model.MevcutDosyalar.Any() 
                    ? System.Text.Json.JsonSerializer.Serialize(model.MevcutDosyalar) 
                    : null,
                OlusturanKullaniciId = kullaniciId,
                AktifMi = true
            };

            _context.DanisanGelisimRaporlari.Add(gelisimRaporu);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Yeni gelişim raporu oluşturuldu: {Id}", gelisimRaporu.Id);
            return gelisimRaporu;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Gelişim raporu oluşturulurken hata oluştu");
            throw;
        }
    }

    public async Task<DanisanGelisimRaporu> UpdateAsync(int id, DanisanGelisimRaporuViewModel model, int? kullaniciId = null)
    {
        try
        {
            var gelisimRaporu = await _context.DanisanGelisimRaporlari
                .FirstOrDefaultAsync(dgr => dgr.Id == id && dgr.AktifMi);

            if (gelisimRaporu == null)
                throw new ArgumentException("Gelişim raporu bulunamadı");

            gelisimRaporu.DanisanId = model.DanisanId;
            gelisimRaporu.RaporTarihi = model.RaporTarihi;
            gelisimRaporu.RaporDonemi = model.RaporDonemi;
            gelisimRaporu.GenelGelisimDurumu = model.GenelGelisimDurumu;
            gelisimRaporu.Hedefler = model.Hedefler;
            gelisimRaporu.UlasilanHedefler = model.UlasilanHedefler;
            gelisimRaporu.DevamEdenHedefler = model.DevamEdenHedefler;
            gelisimRaporu.YeniHedefler = model.YeniHedefler;
            gelisimRaporu.Oneriler = model.Oneriler;
            gelisimRaporu.VeliOnerileri = model.VeliOnerileri;
            gelisimRaporu.ToplamSeansSayisi = model.ToplamSeansSayisi;
            gelisimRaporu.KatildigiSeansSayisi = model.KatildigiSeansSayisi;
            gelisimRaporu.DevamsizlikSayisi = model.DevamsizlikSayisi;
            gelisimRaporu.MazeretliDevamsizlik = model.MazeretliDevamsizlik;
            gelisimRaporu.MazeretsizDevamsizlik = model.MazeretsizDevamsizlik;
            gelisimRaporu.DevamOrani = model.DevamOrani;
            // Gelişim puanları kaldırıldı - Test sonuçlarından otomatik gelecek
            gelisimRaporu.GelisimNotlari = model.GelisimNotlari;
            gelisimRaporu.EkDosyalar = model.MevcutDosyalar.Any() 
                ? System.Text.Json.JsonSerializer.Serialize(model.MevcutDosyalar) 
                : null;
            gelisimRaporu.GuncellemeTarihi = DateTime.Now;
            gelisimRaporu.GuncelleyenKullaniciId = kullaniciId;

            await _context.SaveChangesAsync();

            _logger.LogInformation("Gelişim raporu güncellendi: {Id}", id);
            return gelisimRaporu;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Gelişim raporu güncellenirken hata oluştu: {Id}", id);
            throw;
        }
    }

    public async Task<bool> DeleteAsync(int id, int? kullaniciId = null)
    {
        try
        {
            var gelisimRaporu = await _context.DanisanGelisimRaporlari
                .FirstOrDefaultAsync(dgr => dgr.Id == id && dgr.AktifMi);

            if (gelisimRaporu == null)
                return false;

            gelisimRaporu.AktifMi = false;
            gelisimRaporu.GuncellemeTarihi = DateTime.Now;
            gelisimRaporu.GuncelleyenKullaniciId = kullaniciId;

            await _context.SaveChangesAsync();

            _logger.LogInformation("Gelişim raporu silindi: {Id}", id);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Gelişim raporu silinirken hata oluştu: {Id}", id);
            return false;
        }
    }

    public async Task<List<DanisanGelisimRaporu>> GetRecentRaporlarAsync(int count = 10)
    {
        try
        {
            return await _context.DanisanGelisimRaporlari
                .Include(dgr => dgr.Danisan)
                .Include(dgr => dgr.OlusturanKullanici)
                .Where(dgr => dgr.AktifMi)
                .OrderByDescending(dgr => dgr.RaporTarihi)
                .Take(count)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Son gelişim raporları alınırken hata oluştu");
            return new List<DanisanGelisimRaporu>();
        }
    }

    public async Task<Dictionary<string, object>> GetRaporIstatistikleriAsync()
    {
        try
        {
            var toplamRapor = await _context.DanisanGelisimRaporlari
                .Where(dgr => dgr.AktifMi)
                .CountAsync();

            var buAyRapor = await _context.DanisanGelisimRaporlari
                .Where(dgr => dgr.AktifMi && dgr.RaporTarihi.Month == DateTime.Now.Month && dgr.RaporTarihi.Year == DateTime.Now.Year)
                .CountAsync();

            // Gelişim puanları kaldırıldı - artık hesaplanmıyor

            var ortalamaDevamOrani = await _context.DanisanGelisimRaporlari
                .Where(dgr => dgr.AktifMi)
                .AverageAsync(dgr => (double?)dgr.DevamOrani) ?? 0;

            return new Dictionary<string, object>
            {
                { "ToplamRapor", toplamRapor },
                { "BuAyRapor", buAyRapor },
                { "OrtalamaDevamOrani", Math.Round(ortalamaDevamOrani, 1) }
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Gelişim raporu istatistikleri alınırken hata oluştu");
            return new Dictionary<string, object>();
        }
    }

    public async Task<List<DanisanGelisimRaporu>> SearchAsync(string searchTerm)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return await GetAllAsync();

            return await _context.DanisanGelisimRaporlari
                .Include(dgr => dgr.Danisan)
                .Include(dgr => dgr.OlusturanKullanici)
                .Where(dgr => dgr.AktifMi && (
                    dgr.RaporDonemi.Contains(searchTerm) ||
                    dgr.GenelGelisimDurumu.Contains(searchTerm) ||
                    dgr.Danisan.AdSoyad.Contains(searchTerm)
                ))
                .OrderByDescending(dgr => dgr.RaporTarihi)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Gelişim raporu arama yapılırken hata oluştu: {SearchTerm}", searchTerm);
            return new List<DanisanGelisimRaporu>();
        }
    }

    public async Task<DanisanGelisimRaporu> GenerateRaporAsync(int danisanId, DateTime baslangic, DateTime bitis, int? kullaniciId = null)
    {
        try
        {
            // Danışan bilgilerini al
            var danisan = await _context.Danisanlar
                .FirstOrDefaultAsync(d => d.Id == danisanId);

            if (danisan == null)
                throw new ArgumentException("Danışan bulunamadı");

            // Randevu istatistiklerini hesapla
            var randevular = await _context.Randevular
                .Where(r => r.DanisanId == danisanId && r.Baslangic >= baslangic && r.Baslangic <= bitis)
                .ToListAsync();

            var toplamSeans = randevular.Count;
            var tamamlananSeans = randevular.Count(r => r.RandevuDurumu == Models.Enums.RandevuDurumu.Geldi);
            var devamsizlik = toplamSeans - tamamlananSeans;

            // Devamsızlık detaylarını al
            var devamsizliklar = await _context.DanisanDevamsizliklar
                .Where(dd => dd.DanisanId == danisanId && dd.Tarih >= baslangic && dd.Tarih <= bitis)
                .ToListAsync();

            var mazeretliDevamsizlik = devamsizliklar.Count(dd => dd.MazeretliMi);
            var mazeretsizDevamsizlik = devamsizliklar.Count(dd => !dd.MazeretliMi);

            // Devam oranını hesapla
            var devamOrani = toplamSeans > 0 ? (decimal)tamamlananSeans / toplamSeans * 100 : 0;

            // Rapor dönemini oluştur
            var raporDonemi = $"{baslangic:MMMM yyyy} - {bitis:MMMM yyyy}";

            var gelisimRaporu = new DanisanGelisimRaporu
            {
                DanisanId = danisanId,
                RaporTarihi = DateTime.Today,
                RaporDonemi = raporDonemi,
                GenelGelisimDurumu = "Otomatik oluşturulan rapor - detaylar eklenmelidir",
                ToplamSeansSayisi = toplamSeans,
                KatildigiSeansSayisi = tamamlananSeans,
                DevamsizlikSayisi = devamsizlik,
                MazeretliDevamsizlik = mazeretliDevamsizlik,
                MazeretsizDevamsizlik = mazeretsizDevamsizlik,
                DevamOrani = devamOrani,
                OlusturanKullaniciId = kullaniciId,
                AktifMi = true
            };

            _context.DanisanGelisimRaporlari.Add(gelisimRaporu);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Otomatik gelişim raporu oluşturuldu: {Id} - Danışan: {DanisanId}", gelisimRaporu.Id, danisanId);
            return gelisimRaporu;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Otomatik gelişim raporu oluşturulurken hata oluştu: {DanisanId}", danisanId);
            throw;
        }
    }
}
