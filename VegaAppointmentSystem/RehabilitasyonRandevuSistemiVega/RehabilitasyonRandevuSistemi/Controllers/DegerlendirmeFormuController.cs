using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RehabilitasyonRandevuSistemi.Data;
using RehabilitasyonRandevuSistemi.Models;
using RehabilitasyonRandevuSistemi.Models.ViewModels;
using RehabilitasyonRandevuSistemi.Models.Enums;
using RehabilitasyonRandevuSistemi.Models.Extensions;
using RehabilitasyonRandevuSistemi.Services;
using DegerlendirmeTuru = RehabilitasyonRandevuSistemi.Models.Enums.DegerlendirmeTuru;
using DegerlendirmeDurumu = RehabilitasyonRandevuSistemi.Models.Enums.DegerlendirmeDurumu;

namespace RehabilitasyonRandevuSistemi.Controllers;

/// <summary>
/// 📋 Değerlendirme formu yönetimi controller'ı
/// </summary>
[Authorize(Roles = "Admin,Yetkili")] // Sadece Admin ve Yetkili erişebilir
public class DegerlendirmeFormuController : BaseController
{
    private readonly IDegerlendirmeFormuService _degerlendirmeFormuService;
    private readonly ApplicationDbContext _context;
    private readonly ILogger<DegerlendirmeFormuController> _logger;

    public DegerlendirmeFormuController(
        IDegerlendirmeFormuService degerlendirmeFormuService,
        ApplicationDbContext context,
        ILogger<DegerlendirmeFormuController> logger)
        : base(logger)
    {
        _degerlendirmeFormuService = degerlendirmeFormuService;
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// 📋 Tüm değerlendirme formlarını listeler
    /// </summary>
    public async Task<IActionResult> Index()
    {
        var degerlendirmeFormlari = await _degerlendirmeFormuService.GetAllAsync();
        return View(degerlendirmeFormlari);
    }

    /// <summary>
    /// 📋 Yeni değerlendirme formu oluşturma sayfası
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Ekle(int? danisanId = null)
    {
        var model = new DegerlendirmeFormuViewModel
        {
            DegerlendirmeTarihi = DateTime.Today
        };

        if (danisanId.HasValue)
        {
            model.DanisanId = danisanId.Value;
        }

        await PopulateDropdowns(model);
        return View(model);
    }

    /// <summary>
    /// 📋 Yeni değerlendirme formu kaydetme
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Ekle(DegerlendirmeFormuViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await PopulateDropdowns(model);
            return View(model);
        }

        try
        {
            await _degerlendirmeFormuService.AddAsync(model);
            TempData["Success"] = "Değerlendirme formu başarıyla oluşturuldu.";
            return RedirectToAction("Index");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Değerlendirme formu oluşturulurken hata");
            TempData["Error"] = "Değerlendirme formu oluşturulurken bir hata oluştu.";
            await PopulateDropdowns(model);
            return View(model);
        }
    }

    /// <summary>
    /// 📋 Değerlendirme formu düzenleme sayfası
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Duzenle(int id)
    {
        var degerlendirmeFormu = await _degerlendirmeFormuService.GetByIdAsync(id);
        if (degerlendirmeFormu == null)
        {
            TempData["Error"] = "Değerlendirme formu bulunamadı.";
            return RedirectToAction("Index");
        }

        var model = new DegerlendirmeFormuViewModel
        {
            Id = degerlendirmeFormu.Id,
            DanisanId = degerlendirmeFormu.DanisanId,
            TerapistId = degerlendirmeFormu.TerapistId,
            DegerlendirmeTarihi = degerlendirmeFormu.DegerlendirmeTarihi,
            DegerlendirmeTuru = degerlendirmeFormu.DegerlendirmeTuru,
            GozlemNotlari = degerlendirmeFormu.GozlemNotlari,
            GucluYonler = degerlendirmeFormu.GucluYonler,
            GelismeAlanlari = degerlendirmeFormu.GelismeAlanlari,
            OnerilerVeHedefler = degerlendirmeFormu.OnerilerVeHedefler,
            AileBilgilendirme = degerlendirmeFormu.AileBilgilendirme,
            SonrakiAdimlar = degerlendirmeFormu.SonrakiAdimlar,
            DevamliDanisanOlabilirMi = degerlendirmeFormu.DevamliDanisanOlabilirMi,
            DevamliDanisanYapilmaTarihi = degerlendirmeFormu.DevamliDanisanYapilmaTarihi,
            GenelPuan = degerlendirmeFormu.GenelPuan,
            Durum = degerlendirmeFormu.Durum,
            EkNotlar = degerlendirmeFormu.EkNotlar,
            Danisan = degerlendirmeFormu.Danisan,
            Terapist = degerlendirmeFormu.Terapist
        };

        await PopulateDropdowns(model);
        return View(model);
    }

    /// <summary>
    /// 📋 Değerlendirme formu güncelleme
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Duzenle(int id, DegerlendirmeFormuViewModel model)
    {
        if (id != model.Id)
        {
            TempData["Error"] = "Geçersiz değerlendirme formu ID'si.";
            return RedirectToAction("Index");
        }

        if (!ModelState.IsValid)
        {
            await PopulateDropdowns(model);
            return View(model);
        }

        try
        {
            await _degerlendirmeFormuService.UpdateAsync(id, model);
            TempData["Success"] = "Değerlendirme formu başarıyla güncellendi.";
            return RedirectToAction("Index");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Değerlendirme formu güncellenirken hata");
            TempData["Error"] = "Değerlendirme formu güncellenirken bir hata oluştu.";
            await PopulateDropdowns(model);
            return View(model);
        }
    }

    /// <summary>
    /// 📋 Değerlendirme formu detayları
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Detay(int id)
    {
        var degerlendirmeFormu = await _degerlendirmeFormuService.GetByIdAsync(id);
        if (degerlendirmeFormu == null)
        {
            TempData["Error"] = "Değerlendirme formu bulunamadı.";
            return RedirectToAction("Index");
        }

        return View(degerlendirmeFormu);
    }

    /// <summary>
    /// 📋 Değerlendirme formu silme
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Sil(int id)
    {
        try
        {
            var result = await _degerlendirmeFormuService.DeleteAsync(id);
            if (result)
            {
                TempData["Success"] = "Değerlendirme formu başarıyla silindi.";
            }
            else
            {
                TempData["Error"] = "Değerlendirme formu silinirken bir hata oluştu.";
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Değerlendirme formu silinirken hata");
            TempData["Error"] = "Değerlendirme formu silinirken bir hata oluştu.";
        }

        return RedirectToAction("Index");
    }

    /// <summary>
    /// 📋 Danışan değerlendirme geçmişi
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> DanisanGecmisi(int danisanId)
    {
        var degerlendirmeFormlari = await _degerlendirmeFormuService.GetByDanisanIdAsync(danisanId);
        var danisan = await _context.Danisanlar.FindAsync(danisanId);
        
        ViewBag.Danisan = danisan;
        return View(degerlendirmeFormlari);
    }

    /// <summary>
    /// 📋 Devamlı danışan yapma
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DevamliDanisanYap(int id)
    {
        try
        {
            var result = await _degerlendirmeFormuService.DevamliDanisanYapAsync(id);
            if (result)
            {
                TempData["Success"] = "Danışan başarıyla devamlı danışan yapıldı.";
            }
            else
            {
                TempData["Error"] = "Devamlı danışan yapma işlemi başarısız.";
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Devamlı danışan yapma işlemi başarısız");
            TempData["Error"] = "Devamlı danışan yapma işlemi başarısız.";
        }

        return RedirectToAction("Index");
    }

    /// <summary>
    /// 📋 Dropdown listelerini doldurur
    /// </summary>
    private async Task PopulateDropdowns(DegerlendirmeFormuViewModel model)
    {
        // Danışan listesi
        ViewBag.Danisanlar = await _context.Danisanlar
            .Where(d => d.AktifMi)
            .Select(d => new SelectListItem
            {
                Value = d.Id.ToString(),
                Text = d.AdSoyad
            })
            .ToListAsync();

        // Terapist listesi
        ViewBag.Terapistler = await _context.Terapistler
            .Where(t => t.AktifMi)
            .Select(t => new SelectListItem
            {
                Value = t.Id.ToString(),
                Text = t.AdSoyad
            })
            .ToListAsync();

        // Değerlendirme türü listesi
        ViewBag.DegerlendirmeTuru = Enum.GetValues<DegerlendirmeTuru>()
            .Select(dt => new SelectListItem
            {
                Value = ((int)dt).ToString(),
                Text = dt.GetDisplayName()
            })
            .ToList();

        // Durum listesi
        ViewBag.Durum = Enum.GetValues<DegerlendirmeDurumu>()
            .Select(d => new SelectListItem
            {
                Value = ((int)d).ToString(),
                Text = d.GetDisplayName()
            })
            .ToList();
    }
}
