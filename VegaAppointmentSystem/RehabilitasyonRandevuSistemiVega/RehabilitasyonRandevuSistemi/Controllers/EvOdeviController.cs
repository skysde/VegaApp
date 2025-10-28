using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RehabilitasyonRandevuSistemi.Models.ViewModels;
using RehabilitasyonRandevuSistemi.Models.Enums;
using RehabilitasyonRandevuSistemi.Services;
using RehabilitasyonRandevuSistemi.Validators;
using RehabilitasyonRandevuSistemi.Data;
using FluentValidation;

namespace RehabilitasyonRandevuSistemi.Controllers;

/// <summary>
/// 📚 Ev ödevleri yönetimi için controller
/// </summary>
public class EvOdeviController : BaseController
{
    private readonly IEvOdeviService _evOdeviService;
    private readonly ILogger<EvOdeviController> _logger;
    private readonly IValidator<EvOdeviViewModel> _validator;
    private readonly ApplicationDbContext _context;

    public EvOdeviController(IEvOdeviService evOdeviService, ILogger<EvOdeviController> logger, IValidator<EvOdeviViewModel> validator, ApplicationDbContext context, ICacheService? cacheService = null, IUnitOfWork? unitOfWork = null, IHelperService? helperService = null) 
        : base(logger, cacheService, unitOfWork, helperService)
    {
        _evOdeviService = evOdeviService;
        _logger = logger;
        _validator = validator;
        _context = context;
    }

    /// <summary>
    /// Ev ödevleri listesi
    /// </summary>
    public async Task<IActionResult> Index(string? tip = null, int? terapistId = null, int? danisanId = null, OdevDurumu? durum = null)
    {
        try
        {
            IEnumerable<Models.EvOdevi> odevler;

            // Filtreleme
            if (!string.IsNullOrEmpty(tip))
            {
                switch (tip.ToLower())
                {
                    case "terapist" when terapistId.HasValue:
                        odevler = await _evOdeviService.TerapistOdevleriniGetirAsync(terapistId.Value);
                        break;
                    case "danisan" when danisanId.HasValue:
                        odevler = await _evOdeviService.DanisanOdevleriniGetirAsync(danisanId.Value);
                        break;
                    default:
                        odevler = await _evOdeviService.AktifOdevleriGetirAsync();
                        break;
                }
            }
            else if (durum.HasValue)
            {
                odevler = await _evOdeviService.DurumaGoreOdevleriGetirAsync(durum.Value);
            }
            else
            {
                odevler = await _evOdeviService.AktifOdevleriGetirAsync();
            }

            // ViewData'ları hazırla
            ViewData["Tip"] = tip;
            ViewData["TerapistId"] = terapistId;
            ViewData["DanisanId"] = danisanId;
            ViewData["Durum"] = durum;
            ViewData["OdevDurumlari"] = Enum.GetValues<OdevDurumu>()
                .Select(d => new SelectListItem
                {
                    Value = ((int)d).ToString(),
                    Text = d switch
                    {
                        OdevDurumu.Verildi => "Verildi",
                        OdevDurumu.TeslimEdildi => "Teslim Edildi",
                        OdevDurumu.Degerlendirildi => "Değerlendirildi",
                        OdevDurumu.Tamamlandi => "Tamamlandı",
                        _ => d.ToString()
                    }
                }).ToList();

            return View(odevler);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ev ödevleri listesi getirilirken hata oluştu");
            TempData["ErrorMessage"] = "Ev ödevleri listesi yüklenirken bir hata oluştu.";
            return View(new List<Models.EvOdevi>());
        }
    }

    /// <summary>
    /// Ev ödevi detayları
    /// </summary>
    public async Task<IActionResult> Detay(int id)
    {
        try
        {
            var odev = await _evOdeviService.OdevGetirAsync(id);
            if (odev == null)
            {
                TempData["ErrorMessage"] = "Ev ödevi bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            return View(odev);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ev ödevi detayları getirilirken hata oluştu. ID: {Id}", id);
            TempData["ErrorMessage"] = "Ev ödevi detayları yüklenirken bir hata oluştu.";
            return RedirectToAction(nameof(Index));
        }
    }

    /// <summary>
    /// Yeni ev ödevi ekleme sayfası
    /// </summary>
    public async Task<IActionResult> Ekle(int? terapistId = null, int? danisanId = null, int? seansNotuId = null)
    {
        try
        {
            var viewModel = new EvOdeviViewModel
            {
                VerilisTarihi = DateTime.Today,
                TerapistId = terapistId ?? 0,
                DanisanId = danisanId ?? 0,
                SeansNotuId = seansNotuId
            };

            // Dropdown listeleri hazırla
            await PrepareDropdownLists();

            return View(viewModel);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ev ödevi ekleme sayfası yüklenirken hata oluştu");
            TempData["ErrorMessage"] = "Sayfa yüklenirken bir hata oluştu.";
            return RedirectToAction(nameof(Index));
        }
    }

    /// <summary>
    /// Yeni ev ödevi ekleme (POST)
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(524288000)] // 500MB
    public async Task<IActionResult> Ekle(EvOdeviViewModel viewModel)
    {
        try
        {
            // ViewModel null kontrolü
            if (viewModel == null)
            {
                _logger.LogError("ViewModel null geldi");
                TempData["ErrorMessage"] = "Form verileri alınamadı. Lütfen tekrar deneyin.";
                await PrepareDropdownLists();
                return View(new EvOdeviViewModel());
            }

            // Tarih validasyonu
            if (viewModel.VerilisTarihi > DateTime.Now.AddDays(1))
            {
                _logger.LogWarning("Gelecek tarih hatası. VerilisTarihi: {VerilisTarihi}", viewModel.VerilisTarihi);
                ModelState.AddModelError("VerilisTarihi", "Veriliş tarihi gelecekte olamaz.");
            }

            if (viewModel.TeslimTarihi.HasValue && viewModel.TeslimTarihi < viewModel.VerilisTarihi)
            {
                _logger.LogWarning("Teslim tarihi hatası. VerilisTarihi: {VerilisTarihi}, TeslimTarihi: {TeslimTarihi}", 
                    viewModel.VerilisTarihi, viewModel.TeslimTarihi);
                ModelState.AddModelError("TeslimTarihi", "Teslim tarihi veriliş tarihinden önce olamaz.");
            }

            // Model state kontrolü
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Model state geçersiz. Hatalar: {Errors}", 
                    string.Join(", ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)));
                await PrepareDropdownLists();
                return View(viewModel);
            }

            // Validation
            var validationResult = await _validator.ValidateAsync(viewModel);
            if (!validationResult.IsValid)
            {
                _logger.LogWarning("Validation başarısız. Hatalar: {Errors}", 
                    string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage)));
                foreach (var error in validationResult.Errors)
                {
                    ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
                }
                await PrepareDropdownLists();
                return View(viewModel);
            }

            // ✅ Gerçek kullanıcı ID'sini al
            var kullaniciId = GetCurrentUserId() ?? 1;

            // Ev ödevi ekle
            var success = await _evOdeviService.OdevEkleAsync(viewModel, kullaniciId);
            if (!success)
            {
                TempData["ErrorMessage"] = "Ev ödevi eklenirken bir hata oluştu.";
                await PrepareDropdownLists();
                return View(viewModel);
            }

            // Çoklu dosya yükleme
            if (viewModel.OdevDosyalari != null && viewModel.OdevDosyalari.Any(d => d != null && d.Length > 0))
            {
                _logger.LogInformation("Dosya yükleme başlatılıyor. Dosya sayısı: {Count}", viewModel.OdevDosyalari.Count(d => d != null && d.Length > 0));
                
                try
                {
                    // Dosya boyutu kontrolü (500MB limit)
                    var maxFileSize = 500 * 1024 * 1024; // 500MB
                    var invalidFiles = viewModel.OdevDosyalari.Where(f => f != null && f.Length > maxFileSize).ToList();
                    
                    if (invalidFiles.Any())
                    {
                        _logger.LogWarning("Bazı dosyalar çok büyük. Büyük dosya sayısı: {Count}", invalidFiles.Count);
                        TempData["WarningMessage"] = $"Ev ödevi eklendi ancak {invalidFiles.Count} dosya çok büyük olduğu için yüklenmedi (Max: 500MB).";
                    }
                    
                    // Geçerli dosyaları filtrele
                    var validFiles = viewModel.OdevDosyalari.Where(f => f != null && f.Length > 0 && f.Length <= maxFileSize).ToList();
                    
                    if (validFiles.Any())
                    {
                        // Son eklenen ödevi bul (ID'yi almak için)
                        var odevler = await _evOdeviService.TerapistOdevleriniGetirAsync(viewModel.TerapistId);
                        var sonOdev = odevler.OrderByDescending(o => o.OlusturmaTarihi).FirstOrDefault();
                        
                        if (sonOdev != null)
                        {
                            var yuklenenDosyalar = await _evOdeviService.DosyalarYukleAsync(validFiles, sonOdev.Id, kullaniciId);
                            if (yuklenenDosyalar.Count > 0)
                            {
                                TempData["SuccessMessage"] = $"Ev ödevi başarıyla eklendi. {yuklenenDosyalar.Count} dosya yüklendi.";
                            }
                            else
                            {
                                TempData["SuccessMessage"] = "Ev ödevi başarıyla eklendi.";
                            }
                        }
                        else
                        {
                            _logger.LogError("Son eklenen ödev bulunamadı");
                            TempData["SuccessMessage"] = "Ev ödevi eklendi ancak dosyalar yüklenemedi.";
                        }
                    }
                    else
                    {
                        TempData["SuccessMessage"] = "Ev ödevi başarıyla eklendi.";
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Ev ödevi dosyaları yüklenirken hata oluştu");
                    TempData["WarningMessage"] = "Ev ödevi eklendi ancak dosyalar yüklenirken hata oluştu.";
                }
            }
            else
            {
                TempData["SuccessMessage"] = "Ev ödevi başarıyla eklendi.";
            }
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ev ödevi eklenirken hata oluştu");
            TempData["ErrorMessage"] = "Ev ödevi eklenirken bir hata oluştu.";
            await PrepareDropdownLists();
            return View(viewModel);
        }
    }

    /// <summary>
    /// Ev ödevi düzenleme sayfası
    /// </summary>
    public async Task<IActionResult> Duzenle(int id)
    {
        try
        {
            var odev = await _evOdeviService.OdevGetirAsync(id);
            if (odev == null)
            {
                TempData["ErrorMessage"] = "Ev ödevi bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            var viewModel = _evOdeviService.ModelToViewModel(odev);
            await PrepareDropdownLists();

            return View(viewModel);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ev ödevi düzenleme sayfası yüklenirken hata oluştu. ID: {Id}", id);
            TempData["ErrorMessage"] = "Sayfa yüklenirken bir hata oluştu.";
            return RedirectToAction(nameof(Index));
        }
    }

    /// <summary>
    /// Ev ödevi düzenleme (POST)
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Duzenle(EvOdeviViewModel viewModel)
    {
        try
        {
            // Validation
            var validationResult = await _validator.ValidateAsync(viewModel);
            if (!validationResult.IsValid)
            {
                foreach (var error in validationResult.Errors)
                {
                    ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
                }
                await PrepareDropdownLists();
                return View(viewModel);
            }

            // ✅ Gerçek kullanıcı ID'sini al
            var kullaniciId = GetCurrentUserId() ?? 1;

            // Ev ödevi güncelle
            var success = await _evOdeviService.OdevGuncelleAsync(viewModel, kullaniciId);
            if (!success)
            {
                TempData["ErrorMessage"] = "Ev ödevi güncellenirken bir hata oluştu.";
                await PrepareDropdownLists();
                return View(viewModel);
            }

            // Çoklu dosya yükleme
            if (viewModel.OdevDosyalari != null && viewModel.OdevDosyalari.Any(d => d != null && d.Length > 0))
            {
                try
                {
                    var yuklenenDosyalar = await _evOdeviService.DosyalarYukleAsync(viewModel.OdevDosyalari, viewModel.Id, kullaniciId);
                    if (yuklenenDosyalar.Count > 0)
                    {
                        TempData["SuccessMessage"] = $"Ev ödevi güncellendi. {yuklenenDosyalar.Count} yeni dosya eklendi.";
                    }
                    else
                    {
                        TempData["SuccessMessage"] = "Ev ödevi başarıyla güncellendi.";
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Ev ödevi dosyaları yüklenirken hata oluştu");
                    TempData["WarningMessage"] = "Ev ödevi güncellendi ancak bazı dosyalar yüklenirken hata oluştu.";
                }
            }
            else
            {
                TempData["SuccessMessage"] = "Ev ödevi başarıyla güncellendi.";
            }
            return RedirectToAction(nameof(Detay), new { id = viewModel.Id });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ev ödevi güncellenirken hata oluştu. ID: {Id}", viewModel.Id);
            TempData["ErrorMessage"] = "Ev ödevi güncellenirken bir hata oluştu.";
            await PrepareDropdownLists();
            return View(viewModel);
        }
    }

    /// <summary>
    /// Ev ödevi silme
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Sil(int id)
    {
        try
        {
            // ✅ Gerçek kullanıcı ID'sini al
            var kullaniciId = GetCurrentUserId() ?? 1;

            var success = await _evOdeviService.OdevSilAsync(id, kullaniciId);
            if (!success)
            {
                TempData["ErrorMessage"] = "Ev ödevi silinirken bir hata oluştu.";
            }
            else
            {
                TempData["SuccessMessage"] = "Ev ödevi başarıyla silindi.";
            }

            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ev ödevi silinirken hata oluştu. ID: {Id}", id);
            TempData["ErrorMessage"] = "Ev ödevi silinirken bir hata oluştu.";
            return RedirectToAction(nameof(Index));
        }
    }

    /// <summary>
    /// Ev ödevi durumu güncelleme
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DurumGuncelle(int id, OdevDurumu yeniDurum)
    {
        try
        {
            // ✅ Gerçek kullanıcı ID'sini al
            var kullaniciId = GetCurrentUserId() ?? 1;

            var success = await _evOdeviService.OdevDurumuGuncelleAsync(id, yeniDurum, kullaniciId);
            if (!success)
            {
                TempData["ErrorMessage"] = "Ev ödevi durumu güncellenirken bir hata oluştu.";
            }
            else
            {
                TempData["SuccessMessage"] = "Ev ödevi durumu başarıyla güncellendi.";
            }

            return RedirectToAction(nameof(Detay), new { id });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ev ödevi durumu güncellenirken hata oluştu. ID: {Id}", id);
            TempData["ErrorMessage"] = "Ev ödevi durumu güncellenirken bir hata oluştu.";
            return RedirectToAction(nameof(Index));
        }
    }

    /// <summary>
    /// Ev ödevi değerlendirme
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Degerlendir(int id, string terapistNotu, int degerlendirme)
    {
        try
        {
            // ✅ Gerçek kullanıcı ID'sini al
            var kullaniciId = GetCurrentUserId() ?? 1;

            var success = await _evOdeviService.OdevDegerlendirAsync(id, terapistNotu, degerlendirme, kullaniciId);
            if (!success)
            {
                TempData["ErrorMessage"] = "Ev ödevi değerlendirilirken bir hata oluştu.";
            }
            else
            {
                TempData["SuccessMessage"] = "Ev ödevi başarıyla değerlendirildi.";
            }

            return RedirectToAction(nameof(Detay), new { id });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ev ödevi değerlendirilirken hata oluştu. ID: {Id}", id);
            TempData["ErrorMessage"] = "Ev ödevi değerlendirilirken bir hata oluştu.";
            return RedirectToAction(nameof(Index));
        }
    }

    /// <summary>
    /// Dosya indirme
    /// </summary>
    public async Task<IActionResult> DosyaIndir(int id)
    {
        try
        {
            var dosyaBilgisi = await _evOdeviService.DosyaIndirAsync(id);
            if (dosyaBilgisi == null)
            {
                TempData["ErrorMessage"] = "Dosya bulunamadı.";
                return RedirectToAction(nameof(Detay), new { id });
            }

            return File(dosyaBilgisi.Value.dosya, dosyaBilgisi.Value.contentType, dosyaBilgisi.Value.dosyaAdi);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ev ödevi dosyası indirilirken hata oluştu. ID: {Id}", id);
            TempData["ErrorMessage"] = "Dosya indirilirken bir hata oluştu.";
            return RedirectToAction(nameof(Detay), new { id });
        }
    }

    /// <summary>
    /// Dosya silme
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DosyaSil(int id)
    {
        try
        {
            // ✅ Gerçek kullanıcı ID'sini al
            var kullaniciId = GetCurrentUserId() ?? 1;

            var success = await _evOdeviService.DosyaSilAsync(id, kullaniciId);
            if (!success)
            {
                TempData["ErrorMessage"] = "Dosya silinirken bir hata oluştu.";
            }
            else
            {
                TempData["SuccessMessage"] = "Dosya başarıyla silindi.";
            }

            return RedirectToAction(nameof(Detay), new { id });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ev ödevi dosyası silinirken hata oluştu. ID: {Id}", id);
            TempData["ErrorMessage"] = "Dosya silinirken bir hata oluştu.";
            return RedirectToAction(nameof(Detay), new { id });
        }
    }

    /// <summary>
    /// İstatistikler
    /// </summary>
    public async Task<IActionResult> Istatistikler()
    {
        try
        {
            var istatistikler = await _evOdeviService.IstatistikleriGetirAsync();
            return View(istatistikler);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ev ödevi istatistikleri getirilirken hata oluştu");
            TempData["ErrorMessage"] = "İstatistikler yüklenirken bir hata oluştu.";
            return RedirectToAction(nameof(Index));
        }
    }

    /// <summary>
    /// Dropdown listeleri hazırla
    /// </summary>
    private async Task PrepareDropdownLists()
    {
        try
        {
            // Terapistler - Doğrudan veritabanından al
            var terapistler = await _context.Terapistler
                .Where(t => t.AktifMi && !t.KurumdanAyrildiMi)
                .OrderBy(t => t.AdSoyad)
                .Select(t => new SelectListItem
                {
                    Value = t.Id.ToString(),
                    Text = t.AdSoyad
                }).ToListAsync();

            ViewData["Terapistler"] = terapistler;

            // Danışanlar - Doğrudan veritabanından al
            var danisanlar = await _context.Danisanlar
                .Where(d => d.AktifMi && !d.KurumdanAyrildiMi)
                .OrderBy(d => d.AdSoyad)
                .Select(d => new SelectListItem
                {
                    Value = d.Id.ToString(),
                    Text = d.AdSoyad
                }).ToListAsync();

            ViewData["Danisanlar"] = danisanlar;

            // Durumlar
            ViewData["Durumlar"] = Enum.GetValues<OdevDurumu>()
                .Select(d => new SelectListItem
                {
                    Value = ((int)d).ToString(),
                    Text = d switch
                    {
                        OdevDurumu.Verildi => "Verildi",
                        OdevDurumu.TeslimEdildi => "Teslim Edildi",
                        OdevDurumu.Degerlendirildi => "Değerlendirildi",
                        OdevDurumu.Tamamlandi => "Tamamlandı",
                        _ => d.ToString()
                    }
                }).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Dropdown listeleri hazırlanırken hata oluştu");
        }
    }
}
