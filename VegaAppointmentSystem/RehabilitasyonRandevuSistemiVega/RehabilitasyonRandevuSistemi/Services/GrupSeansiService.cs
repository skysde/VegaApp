using Microsoft.EntityFrameworkCore;
using RehabilitasyonRandevuSistemi.Data;
using RehabilitasyonRandevuSistemi.Models;
using RehabilitasyonRandevuSistemi.Models.Enums;
using RehabilitasyonRandevuSistemi.Models.ViewModels;
using RehabilitasyonRandevuSistemi.Services;

namespace RehabilitasyonRandevuSistemi.Services;

/// <summary>
/// 👥 Grup seansı işlemleri için servis implementasyonu
/// </summary>
public class GrupSeansiService : IGrupSeansiService
{
    private readonly ApplicationDbContext _context;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IRandevuService _randevuService;
    private readonly IBildirimService _bildirimService;
    private readonly IBakiyeService _bakiyeService;
    private readonly ILogger<GrupSeansiService> _logger;

    public GrupSeansiService(
        ApplicationDbContext context,
        IUnitOfWork unitOfWork,
        IRandevuService randevuService,
        IBildirimService bildirimService,
        IBakiyeService bakiyeService,
        ILogger<GrupSeansiService> logger)
    {
        _context = context;
        _unitOfWork = unitOfWork;
        _randevuService = randevuService;
        _bildirimService = bildirimService;
        _bakiyeService = bakiyeService;
        _logger = logger;
    }

    #region 🏗️ Grup Seansı CRUD İşlemleri

    /// <summary>
    /// ➕ Yeni grup seansı oluşturur - Ücret tutarlılığı ile
    /// </summary>
    public async Task<(bool basarili, string mesaj, int? randevuId)> CreateGrupSeansiAsync(GrupSeansiViewModel model, int olusturanKullaniciId)
    {
        try
        {
            // 🔍 Kapsamlı çakışma kontrolü
            var (cakisiyor, cakisanRandevular, cakismaTuru) = await _randevuService.CheckKapsamliCakismaAsync(
                model.DanisanId ?? 0, // Grup seansında ilk danışan ID'si
                model.TerapistId, 
                model.Baslangic, 
                model.Bitis);

            if (cakisiyor)
            {
                var cakisanRandevu = cakisanRandevular.FirstOrDefault();
                var cakismaMesaji = cakismaTuru == "Terapist" 
                    ? $"Terapist bu saatte başka bir randevuya sahip. (Danışan: {cakisanRandevu?.Danisan?.AdSoyad})"
                    : $"Danışan bu saatte başka bir randevuya sahip. (Terapist: {cakisanRandevu?.Terapist?.AdSoyad})";
                return (false, cakismaMesaji, null);
            }

            // 💰 Ücret tutarlılığı kontrolü
            var (ucretTutarli, ucretMesaji) = await ValidateGrupSeansiUcretAsync(model);
            if (!ucretTutarli)
            {
                return (false, ucretMesaji, null);
            }

            // Danışan çakışma kontrolü
            foreach (var katilimci in model.Katilimcilar)
            {
                var (danisanCakisiyor, danisanCakismaMesaj) = await CheckDanisanCakismasiAsync(
                    katilimci.DanisanId, 
                    model.Baslangic, 
                    model.Bitis);

                if (danisanCakisiyor)
                {
                    return (false, danisanCakismaMesaj, null);
                }
            }

            // 💰 Toplam ücreti katılımcı ücretlerinden hesapla
            decimal toplamUcret = model.Katilimcilar?.Sum(k => k.Ucret) ?? 0;

            // Grup seansı randevusu oluştur
            var randevu = new Randevu
            {
                TerapistId = model.TerapistId,
                UzmanlikAlaniKategorisiId = model.UzmanlikAlaniKategorisiId,
                Baslangic = model.Baslangic,
                Bitis = model.Bitis,
                Ucret = toplamUcret, // Katılımcı ücretleri toplamı
                // Ödeme takibi Odeme tablosundan yapılacak
                Not = model.Not,
                GrupSeansiMi = true,
                MaksimumKatilimci = model.MaksimumKatilimci,
                RandevuDurumu = RandevuDurumu.Planlandi,
                AktifMi = true,
                OlusturanKullaniciId = olusturanKullaniciId,
                OlusturmaTarihi = DateTime.Now,
                KayitTarihi = DateTime.Now
            };

            await _unitOfWork.Randevular.AddAsync(randevu);
            await _unitOfWork.SaveChangesAsync();

            // Katılımcıları ekle
            foreach (var katilimciInput in model.Katilimcilar ?? new List<GrupSeansiKatilimciInput>())
            {
                var katilimci = new GrupSeansiKatilimci
                {
                    RandevuId = randevu.Id,
                    DanisanId = katilimciInput.DanisanId,
                    Ucret = katilimciInput.Ucret,
                    // Ödeme takibi Odeme tablosundan yapılacak
                    KatilimDurumu = RandevuDurumu.Planlandi,
                    KatilimTarihi = DateTime.Now,
                    Not = katilimciInput.Not,
                    AktifMi = true,
                    OlusturmaTarihi = DateTime.Now,
                    OlusturanKullaniciId = olusturanKullaniciId
                };

                await _unitOfWork.GrupSeansiKatilimcilar.AddAsync(katilimci);
            }

            await _unitOfWork.SaveChangesAsync();

            // Bildirim gönder
            try
            {
                await _bildirimService.RandevuBildirimiGonderAsync(randevu.Id, RandevuBildirimTipi.Olusturuldu);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Grup seansı bildirimi gönderilemedi. Randevu oluşturuldu ancak bildirim gönderilemedi.");
            }

            _logger.LogInformation("Grup seansı oluşturuldu. ID: {RandevuId}, Katılımcı Sayısı: {KatilimciSayisi}", 
                randevu.Id, model.Katilimcilar?.Count ?? 0);

            return (true, "Grup seansı başarıyla oluşturuldu.", randevu.Id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Grup seansı oluşturulurken hata oluştu");
            return (false, "Grup seansı oluşturulurken bir hata oluştu.", null);
        }
    }

    /// <summary>
    /// ✏️ Grup seansı günceller
    /// </summary>
    public async Task<(bool basarili, string mesaj)> UpdateGrupSeansiAsync(int randevuId, GrupSeansiViewModel model, int guncelleyenKullaniciId)
    {
        try
        {
            var randevu = await _context.Randevular
                .Include(r => r.GrupKatilimcilar)
                .FirstOrDefaultAsync(r => r.Id == randevuId && r.GrupSeansiMi);

            if (randevu == null)
            {
                return (false, "Grup seansı bulunamadı.");
            }

            // Çakışma kontrolü (kendisi hariç)
            var (cakisiyor, cakisanRandevular) = await _randevuService.CheckCakismaAsync(
                model.TerapistId, 
                model.Baslangic, 
                model.Bitis, 
                randevuId);

            if (cakisiyor)
            {
                var cakisanRandevu = cakisanRandevular.FirstOrDefault();
                return (false, $"Seçilen saatte başka bir randevu bulunmaktadır. (Danışan: {cakisanRandevu?.Danisan?.AdSoyad})");
            }

            // Randevu bilgilerini güncelle
            randevu.TerapistId = model.TerapistId;
            randevu.UzmanlikAlaniKategorisiId = model.UzmanlikAlaniKategorisiId;
            randevu.Baslangic = model.Baslangic;
            randevu.Bitis = model.Bitis;
            randevu.Not = model.Not;
            randevu.MaksimumKatilimci = model.MaksimumKatilimci;
            randevu.GuncellenmeTarihi = DateTime.Now;
            randevu.GuncelleyenKullaniciId = guncelleyenKullaniciId;

            await _unitOfWork.Randevular.UpdateAsync(randevu);
            await _unitOfWork.SaveChangesAsync();

            // Bildirim gönder
            try
            {
                await _bildirimService.RandevuBildirimiGonderAsync(randevu.Id, RandevuBildirimTipi.Guncellendi);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Grup seansı güncelleme bildirimi gönderilemedi.");
            }

            _logger.LogInformation("Grup seansı güncellendi. ID: {RandevuId}", randevuId);
            return (true, "Grup seansı başarıyla güncellendi.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Grup seansı güncellenirken hata oluştu");
            return (false, "Grup seansı güncellenirken bir hata oluştu.");
        }
    }


    /// <summary>
    /// 🗑️ Grup seansı siler (soft delete)
    /// </summary>
    public async Task<(bool basarili, string mesaj)> DeleteGrupSeansiAsync(int randevuId, int silenKullaniciId)
    {
        try
        {
            var randevu = await _context.Randevular
                .Include(r => r.GrupKatilimcilar)
                .FirstOrDefaultAsync(r => r.Id == randevuId && r.GrupSeansiMi && r.AktifMi);

            if (randevu == null)
            {
                return (false, "Grup seansı bulunamadı.");
            }

            // Randevuyu soft delete yap
            randevu.AktifMi = false;
            randevu.RandevuDurumu = RandevuDurumu.Iptal;
            randevu.IptalNedeni = "Grup seansı silindi";
            randevu.GuncellenmeTarihi = DateTime.Now;
            randevu.GuncelleyenKullaniciId = silenKullaniciId;

            // Katılımcıları da soft delete yap
            foreach (var katilimci in randevu.GrupKatilimcilar.Where(gk => gk.AktifMi))
            {
                katilimci.AktifMi = false;
                katilimci.GuncellenmeTarihi = DateTime.Now;
                katilimci.GuncelleyenKullaniciId = silenKullaniciId;
            }

            await _unitOfWork.Randevular.UpdateAsync(randevu);
            await _unitOfWork.SaveChangesAsync();

            // 🔥 YENİ: Grup seansı iptal edildiğinde tüm katılımcıların borç kayıtlarını güncelle
            await _bakiyeService.IptalEdilenRandevuBorcGuncelleAsync(randevuId, "Grup seansı silindi");

            // Bildirim gönder
            try
            {
                await _bildirimService.RandevuBildirimiGonderAsync(randevu.Id, RandevuBildirimTipi.IptalEdildi);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Grup seansı silme bildirimi gönderilemedi.");
            }

            _logger.LogInformation("Grup seansı silindi. ID: {RandevuId}", randevuId);
            return (true, "Grup seansı başarıyla silindi.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Grup seansı silinirken hata oluştu");
            return (false, "Grup seansı silinirken bir hata oluştu.");
        }
    }

    #endregion

    #region 👥 Katılımcı Yönetimi

    /// <summary>
    /// ➕ Grup seansına katılımcı ekler
    /// </summary>
    public async Task<(bool basarili, string mesaj)> AddKatilimciAsync(int randevuId, int danisanId, decimal ucret, int ekleyenKullaniciId)
    {
        try
        {
            // Kapasite kontrolü
            var (kapasiteMusait, kapasiteMesaj) = await CheckKapasiteAsync(randevuId);
            if (!kapasiteMusait)
            {
                return (false, kapasiteMesaj);
            }

            // Danışan çakışma kontrolü
            var randevu = await _context.Randevular
                .FirstOrDefaultAsync(r => r.Id == randevuId && r.GrupSeansiMi && r.AktifMi);

            if (randevu == null)
            {
                return (false, "Grup seansı bulunamadı.");
            }

            var (danisanCakisiyor, danisanCakismaMesaj) = await CheckDanisanCakismasiAsync(
                danisanId, 
                randevu.Baslangic, 
                randevu.Bitis, 
                randevuId);

            if (danisanCakisiyor)
            {
                return (false, danisanCakismaMesaj);
            }

            // Katılımcı zaten var mı kontrol et
            var mevcutKatilimci = await _context.GrupSeansiKatilimcilar
                .FirstOrDefaultAsync(gk => gk.RandevuId == randevuId && gk.DanisanId == danisanId && gk.AktifMi);

            if (mevcutKatilimci != null)
            {
                return (false, "Bu danışan zaten grup seansına katılımcı olarak eklenmiş.");
            }

            // Katılımcıyı ekle
            var katilimci = new GrupSeansiKatilimci
            {
                RandevuId = randevuId,
                DanisanId = danisanId,
                Ucret = ucret,
                // Ödeme takibi Odeme tablosundan yapılacak
                KatilimDurumu = RandevuDurumu.Planlandi,
                KatilimTarihi = DateTime.Now,
                AktifMi = true,
                OlusturmaTarihi = DateTime.Now,
                OlusturanKullaniciId = ekleyenKullaniciId
            };

            await _unitOfWork.GrupSeansiKatilimcilar.AddAsync(katilimci);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("Katılımcı eklendi. Randevu ID: {RandevuId}, Danışan ID: {DanisanId}", randevuId, danisanId);
            return (true, "Katılımcı başarıyla eklendi.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Katılımcı eklenirken hata oluştu");
            return (false, "Katılımcı eklenirken bir hata oluştu.");
        }
    }

    /// <summary>
    /// ➖ Grup seansından katılımcı çıkarır
    /// </summary>
    public async Task<(bool basarili, string mesaj)> RemoveKatilimciAsync(int katilimciId, int silenKullaniciId)
    {
        try
        {
            var katilimci = await _context.GrupSeansiKatilimcilar
                .FirstOrDefaultAsync(gk => gk.Id == katilimciId && gk.AktifMi);

            if (katilimci == null)
            {
                return (false, "Katılımcı bulunamadı.");
            }

            // Katılımcıyı soft delete yap
            katilimci.AktifMi = false;
            katilimci.GuncellenmeTarihi = DateTime.Now;
            katilimci.GuncelleyenKullaniciId = silenKullaniciId;

            await _unitOfWork.GrupSeansiKatilimcilar.UpdateAsync(katilimci);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("Katılımcı çıkarıldı. Katılımcı ID: {KatilimciId}", katilimciId);
            return (true, "Katılımcı başarıyla çıkarıldı.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Katılımcı çıkarılırken hata oluştu");
            return (false, "Katılımcı çıkarılırken bir hata oluştu.");
        }
    }

    /// <summary>
    /// 💰 Katılımcı ücretini günceller
    /// </summary>
    public async Task<(bool basarili, string mesaj)> UpdateKatilimciUcretAsync(int katilimciId, decimal yeniUcret, bool odemeAlindi, int guncelleyenKullaniciId)
    {
        try
        {
            var katilimci = await _context.GrupSeansiKatilimcilar
                .FirstOrDefaultAsync(gk => gk.Id == katilimciId && gk.AktifMi);

            if (katilimci == null)
            {
                return (false, "Katılımcı bulunamadı.");
            }

            katilimci.Ucret = yeniUcret;
            // Ödeme takibi Odeme tablosundan yapılacak
            katilimci.GuncellenmeTarihi = DateTime.Now;
            katilimci.GuncelleyenKullaniciId = guncelleyenKullaniciId;

            await _unitOfWork.GrupSeansiKatilimcilar.UpdateAsync(katilimci);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("Katılımcı ücreti güncellendi. Katılımcı ID: {KatilimciId}, Yeni Ücret: {YeniUcret}", katilimciId, yeniUcret);
            return (true, "Katılımcı ücreti başarıyla güncellendi.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Katılımcı ücreti güncellenirken hata oluştu");
            return (false, "Katılımcı ücreti güncellenirken bir hata oluştu.");
        }
    }

    /// <summary>
    /// ✅ Katılımcı katılım durumunu günceller
    /// </summary>
    public async Task<(bool basarili, string mesaj)> UpdateKatilimciKatilimDurumuAsync(int katilimciId, bool katildiMi, string? not, int guncelleyenKullaniciId)
    {
        try
        {
            var katilimci = await _context.GrupSeansiKatilimcilar
                .FirstOrDefaultAsync(gk => gk.Id == katilimciId && gk.AktifMi);

            if (katilimci == null)
            {
                return (false, "Katılımcı bulunamadı.");
            }

            katilimci.KatilimDurumu = katildiMi ? RandevuDurumu.Geldi : RandevuDurumu.Gelmedi;
            katilimci.Not = not;
            katilimci.GuncellenmeTarihi = DateTime.Now;
            katilimci.GuncelleyenKullaniciId = guncelleyenKullaniciId;

            await _unitOfWork.GrupSeansiKatilimcilar.UpdateAsync(katilimci);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("Katılımcı katılım durumu güncellendi. Katılımcı ID: {KatilimciId}, Katıldı: {KatilimDurumu}", katilimciId, katildiMi);
            return (true, "Katılımcı katılım durumu başarıyla güncellendi.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Katılımcı katılım durumu güncellenirken hata oluştu");
            return (false, "Katılımcı katılım durumu güncellenirken bir hata oluştu.");
        }
    }

    /// <summary>
    /// 📋 Grup seansı katılımcılarını getirir
    /// </summary>
    public async Task<List<GrupSeansiKatilimciViewModel>> GetKatilimcilarAsync(int randevuId)
    {
        try
        {
            var katilimcilar = await _context.GrupSeansiKatilimcilar
                .Include(gk => gk.Danisan)
                .Where(gk => gk.RandevuId == randevuId && gk.AktifMi)
                .Select(gk => new GrupSeansiKatilimciViewModel
                {
                    Id = gk.Id,
                    DanisanId = gk.DanisanId,
                    DanisanAdi = gk.Danisan.AdSoyad,
                    Ucret = gk.Ucret,
                    // Ödeme takibi Odeme tablosundan yapılacak
                    KatilimDurumu = gk.KatilimDurumu,
                    KatilimTarihi = gk.KatilimTarihi,
                    Not = gk.Not
                })
                .ToListAsync();

            return katilimcilar;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Katılımcılar alınırken hata oluştu");
            return new List<GrupSeansiKatilimciViewModel>();
        }
    }

    #endregion

    #region 📊 İstatistik ve Bilgi Metodları

    /// <summary>
    /// 💰 Grup seansı toplam ücretini getirir
    /// </summary>
    public async Task<decimal> GetToplamUcretAsync(int randevuId)
    {
        try
        {
            return await _context.GrupSeansiKatilimcilar
                .Where(gk => gk.RandevuId == randevuId && gk.AktifMi)
                .SumAsync(gk => gk.Ucret);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Toplam ücret alınırken hata oluştu");
            return 0;
        }
    }

    /// <summary>
    /// 👥 Grup seansı katılımcı sayısını getirir
    /// </summary>
    public async Task<int> GetKatilimciSayisiAsync(int randevuId)
    {
        try
        {
            return await _context.GrupSeansiKatilimcilar
                .CountAsync(gk => gk.RandevuId == randevuId && gk.AktifMi);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Katılımcı sayısı alınırken hata oluştu");
            return 0;
        }
    }

    /// <summary>
    /// 🔍 Grup seansı kapasitesi dolu mu kontrol eder
    /// </summary>
    public async Task<bool> IsKapasiteDoluAsync(int randevuId)
    {
        try
        {
            var randevu = await _context.Randevular
                .FirstOrDefaultAsync(r => r.Id == randevuId && r.GrupSeansiMi && r.AktifMi);

            if (randevu == null || !randevu.MaksimumKatilimci.HasValue)
                return false;

            var mevcutKatilimci = await GetKatilimciSayisiAsync(randevuId);
            return mevcutKatilimci >= randevu.MaksimumKatilimci.Value;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Kapasite kontrolü yapılırken hata oluştu");
            return false;
        }
    }

    /// <summary>
    /// 📊 Grup seansı özet bilgilerini getirir
    /// </summary>
    public async Task<GrupSeansiOzetViewModel> GetGrupSeansiOzetAsync(int randevuId)
    {
        try
        {
            var randevu = await _context.Randevular
                .Include(r => r.Terapist)
                .Include(r => r.UzmanlikAlaniKategorisi)
                .FirstOrDefaultAsync(r => r.Id == randevuId && r.GrupSeansiMi && r.AktifMi);

            if (randevu == null)
            {
                return new GrupSeansiOzetViewModel();
            }

            var mevcutKatilimci = await GetKatilimciSayisiAsync(randevuId);
            var toplamUcret = await GetToplamUcretAsync(randevuId);
            // Ödeme takibi Odeme tablosundan yapılacak
            var toplamOdenen = 0m;

            var kapasiteDolulukOrani = randevu.MaksimumKatilimci > 0 
                ? (decimal)mevcutKatilimci / randevu.MaksimumKatilimci.Value * 100 
                : 0;

            return new GrupSeansiOzetViewModel
            {
                RandevuId = randevu.Id,
                TerapistAdi = randevu.Terapist?.AdSoyad ?? "Bilinmiyor",
                UzmanlikAlani = randevu.UzmanlikAlaniKategorisi?.Ad ?? "Bilinmiyor",
                Baslangic = randevu.Baslangic,
                Bitis = randevu.Bitis,
                MaksimumKatilimci = randevu.MaksimumKatilimci ?? 0,
                MevcutKatilimci = mevcutKatilimci,
                ToplamUcret = toplamUcret,
                ToplamOdenen = toplamOdenen,
                ToplamBorc = toplamUcret - toplamOdenen,
                KapasiteDolulukOrani = kapasiteDolulukOrani,
                KapasiteDurumu = mevcutKatilimci >= (randevu.MaksimumKatilimci ?? 0) ? "Dolu" : "Müsait",
                OdemeDurumu = toplamOdenen >= toplamUcret ? "Tamamen Ödendi" : "Kısmen Ödendi",
                IsKapasiteDolu = mevcutKatilimci >= (randevu.MaksimumKatilimci ?? 0),
                IsOdemeTamamlandi = toplamOdenen >= toplamUcret
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Grup seansı özeti alınırken hata oluştu");
            return new GrupSeansiOzetViewModel();
        }
    }

    #endregion

    #region 🔍 Business Rules ve Validasyon

    /// <summary>
    /// ⚠️ Katılımcı eklenebilir mi kontrol eder
    /// </summary>
    public async Task<(bool eklenebilir, string mesaj)> CanAddKatilimciAsync(int randevuId, int danisanId)
    {
        try
        {
            // Kapasite kontrolü
            var (kapasiteMusait, kapasiteMesaj) = await CheckKapasiteAsync(randevuId);
            if (!kapasiteMusait)
            {
                return (false, kapasiteMesaj);
            }

            // Danışan zaten katılımcı mı kontrol et
            var mevcutKatilimci = await _context.GrupSeansiKatilimcilar
                .FirstOrDefaultAsync(gk => gk.RandevuId == randevuId && gk.DanisanId == danisanId && gk.AktifMi);

            if (mevcutKatilimci != null)
            {
                return (false, "Bu danışan zaten grup seansına katılımcı olarak eklenmiş.");
            }

            return (true, "Katılımcı eklenebilir.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Katılımcı eklenebilirlik kontrolü yapılırken hata oluştu");
            return (false, "Kontrol yapılırken bir hata oluştu.");
        }
    }

    /// <summary>
    /// ⚠️ Danışan çakışma kontrolü yapar
    /// </summary>
    public async Task<(bool cakisiyor, string mesaj)> CheckDanisanCakismasiAsync(int danisanId, DateTime baslangic, DateTime bitis, int? haricTutulacakRandevuId = null)
    {
        try
        {
            var query = _context.Randevular
                .Include(r => r.GrupKatilimcilar)
                .Where(r => r.AktifMi && r.GrupSeansiMi);

            if (haricTutulacakRandevuId.HasValue)
            {
                query = query.Where(r => r.Id != haricTutulacakRandevuId.Value);
            }

            var cakisanRandevular = await query
                .Where(r => r.GrupKatilimcilar.Any(gk => gk.DanisanId == danisanId && gk.AktifMi))
                .Where(r => (r.Baslangic < bitis && r.Bitis > baslangic))
                .ToListAsync();

            if (cakisanRandevular.Any())
            {
                var cakisanRandevu = cakisanRandevular.First();
                return (true, $"Bu danışan {cakisanRandevu.Baslangic:dd.MM.yyyy HH:mm} - {cakisanRandevu.Bitis:dd.MM.yyyy HH:mm} saatleri arasında başka bir grup seansına katılımcı olarak eklenmiş.");
            }

            return (false, "Çakışma yok.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Danışan çakışma kontrolü yapılırken hata oluştu");
            return (true, "Kontrol yapılırken bir hata oluştu.");
        }
    }

    /// <summary>
    /// ⚠️ Kapasite kontrolü yapar
    /// </summary>
    public async Task<(bool kapasiteMusait, string mesaj)> CheckKapasiteAsync(int randevuId)
    {
        try
        {
            var randevu = await _context.Randevular
                .FirstOrDefaultAsync(r => r.Id == randevuId && r.GrupSeansiMi && r.AktifMi);

            if (randevu == null)
            {
                return (false, "Grup seansı bulunamadı.");
            }

            if (!randevu.MaksimumKatilimci.HasValue)
            {
                return (true, "Kapasite sınırı yok.");
            }

            var mevcutKatilimci = await GetKatilimciSayisiAsync(randevuId);

            if (mevcutKatilimci >= randevu.MaksimumKatilimci.Value)
            {
                return (false, $"Grup seansı kapasitesi dolu. Maksimum katılımcı sayısı: {randevu.MaksimumKatilimci.Value}");
            }

            return (true, "Kapasite müsait.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Kapasite kontrolü yapılırken hata oluştu");
            return (false, "Kontrol yapılırken bir hata oluştu.");
        }
    }

    /// <summary>
    /// 💰 Grup seansı ücret tutarlılığını kontrol eder
    /// </summary>
    private Task<(bool tutarli, string mesaj)> ValidateGrupSeansiUcretAsync(GrupSeansiViewModel model)
    {
        try
        {
            // Grup seansının toplam ücreti
            var grupToplamUcret = model.Ucret ?? 0m;

            // Katılımcı ücretleri toplamı
            var katilimciUcretToplami = model.Katilimcilar?.Sum(k => k.Ucret) ?? 0m;

            // Tutarlılık kontrolü (1 kuruş tolerans)
            var fark = Math.Abs(grupToplamUcret - katilimciUcretToplami);
            if (fark > 0.01m)
            {
                return Task.FromResult((false, $"Ücret tutarsızlığı! Grup toplam ücreti: {grupToplamUcret:C}, Katılımcı ücretleri toplamı: {katilimciUcretToplami:C}, Fark: {fark:C}"));
            }

            // Negatif ücret kontrolü
            if (grupToplamUcret < 0 || katilimciUcretToplami < 0)
            {
                return Task.FromResult((false, "Ücret tutarları negatif olamaz."));
            }

            return Task.FromResult((true, "Ücret tutarlılığı doğrulandı."));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Grup seansı ücret tutarlılığı kontrol edilirken hata oluştu");
            return Task.FromResult((false, "Ücret kontrolü yapılırken bir hata oluştu."));
        }
    }

    /// <summary>
    /// 🔍 Mevcut grup seansı ücret tutarlılığını kontrol eder
    /// </summary>
    public async Task<(bool tutarli, string mesaj, decimal grupUcret, decimal katilimciUcretToplami)> ValidateMevcutGrupSeansiUcretAsync(int randevuId)
    {
        try
        {
            var randevu = await _context.Randevular
                .Include(r => r.GrupKatilimcilar)
                .FirstOrDefaultAsync(r => r.Id == randevuId && r.GrupSeansiMi && r.AktifMi);

            if (randevu == null)
            {
                return (false, "Grup seansı bulunamadı.", 0, 0);
            }

            var grupUcret = randevu.Ucret ?? 0;
            var katilimciUcretToplami = randevu.GrupKatilimcilar.Sum(gk => gk.Ucret);

            var fark = Math.Abs(grupUcret - katilimciUcretToplami);
            var tutarli = fark <= 0.01m;

            var mesaj = tutarli 
                ? "Ücret tutarlılığı doğrulandı." 
                : $"Ücret tutarsızlığı! Grup: {grupUcret:C}, Katılımcılar: {katilimciUcretToplami:C}, Fark: {fark:C}";

            return (tutarli, mesaj, grupUcret, katilimciUcretToplami);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Mevcut grup seansı ücret tutarlılığı kontrol edilirken hata oluştu");
            return (false, "Ücret kontrolü yapılırken bir hata oluştu.", 0, 0);
        }
    }

    #endregion
}
