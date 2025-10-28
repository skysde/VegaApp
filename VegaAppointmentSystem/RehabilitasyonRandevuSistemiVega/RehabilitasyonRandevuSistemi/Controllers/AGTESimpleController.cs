using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using RehabilitasyonRandevuSistemi.Models.ViewModels;
using RehabilitasyonRandevuSistemi.Models;
using RehabilitasyonRandevuSistemi.Data;

namespace RehabilitasyonRandevuSistemi.Controllers;

/// <summary>
/// 🧠 AGTE Basit Controller - Sadece çizim odaklı
/// </summary>
[Authorize(Roles = "Terapist,Admin")]
public class AGTESimpleController : BaseController
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<AGTESimpleController> _logger;

    public AGTESimpleController(
        ApplicationDbContext context,
        ILogger<AGTESimpleController> logger) : base(logger)
    {
        _context = context;
        _logger = logger;
    }

    #region Ana Sayfalar

    /// <summary>
    /// 📋 Test listesi sayfası
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        try
        {
            var testler = await _context.AGTESimpleResults
                .Include(t => t.Danisan)
                .Include(t => t.Terapist)
                .Where(t => t.AktifMi)
                .OrderByDescending(t => t.TestTarihi)
                .Select(t => new AGTESimpleViewModel
                {
                    Id = t.Id,
                    DanisanId = t.DanisanId,
                    TerapistId = t.TerapistId,
                    TestTarihi = t.TestTarihi,
                    YasYil = t.YasYil,
                    Notlar = t.Notlar,
                    Degerlendirmeler = t.Degerlendirmeler,
                    CizimVerisi = t.CizimVerisi,
                    DanisanAdi = t.Danisan.AdSoyad,
                    TerapistAdi = t.Terapist.AdSoyad,
                    DanisanYasi = $"{t.YasYil} yaş"
                })
                .ToListAsync();

            return View(testler);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "AGTE test listesi yüklenirken hata oluştu");
            TempData["ErrorMessage"] = "Test listesi yüklenirken bir hata oluştu.";
            return View(new List<AGTESimpleViewModel>());
        }
    }

    #endregion

    #region Test İşlemleri

    /// <summary>
    /// ➕ Yeni test ekleme sayfası
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> TestEkle()
    {
        try
        {
            var model = new AGTESimpleViewModel();
            await DropdownVerileriniHazirlaAsync();
            
            return View(model);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "AGTE test ekleme sayfası yüklenirken hata oluştu");
            TempData["ErrorMessage"] = "Test ekleme sayfası yüklenirken bir hata oluştu.";
            return RedirectToAction(nameof(Index));
        }
    }

    /// <summary>
    /// 💾 Yeni test kaydetme
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> TestEkle(AGTESimpleViewModel model)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                await DropdownVerileriniHazirlaAsync();
                return View(model);
            }

            var test = new AGTESimpleResult
            {
                DanisanId = model.DanisanId,
                TerapistId = model.TerapistId,
                TestTarihi = model.TestTarihi,
                YasYil = model.YasYil,
                Notlar = model.Notlar,
                Degerlendirmeler = model.Degerlendirmeler,
                CizimVerisi = model.CizimVerisi
            };

            _context.AGTESimpleResults.Add(test);
            await _context.SaveChangesAsync();
            
            TempData["SuccessMessage"] = "AGTE testi başarıyla kaydedildi.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "AGTE test kaydedilirken hata oluştu");
            TempData["ErrorMessage"] = "Test kaydedilirken bir hata oluştu.";
            await DropdownVerileriniHazirlaAsync();
            return View(model);
        }
    }

    /// <summary>
    /// ✏️ Test düzenleme sayfası
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> TestDuzenle(int id)
    {
        try
        {
            var test = await _context.AGTESimpleResults
                .Include(t => t.Danisan)
                .Include(t => t.Terapist)
                .FirstOrDefaultAsync(t => t.Id == id && t.AktifMi);

            if (test == null)
            {
                TempData["ErrorMessage"] = "Test bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            var model = new AGTESimpleViewModel
            {
                Id = test.Id,
                DanisanId = test.DanisanId,
                TerapistId = test.TerapistId,
                TestTarihi = test.TestTarihi,
                YasYil = test.YasYil,
                Notlar = test.Notlar,
                Degerlendirmeler = test.Degerlendirmeler,
                CizimVerisi = test.CizimVerisi,
                DanisanAdi = test.Danisan.AdSoyad,
                TerapistAdi = test.Terapist.AdSoyad,
                DanisanYasi = $"{test.YasYil} yaş"
            };

            await DropdownVerileriniHazirlaAsync();
            return View(model);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "AGTE test düzenleme sayfası yüklenirken hata oluştu. ID: {Id}", id);
            TempData["ErrorMessage"] = "Test düzenleme sayfası yüklenirken bir hata oluştu.";
            return RedirectToAction(nameof(Index));
        }
    }

    /// <summary>
    /// 💾 Test güncelleme
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> TestDuzenle(int id, AGTESimpleViewModel model)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                await DropdownVerileriniHazirlaAsync();
                return View(model);
            }

            var test = await _context.AGTESimpleResults
                .FirstOrDefaultAsync(t => t.Id == id && t.AktifMi);

            if (test == null)
            {
                TempData["ErrorMessage"] = "Test bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            test.DanisanId = model.DanisanId;
            test.TerapistId = model.TerapistId;
            test.TestTarihi = model.TestTarihi;
            test.YasYil = model.YasYil;
            test.Notlar = model.Notlar;
            test.Degerlendirmeler = model.Degerlendirmeler;
            test.CizimVerisi = model.CizimVerisi;
            test.GuncellenmeTarihi = DateTime.Now;

            await _context.SaveChangesAsync();
            
            TempData["SuccessMessage"] = "AGTE testi başarıyla güncellendi.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "AGTE test güncellenirken hata oluştu. ID: {Id}", id);
            TempData["ErrorMessage"] = "Test güncellenirken bir hata oluştu.";
            await DropdownVerileriniHazirlaAsync();
            return View(model);
        }
    }

    /// <summary>
    /// 🗑️ Test silme
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> TestSil(int id)
    {
        try
        {
            var test = await _context.AGTESimpleResults
                .FirstOrDefaultAsync(t => t.Id == id && t.AktifMi);

            if (test != null)
            {
                test.AktifMi = false;
                test.GuncellenmeTarihi = DateTime.Now;
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "AGTE testi başarıyla silindi.";
            }
            else
            {
                TempData["ErrorMessage"] = "Test bulunamadı.";
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "AGTE test silinirken hata oluştu. ID: {Id}", id);
            TempData["ErrorMessage"] = "Test silinirken bir hata oluştu.";
        }

        return RedirectToAction(nameof(Index));
    }

    #endregion


    #region Helper Methods

    /// <summary>
    /// 📋 Dropdown verilerini hazırla
    /// </summary>
    private async Task DropdownVerileriniHazirlaAsync()
    {
        try
        {
            // Danışanlar listesi
            var danisanlar = await _context.Danisanlar
                .Where(d => d.AktifMi)
                .OrderBy(d => d.AdSoyad)
                .Select(d => new SelectListItem
                {
                    Value = d.Id.ToString(),
                    Text = d.AdSoyad
                })
                .ToListAsync();

            // Terapistler listesi
            var terapistler = await _context.Terapistler
                .Where(t => t.AktifMi && !t.KurumdanAyrildiMi)
                .OrderBy(t => t.AdSoyad)
                .Select(t => new SelectListItem
                {
                    Value = t.Id.ToString(),
                    Text = t.AdSoyad
                })
                .ToListAsync();

            ViewBag.Danisanlar = danisanlar;
            ViewBag.Terapistler = terapistler;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "AGTE dropdown verileri hazırlanırken hata oluştu");
        }
    }

    #endregion
}
