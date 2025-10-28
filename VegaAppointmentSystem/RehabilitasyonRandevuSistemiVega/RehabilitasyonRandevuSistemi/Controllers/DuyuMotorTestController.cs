using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using RehabilitasyonRandevuSistemi.Models.ViewModels;
using RehabilitasyonRandevuSistemi.Services;
using RehabilitasyonRandevuSistemi.Models;
using RehabilitasyonRandevuSistemi.Data;

namespace RehabilitasyonRandevuSistemi.Controllers;

/// <summary>
/// 🧠 Duyu Motor Test Controller
/// </summary>
[Authorize(Roles = "Terapist,Admin")]
public class DuyuMotorTestController : BaseController
{
    private readonly IDuyuMotorTestService _duyuMotorTestService;
    private readonly ApplicationDbContext _context;
    private readonly ILogger<DuyuMotorTestController> _logger;

    public DuyuMotorTestController(
        IDuyuMotorTestService duyuMotorTestService,
        ApplicationDbContext context,
        ILogger<DuyuMotorTestController> logger) : base(logger)
    {
        _duyuMotorTestService = duyuMotorTestService;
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
            var model = await _duyuMotorTestService.TumTestleriGetirAsync();
            await DropdownVerileriniHazirlaAsync();
            
            return View(model);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Duyu Motor test listesi yüklenirken hata oluştu");
            TempData["ErrorMessage"] = "Test listesi yüklenirken bir hata oluştu.";
            return View(new List<DuyuMotorTestAnalizViewModel>());
        }
    }

    /// <summary>
    /// 🔍 Filtreli test listesi
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Index(DuyuMotorTestViewModel model)
    {
        try
        {
            var testler = await _duyuMotorTestService.FiltreliTestleriGetirAsync(model);
            await DropdownVerileriniHazirlaAsync();
            
            return View(testler);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Filtreli Duyu Motor test listesi yüklenirken hata oluştu");
            TempData["ErrorMessage"] = "Filtreli test listesi yüklenirken bir hata oluştu.";
            return View(new List<DuyuMotorTestAnalizViewModel>());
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
            var model = new DuyuMotorTestViewModel();
            await DropdownVerileriniHazirlaAsync();
            
            return View(model);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Duyu Motor test ekleme sayfası yüklenirken hata oluştu");
            TempData["ErrorMessage"] = "Test ekleme sayfası yüklenirken bir hata oluştu.";
            return RedirectToAction(nameof(Index));
        }
    }

    /// <summary>
    /// 💾 Yeni test kaydetme
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> TestEkle(DuyuMotorTestViewModel model)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                await DropdownVerileriniHazirlaAsync();
                return View(model);
            }

            var test = await _duyuMotorTestService.TestKaydetAsync(model);
            
            TempData["SuccessMessage"] = "Duyu Motor testi başarıyla kaydedildi ve analiz edildi.";
            return RedirectToAction(nameof(AnalizSonucu), new { id = test.Id });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Duyu Motor test kaydedilirken hata oluştu");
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
            var test = await _duyuMotorTestService.TestGetirAsync(id);
            if (test == null)
            {
                TempData["ErrorMessage"] = "Test bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            var model = new DuyuMotorTestViewModel
            {
                Id = test.Id,
                DanisanId = test.DanisanId,
                TerapistId = test.TerapistId,
                TestTarihi = test.TestTarihi,
                CocukAdi = test.CocukAdi,
                Cinsiyet = test.Cinsiyet,
                DogumTarihi = test.DogumTarihi,
                AnketiUygulayan = test.AnketiUygulayan,
                RegulasyonPuan = test.RegulasyonPuan,
                DokunmaPuan = test.DokunmaPuan,
                HareketHiporeaktifPuan = test.HareketHiporeaktifPuan,
                HareketHiperreaktifPuan = test.HareketHiperreaktifPuan,
                DuygusalOlgunlukPuan = test.DuygusalOlgunlukPuan,
                MotorOlgunlukPuan = test.MotorOlgunlukPuan,
                TerapistNotlari = test.TerapistNotlari,
                Oneriler = test.Oneriler,
                GenelDegerlendirme = test.GenelDegerlendirme
            };

            await DropdownVerileriniHazirlaAsync();
            return View(model);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Duyu Motor test düzenleme sayfası yüklenirken hata oluştu. ID: {Id}", id);
            TempData["ErrorMessage"] = "Test düzenleme sayfası yüklenirken bir hata oluştu.";
            return RedirectToAction(nameof(Index));
        }
    }

    /// <summary>
    /// 💾 Test güncelleme
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> TestDuzenle(int id, DuyuMotorTestViewModel model)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                await DropdownVerileriniHazirlaAsync();
                return View(model);
            }

            var result = await _duyuMotorTestService.TestGuncelleAsync(id, model);
            
            if (result)
            {
                TempData["SuccessMessage"] = "Duyu Motor testi başarıyla güncellendi.";
                return RedirectToAction(nameof(AnalizSonucu), new { id = id });
            }
            else
            {
                TempData["ErrorMessage"] = "Test güncellenirken bir hata oluştu.";
                await DropdownVerileriniHazirlaAsync();
                return View(model);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Duyu Motor test güncellenirken hata oluştu. ID: {Id}", id);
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
            var result = await _duyuMotorTestService.TestSilAsync(id);
            
            if (result)
            {
                TempData["SuccessMessage"] = "Duyu Motor testi başarıyla silindi.";
            }
            else
            {
                TempData["ErrorMessage"] = "Test silinirken bir hata oluştu.";
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Duyu Motor test silinirken hata oluştu. ID: {Id}", id);
            TempData["ErrorMessage"] = "Test silinirken bir hata oluştu.";
        }

        return RedirectToAction(nameof(Index));
    }

    #endregion

    #region Analiz İşlemleri

    /// <summary>
    /// 📊 Analiz sonucu sayfası
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> AnalizSonucu(int id)
    {
        try
        {
            var model = await _duyuMotorTestService.AnalizSonucuGetirAsync(id);
            return View(model);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Duyu Motor analiz sonucu yüklenirken hata oluştu. ID: {Id}", id);
            TempData["ErrorMessage"] = "Analiz sonucu yüklenirken bir hata oluştu.";
            return RedirectToAction(nameof(Index));
        }
    }

    /// <summary>
    /// 🔄 Analiz yeniden yapma
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AnalizYenidenYap(int id)
    {
        try
        {
            var test = await _duyuMotorTestService.TestGetirAsync(id);
            if (test == null)
            {
                TempData["ErrorMessage"] = "Test bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            await _duyuMotorTestService.AnalizYapAsync(test);
            
            TempData["SuccessMessage"] = "Analiz başarıyla yeniden yapıldı.";
            return RedirectToAction(nameof(AnalizSonucu), new { id = id });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Duyu Motor analiz yeniden yapılırken hata oluştu. ID: {Id}", id);
            TempData["ErrorMessage"] = "Analiz yeniden yapılırken bir hata oluştu.";
            return RedirectToAction(nameof(Index));
        }
    }

    #endregion

    #region Rapor İşlemleri

    /// <summary>
    /// 📄 PDF rapor oluşturma
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> PdfRapor(int id)
    {
        try
        {
            var pdfBytes = await _duyuMotorTestService.PdfRaporOlusturAsync(id);
            return File(pdfBytes, "application/pdf", $"DuyuMotor_Rapor_{id}.pdf");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Duyu Motor PDF rapor oluşturulurken hata oluştu. ID: {Id}", id);
            TempData["ErrorMessage"] = "PDF rapor oluşturulurken bir hata oluştu.";
            return RedirectToAction(nameof(AnalizSonucu), new { id = id });
        }
    }

    #endregion

    #region API Endpoints

    /// <summary>
    /// 🔍 Arama API
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Arama(string q)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(q))
                return Json(new List<object>());

            var sonuclar = await _duyuMotorTestService.TestAraAsync(q);
            var jsonSonuclar = sonuclar.Select(t => new
            {
                id = t.Id,
                danisanAdi = t.Danisan.AdSoyad,
                terapistAdi = t.Terapist.AdSoyad,
                cocukAdi = t.CocukAdi,
                testTarihi = t.TestTarihi.ToString("dd.MM.yyyy"),
                riskSeviyesi = t.GenelRiskSeviyesi.ToString()
            });

            return Json(jsonSonuclar);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Duyu Motor arama yapılırken hata oluştu. Arama: {Arama}", q);
            return Json(new List<object>());
        }
    }

    #endregion

    #region Helper Methods


    /// <summary>
    /// 📋 Dropdown verilerini hazırla
    /// </summary>
    private Task DropdownVerileriniHazirlaAsync()
    {
        return Task.Run(() =>
        {
            try
            {
                // Danışanlar listesi
                var danisanlar = _context.Danisanlar
                    .Where(d => d.AktifMi)
                    .OrderBy(d => d.AdSoyad)
                    .Select(d => new SelectListItem
                    {
                        Value = d.Id.ToString(),
                        Text = d.AdSoyad
                    })
                    .ToList();

                // Terapistler listesi
                var terapistler = _context.Terapistler
                    .Where(t => t.AktifMi && !t.KurumdanAyrildiMi)
                    .OrderBy(t => t.AdSoyad)
                    .Select(t => new SelectListItem
                    {
                        Value = t.Id.ToString(),
                        Text = t.AdSoyad
                    })
                    .ToList();

                // Cinsiyet seçenekleri
                var cinsiyetler = new List<SelectListItem>
                {
                    new() { Value = "Erkek", Text = "Erkek" },
                    new() { Value = "Kız", Text = "Kız" }
                };

                ViewBag.Danisanlar = danisanlar;
                ViewBag.Terapistler = terapistler;
                ViewBag.Cinsiyetler = cinsiyetler;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Duyu Motor dropdown verileri hazırlanırken hata oluştu");
            }
        });
    }

    #endregion
}
