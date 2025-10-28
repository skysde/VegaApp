using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using RehabilitasyonRandevuSistemi.Data;
using RehabilitasyonRandevuSistemi.Models;
using RehabilitasyonRandevuSistemi.Models.ViewModels;

namespace RehabilitasyonRandevuSistemi.Services;

/// <summary>
/// 💰 Danışan bakiye hesaplama servisi implementasyonu
/// </summary>
public class BakiyeService : IBakiyeService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<BakiyeService> _logger;
    private readonly ICacheService _cacheService;

    public BakiyeService(ApplicationDbContext context, ILogger<BakiyeService> logger, ICacheService cacheService)
    {
        _context = context;
        _logger = logger;
        _cacheService = cacheService;
    }

    /// <summary>
    /// Danışanın güncel bakiye durumunu hesaplar - OPTİMİZE EDİLDİ: Cache'li hesaplama
    /// </summary>
    public async Task<CariOzetViewModel> GetDanisanBakiyeAsync(int danisanId)
    {
        try
        {
            // Cache kontrolü
            var cacheKey = $"danisan_bakiye_{danisanId}";
            var cachedResult = await _cacheService.GetAsync<CariOzetViewModel>(cacheKey);
            if (cachedResult != null)
            {
                _logger.LogDebug("Bakiye cache'den alındı: {DanisanId}", danisanId);
                return cachedResult;
            }

            var danisan = await _context.Danisanlar
                .FirstOrDefaultAsync(d => d.Id == danisanId);

            if (danisan == null)
                return new CariOzetViewModel();

            // Toplam ödeme (tahsil edilen) - Sadece Odemeler tablosundan
            var toplamOdeme = await _context.Odemeler
                .Where(o => o.DanisanId == danisanId && o.AktifMi && o.OdemeAlindi)
                .SumAsync(o => o.Tutar);

            // Toplam borç (ödeme alınmamış ödemeler) - Sadece Odemeler tablosundan
            var toplamBorc = await _context.Odemeler
                .Where(o => o.DanisanId == danisanId && o.AktifMi && !o.OdemeAlindi)
                .SumAsync(o => o.Tutar);

            var result = new CariOzetViewModel
            {
                DanisanId = danisan.Id,
                AdSoyad = danisan.AdSoyad,
                ToplamOdeme = toplamOdeme,
                ToplamBorc = toplamBorc,
                AktifMi = danisan.AktifMi
            };

            // Cache'e kaydet (5 dakika)
            await _cacheService.SetAsync(cacheKey, result, TimeSpan.FromMinutes(5));
            _logger.LogDebug("Bakiye cache'e kaydedildi: {DanisanId}", danisanId);

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Danışan bakiye hesaplanırken hata: {DanisanId}", danisanId);
            return new CariOzetViewModel();
        }
    }

    /// <summary>
    /// Danışanın detaylı cari hareketlerini getirir
    /// </summary>
    public async Task<CariDetayViewModel> GetDanisanCariDetayAsync(int danisanId, DateTime? baslangic = null, DateTime? bitis = null)
    {
        try
        {
            var danisan = await _context.Danisanlar
                .FirstOrDefaultAsync(d => d.Id == danisanId);

            if (danisan == null)
                return new CariDetayViewModel();

            // Randevular
            var randevuQuery = _context.Randevular
                .Where(r => r.DanisanId == danisanId && r.AktifMi);

            if (baslangic.HasValue)
                randevuQuery = randevuQuery.Where(r => r.Baslangic >= baslangic.Value);

            if (bitis.HasValue)
                randevuQuery = randevuQuery.Where(r => r.Baslangic <= bitis.Value);

            var randevular = await randevuQuery
                .OrderByDescending(r => r.Baslangic)
                .ToListAsync();

            // Ödemeler
            var odemeQuery = _context.Odemeler
                .Where(o => o.DanisanId == danisanId && o.AktifMi && o.OdemeAlindi);

            if (baslangic.HasValue)
                odemeQuery = odemeQuery.Where(o => o.Tarih >= baslangic.Value);

            if (bitis.HasValue)
                odemeQuery = odemeQuery.Where(o => o.Tarih <= bitis.Value);

            var odemeler = await odemeQuery
                .OrderByDescending(o => o.Tarih)
                .ToListAsync();

            // Bakiye hesaplama - OPTİMİZE EDİLDİ: Sadece Odemeler tablosundan hesaplama
            var toplamOdeme = odemeler.Where(o => o.OdemeAlindi).Sum(o => o.Tutar);
            var toplamBorc = odemeler.Where(o => !o.OdemeAlindi).Sum(o => o.Tutar);

            return new CariDetayViewModel
            {
                DanisanId = danisan.Id,
                AdSoyad = danisan.AdSoyad,
                ToplamOdeme = toplamOdeme,
                ToplamBorc = toplamBorc,
                BaslangicTarihi = baslangic,
                BitisTarihi = bitis,
                Randevular = randevular,
                Odemeler = odemeler
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Danışan cari detay alınırken hata: {DanisanId}", danisanId);
            return new CariDetayViewModel();
        }
    }

    /// <summary>
    /// Tüm danışanların bakiye özetini getirir
    /// </summary>
    public async Task<List<CariOzetViewModel>> GetAllDanisanBakiyeAsync()
    {
        try
        {
            var danisanlar = await _context.Danisanlar
                .Where(d => d.AktifMi)
                .OrderBy(d => d.AdSoyad)
                .ToListAsync();

            var sonuclar = new List<CariOzetViewModel>();

            foreach (var danisan in danisanlar)
            {
                var bakiye = await GetDanisanBakiyeAsync(danisan.Id);
                sonuclar.Add(bakiye);
            }

            return sonuclar;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Tüm danışan bakiye hesaplanırken hata");
            return new List<CariOzetViewModel>();
        }
    }

    /// <summary>
    /// Randevu oluşturulduğunda borç kaydı oluşturur - Senior Developer Optimized
    /// </summary>
    public async Task<bool> CreateBorcFromRandevuAsync(int randevuId)
    {
        try
        {
            var randevu = await _context.Randevular
                .Include(r => r.Danisan)
                // SeansTipi kaldırıldı - artık Terapist.UzmanlikAlani kullanılıyor
                .FirstOrDefaultAsync(r => r.Id == randevuId);

            if (randevu == null || !randevu.Ucret.HasValue || randevu.Ucret.Value <= 0)
                return false;

            // İptal edilen randevular için borç oluşturmayız
            if (randevu.RandevuDurumu == Models.Enums.RandevuDurumu.Iptal)
                return true;

            // Grup seansı kontrolü
            if (randevu.GrupSeansiMi)
            {
                return await CreateGrupSeansiBorcAsync(randevu);
            }
            else
            {
                return await CreateBireyselSeansBorcAsync(randevu);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Randevu borç kaydı oluşturulurken hata: {RandevuId}", randevuId);
            return false;
        }
    }

    /// <summary>
    /// Bireysel seans için borç kaydı oluşturur
    /// </summary>
    private async Task<bool> CreateBireyselSeansBorcAsync(Randevu randevu)
    {
        // Eğer randevuya bağlı ödeme kaydı yoksa oluştur
        var mevcutOdeme = await _context.Odemeler
            .FirstOrDefaultAsync(o => o.RandevuId == randevu.Id);

        if (mevcutOdeme == null)
        {
            var borcKaydi = new Odeme
            {
                DanisanId = randevu.DanisanId ?? 0,
                RandevuId = randevu.Id,
                Tutar = randevu.Ucret ?? 0,
                Tarih = randevu.Baslangic.Date,
                Aciklama = $"Bireysel seans ücreti - {randevu.UzmanlikAlaniKategorisi?.Ad ?? ""}",
                AktifMi = true,
                OdemeAlindi = false, // Borç kaydı
                OlusturmaTarihi = DateTime.Now
            };

            _context.Odemeler.Add(borcKaydi);
            await _context.SaveChangesAsync();
        }

        return true;
    }

    /// <summary>
    /// Grup seansı için her katılımcıya ayrı borç kaydı oluşturur
    /// </summary>
    private async Task<bool> CreateGrupSeansiBorcAsync(Randevu randevu)
    {
        try
        {
            // Grup seansı katılımcılarını al
            var katilimcilar = await _context.GrupSeansiKatilimcilar
                .Where(k => k.RandevuId == randevu.Id && k.AktifMi)
                .ToListAsync();

            if (!katilimcilar.Any())
            {
                _logger.LogWarning("Grup seansı için katılımcı bulunamadı: {RandevuId}", randevu.Id);
                return false;
            }

            // Her katılımcı için ayrı borç kaydı oluştur
            foreach (var katilimci in katilimcilar)
            {
                // Eğer bu katılımcı için ödeme kaydı yoksa oluştur
                var mevcutOdeme = await _context.Odemeler
                    .FirstOrDefaultAsync(o => o.RandevuId == randevu.Id && o.DanisanId == katilimci.DanisanId);

                if (mevcutOdeme == null)
                {
                    var borcKaydi = new Odeme
                    {
                        DanisanId = katilimci.DanisanId,
                        RandevuId = randevu.Id,
                        Tutar = katilimci.Ucret,
                        Tarih = randevu.Baslangic.Date,
                        Aciklama = $"Grup seansı ücreti - {randevu.UzmanlikAlaniKategorisi?.Ad ?? ""} (Katılımcı: {katilimci.Danisan?.AdSoyad})",
                        AktifMi = true,
                        OdemeAlindi = false, // Ödeme takibi Odeme tablosundan yapılacak
                        OlusturmaTarihi = DateTime.Now
                    };

                    _context.Odemeler.Add(borcKaydi);
                }
            }

            await _context.SaveChangesAsync();
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Grup seansı borç kaydı oluşturulurken hata: {RandevuId}", randevu.Id);
            return false;
        }
    }

    /// <summary>
    /// Ödeme alındığında randevu durumunu günceller
    /// </summary>
    public async Task<bool> UpdateRandevuOdemeDurumuAsync(int odemeId)
    {
        try
        {
            var odeme = await _context.Odemeler
                .Include(o => o.Randevu)
                .FirstOrDefaultAsync(o => o.Id == odemeId);

            if (odeme?.Randevu == null)
                return false;

            // Ödeme alındı olarak işaretle
            odeme.OdemeAlindi = true;
            odeme.GuncellenmeTarihi = DateTime.Now;

            // Randevu ödeme durumunu güncelle
            odeme.Randevu.OdemeAlindi = true;
            odeme.Randevu.GuncellenmeTarihi = DateTime.Now;

            await _context.SaveChangesAsync();
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Randevu ödeme durumu güncellenirken hata: {OdemeId}", odemeId);
            return false;
        }
    }

    /// <summary>
    /// İptal edilen randevuya ait borç kaydını günceller - YENİ ÖZELLİK
    /// </summary>
    public async Task<bool> IptalEdilenRandevuBorcGuncelleAsync(int randevuId, string? iptalNedeni)
    {
        try
        {
            // Randevuya ait borç kayıtlarını bul
            var borcKayitlari = await _context.Odemeler
                .Where(o => o.RandevuId == randevuId && o.AktifMi && !o.OdemeAlindi)
                .ToListAsync();

            if (!borcKayitlari.Any())
            {
                _logger.LogInformation("İptal edilen randevu için borç kaydı bulunamadı. Randevu ID: {RandevuId}", randevuId);
                return true; // Borç kaydı yoksa işlem yapma
            }

            foreach (var borc in borcKayitlari)
            {
                // Borç kaydını iptal olarak işaretle
                borc.AktifMi = false; // Soft delete
                borc.Aciklama = $"İPTAL EDİLDİ - {iptalNedeni}";
                borc.GuncellenmeTarihi = DateTime.Now;
            }

            // Danışan bakiyesini güncelle
            if (borcKayitlari.Any())
            {
                var danisanId = borcKayitlari.First().DanisanId;
                await UpdateDanisanBakiyeAsync(danisanId);
            }

            await _context.SaveChangesAsync();
            
            _logger.LogInformation("İptal edilen randevu borç kayıtları güncellendi. Randevu ID: {RandevuId}, Güncellenen Kayıt Sayısı: {KayitSayisi}", 
                randevuId, borcKayitlari.Count);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "İptal edilen randevu borç kayıtları güncellenirken hata: {RandevuId}", randevuId);
            return false;
        }
    }

    /// <summary>
    /// Danışan bakiye durumunu günceller - OPTİMİZE EDİLDİ: Sadece Odemeler tablosundan hesaplama
    /// </summary>
    public async Task<bool> UpdateDanisanBakiyeAsync(int danisanId)
    {
        try
        {
            var danisan = await _context.Danisanlar.FindAsync(danisanId);
            if (danisan == null)
                return false;

            // Toplam borç (ödeme alınmamış ödemeler) - Sadece Odemeler tablosundan
            var toplamBorc = await _context.Odemeler
                .Where(o => o.DanisanId == danisanId && o.AktifMi && !o.OdemeAlindi)
                .SumAsync(o => o.Tutar);

            // Toplam ödeme (alınan ödemeler) - Sadece Odemeler tablosundan
            var toplamOdeme = await _context.Odemeler
                .Where(o => o.DanisanId == danisanId && o.AktifMi && o.OdemeAlindi)
                .SumAsync(o => o.Tutar);

            // Bakiye hesapla (pozitifse borç, negatifse alacak)
            var yeniBakiye = toplamBorc - toplamOdeme;
            
            // Bakiye değişikliğini logla
            if (danisan.Bakiye != yeniBakiye)
            {
                _logger.LogInformation("Danışan bakiye güncellendi. Danışan ID: {DanisanId}, Eski: {EskiBakiye}, Yeni: {YeniBakiye}", 
                    danisanId, danisan.Bakiye, yeniBakiye);
            }

            // Bakiye güncelle
            danisan.Bakiye = yeniBakiye;
            danisan.GuncellenmeTarihi = DateTime.Now;

            await _context.SaveChangesAsync();
            
            _logger.LogDebug("Danışan bakiye başarıyla güncellendi. Danışan ID: {DanisanId}, Bakiye: {Bakiye}", 
                danisanId, yeniBakiye);
            
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Danışan bakiye durumu güncellenirken hata oluştu: {DanisanId}", danisanId);
            return false;
        }
    }
} 