using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RehabilitasyonRandevuSistemi.Models;
using RehabilitasyonRandevuSistemi.Models.ViewModels;
using RehabilitasyonRandevuSistemi.Services;
using RehabilitasyonRandevuSistemi.Data;
using System.Security.Claims;

namespace RehabilitasyonRandevuSistemi.Controllers;

/// <summary>
/// ⚙️ Sistem ayarları ve kullanıcı tercihleri
/// </summary>
[Authorize]
public class AyarlarController : BaseController
{
    private readonly ApplicationDbContext _context;
    private readonly IRenkAyarlariService _renkAyarlariService;

    public AyarlarController(
        ApplicationDbContext context,
        IRenkAyarlariService renkAyarlariService,
        ILogger<AyarlarController> logger) : base(logger)
    {
        _context = context;
        _renkAyarlariService = renkAyarlariService;
    }

    /// <summary>
    /// ⚙️ Ayarlar ana sayfası
    /// </summary>
    public async Task<IActionResult> Index()
    {
        try
        {
            var renkAyarlari = await _renkAyarlariService.GetAllRenkAyarlariAsync();
            
            var model = new AyarlarViewModel
            {
                RandevuDurumlari = renkAyarlari
                    .Where(r => r.RenkTipi == "RandevuDurumu")
                    .Select(r => new RandevuDurumuRenkViewModel
                    {
                        Id = r.Id,
                        Durum = ((Models.Enums.RandevuDurumu)r.DegerId).ToString(),
                        RenkKodu = r.RenkKodu,
                        Aciklama = r.Aciklama
                    }).ToList(),
                RandevuTurleri = renkAyarlari
                    .Where(r => r.RenkTipi == "RandevuTuru")
                    .Select(r => new RandevuTuruRenkViewModel
                    {
                        Id = r.Id,
                        Tur = ((Models.Enums.RandevuTuru)r.DegerId).ToString(),
                        RenkKodu = r.RenkKodu,
                        Aciklama = r.Aciklama
                    }).ToList()
            };

            ViewData["Title"] = "⚙️ Sistem Ayarları";
            return View(model);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Ayarlar sayfası yüklenirken hata oluştu");
            return View("Error");
        }
    }

    #region 🎨 Renk Yönetimi API Endpoints

    /// <summary>
    /// 🎨 Tüm renk ayarlarını getir
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetRenkAyarlari()
    {
        try
        {
            var renkAyarlari = await _renkAyarlariService.GetAllRenkAyarlariAsync();
            return Json(new { success = true, data = renkAyarlari });
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Renk ayarları alınırken hata oluştu");
            return Json(new { success = false, message = "Renk ayarları alınırken bir hata oluştu." });
        }
    }

    /// <summary>
    /// 🎨 Renk ayarını güncelle
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> UpdateRenkAyari([FromBody] RenkGuncellemeRequest request)
    {
        try
        {
            if (string.IsNullOrEmpty(request.RenkKodu) || !request.RenkKodu.StartsWith("#"))
            {
                return Json(new { success = false, message = "Geçerli bir renk kodu giriniz." });
            }

            var success = await _renkAyarlariService.UpdateRenkAyariAsync(
                request.Id, 
                request.RenkKodu, 
                GetCurrentUserId()
            );

            if (success)
            {
                return Json(new { success = true, message = "Renk ayarı başarıyla güncellendi." });
            }
            else
            {
                return Json(new { success = false, message = "Renk ayarı güncellenemedi." });
            }
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Renk ayarı güncellenirken hata oluştu");
            return Json(new { success = false, message = "Renk ayarı güncellenirken bir hata oluştu." });
        }
    }

    /// <summary>
    /// 🎨 Renk ayarlarını varsayılanlara sıfırla
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> ResetRenkAyarlari()
    {
        try
        {
            var success = await _renkAyarlariService.ResetRenkAyarlariToDefaultsAsync(GetCurrentUserId());
            
            if (success)
            {
                return Json(new { success = true, message = "Renk ayarları varsayılan değerlere sıfırlandı." });
            }
            else
            {
                return Json(new { success = false, message = "Renk ayarları sıfırlanamadı." });
            }
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Renk ayarları sıfırlanırken hata oluştu");
            return Json(new { success = false, message = "Renk ayarları sıfırlanırken bir hata oluştu." });
        }
    }

    #endregion

    /// <summary>
    /// 🎨 Renk güncelleme request modeli
    /// </summary>
    public class RenkGuncellemeRequest
    {
        public int Id { get; set; }
        public string RenkKodu { get; set; } = string.Empty;
    }

} 