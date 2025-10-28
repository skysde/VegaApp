using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RehabilitasyonRandevuSistemi.Data;
using RehabilitasyonRandevuSistemi.Models;
using RehabilitasyonRandevuSistemi.Models.Enums;
using RehabilitasyonRandevuSistemi.Models.ViewModels;
using RehabilitasyonRandevuSistemi.Services;
using RehabilitasyonRandevuSistemi.Controllers.Helpers;
using RehabilitasyonRandevuSistemi.Extensions;

namespace RehabilitasyonRandevuSistemi.Controllers;

/// <summary>
/// 📅 Takvim işlemleri için API controller
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin,Yetkili,Terapist")]
public class TakvimApiController : BaseController
{
    private readonly ApplicationDbContext _context;
    private readonly IRandevuService _randevuService;
    private readonly IRenkAyarlariService _renkAyarlariService;

    public TakvimApiController(
        ApplicationDbContext context,
        IRandevuService randevuService,
        IRenkAyarlariService renkAyarlariService,
        ILogger<TakvimApiController> logger)
        : base(logger)
    {
        _context = context;
        _randevuService = randevuService;
        _renkAyarlariService = renkAyarlariService;
    }

    /// <summary>
    /// 👥 Danışanları getirir
    /// </summary>
    [HttpGet("danisanlar")]
    public async Task<IActionResult> GetDanisanlar()
    {
        return await CommonApiHelper.GetDanisanlarDetayAsync(_context, Logger);
    }

    /// <summary>
    /// 👨‍⚕️ Terapistleri getirir
    /// </summary>
    [HttpGet("terapistler")]
    public async Task<IActionResult> GetTerapistler()
    {
        return await CommonApiHelper.GetTerapistlerDetayAsync(_context, Logger);
    }


    /// <summary>
    /// 🕐 Slot önerilerini getirir
    /// </summary>
    [HttpGet("slot-onerileri")]
    [Authorize(Roles = "Admin,Yetkili,Terapist")]
    public async Task<IActionResult> GetSlotOnerileri(string tarih, string saat)
    {
        try
        {
            if (!DateTime.TryParse(tarih, out var tarihDate) || !TimeSpan.TryParse(saat, out var saatTime))
            {
                return Json(new { success = false, message = "Geçersiz tarih veya saat formatı." });
            }

            var baslangic = tarihDate.Date.Add(saatTime);
            var oneriler = new List<object>();

            // 15, 30, 45 dakika sonrası için öneriler
            for (int i = 15; i <= 120; i += 15)
            {
                var oneriBaslangic = baslangic.AddMinutes(i);
                var oneriBitis = oneriBaslangic.AddMinutes(40); // Varsayılan 40 dakika

                // Çakışma kontrolü
                var cakisanRandevu = await _context.Randevular
                    .Where(r => r.AktifMi && 
                               r.Baslangic < oneriBitis && 
                               r.Bitis > oneriBaslangic)
                    .FirstOrDefaultAsync();

                if (cakisanRandevu == null)
                {
                    oneriler.Add(new
                    {
                        baslangic = oneriBaslangic.ToString("yyyy-MM-dd HH:mm"),
                        bitis = oneriBitis.ToString("yyyy-MM-dd HH:mm"),
                        sure = 40
                    });
                }
            }

            return Json(new { success = true, data = oneriler });
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Slot önerileri alınırken hata oluştu");
            return Json(new { success = false, message = "Slot önerileri alınırken hata oluştu." });
        }
    }

    /// <summary>
    /// ⚠️ Çakışma kontrolü
    /// </summary>
    [HttpPost("cakisma-kontrol")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Yetkili,Terapist")]
    public async Task<IActionResult> CheckCakisma([FromBody] CheckCakismaRequest request)
    {
        try
        {
            var (cakisiyor, cakisanRandevular) = await _randevuService.CheckCakismaAsync(
                request.TerapistId, 
                request.Baslangic, 
                request.Bitis, 
                request.RandevuId ?? 0);

            if (cakisiyor)
            {
                var cakisanDetaylar = cakisanRandevular.Select(r => new
                {
                    r.Id,
                    AdSoyad = r.Danisan?.AdSoyad ?? "Bilinmeyen",
                    r.Baslangic,
                    r.Bitis,
                    UzmanlikAlani = r.UzmanlikAlaniKategorisi?.Ad ?? "Bilinmeyen"
                }).ToList();

                return Json(new { 
                    success = false, 
                    cakisiyor = true, 
                    cakisanRandevular = cakisanDetaylar 
                });
            }

            return Json(new { success = true, cakisiyor = false });
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Çakışma kontrolü yapılırken hata oluştu");
            return Json(new { success = false, message = "Çakışma kontrolü yapılırken hata oluştu." });
        }
    }

    /// <summary>
    /// 📋 Randevu detayını getirir
    /// </summary>
    [HttpGet("randevu-detay/{id}")]
    public async Task<IActionResult> GetRandevuDetay(int id)
    {
        try
        {
            var randevu = await _context.Randevular
                .Include(r => r.Danisan)
                .Include(r => r.Terapist)
                // SeansTipi kaldırıldı - artık Terapist.UzmanlikAlani kullanılıyor
                .FirstOrDefaultAsync(r => r.Id == id && r.AktifMi);

            if (randevu == null)
                return Json(new { success = false, message = "Randevu bulunamadı." });

            // Seans notlarını ayrı sorgula
            var seansNotlari = await _context.SeansNotlari
                .Where(sn => sn.RandevuId == id && sn.AktifMi)
                .Select(sn => new
                {
                    sn.Id,
                    sn.Not,
                    sn.Hedefler,
                    sn.Ilerleme,
                    sn.SonrakiPlan,
                    sn.Etiketler,
                    sn.KayitTarihi
                }).ToListAsync();

            var detay = new
            {
                randevu.Id,
                randevu.Baslangic,
                randevu.Bitis,
                randevu.Ucret,
                randevu.Not,
                randevu.OdemeAlindi,
                danisan = new
                {
                    randevu.Danisan!.Id,
                    randevu.Danisan.AdSoyad,
                    randevu.Danisan.Telefon,
                    randevu.Danisan.Email,
                    randevu.Danisan.Bakiye
                },
                terapist = new
                {
                    randevu.Terapist!.Id,
                    randevu.Terapist.AdSoyad,
                    randevu.Terapist.Telefon
                },
                uzmanlikAlani = randevu.UzmanlikAlaniKategorisi != null ? randevu.UzmanlikAlaniKategorisi.Ad : "Bilinmeyen",
                randevuDurumu = new
                {
                    Id = randevu.RandevuDurumu.GetId(),
                    Ad = randevu.RandevuDurumu.GetDisplayName(),
                    RenkKodu = await _renkAyarlariService.GetRandevuDurumuRenkAsync(randevu.RandevuDurumu)
                },
                seansNotlari = seansNotlari
            };

            return Json(new { success = true, data = detay });
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Randevu detayı alınırken hata oluştu");
            return Json(new { success = false, message = "Randevu detayı alınırken hata oluştu." });
        }
    }

    /// <summary>
    /// 💰 Danışan borç durumunu getirir
    /// </summary>
    [HttpGet("danisan-borc-durumu/{danisanId}")]
    public async Task<IActionResult> GetDanisanBorcDurumu(int danisanId)
    {
        try
        {
            var danisan = await _context.Danisanlar
                .Include(d => d.Randevular.Where(r => r.AktifMi))
                .Include(d => d.Odemeler.Where(o => o.AktifMi))
                .FirstOrDefaultAsync(d => d.Id == danisanId);

            if (danisan == null)
                return Json(new { success = false, message = "Danışan bulunamadı." });

            var toplamRandevuUcreti = danisan.Randevular.Sum(r => r.Ucret ?? 0);
            var toplamOdeme = danisan.Odemeler.Sum(o => o.Tutar);
            var kalanBorc = toplamRandevuUcreti - toplamOdeme;

            var borcDurumu = new
            {
                danisanId = danisan.Id,
                danisanAdi = danisan.AdSoyad,
                toplamRandevuUcreti,
                toplamOdeme,
                kalanBorc,
                bakiye = danisan.Bakiye,
                sonOdemeTarihi = danisan.Odemeler.OrderByDescending(o => o.Tarih).FirstOrDefault()?.Tarih
            };

            return Json(new { success = true, data = borcDurumu });
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Danışan borç durumu alınırken hata oluştu");
            return Json(new { success = false, message = "Danışan borç durumu alınırken hata oluştu." });
        }
    }

    /// <summary>
    /// 🎯 Randevu öğelerini getirir (Drag & Drop için)
    /// </summary>
    [HttpGet("GetRandevuItems")]
    public async Task<IActionResult> GetRandevuItems(int start = 0, int end = 20, string? filter = null)
    {
        try
        {
            var query = _context.Randevular
                .Include(r => r.Danisan)
                .Include(r => r.Terapist)
                // SeansTipi kaldırıldı - artık Terapist.UzmanlikAlani kullanılıyor
                .Where(r => r.AktifMi);

            // Filtreleme
            if (!string.IsNullOrEmpty(filter))
            {
                query = query.Where(r => 
                    (r.Danisan != null && r.Danisan.AdSoyad.Contains(filter)) || 
                    (r.Terapist != null && r.Terapist.AdSoyad.Contains(filter)) ||
                    (r.UzmanlikAlaniKategorisi != null && r.UzmanlikAlaniKategorisi.Ad.Contains(filter)));
            }

            var randevularData = await query
                .OrderBy(r => r.Baslangic)
                .Skip(start)
                .Take(end - start)
                .ToListAsync();

            var randevular = new List<object>();
            foreach (var r in randevularData)
            {
                var renkKodu = await _renkAyarlariService.GetRandevuDurumuRenkAsync(r.RandevuDurumu);
                randevular.Add(new
                {
                    id = r.Id,
                    title = $"{r.Danisan!.AdSoyad} - {(r.UzmanlikAlaniKategorisi != null ? r.UzmanlikAlaniKategorisi.Ad : "Bilinmeyen")}",
                    start = r.Baslangic,
                    end = r.Bitis,
                    backgroundColor = renkKodu,
                    borderColor = renkKodu,
                    textColor = "#ffffff",
                    extendedProps = new
                    {
                        danisanId = r.DanisanId,
                        terapistId = r.TerapistId,
                        uzmanlikAlani = r.UzmanlikAlaniKategorisi != null ? r.UzmanlikAlaniKategorisi.Ad : "Bilinmeyen",
                        ucret = r.Ucret,
                        odemeAlindi = r.OdemeAlindi,
                        durum = r.RandevuDurumu.GetDisplayName()
                    }
                });
            }

            return Json(new { success = true, data = randevular });
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Randevu öğeleri alınırken hata oluştu");
            return Json(new { success = false, message = "Randevu öğeleri alınırken hata oluştu." });
        }
    }

    /// <summary>
    /// 🎯 Drop işlemlerini handle eder
    /// </summary>
    [HttpPost("HandleDrop")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Yetkili,Terapist")]
    public async Task<IActionResult> HandleDrop([FromBody] HandleDropRequest request)
    {
        try
        {
            switch (request.ItemType.ToLower())
            {
                case "randevu":
                    return await HandleRandevuDrop(request);
                case "danisan":
                    return await HandleDanisanDrop(request);
                case "terapist":
                    return await HandleTerapistDrop(request);
                default:
                    return Json(new { success = false, message = "Geçersiz öğe tipi." });
            }
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Drop işlemi sırasında hata oluştu");
            return Json(new { success = false, message = "Drop işlemi sırasında hata oluştu." });
        }
    }

    private async Task<IActionResult> HandleRandevuDrop(HandleDropRequest request)
    {
        if (!int.TryParse(request.ItemId, out int randevuId))
            return Json(new { success = false, message = "Geçersiz randevu ID." });

        var randevu = await _context.Randevular
            .Include(r => r.Danisan)
            .Include(r => r.Terapist)
            .FirstOrDefaultAsync(r => r.Id == randevuId);

        if (randevu == null)
            return Json(new { success = false, message = "Randevu bulunamadı." });

        // Yeni tarih/saat bilgisini parse et
        if (!DateTime.TryParse(request.DropZoneId, out var yeniTarih))
            return Json(new { success = false, message = "Geçersiz tarih formatı." });

        var sure = randevu.Bitis - randevu.Baslangic;
        var yeniBitis = yeniTarih.Add(sure);

        // Çakışma kontrolü
        var (cakisiyor, cakisanRandevular) = await _randevuService.CheckCakismaAsync(
            randevu.TerapistId, yeniTarih, yeniBitis, randevuId);

        if (cakisiyor)
        {
            var cakisanMesaj = $"Çakışan randevular: {string.Join(", ", cakisanRandevular.Select(r => $"{r.Danisan?.AdSoyad ?? "Bilinmeyen"} ({r.Baslangic:HH:mm})"))}";
            return Json(new { success = false, message = cakisanMesaj });
        }

        // Randevu güncelle
        randevu.Baslangic = yeniTarih;
        randevu.Bitis = yeniBitis;
        randevu.GuncellenmeTarihi = DateTime.Now;
        randevu.GuncelleyenKullaniciId = GetCurrentUserId() ?? 0;

        await _context.SaveChangesAsync();

        return Json(new { success = true, message = "Randevu başarıyla taşındı." });
    }

    private async Task<IActionResult> HandleDanisanDrop(HandleDropRequest request)
    {
        // Danışan drop işlemi - yeni randevu oluştur
        if (!int.TryParse(request.ItemId, out int danisanId))
            return Json(new { success = false, message = "Geçersiz danışan ID." });

        if (!DateTime.TryParse(request.DropZoneId, out var yeniTarih))
            return Json(new { success = false, message = "Geçersiz tarih formatı." });

        // Varsayılan değerler
        var varsayilanTerapistId = await _context.Terapistler
            .Where(t => t.AktifMi)
            .Select(t => t.Id)
            .FirstOrDefaultAsync();

        // SeansTipleri tablosu kaldırıldı - artık Terapist.UzmanlikAlani kullanılıyor
        // var varsayilanUzmanlikAlani = "Fizik Tedavi"; // Varsayılan uzmanlık alanı - şu an kullanılmıyor

        if (varsayilanTerapistId == 0)
            return Json(new { success = false, message = "Varsayılan terapist veya seans tipi bulunamadı." });

        var yeniRandevu = new Randevu
        {
            DanisanId = danisanId,
            TerapistId = varsayilanTerapistId,
            UzmanlikAlaniKategorisiId = 1, // Varsayılan uzmanlık alanı ID'si
            Baslangic = yeniTarih,
            Bitis = yeniTarih.AddMinutes(40), // Varsayılan 40 dakika
            Ucret = 0,
            Not = "Drag & Drop ile oluşturuldu",
            RandevuDurumu = Models.Enums.RandevuDurumu.Geldi,
            AktifMi = true,
            KayitTarihi = DateTime.Now,
            OlusturmaTarihi = DateTime.Now,
            OlusturanKullaniciId = GetCurrentUserId() ?? 0
        };

        _context.Randevular.Add(yeniRandevu);
        await _context.SaveChangesAsync();

        return Json(new { success = true, message = "Yeni randevu oluşturuldu.", randevuId = yeniRandevu.Id });
    }

    private async Task<IActionResult> HandleTerapistDrop(HandleDropRequest request)
    {
        // Terapist drop işlemi - randevu terapistini değiştir
        if (!int.TryParse(request.ItemId, out int terapistId))
            return Json(new { success = false, message = "Geçersiz terapist ID." });

        if (!int.TryParse(request.DropZoneId, out int randevuId))
            return Json(new { success = false, message = "Geçersiz randevu ID." });

        var randevu = await _context.Randevular
            .FirstOrDefaultAsync(r => r.Id == randevuId);

        if (randevu == null)
            return Json(new { success = false, message = "Randevu bulunamadı." });

        // Çakışma kontrolü
        var (cakisiyor, cakisanRandevular) = await _randevuService.CheckCakismaAsync(
            terapistId, randevu.Baslangic, randevu.Bitis, randevuId);

        if (cakisiyor)
        {
            var cakisanMesaj = $"Çakışan randevular: {string.Join(", ", cakisanRandevular.Select(r => $"{r.Danisan?.AdSoyad ?? "Bilinmeyen"} ({r.Baslangic:HH:mm})"))}";
            return Json(new { success = false, message = cakisanMesaj });
        }

        // Randevu güncelle
        randevu.TerapistId = terapistId;
        randevu.GuncellenmeTarihi = DateTime.Now;
        randevu.GuncelleyenKullaniciId = GetCurrentUserId() ?? 0;

        await _context.SaveChangesAsync();

        return Json(new { success = true, message = "Randevu terapisti değiştirildi." });
    }

    /// <summary>
    /// 🎯 Randevu durumu ID'sini getirir
    /// </summary>
    private int GetRandevuDurumuIdAsync(string durumAdi)
    {
        return durumAdi.ToLower() switch
        {
            "geldi" => (int)Models.Enums.RandevuDurumu.Geldi,
            "gelmedi" => (int)Models.Enums.RandevuDurumu.Gelmedi,
            "iptal" => (int)Models.Enums.RandevuDurumu.Iptal,
            _ => (int)Models.Enums.RandevuDurumu.Geldi
        };
    }
}

/// <summary>
/// 🎯 Drop request modeli
/// </summary>
public class HandleDropRequest
{
    public string ItemId { get; set; } = string.Empty;
    public string DropZoneId { get; set; } = string.Empty;
    public string ItemType { get; set; } = string.Empty;
} 