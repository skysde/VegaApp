using Microsoft.EntityFrameworkCore;
using RehabilitasyonRandevuSistemi.Data;
using RehabilitasyonRandevuSistemi.Models;
using RehabilitasyonRandevuSistemi.Models.ViewModels;
using RehabilitasyonRandevuSistemi.Models.Enums;
using Microsoft.Extensions.Caching.Memory;

namespace RehabilitasyonRandevuSistemi.Services;

/// <summary>
/// 🔄 Randevu aktarım işlemleri servisi
/// </summary>
public class RandevuAktarimService : IRandevuAktarimService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<RandevuAktarimService> _logger;
    private readonly IMemoryCache _cache;
    private readonly ICacheService _cacheService;

    public RandevuAktarimService(ApplicationDbContext context, ILogger<RandevuAktarimService> logger, IMemoryCache cache, ICacheService cacheService)
    {
        _context = context;
        _logger = logger;
        _cache = cache;
        _cacheService = cacheService;
    }

    /// <summary>
    /// ✅ OPTİMİZE EDİLMİŞ: İzinli terapistin aktarılabilir randevularını getir (N+1 problemi çözüldü)
    /// </summary>
    public async Task<List<RandevuAktarimDto>> GetAktarilabilirRandevularAsync(int terapistId, DateTime baslangic, DateTime bitis)
    {
        try
        {
            _logger.LogInformation("🔍 Randevu aktarım sorgusu başladı: TerapistId={TerapistId}, Başlangıç={Baslangic:yyyy-MM-dd}, Bitiş={Bitis:yyyy-MM-dd}", 
                terapistId, baslangic, bitis);

            // ✅ CACHE KONTROLÜ
            var cacheKey = $"aktarilabilir_randevular_{terapistId}_{baslangic:yyyyMMdd}_{bitis:yyyyMMdd}";
            if (_cache.TryGetValue(cacheKey, out List<RandevuAktarimDto>? cachedResult) && cachedResult != null)
            {
                _logger.LogInformation("📦 Cache'den randevu verileri alındı: {RandevuSayisi} randevu", cachedResult.Count);
                return cachedResult;
            }

            // 🔍 DEBUG: Terapist'in tüm randevularını kontrol et
            var tumRandevular = await _context.Randevular
                .Where(r => r.TerapistId == terapistId)
                .ToListAsync();

            _logger.LogInformation("🔍 Terapist {TerapistId} için toplam {ToplamRandevu} randevu var", 
                terapistId, tumRandevular.Count);

            if (tumRandevular.Any())
            {
                _logger.LogInformation("📅 Mevcut randevular: {RandevuDetaylari}", 
                    string.Join(", ", tumRandevular.Select(r => $"{r.Id}:{r.Baslangic:yyyy-MM-dd HH:mm}")));
            }

            // 🔍 DEBUG: Tarih aralığındaki randevuları kontrol et (TARİH KARŞILAŞTIRMASI DÜZELTİLDİ)
            var tarihAraligindakiRandevular = await _context.Randevular
                .Where(r => r.TerapistId == terapistId 
                    && r.Baslangic.Date >= baslangic.Date 
                    && r.Baslangic.Date <= bitis.Date)
                .ToListAsync();

            _logger.LogInformation("📅 Tarih aralığında {TarihRandevu} randevu var: {Baslangic:yyyy-MM-dd} - {Bitis:yyyy-MM-dd}", 
                tarihAraligindakiRandevular.Count, baslangic, bitis);

            // 1. ✅ RANDEVULAR TEK SORGUDA GETİR - TÜM RANDEVULAR (AKTİF/PASİF/İPTAL) - TARİH KARŞILAŞTIRMASI DÜZELTİLDİ
            var randevular = await _context.Randevular
                .Include(r => r.Danisan)
                .Include(r => r.Terapist)
                .Where(r => r.TerapistId == terapistId 
                    && ((r.Baslangic.Date >= baslangic.Date && r.Baslangic.Date <= bitis.Date) ||  // Randevu başlangıcı izin içinde
                        (r.Bitis.Date >= baslangic.Date && r.Bitis.Date <= bitis.Date) ||          // Randevu bitişi izin içinde  
                        (r.Baslangic.Date <= baslangic.Date && r.Bitis.Date >= bitis.Date)))       // Randevu izin tarihini kapsıyor
                .OrderBy(r => r.Baslangic)
                .ToListAsync();

            _logger.LogInformation("📊 Bulunan randevu sayısı: {RandevuSayisi}", randevular.Count);
            
            if (!randevular.Any())
            {
                _logger.LogWarning("⚠️ Terapist {TerapistId} için {Baslangic:yyyy-MM-dd} - {Bitis:yyyy-MM-dd} tarihleri arasında randevu bulunamadı", 
                    terapistId, baslangic, bitis);
                return new List<RandevuAktarimDto>();
            }

            // 2. ✅ TÜM TERAPİSTLERİ TEK SORGUDA GETİR
            var tumTerapistler = await _context.Terapistler
                .Where(t => t.AktifMi)
                .Include(t => t.UzmanlikAlaniKategorisi)
                .ToListAsync();

            // 3. ✅ RANDEVU TARİHLERİNİ TOPLA
            var randevuTarihleri = randevular.Select(r => new { r.Baslangic, r.Bitis }).Cast<object>().ToList();

            // 4. ✅ TOPLU MÜSAİTLİK KONTROLÜ
            var terapistMusaitlikleri = await GetTopluTerapistMusaitlikAsync(
                tumTerapistler.Select(t => t.Id).ToList(), 
                randevuTarihleri);

            var result = new List<RandevuAktarimDto>();

            foreach (var randevu in randevular)
            {
                _logger.LogInformation("🔄 Randevu işleniyor: ID={RandevuId}, Danışan={DanisanAdi}, Tarih={Tarih:yyyy-MM-dd HH:mm}", 
                    randevu.Id, randevu.Danisan?.AdSoyad, randevu.Baslangic);

                // 5. ✅ CACHE'DEN UYGUN TERAPİSTLERİ GETİR
                var uygunTerapistler = GetUygunTerapistlerFromCache(
                    tumTerapistler, 
                    terapistMusaitlikleri, 
                    randevu.Terapist?.UzmanlikAlaniKategorisiId, 
                    randevu.Baslangic, 
                    randevu.Bitis);
                
                _logger.LogInformation("🎯 İlk terapist arama sonucu: {TerapistSayisi} uygun terapist", uygunTerapistler.Count);
                
                // ✅ FALLBACK: Eğer terapist bulunamadıysa basit yöntem kullan
                if (!uygunTerapistler.Any())
                {
                    _logger.LogWarning("⚠️ Uzmanlık alanına göre terapist bulunamadı, tüm terapistler aranıyor: UzmanlıkId={UzmanlikId}", 
                        randevu.Terapist?.UzmanlikAlaniKategorisiId);
                    
                    uygunTerapistler = await GetUygunTerapistlerBasitAsync(
                        randevu.Terapist?.UzmanlikAlaniKategorisiId, 
                        randevu.Baslangic, 
                        randevu.Bitis);
                    
                    _logger.LogInformation("🔄 Fallback terapist arama sonucu: {TerapistSayisi} uygun terapist", uygunTerapistler.Count);
                }

                result.Add(new RandevuAktarimDto
                {
                    RandevuId = randevu.Id,
                    DanisanAdi = randevu.Danisan?.AdSoyad ?? "Bilinmiyor",
                    TarihSaat = randevu.Baslangic,
                    UzmanlikAlani = randevu.Terapist?.UzmanlikAlaniKategorisi?.Ad ?? "Belirtilmemiş",
                    UygunTerapistler = uygunTerapistler,
                    SecilenTerapistId = null,
                    CakismaVar = false
                });
            }

            // ✅ CACHE'E KAYDET (2 dakika - daha kısa süre)
            _cache.Set(cacheKey, result, TimeSpan.FromMinutes(2));
            
            _logger.LogInformation("✅ Randevu aktarım sorgusu tamamlandı: {ToplamRandevu} randevu, {ToplamTerapist} uygun terapist seçeneği", 
                result.Count, result.Sum(r => r.UygunTerapistler.Count));
            
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Aktarılabilir randevular getirilirken hata oluştu");
            return new List<RandevuAktarimDto>();
        }
    }

    /// <summary>
    /// Terapistin belirli tarih aralığında müsait olup olmadığını kontrol et
    /// </summary>
    public async Task<bool> CheckTerapistMusaitlikAsync(int terapistId, DateTime baslangic, DateTime bitis)
    {
        try
        {
            // Terapistin o tarih aralığında başka randevusu var mı?
            var cakisanRandevu = await _context.Randevular
                .AnyAsync(r => r.TerapistId == terapistId 
                    && r.AktifMi 
                    && r.RandevuDurumu != RandevuDurumu.Iptal
                    && ((r.Baslangic < bitis && r.Bitis > baslangic)));

            if (cakisanRandevu)
                return false;

            // Terapistin o tarih aralığında izni var mı?
            var izinVar = await _context.TerapistIzinler
                .AnyAsync(i => i.TerapistId == terapistId 
                    && i.AktifMi 
                    && i.Durum == IzinDurumu.Aktif // ✅ Enum karşılaştırması
                    && i.BaslangicTarihi <= baslangic 
                    && i.BitisTarihi >= bitis);

            if (izinVar)
                return false;

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Terapist müsaitlik kontrolü yapılırken hata oluştu");
            return false;
        }
    }

    /// <summary>
    /// Tek randevuyu başka terapiste aktar
    /// </summary>
    public async Task<bool> AktarRandevuAsync(int randevuId, int yeniTerapistId, int aktaranKullaniciId)
    {
        try
        {
            var randevu = await _context.Randevular
                .FirstOrDefaultAsync(r => r.Id == randevuId && r.AktifMi);

            if (randevu == null)
                return false;

            // Müsaitlik kontrolü
            var musaitMi = await CheckTerapistMusaitlikAsync(yeniTerapistId, randevu.Baslangic, randevu.Bitis);
            if (!musaitMi)
                return false;

            var eskiTerapistId = randevu.TerapistId;

            // Randevuyu güncelle
            randevu.TerapistId = yeniTerapistId;
            randevu.GuncellenmeTarihi = DateTime.Now;
            randevu.GuncelleyenKullaniciId = aktaranKullaniciId;

            // Aktarım logu oluştur
            var log = new RandevuAktarimLog
            {
                RandevuId = randevuId,
                EskiTerapistId = eskiTerapistId,
                YeniTerapistId = yeniTerapistId,
                AktaranKullaniciId = aktaranKullaniciId,
                AktarimTarihi = DateTime.Now,
                AktifMi = true
            };

            _context.RandevuAktarimLoglar.Add(log);
            await _context.SaveChangesAsync();

            // 🔥 Cache temizleme - Aktarım sonrası cache'i temizle
            var cacheKey = $"aktarilabilir_randevular_{eskiTerapistId}_{randevu.Baslangic:yyyyMMdd}_{randevu.Bitis:yyyyMMdd}";
            _cache.Remove(cacheKey);
            _logger.LogInformation("🔥 Cache temizlendi: {CacheKey}", cacheKey);

            // 🔄 Randevu cache'ini de temizle
            try
            {
                await _cacheService.RemoveByPatternAsync("randevu_*");
                _logger.LogInformation("🔄 Randevu cache'i temizlendi");
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Randevu cache temizlenirken hata oluştu");
            }

            _logger.LogInformation($"Randevu {randevuId} başarıyla {eskiTerapistId} -> {yeniTerapistId} aktarıldı");
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Randevu {randevuId} aktarılırken hata oluştu");
            return false;
        }
    }

    /// <summary>
    /// Toplu randevu aktarımı
    /// </summary>
    public async Task<bool> TopluAktarAsync(List<RandevuAktarimDto> aktarimlar, int aktaranKullaniciId)
    {
        try
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            foreach (var aktarim in aktarimlar.Where(a => a.SecilenTerapistId.HasValue))
            {
                var basarili = await AktarRandevuAsync(aktarim.RandevuId, aktarim.SecilenTerapistId!.Value, aktaranKullaniciId);
                if (!basarili)
                {
                    await transaction.RollbackAsync();
                    return false;
                }
            }

            await transaction.CommitAsync();
            
            // 🔄 Toplu aktarım sonrası genel cache temizleme
            try
            {
                await _cacheService.RemoveByPatternAsync("randevu_*");
                _logger.LogInformation("🔄 Toplu aktarım sonrası randevu cache'i temizlendi");
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Toplu aktarım sonrası cache temizlenirken hata oluştu");
            }
            
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Toplu randevu aktarımı sırasında hata oluştu");
            return false;
        }
    }

    /// <summary>
    /// Aktarım geçmişini getir
    /// </summary>
    public async Task<List<RandevuAktarimLogDto>> GetAktarimGecmisiAsync(int? terapistId = null, DateTime? baslangic = null, DateTime? bitis = null)
    {
        try
        {
            var query = _context.RandevuAktarimLoglar
                .Include(l => l.Randevu)
                .Include(l => l.EskiTerapist)
                .Include(l => l.YeniTerapist)
                .Include(l => l.AktaranKullanici)
                .Where(l => l.AktifMi);

            if (terapistId.HasValue)
            {
                query = query.Where(l => l.EskiTerapistId == terapistId || l.YeniTerapistId == terapistId);
            }

            if (baslangic.HasValue)
            {
                query = query.Where(l => l.AktarimTarihi >= baslangic.Value);
            }

            if (bitis.HasValue)
            {
                query = query.Where(l => l.AktarimTarihi <= bitis.Value);
            }

            var loglar = await query
                .OrderByDescending(l => l.AktarimTarihi)
                .ToListAsync();

            return loglar.Select(l => new RandevuAktarimLogDto
            {
                Id = l.Id,
                RandevuId = l.RandevuId,
                EskiTerapistAdi = l.EskiTerapist?.AdSoyad ?? "Bilinmiyor",
                YeniTerapistAdi = l.YeniTerapist?.AdSoyad ?? "Bilinmiyor",
                AktaranKullaniciAdi = l.AktaranKullanici?.AdSoyad ?? "Sistem",
                AktarimTarihi = l.AktarimTarihi,
                RandevuTarihi = l.Randevu?.Baslangic
            }).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Aktarım geçmişi getirilirken hata oluştu");
            return new List<RandevuAktarimLogDto>();
        }
    }

    /// <summary>
    /// ✅ OPTİMİZE EDİLMİŞ: Toplu terapist müsaitlik kontrolü - N+1 problemi çözümü
    /// </summary>
    private async Task<Dictionary<(int TerapistId, DateTime Baslangic, DateTime Bitis), bool>> GetTopluTerapistMusaitlikAsync(
        List<int> terapistIds, 
        List<object> randevuTarihleri)
    {
        try
        {
            var sonuc = new Dictionary<(int, DateTime, DateTime), bool>();

            // 1. ✅ TÜM TERAPİSTLERİN RANDEVULARINI TEK SORGUDA GETİR
            var terapistRandevular = await _context.Randevular
                .Where(r => terapistIds.Contains(r.TerapistId) 
                    && r.AktifMi 
                    && r.RandevuDurumu != RandevuDurumu.Iptal)
                .Select(r => new { r.TerapistId, r.Baslangic, r.Bitis })
                .ToListAsync();

            // 2. ✅ TÜM TERAPİSTLERİN İZİNLERİNİ TEK SORGUDA GETİR
            var terapistIzinleri = await _context.TerapistIzinler
                .Where(i => terapistIds.Contains(i.TerapistId) 
                    && i.AktifMi 
                    && i.Durum == IzinDurumu.Aktif)
                .Select(i => new { i.TerapistId, i.BaslangicTarihi, i.BitisTarihi })
                .ToListAsync();

            // 3. ✅ HER TERAPİST VE TARİH KOMBİNASYONU İÇİN MÜSAİTLİK HESAPLA
            foreach (var terapistId in terapistIds)
            {
                foreach (var tarih in randevuTarihleri)
                {
                    // Dynamic property access
                    var baslangicProperty = tarih.GetType().GetProperty("Baslangic");
                    var bitisProperty = tarih.GetType().GetProperty("Bitis");
                    
                    if (baslangicProperty?.GetValue(tarih) is DateTime baslangic && 
                        bitisProperty?.GetValue(tarih) is DateTime bitis)
                    {
                        // Randevu çakışması kontrolü
                        var cakisanRandevu = terapistRandevular.Any(r => 
                            r.TerapistId == terapistId && 
                            r.Baslangic < bitis && 
                            r.Bitis > baslangic);

                        // İzin kontrolü
                        var izinVar = terapistIzinleri.Any(i => 
                            i.TerapistId == terapistId && 
                            i.BaslangicTarihi <= baslangic && 
                            i.BitisTarihi >= bitis);

                        sonuc[(terapistId, baslangic, bitis)] = !cakisanRandevu && !izinVar;
                    }
                }
            }

            return sonuc;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Toplu terapist müsaitlik kontrolü yapılırken hata oluştu");
            return new Dictionary<(int, DateTime, DateTime), bool>();
        }
    }

    /// <summary>
    /// ✅ OPTİMİZE EDİLMİŞ: Cache'lenmiş verilerden uygun terapistleri getir
    /// </summary>
    private List<TerapistSecenekDto> GetUygunTerapistlerFromCache(
        List<Terapist> tumTerapistler,
        Dictionary<(int TerapistId, DateTime Baslangic, DateTime Bitis), bool> musaitlikCache,
        int? uzmanlikAlaniId,
        DateTime baslangic,
        DateTime bitis)
    {
        var uygunTerapistler = new List<TerapistSecenekDto>();

        foreach (var terapist in tumTerapistler)
        {
            // ✅ CACHE'DEN MÜSAİTLİK KONTROLÜ
            var musaitMi = musaitlikCache.TryGetValue((terapist.Id, baslangic, bitis), out var musait) ? musait : false;
            
            uygunTerapistler.Add(new TerapistSecenekDto
            {
                Id = terapist.Id,
                AdSoyad = terapist.AdSoyad,
                UzmanlikAlani = terapist.UzmanlikAlaniKategorisi?.Ad ?? "Belirtilmemiş",
                MusaitMi = musaitMi,
                UzmanlikAlaniEslesiyor = uzmanlikAlaniId.HasValue && 
                    terapist.UzmanlikAlaniKategorisiId == uzmanlikAlaniId
            });
        }

        // ✅ Öncelik sıralaması: Müsaitlik > Uzmanlık Alanı Eşleşmesi > İsim
        return uygunTerapistler
            .OrderBy(t => t.MusaitMi ? 0 : 1) // Müsait olanlar önce
            .ThenBy(t => t.UzmanlikAlaniEslesiyor ? 0 : 1) // Aynı uzmanlık alanı önce
            .ThenBy(t => t.AdSoyad) // Alfabetik sıralama
            .ToList();
    }

    /// <summary>
    /// ✅ FALLBACK METOD: Basit terapist listesi getir (optimizasyon başarısız olursa)
    /// </summary>
    private async Task<List<TerapistSecenekDto>> GetUygunTerapistlerBasitAsync(int? uzmanlikAlaniId, DateTime baslangic, DateTime bitis)
    {
        try
        {
            // Tüm aktif terapistleri getir
            var terapistler = await _context.Terapistler
                .Where(t => t.AktifMi)
                .Include(t => t.UzmanlikAlaniKategorisi)
                .ToListAsync();

            var uygunTerapistler = new List<TerapistSecenekDto>();

            foreach (var terapist in terapistler)
            {
                var musaitMi = await CheckTerapistMusaitlikAsync(terapist.Id, baslangic, bitis);
                
                uygunTerapistler.Add(new TerapistSecenekDto
                {
                    Id = terapist.Id,
                    AdSoyad = terapist.AdSoyad,
                    UzmanlikAlani = terapist.UzmanlikAlaniKategorisi?.Ad ?? "Belirtilmemiş",
                    MusaitMi = musaitMi,
                    UzmanlikAlaniEslesiyor = uzmanlikAlaniId.HasValue && 
                        terapist.UzmanlikAlaniKategorisiId == uzmanlikAlaniId
                });
            }

            // Öncelik sıralaması: Müsaitlik > Uzmanlık Alanı Eşleşmesi > İsim
            return uygunTerapistler
                .OrderBy(t => t.MusaitMi ? 0 : 1) // Müsait olanlar önce
                .ThenBy(t => t.UzmanlikAlaniEslesiyor ? 0 : 1) // Aynı uzmanlık alanı önce
                .ThenBy(t => t.AdSoyad) // Alfabetik sıralama
                .ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Basit terapist listesi getirilirken hata oluştu");
            return new List<TerapistSecenekDto>();
        }
    }

    /// <summary>
    /// ❌ ESKİ METOD: Uygun terapistleri getir (uzmanlık alanı kısıtlaması kaldırıldı)
    /// Bu metod artık kullanılmıyor - N+1 problemi nedeniyle
    /// </summary>
    [Obsolete("Bu metod N+1 query problemi yaratır. GetUygunTerapistlerFromCache kullanın.")]
    private async Task<List<TerapistSecenekDto>> GetUygunTerapistlerAsync(int? uzmanlikAlaniId, DateTime baslangic, DateTime bitis)
    {
        try
        {
            // ❌ UZMANLIK ALANI KISITLAMASI KALDIRILDI
            // Tüm aktif terapistleri getir (uzmanlık alanı fark etmez)
            var terapistler = await _context.Terapistler
                .Where(t => t.AktifMi) // Sadece aktif terapistler
                .ToListAsync();

            var uygunTerapistler = new List<TerapistSecenekDto>();

            foreach (var terapist in terapistler)
            {
                var musaitMi = await CheckTerapistMusaitlikAsync(terapist.Id, baslangic, bitis);
                
                uygunTerapistler.Add(new TerapistSecenekDto
                {
                    Id = terapist.Id,
                    AdSoyad = terapist.AdSoyad,
                    UzmanlikAlani = terapist.UzmanlikAlaniKategorisi?.Ad ?? "Belirtilmemiş",
                    MusaitMi = musaitMi,
                    // ✅ Uzmanlık alanı eşleşme durumu
                    UzmanlikAlaniEslesiyor = uzmanlikAlaniId.HasValue && 
                        terapist.UzmanlikAlaniKategorisiId == uzmanlikAlaniId
                });
            }

            // ✅ Öncelik sıralaması: Müsaitlik > Uzmanlık Alanı Eşleşmesi > İsim
            return uygunTerapistler
                .OrderBy(t => t.MusaitMi ? 0 : 1) // Müsait olanlar önce
                .ThenBy(t => t.UzmanlikAlaniEslesiyor ? 0 : 1) // Aynı uzmanlık alanı önce
                .ThenBy(t => t.AdSoyad) // Alfabetik sıralama
                .ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Uygun terapistler getirilirken hata oluştu");
            return new List<TerapistSecenekDto>();
        }
    }
}
