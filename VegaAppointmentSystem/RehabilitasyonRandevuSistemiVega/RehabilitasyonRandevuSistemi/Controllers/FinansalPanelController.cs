using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RehabilitasyonRandevuSistemi.Data;
using RehabilitasyonRandevuSistemi.Models.ViewModels;
using RehabilitasyonRandevuSistemi.Services;

namespace RehabilitasyonRandevuSistemi.Controllers;

/// <summary>
/// 🏦 Hibrit Finansal Panel Controller
/// Mevcut Cari, Odeme ve GiderPaneli sistemlerini birleştiren ana controller
/// </summary>
[Authorize(Roles = "Admin,Yetkili")]
public class FinansalPanelController : BaseController
{
    private readonly IFinansalPanelService _finansalPanelService;
    private readonly IOdemeService _odemeService;
    private readonly IBakiyeService _bakiyeService;
    private readonly IGiderPaneliService _giderPaneliService;
    private readonly ApplicationDbContext _context;
    private readonly ILogger<FinansalPanelController> _logger;

    public FinansalPanelController(
        IFinansalPanelService finansalPanelService,
        IOdemeService odemeService,
        IBakiyeService bakiyeService,
        IGiderPaneliService giderPaneliService,
        ICacheService cacheService,
        IHelperService helperService,
        ApplicationDbContext context,
        ILogger<FinansalPanelController> logger)
        : base(logger, cacheService, null, helperService)
    {
        _finansalPanelService = finansalPanelService;
        _odemeService = odemeService;
        _bakiyeService = bakiyeService;
        _giderPaneliService = giderPaneliService;
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// 🏠 Ana dashboard sayfası
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Index(string? tab = null, FinansalFiltreViewModel? filtreler = null)
    {
        try
        {
            var userId = GetCurrentUserId() ?? 0;
            
            if (userId == 0)
            {
                SetErrorMessage("Kullanıcı bilgisi alınamadı.");
                return RedirectToAction("Index", "Home");
            }

            // Dashboard verilerini getir
            var model = await _finansalPanelService.GetDashboardDataAsync(userId, filtreler);
            
            // Aktif tab'ı ayarla
            model.AktifTab = tab ?? "genel";

            // Başarı/hata mesajlarını ayarla
            if (TempData["BasariMesaji"] != null)
                model.SuccessMessage = TempData["BasariMesaji"]?.ToString();
            
            if (TempData["HataMesaji"] != null)
                model.ErrorMessage = TempData["HataMesaji"]?.ToString();

            LogAction("View", "FinansalPanel", null, new { Tab = model.AktifTab });
            return View(model);
        }
        catch (Exception ex)
        {
            LogError("Index", "FinansalPanel", ex);
            SetErrorMessage("Dashboard verileri yüklenirken hata oluştu.");
            return RedirectToAction("Index", "Home");
        }
    }



    /// <summary>
    /// 📊 AJAX - Özet kartları verilerini getir
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetOzetKartlari()
    {
        try
        {
            var userId = GetCurrentUserId() ?? 0;
            
            if (userId == 0)
                return UnauthorizedJson("Kullanıcı bilgisi alınamadı.");

            var ozetKartlari = await _finansalPanelService.GetOzetKartlariAsync(userId);

            return SuccessResponse(ozetKartlari);
        }
        catch (Exception ex)
        {
            LogError("GetOzetKartlari", "FinansalPanel", ex);
            return ErrorResponse("Özet kartları getirilirken hata oluştu.");
        }
    }

    /// <summary>
    /// 🔄 AJAX - Dashboard'u yenile
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> RefreshDashboard()
    {
        try
        {
            var userId = GetCurrentUserId() ?? 0;
            
            if (userId == 0)
                return UnauthorizedJson("Kullanıcı bilgisi alınamadı.");

            var result = await _finansalPanelService.RefreshDashboardAsync(userId);

            if (result)
            {
                return SuccessResponse<object>(new { }, "Dashboard başarıyla yenilendi.");
            }
            else
            {
                return ErrorResponse("Dashboard yenilenirken hata oluştu.");
            }
        }
        catch (Exception ex)
        {
            LogError("RefreshDashboard", "FinansalPanel", ex);
            return ErrorResponse("Dashboard yenilenirken hata oluştu.");
        }
    }




    /// <summary>
    /// 📋 AJAX - Cari verilerini getir
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetCariData(int page = 1, int pageSize = 20, FinansalFiltreViewModel? filter = null)
    {
        try
        {
            var userId = GetCurrentUserId() ?? 0;
            
            if (userId == 0)
                return UnauthorizedJson("Kullanıcı bilgisi alınamadı.");

            var cariVerileri = await _finansalPanelService.GetCariOzetleriAsync(userId, page, pageSize, filter);

            return SuccessResponse(cariVerileri);
        }
        catch (Exception ex)
        {
            LogError("GetCariData", "FinansalPanel", ex);
            return ErrorResponse("Cari verileri getirilirken hata oluştu.");
        }
    }

    /// <summary>
    /// 💰 AJAX - Ödeme verilerini getir
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetOdemeData(int page = 1, int pageSize = 20, DateTime? baslangic = null, DateTime? bitis = null)
    {
        try
        {
            var userId = GetCurrentUserId() ?? 0;
            
            if (userId == 0)
                return UnauthorizedJson("Kullanıcı bilgisi alınamadı.");

            var odemeVerileri = await _finansalPanelService.GetSonOdemelerPagedAsync(userId, page, pageSize, baslangic, bitis);

            return SuccessResponse(odemeVerileri);
        }
        catch (Exception ex)
        {
            LogError("GetOdemeData", "FinansalPanel", ex);
            return ErrorResponse("Ödeme verileri getirilirken hata oluştu.");
        }
    }

    /// <summary>
    /// 📊 AJAX - Kategori dağılımını getir
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetKategoriDagilimi(DateTime? baslangic = null, DateTime? bitis = null)
    {
        try
        {
            var userId = GetCurrentUserId() ?? 0;
            
            if (userId == 0)
                return UnauthorizedJson("Kullanıcı bilgisi alınamadı.");

            var filtreler = new FinansalFiltreViewModel
            {
                BaslangicTarihi = baslangic,
                BitisTarihi = bitis
            };

            var kategoriDagilimi = await _finansalPanelService.GetKategoriDagilimiAsync(userId, filtreler);

            return SuccessResponse(kategoriDagilimi);
        }
        catch (Exception ex)
        {
            LogError("GetKategoriDagilimi", "FinansalPanel", ex);
            return ErrorResponse("Kategori dağılımı getirilirken hata oluştu.");
        }
    }

    /// <summary>
    /// 📊 AJAX - Borçlu danışanlar listesi
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetBorcluDanisanlar(decimal minBorc = 0)
    {
        try
        {
            var userId = GetCurrentUserId() ?? 0;
            
            if (userId == 0)
                return UnauthorizedJson("Kullanıcı bilgisi alınamadı.");

            var borcluDanisanlar = await _finansalPanelService.GetBorcluDanisanlarAsync(userId, minBorc);

            return SuccessResponse(borcluDanisanlar);
        }
        catch (Exception ex)
        {
            LogError("GetBorcluDanisanlar", "FinansalPanel", ex);
            return ErrorResponse("Borçlu danışanlar getirilirken hata oluştu.");
        }
    }

    /// <summary>
    /// 📊 AJAX - Performans metrikleri
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetPerformansMetrikleri()
    {
        try
        {
            var userId = GetCurrentUserId() ?? 0;
            
            if (userId == 0)
                return UnauthorizedJson("Kullanıcı bilgisi alınamadı.");

            var metrikler = await _finansalPanelService.GetPerformansMetrikleriAsync(userId);

            return SuccessResponse(metrikler);
        }
        catch (Exception ex)
        {
            LogError("GetPerformansMetrikleri", "FinansalPanel", ex);
            return ErrorResponse("Performans metrikleri getirilirken hata oluştu.");
        }
    }

    /// <summary>
    /// 📊 AJAX - Finansal özet raporu
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetFinansalOzetRaporu(DateTime baslangic, DateTime bitis)
    {
        try
        {
            var userId = GetCurrentUserId() ?? 0;
            
            if (userId == 0)
                return UnauthorizedJson("Kullanıcı bilgisi alınamadı.");

            // Tarih validasyonu
            if (!IsValidDateRange(baslangic, bitis))
            {
                return ErrorResponse("Başlangıç tarihi bitiş tarihinden sonra olamaz.");
            }

            var rapor = await _finansalPanelService.GetFinansalOzetRaporuAsync(userId, baslangic, bitis);

            return SuccessResponse(rapor);
        }
        catch (Exception ex)
        {
            LogError("GetFinansalOzetRaporu", "FinansalPanel", ex);
            return ErrorResponse("Finansal özet raporu getirilirken hata oluştu.");
        }
    }

    /// <summary>
    /// 📈 AJAX - Trend verilerini getir
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetTrendData(int gunSayisi = 7)
    {
        try
        {
            var userId = GetCurrentUserId() ?? 0;
            
            if (userId == 0)
                return UnauthorizedJson("Kullanıcı bilgisi alınamadı.");

            var trendVerileri = await _finansalPanelService.GetTrendVerileriAsync(userId, gunSayisi);

            return SuccessResponse(trendVerileri);
        }
        catch (Exception ex)
        {
            LogError("GetTrendData", "FinansalPanel", ex);
            return ErrorResponse("Trend verileri getirilirken hata oluştu.");
        }
    }


    /// <summary>
    /// 💰 AJAX - Hızlı ödeme formu
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> HizliOdemeForm()
    {
        try
        {
            var danisanlar = await _bakiyeService.GetAllDanisanBakiyeAsync();
            var model = new OdemeViewModel 
            { 
                Tarih = DateTime.Now,
                OdemeAlindi = true
            };

            ViewBag.Danisanlar = danisanlar.Select(d => new { 
                Id = d.DanisanId, 
                AdSoyad = d.AdSoyad 
            }).ToList();

            return PartialView("_HizliOdemeForm", model);
        }
        catch (Exception ex)
        {
            LogError("HizliOdemeForm", "FinansalPanel", ex);
            return Content("<div class='alert alert-danger'>Form yüklenirken hata oluştu.</div>");
        }
    }

    /// <summary>
    /// 💰 AJAX - Hızlı ödeme ekleme
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> HizliOdemeEkle([FromBody] OdemeViewModel model)
    {
        try
        {
            var userId = GetCurrentUserId() ?? 0;
            
            if (userId == 0)
                return UnauthorizedJson("Kullanıcı bilgisi alınamadı.");

            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                return ErrorResponse($"Validasyon hatası: {string.Join(", ", errors)}");
            }

            var result = await _odemeService.AddViewModelAsync(model, userId);

            if (result)
            {
                // Cache'i temizle
                await _finansalPanelService.RefreshDashboardAsync(userId);
                return SuccessResponse("Ödeme başarıyla eklendi.");
            }
            else
            {
                return ErrorResponse("Ödeme eklenirken bir hata oluştu.");
            }
        }
        catch (Exception ex)
        {
            LogError("HizliOdemeEkle", "FinansalPanel", ex);
            return ErrorResponse("Ödeme eklenirken hata oluştu.");
        }
    }

    /// <summary>
    /// 👨‍⚕️ AJAX - Terapist listesi
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetTerapistler()
    {
        try
        {
            var terapistler = await _context.Terapistler
                .Where(t => t.AktifMi)
                .Select(t => new { id = t.Id, adSoyad = t.AdSoyad })
                .ToListAsync();

            return SuccessResponse(terapistler);
        }
        catch (Exception ex)
        {
            LogError("GetTerapistler", "FinansalPanel", ex);
            return ErrorResponse("Terapist listesi getirilirken hata oluştu.");
        }
    }

    /// <summary>
    /// 🏷️ AJAX - Uzmanlık alanları listesi
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetUzmanlikAlanlari()
    {
        try
        {
            var uzmanlikAlanlari = await _context.UzmanlikAlaniKategorileri
                .Where(u => u.AktifMi)
                .Select(u => new { id = u.Id, ad = u.Ad })
                .ToListAsync();

            return SuccessResponse(uzmanlikAlanlari);
        }
        catch (Exception ex)
        {
            LogError("GetUzmanlikAlanlari", "FinansalPanel", ex);
            return ErrorResponse("Uzmanlık alanları listesi getirilirken hata oluştu.");
        }
    }

    /// <summary>
    /// 🔔 AJAX - Toplu hatırlatma gönder
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> SendBulkReminders([FromBody] BulkReminderRequest request)
    {
        try
        {
            var userId = GetCurrentUserId() ?? 0;
            
            if (userId == 0)
                return UnauthorizedJson("Kullanıcı bilgisi alınamadı.");

            if (request.DanisanIds == null || !request.DanisanIds.Any())
                return ErrorResponse("Danışan seçilmedi.");

            // Get danisan details
            var danisanlar = await _context.Danisanlar
                .Where(d => request.DanisanIds.Contains(d.Id) && d.AktifMi)
                .Select(d => new { d.Id, d.AdSoyad, d.Telefon, d.Email })
                .ToListAsync();

            int sentCount = 0;
            foreach (var danisan in danisanlar)
            {
                // TODO: Implement actual reminder sending (SMS/Email)
                // For now, just log the action
                _logger.LogInformation("Hatırlatma gönderildi: {DanisanAdi} - {Telefon}", danisan.AdSoyad, danisan.Telefon);
                sentCount++;
            }

            return SuccessResponse(new { sentCount = sentCount, totalCount = danisanlar.Count });
        }
        catch (Exception ex)
        {
            LogError("SendBulkReminders", "FinansalPanel", ex);
            return ErrorResponse("Hatırlatma gönderilirken hata oluştu.");
        }
    }

    /// <summary>
    /// 💰 AJAX - Toplu ödeme modal
    /// </summary>
    [HttpGet]
    public IActionResult BulkPaymentModal()
    {
        return PartialView("_BulkPaymentModal");
    }

    /// <summary>
    /// 💰 AJAX - Toplu ödeme işlemi
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> ProcessBulkPayment([FromBody] BulkPaymentRequest request)
    {
        try
        {
            var userId = GetCurrentUserId() ?? 0;
            
            if (userId == 0)
                return UnauthorizedJson("Kullanıcı bilgisi alınamadı.");

            if (request.DanisanIds == null || !request.DanisanIds.Any())
                return ErrorResponse("Danışan seçilmedi.");

            if (request.Tutar <= 0)
                return ErrorResponse("Geçerli bir tutar giriniz.");

            int successCount = 0;
            foreach (var danisanId in request.DanisanIds)
            {
                var odeme = new OdemeViewModel
                {
                    DanisanId = danisanId,
                    Tutar = request.Tutar,
                    Tarih = request.Tarih,
                    Aciklama = request.Aciklama,
                    OdemeAlindi = true
                };

                var result = await _odemeService.AddViewModelAsync(odeme, userId);
                if (result) successCount++;
            }

            // Cache'i temizle
            await _finansalPanelService.RefreshDashboardAsync(userId);

            return SuccessResponse(new { successCount = successCount, totalCount = request.DanisanIds.Count });
        }
        catch (Exception ex)
        {
            LogError("ProcessBulkPayment", "FinansalPanel", ex);
            return ErrorResponse("Toplu ödeme işlenirken hata oluştu.");
        }
    }

}
