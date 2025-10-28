using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using RehabilitasyonRandevuSistemi.Data;
using RehabilitasyonRandevuSistemi.Models;
using RehabilitasyonRandevuSistemi.Models.ViewModels;

namespace RehabilitasyonRandevuSistemi.Services;

/// <summary>
/// 👨‍👩‍👧‍👦 Aile toplantıları için servis implementasyonu
/// </summary>
public class AileToplantisiService : IAileToplantisiService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<AileToplantisiService> _logger;

    public AileToplantisiService(ApplicationDbContext context, ILogger<AileToplantisiService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<List<AileToplantisi>> GetAllAsync()
    {
        try
        {
            return await _context.AileToplantilari
                .Include(at => at.Danisan)
                .Include(at => at.OlusturanKullanici)
                .Where(at => at.AktifMi)
                .OrderByDescending(at => at.ToplantiTarihi)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Aile toplantıları listesi alınırken hata oluştu");
            return new List<AileToplantisi>();
        }
    }

    public async Task<List<AileToplantisi>> GetByDanisanIdAsync(int danisanId)
    {
        try
        {
            return await _context.AileToplantilari
                .Include(at => at.Danisan)
                .Include(at => at.OlusturanKullanici)
                .Where(at => at.AktifMi && at.DanisanId == danisanId)
                .OrderByDescending(at => at.ToplantiTarihi)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Danışan aile toplantıları alınırken hata oluştu: {DanisanId}", danisanId);
            return new List<AileToplantisi>();
        }
    }

    public async Task<List<AileToplantisi>> GetByDateRangeAsync(DateTime baslangic, DateTime bitis)
    {
        try
        {
            return await _context.AileToplantilari
                .Include(at => at.Danisan)
                .Include(at => at.OlusturanKullanici)
                .Where(at => at.AktifMi && at.ToplantiTarihi >= baslangic && at.ToplantiTarihi <= bitis)
                .OrderByDescending(at => at.ToplantiTarihi)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Tarih aralığındaki aile toplantıları alınırken hata oluştu: {Baslangic} - {Bitis}", baslangic, bitis);
            return new List<AileToplantisi>();
        }
    }

    public async Task<AileToplantisi?> GetByIdAsync(int id)
    {
        try
        {
            return await _context.AileToplantilari
                .Include(at => at.Danisan)
                .Include(at => at.OlusturanKullanici)
                .Include(at => at.GuncelleyenKullanici)
                .FirstOrDefaultAsync(at => at.Id == id && at.AktifMi);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Aile toplantısı alınırken hata oluştu: {Id}", id);
            return null;
        }
    }

    public async Task<AileToplantisi> CreateAsync(AileToplantisiViewModel model, int? kullaniciId = null)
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

            var aileToplantisi = new AileToplantisi
            {
                DanisanId = model.DanisanId,
                ToplantiTarihi = model.ToplantiTarihi,
                ToplantiKonusu = model.ToplantiKonusu,
                Katilimcilar = model.Katilimcilar,
                KonusulanKonular = model.KonusulanKonular,
                AlinanKararlar = model.AlinanKararlar,
                SonrakiAdimlar = model.SonrakiAdimlar,
                Notlar = model.Notlar,
                ToplantiSuresi = model.ToplantiSuresi,
                ToplantiYeri = model.ToplantiYeri,
                OlusturanKullaniciId = kullaniciId,
                AktifMi = true
            };

            _context.AileToplantilari.Add(aileToplantisi);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Yeni aile toplantısı oluşturuldu: {Id}", aileToplantisi.Id);
            return aileToplantisi;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Aile toplantısı oluşturulurken hata oluştu");
            throw;
        }
    }

    public async Task<AileToplantisi> UpdateAsync(int id, AileToplantisiViewModel model, int? kullaniciId = null)
    {
        try
        {
            var aileToplantisi = await _context.AileToplantilari
                .FirstOrDefaultAsync(at => at.Id == id && at.AktifMi);

            if (aileToplantisi == null)
                throw new ArgumentException("Aile toplantısı bulunamadı");

            aileToplantisi.DanisanId = model.DanisanId;
            aileToplantisi.ToplantiTarihi = model.ToplantiTarihi;
            aileToplantisi.ToplantiKonusu = model.ToplantiKonusu;
            aileToplantisi.Katilimcilar = model.Katilimcilar;
            aileToplantisi.KonusulanKonular = model.KonusulanKonular;
            aileToplantisi.AlinanKararlar = model.AlinanKararlar;
            aileToplantisi.SonrakiAdimlar = model.SonrakiAdimlar;
            aileToplantisi.Notlar = model.Notlar;
            aileToplantisi.ToplantiSuresi = model.ToplantiSuresi;
            aileToplantisi.ToplantiYeri = model.ToplantiYeri;
            aileToplantisi.GuncellemeTarihi = DateTime.Now;
            aileToplantisi.GuncelleyenKullaniciId = kullaniciId;

            await _context.SaveChangesAsync();

            _logger.LogInformation("Aile toplantısı güncellendi: {Id}", id);
            return aileToplantisi;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Aile toplantısı güncellenirken hata oluştu: {Id}", id);
            throw;
        }
    }

    public async Task<bool> DeleteAsync(int id, int? kullaniciId = null)
    {
        try
        {
            var aileToplantisi = await _context.AileToplantilari
                .FirstOrDefaultAsync(at => at.Id == id && at.AktifMi);

            if (aileToplantisi == null)
                return false;

            aileToplantisi.AktifMi = false;
            aileToplantisi.GuncellemeTarihi = DateTime.Now;
            aileToplantisi.GuncelleyenKullaniciId = kullaniciId;

            await _context.SaveChangesAsync();

            _logger.LogInformation("Aile toplantısı silindi: {Id}", id);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Aile toplantısı silinirken hata oluştu: {Id}", id);
            return false;
        }
    }

    public async Task<List<AileToplantisi>> GetRecentToplantilarAsync(int count = 10)
    {
        try
        {
            return await _context.AileToplantilari
                .Include(at => at.Danisan)
                .Include(at => at.OlusturanKullanici)
                .Where(at => at.AktifMi)
                .OrderByDescending(at => at.ToplantiTarihi)
                .Take(count)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Son aile toplantıları alınırken hata oluştu");
            return new List<AileToplantisi>();
        }
    }

    public async Task<Dictionary<string, int>> GetToplantiIstatistikleriAsync()
    {
        try
        {
            var toplamToplanti = await _context.AileToplantilari
                .Where(at => at.AktifMi)
                .CountAsync();

            var buAyToplanti = await _context.AileToplantilari
                .Where(at => at.AktifMi && at.ToplantiTarihi.Month == DateTime.Now.Month && at.ToplantiTarihi.Year == DateTime.Now.Year)
                .CountAsync();

            var buHaftaToplanti = await _context.AileToplantilari
                .Where(at => at.AktifMi && at.ToplantiTarihi >= DateTime.Now.AddDays(-7))
                .CountAsync();

            return new Dictionary<string, int>
            {
                { "ToplamToplanti", toplamToplanti },
                { "BuAyToplanti", buAyToplanti },
                { "BuHaftaToplanti", buHaftaToplanti }
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Aile toplantısı istatistikleri alınırken hata oluştu");
            return new Dictionary<string, int>();
        }
    }

    public async Task<List<AileToplantisi>> SearchAsync(string searchTerm)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return await GetAllAsync();

            return await _context.AileToplantilari
                .Include(at => at.Danisan)
                .Include(at => at.OlusturanKullanici)
                .Where(at => at.AktifMi && (
                    at.ToplantiKonusu.Contains(searchTerm) ||
                    at.Katilimcilar.Contains(searchTerm) ||
                    at.KonusulanKonular.Contains(searchTerm) ||
                    at.Danisan.AdSoyad.Contains(searchTerm)
                ))
                .OrderByDescending(at => at.ToplantiTarihi)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Aile toplantısı arama yapılırken hata oluştu: {SearchTerm}", searchTerm);
            return new List<AileToplantisi>();
        }
    }

    #region 👥 Katılımcı Yönetimi

    /// <summary>
    /// ➕ Aile toplantısına katılımcı ekler
    /// </summary>
    public async Task<(bool basarili, string mesaj)> AddKatilimciAsync(int toplantiId, int danisanId, string katilimciTuru, int ekleyenKullaniciId)
    {
        try
        {
            // Toplantı var mı kontrol et
            var toplanti = await _context.AileToplantilari
                .FirstOrDefaultAsync(at => at.Id == toplantiId && at.AktifMi);

            if (toplanti == null)
            {
                return (false, "Aile toplantısı bulunamadı.");
            }

            // Danışan var mı kontrol et
            var danisan = await _context.Danisanlar
                .FirstOrDefaultAsync(d => d.Id == danisanId && d.AktifMi);

            if (danisan == null)
            {
                return (false, "Danışan bulunamadı.");
            }

            // Katılımcı zaten var mı kontrol et
            var mevcutKatilimci = await _context.AileToplantisiKatilimcilar
                .FirstOrDefaultAsync(ak => ak.AileToplantisiId == toplantiId && ak.DanisanId == danisanId && ak.AktifMi);

            if (mevcutKatilimci != null)
            {
                return (false, "Bu danışan zaten toplantıya katılımcı olarak eklenmiş.");
            }

            // Katılımcıyı ekle
            var katilimci = new AileToplantisiKatilimci
            {
                AileToplantisiId = toplantiId,
                DanisanId = danisanId,
                KatilimciTuru = katilimciTuru,
                KatildiMi = false,
                OlusturmaTarihi = DateTime.Now,
                OlusturanKullaniciId = ekleyenKullaniciId,
                AktifMi = true
            };

            _context.AileToplantisiKatilimcilar.Add(katilimci);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Aile toplantısı katılımcısı eklendi. Toplantı ID: {ToplantiId}, Danışan ID: {DanisanId}", toplantiId, danisanId);
            return (true, "Katılımcı başarıyla eklendi.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Aile toplantısı katılımcısı eklenirken hata oluştu");
            return (false, "Katılımcı eklenirken bir hata oluştu.");
        }
    }

    /// <summary>
    /// ➖ Aile toplantısından katılımcı çıkarır
    /// </summary>
    public async Task<(bool basarili, string mesaj)> RemoveKatilimciAsync(int katilimciId, int silenKullaniciId)
    {
        try
        {
            var katilimci = await _context.AileToplantisiKatilimcilar
                .FirstOrDefaultAsync(ak => ak.Id == katilimciId && ak.AktifMi);

            if (katilimci == null)
            {
                return (false, "Katılımcı bulunamadı.");
            }

            // Katılımcıyı soft delete yap
            katilimci.AktifMi = false;
            katilimci.GuncellenmeTarihi = DateTime.Now;
            katilimci.GuncelleyenKullaniciId = silenKullaniciId;

            await _context.SaveChangesAsync();

            _logger.LogInformation("Aile toplantısı katılımcısı çıkarıldı. Katılımcı ID: {KatilimciId}", katilimciId);
            return (true, "Katılımcı başarıyla çıkarıldı.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Aile toplantısı katılımcısı çıkarılırken hata oluştu");
            return (false, "Katılımcı çıkarılırken bir hata oluştu.");
        }
    }

    /// <summary>
    /// 📋 Aile toplantısı katılımcılarını getirir
    /// </summary>
    public async Task<List<AileToplantisiKatilimciViewModel>> GetKatilimcilarAsync(int toplantiId)
    {
        try
        {
            var katilimcilar = await _context.AileToplantisiKatilimcilar
                .Include(ak => ak.Danisan)
                .Include(ak => ak.OlusturanKullanici)
                .Where(ak => ak.AileToplantisiId == toplantiId && ak.AktifMi)
                .Select(ak => new AileToplantisiKatilimciViewModel
                {
                    Id = ak.Id,
                    AileToplantisiId = ak.AileToplantisiId,
                    DanisanId = ak.DanisanId,
                    DanisanAdi = ak.Danisan.AdSoyad,
                    KatilimciTuru = ak.KatilimciTuru,
                    KatildiMi = ak.KatildiMi,
                    KatilimTarihi = ak.KatilimTarihi,
                    Not = ak.Not,
                    Telefon = ak.Danisan.Telefon,
                    Email = ak.Danisan.Email,
                    OlusturmaTarihi = ak.OlusturmaTarihi,
                    OlusturanKullaniciId = ak.OlusturanKullaniciId,
                    OlusturanKullaniciAdi = ak.OlusturanKullanici.AdSoyad
                })
                .ToListAsync();

            return katilimcilar;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Aile toplantısı katılımcıları alınırken hata oluştu");
            return new List<AileToplantisiKatilimciViewModel>();
        }
    }

    /// <summary>
    /// ✅ Katılımcı katılım durumunu günceller
    /// </summary>
    public async Task<(bool basarili, string mesaj)> UpdateKatilimciDurumuAsync(int katilimciId, bool katildiMi, string? not, int guncelleyenKullaniciId)
    {
        try
        {
            var katilimci = await _context.AileToplantisiKatilimcilar
                .FirstOrDefaultAsync(ak => ak.Id == katilimciId && ak.AktifMi);

            if (katilimci == null)
            {
                return (false, "Katılımcı bulunamadı.");
            }

            katilimci.KatildiMi = katildiMi;
            katilimci.Not = not;
            katilimci.KatilimTarihi = katildiMi ? DateTime.Now : null;
            katilimci.GuncellenmeTarihi = DateTime.Now;
            katilimci.GuncelleyenKullaniciId = guncelleyenKullaniciId;

            await _context.SaveChangesAsync();

            _logger.LogInformation("Aile toplantısı katılımcı durumu güncellendi. Katılımcı ID: {KatilimciId}, Katıldı: {KatildiMi}", katilimciId, katildiMi);
            return (true, "Katılımcı durumu başarıyla güncellendi.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Aile toplantısı katılımcı durumu güncellenirken hata oluştu");
            return (false, "Katılımcı durumu güncellenirken bir hata oluştu.");
        }
    }

    /// <summary>
    /// 📧 Katılımcılara bildirim gönderir
    /// </summary>
    public async Task<(bool basarili, string mesaj)> SendKatilimciBildirimiAsync(int toplantiId, string mesaj, int gondericiKullaniciId)
    {
        try
        {
            var toplanti = await _context.AileToplantilari
                .Include(at => at.Katilimcilar)
                .FirstOrDefaultAsync(at => at.Id == toplantiId && at.AktifMi);

            if (toplanti == null)
            {
                return (false, "Aile toplantısı bulunamadı.");
            }

            // Burada gerçek bildirim sistemi entegrasyonu yapılabilir
            // Şimdilik sadece log'a yazıyoruz
            _logger.LogInformation("Aile toplantısı katılımcılarına bildirim gönderildi. Toplantı ID: {ToplantiId}, Mesaj: {Mesaj}", toplantiId, mesaj);

            return (true, "Bildirim başarıyla gönderildi.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Aile toplantısı katılımcılarına bildirim gönderilirken hata oluştu");
            return (false, "Bildirim gönderilirken bir hata oluştu.");
        }
    }

    #endregion

    #region 📊 Devamsızlık ve Finansal Analiz

    /// <summary>
    /// 📊 Danışan devamsızlık istatistiklerini getirir
    /// </summary>
    public async Task<Dictionary<string, object>> GetDanisanDevamsizlikIstatistikleriAsync(int danisanId)
    {
        try
        {
            var son6Ay = DateTime.Now.AddMonths(-6);
            
            // Toplam devamsızlık sayısı
            var toplamDevamsizlik = await _context.DanisanDevamsizliklar
                .Where(d => d.DanisanId == danisanId && d.Tarih >= son6Ay)
                .CountAsync();
            
            // Mazeretli/Mazeretsiz dağılım
            var mazeretli = await _context.DanisanDevamsizliklar
                .Where(d => d.DanisanId == danisanId && d.Tarih >= son6Ay && d.MazeretliMi)
                .CountAsync();
            
            var mazeretsiz = toplamDevamsizlik - mazeretli;
            
                // Devamsızlık türleri dağılımı
                var devamsizlikTurleri = await _context.DanisanDevamsizliklar
                    .Where(d => d.DanisanId == danisanId && d.Tarih >= son6Ay)
                    .GroupBy(d => d.DevamsizlikTuru)
                    .Select(g => new { 
                        Tur = g.Key.ToString(), 
                        Sayi = g.Count() 
                    })
                    .ToListAsync();
            
            // Aylık trend
            var aylikTrend = new List<object>();
            for (int i = 5; i >= 0; i--)
            {
                var ay = DateTime.Now.AddMonths(-i);
                var ayDevamsizlik = await _context.DanisanDevamsizliklar
                    .Where(d => d.DanisanId == danisanId && 
                               d.Tarih.Month == ay.Month && 
                               d.Tarih.Year == ay.Year)
                    .CountAsync();
                
                aylikTrend.Add(new { 
                    Ay = ay.ToString("MMM yyyy"), 
                    Sayi = ayDevamsizlik 
                });
            }
            
            return new Dictionary<string, object>
            {
                { "ToplamDevamsizlik", toplamDevamsizlik },
                { "Mazeretli", mazeretli },
                { "Mazeretsiz", mazeretsiz },
                { "DevamsizlikTurleri", devamsizlikTurleri },
                { "AylikTrend", aylikTrend }
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Danışan devamsızlık istatistikleri alınırken hata oluştu");
            return new Dictionary<string, object>();
        }
    }

    /// <summary>
    /// 💰 Danışan finansal özetini getirir
    /// </summary>
    public async Task<Dictionary<string, object>> GetDanisanFinansalOzetiAsync(int danisanId)
    {
        try
        {
            // Bakiye bilgileri - Basit hesaplama (cache olmadan)
            var toplamOdeme = await _context.Odemeler
                .Where(o => o.DanisanId == danisanId && o.AktifMi && o.OdemeAlindi)
                .SumAsync(o => o.Tutar);
            
            var toplamBorc = await _context.Randevular
                .Where(r => r.DanisanId == danisanId && r.AktifMi && !r.OdemeAlindi)
                .SumAsync(r => r.Ucret ?? 0);
            
            var bakiye = toplamOdeme - toplamBorc;
            
            // Son 6 ay randevu ücretleri
            var son6Ay = DateTime.Now.AddMonths(-6);
            var randevuUcretleri = await _context.Randevular
                .Where(r => r.DanisanId == danisanId && r.Baslangic >= son6Ay && r.AktifMi)
                .Select(r => new { r.Baslangic, r.Ucret, r.OdemeAlindi })
                .OrderBy(r => r.Baslangic)
                .ToListAsync();
            
            // Aylık trend hesaplama
            var aylikTrend = new List<object>();
            for (int i = 5; i >= 0; i--)
            {
                var ay = DateTime.Now.AddMonths(-i);
                var ayUcretleri = randevuUcretleri
                    .Where(r => r.Baslangic.Month == ay.Month && r.Baslangic.Year == ay.Year)
                    .Sum(r => r.Ucret ?? 0);
                
                aylikTrend.Add(new { 
                    Ay = ay.ToString("MMM yyyy"), 
                    Ucret = ayUcretleri 
                });
            }
            
            // Ödeme oranları
            var toplamRandevu = randevuUcretleri.Count;
            var odenenRandevu = randevuUcretleri.Count(r => r.OdemeAlindi);
            var odenenOran = toplamRandevu > 0 ? (odenenRandevu * 100.0 / toplamRandevu) : 0;
            var bekleyenOran = 100 - odenenOran;
            
            // Son ödeme tarihi
            var sonOdeme = await _context.Odemeler
                .Where(o => o.DanisanId == danisanId && o.OdemeAlindi && o.AktifMi)
                .OrderByDescending(o => o.Tarih)
                .FirstOrDefaultAsync();
            
            return new Dictionary<string, object>
            {
                { "bakiye", bakiye },
                { "toplamBorc", toplamBorc },
                { "toplamOdeme", toplamOdeme },
                { "aylikTrend", aylikTrend },
                { "odenenOran", odenenOran },
                { "bekleyenOran", bekleyenOran },
                { "sonOdemeTarihi", sonOdeme?.Tarih.ToString("dd.MM.yyyy") ?? "" }
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Danışan finansal özeti alınırken hata oluştu");
            return new Dictionary<string, object>();
        }
    }

    /// <summary>
    /// 💳 Danışan son ödemelerini getirir
    /// </summary>
    public async Task<List<Odeme>> GetDanisanSonOdemeleriAsync(int danisanId, int adet = 10)
    {
        try
        {
            return await _context.Odemeler
                .Where(o => o.DanisanId == danisanId && o.OdemeAlindi && o.AktifMi)
                .OrderByDescending(o => o.Tarih)
                .Take(adet)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Danışan son ödemeleri alınırken hata oluştu");
            return new List<Odeme>();
        }
    }

    #endregion
}
