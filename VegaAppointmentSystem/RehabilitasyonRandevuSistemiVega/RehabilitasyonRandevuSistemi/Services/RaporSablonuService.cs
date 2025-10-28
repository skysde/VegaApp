using Microsoft.EntityFrameworkCore;
using RehabilitasyonRandevuSistemi.Data;
using RehabilitasyonRandevuSistemi.Models;
using RehabilitasyonRandevuSistemi.Models.ViewModels;
using System.Text.Json;

namespace RehabilitasyonRandevuSistemi.Services;

/// <summary>
/// 📋 Rapor şablonu işlemleri için servis implementasyonu
/// </summary>
public class RaporSablonuService : IRaporSablonuService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<RaporSablonuService> _logger;

    public RaporSablonuService(ApplicationDbContext context, ILogger<RaporSablonuService> logger)
    {
        _context = context;
        _logger = logger;
    }

    #region 📋 CRUD İşlemleri

    /// <summary>
    /// Tüm rapor şablonlarını getirir
    /// </summary>
    public async Task<List<RaporSablonuViewModel>> GetAllAsync()
    {
        try
        {
            var sablonlar = await _context.RaporSablonlari
                .Include(rs => rs.OlusturanKullanici)
                .Include(rs => rs.GuncelleyenKullanici)
                .Where(rs => rs.AktifMi)
                .OrderBy(rs => rs.RaporTipi)
                .ThenBy(rs => rs.Ad)
                .Select(rs => new RaporSablonuViewModel
                {
                    Id = rs.Id,
                    Ad = rs.Ad,
                    Aciklama = rs.Aciklama,
                    SablonIcerik = rs.SablonIcerik,
                    RaporTipi = rs.RaporTipi,
                    VarsayilanMi = rs.VarsayilanMi,
                    AktifMi = rs.AktifMi,
                    OlusturmaTarihi = rs.OlusturmaTarihi,
                    OlusturanKullaniciAdi = rs.OlusturanKullanici.AdSoyad,
                    GuncellenmeTarihi = rs.GuncellenmeTarihi,
                    GuncelleyenKullaniciAdi = rs.GuncelleyenKullanici != null ? rs.GuncelleyenKullanici.AdSoyad : null
                })
                .ToListAsync();

            return sablonlar;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Rapor şablonları getirilirken hata oluştu");
            return new List<RaporSablonuViewModel>();
        }
    }

    /// <summary>
    /// Belirli bir rapor şablonunu getirir
    /// </summary>
    public async Task<RaporSablonuViewModel?> GetByIdAsync(int id)
    {
        try
        {
            var sablon = await _context.RaporSablonlari
                .Include(rs => rs.OlusturanKullanici)
                .Include(rs => rs.GuncelleyenKullanici)
                .FirstOrDefaultAsync(rs => rs.Id == id && rs.AktifMi);

            if (sablon == null)
                return null;

            return new RaporSablonuViewModel
            {
                Id = sablon.Id,
                Ad = sablon.Ad,
                Aciklama = sablon.Aciklama,
                SablonIcerik = sablon.SablonIcerik,
                RaporTipi = sablon.RaporTipi,
                VarsayilanMi = sablon.VarsayilanMi,
                AktifMi = sablon.AktifMi,
                OlusturmaTarihi = sablon.OlusturmaTarihi,
                OlusturanKullaniciAdi = sablon.OlusturanKullanici.AdSoyad,
                GuncellenmeTarihi = sablon.GuncellenmeTarihi,
                GuncelleyenKullaniciAdi = sablon.GuncelleyenKullanici?.AdSoyad
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Rapor şablonu getirilirken hata oluştu. ID: {Id}", id);
            return null;
        }
    }

    /// <summary>
    /// Rapor tipine göre şablonları getirir
    /// </summary>
    public async Task<List<RaporSablonuViewModel>> GetByRaporTipiAsync(string raporTipi)
    {
        try
        {
            var sablonlar = await _context.RaporSablonlari
                .Include(rs => rs.OlusturanKullanici)
                .Where(rs => rs.AktifMi && rs.RaporTipi == raporTipi)
                .OrderBy(rs => rs.VarsayilanMi ? 0 : 1)
                .ThenBy(rs => rs.Ad)
                .Select(rs => new RaporSablonuViewModel
                {
                    Id = rs.Id,
                    Ad = rs.Ad,
                    Aciklama = rs.Aciklama,
                    SablonIcerik = rs.SablonIcerik,
                    RaporTipi = rs.RaporTipi,
                    VarsayilanMi = rs.VarsayilanMi,
                    AktifMi = rs.AktifMi,
                    OlusturmaTarihi = rs.OlusturmaTarihi,
                    OlusturanKullaniciAdi = rs.OlusturanKullanici.AdSoyad
                })
                .ToListAsync();

            return sablonlar;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Rapor tipine göre şablonlar getirilirken hata oluştu. RaporTipi: {RaporTipi}", raporTipi);
            return new List<RaporSablonuViewModel>();
        }
    }

    /// <summary>
    /// Varsayılan şablonu getirir
    /// </summary>
    public async Task<RaporSablonuViewModel?> GetVarsayilanSablonAsync(string raporTipi)
    {
        try
        {
            var sablon = await _context.RaporSablonlari
                .Include(rs => rs.OlusturanKullanici)
                .FirstOrDefaultAsync(rs => rs.AktifMi && rs.RaporTipi == raporTipi && rs.VarsayilanMi);

            if (sablon == null)
                return null;

            return new RaporSablonuViewModel
            {
                Id = sablon.Id,
                Ad = sablon.Ad,
                Aciklama = sablon.Aciklama,
                SablonIcerik = sablon.SablonIcerik,
                RaporTipi = sablon.RaporTipi,
                VarsayilanMi = sablon.VarsayilanMi,
                AktifMi = sablon.AktifMi,
                OlusturmaTarihi = sablon.OlusturmaTarihi,
                OlusturanKullaniciAdi = sablon.OlusturanKullanici.AdSoyad
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Varsayılan şablon getirilirken hata oluştu. RaporTipi: {RaporTipi}", raporTipi);
            return null;
        }
    }

    /// <summary>
    /// Yeni rapor şablonu oluşturur
    /// </summary>
    public async Task<(bool basarili, string mesaj, int? sablonId)> CreateAsync(RaporSablonuViewModel model, int olusturanKullaniciId)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            // Şablon içeriği doğrulama
            var (gecerli, validasyonMesaj) = await ValidateSablonIcerikAsync(model.SablonIcerik);
            if (!gecerli)
            {
                return (false, validasyonMesaj, null);
            }

            // Eğer varsayılan yapılacaksa, diğer şablonları varsayılan olmaktan çıkar
            if (model.VarsayilanMi)
            {
                await _context.RaporSablonlari
                    .Where(rs => rs.RaporTipi == model.RaporTipi && rs.VarsayilanMi)
                    .ExecuteUpdateAsync(rs => rs.SetProperty(r => r.VarsayilanMi, false));
            }

            var sablon = new RaporSablonu
            {
                Ad = model.Ad,
                Aciklama = model.Aciklama,
                SablonIcerik = model.SablonIcerik,
                RaporTipi = model.RaporTipi,
                VarsayilanMi = model.VarsayilanMi,
                AktifMi = true,
                OlusturmaTarihi = DateTime.Now,
                OlusturanKullaniciId = olusturanKullaniciId
            };

            _context.RaporSablonlari.Add(sablon);
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            _logger.LogInformation("Rapor şablonu oluşturuldu. ID: {Id}, Ad: {Ad}", sablon.Id, sablon.Ad);
            return (true, "Rapor şablonu başarıyla oluşturuldu.", sablon.Id);
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            _logger.LogError(ex, "Rapor şablonu oluşturulurken hata oluştu");
            return (false, "Rapor şablonu oluşturulurken bir hata oluştu.", null);
        }
    }

    /// <summary>
    /// Rapor şablonunu günceller
    /// </summary>
    public async Task<(bool basarili, string mesaj)> UpdateAsync(int id, RaporSablonuViewModel model, int guncelleyenKullaniciId)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var sablon = await _context.RaporSablonlari.FindAsync(id);
            if (sablon == null)
            {
                return (false, "Rapor şablonu bulunamadı.");
            }

            // Şablon içeriği doğrulama
            var (gecerli, validasyonMesaj) = await ValidateSablonIcerikAsync(model.SablonIcerik);
            if (!gecerli)
            {
                return (false, validasyonMesaj);
            }

            // Eğer varsayılan yapılacaksa, diğer şablonları varsayılan olmaktan çıkar
            if (model.VarsayilanMi && !sablon.VarsayilanMi)
            {
                await _context.RaporSablonlari
                    .Where(rs => rs.RaporTipi == model.RaporTipi && rs.VarsayilanMi)
                    .ExecuteUpdateAsync(rs => rs.SetProperty(r => r.VarsayilanMi, false));
            }

            sablon.Ad = model.Ad;
            sablon.Aciklama = model.Aciklama;
            sablon.SablonIcerik = model.SablonIcerik;
            sablon.RaporTipi = model.RaporTipi;
            sablon.VarsayilanMi = model.VarsayilanMi;
            sablon.GuncellenmeTarihi = DateTime.Now;
            sablon.GuncelleyenKullaniciId = guncelleyenKullaniciId;

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            _logger.LogInformation("Rapor şablonu güncellendi. ID: {Id}", id);
            return (true, "Rapor şablonu başarıyla güncellendi.");
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            _logger.LogError(ex, "Rapor şablonu güncellenirken hata oluştu. ID: {Id}", id);
            return (false, "Rapor şablonu güncellenirken bir hata oluştu.");
        }
    }

    /// <summary>
    /// Rapor şablonunu siler (soft delete)
    /// </summary>
    public async Task<(bool basarili, string mesaj)> DeleteAsync(int id, int silenKullaniciId)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var sablon = await _context.RaporSablonlari.FindAsync(id);
            if (sablon == null)
            {
                return (false, "Rapor şablonu bulunamadı.");
            }

            // Varsayılan şablon silinemez
            if (sablon.VarsayilanMi)
            {
                return (false, "Varsayılan şablon silinemez. Önce başka bir şablonu varsayılan yapın.");
            }

            sablon.AktifMi = false;
            sablon.GuncellenmeTarihi = DateTime.Now;
            sablon.GuncelleyenKullaniciId = silenKullaniciId;

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            _logger.LogInformation("Rapor şablonu silindi. ID: {Id}", id);
            return (true, "Rapor şablonu başarıyla silindi.");
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            _logger.LogError(ex, "Rapor şablonu silinirken hata oluştu. ID: {Id}", id);
            return (false, "Rapor şablonu silinirken bir hata oluştu.");
        }
    }

    #endregion

    #region 🔧 Şablon İşlemleri

    /// <summary>
    /// Şablonu varsayılan yapar
    /// </summary>
    public async Task<(bool basarili, string mesaj)> SetVarsayilanAsync(int id, int guncelleyenKullaniciId)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var sablon = await _context.RaporSablonlari.FindAsync(id);
            if (sablon == null)
            {
                return (false, "Rapor şablonu bulunamadı.");
            }

            // Aynı rapor tipindeki diğer şablonları varsayılan olmaktan çıkar
            await _context.RaporSablonlari
                .Where(rs => rs.RaporTipi == sablon.RaporTipi && rs.VarsayilanMi)
                .ExecuteUpdateAsync(rs => rs.SetProperty(r => r.VarsayilanMi, false));

            // Bu şablonu varsayılan yap
            sablon.VarsayilanMi = true;
            sablon.GuncellenmeTarihi = DateTime.Now;
            sablon.GuncelleyenKullaniciId = guncelleyenKullaniciId;

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            _logger.LogInformation("Rapor şablonu varsayılan yapıldı. ID: {Id}", id);
            return (true, "Rapor şablonu varsayılan yapıldı.");
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            _logger.LogError(ex, "Rapor şablonu varsayılan yapılırken hata oluştu. ID: {Id}", id);
            return (false, "Rapor şablonu varsayılan yapılırken bir hata oluştu.");
        }
    }

    /// <summary>
    /// Şablon içeriğini doğrular
    /// </summary>
    public Task<(bool gecerli, string mesaj)> ValidateSablonIcerikAsync(string sablonIcerik)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(sablonIcerik))
            {
                return Task.FromResult((false, "Şablon içeriği boş olamaz."));
            }

            // JSON formatında olup olmadığını kontrol et
            try
            {
                JsonDocument.Parse(sablonIcerik);
            }
            catch (JsonException)
            {
                return Task.FromResult((false, "Şablon içeriği geçerli JSON formatında olmalıdır."));
            }

            return Task.FromResult((true, "Şablon içeriği geçerli."));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Şablon içeriği doğrulanırken hata oluştu");
            return Task.FromResult((false, "Şablon içeriği doğrulanırken bir hata oluştu."));
        }
    }

    /// <summary>
    /// Şablonu kopyalar
    /// </summary>
    public async Task<(bool basarili, string mesaj, int? yeniSablonId)> CopySablonAsync(int id, string yeniAd, int kopyalayanKullaniciId)
    {
        try
        {
            var orijinalSablon = await _context.RaporSablonlari
                .FirstOrDefaultAsync(rs => rs.Id == id && rs.AktifMi);

            if (orijinalSablon == null)
            {
                return (false, "Kaynak şablon bulunamadı.", null);
            }

            var yeniSablon = new RaporSablonu
            {
                Ad = yeniAd,
                Aciklama = orijinalSablon.Aciklama + " (Kopya)",
                SablonIcerik = orijinalSablon.SablonIcerik,
                RaporTipi = orijinalSablon.RaporTipi,
                VarsayilanMi = false, // Kopya varsayılan olamaz
                AktifMi = true,
                OlusturmaTarihi = DateTime.Now,
                OlusturanKullaniciId = kopyalayanKullaniciId
            };

            _context.RaporSablonlari.Add(yeniSablon);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Rapor şablonu kopyalandı. Orijinal ID: {OrijinalId}, Yeni ID: {YeniId}", id, yeniSablon.Id);
            return (true, "Şablon başarıyla kopyalandı.", yeniSablon.Id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Rapor şablonu kopyalanırken hata oluştu. ID: {Id}", id);
            return (false, "Şablon kopyalanırken bir hata oluştu.", null);
        }
    }


    /// <summary>
    /// Şablonu içe aktarır
    /// </summary>
    public Task<(bool basarili, string mesaj, int? sablonId)> ImportSablonAsync(string sablonJson, int iceriAktaranKullaniciId)
    {
        try
        {
            var importData = JsonSerializer.Deserialize<dynamic>(sablonJson);
            if (importData == null)
            {
                return Task.FromResult((false, "Geçersiz şablon dosyası.", (int?)null));
            }

            // Burada daha detaylı import logic'i implement edilebilir
            // Şimdilik basit bir implementasyon

            return Task.FromResult((false, "Şablon içe aktarma henüz implement edilmedi.", (int?)null));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Rapor şablonu içe aktarılırken hata oluştu");
            return Task.FromResult((false, "Şablon içe aktarılırken bir hata oluştu.", (int?)null));
        }
    }

    #endregion
}
