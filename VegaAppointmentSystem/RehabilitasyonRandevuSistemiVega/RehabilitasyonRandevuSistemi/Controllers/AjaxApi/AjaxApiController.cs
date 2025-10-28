using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RehabilitasyonRandevuSistemi.Data;
using RehabilitasyonRandevuSistemi.Models;

namespace RehabilitasyonRandevuSistemi.Controllers.AjaxApi;

/// <summary>
/// 🔧 AJAX API endpoint'leri için controller
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin,Yetkili,Terapist")]
public class AjaxApiController : BaseController
{
    private readonly ApplicationDbContext _context;

    public AjaxApiController(ApplicationDbContext context, ILogger<AjaxApiController> logger)
        : base(logger)
    {
        _context = context;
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
                .Include(r => r.UzmanlikAlaniKategorisi)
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
                danisanId = randevu.DanisanId,
                terapistId = randevu.TerapistId,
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
                    randevu.Terapist.Telefon,
                    randevu.Terapist.Email
                },
                uzmanlikAlani = randevu.UzmanlikAlaniKategorisi?.Ad ?? "Belirtilmemiş",
                seansNotlari
            };

            return Json(new { success = true, data = detay });
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Randevu detayı alınırken hata oluştu. RandevuId: {RandevuId}", id);
            return Json(new { success = false, message = "Randevu detayı alınırken bir hata oluştu." });
        }
    }

    /// <summary>
    /// 👥 Aktif danışanları getir
    /// </summary>
    [HttpGet("danisanlar")]
    public async Task<IActionResult> GetDanisanlar()
    {
        try
        {
            var danisanlar = await _context.Danisanlar
                .Where(d => d.AktifMi && !d.KurumdanAyrildiMi)
                .OrderBy(d => d.AdSoyad)
                .Select(d => new { value = d.Id, text = d.AdSoyad })
                .ToListAsync();

            return Json(new { success = true, data = danisanlar });
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Danışanlar alınırken hata oluştu");
            return Json(new { success = false, message = "Danışanlar alınırken bir hata oluştu." });
        }
    }

    /// <summary>
    /// 👨‍⚕️ Aktif terapistleri getir
    /// </summary>
    [HttpGet("terapistler")]
    public async Task<IActionResult> GetTerapistler()
    {
        try
        {
            var terapistler = await _context.Terapistler
                .Where(t => t.AktifMi && !t.KurumdanAyrildiMi)
                .OrderBy(t => t.AdSoyad)
                .Select(t => new { value = t.Id, text = t.AdSoyad })
                .ToListAsync();

            return Json(new { success = true, data = terapistler });
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Terapistler alınırken hata oluştu");
            return Json(new { success = false, message = "Terapistler alınırken bir hata oluştu." });
        }
    }

    /// <summary>
    /// 📅 Randevuları getir
    /// </summary>
    [HttpGet("randevular")]
    public async Task<IActionResult> GetRandevular()
    {
        try
        {
            var randevular = await _context.Randevular
                .Include(r => r.Danisan)
                .Include(r => r.UzmanlikAlaniKategorisi)
                .Where(r => r.AktifMi)
                .OrderByDescending(r => r.Baslangic)
                .Select(r => new
                {
                    Id = r.Id,
                    Text = (r.Danisan != null ? r.Danisan.AdSoyad : "Grup Seansı") + " - " + 
                           r.Baslangic.ToString("dd.MM.yyyy HH:mm") + " - " + 
                           (r.UzmanlikAlaniKategorisi != null ? r.UzmanlikAlaniKategorisi.Ad : "Bilinmeyen")
                })
                .ToListAsync();

            return Json(new { success = true, data = randevular });
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Randevular alınırken hata oluştu");
            return Json(new { success = false, message = "Randevular alınırken bir hata oluştu." });
        }
    }
}
