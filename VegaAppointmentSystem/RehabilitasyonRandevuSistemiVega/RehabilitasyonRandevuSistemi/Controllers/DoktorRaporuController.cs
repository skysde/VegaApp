using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using RehabilitasyonRandevuSistemi.Models;
using RehabilitasyonRandevuSistemi.Models.Enums;
using RehabilitasyonRandevuSistemi.Models.ViewModels;
using RehabilitasyonRandevuSistemi.Services;
using System.Security.Claims;

namespace RehabilitasyonRandevuSistemi.Controllers;

/// <summary>
/// 🏥 Doktor raporu işlemleri için controller
/// </summary>
[Authorize]
public class DoktorRaporuController : BaseController
{
    private readonly IDoktorRaporuService _doktorRaporuService;
    private readonly IDanisanService _danisanService;
    private readonly ITerapistService _terapistService;
    private readonly ILogger<DoktorRaporuController> _logger;

    public DoktorRaporuController(
        IDoktorRaporuService doktorRaporuService,
        IDanisanService danisanService,
        ITerapistService terapistService,
        ILogger<DoktorRaporuController> logger) : base(logger)
    {
        _doktorRaporuService = doktorRaporuService;
        _danisanService = danisanService;
        _terapistService = terapistService;
        _logger = logger;
    }

    /// <summary>
    /// Ana sayfa - Tüm raporları listeler
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Index(int page = 1, int pageSize = 10, string? searchTerm = null, RaporDurumu? raporDurumu = null)
    {
        try
        {
            var (items, totalCount, pageCount) = await _doktorRaporuService.GetPaginatedAsync(page, pageSize, searchTerm, raporDurumu);
            
            ViewData["CurrentPage"] = page;
            ViewData["PageSize"] = pageSize;
            ViewData["TotalPages"] = pageCount;
            ViewData["TotalCount"] = totalCount;
            ViewData["SearchTerm"] = searchTerm;
            ViewData["RaporDurumu"] = raporDurumu;
            ViewData["HasPreviousPage"] = page > 1;
            ViewData["HasNextPage"] = page < pageCount;

            // Rapor durumu dropdown'u için
            ViewData["RaporDurumlari"] = GetRaporDurumuSelectList();

            return View(items);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Doktor raporları listelenirken hata oluştu");
            TempData["ErrorMessage"] = "Raporlar listelenirken bir hata oluştu.";
            return View(new List<DoktorRaporuListViewModel>());
        }
    }

    /// <summary>
    /// Rapor detayını gösterir
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Detay(int id)
    {
        try
        {
            var rapor = await _doktorRaporuService.GetByIdAsync(id);
            if (rapor == null)
            {
                TempData["ErrorMessage"] = "Rapor bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            return View(rapor);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ ID {Id} doktor raporu detayı getirilirken hata oluştu", id);
            TempData["ErrorMessage"] = "Rapor detayı getirilirken bir hata oluştu.";
            return RedirectToAction(nameof(Index));
        }
    }

    /// <summary>
    /// Yeni rapor oluşturma sayfası
    /// </summary>
    [HttpGet]
    [Authorize(Roles = "Admin,Yetkili,Terapist")]
    public async Task<IActionResult> Olustur(int? danisanId = null, int? doktorId = null, string? doktorAdi = null, string? doktorUzmanlik = null, string? doktorKurum = null)
    {
        try
        {
            var model = new DoktorRaporuViewModel
            {
                RaporTarihi = DateTime.Today,
                RaporTuru = "Otizm Tanı ve Rehabilitasyon Raporu"
            };

            // Eğer danışan ID'si verilmişse, danışan bilgilerini otomatik doldur
            if (danisanId.HasValue)
            {
                model = await _doktorRaporuService.FillDanisanBilgileriAsync(danisanId.Value);
                model.RaporTarihi = DateTime.Today;
                model.RaporTuru = "Otizm Tanı ve Rehabilitasyon Raporu";
            }

            // Doktor bilgilerini URL parametrelerinden doldur
            if (!string.IsNullOrEmpty(doktorAdi))
            {
                model.DoktorAdi = doktorAdi;
            }
            if (!string.IsNullOrEmpty(doktorUzmanlik))
            {
                model.DoktorUzmanlik = doktorUzmanlik;
            }
            if (!string.IsNullOrEmpty(doktorKurum))
            {
                model.DoktorKurum = doktorKurum;
            }

            // Dropdown listelerini doldur
            await FillDropdownLists(model);

            return View(model);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Yeni doktor raporu oluşturma sayfası getirilirken hata oluştu");
            TempData["ErrorMessage"] = "Sayfa yüklenirken bir hata oluştu.";
            return RedirectToAction(nameof(Index));
        }
    }

    /// <summary>
    /// Yeni rapor oluşturma işlemi
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Yetkili,Terapist")]
    public async Task<IActionResult> Olustur(DoktorRaporuViewModel model)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                await FillDropdownLists(model);
                return View(model);
            }

            var currentUserId = GetCurrentUserId() ?? 0;
            var success = await _doktorRaporuService.CreateAsync(model, currentUserId);

            if (success)
            {
                TempData["SuccessMessage"] = "Doktor raporu başarıyla oluşturuldu.";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                TempData["ErrorMessage"] = "Doktor raporu oluşturulurken bir hata oluştu.";
                await FillDropdownLists(model);
                return View(model);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Doktor raporu oluşturulurken hata oluştu");
            TempData["ErrorMessage"] = "Doktor raporu oluşturulurken bir hata oluştu.";
            await FillDropdownLists(model);
            return View(model);
        }
    }

    /// <summary>
    /// Rapor düzenleme sayfası
    /// </summary>
    [HttpGet]
    [Authorize(Roles = "Admin,Yetkili,Terapist")]
    public async Task<IActionResult> Duzenle(int id)
    {
        try
        {
            var rapor = await _doktorRaporuService.GetByIdAsync(id);
            if (rapor == null)
            {
                TempData["ErrorMessage"] = "Rapor bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            // Sadece taslak ve reddedilen raporlar düzenlenebilir
            if (!rapor.RaporDuzenlenebilirMi)
            {
                TempData["ErrorMessage"] = "Bu rapor düzenlenemez durumda.";
                return RedirectToAction(nameof(Detay), new { id });
            }

            // Dropdown listelerini doldur
            await FillDropdownLists(rapor);

            return View(rapor);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ ID {Id} doktor raporu düzenleme sayfası getirilirken hata oluştu", id);
            TempData["ErrorMessage"] = "Sayfa yüklenirken bir hata oluştu.";
            return RedirectToAction(nameof(Index));
        }
    }

    /// <summary>
    /// Rapor düzenleme işlemi
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Yetkili,Terapist")]
    public async Task<IActionResult> Duzenle(DoktorRaporuViewModel model)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                await FillDropdownLists(model);
                return View(model);
            }

            var currentUserId = GetCurrentUserId() ?? 0;
            var success = await _doktorRaporuService.UpdateAsync(model, currentUserId);

            if (success)
            {
                TempData["SuccessMessage"] = "Doktor raporu başarıyla güncellendi.";
                return RedirectToAction(nameof(Detay), new { id = model.Id });
            }
            else
            {
                TempData["ErrorMessage"] = "Doktor raporu güncellenirken bir hata oluştu.";
                await FillDropdownLists(model);
                return View(model);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ ID {Id} doktor raporu güncellenirken hata oluştu", model.Id);
            TempData["ErrorMessage"] = "Doktor raporu güncellenirken bir hata oluştu.";
            await FillDropdownLists(model);
            return View(model);
        }
    }


    /// <summary>
    /// Rapor silme işlemi
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Yetkili,Terapist")]
    public async Task<IActionResult> Sil(int id)
    {
        try
        {
            var currentUserId = GetCurrentUserId() ?? 0;
            var success = await _doktorRaporuService.DeleteAsync(id, currentUserId);

            if (success)
            {
                TempData["SuccessMessage"] = "Doktor raporu başarıyla silindi.";
            }
            else
            {
                TempData["ErrorMessage"] = "Doktor raporu silinirken bir hata oluştu.";
            }

            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ ID {Id} doktor raporu silinirken hata oluştu", id);
            TempData["ErrorMessage"] = "Doktor raporu silinirken bir hata oluştu.";
            return RedirectToAction(nameof(Index));
        }
    }

    /// <summary>
    /// Rapor onaylama işlemi
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Onayla(int id)
    {
        try
        {
            var currentUserId = GetCurrentUserId() ?? 0;
            var success = await _doktorRaporuService.ApproveAsync(id, currentUserId);

            if (success)
            {
                TempData["SuccessMessage"] = "Doktor raporu onaylandı.";
            }
            else
            {
                TempData["ErrorMessage"] = "Doktor raporu onaylanırken bir hata oluştu.";
            }

            return RedirectToAction(nameof(Detay), new { id });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ ID {Id} doktor raporu onaylanırken hata oluştu", id);
            TempData["ErrorMessage"] = "Doktor raporu onaylanırken bir hata oluştu.";
            return RedirectToAction(nameof(Index));
        }
    }

    /// <summary>
    /// Rapor reddetme işlemi
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Reddet(int id, string reason)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(reason))
            {
                TempData["ErrorMessage"] = "Red nedeni belirtilmelidir.";
                return RedirectToAction(nameof(Detay), new { id });
            }

            var currentUserId = GetCurrentUserId() ?? 0;
            var success = await _doktorRaporuService.RejectAsync(id, reason, currentUserId);

            if (success)
            {
                TempData["SuccessMessage"] = "Doktor raporu reddedildi.";
            }
            else
            {
                TempData["ErrorMessage"] = "Doktor raporu reddedilirken bir hata oluştu.";
            }

            return RedirectToAction(nameof(Detay), new { id });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ ID {Id} doktor raporu reddedilirken hata oluştu", id);
            TempData["ErrorMessage"] = "Doktor raporu reddedilirken bir hata oluştu.";
            return RedirectToAction(nameof(Index));
        }
    }

    /// <summary>
    /// Rapor yayınlama işlemi
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Yayinla(int id)
    {
        try
        {
            var currentUserId = GetCurrentUserId() ?? 0;
            var success = await _doktorRaporuService.PublishAsync(id, currentUserId);

            if (success)
            {
                TempData["SuccessMessage"] = "Doktor raporu yayınlandı.";
            }
            else
            {
                TempData["ErrorMessage"] = "Doktor raporu yayınlanırken bir hata oluştu.";
            }

            return RedirectToAction(nameof(Detay), new { id });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ ID {Id} doktor raporu yayınlanırken hata oluştu", id);
            TempData["ErrorMessage"] = "Doktor raporu yayınlanırken bir hata oluştu.";
            return RedirectToAction(nameof(Index));
        }
    }


    /// <summary>
    /// Danışan bilgilerini AJAX ile getir
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> DanisanBilgileri(int danisanId)
    {
        try
        {
            _logger.LogInformation("🔍 Danışan bilgileri isteniyor: {DanisanId}", danisanId);
            
            var model = await _doktorRaporuService.FillDanisanBilgileriAsync(danisanId);
            
            // Seans istatistiklerini al
            var seansIstatistikleri = await _doktorRaporuService.GetSeansIstatistikleriAsync(danisanId);
            
            // Debug için log
            _logger.LogInformation("📋 Danışan bilgileri alındı: {DanisanAdi}, AnaTani: {AnaTani}", 
                model.DanisanAdi, model.AnaTani);
            
            // JSON response'u daha detaylı hazırla
            var response = new
            {
                success = true,
                data = new
                {
                    // Temel bilgiler
                    danisanId = model.DanisanId,
                    danisanAdi = model.DanisanAdi,
                    dogumTarihi = model.DogumTarihi?.ToString("yyyy-MM-dd"),
                    tcKimlikNo = model.TcKimlikNo,
                    telefon = model.Telefon,
                    eposta = model.Eposta,
                    adres = model.Adres,
                    
                    // Tıbbi bilgiler
                    anaTani = model.AnaTani,
                    taniDetaylari = model.TaniDetaylari,
                    taniTarihi = model.TaniTarihi?.ToString("yyyy-MM-dd"),
                    engelTuru = model.EngelTuru,
                    engelOrani = model.EngelOrani,
                    kullandigiIlaclar = model.KullandigiIlaclar,
                    ilacDozlari = model.IlacDozlari,
                    rehabilitasyonBaslangicTarihi = model.RehabilitasyonBaslangicTarihi.ToString("yyyy-MM-dd"),
                    
                    // Seans istatistikleri
                    seansIstatistikleri = new
                    {
                        toplamSeans = seansIstatistikleri.ToplamSeans,
                        katilimSaglananSeans = seansIstatistikleri.KatilimSaglananSeans,
                        katilimOrani = seansIstatistikleri.KatilimOrani,
                        devamsizlikSayisi = seansIstatistikleri.ToplamSeans - seansIstatistikleri.KatilimSaglananSeans
                    }
                }
            };
            
            _logger.LogInformation("✅ Danışan bilgileri JSON'a dönüştürüldü");
            return Json(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Danışan ID {DanisanId} bilgileri getirilirken hata oluştu", danisanId);
            return Json(new { success = false, message = "Danışan bilgileri getirilemedi: " + ex.Message });
        }
    }

    /// <summary>
    /// Danışan için doktor önerilerini getirir
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetDoktorOnerileri(int danisanId)
    {
        try
        {
            _logger.LogInformation("🔍 Doktor önerileri isteniyor: {DanisanId}", danisanId);
            
            var oneriler = await _doktorRaporuService.GetDoktorOnerileriAsync(danisanId);
            
            _logger.LogInformation("✅ {Count} doktor önerisi bulundu", oneriler.Count);
            return Json(new { success = true, data = oneriler });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Doktor önerileri getirilirken hata oluştu: {DanisanId}", danisanId);
            return Json(new { success = false, message = "Doktor önerileri getirilemedi: " + ex.Message });
        }
    }

    /// <summary>
    /// Doktor arama yapar
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> SearchDoktorlar(string searchTerm)
    {
        try
        {
            _logger.LogInformation("🔍 Doktor arama yapılıyor: {SearchTerm}", searchTerm);
            
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return Json(new { success = true, data = new List<object>() });
            }
            
            var doktorlar = await _doktorRaporuService.SearchDoktorlarAsync(searchTerm);
            
            _logger.LogInformation("✅ {Count} doktor bulundu", doktorlar.Count);
            return Json(new { success = true, data = doktorlar });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Doktor arama sırasında hata oluştu: {SearchTerm}", searchTerm);
            return Json(new { success = false, message = "Doktor arama yapılamadı: " + ex.Message });
        }
    }

    /// <summary>
    /// Doktor bilgilerini getirir
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetDoktorBilgileri(int doktorId)
    {
        try
        {
            _logger.LogInformation("🔍 Doktor bilgileri isteniyor: {DoktorId}", doktorId);
            
            var doktor = await _doktorRaporuService.GetDoktorBilgileriAsync(doktorId);
            
            if (doktor == null)
            {
                _logger.LogWarning("⚠️ Doktor bulunamadı: {DoktorId}", doktorId);
                return Json(new { success = false, message = "Doktor bulunamadı" });
            }
            
            _logger.LogInformation("✅ Doktor bilgileri alındı: {DoktorAdi}", doktor.AdSoyad);
            return Json(new { success = true, data = doktor });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Doktor bilgileri getirilirken hata oluştu: {DoktorId}", doktorId);
            return Json(new { success = false, message = "Doktor bilgileri getirilemedi: " + ex.Message });
        }
    }

    /// <summary>
    /// Rapor numarası oluştur
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> RaporNumarasiOlustur()
    {
        try
        {
            var raporNumarasi = await _doktorRaporuService.GenerateRaporNumarasiAsync();
            return Json(new { success = true, raporNumarasi });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Rapor numarası oluşturulurken hata oluştu");
            return Json(new { success = false, message = "Rapor numarası oluşturulamadı." });
        }
    }


    #region Helper Methods

    /// <summary>
    /// Dropdown listelerini doldurur
    /// </summary>
    private async Task FillDropdownLists(DoktorRaporuViewModel model)
    {
        try
        {
            // Danışanlar dropdown'u
            model.Danisanlar = await GetDanisanlarSelectList();

            // Terapistler dropdown'u
            model.Terapistler = await GetTerapistlerSelectList();

            // Rapor durumları dropdown'u
            model.RaporDurumlari = GetRaporDurumuSelectList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Dropdown listeleri doldurulurken hata oluştu");
        }
    }

    /// <summary>
    /// Danışanlar select list'i getirir
    /// </summary>
    private async Task<List<SelectListItem>> GetDanisanlarSelectList()
    {
        try
        {
            var danisanlar = await _danisanService.GetAllAsync();
            return danisanlar.Select(d => new SelectListItem
            {
                Value = d.Id.ToString(),
                Text = $"{d.AdSoyad} - {d.TcKimlikNo}"
            }).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Danışanlar select list'i alınırken hata oluştu");
            return new List<SelectListItem>();
        }
    }

    /// <summary>
    /// Terapistler select list'i getirir
    /// </summary>
    private async Task<List<SelectListItem>> GetTerapistlerSelectList()
    {
        try
        {
            var terapistler = await _terapistService.GetAllAsync();
            return terapistler.Select(t => new SelectListItem
            {
                Value = t.Id.ToString(),
                Text = $"{t.AdSoyad} - {t.UzmanlikAlaniAdi ?? "Uzmanlık Alanı Belirtilmemiş"}"
            }).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Terapistler select list'i alınırken hata oluştu");
            return new List<SelectListItem>();
        }
    }

    /// <summary>
    /// Rapor durumları select list'i getirir
    /// </summary>
    private List<SelectListItem> GetRaporDurumuSelectList()
    {
        return new List<SelectListItem>
        {
            new() { Value = "1", Text = "Taslak" },
            new() { Value = "2", Text = "Onay Bekliyor" },
            new() { Value = "3", Text = "Onaylandı" },
            new() { Value = "4", Text = "Reddedildi" },
            new() { Value = "5", Text = "Yayınlandı" }
        };
    }



    #endregion


}
