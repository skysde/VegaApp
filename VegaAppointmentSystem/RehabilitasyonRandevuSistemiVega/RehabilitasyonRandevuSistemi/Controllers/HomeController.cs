using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RehabilitasyonRandevuSistemi.Models;
using RehabilitasyonRandevuSistemi.Models.ViewModels;
using RehabilitasyonRandevuSistemi.Services;
using RehabilitasyonRandevuSistemi.Data;
using RehabilitasyonRandevuSistemi.Controllers.Helpers;
using System.Security.Claims;
using RehabilitasyonRandevuSistemi.Extensions;
using RehabilitasyonRandevuSistemi.Models.Enums;

namespace RehabilitasyonRandevuSistemi.Controllers;

/// <summary>
/// 🏠 Ana sayfa ve takvim görünümleri
/// </summary>
public class HomeController : BaseController
{
    private readonly IRandevuService _randevuService;
    private readonly IKullaniciService _kullaniciService;
    private readonly ApplicationDbContext _context;
    private readonly IRenkAyarlariService _renkAyarlariService;

    public HomeController(
        IRandevuService randevuService,
        IKullaniciService kullaniciService,
        ApplicationDbContext context,
        IRenkAyarlariService renkAyarlariService,
        ILogger<HomeController> logger) : base(logger)
    {
        _randevuService = randevuService;
        _kullaniciService = kullaniciService;
        _context = context;
        _renkAyarlariService = renkAyarlariService;
    }

    /// <summary>
    /// 🏠 Ana sayfa - Takvim görünümleri (Günlük, Haftalık)
    /// </summary>
    [ResponseCache(Duration = 1800, Location = ResponseCacheLocation.Any)] // 30 dakika cache
    public async Task<IActionResult> Index(string? gorunum = "gunluk", DateTime? tarih = null)
    {
        try
        {
            var userId = GetCurrentUserId();
            var userRole = GetCurrentUserRole();
            var selectedDate = tarih ?? DateTime.Today;

            object model;
            string title;

            switch (gorunum?.ToLower())
            {
                case "haftalik":
                    var haftaBaslangici = selectedDate.AddDays(-(int)selectedDate.DayOfWeek + 1);
                    var haftaBitisi = haftaBaslangici.AddDays(6);
                    model = await GetHaftalikTakvimModel(haftaBaslangici, haftaBitisi, userId, userRole);
                    title = $"📅 {haftaBaslangici:dd MMM} - {haftaBitisi:dd MMM yyyy}";
                    ViewData["AktifGorunum"] = "haftalik";
                    break;

                default: // gunluk
                    var gunlukVeriler = await _randevuService.GetGunlukAnasayfaAsync(selectedDate, userId, userRole);
                    var kullaniciStats = await _kullaniciService.GetKullaniciIstatistikleriAsync(userId, userRole);
                    var randevuTuruStats = await _randevuService.GetRandevuTuruIstatistikleriAsync();
                    model = gunlukVeriler;
                    title = $"📅 {selectedDate:dd MMMM yyyy}";
                    ViewData["AktifGorunum"] = "gunluk";
                    ViewData["KullaniciStats"] = kullaniciStats;
                    ViewData["RandevuTuruStats"] = randevuTuruStats;
                    break;
            }

            ViewData["Title"] = title;
            ViewData["SecilenTarih"] = selectedDate;
            ViewData["Gorunum"] = gorunum;

            return View(model);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Ana sayfa yüklenirken hata oluştu");
            return View("Error");
        }
    }



    /// <summary>
    /// 👤 Dashboard için danışan listesi API
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetDanisanlar()
    {
        return await CommonApiHelper.GetDanisanlarAsync(_context, Logger);
    }

    /// <summary>
    /// 👨‍⚕️ Dashboard için terapist listesi API
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetTerapistler()
    {
        return await CommonApiHelper.GetTerapistlerAsync(_context, Logger);
    }


    /// <summary>
    /// 📅 Takvim verilerini getiren API (AJAX için)
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetTakvimData(DateTime? tarih = null)
    {
        try
        {
            var selectedDate = tarih ?? DateTime.Today;
            var userId = GetCurrentUserId();
            var userRole = GetCurrentUserRole();

            // Günlük takvim verilerini al
            var gunlukVeriler = await _randevuService.GetGunlukAnasayfaAsync(selectedDate, userId, userRole);

            // JSON formatında döndür
            var response = new
            {
                success = true,
                data = new
                {
                    secilenTarih = gunlukVeriler.SecilenTarih.ToString("yyyy-MM-dd"),
                    tarihEtiketi = gunlukVeriler.TarihEtiketi,
                    saatSlotlari = gunlukVeriler.SaatSlotlari,
                    terapistProgramlari = gunlukVeriler.TerapistProgramlari.Select(tp => new
                    {
                        terapistId = tp.TerapistId,
                        terapistAdi = tp.TerapistAdi,
                        calismaSaatleri = tp.CalismaSaatleri,
                        toplamRandevuSayisi = tp.ToplamRandevuSayisi,
                        toplamGelir = tp.ToplamGelir,
                        randevular = tp.Randevular.Select(r => new
                        {
                            id = r.Id,
                            danisanAdi = r.DanisanAdi,
                            uzmanlikAlani = r.UzmanlikAlaniKategorisi ?? "",
                            saatAraligi = r.SaatAraligi,
                            sureDakika = r.SureDakika,
                            durum = r.DurumAdi,
                            durumRengi = r.DurumRengi,
                            grupSeansiMi = r.GrupSeansiMi,
                            grupKatilimciSayisi = r.GrupKatilimciSayisi,
                            baslangicSaat = r.Baslangic.ToString("HH:mm"),
                            bitisSaat = r.Bitis.ToString("HH:mm")
                        }).ToList()
                    }).ToList()
                }
            };

            return Json(response);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Takvim verileri yüklenirken hata oluştu");
            return Json(new { success = false, message = "Takvim verileri yüklenemedi." });
        }
    }

    /// <summary>
    /// 📅 Danışanın randevularını getiren API
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetDanisanRandevulari(int danisanId)
    {
        try
        {
            var randevular = await _context.Randevular
                .Where(r => r.DanisanId == danisanId && r.AktifMi)
                .OrderByDescending(r => r.Baslangic)
                .Select(r => new
                {
                    id = r.Id,
                    tarih = r.Baslangic.ToString("dd.MM.yyyy"),
                    saat = r.Baslangic.ToString("HH:mm"),
                    ucret = r.Ucret != null ? r.Ucret.Value : 0,
                    odemeAlindi = r.OdemeAlindi,
                    durum = r.RandevuDurumu.GetDisplayName()
                })
                .ToListAsync();

            return Json(randevular);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "❌ Danışan randevuları API'si hatası: {DanisanId}", danisanId);
            return Json(new List<object>());
        }
    }

    /// <summary>
    /// 👨‍⚕️ Terapist özet verilerini getiren API
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetTerapistOzet()
    {
        try
        {
            var currentUserId = GetCurrentUserId();
            var currentTerapist = await _context.Terapistler
                .FirstOrDefaultAsync(t => t.KullaniciId == currentUserId.ToString());

            if (currentTerapist == null)
            {
                return Json(new { success = false, message = "Terapist bulunamadı." });
            }

            var bugun = DateTime.Today;
            var buHaftaBaslangici = bugun.AddDays(-(int)bugun.DayOfWeek);
            var buHaftaBitisi = buHaftaBaslangici.AddDays(6);

            // Bugünkü randevularım
            var bugunRandevularim = await _context.Randevular
                .Where(r => r.TerapistId == currentTerapist.Id && r.AktifMi && 
                           r.Baslangic.Date == bugun)
                .CountAsync();

            // Bu hafta randevularım
            var buHaftaRandevularim = await _context.Randevular
                .Where(r => r.TerapistId == currentTerapist.Id && r.AktifMi && 
                           r.Baslangic >= buHaftaBaslangici && r.Baslangic <= buHaftaBitisi)
                .CountAsync();

            // Toplam seans notum
            var toplamSeansNotum = await _context.SeansNotlari
                .Where(sn => sn.TerapistId == currentTerapist.Id && sn.AktifMi)
                .CountAsync();

            // Bekleyen notlarım (bugünkü randevular için henüz not yazılmamış olanlar)
            var bugunRandevularimIds = await _context.Randevular
                .Where(r => r.TerapistId == currentTerapist.Id && r.AktifMi && 
                           r.Baslangic.Date == bugun)
                .Select(r => r.Id)
                .ToListAsync();

            var yazilmisNotlar = await _context.SeansNotlari
                .Where(sn => sn.TerapistId == currentTerapist.Id && sn.AktifMi && 
                            bugunRandevularimIds.Contains(sn.RandevuId))
                .Select(sn => sn.RandevuId)
                .ToListAsync();

            var bekleyenNotlarim = bugunRandevularimIds.Count - yazilmisNotlar.Count;

            var ozet = new
            {
                bugunRandevularim = bugunRandevularim,
                buHaftaRandevularim = buHaftaRandevularim,
                toplamSeansNotum = toplamSeansNotum,
                bekleyenNotlarim = bekleyenNotlarim
            };

            return Json(new { success = true, data = ozet });
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "❌ Terapist özet API'si hatası");
            return Json(new { success = false, message = "Terapist özeti alınırken hata oluştu." });
        }
    }

    /// <summary>
    /// 🔍 Global arama
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GlobalSearch(string q)
    {
        try
        {
            // Input validation
            if (string.IsNullOrWhiteSpace(q) || q.Length < 2)
            {
                return Json(new { success = false, message = "Arama terimi en az 2 karakter olmalıdır." });
            }

            // SQL injection koruması - sadece alfanumerik karakterler
            if (!System.Text.RegularExpressions.Regex.IsMatch(q, @"^[a-zA-ZğüşıöçĞÜŞİÖÇ0-9\s]+$"))
            {
                return Json(new { success = false, message = "Arama teriminde sadece harf, rakam ve boşluk kullanabilirsiniz." });
            }

            var searchTerm = q.Trim();
            var results = new List<object>();

            // Bugünkü randevular
            var todayResults = await SearchTodayAppointments();
            if (todayResults.Any())
            {
                results.Add(new { category = "Bugünkü Randevular", items = todayResults });
            }

            // Bu haftaki randevular
            var weekResults = await SearchThisWeekAppointments();
            if (weekResults.Any())
            {
                results.Add(new { category = "Bu Haftaki Randevular", items = weekResults });
            }

            // Aktif öğeler
            var activeResults = await SearchActiveItems();
            if (activeResults.Any())
            {
                results.Add(new { category = "Aktif Öğeler", items = activeResults });
            }

            // Bekleyen öğeler
            var pendingResults = await SearchPendingItems();
            if (pendingResults.Any())
            {
                results.Add(new { category = "Bekleyen Öğeler", items = pendingResults });
            }

            // İptal edilen öğeler
            var cancelledResults = await SearchCancelledItems();
            if (cancelledResults.Any())
            {
                results.Add(new { category = "İptal Edilen Öğeler", items = cancelledResults });
            }

            return Json(new { success = true, data = results });
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Global arama sırasında hata oluştu: {SearchTerm}", q);
            return Json(new { success = false, message = "Arama sırasında bir hata oluştu." });
        }
    }

    /// <summary>
    /// 📅 Bugünkü randevuları ara
    /// </summary>
    private async Task<List<object>> SearchTodayAppointments()
    {
        var bugun = DateTime.Today;
        var randevular = await _context.Randevular
            .Include(r => r.Danisan)
            .Include(r => r.Terapist)
            // SeansTipi kaldırıldı - artık Terapist.UzmanlikAlani kullanılıyor
            .Where(r => r.AktifMi && r.Baslangic.Date == bugun)
            .Take(10)
            .Select(r => new
            {
                type = "randevu",
                id = r.Id,
                danisanAdi = r.Danisan!.AdSoyad,
                terapistAdi = r.Terapist!.AdSoyad,
                uzmanlikAlani = r.UzmanlikAlaniKategorisi != null ? r.UzmanlikAlaniKategorisi.Ad : "",
                baslangic = r.Baslangic,
                url = "/Randevu/Detay/" + r.Id,
                category = "Bugünkü Randevu"
            })
            .ToListAsync();

        return randevular.Select(r => new
        {
            type = r.type,
            id = r.id,
            title = $"{r.danisanAdi ?? "Grup Seansı"} - {r.terapistAdi ?? "Bilinmiyor"}",
            subtitle = $"{r.baslangic:HH:mm} - {r.uzmanlikAlani ?? "Bilinmiyor"}",
            url = r.url,
            category = r.category
        }).Cast<object>().ToList();
    }

    /// <summary>
    /// 📅 Bu haftaki randevuları ara
    /// </summary>
    private async Task<List<object>> SearchThisWeekAppointments()
    {
        var bugun = DateTime.Today;
        var haftaBaslangici = bugun.AddDays(-(int)bugun.DayOfWeek);
        var haftaBitisi = haftaBaslangici.AddDays(6);

        var randevular = await _context.Randevular
            .Include(r => r.Danisan)
            .Include(r => r.Terapist)
            .Include(r => r.UzmanlikAlaniKategorisi) // UzmanlikAlaniKategorisi eklendi
            .Where(r => r.AktifMi && r.Baslangic >= haftaBaslangici && r.Baslangic <= haftaBitisi)
            .Take(10)
            .Select(r => new
            {
                type = "randevu",
                id = r.Id,
                danisanAdi = r.Danisan!.AdSoyad,
                terapistAdi = r.Terapist!.AdSoyad,
                uzmanlikAlani = r.UzmanlikAlaniKategorisi != null ? r.UzmanlikAlaniKategorisi.Ad : "",
                baslangic = r.Baslangic,
                url = "/Randevu/Detay/" + r.Id,
                category = "Bu Haftaki Randevu"
            })
            .AsNoTracking() // Read-only için performans optimizasyonu
            .ToListAsync();

        return randevular.Select(r => new
        {
            type = r.type,
            id = r.id,
            title = $"{r.danisanAdi ?? "Grup Seansı"} - {r.terapistAdi ?? "Bilinmiyor"}",
            subtitle = $"{r.baslangic:dd.MM HH:mm} - {r.uzmanlikAlani ?? "Bilinmiyor"}",
            url = r.url,
            category = r.category
        }).Cast<object>().ToList();
    }

    /// <summary>
    /// ✅ Aktif öğeleri ara
    /// </summary>
    private async Task<List<object>> SearchActiveItems()
    {
        var results = new List<object>();

        // Aktif danışanlar
        var aktifDanisanlar = await _context.Danisanlar
            .Where(d => d.AktifMi)
            .Take(5)
            .Select(d => new
            {
                type = "danisan",
                id = d.Id,
                title = d.AdSoyad,
                subtitle = "Aktif Danışan",
                url = $"/Danisan/Detay/{d.Id}",
                category = "Aktif Danışan"
            })
            .ToListAsync();

        results.AddRange(aktifDanisanlar);

        // Aktif terapistler
        var aktifTerapistler = await _context.Terapistler
            .Where(t => t.AktifMi)
            .Take(5)
            .Select(t => new
            {
                type = "terapist",
                id = t.Id,
                title = t.AdSoyad,
                subtitle = "Aktif Terapist",
                url = $"/Terapist/Detay/{t.Id}",
                category = "Aktif Terapist"
            })
            .ToListAsync();

        results.AddRange(aktifTerapistler);

        return results;
    }

    /// <summary>
    /// ⏳ Bekleyen öğeleri ara
    /// </summary>
    private async Task<List<object>> SearchPendingItems()
    {
        var results = new List<object>();

        // Bekleyen randevular
        var bekleyenRandevular = await _context.Randevular
            .Include(r => r.Danisan)
            .Include(r => r.Terapist)
            .Where(r => r.AktifMi)
            .Take(10)
            .Select(r => new
            {
                type = "randevu",
                id = r.Id,
                danisanAdi = r.Danisan!.AdSoyad,
                terapistAdi = r.Terapist!.AdSoyad,
                baslangic = r.Baslangic,
                url = "/Randevu/Detay/" + r.Id,
                category = "Bekleyen Randevu"
            })
            .ToListAsync();

        var bekleyenSonuclar = bekleyenRandevular.Select(r => new
        {
            type = r.type,
            id = r.id,
            title = $"{r.danisanAdi ?? "Grup Seansı"} - {r.terapistAdi ?? "Bilinmiyor"}",
            subtitle = $"{r.baslangic:dd.MM.yyyy HH:mm} - Bekleyen",
            url = r.url,
            category = r.category
        }).Cast<object>().ToList();

        results.AddRange(bekleyenSonuclar);

        return results;
    }

    /// <summary>
    /// ❌ İptal edilen öğeleri ara
    /// </summary>
    private async Task<List<object>> SearchCancelledItems()
    {
        var results = new List<object>();

        // İptal edilen randevular
        var iptalRandevular = await _context.Randevular
            .Include(r => r.Danisan)
            .Include(r => r.Terapist)
            .Where(r => r.AktifMi && r.RandevuDurumu == Models.Enums.RandevuDurumu.Iptal)
            .Take(10)
            .Select(r => new
            {
                type = "randevu",
                id = r.Id,
                danisanAdi = r.Danisan!.AdSoyad,
                terapistAdi = r.Terapist!.AdSoyad,
                baslangic = r.Baslangic,
                url = "/Randevu/Detay/" + r.Id,
                category = "İptal Randevu"
            })
            .ToListAsync();

        var iptalSonuclar = iptalRandevular.Select(r => new
        {
            type = r.type,
            id = r.id,
            title = $"{r.danisanAdi ?? "Grup Seansı"} - {r.terapistAdi ?? "Bilinmiyor"}",
            subtitle = $"{r.baslangic:dd.MM.yyyy HH:mm} - İptal",
            url = r.url,
            category = r.category
        }).Cast<object>().ToList();

        results.AddRange(iptalSonuclar);

        return results;
    }

    /// <summary>
    /// ❌ Sistem hatası olduğunda gösterilen sayfa.
    /// </summary>
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel
        {
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
        });
    }

    /// <summary>
    /// 📄 HTTP durum kodları için özel sayfa.
    /// </summary>
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public new IActionResult StatusCode(int code)
    {
        return View(code);
    }

    /// <summary>
    /// 📅 Haftalık takvim modelini oluştur
    /// </summary>
    private async Task<HaftalikTakvimViewModel> GetHaftalikTakvimModel(DateTime haftaBaslangici, DateTime haftaBitisi, int? userId, string? userRole)
    {
        // 🚀 Optimized Query: Where clause'ları önce uygula, sonra Include
        var randevular = await _context.Randevular
            .Where(r => r.Baslangic.Date >= haftaBaslangici.Date && 
                       r.Baslangic.Date <= haftaBitisi.Date && 
                       r.AktifMi)
            .Include(r => r.Danisan)
            .Include(r => r.Terapist)
            .Include(r => r.UzmanlikAlaniKategorisi)
            .Include(r => r.GrupKatilimcilar)
                .ThenInclude(gk => gk.Danisan)
            .AsNoTracking() // Read-only için performans optimizasyonu
            .ToListAsync();

        // Rol bazlı filtreleme
        if (userRole == "Terapist" && userId.HasValue)
        {
            randevular = randevular.Where(r => r.TerapistId == userId).ToList();
        }

        // Terapistleri getir
        var terapistler = await _context.Terapistler
            .Include(t => t.UzmanlikAlaniKategorisi)
            .Where(t => t.AktifMi)
            .ToListAsync();

        if (userRole == "Terapist" && userId.HasValue)
        {
            terapistler = terapistler.Where(t => t.Id == userId).ToList();
        }

        // Haftalık günleri oluştur
        var haftalikGunler = new List<GunlukTakvimViewModel>();
        for (int i = 0; i < 7; i++)
        {
            var gunTarihi = haftaBaslangici.AddDays(i);
            var gunRandevulari = randevular.Where(r => r.Baslangic.Date == gunTarihi.Date).ToList();

            var gunlukModel = new GunlukTakvimViewModel
            {
                SecilenTarih = gunTarihi,
                TarihEtiketi = gunTarihi.ToString("dddd, dd MMMM yyyy"),
                OncekiGun = gunTarihi.AddDays(-1),
                SonrakiGun = gunTarihi.AddDays(1),
                TerapistProgramlari = await GetTerapistProgramlari(gunTarihi, terapistler, gunRandevulari),
                SaatSlotlari = GetSaatSlotlari(),
                DashboardOzet = await GetDashboardOzetStatisticsAsync()
            };

            haftalikGunler.Add(gunlukModel);
        }

        return new HaftalikTakvimViewModel
        {
            HaftaBaslangici = haftaBaslangici,
            HaftaBitisi = haftaBitisi,
            HaftalikGunler = haftalikGunler,
            ToplamRandevuSayisi = randevular.Count,
            ToplamGelir = randevular.Sum(r => r.Ucret ?? 0),
            OncekiHafta = haftaBaslangici.AddDays(-7),
            SonrakiHafta = haftaBaslangici.AddDays(7)
        };
    }


    /// <summary>
    /// 👨‍⚕️ Terapist programlarını oluştur
    /// </summary>
    private async Task<List<TerapistGunlukProgramViewModel>> GetTerapistProgramlari(DateTime tarih, List<Models.Terapist> terapistler, List<Models.Randevu> randevular)
    {
        var terapistProgramlari = new List<TerapistGunlukProgramViewModel>();

        foreach (var terapist in terapistler)
        {
            var terapistRandevulari = randevular.Where(r => r.TerapistId == terapist.Id).ToList();

            var randevuKartlari = new List<RandevuKartViewModel>();
            foreach (var r in terapistRandevulari)
            {
                // 🎨 Renk atama mantığı: Sadece değerlendirme danışanları özel renk alsın
                string renk;
                if (r.RandevuTuru == RandevuTuru.Degerlendirme)
                {
                    // Değerlendirme randevuları için özel renk
                    renk = await _renkAyarlariService.GetRandevuTuruRenkAsync(RandevuTuru.Degerlendirme);
                }
                else
                {
                    // Devamlı danışanlar ve diğerleri randevu durumuna göre renk alsın
                    renk = await _renkAyarlariService.GetRandevuDurumuRenkAsync(r.RandevuDurumu);
                }
                
                randevuKartlari.Add(new RandevuKartViewModel
                {
                    Id = r.Id,
                    DanisanAdi = r.Danisan?.AdSoyad ?? "Grup Seansı",
                    TerapistAdi = r.Terapist?.AdSoyad ?? "",
                    UzmanlikAlani = r.UzmanlikAlaniKategorisi != null ? r.UzmanlikAlaniKategorisi.Ad : "",
                    Baslangic = r.Baslangic,
                    Bitis = r.Bitis,
                    DurumAdi = r.RandevuDurumu.GetDisplayName(),
                    DurumRengi = renk,
                    Ucret = r.Ucret ?? 0,
                    OdemeAlindi = r.OdemeAlindi,
                    Not = r.Not ?? "",
                    GrupKatilimciSayisi = r.GrupKatilimciSayisi,
                    SaatAraligi = $"{r.Baslangic:HH:mm} - {r.Bitis:HH:mm}",
                    UcretText = r.Ucret?.ToString("C") ?? "0 ₺",
                    GrupSeansiMi = r.GrupSeansiMi,
                    SureDakika = (int)(r.Bitis - r.Baslangic).TotalMinutes,
                    GrupKatilimciIsimleri = r.GrupSeansiMi ? 
                        r.GrupKatilimcilar.Select(gk => gk.Danisan?.AdSoyad ?? "Bilinmeyen").ToList() : 
                        new List<string>(),
                    RandevuDurumu = r.RandevuDurumu,
                    RandevuTuru = r.RandevuTuru
                });
            }

            terapistProgramlari.Add(new TerapistGunlukProgramViewModel
            {
                TerapistId = terapist.Id,
                TerapistAdi = terapist.AdSoyad,
                UzmanlikAlani = terapist.UzmanlikAlaniKategorisi?.Ad ?? "",
                Randevular = randevuKartlari,
                ToplamRandevuSayisi = randevuKartlari.Count,
                ToplamGelir = randevuKartlari.Sum(r => r.Ucret),
                CalismaSaatleri = new List<string> { "08:00-20:00" }
            });
        }

        return terapistProgramlari;
    }

    /// <summary>
    /// ⏰ Saat slotlarını oluştur
    /// </summary>
    private List<string> GetSaatSlotlari()
    {
        var saatSlotlari = new List<string>();
        for (int saat = 8; saat <= 20; saat++)
        {
            saatSlotlari.Add($"{saat:00}:00");
        }
        return saatSlotlari;
    }

    /// <summary>
    /// 📊 Dashboard istatistiklerini hesapla
    /// </summary>
    private async Task<DashboardOzetViewModel> GetDashboardOzetStatisticsAsync()
    {
        try
        {
            var bugun = DateTime.Today;
            var buAyBaslangici = new DateTime(bugun.Year, bugun.Month, 1);
            var buAyBitisi = buAyBaslangici.AddMonths(1).AddDays(-1);
            var buHaftaBaslangici = bugun.AddDays(-(int)bugun.DayOfWeek);
            var buHaftaBitisi = buHaftaBaslangici.AddDays(6);

            // Danışan istatistikleri
            var toplamDanisan = await _context.Danisanlar
                .CountAsync(d => d.AktifMi && !d.KurumdanAyrildiMi);

            var aktifDanisan = await _context.Danisanlar
                .CountAsync(d => d.AktifMi && !d.KurumdanAyrildiMi);

            // 🆕 Değerlendirme danışanları istatistikleri
            var degerlendirmeDanisanSayisi = await _context.Danisanlar
                .CountAsync(d => d.AktifMi && !d.KurumdanAyrildiMi && d.VarsayilanRandevuTuru == RandevuTuru.Degerlendirme);

            var devamliDanisanSayisi = await _context.Danisanlar
                .CountAsync(d => d.AktifMi && !d.KurumdanAyrildiMi && d.VarsayilanRandevuTuru == RandevuTuru.DevamliTakip);

            // Bu ay değerlendirme randevuları
            var buAyDegerlendirmeRandevuSayisi = await _context.Randevular
                .CountAsync(r => r.AktifMi && 
                                r.Baslangic >= buAyBaslangici && 
                                r.Baslangic <= buAyBitisi &&
                                r.RandevuTuru == RandevuTuru.Degerlendirme);

            var buAyDevamliDanisanRandevuSayisi = await _context.Randevular
                .CountAsync(r => r.AktifMi && 
                                r.Baslangic >= buAyBaslangici && 
                                r.Baslangic <= buAyBitisi &&
                                r.RandevuTuru == RandevuTuru.DevamliTakip);

            // Bu ay dönüştürme sayısı
            var degerlendirmeDanisanDonusturmeSayisi = await _context.Danisanlar
                .CountAsync(d => d.AktifMi && 
                                d.VarsayilanRandevuTuru == RandevuTuru.DevamliTakip &&
                                d.DevamliDanisanOlmaTarihi.HasValue &&
                                d.DevamliDanisanOlmaTarihi.Value >= buAyBaslangici &&
                                d.DevamliDanisanOlmaTarihi.Value <= buAyBitisi);

            // Randevu istatistikleri
            var bugunkuRandevuSayisi = await _context.Randevular
                .CountAsync(r => r.AktifMi && r.Baslangic.Date == bugun);

            var buHaftaRandevuSayisi = await _context.Randevular
                .CountAsync(r => r.AktifMi && r.Baslangic >= buHaftaBaslangici && r.Baslangic <= buHaftaBitisi);

            var buAyRandevuSayisi = await _context.Randevular
                .CountAsync(r => r.AktifMi && r.Baslangic >= buAyBaslangici && r.Baslangic <= buAyBitisi);

            // Finansal bilgiler
            var buAyGelir = await _context.Randevular
                .Where(r => r.AktifMi && r.Baslangic >= buAyBaslangici && r.Baslangic <= buAyBitisi)
                .SumAsync(r => r.Ucret ?? 0);

            var buHaftaGelir = await _context.Randevular
                .Where(r => r.AktifMi && r.Baslangic >= buHaftaBaslangici && r.Baslangic <= buHaftaBitisi)
                .SumAsync(r => r.Ucret ?? 0);

            return new DashboardOzetViewModel
            {
                // Danışan istatistikleri
                ToplamDanisan = toplamDanisan,
                AktifDanisanSayisi = aktifDanisan,
                
                // 🆕 Değerlendirme danışanları istatistikleri
                DegerlendirmeDanisanSayisi = degerlendirmeDanisanSayisi,
                DevamliDanisanSayisi = devamliDanisanSayisi,
                BuAyDegerlendirmeRandevuSayisi = buAyDegerlendirmeRandevuSayisi,
                BuAyDevamliDanisanRandevuSayisi = buAyDevamliDanisanRandevuSayisi,
                DegerlendirmeDanisanDonusturmeSayisi = degerlendirmeDanisanDonusturmeSayisi,
                
                // Randevu istatistikleri
                BugunkuRandevuSayisi = bugunkuRandevuSayisi,
                BuHaftaRandevu = buHaftaRandevuSayisi,
                BuAyRandevu = buAyRandevuSayisi,
                
                // Finansal bilgiler
                BuAyGelir = buAyGelir,
                BuHaftaGelir = buHaftaGelir,
                
                // Sistem durumu
                // GuncellemeZamani = DateTime.Now // Bu property DashboardOzetViewModel'de yok
            };
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Dashboard istatistikleri hesaplanırken hata oluştu");
            return new DashboardOzetViewModel();
        }
    }

    #region Terapist Dashboard

    /// <summary>
    /// 👨‍⚕️ Terapist dashboard sayfası
    /// </summary>
    [HttpGet]
    [Authorize(Roles = "Admin,Yetkili,Terapist")]
    public async Task<IActionResult> TerapistDashboard()
    {
        try
        {
            var kullaniciId = GetCurrentUserId();
            if (!kullaniciId.HasValue)
            {
                return RedirectToAction("Login", "Account");
            }

            // Terapist bilgilerini al
            var terapist = await _context.Terapistler
                .FirstOrDefaultAsync(t => t.KullaniciId == kullaniciId.ToString() && t.AktifMi);

            if (terapist == null)
            {
                return NotFound("Terapist bilgisi bulunamadı.");
            }

            var bugun = DateTime.Today;
            var haftaBaslangic = bugun.AddDays(-(int)bugun.DayOfWeek);
            var haftaBitis = haftaBaslangic.AddDays(6);

            // Bugünkü randevular
            var bugunkuRandevular = await _context.Randevular
                .Include(r => r.Danisan)
                .Include(r => r.UzmanlikAlaniKategorisi)
                .Where(r => r.TerapistId == terapist.Id && 
                           r.Baslangic.Date == bugun && 
                           r.AktifMi)
                .OrderBy(r => r.Baslangic)
                .Select(r => new TerapistRandevuViewModel
                {
                    Id = r.Id,
                    Baslangic = r.Baslangic,
                    Bitis = r.Bitis,
                    GrupSeansiMi = r.GrupSeansiMi,
                    DanisanAdi = r.Danisan != null ? r.Danisan.AdSoyad : "Bilinmiyor",
                    KatilimciSayisi = r.GrupSeansiMi ? r.GrupKatilimcilar.Count : 0,
                    UzmanlikAlaniAdi = r.UzmanlikAlaniKategorisi != null ? r.UzmanlikAlaniKategorisi.Ad : "Bilinmiyor",
                    RandevuDurumu = r.RandevuDurumu.ToString(),
                    Ucret = r.Ucret,
                    Not = r.Not
                })
                .ToListAsync();

            // Bu haftaki randevular
            var buHaftakiRandevular = await _context.Randevular
                .Include(r => r.Danisan)
                .Include(r => r.UzmanlikAlaniKategorisi)
                .Where(r => r.TerapistId == terapist.Id && 
                           r.Baslangic.Date >= haftaBaslangic && 
                           r.Baslangic.Date <= haftaBitis && 
                           r.AktifMi)
                .OrderBy(r => r.Baslangic)
                .Select(r => new TerapistRandevuViewModel
                {
                    Id = r.Id,
                    Baslangic = r.Baslangic,
                    Bitis = r.Bitis,
                    GrupSeansiMi = r.GrupSeansiMi,
                    DanisanAdi = r.Danisan != null ? r.Danisan.AdSoyad : "Bilinmiyor",
                    KatilimciSayisi = r.GrupSeansiMi ? r.GrupKatilimcilar.Count : 0,
                    UzmanlikAlaniAdi = r.UzmanlikAlaniKategorisi != null ? r.UzmanlikAlaniKategorisi.Ad : "Bilinmiyor",
                    RandevuDurumu = r.RandevuDurumu.ToString(),
                    Ucret = r.Ucret,
                    Not = r.Not
                })
                .ToListAsync();

            // İstatistikler
            var buHaftakiToplamRandevu = buHaftakiRandevular.Count;
            var buHaftakiTamamlananRandevu = buHaftakiRandevular.Count(r => r.RandevuDurumu == "Geldi");
            var buHaftakiGrupSeansi = buHaftakiRandevular.Count(r => r.GrupSeansiMi);
            var buHaftakiBireyselSeans = buHaftakiRandevular.Count(r => !r.GrupSeansiMi);
            var tamamlanmaOrani = buHaftakiToplamRandevu > 0 ? (decimal)buHaftakiTamamlananRandevu / buHaftakiToplamRandevu * 100 : 0;

            var buHaftakiToplamGelir = buHaftakiRandevular.Sum(r => r.Ucret ?? 0);
            var buHaftakiGrupSeansiGeliri = buHaftakiRandevular.Where(r => r.GrupSeansiMi).Sum(r => r.Ucret ?? 0);
            var buHaftakiBireyselSeansGeliri = buHaftakiRandevular.Where(r => !r.GrupSeansiMi).Sum(r => r.Ucret ?? 0);
            var ortalamaGunlukGelir = buHaftakiToplamGelir / 7;

            // Uzmanlık alanı dağılımı
            var uzmanlikAlaniDagilimi = buHaftakiRandevular
                .GroupBy(r => r.UzmanlikAlaniAdi)
                .Select(g => new UzmanlikAlaniDagilimViewModel
                {
                    UzmanlikAlani = g.Key,
                    RandevuSayisi = g.Count(),
                    Yuzde = buHaftakiToplamRandevu > 0 ? (decimal)g.Count() / buHaftakiToplamRandevu * 100 : 0,
                    Gelir = g.Sum(r => r.Ucret ?? 0)
                })
                .OrderByDescending(u => u.RandevuSayisi)
                .ToList();

            var model = new TerapistDashboardViewModel
            {
                TerapistAdi = terapist.AdSoyad,
                TerapistId = terapist.Id,
                BugunkuRandevular = bugunkuRandevular,
                BuHaftakiRandevular = buHaftakiRandevular,
                BuHaftakiToplamRandevu = buHaftakiToplamRandevu,
                BuHaftakiTamamlananRandevu = buHaftakiTamamlananRandevu,
                BuHaftakiGrupSeansi = buHaftakiGrupSeansi,
                BuHaftakiBireyselSeans = buHaftakiBireyselSeans,
                TamamlanmaOrani = tamamlanmaOrani,
                BuHaftakiToplamGelir = buHaftakiToplamGelir,
                BuHaftakiGrupSeansiGeliri = buHaftakiGrupSeansiGeliri,
                BuHaftakiBireyselSeansGeliri = buHaftakiBireyselSeansGeliri,
                OrtalamaGunlukGelir = ortalamaGunlukGelir,
                UzmanlikAlaniDagilimi = uzmanlikAlaniDagilimi
            };

            return View(model);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Terapist dashboard yüklenirken hata oluştu");
            return View("Error");
        }
    }


    /// <summary>
    /// 🎨 Durum rengi al
    /// </summary>
    private string GetDurumRengi(Models.Enums.RandevuDurumu durum)
    {
        return durum switch
        {
            Models.Enums.RandevuDurumu.Planlandi => "#ffc107",
            Models.Enums.RandevuDurumu.Geldi => "#28a745",
            Models.Enums.RandevuDurumu.Gelmedi => "#dc3545",
            Models.Enums.RandevuDurumu.Iptal => "#6c757d",
            _ => "#17a2b8"
        };
    }

    #endregion
}
