using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RehabilitasyonRandevuSistemi.Data;
using RehabilitasyonRandevuSistemi.Models;
using RehabilitasyonRandevuSistemi.Models.Enums;
using RehabilitasyonRandevuSistemi.Models.ViewModels;
using RehabilitasyonRandevuSistemi.Models.Extensions;
using RehabilitasyonRandevuSistemi.Services;
using RehabilitasyonRandevuSistemi.Extensions;
using RehabilitasyonRandevuSistemi.Exceptions;
using DegerlendirmeTuru = RehabilitasyonRandevuSistemi.Models.Enums.DegerlendirmeTuru;

namespace RehabilitasyonRandevuSistemi.Controllers;

/// <summary>
/// 👤 Danışan yönetimi controller'ı
/// </summary>
[Authorize(Roles = "Admin,Yetkili,Terapist")]
public class DanisanController : BaseController
{
    private readonly IDanisanService _danisanService;
    private readonly IDoktorService _doktorService;
    private readonly IDegerlendirmeFormuService _degerlendirmeFormuService;
    private readonly ApplicationDbContext _context;
    private readonly ICacheService _cacheService;
    private readonly ILogger<DanisanController> _logger;
    private readonly IFileUploadService _fileUploadService;
    private readonly AyrilmaGecmisiService _ayrilmaGecmisiService;

    public DanisanController(IDanisanService danisanService, IDoktorService doktorService, IDegerlendirmeFormuService degerlendirmeFormuService, ApplicationDbContext context, ICacheService cacheService, ILogger<DanisanController> logger, IFileUploadService fileUploadService, ILoggerFactory loggerFactory, IUnitOfWork? unitOfWork = null)
        : base(logger, cacheService, unitOfWork)
    {
        _danisanService = danisanService;
        _doktorService = doktorService;
        _degerlendirmeFormuService = degerlendirmeFormuService;
        _context = context;
        _cacheService = cacheService;
        _logger = logger;
        _fileUploadService = fileUploadService;
        _ayrilmaGecmisiService = new AyrilmaGecmisiService(_context, loggerFactory.CreateLogger<AyrilmaGecmisiService>());
    }

    /// <summary>
    /// 📋 Aktif danışanları listeler - Enterprise Level
    /// </summary>
    public async Task<IActionResult> Index(int page = 1, int pageSize = 20, string? searchTerm = null, int? randevuTuru = null, bool? aktifMi = null)
    {
        return await MeasurePerformanceAsync("DanisanIndex", async () =>
        {
            try
            {
                // ✅ Service katmanını kullanarak veri alma
                var result = await _danisanService.GetPagedAsync(page, pageSize, searchTerm, randevuTuru, GetCurrentUserId() ?? 0, aktifMi);

                // Log action
                LogAction("Index", "Danisan", null, new { page, pageSize, searchTerm, randevuTuru });

                // Set view data
                ViewData["CurrentPage"] = result.CurrentPage;
                ViewData["TotalPages"] = result.TotalPages;
                ViewData["TotalCount"] = result.TotalCount;
                ViewData["PageSize"] = result.PageSize;
                ViewData["HasPreviousPage"] = result.HasPreviousPage;
                ViewData["HasNextPage"] = result.HasNextPage;
                ViewData["SearchTerm"] = searchTerm;
                ViewData["RandevuTuru"] = randevuTuru;  // 🆕
                ViewData["AktifMi"] = aktifMi;  // 🆕

                return View(result.Items);
            }
            catch (Exception ex)
            {
                LogError("Index", "Danisan", ex);
                SetErrorMessage("Danışan listesi yüklenirken bir hata oluştu.");
                return View(new List<DanisanViewModel>());
            }
        });
    }

    /// <summary>
    /// ➕ Danışan ekleme formu (GET).
    /// </summary>
    public IActionResult Ekle()
    {
        return View();
    }

    /// <summary>
    /// 📋 Aktif danışanları JSON formatında döndürür (AJAX için).
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAllActive(int? randevuTuru = null)  // 🆕 Parametre ekle
    {
        try
        {
            // ✅ Service katmanını kullanarak veri alma
            var danisanlar = await _danisanService.GetAllAsync();
            
            // 🆕 Danışan tipi filtresi
            if (randevuTuru.HasValue)
            {
                danisanlar = danisanlar.Where(d => (int)d.VarsayilanRandevuTuru == randevuTuru.Value).ToList();
            }
            
            var result = danisanlar
                .OrderBy(d => d.VarsayilanRandevuTuru)
                .ThenBy(d => d.AdSoyad)
                .Select(d => new
                {
                    id = d.Id,
                    adSoyad = d.AdSoyad,
                    randevuTuru = d.VarsayilanRandevuTuru,
                    randevuTuruText = d.VarsayilanRandevuTuru.ToString()
                })
                .ToList();

            return Json(result);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Aktif danışanlar alınırken hata oluştu");
            return Json(new List<object>());
        }
    }

    /// <summary>
    /// 💾 Danışan kaydı oluşturur (POST).
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Ekle(DanisanViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        // Email benzersizlik kontrolü
        if (!string.IsNullOrEmpty(model.Email) && await _context.Danisanlar.AnyAsync(d => d.Email == model.Email))
        {
            ModelState.AddModelError("Email", "Bu e-posta adresi zaten kullanılıyor.");
            return View(model);
        }

        // Telefon benzersizlik kontrolü
        if (!string.IsNullOrEmpty(model.Telefon) && await _context.Danisanlar.AnyAsync(d => d.Telefon == model.Telefon))
        {
            ModelState.AddModelError("Telefon", "Bu telefon numarası zaten kullanılıyor.");
            return View(model);
        }

        // 🔒 Güvenli dosya upload işlemi
        if (Request.Form.Files.Count > 0)
        {
            var photoFile = Request.Form.Files["Fotograf"];
            if (photoFile != null && photoFile.Length > 0)
            {
                var uploadResult = await _fileUploadService.UploadPhotoAsync(photoFile);
                if (!uploadResult.IsSuccess)
                {
                    ModelState.AddModelError("Fotograf", uploadResult.ErrorMessage ?? "Fotoğraf yüklenirken hata oluştu");
                    return View(model);
                }
                model.Fotograf = uploadResult.FilePath;
            }
        }

        var result = await ExecuteAddAsync<bool>(
            () => _danisanService.AddAsync(model, GetCurrentUserId() ?? 0),
            "Danışan"
        );

        // Cache'i temizle
        await _cacheService.InvalidateDanisanCacheAsync();

        return result;
    }

    /// <summary>
    /// ✏️ Danışan düzenleme formu (GET).
    /// </summary>
    public async Task<IActionResult> Duzenle(int? id)
    {
        if (id == null) return BadRequest();

        var viewModel = await _danisanService.GetByIdAsync(id.Value);
        if (viewModel == null) return NotFound();

        // ✅ Sadece ViewModel kullan, Entity oluşturma
        return View(viewModel);
    }

    /// <summary>
    /// 💾 Danışanı günceller (POST).
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Duzenle(int id, DanisanViewModel model)
    {
        if (id != model.Id) return BadRequest();

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        // 🔒 Güvenli dosya upload işlemi
        if (Request.Form.Files.Count > 0)
        {
            var photoFile = Request.Form.Files["Fotograf"];
            if (photoFile != null && photoFile.Length > 0)
            {
                var uploadResult = await _fileUploadService.UploadPhotoAsync(photoFile);
                if (!uploadResult.IsSuccess)
                {
                    ModelState.AddModelError("Fotograf", uploadResult.ErrorMessage ?? "Fotoğraf yüklenirken hata oluştu");
                    return View(model);
                }
                model.Fotograf = uploadResult.FilePath;
            }
        }

        var result = await ExecuteUpdateAsync<bool>(
            () => _danisanService.UpdateAsync(id, model, GetCurrentUserId() ?? 0),
            "Danışan"
        );

        // Cache'i temizle
        await _cacheService.InvalidateDanisanCacheAsync();

        return result;
    }

    /// <summary>
    /// 🔍 Danışan detay sayfası ve ilişkili verileri.
    /// </summary>
    public async Task<IActionResult> Detay(int? id)
    {
        if (id == null) return BadRequest();

        // ✅ Service katmanını kullanarak danışan bilgisi alma
        // Global filter'ı atla - kurumdan ayrılan danışanlar da görülebilsin
        var danisan = await _context.Danisanlar
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(d => d.Id == id.Value);
        if (danisan == null) return NotFound();
        
        // DanisanViewModel'e dönüştür
        var danisanViewModel = new DanisanViewModel
        {
            Id = danisan.Id,
            AdSoyad = danisan.AdSoyad,
            DogumTarihi = danisan.DogumTarihi,
            Cinsiyet = danisan.Cinsiyet,
            TcKimlikNo = danisan.TcKimlikNo,
            DogumYeri = danisan.DogumYeri,
            EgitimDurumu = danisan.EgitimDurumu,
            Okul = danisan.Okul,
            AnneAdi = danisan.AnneAdi,
            BabaAdi = danisan.BabaAdi,
            VeliAdi = danisan.VeliAdi,
            Telefon = danisan.Telefon,
            IkinciTelefon = danisan.IkinciTelefon,
            Email = danisan.Email,
            Adres = danisan.Adres,
            Sehir = danisan.Sehir,
            Ilce = danisan.Ilce,
            AnaTani = danisan.AnaTani,
            TaniDetaylari = danisan.TaniDetaylari,
            TaniTarihi = danisan.TaniTarihi,
            VarsayilanRandevuTuru = danisan.VarsayilanRandevuTuru,
            AktifMi = danisan.AktifMi,
            KurumdanAyrildiMi = danisan.KurumdanAyrildiMi,
            AyrilmaTarihi = danisan.AyrilmaTarihi,
            Fotograf = danisan.Fotograf
        };

        // 🔥 Randevular - Eager Loading ile optimize
        var randevular = await _context.Randevular
            .Include(r => r.Terapist)
            .Where(r => r.DanisanId == id && r.AktifMi)
            .OrderByDescending(r => r.Baslangic)
            .Take(20) // Son 20 randevu - performans için
            .ToListAsync();

        Logger.LogInformation("✅ Danışan {DanisanId} için {RandevuSayisi} randevu yüklendi", id, randevular.Count);

        // 🔥 Ödemeler - Eager Loading ile optimize
        var odemeler = await _context.Odemeler
            .Where(o => o.DanisanId == id)
            .OrderByDescending(o => o.Tarih)
            .Take(20) // Son 20 ödeme - performans için
            .ToListAsync();
            
        Logger.LogInformation("✅ Danışan {DanisanId} için {OdemeSayisi} ödeme yüklendi", id, odemeler.Count);

        // 🔥 Grup seansları - Eager Loading ile optimize
        var grupSeanslari = await _context.Randevular
            .Include(r => r.Terapist)
            .Include(r => r.GrupKatilimcilar)
            .Where(r => r.GrupSeansiMi && r.GrupKatilimcilar.Any(gk => gk.DanisanId == id) && r.AktifMi)
            .OrderByDescending(r => r.Baslangic)
            .Take(10) // Son 10 grup seansı - performans için
            .ToListAsync();

        Logger.LogInformation("✅ Danışan {DanisanId} için {GrupSeansSayisi} grup seansı yüklendi", id, grupSeanslari.Count);

        // ✅ Composite ViewModel kullanarak ViewBag yerine
        var viewModel = new DanisanDetayViewModel
        {
            Danisan = danisanViewModel,
            Randevular = randevular,
            Odemeler = odemeler,
            GrupSeanslari = grupSeanslari
        };

        return View(viewModel);
    }

    /// <summary>
    /// 🗃️ Danışanı pasife alır (soft delete) - İş kuralları ile güvenli.
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Sil(int id)
    {
        try
        {
            var result = await _danisanService.DeleteAsync(id, GetCurrentUserId() ?? 0);

            if (result.IsSuccess)
            {
                // Cache'i temizle
                await _cacheService.InvalidateDanisanCacheAsync();
                
                TempData["SuccessMessage"] = "Danışan başarıyla silindi.";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                // İş kuralı hatası - kullanıcıya detaylı mesaj göster
                TempData["ErrorMessage"] = result.ErrorMessage;
                
                // Hangi sayfadan geldiğini kontrol et
                var referer = Request.Headers["Referer"].ToString();
                if (!string.IsNullOrEmpty(referer))
                {
                    return Redirect(referer);
                }
                
                return RedirectToAction(nameof(Index));
            }
        }
        catch (BusinessRuleException ex)
        {
            _logger.LogWarning(ex, "İş kuralı ihlali: {ErrorCode} - {UserMessage}", ex.ErrorCode, ex.UserMessage);
            TempData["ErrorMessage"] = ex.UserMessage;
            
            var referer = Request.Headers["Referer"].ToString();
            if (!string.IsNullOrEmpty(referer))
            {
                return Redirect(referer);
            }
            
            return RedirectToAction(nameof(Index));
        }
        catch (EntityNotFoundException ex)
        {
            _logger.LogWarning(ex, "Danışan bulunamadı: {EntityId}", ex.EntityId);
            TempData["ErrorMessage"] = ex.Message;
            return RedirectToAction(nameof(Index));
        }
        catch (ConcurrentUpdateException ex)
        {
            _logger.LogWarning(ex, "Concurrent update hatası: {EntityId}", ex.EntityId);
            TempData["ErrorMessage"] = ex.Message;
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Danışan silinirken hata oluştu. Danışan ID: {DanisanId}", id);
            TempData["ErrorMessage"] = "Danışan silinirken bir hata oluştu.";
            return RedirectToAction(nameof(Index));
        }
    }

    /// <summary>
    /// 🚪 Kurumdan ayrılan danışanları listeler.
    /// </summary>
    public async Task<IActionResult> KurumdanAyrilanlar(int page = 1, int pageSize = 20, string? searchTerm = null)
    {
        try
        {
            var cacheKey = $"kurumdan_ayrilan_danisanlar_page_{page}_size_{pageSize}_search_{searchTerm}";
            var cachedData = await _cacheService.GetAsync<List<DanisanViewModel>>(cacheKey);
            
            List<DanisanViewModel> danisanlar;
            
            if (cachedData != null)
            {
                danisanlar = cachedData;
            }
            else
            {
                danisanlar = await _danisanService.GetKurumdanAyrilanlarAsync();
                
                // Arama filtresi uygula
                if (!string.IsNullOrEmpty(searchTerm))
                {
                    danisanlar = danisanlar.Where(d => 
                        d.AdSoyad.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                        (d.Telefon != null && d.Telefon.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)) ||
                        (d.Email != null && d.Email.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)) ||
                        (d.AyrilmaNedeni != null && d.AyrilmaNedeni.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
                    ).ToList();
                }
                
                // Cache'e kaydet (5 dakika)
                await _cacheService.SetAsync(cacheKey, danisanlar, TimeSpan.FromMinutes(5));
            }

            // Sayfalama
            var totalCount = danisanlar.Count;
            var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);
            var currentPage = Math.Max(1, Math.Min(page, totalPages));
            
            var pagedDanisanlar = danisanlar
                .Skip((currentPage - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.CurrentPage = currentPage;
            ViewBag.TotalPages = totalPages;
            ViewBag.TotalCount = totalCount;
            ViewBag.PageSize = pageSize;
            ViewBag.SearchTerm = searchTerm;

            return View(pagedDanisanlar);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Kurumdan ayrılan danışanlar listesi alınırken hata oluştu");
            AddErrorMessage("Kurumdan ayrılan danışanlar yüklenirken bir hata oluştu.");
            return View(new List<DanisanViewModel>());
        }
    }

    /// <summary>
    /// 🚪 Danışanı kurumdan ayrıldı olarak işaretler.
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> KurumdanAyrildi(int id, string ayrilmaNedeni, DateTime? ayrilmaTarihi)
    {
        if (string.IsNullOrWhiteSpace(ayrilmaNedeni))
        {
            AddErrorMessage("Ayrılma nedeni belirtilmelidir.");
            return RedirectToAction(nameof(Detay), new { id });
        }

        // Ayrılma tarihi bugünden ileri olamaz
        if (ayrilmaTarihi.HasValue && ayrilmaTarihi.Value.Date > DateTime.Today)
        {
            AddErrorMessage("Ayrılma tarihi bugünden ileri olamaz.");
            return RedirectToAction(nameof(Detay), new { id });
        }

        try
        {
            var success = await _danisanService.KurumdanAyrildiAsync(id, ayrilmaNedeni, ayrilmaTarihi, GetCurrentUserId() ?? 0);
            
            if (success)
            {
                // Cache'i temizle
                await _cacheService.InvalidateDanisanCacheAsync();
                
                SetSuccessMessage("✅ Danışan kurumdan ayrıldı. Artık 'Kurumdan Ayrılanlar' sayfasında görünecek.");
                return RedirectToAction("Index");
            }
            else
            {
                AddErrorMessage("Danışan kurumdan ayrılamadı. Lütfen kontrolleri kontrol edin.");
                return RedirectToAction("Index");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Danışan kurumdan ayrılırken hata oluştu. ID: {Id}", id);
            AddErrorMessage("Danışan kurumdan ayrılırken bir hata oluştu.");
            return RedirectToAction("Index");
        }
    }



    /// <summary>
    /// 🔎 Danışan mevcut mu ve aktif mi?
    /// </summary>
    private async Task<bool> DanisanVarMiAsync(int id)
    {
        return await _context.Danisanlar.AnyAsync(d => d.Id == id && d.AktifMi);
    }

    /// <summary>
    /// 📸 Fotoğraf yükleme metodu
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> FotoYukle(int id, IFormFile foto)
    {
        try
        {
            if (foto == null || foto.Length == 0)
            {
                return Json(new { success = false, message = "Fotoğraf seçilmedi." });
            }

            // Dosya boyutu kontrolü (5MB)
            if (foto.Length > 5 * 1024 * 1024)
            {
                return Json(new { success = false, message = "Fotoğraf boyutu 5MB'dan büyük olamaz." });
            }

            // Dosya türü kontrolü
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
            var fileExtension = Path.GetExtension(foto.FileName).ToLowerInvariant();
            if (!allowedExtensions.Contains(fileExtension))
            {
                return Json(new { success = false, message = "Sadece JPG, JPEG, PNG ve GIF dosyaları kabul edilir." });
            }

            // Dosya adını benzersiz yap
            var fileName = $"{id}_{DateTime.Now:yyyyMMddHHmmss}{fileExtension}";
            var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "danisanlar");
            
            // Klasör yoksa oluştur
            if (!Directory.Exists(uploadPath))
            {
                Directory.CreateDirectory(uploadPath);
            }

            var filePath = Path.Combine(uploadPath, fileName);

            // Dosyayı kaydet
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await foto.CopyToAsync(stream);
            }

            // Veritabanında fotoğraf yolunu güncelle
            var danisan = await _context.Danisanlar.FindAsync(id);
            if (danisan != null)
            {
                // Eski fotoğrafı sil
                if (!string.IsNullOrEmpty(danisan.Fotograf))
                {
                    var oldPhotoPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", danisan.Fotograf.TrimStart('/'));
                    if (System.IO.File.Exists(oldPhotoPath))
                    {
                        System.IO.File.Delete(oldPhotoPath);
                    }
                }

                danisan.Fotograf = $"/uploads/danisanlar/{fileName}";
                await _context.SaveChangesAsync();
            }

            return Json(new { success = true, message = "Fotoğraf başarıyla yüklendi.", photoPath = $"/uploads/danisanlar/{fileName}" });
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Fotoğraf yüklenirken hata oluştu");
            return Json(new { success = false, message = "Fotoğraf yüklenirken bir hata oluştu." });
        }
    }

    /// <summary>
    /// 👥 Aktif danışanları getir (Hızlı randevu için)
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetActiveDanisanlar()
    {
        try
        {
            // ✅ Service katmanını kullanarak veri alma
            var danisanlar = await _danisanService.GetAllAsync();
            
            var result = danisanlar
                .Select(d => new
                {
                    id = d.Id,
                    adSoyad = d.AdSoyad,
                    telefon = d.Telefon,
                    email = d.Email,
                    dogumTarihi = d.DogumTarihi,
                    cinsiyet = d.Cinsiyet
                })
                .OrderBy(d => d.adSoyad)
                .ToList();

            return Json(new { success = true, danisanlar = result });
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Aktif danışanlar alınırken hata oluştu");
            return Json(new { success = false, message = "Danışan listesi alınamadı." });
        }
    }

    /// <summary>
    /// 🔄 Değerlendirme danışanını devamlı danışana dönüştürür
    /// </summary>
    [HttpPost]
    [Route("Danisan/DevamliDanisanYap/{id}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DevamliDanisanYap(int id)
    {
        try
        {
            Logger.LogInformation("DevamliDanisanYap metodu çağrıldı. ID: {Id}", id);
            
            // ModelState kontrolü - Geçici olarak devre dışı
            // if (!ModelState.IsValid)
            // {
            //     var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
            //     Logger.LogWarning("ModelState geçersiz. Hatalar: {Errors}", string.Join(", ", errors));
            //     return Json(new { success = false, message = "Model validasyon hatası: " + string.Join(", ", errors) });
            // }
            
            var danisan = await _context.Danisanlar.FindAsync(id);
            
            if (danisan == null)
            {
                Logger.LogWarning("Danışan bulunamadı. ID: {Id}", id);
                return Json(new { success = false, message = "Danışan bulunamadı." });
            }
            
            if (danisan.VarsayilanRandevuTuru == RandevuTuru.DevamliTakip)
            {
                Logger.LogWarning("Danışan zaten devamlı danışan. ID: {Id}", id);
                return Json(new { success = false, message = "Danışan zaten devamlı danışan." });
            }
            
            // Dönüştür
            danisan.VarsayilanRandevuTuru = RandevuTuru.DevamliTakip;
            danisan.DevamliDanisanOlmaTarihi = DateTime.Now;
            danisan.GuncellenmeTarihi = DateTime.Now;
            // ✅ Geçici çözüm: userId 0 ise admin kullanıcısını bul
            var currentUserId = GetCurrentUserId() ?? 0;
            if (currentUserId == 0)
            {
                var adminUser = await _context.Kullanicilar
                    .FirstOrDefaultAsync(k => k.KullaniciAdi == "admin");
                danisan.GuncelleyenKullaniciId = adminUser?.Id ?? 1; // Varsayılan olarak 1
            }
            else
            {
                danisan.GuncelleyenKullaniciId = currentUserId;
            }
            
            await _context.SaveChangesAsync();
            
            // Cache temizle
            await _cacheService.RemoveByPatternAsync("danisanlar_");
            
            Logger.LogInformation(
                "Danışan devamlı danışana dönüştürüldü: {DanisanId} - {AdSoyad} - Kullanıcı: {UserId}", 
                id, 
                danisan.AdSoyad, 
                GetCurrentUserId() ?? 0
            );
            
            return Json(new { 
                success = true, 
                message = $"{danisan.AdSoyad} başarıyla devamlı danışana dönüştürüldü.",
                danizan = new
                {
                    id = danisan.Id,
                    adSoyad = danisan.AdSoyad,
                    randevuTuru = danisan.VarsayilanRandevuTuru,
                    randevuTuruText = danisan.RandevuTuruText,
                    devamliDanisanOlmaTarihi = danisan.DevamliDanisanOlmaTarihi
                }
            });
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Danışan devamlı danışana dönüştürülürken hata: {DanisanId}", id);
            return Json(new { 
                success = false, 
                message = "Bir hata oluştu: " + ex.Message,
                error = ex.ToString(),
                exceptionType = ex.GetType().Name
            });
        }
    }

    /// <summary>
    /// 👨‍⚕️ Danışana doktor atama
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DoktorAta(int danisanId, int doktorId, DateTime? baslangicTarihi, string? takipNotu)
    {
        try
        {
            var success = await _doktorService.AssignToDanisanAsync(danisanId, doktorId, baslangicTarihi, takipNotu);

            if (success)
            {
                return Json(new { success = true, message = "Doktor başarıyla atandı." });
            }
            else
            {
                return Json(new { success = false, message = "Doktor atanırken bir hata oluştu." });
            }
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Doktor atanırken hata: {DanisanId} - {DoktorId}", danisanId, doktorId);
            return Json(new { success = false, message = "Bir hata oluştu: " + ex.Message });
        }
    }

    /// <summary>
    /// 🗑️ Danışanın doktor atamasını kaldırma
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DoktorAtamasiKaldir(int danisanId, int doktorId, DateTime bitisTarihi)
    {
        try
        {
            var success = await _doktorService.RemoveFromDanisanAsync(danisanId, doktorId, bitisTarihi);

            if (success)
            {
                return Json(new { success = true, message = "Doktor ataması kaldırıldı." });
            }
            else
            {
                return Json(new { success = false, message = "Doktor ataması kaldırılırken bir hata oluştu." });
            }
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Doktor ataması kaldırılırken hata: {DanisanId} - {DoktorId}", danisanId, doktorId);
            return Json(new { success = false, message = "Bir hata oluştu: " + ex.Message });
        }
    }

    /// <summary>
    /// 👨‍⚕️ Danışanın doktorlarını getir
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetDanisanDoktorlari(int danisanId)
    {
        try
        {
            var doktorlar = await _doktorService.GetDanisanDoktorlariAsync(danisanId);
            var result = doktorlar.Select(d => new
            {
                id = d.Id,
                adSoyad = d.AdSoyad,
                uzmanlikAlani = d.UzmanlikAlani,
                hastaneKurum = d.HastaneKurum
            }).ToList();

            return Json(result);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Danışan doktorları alınırken hata: {DanisanId}", danisanId);
            return Json(new List<object>());
        }
    }

    /// <summary>
    /// 🚀 Hızlı doktor ekleme (modal olmadan)
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> HizliDoktorEkle(int danisanId, string adSoyad, string? uzmanlikAlani, string? hastaneKurum)
    {
        try
        {
            // Validasyon
            if (string.IsNullOrWhiteSpace(adSoyad))
            {
                return Json(new { success = false, message = "Doktor adı soyadı zorunludur." });
            }

            // Danışanın var olduğunu kontrol et
            var danisan = await _danisanService.GetByIdAsync(danisanId);
            if (danisan == null)
            {
                return Json(new { success = false, message = "Danışan bulunamadı." });
            }

            // Doktoru oluştur veya mevcut olanı getir
            var doktor = await _doktorService.GetOrCreateDoktorAsync(adSoyad.Trim(), uzmanlikAlani?.Trim(), hastaneKurum?.Trim());
            
            // Danışana ata
            var success = await _doktorService.AssignToDanisanAsync(danisanId, doktor.Id, DateTime.Today, "Hızlı ekleme ile atandı");
            
            if (success)
            {
                Logger.LogInformation("✅ Hızlı doktor ekleme başarılı: {DanisanId} - {DoktorAdi}", danisanId, adSoyad);
                return Json(new { success = true, message = "Doktor başarıyla eklendi." });
            }
            else
            {
                return Json(new { success = false, message = "Doktor eklenirken bir hata oluştu." });
            }
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "❌ Hızlı doktor ekleme hatası: {DanisanId} - {AdSoyad}", danisanId, adSoyad);
            return Json(new { success = false, message = "Bir hata oluştu: " + ex.Message });
        }
    }

    /// <summary>
    /// 📋 Danışan değerlendirme formu oluşturma
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> DegerlendirmeFormu(int danisanId)
    {
        try
        {
            var danisan = await _danisanService.GetByIdAsync(danisanId);
            if (danisan == null)
            {
                TempData["Error"] = "Danışan bulunamadı.";
                return RedirectToAction("Index");
            }

            var model = new DegerlendirmeFormuViewModel
            {
                DanisanId = danisanId,
                DegerlendirmeTarihi = DateTime.Today
            };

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

            ViewBag.Danisan = danisan;
            return View(model);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Değerlendirme formu oluşturma sayfası yüklenirken hata");
            TempData["Error"] = "Değerlendirme formu oluşturma sayfası yüklenirken bir hata oluştu.";
            return RedirectToAction("Index");
        }
    }

    /// <summary>
    /// 📋 Danışan değerlendirme formu kaydetme
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DegerlendirmeFormu(DegerlendirmeFormuViewModel model)
    {
        if (!ModelState.IsValid)
        {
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

            var danisan = await _danisanService.GetByIdAsync(model.DanisanId);
            ViewBag.Danisan = danisan;

            return View(model);
        }

        try
        {
            await _degerlendirmeFormuService.AddAsync(model);
            TempData["Success"] = "Değerlendirme formu başarıyla oluşturuldu.";
            return RedirectToAction("Detay", new { id = model.DanisanId });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Değerlendirme formu kaydedilirken hata");
            TempData["Error"] = "Değerlendirme formu kaydedilirken bir hata oluştu.";
            return RedirectToAction("Detay", new { id = model.DanisanId });
        }
    }

    /// <summary>
    /// 📋 Danışan değerlendirme geçmişi
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> DegerlendirmeGecmisi(int danisanId)
    {
        try
        {
            var degerlendirmeFormlari = await _degerlendirmeFormuService.GetByDanisanIdAsync(danisanId);
            var danisan = await _danisanService.GetByIdAsync(danisanId);
            
            ViewBag.Danisan = danisan;
            return View(degerlendirmeFormlari);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Değerlendirme geçmişi yüklenirken hata");
            TempData["Error"] = "Değerlendirme geçmişi yüklenirken bir hata oluştu.";
            return RedirectToAction("Index");
        }
    }

    /// <summary>
    /// 🚪 Danışan ayrılma geçmişi
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> AyrilmaGecmisi(int danisanId)
    {
        try
        {
            var ayrilmaGecmisi = await _ayrilmaGecmisiService.GetEntityAyrilmaGecmisiAsync(danisanId, "Danisan");
            var danisan = await _danisanService.GetByIdAsync(danisanId);

            ViewBag.Danisan = danisan;
            return View(ayrilmaGecmisi);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ayrılma geçmişi yüklenirken hata");
            TempData["Error"] = "Ayrılma geçmişi yüklenirken bir hata oluştu.";
            return RedirectToAction("Index");
        }
    }

    /// <summary>
    /// 🔄 Danışanı tekrar aktif et
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Yetkili")]
    public async Task<IActionResult> TekrarAktifEt(int entityId, string? entityType, string? tekrarAktifEtmeNedeni = null)
    {
        try
        {
            // İş kuralları kontrolü - Global query filter'ı atla
            var danisan = await _context.Danisanlar
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(d => d.Id == entityId);
            if (danisan == null)
            {
                TempData["Error"] = "Danışan bulunamadı.";
                return RedirectToAction("Index");
            }

            if (!danisan.KurumdanAyrildiMi)
            {
                TempData["Error"] = "Bu danışan zaten aktif durumda.";
                return RedirectToAction("Index");
            }

            // TC Kimlik No benzersizlik kontrolü
            var tcKontrol = await _danisanService.IsTcKimlikNoUniqueAsync(danisan.TcKimlikNo ?? string.Empty, entityId);
            if (!tcKontrol)
            {
                TempData["Error"] = "Bu TC Kimlik No ile başka bir aktif danışan kaydı bulunuyor.";
                return RedirectToAction("Index");
            }

            // Tekrar aktif et
            var currentUserId = GetCurrentUserId() ?? 0;
            var basarili = await _danisanService.TekrarAktifEtAsync(entityId, currentUserId, tekrarAktifEtmeNedeni);

            if (basarili)
            {
                TempData["Success"] = "Danışan başarıyla tekrar aktif edildi.";
                return RedirectToAction("Index");
            }
            else
            {
                TempData["Error"] = "Danışan tekrar aktif edilirken bir hata oluştu.";
                return RedirectToAction("Index");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Danışan tekrar aktif edilirken hata");
            TempData["Error"] = "Danışan tekrar aktif edilirken bir hata oluştu.";
            return RedirectToAction("Index");
        }
    }
}
