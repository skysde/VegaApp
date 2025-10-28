using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using RehabilitasyonRandevuSistemi.Data;
using RehabilitasyonRandevuSistemi.Models;
using RehabilitasyonRandevuSistemi.Models.ViewModels;

namespace RehabilitasyonRandevuSistemi.Services;

/// <summary>
/// 💰 Ödeme işlemleri servisi
/// </summary>
public class OdemeService : BaseService<Odeme, OdemeViewModel>, IOdemeService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IBildirimService _bildirimService;

    public OdemeService(IUnitOfWork unitOfWork, ApplicationDbContext context, ILogger<OdemeService> logger, ICacheService cacheService, IBildirimService bildirimService)
        : base(context, logger, cacheService)
    {
        _unitOfWork = unitOfWork;
        _bildirimService = bildirimService;
    }

    public new async Task<List<Odeme>> GetAllAsync()
    {
        return await _unitOfWork.Odemeler.FindAsync(o => o.AktifMi);
    }

    public new async Task<Odeme?> GetByIdAsync(int id)
    {
        var odeme = await _unitOfWork.Odemeler.GetByIdAsync(id);
        return odeme?.AktifMi == true ? odeme : null;
    }

    public new async Task<bool> AddAsync(Odeme odeme)
    {
        try
        {
            await _unitOfWork.Odemeler.AddAsync(odeme);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ödeme oluşturulurken hata oluştu");
            return false;
        }
    }

    public new async Task<bool> UpdateAsync(Odeme odeme)
    {
        try
        {
            await _unitOfWork.Odemeler.UpdateAsync(odeme);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ödeme güncellenirken hata oluştu");
            return false;
        }
    }

    public new async Task<bool> DeleteAsync(int id)
    {
        try
        {
            var odeme = await _unitOfWork.Odemeler.GetByIdAsync(id);
            if (odeme == null) return false;

            odeme.AktifMi = false;
            await _unitOfWork.Odemeler.UpdateAsync(odeme);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ödeme silinirken hata oluştu");
            return false;
        }
    }

    public async Task<List<Odeme>> GetByDanisanIdAsync(int danisanId)
    {
        return await _unitOfWork.Odemeler.FindAsync(o => o.DanisanId == danisanId && o.AktifMi);
    }

    public async Task<List<Odeme>> GetByDateRangeAsync(DateTime baslangic, DateTime bitis)
    {
        return await _unitOfWork.Odemeler.FindAsync(o => 
            o.Tarih >= baslangic && 
            o.Tarih <= bitis && 
            o.AktifMi);
    }

    public async Task<decimal> GetToplamOdemeAsync(int danisanId)
    {
        var odemeler = await _unitOfWork.Odemeler.FindAsync(o => o.DanisanId == danisanId && o.AktifMi);
        return odemeler.Sum(o => o.Tutar);
    }

    public async Task<bool> OdemeAlindiAsync(int odemeId)
    {
        try
        {
            var odeme = await _unitOfWork.Odemeler.GetByIdAsync(odemeId);
            if (odeme == null) return false;

            odeme.OdemeAlindi = true;
            odeme.GuncellenmeTarihi = DateTime.Now;
            await _unitOfWork.Odemeler.UpdateAsync(odeme);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ödeme durumu güncellenirken hata oluştu");
            return false;
        }
    }

    // ViewModel metodları (geriye uyumluluk için)
    public async Task<List<OdemeViewModel>> GetAllViewModelsAsync()
    {
        var odemeler = await _unitOfWork.Odemeler.FindAsync(o => o.AktifMi);
        return odemeler.Select(o => new OdemeViewModel
        {
            Id = o.Id,
            DanisanId = o.DanisanId,
            RandevuId = o.RandevuId,
            Tutar = o.Tutar,
            Tarih = o.Tarih,
            Aciklama = o.Aciklama ?? "",
            AktifMi = o.AktifMi,
            OdemeAlindi = o.OdemeAlindi,
            DanisanAdSoyad = o.Danisan?.AdSoyad ?? "",
            OlusturanKullaniciAdi = "Sistem"
        }).ToList();
    }

    public async Task<OdemeViewModel?> GetViewModelByIdAsync(int id)
    {
        var odeme = await _unitOfWork.Odemeler.GetByIdAsync(id);
        if (odeme == null || !odeme.AktifMi) return null;

        return new OdemeViewModel
        {
            Id = odeme.Id,
            DanisanId = odeme.DanisanId,
            RandevuId = odeme.RandevuId,
            Tutar = odeme.Tutar,
            Tarih = odeme.Tarih,
            Aciklama = odeme.Aciklama ?? "",
            AktifMi = odeme.AktifMi,
            OdemeAlindi = odeme.OdemeAlindi,
            DanisanAdSoyad = odeme.Danisan?.AdSoyad ?? "",
            OlusturanKullaniciAdi = "Sistem"
        };
    }

    public async Task<bool> AddViewModelAsync(OdemeViewModel model, int userId)
    {
        try
        {
            // 🔒 Transaction başlat - bakiye senkronizasyonu için
            using var transaction = await _unitOfWork.BeginTransactionAsync();
            
            try
            {
                var odeme = new Odeme
                {
                    DanisanId = model.DanisanId,
                    RandevuId = model.RandevuId,
                    Tutar = model.Tutar,
                    Tarih = model.Tarih,
                    Aciklama = model.Aciklama,
                    OlusturmaTarihi = DateTime.Now,
                    GuncellenmeTarihi = DateTime.Now,
                    AktifMi = true,
                    OlusturanKullaniciId = userId
                };

                await _unitOfWork.Odemeler.AddAsync(odeme);
                await _unitOfWork.SaveChangesAsync();

                // 💰 Danışan bakiyesini güncelle
                await UpdateDanisanBakiyeAsync(model.DanisanId, model.Tutar, "ekleme");

                await _unitOfWork.CommitTransactionAsync();

                // Bildirim gönder
                try
                {
                    await _bildirimService.OdemeBildirimiGonderAsync(odeme.Id, OdemeBildirimTipi.Alindi);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Ödeme bildirimi gönderilemedi. Ödeme oluşturuldu ancak bildirim gönderilemedi.");
                }

                _logger.LogInformation("Ödeme eklendi ve bakiye güncellendi. Danışan ID: {DanisanId}, Tutar: {Tutar}", 
                    model.DanisanId, model.Tutar);
                return true;
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync();
                throw;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ödeme oluşturulurken hata oluştu");
            return false;
        }
    }

    public async Task<bool> UpdateViewModelAsync(int id, OdemeViewModel model, int userId)
    {
        try
        {
            // 🔒 Transaction başlat - bakiye senkronizasyonu için
            using var transaction = await _unitOfWork.BeginTransactionAsync();
            
            try
            {
                var odemeler = await _unitOfWork.Odemeler.FindAsync(o => o.Id == id && o.AktifMi);
                var odeme = odemeler.FirstOrDefault();
                
                if (odeme == null)
                {
                    return false;
                }

                // 💰 Eski tutarı bakiye'den çıkar
                await UpdateDanisanBakiyeAsync(odeme.DanisanId, -odeme.Tutar, "güncelleme_eski");

                odeme.DanisanId = model.DanisanId;
                odeme.RandevuId = model.RandevuId;
                odeme.Tutar = model.Tutar;
                odeme.Tarih = model.Tarih;
                odeme.Aciklama = model.Aciklama;
                odeme.GuncellenmeTarihi = DateTime.Now;
                odeme.GuncelleyenKullaniciId = userId;

                await _unitOfWork.Odemeler.UpdateAsync(odeme);
                await _unitOfWork.SaveChangesAsync();

                // 💰 Yeni tutarı bakiye'ye ekle
                await UpdateDanisanBakiyeAsync(model.DanisanId, model.Tutar, "güncelleme_yeni");

                await _unitOfWork.CommitTransactionAsync();

                _logger.LogInformation("Ödeme güncellendi ve bakiye senkronize edildi. Danışan ID: {DanisanId}, Eski Tutar: {EskiTutar}, Yeni Tutar: {YeniTutar}", 
                    model.DanisanId, odeme.Tutar, model.Tutar);
                return true;
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync();
                throw;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ödeme güncellenirken hata oluştu");
            return false;
        }
    }

    public async Task<bool> DeleteViewModelAsync(int id, int userId)
    {
        try
        {
            // 🔒 Transaction başlat - bakiye senkronizasyonu için
            using var transaction = await _unitOfWork.BeginTransactionAsync();
            
            try
            {
                var odemeler = await _unitOfWork.Odemeler.FindAsync(o => o.Id == id && o.AktifMi);
                var odeme = odemeler.FirstOrDefault();
                
                if (odeme == null)
                {
                    return false;
                }

                // 💰 Ödeme tutarını bakiye'den çıkar
                await UpdateDanisanBakiyeAsync(odeme.DanisanId, -odeme.Tutar, "silme");

                odeme.AktifMi = false;
                odeme.GuncellenmeTarihi = DateTime.Now;

                await _unitOfWork.Odemeler.UpdateAsync(odeme);
                await _unitOfWork.SaveChangesAsync();

                await _unitOfWork.CommitTransactionAsync();

                _logger.LogInformation("Ödeme silindi ve bakiye güncellendi. Danışan ID: {DanisanId}, Tutar: {Tutar}", 
                    odeme.DanisanId, odeme.Tutar);
                return true;
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync();
                throw;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ödeme silinirken hata oluştu");
            return false;
        }
    }

    /// <summary>
    /// 💰 Danışan bakiyesini günceller - Transaction-safe
    /// </summary>
    private async Task UpdateDanisanBakiyeAsync(int danisanId, decimal tutar, string islemTuru)
    {
        try
        {
            var danisan = await _unitOfWork.Danisanlar.GetByIdAsync(danisanId);
            if (danisan == null)
            {
                _logger.LogWarning("Danışan bulunamadı. ID: {DanisanId}", danisanId);
                return;
            }

            var eskiBakiye = danisan.Bakiye;
            danisan.Bakiye += tutar;
            danisan.GuncellenmeTarihi = DateTime.Now;

            await _unitOfWork.Danisanlar.UpdateAsync(danisan);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("Danışan bakiyesi güncellendi. ID: {DanisanId}, İşlem: {IslemTuru}, Eski: {EskiBakiye}, Yeni: {YeniBakiye}, Değişim: {Tutar}", 
                danisanId, islemTuru, eskiBakiye, danisan.Bakiye, tutar);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Danışan bakiyesi güncellenirken hata oluştu. Danışan ID: {DanisanId}, Tutar: {Tutar}", 
                danisanId, tutar);
            throw;
        }
    }

    /// <summary>
    /// 🔍 Danışan bakiyesini doğrular - Tutarlılık kontrolü
    /// </summary>
    public async Task<(bool tutarli, decimal hesaplananBakiye, decimal mevcutBakiye)> ValidateDanisanBakiyeAsync(int danisanId)
    {
        try
        {
            // Mevcut bakiye
            var danisan = await _unitOfWork.Danisanlar.GetByIdAsync(danisanId);
            if (danisan == null)
            {
                return (false, 0, 0);
            }

            // Hesaplanan bakiye (ödeme kayıtlarından)
            var odemeler = await _unitOfWork.Odemeler.FindAsync(o => o.DanisanId == danisanId && o.AktifMi);
            var hesaplananBakiye = odemeler.Sum(o => o.Tutar);

            var tutarli = Math.Abs(danisan.Bakiye - hesaplananBakiye) < 0.01m; // 1 kuruş tolerans

            if (!tutarli)
            {
                _logger.LogWarning("Danışan bakiyesi tutarsız! ID: {DanisanId}, Mevcut: {MevcutBakiye}, Hesaplanan: {HesaplananBakiye}", 
                    danisanId, danisan.Bakiye, hesaplananBakiye);
            }

            return (tutarli, hesaplananBakiye, danisan.Bakiye);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Danışan bakiyesi doğrulanırken hata oluştu. Danışan ID: {DanisanId}", danisanId);
            return (false, 0, 0);
        }
    }

} 