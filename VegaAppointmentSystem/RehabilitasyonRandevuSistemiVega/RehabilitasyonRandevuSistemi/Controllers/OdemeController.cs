using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RehabilitasyonRandevuSistemi.Data;
using RehabilitasyonRandevuSistemi.Models;
using RehabilitasyonRandevuSistemi.Models.ViewModels;
using RehabilitasyonRandevuSistemi.Services;

namespace RehabilitasyonRandevuSistemi.Controllers;

/// <summary>
/// 💳 Ödeme yönetimi controller'ı
/// </summary>
[Authorize(Roles = "Admin,Yetkili")] // Sadece Admin ve Yetkili erişebilir
public class OdemeController : BaseController
{
    private readonly IOdemeService _odemeService;
    private readonly ApplicationDbContext _context;
    private readonly IBakiyeService _bakiyeService;
    private readonly ILogger<OdemeController> _logger;

    public OdemeController(IOdemeService odemeService, ApplicationDbContext context, IBakiyeService bakiyeService, ILogger<OdemeController> logger)
        : base(logger)
    {
        _odemeService = odemeService;
        _context = context;
        _bakiyeService = bakiyeService;
        _logger = logger;
    }

    /// <summary>
    /// 📋 Tüm ödemeleri listeler - Redirect to FinansalPanel
    /// </summary>
    public IActionResult Index()
    {
        // Redirect to new FinansalPanel with odeme tab
        return RedirectToAction("Index", "FinansalPanel", new { tab = "odeme" });
    }

    /// <summary>
    /// ➕ Yeni ödeme formu (GET).
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Ekle()
    {
        await HazirlaSelectListelerAsync();
        return View(new OdemeViewModel
        {
            Tarih = DateTime.Now,
            AktifMi = true,
            OdemeAlindi = true
        });
    }

    /// <summary>
    /// 💾 Yeni ödeme ekleme işlemi (POST).
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Ekle(OdemeViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await HazirlaSelectListelerAsync();
            return View(model);
        }

        try
        {
            // Çift ödeme kontrolü (aynı randevu için)
            if (model.RandevuId.HasValue)
            {
                var mevcutOdeme = await _context.Odemeler
                    .FirstOrDefaultAsync(o => o.RandevuId == model.RandevuId && o.AktifMi);
                
                if (mevcutOdeme != null)
                {
                    ModelState.AddModelError("", "Bu randevu için zaten ödeme kaydı bulunmaktadır.");
                    await HazirlaSelectListelerAsync();
                    return View(model);
                }
            }

            // Ödeme kaydını oluştur
            var odeme = new Odeme
            {
                DanisanId = model.DanisanId,
                RandevuId = model.RandevuId,
                Tarih = model.Tarih,
                Tutar = model.Tutar,
                Aciklama = model.Aciklama,
                OdemeAlindi = model.OdemeAlindi,
                AktifMi = model.AktifMi,
                OlusturmaTarihi = DateTime.Now,
                GuncellenmeTarihi = DateTime.Now
            };
            
            var success = await _odemeService.AddAsync(odeme);
            
            if (success)
            {
                // Bakiye güncelle
                await _bakiyeService.UpdateDanisanBakiyeAsync(model.DanisanId);
                
                TempData["BasariMesaji"] = "✅ Ödeme başarıyla kaydedildi.";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError("", "Ödeme kaydedilirken bir hata oluştu.");
                await HazirlaSelectListelerAsync();
                return View(model);
            }
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Ödeme eklenirken hata oluştu");
            ModelState.AddModelError("", "Ödeme kaydedilirken bir hata oluştu: " + ex.Message);
            await HazirlaSelectListelerAsync();
            return View(model);
        }
    }

    /// <summary>
    /// ✏️ Ödeme düzenleme formu (GET).
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Duzenle(int id)
    {
        var model = await _odemeService.GetByIdAsync(id);
        if (model == null)
            return NotFound();

        await HazirlaSelectListelerAsync();
        return View(model);
    }

    /// <summary>
    /// 💾 Ödeme düzenleme işlemi (POST).
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Duzenle(OdemeViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await HazirlaSelectListelerAsync();
            return View(model);
        }

        try
        {
            // Mevcut ödemeyi al
            var mevcutOdeme = await _odemeService.GetByIdAsync(model.Id ?? 0);
            if (mevcutOdeme == null)
            {
                TempData["HataMesaji"] = "❌ Ödeme bulunamadı.";
                await HazirlaSelectListelerAsync();
                return View(model);
            }

            // Ödeme bilgilerini güncelle
            mevcutOdeme.DanisanId = model.DanisanId;
            mevcutOdeme.RandevuId = model.RandevuId;
            mevcutOdeme.Tarih = model.Tarih;
            mevcutOdeme.Tutar = model.Tutar;
            mevcutOdeme.Aciklama = model.Aciklama;
            mevcutOdeme.OdemeAlindi = model.OdemeAlindi;
            mevcutOdeme.AktifMi = model.AktifMi;
            mevcutOdeme.GuncellenmeTarihi = DateTime.Now;

            var success = await _odemeService.UpdateAsync(mevcutOdeme);
            
            if (success)
            {
                // 💰 Ödeme alındıysa randevu durumunu güncelle
                if (model.OdemeAlindi && model.RandevuId.HasValue)
                {
                    await _bakiyeService.UpdateRandevuOdemeDurumuAsync(model.RandevuId.Value);
                }
                
                TempData["BasariMesaji"] = "✅ Ödeme başarıyla güncellendi.";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                TempData["HataMesaji"] = "❌ Ödeme güncellenirken bir hata oluştu.";
                await HazirlaSelectListelerAsync();
                return View(model);
            }
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Ödeme güncellenirken hata oluştu");
            TempData["HataMesaji"] = "❌ Ödeme güncellenirken bir hata oluştu.";
            await HazirlaSelectListelerAsync();
            return View(model);
        }
    }

    /// <summary>
    /// ❌ Ödemeyi pasif hale getirir.
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Sil(int id)
    {
        try
        {
            var success = await _odemeService.DeleteAsync(id);
            
            if (success)
            {
                TempData["BasariMesaji"] = "✅ Ödeme başarıyla silindi.";
            }
            else
            {
                TempData["HataMesaji"] = "❌ Ödeme silinirken bir hata oluştu.";
            }
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Ödeme silinirken hata oluştu");
            TempData["HataMesaji"] = "❌ Ödeme silinirken bir hata oluştu.";
        }
        return RedirectToAction(nameof(Index));
    }

    #region YARDIMCI METOTLAR

    /// <summary>
    /// 📋 Dropdown liste verilerini hazırlar.
    /// </summary>
    private async Task HazirlaSelectListelerAsync()
    {
        ViewBag.Danisanlar = await _context.Danisanlar
            .Where(d => d.AktifMi)
            .OrderBy(d => d.AdSoyad)
            .Select(d => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem 
            { 
                Value = d.Id.ToString(), 
                Text = d.AdSoyad 
            })
            .ToListAsync();

        ViewBag.Randevular = await _context.Randevular
            .Where(r => r.AktifMi)
            .OrderByDescending(r => r.Baslangic)
            .Select(r => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem 
            { 
                Value = r.Id.ToString(), 
                Text = $"{r.Baslangic:dd.MM.yyyy HH:mm} - {(r.Danisan != null ? r.Danisan.AdSoyad : "Grup")}" 
            })
            .ToListAsync();
    }

    #endregion

    /// <summary>
    /// 📊 Ödeme geçmişi raporu
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> OdemeGecmisi(int? danisanId, DateTime? baslangic, DateTime? bitis)
    {
        try
        {
            var startDate = baslangic ?? DateTime.Today.AddDays(-30);
            var endDate = bitis ?? DateTime.Today;

            // Danışan listesi
            var danisanlar = await _context.Danisanlar
                .Where(d => d.AktifMi)
                .Select(d => new { Id = d.Id, AdSoyad = d.AdSoyad })
                .Cast<dynamic>()
                .ToListAsync();

            // Seçili danışan
            Danisan? seciliDanisan = null;
            if (danisanId.HasValue)
            {
                seciliDanisan = await _context.Danisanlar
                    .FirstOrDefaultAsync(d => d.Id == danisanId.Value && d.AktifMi);
            }

            // Ödeme geçmişi
            var odemeGecmisi = await _context.Odemeler
                .Include(o => o.Danisan)
                .Include(o => o.Randevu)
                .Where(o => o.AktifMi && 
                           o.Tarih >= startDate && o.Tarih <= endDate &&
                           (danisanId == null || o.DanisanId == danisanId))
                .OrderByDescending(o => o.Tarih)
                .ToListAsync();

            var model = new OdemeGecmisiViewModel
            {
                Baslangic = startDate,
                Bitis = endDate,
                DanisanId = danisanId,
                Danisanlar = danisanlar,
                SeciliDanisan = seciliDanisan,
                OdemeGecmisi = odemeGecmisi
            };

            return View(model);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ödeme geçmişi raporu oluşturulurken hata");
            TempData["Error"] = "Rapor oluşturulurken bir hata oluştu.";
            return RedirectToAction("Index");
        }
    }

    /// <summary>
    /// 💰 Borçlu danışanlar raporu
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> BorcluDanisanlar()
    {
        try
        {
            // Borçlu danışanları hesapla
            var borcluDanisanlar = await _context.Danisanlar
                .Where(d => d.AktifMi)
                .Select(d => new
                {
                    Danisan = d,
                    ToplamBorc = _context.Odemeler
                        .Where(o => o.DanisanId == d.Id && o.AktifMi && !o.OdemeAlindi)
                        .Sum(o => (decimal?)o.Tutar) ?? 0,
                    SonOdemeTarihi = _context.Odemeler
                        .Where(o => o.DanisanId == d.Id && o.AktifMi && o.OdemeAlindi)
                        .OrderByDescending(o => o.Tarih)
                        .Select(o => o.Tarih)
                        .FirstOrDefault()
                })
                .Where(x => x.ToplamBorc > 0)
                .OrderByDescending(x => x.ToplamBorc)
                .ToListAsync();

            var model = new BorcluDanisanlarViewModel
            {
                BorcluDanisanlar = borcluDanisanlar.Select(x => new BorcluDanisanItem
                {
                    DanisanId = x.Danisan.Id,
                    AdSoyad = x.Danisan.AdSoyad,
                    Telefon = x.Danisan.Telefon,
                    ToplamBorc = x.ToplamBorc,
                    SonOdemeTarihi = x.SonOdemeTarihi
                }).ToList(),
                ToplamBorcTutari = borcluDanisanlar.Sum(x => x.ToplamBorc),
                BorcluDanisanSayisi = borcluDanisanlar.Count
            };

            return View(model);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Borçlu danışanlar raporu oluşturulurken hata");
            TempData["Error"] = "Rapor oluşturulurken bir hata oluştu.";
            return RedirectToAction("Index");
        }
    }
}
