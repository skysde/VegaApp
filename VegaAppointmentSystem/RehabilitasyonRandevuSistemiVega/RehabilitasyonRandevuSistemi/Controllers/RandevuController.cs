using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.SignalR;
using RehabilitasyonRandevuSistemi.Data;
using RehabilitasyonRandevuSistemi.Hubs;
using RehabilitasyonRandevuSistemi.Models;
using RehabilitasyonRandevuSistemi.Models.Enums;
using RehabilitasyonRandevuSistemi.Models.ViewModels;
using RehabilitasyonRandevuSistemi.Extensions;
using RehabilitasyonRandevuSistemi.Services;
using System.Security.Claims;

namespace RehabilitasyonRandevuSistemi.Controllers;

/// <summary>
/// 📅 Randevu yönetimi işlemleri
/// </summary>
public class RandevuController : BaseController
{
    private readonly IRandevuService _randevuService;
    private readonly IRandevuFactoryService _randevuFactoryService;
    private readonly IDanisanService _danisanService;
    private readonly ITerapistService _terapistService;
    // SeansTipiService kaldırıldı - artık Terapist.UzmanlikAlani kullanılıyor
    private readonly IBakiyeService _bakiyeService;
    private readonly IDevamsizlikService _devamsizlikService;
    private readonly ApplicationDbContext _context;
    private readonly IHubContext<RandevuHub> _hubContext;
    private readonly ICacheService _cacheService;
    private readonly IRenkAyarlariService _renkAyarlariService;
    private readonly IGrupSeansiService _grupSeansiService;
    private readonly IRandevuValidationService _randevuValidationService;
    private readonly ITekrarlayanRandevuService _tekrarlayanRandevuService;

    public RandevuController(
        IRandevuService randevuService,
        IRandevuFactoryService randevuFactoryService,
        IDanisanService danisanService,
        ITerapistService terapistService,
        // SeansTipiService kaldırıldı - artık Terapist.UzmanlikAlani kullanılıyor
        IBakiyeService bakiyeService,
        IDevamsizlikService devamsizlikService,
        ApplicationDbContext context,
        IHubContext<RandevuHub> hubContext,
        ICacheService cacheService,
        IRenkAyarlariService renkAyarlariService,
        IGrupSeansiService grupSeansiService,
        IRandevuValidationService randevuValidationService,
        ITekrarlayanRandevuService tekrarlayanRandevuService,
        ILogger<RandevuController> logger) : base(logger)
    {
        _randevuService = randevuService;
        _randevuFactoryService = randevuFactoryService;
        _danisanService = danisanService;
        _terapistService = terapistService;
        // SeansTipiService kaldırıldı - artık Terapist.UzmanlikAlani kullanılıyor
        _bakiyeService = bakiyeService;
        _devamsizlikService = devamsizlikService;
        _context = context;
        _hubContext = hubContext;
        _cacheService = cacheService;
        _renkAyarlariService = renkAyarlariService;
        _grupSeansiService = grupSeansiService;
        _randevuValidationService = randevuValidationService;
        _tekrarlayanRandevuService = tekrarlayanRandevuService;
    }

    // 📋 Randevu listesi
    [Authorize(Roles = "Admin,Yetkili,Terapist")]
    public async Task<IActionResult> Index(int? terapistId = null, int? seansTipiId = null, DateTime? baslangicTarihi = null, DateTime? bitisTarihi = null, string? searchTerm = null, int page = 1, int pageSize = 20, bool? aktifMi = null, bool? odemeDurumu = null, int? randevuTuru = null)
    {
        // 🚀 Optimized Query: Where clause'ları önce uygula, sonra Include
        var query = _context.Randevular.AsQueryable();

        // 🔍 Aktif/Pasif filtresi - Önce filtrele
        if (aktifMi.HasValue)
        {
            if (aktifMi.Value)
            {
                // Sadece aktif randevular (global filter kullan)
                query = query.Where(r => r.AktifMi);
            }
            else
            {
                // Sadece pasif randevular (global filter'ı bypass et)
                query = query.IgnoreQueryFilters().Where(r => !r.AktifMi);
            }
        }
        else
        {
            // Tüm randevular (global filter'ı bypass et)
            query = query.IgnoreQueryFilters();
        }

        // 📎 Include'ları filtrelemeden sonra ekle
        query = query
            .Include(r => r.Danisan)
            .Include(r => r.Terapist)
            .Include(r => r.UzmanlikAlaniKategorisi)
            .Include(r => r.GrupKatilimcilar)
                .ThenInclude(gk => gk.Danisan);

        // 🔒 Terapist kullanıcıları sadece kendi randevularını görebilir
        if (User.IsInRole("Terapist") && !User.IsInRole("Admin") && !User.IsInRole("Yetkili"))
        {
            var currentUserId = GetCurrentUserId() ?? 0;
            var currentTerapist = await _context.Terapistler
                .FirstOrDefaultAsync(t => t.KullaniciId == currentUserId.ToString());

            if (currentTerapist != null)
            {
                query = query.Where(r => r.TerapistId == currentTerapist.Id);
            }
        }

        // 🔍 Filtreler
        if (terapistId.HasValue)
            query = query.Where(r => r.TerapistId == terapistId.Value);

        // SeansTipiId kaldırıldı - artık UzmanlikAlani kullanılıyor

        if (baslangicTarihi.HasValue)
            query = query.Where(r => r.Baslangic.Date >= baslangicTarihi.Value.Date);

        if (bitisTarihi.HasValue)
            query = query.Where(r => r.Baslangic.Date <= bitisTarihi.Value.Date);

        // 🔍 Arama terimi
        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            query = query.Where(r => 
                (r.Danisan != null && r.Danisan.AdSoyad.Contains(searchTerm)) ||
                (r.Terapist != null && r.Terapist.AdSoyad.Contains(searchTerm)) ||
                (r.UzmanlikAlaniKategorisi != null && r.UzmanlikAlaniKategorisi.Ad.Contains(searchTerm)) ||
                (r.Not != null && r.Not.Contains(searchTerm))
            );
        }

        // 💰 Ödeme durumu filtresi
        if (odemeDurumu.HasValue)
        {
            query = query.Where(r => r.OdemeAlindi == odemeDurumu.Value);
        }

        // 🏷️ Randevu türü filtresi
        if (randevuTuru.HasValue)
        {
            query = query.Where(r => r.RandevuTuru == (RandevuTuru)randevuTuru.Value);
        }

        // 📊 Toplam kayıt sayısı
        var totalCount = await query.CountAsync();

        // 📊 Sıralama ve sayfalama
        query = query.OrderByDescending(r => r.Baslangic)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize);

        // 🚀 N+1 Query Fix: Tüm renkleri tek seferde getir - DbContext concurrency sorunu çözüldü
        var randevular = await query.ToListAsync();
        var renkler = await _renkAyarlariService.GetRandevuDurumuRenkleriAsync();

        // 📋 ViewModel'e dönüştürme - Optimized
        var viewModel = new List<RandevuViewModel>();
        foreach (var r in randevular)
        {
            // ✅ Dictionary lookup - O(1) complexity, no database query
            var renkKodu = renkler.GetValueOrDefault(r.RandevuDurumu, "#6c757d");
            
            // 👥 Grup katılımcı isimlerini getir
            var grupKatilimciIsimleri = new List<string>();
            if (r.GrupSeansiMi && r.GrupKatilimcilar != null && r.GrupKatilimcilar.Any())
            {
                grupKatilimciIsimleri = r.GrupKatilimcilar
                    .Select(gk => gk.Danisan?.AdSoyad ?? "Bilinmeyen")
                    .ToList();
            }
            
            viewModel.Add(new RandevuViewModel
            {
                Id = r.Id,
                DanisanId = r.DanisanId ?? 0,
                TerapistId = r.TerapistId,
                UzmanlikAlaniKategorisiId = r.UzmanlikAlaniKategorisiId ?? 0, // ✅ Nullable fix
                Baslangic = r.Baslangic,
                Bitis = r.Bitis,
                Ucret = r.Ucret,
                OdemeAlindi = r.OdemeAlindi,
                Not = r.Not,
                IptalNedeni = r.IptalNedeni,
                DanisanAdi = r.Danisan?.AdSoyad ?? "Bilinmiyor",
                RandevuTuru = r.RandevuTuru,
                TerapistAdi = r.Terapist?.AdSoyad ?? "Bilinmiyor",
                UzmanlikAlaniAdi = r.UzmanlikAlaniKategorisi?.Ad ?? "Bilinmiyor",
                RandevuDurumuAdi = r.RandevuDurumu.GetDisplayName(),
                RandevuDurumuRenk = renkKodu,
                AktifMi = r.AktifMi,
                // 👥 Grup seansı özellikleri
                GrupSeansiMi = r.GrupSeansiMi,
                GrupKatilimciIsimleri = grupKatilimciIsimleri,
                SureDakika = (int)(r.Bitis - r.Baslangic).TotalMinutes
            });
        }

        // 📄 Pagination bilgileri
        var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);
        ViewData["CurrentPage"] = page;
        ViewData["TotalPages"] = totalPages;
        ViewData["TotalCount"] = totalCount;
        ViewData["PageSize"] = pageSize;
        ViewData["HasPreviousPage"] = page > 1;
        ViewData["HasNextPage"] = page < totalPages;

        ViewData["Title"] = "📅 Randevular";
        ViewData["AktifMi"] = aktifMi;
        ViewData["TerapistId"] = terapistId;
        ViewData["SeansTipiId"] = seansTipiId;
        ViewData["BaslangicTarihi"] = baslangicTarihi;
        ViewData["BitisTarihi"] = bitisTarihi;
        ViewData["SearchTerm"] = searchTerm;
        ViewData["OdemeDurumu"] = odemeDurumu;
        ViewData["RandevuTuru"] = randevuTuru;
        
        // İstatistikler için aynı filtreleri uygula
        var statsQuery = _context.Randevular.AsQueryable();
        
        // Terapist kullanıcıları için filtreleme
        if (User.IsInRole("Terapist") && !User.IsInRole("Admin") && !User.IsInRole("Yetkili"))
        {
            var currentUserId = GetCurrentUserId() ?? 0;
            var currentTerapist = await _context.Terapistler
                .FirstOrDefaultAsync(t => t.KullaniciId == currentUserId.ToString());

            if (currentTerapist != null)
            {
                statsQuery = statsQuery.Where(r => r.TerapistId == currentTerapist.Id);
            }
        }
        
        ViewData["AktifRandevuSayisi"] = await statsQuery.Where(r => r.AktifMi).CountAsync();
        ViewData["PasifRandevuSayisi"] = await statsQuery.IgnoreQueryFilters().Where(r => !r.AktifMi).CountAsync();
        return View(viewModel);
    }

    // ❌ KALDIRILDI: Ekle endpoint'leri kullanılmıyor
    // Tüm randevu ekleme işlemleri HizliEkle endpoint'i üzerinden yapılıyor

    /// <summary>
    /// ⚡ ANA RANDEVU OLUŞTURMA ENDPOINT'İ - Professional Implementation
    /// 
    /// 🎯 Desteklenen Randevu Türleri:
    /// - Normal Bireysel Randevu
    /// - Tekrarlayan Randevu (Haftalık/Aylık)
    /// - Grup Seansı (GrupSeansiMi=true)
    /// 
    /// 📡 API Endpoint: POST /Randevu/HizliEkle
    /// 🔒 Güvenlik: [Authorize] policy ile korunur
    /// 📝 Input: HizliRandevuRequest (JSON)
    /// 📤 Output: JSON Response
    /// </summary>
    [HttpPost]
    [IgnoreAntiforgeryToken]
    [Authorize(Roles = "Admin,Yetkili")]
    public async Task<IActionResult> HizliEkle([FromBody] HizliRandevuRequest request)
    {
        try
        {
            // Model validasyonu
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();
                return Json(new { 
                    success = false, 
                    message = "Geçersiz form verisi.", 
                    errors = errors 
                });
            }

            // 🏭 Factory Service kullanarak randevu oluştur
            var olusturanKullaniciId = GetCurrentUserId();
            
            // 🔒 Kullanıcı ID kontrolü - Eğer null ise admin kullanıcısını bul
            if (!olusturanKullaniciId.HasValue || olusturanKullaniciId.Value == 0)
            {
                var adminUser = await _context.Kullanicilar
                    .FirstOrDefaultAsync(k => k.KullaniciAdi == "admin");
                olusturanKullaniciId = adminUser?.Id ?? 1; // Varsayılan olarak 1
                
                Logger.LogWarning("Kullanıcı ID bulunamadı, admin kullanıcısı kullanılıyor: {AdminId}", olusturanKullaniciId);
            }
            
            // 🔁 Tekrarlayan randevu kontrolü
            if (request.TekrarlayanMi && request.TekrarSayisi > 1)
            {
                // Tekrarlayan randevu oluştur
                var periyod = (TekrarPeriyodu)request.TekrarPeriyodu;
                var (basarili, mesaj, randevuIdleri) = await _randevuFactoryService.CreateTekrarlayanRandevuAsync(
                    new RandevuViewModel
                    {
                        DanisanId = request.DanisanId,
                        TerapistId = request.TerapistId,
                        UzmanlikAlaniKategorisiId = request.UzmanlikAlaniKategorisiId,
                        Baslangic = request.Baslangic,
                        Bitis = request.Bitis,
                        Ucret = request.Ucret,
                        OdemeAlindi = request.OdemeAlindi,
                        Not = request.Not,
                        RandevuDurumu = (RandevuDurumu)request.RandevuDurumuId,
                        GrupSeansiMi = request.GrupSeansiMi,
                        MaksimumKatilimci = request.MaksimumKatilimci
                    },
                    periyod,
                    request.TekrarSayisi,
                    olusturanKullaniciId.Value);

                if (!basarili)
                {
                    return Json(new { success = false, message = mesaj });
                }

                // 📡 SignalR bildirimi gönder (tüm oluşturulan randevular için)
                foreach (var id in randevuIdleri)
                {
                    var randevu = await _context.Randevular
                        .Include(r => r.Danisan)
                        .Include(r => r.Terapist)
                        .FirstOrDefaultAsync(r => r.Id == id);
                    
                    if (randevu != null)
                    {
                        await BroadcastRandevuCreated(randevu);
                    }
                }

                return Json(new { 
                    success = true, 
                    message = mesaj,
                    randevuIdleri = randevuIdleri,
                    tekrarlayanMi = true
                });
            }
            else
            {
                // 👥 Grup seansı kontrolü
                if (request.GrupSeansiMi && request.DanisanIdleri != null && request.DanisanIdleri.Any())
                {
                    // 🔒 Transaction ile atomik işlem
                    using var transaction = await _context.Database.BeginTransactionAsync();
                    try
                    {
                        // 🔍 Grup seansı validasyonları
                        var (gecerli, validasyonMesaji) = await _randevuValidationService.ValidateGrupSeansiAsync(request);
                        if (!gecerli)
                        {
                            return Json(new { 
                                success = false, 
                                message = validasyonMesaji
                            });
                        }

                        // 💰 Toplam ücreti katılımcı ücretlerinden hesapla
                        decimal toplamUcret = 0;
                        if (request.DanisanUcretleri != null && request.DanisanUcretleri.Any())
                        {
                            toplamUcret = request.DanisanUcretleri.Sum(u => u.Ucret);
                        }

                        // 👥 YENİ: Grup seansı oluştur - TEK RANDEVU + ÇOKLU KATILIMCI
                        var grupRandevu = new Randevu
                        {
                            DanisanId = null, // Grup seansında tek danışan yok
                            TerapistId = request.TerapistId,
                            UzmanlikAlaniKategorisiId = request.UzmanlikAlaniKategorisiId,
                            Baslangic = request.Baslangic,
                            Bitis = request.Bitis,
                            Ucret = toplamUcret,
                            OdemeAlindi = false, // Grup seansında tüm katılımcılar ödeme yapmalı
                            Not = request.Not,
                            GrupSeansiMi = true,
                            MaksimumKatilimci = request.MaksimumKatilimci,
                            RandevuDurumu = (RandevuDurumu)request.RandevuDurumuId,
                            AktifMi = true,
                            OlusturanKullaniciId = olusturanKullaniciId.Value,
                            OlusturmaTarihi = DateTime.Now,
                            KayitTarihi = DateTime.Now
                        };
                        
                        _context.Randevular.Add(grupRandevu);
                        await _context.SaveChangesAsync();
                        
                        // 👥 Grup katılımcılarını oluştur
                        await CreateGrupSeansiKatilimcilarAsync(grupRandevu.Id, request, olusturanKullaniciId.Value);
                        
                        // Transaction commit
                        await transaction.CommitAsync();
                        
                        // 🔥 Cache'i temizle
                        InvalidateCache();
                        await _cacheService.InvalidateRandevuCacheAsync();
                        
                        // 📡 SignalR bildirimi gönder
                        await BroadcastRandevuCreated(grupRandevu);
                        
                        return Json(new { 
                            success = true, 
                            message = "✅ Grup seansı başarıyla oluşturuldu.",
                            randevuId = grupRandevu.Id,
                            tekrarlayanMi = false
                        });
                    }
                    catch (Exception ex)
                    {
                        await transaction.RollbackAsync();
                        Logger.LogError(ex, "Grup seansı oluşturulurken hata oluştu");
                        return Json(new { 
                            success = false, 
                            message = "Grup seansı oluşturulurken bir hata oluştu.",
                            error = ex.Message
                        });
                    }
                }
                else
                {
                    // 👤 Bireysel randevu oluştur
                    var (basarili, mesaj, randevuId) = await _randevuFactoryService.CreateHizliRandevuAsync(request, olusturanKullaniciId.Value);

                    if (!basarili)
                    {
                        return Json(new { success = false, message = mesaj });
                    }

                    // 🔥 Cache'i temizle
                    InvalidateCache();
                    await _cacheService.InvalidateRandevuCacheAsync();

                    // 📡 SignalR bildirimi gönder
                    if (randevuId.HasValue)
                    {
                        var randevu = await _context.Randevular
                            .Include(r => r.Danisan)
                            .Include(r => r.Terapist)
                            .FirstOrDefaultAsync(r => r.Id == randevuId.Value);
                        
                        if (randevu != null)
                        {
                            // Sekreter ön-kayıt notunu girişten bağla (request.Not -> OnKayitNotu)
                            if (!string.IsNullOrWhiteSpace(request.Not))
                            {
                                randevu.OnKayitNotu = request.Not;
                                randevu.OnKayitNotuOlusturanKullaniciId = olusturanKullaniciId.Value;
                                randevu.OnKayitNotuTarihi = DateTime.Now;
                                await _context.SaveChangesAsync();
                            }
                            await BroadcastRandevuCreated(randevu);
                        }
                    }

                    return Json(new { 
                        success = true, 
                        message = "✅ Randevu başarıyla oluşturuldu.",
                        randevuId = randevuId,
                        tekrarlayanMi = false
                    });
                }
            }
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Randevu oluşturulurken hata oluştu");
            return Json(new { 
                success = false, 
                message = "Randevu oluşturulurken bir hata oluştu. Lütfen tekrar deneyin.",
                error = ex.Message
            });
        }
    }


    /// <summary>
    /// 👥 Grup seansı katılımcılarını oluşturur - Yeni Danışan Bazlı Ücret Sistemi
    /// </summary>
    private async Task CreateGrupSeansiKatilimcilarAsync(int randevuId, HizliRandevuRequest request, int olusturanKullaniciId)
    {
        try
        {
            var katilimcilar = new List<GrupSeansiKatilimci>();
            
            // Danışan bazlı ücret sistemi - her danışan için ayrı ücret
            if (request.DanisanUcretleri != null && request.DanisanUcretleri.Any())
            {
                foreach (var danisanUcret in request.DanisanUcretleri)
                {
                    var katilimci = new GrupSeansiKatilimci
                    {
                        RandevuId = randevuId,
                        DanisanId = danisanUcret.DanisanId,
                        Ucret = danisanUcret.Ucret,
                        // Ödeme takibi Odeme tablosundan yapılacak
                        KatilimDurumu = RandevuDurumu.Planlandi,
                        KatilimTarihi = DateTime.Now,
                        Not = "Grup seansı katılımcısı - danışan bazlı ücret",
                        AktifMi = true,
                        OlusturmaTarihi = DateTime.Now,
                        OlusturanKullaniciId = olusturanKullaniciId
                    };

                    katilimcilar.Add(katilimci);
                }
            }
            else
            {
                // Fallback: Eğer DanisanUcretleri boşsa, DanisanIdleri kullan
                foreach (var danisanId in request.DanisanIdleri)
                {
                    var katilimci = new GrupSeansiKatilimci
                    {
                        RandevuId = randevuId,
                        DanisanId = danisanId,
                        Ucret = 0, // Varsayılan ücret 0 - kullanıcı daha sonra güncelleyebilir
                        // Ödeme takibi Odeme tablosundan yapılacak
                        KatilimDurumu = RandevuDurumu.Planlandi,
                        KatilimTarihi = DateTime.Now,
                        Not = "Grup seansı katılımcısı - ücret belirlenmemiş",
                        AktifMi = true,
                        OlusturmaTarihi = DateTime.Now,
                        OlusturanKullaniciId = olusturanKullaniciId
                    };

                    katilimcilar.Add(katilimci);
                }
            }

            if (katilimcilar.Any())
            {
                _context.GrupSeansiKatilimcilar.AddRange(katilimcilar);
                await _context.SaveChangesAsync();

                Logger.LogInformation("Grup seansı katılımcıları oluşturuldu: {RandevuId}, Katılımcı Sayısı: {KatilimciSayisi}", 
                    randevuId, katilimcilar.Count);
            }
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Grup seansı katılımcıları oluşturulurken hata: {RandevuId}", randevuId);
            throw;
        }
    }

    /// <summary>
    /// 👥 Grup seansı katılımcılarını getir (AJAX için)
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GrupKatilimcilar(int id)
    {
        try
        {
            var katilimcilar = await _context.GrupSeansiKatilimcilar
                .Include(g => g.Danisan)
                .Where(g => g.RandevuId == id && g.AktifMi)
                .Select(g => new
                {
                    Id = g.Id,
                    DanisanId = g.DanisanId,
                    adSoyad = g.Danisan.AdSoyad, // JavaScript'te beklenen property adı
                    telefon = g.Danisan.Telefon,
                    email = g.Danisan.Email,
                    Ucret = g.Ucret,
                    // Ödeme takibi Odeme tablosundan yapılacak
                    KatilimDurumu = g.KatilimDurumu,
                    KatilimTarihi = g.KatilimTarihi,
                    Not = g.Not
                })
                .ToListAsync();

            // Randevu bilgilerini de ekle
            var randevu = await _context.Randevular
                .Include(r => r.Terapist)
                .Include(r => r.UzmanlikAlaniKategorisi)
                .FirstOrDefaultAsync(r => r.Id == id);

            var randevuBilgileri = new
            {
                tarih = randevu?.Baslangic.ToString("dd.MM.yyyy") ?? "",
                saat = $"{randevu?.Baslangic:HH:mm} - {randevu?.Bitis:HH:mm}",
                seansTipi = randevu?.UzmanlikAlaniKategorisi?.Ad ?? "",
                terapist = randevu?.Terapist?.AdSoyad ?? "",
                toplamUcret = randevu?.Ucret?.ToString("N2") ?? "0.00",
                kisiBasinaUcret = katilimcilar.Count > 0 ? (randevu?.Ucret / katilimcilar.Count)?.ToString("N2") ?? "0.00" : "0.00"
            };

            return Json(new { 
                success = true, 
                participants = katilimcilar, // JavaScript'te beklenen property adı
                randevuBilgileri = randevuBilgileri
            });
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Grup katılımcıları getirilirken hata: {RandevuId}", id);
            return Json(new { success = false, message = "Katılımcılar getirilemedi." });
        }
    }

    /// <summary>
    /// 📋 Randevu detaylarını getir (AJAX için)
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetRandevuDetails(int id)
    {
        try
        {
            var randevu = await _context.Randevular
                .Include(r => r.Danisan)
                .Include(r => r.Terapist)
                // SeansTipi kaldırıldı - artık Terapist.UzmanlikAlani kullanılıyor
                .FirstOrDefaultAsync(r => r.Id == id);

            if (randevu == null)
            {
                return Json(new { success = false, message = "Randevu bulunamadı." });
            }

            var durumRengi = await _renkAyarlariService.GetRandevuDurumuRenkAsync(randevu.RandevuDurumu);
            var randevuData = new
            {
                id = randevu.Id,
                danisanAdi = randevu.Danisan?.AdSoyad ?? "Bilinmiyor",
                terapistId = randevu.TerapistId,
                uzmanlikAlani = randevu.UzmanlikAlaniKategorisi?.Ad ?? "Bilinmiyor",
                baslangic = randevu.Baslangic,
                bitis = randevu.Bitis,
                sureDakika = (int)(randevu.Bitis - randevu.Baslangic).TotalMinutes,
                saatAraligi = $"{randevu.Baslangic:HH:mm} - {randevu.Bitis:HH:mm}",
                durumRengi = durumRengi,
                grupSeansiMi = randevu.GrupSeansiMi
            };

            return Json(new { success = true, randevu = randevuData });
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Randevu detayları alınırken hata oluştu");
            return Json(new { success = false, message = "Randevu detayları alınamadı." });
        }
    }

    // ❌ KALDIRILDI: CreateBireyselRandevuAsync metodu artık kullanılmıyor
    // Tüm randevu oluşturma işlemleri HizliEkle endpoint'i üzerinden yapılıyor

    /// <summary>
    /// 🔍 Randevu çakışması kontrolü
    /// </summary>
    private async Task<bool> CheckRandevuCakismasiAsync(RandevuViewModel model)
    {
        var bitisZamani = model.Baslangic.AddMinutes(model.SureDakika);
        
        return await _context.Randevular
            .AnyAsync(r => r.TerapistId == model.TerapistId &&
                          r.AktifMi &&
                          r.Id != model.Id &&
                          ((r.Baslangic <= model.Baslangic && r.Bitis > model.Baslangic) ||
                           (r.Baslangic < bitisZamani && r.Bitis >= bitisZamani) ||
                           (r.Baslangic >= model.Baslangic && r.Bitis <= bitisZamani)));
    }

    // ❌ KALDIRILDI: CreateGrupSeansıAsync metodu artık kullanılmıyor
    // Grup seansı işlemleri HizliEkle endpoint'i üzerinden GrupSeansiMi=true ile yapılıyor

    // ✏️ Randevu düzenleme formu
    [HttpGet]
    [Authorize(Roles = "Admin,Yetkili")]
    public async Task<IActionResult> Duzenle(int id)
    {
        try
        {
            var randevu = await _context.Randevular
                .Include(r => r.Danisan)
                .Include(r => r.Terapist)
                    .ThenInclude(t => t!.UzmanlikAlaniKategorisi)
                .Include(r => r.UzmanlikAlaniKategorisi)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (randevu == null)
            {
                TempData["HataMesaji"] = "Randevu bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            // Süreyi hesapla (bitiş - başlangıç)
            var sureDakika = (int)(randevu.Bitis - randevu.Baslangic).TotalMinutes;

            var model = new RandevuViewModel
            {
                Id = randevu.Id,
                DanisanId = randevu.DanisanId ?? 0,
                TerapistId = randevu.TerapistId,
                UzmanlikAlaniKategorisiId = randevu.UzmanlikAlaniKategorisiId ?? 0,
                Baslangic = randevu.Baslangic,
                Bitis = randevu.Bitis,
                SureDakika = sureDakika,
                Ucret = randevu.Ucret,
                OdemeAlindi = randevu.OdemeAlindi,
                Not = randevu.Not,
                IptalNedeni = randevu.IptalNedeni,
                RandevuDurumu = randevu.RandevuDurumu,
                DanisanAdSoyad = randevu.Danisan?.AdSoyad,
                TerapistAdSoyad = randevu.Terapist?.AdSoyad,
                UzmanlikAlaniAd = randevu.UzmanlikAlaniKategorisi?.Ad ?? randevu.Terapist?.UzmanlikAlaniKategorisi?.Ad,
                Danisanlar = await GetDanisanSelectListAsync(),
                Terapistler = await GetTerapistSelectListAsync(),
                RandevuDurumlari = GetRandevuDurumuSelectListAsync()
            };

            return View(model);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Randevu düzenleme sayfası yüklenirken hata oluştu. ID: {Id}", id);
            TempData["HataMesaji"] = "Randevu düzenleme sayfası yüklenirken bir hata oluştu.";
            return RedirectToAction(nameof(Index));
        }
    }

    // 💾 Randevu güncelleme
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Yetkili")]
    public async Task<IActionResult> Duzenle(RandevuViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await FillSelectListsAsync(model);
            return View(model);
        }

        var mevcut = await _context.Randevular
            .Include(r => r.Danisan)
            .Include(r => r.Terapist)
            .FirstOrDefaultAsync(r => r.Id == model.Id);
            
        if (mevcut is null)
        {
            TempData["HataMesaji"] = "Randevu bulunamadı.";
            return RedirectToAction(nameof(Index));
        }

        // Eski durumu kaydet (bildirim için)
        var eskiDurum = mevcut.RandevuDurumu.ToDisplayString();

        // Bitiş zamanını süreye göre hesapla
        var bitisZamani = model.Baslangic.AddMinutes(model.SureDakika);

        mevcut.Baslangic = model.Baslangic;
        mevcut.Bitis = bitisZamani;
        mevcut.UzmanlikAlaniKategorisiId = model.UzmanlikAlaniKategorisiId;
        mevcut.Ucret = model.Ucret;
        mevcut.OdemeAlindi = model.OdemeAlindi;
        mevcut.Not = model.Not;
        mevcut.IptalNedeni = model.IptalNedeni;
        mevcut.RandevuDurumu = model.RandevuDurumu;

        // Audit alanları
        SetAuditFieldsForUpdate(mevcut);

        await _context.SaveChangesAsync();
        
        // 🔔 Durum değişikliği bildirimi gönder
        var yeniDurum = model.RandevuDurumu.ToDisplayString();
        if (eskiDurum != yeniDurum)
        {
            // 📅 Otomatik devamsızlık kaydı oluştur (Gelmedi durumunda)
            if (model.RandevuDurumu == RandevuDurumu.Gelmedi && mevcut.DanisanId.HasValue)
            {
                try
                {
                    var currentUserId = GetCurrentUserId() ?? 0;
                    await _devamsizlikService.CreateDanisanDevamsizlikAsync(
                        mevcut.DanisanId.Value,
                        mevcut.Baslangic.Date,
                        DevamsizlikTuru.RandevuyaGelmedi.ToString(),
                        $"Randevu durumu 'Gelmedi' olarak işaretlendi. Randevu ID: {mevcut.Id}",
                        false, // Mazeretli değil (varsayılan)
                        $"Otomatik oluşturuldu - Randevu ID: {mevcut.Id}",
                        currentUserId,
                        mevcut.Id // Randevu ID'si
                    );
                    
                    Logger.LogInformation("Otomatik devamsızlık kaydı oluşturuldu. Danışan ID: {DanisanId}, Randevu ID: {RandevuId}", 
                        mevcut.DanisanId.Value, mevcut.Id);
                }
                catch (Exception ex)
                {
                    Logger.LogError(ex, "Otomatik devamsızlık kaydı oluşturulurken hata oluştu. Danışan ID: {DanisanId}, Randevu ID: {RandevuId}", 
                        mevcut.DanisanId, mevcut.Id);
                }
            }

            // ✅ SADECE KRİTİK DURUM DEĞİŞİKLİKLERİ
            if (yeniDurum == "İptal" || yeniDurum == "Tamamlandı")
            {
                await _hubContext.Clients.All.SendAsync("RandevuIptal", new
                {
                    randevuId = mevcut.Id,
                    danisanAdi = mevcut.Danisan?.AdSoyad ?? "Danışan",
                    durum = yeniDurum,
                    message = $"📝 {mevcut.Danisan?.AdSoyad ?? "Danışan"} randevusu: {yeniDurum}",
                    timestamp = DateTime.Now
                });
            }
        }
        // ❌ KALDIR - Gereksiz güncelleme bildirimi

        TempData["BasariMesaji"] = "✅ Randevu başarıyla güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    // ❌ Randevu iptali
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Yetkili")]
    public async Task<IActionResult> IptalEt(int id, string? iptalNedeni)
    {
        var r = await _context.Randevular
            .Include(r => r.Danisan)
            .Include(r => r.Terapist)
            .FirstOrDefaultAsync(r => r.Id == id);
            
        if (r is null)
        {
            TempData["HataMesaji"] = "Randevu bulunamadı.";
            return RedirectToAction(nameof(Index));
        }

        // Enum yerine sabit tanımlama yapılmalı (örneğin: const string IPTAL = "İptal";)
        // İptal durumu artık enum olarak kullanılıyor

        r.RandevuDurumu = Models.Enums.RandevuDurumu.Iptal;
        r.IptalNedeni = string.IsNullOrWhiteSpace(iptalNedeni) ? "İptal nedeni belirtilmedi." : iptalNedeni;
        // 🔥 FIX: İptal edilmiş randevular görünür kalsın (AktifMi=true)
        r.AktifMi = true;

        // 🔥 YENİ: İptal edilen randevuya ait borç kaydını güncelle
        await _bakiyeService.IptalEdilenRandevuBorcGuncelleAsync(r.Id, iptalNedeni);

        await _context.SaveChangesAsync();
        
        // 🔔 İptal bildirimi gönder
        await _hubContext.Clients.All.SendAsync("RandevuIptal", new
        {
            randevuId = r.Id,
            danisanAdi = r.Danisan?.AdSoyad ?? "Danışan",
            iptalNedeni = r.IptalNedeni,
            message = $"❌ {r.Danisan?.AdSoyad ?? "Danışan"} randevusu iptal edildi. Neden: {r.IptalNedeni}",
            timestamp = DateTime.Now
        });
        
        TempData["BilgiMesaji"] = "❌ Randevu iptal edildi.";
        return RedirectToAction(nameof(Index));
    }

    // 🔄 İptal edip yeni randevu oluştur
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Yetkili")]
    public async Task<IActionResult> IptalEdipYeniEkle(int iptalEdilecekRandevuId, string? iptalNedeni, 
        int yeniDanisanId, int yeniTerapistId, DateTime yeniBaslangic, DateTime yeniBitis, 
        decimal? yeniUcret, string? yeniNot)
    {
        try
        {
            // Eski randevuyu iptal et
            var eskiRandevu = await _context.Randevular
                .Include(r => r.Danisan)
                .Include(r => r.Terapist)
                .FirstOrDefaultAsync(r => r.Id == iptalEdilecekRandevuId);
                
            if (eskiRandevu is null)
            {
                TempData["HataMesaji"] = "İptal edilecek randevu bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            // Eski randevuyu iptal et
            eskiRandevu.RandevuDurumu = Models.Enums.RandevuDurumu.Iptal;
            eskiRandevu.IptalNedeni = string.IsNullOrWhiteSpace(iptalNedeni) ? "Yeni randevu ile değiştirildi." : iptalNedeni;
            eskiRandevu.AktifMi = true; // Görünür kalsın

            // 🔥 YENİ: İptal edilen randevuya ait borç kaydını güncelle
            await _bakiyeService.IptalEdilenRandevuBorcGuncelleAsync(eskiRandevu.Id, iptalNedeni);

            // Yeni randevu oluştur
            var yeniRandevu = new Randevu
            {
                DanisanId = yeniDanisanId,
                TerapistId = yeniTerapistId,
                Baslangic = yeniBaslangic,
                Bitis = yeniBitis,
                Ucret = yeniUcret,
                Not = yeniNot,
                RandevuDurumu = Models.Enums.RandevuDurumu.Planlandi,
                AktifMi = true,
                OlusturanKullaniciId = GetCurrentUserId() ?? 0,
                OlusturmaTarihi = DateTime.Now,
                KayitTarihi = DateTime.Now,
                // İptal edilen randevu ile bağlantı
                YerineOlusturulanRandevuId = iptalEdilecekRandevuId
            };

            // Eski randevuya yeni randevu referansını ekle
            eskiRandevu.YerineOlusturulanRandevuId = null; // Bu eski randevu, yeni randevu eski randevuya referans verecek

            _context.Randevular.Add(yeniRandevu);
            await _context.SaveChangesAsync();

            // ❌ KALDIR - Gereksiz karmaşık bildirim

            TempData["BilgiMesaji"] = $"🔄 Randevu iptal edildi ve yeni randevu oluşturuldu. Yeni Randevu ID: {yeniRandevu.Id}";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "İptal edip yeni randevu oluşturulurken hata oluştu");
            TempData["HataMesaji"] = "İşlem sırasında bir hata oluştu.";
            return RedirectToAction(nameof(Index));
        }
    }

    #region 🔧 Yardımcı SelectList Metotları
    private async Task<List<SelectListItem>> GetDanisanSelectListAsync() =>
        await _context.Danisanlar
            .Where(d => d.AktifMi)
            .OrderBy(d => d.AdSoyad)
            .Select(d => new SelectListItem { Value = d.Id.ToString(), Text = d.AdSoyad })
            .ToListAsync();

    private async Task<List<SelectListItem>> GetTerapistSelectListAsync() =>
        await _context.Terapistler
            .Where(t => t.AktifMi)
            .OrderBy(t => t.AdSoyad)
            .Select(t => new SelectListItem { Value = t.Id.ToString(), Text = t.AdSoyad })
            .ToListAsync();

    // GetSeansTipiSelectListAsync kaldırıldı - artık Terapist.UzmanlikAlani kullanılıyor

    private List<SelectListItem> GetRandevuDurumuSelectListAsync()
    {
        return Enum.GetValues<Models.Enums.RandevuDurumu>()
            .Select(d => new SelectListItem 
            { 
                Value = ((int)d).ToString(), 
                Text = d.ToDisplayString() 
            })
            .ToList();
    }

    private async Task FillSelectListsAsync(RandevuViewModel model)
    {
        model.Danisanlar = await GetDanisanSelectListAsync();
        model.Terapistler = await GetTerapistSelectListAsync();
        // SeansTipleri kaldırıldı - artık Terapist.UzmanlikAlani kullanılıyor
        model.RandevuDurumlari = GetRandevuDurumuSelectListAsync();
    }

    private int GetVarsayilanRandevuDurumuIdAsync()
    {
        return (int)Models.Enums.RandevuDurumu.Geldi;
    }

    /// <summary>
    /// 📝 Randevuya not ekleme/güncelleme (AJAX destekli)
    /// Terapistler kendi randevularına not ekleyebilir
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> NotEkle(int randevuId, string not)
    {
        var randevu = await _context.Randevular
            .Include(r => r.Terapist)
            .FirstOrDefaultAsync(r => r.Id == randevuId);

        if (randevu == null)
        {
            return Json(new { success = false, message = "Randevu bulunamadı." });
        }

        // 🔒 Yetki kontrolü: Sadece terapistler not ekleyebilir
        if (!IsTerapist())
        {
            return Json(new { success = false, message = "Not ekleme yetkiniz bulunmamaktadır." });
        }

        // 🔒 Eğer sadece terapist rolündeyse, sadece kendi randevularına not ekleyebilir
        if (User.IsInRole("Terapist") && !User.IsInRole("Admin") && !User.IsInRole("Yetkili"))
        {
            var currentUserId = GetCurrentUserId() ?? 0;
            var currentTerapist = await _context.Terapistler
                .FirstOrDefaultAsync(t => t.KullaniciId == currentUserId.ToString());

            if (currentTerapist == null || randevu.TerapistId != currentTerapist.Id)
            {
                return Json(new { success = false, message = "Sadece kendi randevularınıza not ekleyebilirsiniz." });
            }
        }

        // Not güncelleme
        randevu.Not = not;
        
        // Değişiklik loguna ekleme
        var degisiklik = $"{DateTime.Now:dd.MM.yyyy HH:mm} - {GetCurrentUserName()}: Not güncellendi";
        randevu.DegisiklikLogu = string.IsNullOrEmpty(randevu.DegisiklikLogu) 
            ? degisiklik 
            : randevu.DegisiklikLogu + Environment.NewLine + degisiklik;

        await _context.SaveChangesAsync();

        return Json(new { 
            success = true, 
            message = "Not başarıyla kaydedildi.",
            updatedNote = randevu.Not,
            updatedBy = GetCurrentUserName(),
            updatedAt = DateTime.Now.ToString("dd.MM.yyyy HH:mm")
        });
    }

    /// <summary>
    /// 📋 Randevu detayı görüntüleme
    /// </summary>
    [Authorize(Roles = "Admin,Yetkili,Terapist")]
    public async Task<IActionResult> Detay(int id)
    {
        try
        {
            var randevu = await _context.Randevular
                .Include(r => r.Danisan)
                .Include(r => r.Terapist)
                .Include(r => r.UzmanlikAlaniKategorisi)
                .Include(r => r.Odemeler)
                .Include(r => r.GrupKatilimcilar)
                    .ThenInclude(gk => gk.Danisan)
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.Id == id);

            if (randevu == null)
            {
                TempData["HataMesaji"] = "Randevu bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            // 🔒 Terapist sadece kendi randevularını görebilir
            if (User.IsInRole("Terapist") && !User.IsInRole("Admin") && !User.IsInRole("Yetkili"))
            {
                var currentUserId = GetCurrentUserId() ?? 0;
                var currentTerapist = await _context.Terapistler
                    .FirstOrDefaultAsync(t => t.KullaniciId == currentUserId.ToString());

                if (currentTerapist == null || randevu.TerapistId != currentTerapist.Id)
                {
                    TempData["HataMesaji"] = "Bu randevuyu görme yetkiniz bulunmamaktadır.";
                    return RedirectToAction(nameof(Index));
                }
            }

            return View(randevu);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Randevu detay sayfası yüklenirken hata oluştu. ID: {Id}", id);
            TempData["HataMesaji"] = "Randevu detay sayfası yüklenirken bir hata oluştu.";
            return RedirectToAction(nameof(Index));
        }
    }

    #endregion

    #region SignalR Broadcast Helpers

    /// <summary>
    /// 📡 Randevu oluşturulduğunda broadcast
    /// </summary>
    private async Task BroadcastRandevuCreated(Randevu randevu)
    {
        try
        {
            await _hubContext.Clients.All.SendAsync("RandevuCreated", randevu.Id, new
            {
                id = randevu.Id,
                danisanId = randevu.DanisanId,
                terapistId = randevu.TerapistId,
                baslangic = randevu.Baslangic,
                bitis = randevu.Bitis,
                ucret = randevu.Ucret,
                odemeAlindi = randevu.OdemeAlindi,
                danisanAdi = randevu.Danisan?.AdSoyad,
                terapistAdi = randevu.Terapist?.AdSoyad,
                randevuDurumu = randevu.RandevuDurumu.ToString()
            });
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Randevu oluşturma bildirimi gönderilirken hata oluştu");
        }
    }

    /// <summary>
    /// 📡 Randevu silindiğinde broadcast
    /// </summary>
    private async Task BroadcastRandevuDeleted(int randevuId)
    {
        try
        {
            await _hubContext.Clients.All.SendAsync("RandevuDeleted", randevuId);
        }
        catch (Exception ex)
        {
            // Broadcast hatası uygulamayı durdurmasın
            Logger.LogError(ex, "SignalR broadcast hatası");
        }
    }

    #endregion

    /// <summary>
    /// 🔄 Cache'i temizle
    /// </summary>
    private void InvalidateCache()
    {
        try
        {
            // Cache invalidation _cacheService.InvalidateRandevuCacheAsync() ile yapılıyor
            Logger.LogDebug("🔥 Cache invalidated");
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "❌ Cache invalidation hatası");
        }
    }

    #region Grup Seansı Actions

    // ❌ KALDIRILDI: CreateGrupSeansi endpoint'leri kullanılmıyor
    // Grup seansı işlemleri HizliEkle endpoint'i üzerinden GrupSeansiMi=true ile yapılıyor


    /// <summary>
    /// ⚡ Hızlı Durum Güncelleme Endpoint
    /// Randevu durumunu hızlıca günceller
    /// </summary>
    [HttpPost]
    [IgnoreAntiforgeryToken]
    [Authorize(Roles = "Admin,Yetkili")]
    public async Task<IActionResult> HizliDurumGuncelle([FromBody] HizliDurumGuncelleRequest request)
    {
        try
        {
            var randevu = await _context.Randevular
                .Include(r => r.Danisan)
                .FirstOrDefaultAsync(r => r.Id == request.RandevuId);

            if (randevu == null)
                return Json(new { success = false, message = "Randevu bulunamadı" });

            randevu.RandevuDurumu = request.YeniDurum;
            randevu.GuncellenmeTarihi = DateTime.Now;

            if (request.YeniDurum == RandevuDurumu.Iptal && !string.IsNullOrEmpty(request.Not))
                randevu.IptalNedeni = request.Not;

            await _context.SaveChangesAsync();

            // ❌ KALDIR - Gereksiz durum güncelleme bildirimi

            return Json(new { success = true, message = "Durum güncellendi" });
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, $"Randevu durum güncelleme hatası: ID {request.RandevuId}");
            return Json(new { success = false, message = "Durum güncellenirken hata oluştu" });
        }
    }

    /// <summary>
    /// 👥 Grup Katılımcı Durum Güncelleme
    /// Grup seansındaki bir katılımcının durumunu günceller
    /// </summary>
    [HttpPost]
    [IgnoreAntiforgeryToken]
    [Authorize(Roles = "Admin,Yetkili")]
    public async Task<IActionResult> GuncelleGrupKatilimciDurumu([FromBody] GrupKatilimciDurumGuncelleRequest request)
    {
        try
        {
            var katilimci = await _context.GrupSeansiKatilimcilar
                .Include(k => k.Danisan)
                .FirstOrDefaultAsync(k => k.Id == request.KatilimciId);

            if (katilimci == null)
                return Json(new { success = false, message = "Katılımcı bulunamadı" });

            katilimci.KatilimDurumu = request.YeniDurum;
            katilimci.GuncellenmeTarihi = DateTime.Now;

            await _context.SaveChangesAsync();

            // SignalR bildirimi
            await _hubContext.Clients.All.SendAsync("GrupKatilimciDurumGuncellendi", new
            {
                katilimciId = katilimci.Id,
                randevuId = katilimci.RandevuId,
                yeniDurum = request.YeniDurum.ToString(),
                danisanAdi = katilimci.Danisan?.AdSoyad
            });

            return Json(new { success = true, message = "Katılımcı durumu güncellendi" });
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, $"Grup katılımcı durum güncelleme hatası: ID {request.KatilimciId}");
            return Json(new { success = false, message = "Katılımcı durumu güncellenirken hata oluştu" });
        }
    }

    #endregion

    #region 🗑️ Silme İşlemleri

    /// <summary>
    /// 🗑️ Randevu siler (Soft Delete - AktifMi = false)
    /// Liste sayfasından hızlı silme için
    /// </summary>
    [HttpPost]
    [IgnoreAntiforgeryToken]
    [Authorize(Roles = "Admin,Yetkili")]
    public async Task<IActionResult> Sil(int id)
    {
        try
        {
            var randevu = await _context.Randevular
                .Include(r => r.Danisan)
                .Include(r => r.Terapist)
                .Include(r => r.GrupKatilimcilar)
                .FirstOrDefaultAsync(r => r.Id == id);
            
            if (randevu == null)
            {
                return Json(new { success = false, message = "Randevu bulunamadı." });
            }

            // Soft Delete
            randevu.AktifMi = false;
            // GuncelleyenKullaniciId alanını güncelleme - Foreign key hatası önlemek için
            // randevu.GuncelleyenKullaniciId = GetCurrentUserId() ?? 0;
            randevu.GuncellenmeTarihi = DateTime.Now;
            
            // Grup seansı ise katılımcıları da pasifleştir
            if (randevu.GrupSeansiMi && randevu.GrupKatilimcilar.Any())
            {
                foreach (var katilimci in randevu.GrupKatilimcilar)
                {
                    katilimci.AktifMi = false;
                    katilimci.GuncellenmeTarihi = DateTime.Now;
                }
            }
            
            await _context.SaveChangesAsync();
            
            // Cache temizle - Daha kapsamlı
            InvalidateCache();
            await _cacheService.InvalidateRandevuCacheAsync();
            
            // SignalR ile bildirim gönder
            await _hubContext.Clients.All.SendAsync("RandevuSilindi", id);
            
            Logger.LogInformation("Randevu soft delete yapıldı. ID: {Id}", id);
            
            return Json(new { success = true, message = "Randevu başarıyla silindi." });
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Randevu silinirken (soft delete) hata: {Id}", id);
            return Json(new { success = false, message = "Randevu silinirken hata oluştu." });
        }
    }

    /// <summary>
    /// 🗑️ Toplu randevu silme işlemi (Soft Delete)
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Yetkili")]
    public async Task<IActionResult> BulkDeleteRandevular([FromBody] List<int> randevuIds)
    {
        try
        {
            if (randevuIds == null || !randevuIds.Any())
            {
                return Json(new { success = false, message = "Silinecek randevu seçilmedi." });
            }

            var silinenSayisi = 0;
            var hataSayisi = 0;
            var hatalar = new List<string>();

            foreach (var id in randevuIds)
            {
                try
                {
                    var randevu = await _context.Randevular
                        .Include(r => r.GrupKatilimcilar)
                        .FirstOrDefaultAsync(r => r.Id == id && r.AktifMi);
                        
                    if (randevu != null)
                    {
                        // Soft delete
                        randevu.AktifMi = false;
                        randevu.GuncelleyenKullaniciId = GetCurrentUserId() ?? 0;
                        randevu.GuncellenmeTarihi = DateTime.Now;
                        
                        // Grup seansı ise katılımcıları da pasifleştir
                        if (randevu.GrupSeansiMi && randevu.GrupKatilimcilar.Any())
                        {
                            foreach (var katilimci in randevu.GrupKatilimcilar)
                            {
                                katilimci.AktifMi = false;
                                katilimci.GuncellenmeTarihi = DateTime.Now;
                            }
                        }
                        
                        silinenSayisi++;
                    }
                    else
                    {
                        hataSayisi++;
                        hatalar.Add($"ID {id}: Randevu bulunamadı veya zaten silinmiş.");
                    }
                }
                catch (Exception ex)
                {
                    hataSayisi++;
                    hatalar.Add($"ID {id}: {ex.Message}");
                    Logger.LogWarning(ex, "Toplu silme sırasında hata - ID: {Id}", id);
                }
            }
            
            await _context.SaveChangesAsync();
            
            // Cache temizle
            InvalidateCache();
            await _cacheService.InvalidateRandevuCacheAsync();
            
            Logger.LogInformation("Toplu randevu silme tamamlandı. Silinen: {Silinen}, Hata: {Hata}", 
                silinenSayisi, hataSayisi);
            
            var message = $"{silinenSayisi} randevu başarıyla silindi.";
            if (hataSayisi > 0)
            {
                message += $" {hataSayisi} randevu silinemedi.";
            }
            
            return Json(new { 
                success = true, 
                count = silinenSayisi,
                errorCount = hataSayisi,
                message = message,
                errors = hatalar.Take(5).ToList() // İlk 5 hatayı göster
            });
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Toplu randevu silme hatası");
            return Json(new { success = false, message = "Toplu silme sırasında kritik hata oluştu." });
        }
    }

    #endregion

    #region 🔍 Randevu Türü Filtreleme

    /// <summary>
    /// Değerlendirme randevularını listeler
    /// </summary>
    public async Task<IActionResult> DegerlendirmeRandevulari()
    {
        try
        {
            // Değerlendirme randevularını getir
            var randevular = await _randevuService.GetDegerlendirmeRandevulariAsync();
            
            // ViewModel'e dönüştür
            var viewModel = new List<RandevuViewModel>();
            foreach (var r in randevular)
            {
                var renkKodu = await _renkAyarlariService.GetRandevuDurumuRenkAsync(r.RandevuDurumu);
                
                viewModel.Add(new RandevuViewModel
                {
                    Id = r.Id,
                    DanisanId = r.DanisanId ?? 0,
                    TerapistId = r.TerapistId,
                    UzmanlikAlaniKategorisiId = r.UzmanlikAlaniKategorisiId ?? 0,
                    Baslangic = r.Baslangic,
                    Bitis = r.Bitis,
                    Ucret = r.Ucret,
                    OdemeAlindi = r.OdemeAlindi,
                    Not = r.Not,
                    IptalNedeni = r.IptalNedeni,
                    DanisanAdi = r.Danisan?.AdSoyad ?? "Bilinmiyor",
                    RandevuTuru = r.RandevuTuru,
                    TerapistAdi = r.Terapist?.AdSoyad ?? "Bilinmiyor",
                    UzmanlikAlaniAdi = r.UzmanlikAlaniKategorisi?.Ad ?? "Bilinmiyor",
                    RandevuDurumuAdi = r.RandevuDurumu.GetDisplayName(),
                    RandevuDurumuRenk = renkKodu,
                    AktifMi = r.AktifMi,
                    GrupSeansiMi = r.GrupSeansiMi,
                    SureDakika = (int)(r.Bitis - r.Baslangic).TotalMinutes,
                    DegerlendirmeMi = r.RandevuTuru == RandevuTuru.Degerlendirme
                });
            }
            
            ViewBag.Title = "Değerlendirme Randevuları";
            ViewBag.FilterType = "Degerlendirme";
            ViewData["Title"] = "📋 Değerlendirme Randevuları";
            ViewData["AktifMi"] = true;
            ViewData["AktifRandevuSayisi"] = viewModel.Count;
            ViewData["PasifRandevuSayisi"] = 0;
            
            return View("Index", viewModel);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Değerlendirme randevuları listelenirken hata");
            TempData["Error"] = "Değerlendirme randevuları listelenirken bir hata oluştu.";
            return RedirectToAction("Index");
        }
    }

    /// <summary>
    /// Devamlı takip randevularını listeler
    /// </summary>
    public async Task<IActionResult> DevamliTakipRandevulari()
    {
        try
        {
            // Devamlı takip randevularını getir
            var randevular = await _randevuService.GetDevamliTakipRandevulariAsync();
            
            // ViewModel'e dönüştür
            var viewModel = new List<RandevuViewModel>();
            foreach (var r in randevular)
            {
                var renkKodu = await _renkAyarlariService.GetRandevuDurumuRenkAsync(r.RandevuDurumu);
                
                viewModel.Add(new RandevuViewModel
                {
                    Id = r.Id,
                    DanisanId = r.DanisanId ?? 0,
                    TerapistId = r.TerapistId,
                    UzmanlikAlaniKategorisiId = r.UzmanlikAlaniKategorisiId ?? 0,
                    Baslangic = r.Baslangic,
                    Bitis = r.Bitis,
                    Ucret = r.Ucret,
                    OdemeAlindi = r.OdemeAlindi,
                    Not = r.Not,
                    IptalNedeni = r.IptalNedeni,
                    DanisanAdi = r.Danisan?.AdSoyad ?? "Bilinmiyor",
                    RandevuTuru = r.RandevuTuru,
                    TerapistAdi = r.Terapist?.AdSoyad ?? "Bilinmiyor",
                    UzmanlikAlaniAdi = r.UzmanlikAlaniKategorisi?.Ad ?? "Bilinmiyor",
                    RandevuDurumuAdi = r.RandevuDurumu.GetDisplayName(),
                    RandevuDurumuRenk = renkKodu,
                    AktifMi = r.AktifMi,
                    GrupSeansiMi = r.GrupSeansiMi,
                    SureDakika = (int)(r.Bitis - r.Baslangic).TotalMinutes,
                    DegerlendirmeMi = r.RandevuTuru == RandevuTuru.Degerlendirme
                });
            }
            
            ViewBag.Title = "Devamlı Takip Randevuları";
            ViewBag.FilterType = "DevamliTakip";
            ViewData["Title"] = "🔄 Devamlı Takip Randevuları";
            ViewData["AktifMi"] = true;
            ViewData["AktifRandevuSayisi"] = viewModel.Count;
            ViewData["PasifRandevuSayisi"] = 0;
            
            return View("Index", viewModel);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Devamlı takip randevuları listelenirken hata");
            TempData["Error"] = "Devamlı takip randevuları listelenirken bir hata oluştu.";
            return RedirectToAction("Index");
        }
    }

    /// <summary>
    /// Randevu türü istatistiklerini getirir (API)
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetRandevuTuruIstatistikleri()
    {
        try
        {
            var istatistikler = await _randevuService.GetRandevuTuruIstatistikleriAsync();
            return Json(new { success = true, data = istatistikler });
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Randevu türü istatistikleri alınırken hata");
            return Json(new { success = false, message = "İstatistikler alınırken bir hata oluştu." });
        }
    }

    #endregion

    #region 🔁 Tekrarlayan Randevu Yönetimi

    /// <summary>
    /// Tekrarlayan randevu serisini getirir
    /// </summary>
    [HttpGet]
    [Authorize(Roles = "Admin,Yetkili,Terapist")]
    public async Task<IActionResult> GetTekrarlayanRandevuSerisi(Guid grupId)
    {
        try
        {
            var randevular = await _tekrarlayanRandevuService.GetTekrarlayanRandevuSerisiAsync(grupId);
            
            if (!randevular.Any())
            {
                return Json(new { success = false, message = "Tekrarlayan randevu serisi bulunamadı." });
            }

            var randevuListesi = randevular.Select(r => new
            {
                r.Id,
                DanisanAdi = r.Danisan?.AdSoyad ?? "Bilinmeyen",
                TerapistAdi = r.Terapist?.AdSoyad ?? "Bilinmeyen",
                Baslangic = r.Baslangic.ToString("dd.MM.yyyy HH:mm"),
                Bitis = r.Bitis.ToString("dd.MM.yyyy HH:mm"),
                SaatAraligi = $"{r.Baslangic:HH:mm} - {r.Bitis:HH:mm}",
                DurumText = r.RandevuDurumu.ToDisplayString(),
                DurumRengi = r.RandevuDurumu.GetRenkKodu(),
                r.TekrarSiraNo,
                r.TekrarSayisi,
                r.Ucret,
                r.Not
            }).ToList();

            return Json(new { success = true, randevular = randevuListesi });
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Tekrarlayan randevu serisi getirilirken hata oluştu. Grup ID: {GrupId}", grupId);
            return Json(new { success = false, message = "Tekrarlayan randevu serisi getirilirken bir hata oluştu." });
        }
    }

    /// <summary>
    /// Tekrarlayan randevu serisini siler
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Yetkili")]
    public async Task<IActionResult> DeleteTekrarlayanRandevuSerisi(Guid grupId)
    {
        try
        {
            var (basarili, mesaj) = await _tekrarlayanRandevuService.DeleteTekrarlayanRandevuSerisiAsync(grupId);
            
            if (basarili)
            {
                // Cache temizle
                InvalidateCache();
                await _cacheService.InvalidateRandevuCacheAsync();
                
                // SignalR ile bildirim gönder
                await _hubContext.Clients.All.SendAsync("TekrarlayanRandevuSerisiSilindi", grupId);
            }

            return Json(new { success = basarili, message = mesaj });
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Tekrarlayan randevu serisi silinirken hata oluştu. Grup ID: {GrupId}", grupId);
            return Json(new { success = false, message = "Tekrarlayan randevu serisi silinirken bir hata oluştu." });
        }
    }

    /// <summary>
    /// Tekrarlayan randevu serisini günceller
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Yetkili")]
    public async Task<IActionResult> UpdateTekrarlayanRandevuSerisi(Guid grupId, [FromBody] RandevuViewModel model)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                return Json(new { success = false, message = "Geçersiz form verisi.", errors = errors });
            }

            var (basarili, mesaj) = await _tekrarlayanRandevuService.UpdateTekrarlayanRandevuSerisiAsync(grupId, model);
            
            if (basarili)
            {
                // Cache temizle
                InvalidateCache();
                await _cacheService.InvalidateRandevuCacheAsync();
                
                // SignalR ile bildirim gönder
                await _hubContext.Clients.All.SendAsync("TekrarlayanRandevuSerisiGuncellendi", grupId);
            }

            return Json(new { success = basarili, message = mesaj });
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Tekrarlayan randevu serisi güncellenirken hata oluştu. Grup ID: {GrupId}", grupId);
            return Json(new { success = false, message = "Tekrarlayan randevu serisi güncellenirken bir hata oluştu." });
        }
    }

    /// <summary>
    /// Gelecekteki tekrarlayan randevuları günceller
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Yetkili")]
    public async Task<IActionResult> UpdateFutureTekrarlayanRandevular(Guid grupId, [FromBody] RandevuViewModel model)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                return Json(new { success = false, message = "Geçersiz form verisi.", errors = errors });
            }

            var (basarili, mesaj) = await _tekrarlayanRandevuService.UpdateFutureTekrarlayanRandevularAsync(grupId, model);
            
            if (basarili)
            {
                // Cache temizle
                InvalidateCache();
                await _cacheService.InvalidateRandevuCacheAsync();
                
                // SignalR ile bildirim gönder
                await _hubContext.Clients.All.SendAsync("TekrarlayanRandevuSerisiGuncellendi", grupId);
            }

            return Json(new { success = basarili, message = mesaj });
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Gelecekteki tekrarlayan randevular güncellenirken hata oluştu. Grup ID: {GrupId}", grupId);
            return Json(new { success = false, message = "Gelecekteki tekrarlayan randevular güncellenirken bir hata oluştu." });
        }
    }

    /// <summary>
    /// Gelecekteki tekrarlayan randevuları iptal eder
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Yetkili")]
    public async Task<IActionResult> CancelFutureTekrarlayanRandevular(Guid grupId, [FromBody] CancelFutureTekrarlayanRequest request)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.IptalNedeni))
            {
                return Json(new { success = false, message = "İptal nedeni zorunludur." });
            }

            var (basarili, mesaj) = await _tekrarlayanRandevuService.CancelFutureTekrarlayanRandevularAsync(grupId, request.IptalNedeni);
            
            if (basarili)
            {
                // Cache temizle
                InvalidateCache();
                await _cacheService.InvalidateRandevuCacheAsync();
                
                // SignalR ile bildirim gönder
                await _hubContext.Clients.All.SendAsync("TekrarlayanRandevuSerisiGuncellendi", grupId);
            }

            return Json(new { success = basarili, message = mesaj });
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Gelecekteki tekrarlayan randevular iptal edilirken hata oluştu. Grup ID: {GrupId}", grupId);
            return Json(new { success = false, message = "Gelecekteki tekrarlayan randevular iptal edilirken bir hata oluştu." });
        }
    }

    /// <summary>
    /// Tekrarlayan randevu istatistiklerini getirir
    /// </summary>
    [HttpGet]
    [Authorize(Roles = "Admin,Yetkili")]
    public async Task<IActionResult> GetTekrarlayanRandevuIstatistikleri()
    {
        try
        {
            var istatistikler = await _tekrarlayanRandevuService.GetTekrarlayanRandevuIstatistikleriAsync();
            return Json(new { success = true, data = istatistikler });
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Tekrarlayan randevu istatistikleri alınırken hata");
            return Json(new { success = false, message = "İstatistikler alınırken bir hata oluştu." });
        }
    }

    /// <summary>
    /// Tekrarlayan randevu serisinin durumunu kontrol eder
    /// </summary>
    [HttpGet]
    [Authorize(Roles = "Admin,Yetkili,Terapist")]
    public async Task<IActionResult> GetTekrarlayanRandevuSerisiDurumu(Guid grupId)
    {
        try
        {
            var (tamamlandi, tamamlananSayisi, toplamSayisi) = await _tekrarlayanRandevuService.GetTekrarlayanRandevuSerisiDurumuAsync(grupId);
            
            return Json(new { 
                success = true, 
                tamamlandi = tamamlandi,
                tamamlananSayisi = tamamlananSayisi,
                toplamSayisi = toplamSayisi,
                yuzde = toplamSayisi > 0 ? (int)((double)tamamlananSayisi / toplamSayisi * 100) : 0
            });
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Tekrarlayan randevu serisi durumu kontrol edilirken hata. Grup ID: {GrupId}", grupId);
            return Json(new { success = false, message = "Seri durumu kontrol edilirken bir hata oluştu." });
        }
    }

    #endregion
}
