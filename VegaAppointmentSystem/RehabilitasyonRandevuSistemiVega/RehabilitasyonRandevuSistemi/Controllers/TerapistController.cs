using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RehabilitasyonRandevuSistemi.Data;
using RehabilitasyonRandevuSistemi.Models;
using RehabilitasyonRandevuSistemi.Models.ViewModels;
using RehabilitasyonRandevuSistemi.Models.Enums;
using RehabilitasyonRandevuSistemi.Services;
using RehabilitasyonRandevuSistemi.Extensions;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace RehabilitasyonRandevuSistemi.Controllers;

/// <summary>
/// 👨‍⚕️ Terapist yönetimi controller'ı
/// </summary>
[Authorize(Roles = "Admin,Yetkili")]
public class TerapistController : BaseController
{
    private readonly ITerapistService _terapistService;
    private readonly ApplicationDbContext _context;
    private readonly ICacheService _cacheService;
    private readonly AyrilmaGecmisiService _ayrilmaGecmisiService;

    public TerapistController(ITerapistService terapistService, ApplicationDbContext context, ICacheService cacheService, ILogger<TerapistController> logger, ILoggerFactory loggerFactory)
        : base(logger)
    {
        _terapistService = terapistService;
        _context = context;
        _cacheService = cacheService;
        _ayrilmaGecmisiService = new AyrilmaGecmisiService(_context, loggerFactory.CreateLogger<AyrilmaGecmisiService>());
    }

    /// <summary>
    /// 👨‍⚕️ Tüm terapistleri listeler.
    /// </summary>
    public async Task<IActionResult> Index(int page = 1, int pageSize = 20, string? searchTerm = null)
    {
        try
        {
            // Cache'i bypass et - Her zaman veritabanından al
            Logger.LogInformation("Terapist listesi yükleniyor (cache bypass)...");
            
            var query = _context.Terapistler
                .Include(t => t.UzmanlikAlaniKategorisi) // N+1 query problemi çözüldü
                .Where(t => t.AktifMi && !t.KurumdanAyrildiMi); // ✅ Global filter artık KurumdanAyrildiMi kontrolü yapıyor

            // Arama filtresi
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(t => 
                    t.AdSoyad.Contains(searchTerm) ||
                    (t.Telefon != null && t.Telefon.Contains(searchTerm)) ||
                    (t.Email != null && t.Email.Contains(searchTerm)));
            }

            var totalCount = await query.CountAsync();
            var terapistler = await query
                .OrderBy(t => t.AdSoyad)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var vm = terapistler.Select(t => new TerapistViewModel
            {
                Id = t.Id,
                AdSoyad = t.AdSoyad,
                UzmanlikAlaniKategorisiId = t.UzmanlikAlaniKategorisiId,
                UzmanlikAlaniAdi = t.UzmanlikAlaniKategorisi?.Ad ?? "Belirtilmemiş", // ✅ Fallback değer eklendi
                Telefon = t.Telefon ?? string.Empty,
                Email = t.Email ?? string.Empty,
                Maas = t.Maas,
                AktifMi = t.AktifMi,
                OlusturmaTarihi = t.OlusturmaTarihi
            }).ToList();

            var result = new
            {
                Terapistler = vm,
                TotalCount = totalCount,
                CurrentPage = page,
                PageSize = pageSize,
                TotalPages = (int)Math.Ceiling((double)totalCount / pageSize)
            };

            ViewData["CurrentPage"] = result.CurrentPage;
            ViewData["TotalPages"] = result.TotalPages;
            ViewData["TotalCount"] = result.TotalCount;
            ViewData["PageSize"] = result.PageSize;
            ViewData["HasPreviousPage"] = result.CurrentPage > 1;
            ViewData["HasNextPage"] = result.CurrentPage < result.TotalPages;
            ViewData["SearchTerm"] = searchTerm;
            
            return View(result.Terapistler);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Terapist listesi alınırken hata oluştu");
            AddErrorMessage("Terapist listesi yüklenirken bir hata oluştu.");
            return View(new List<TerapistViewModel>());
        }
    }

    /// <summary>
    /// ➕ Yeni terapist ekleme formu.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Ekle()
    {
        ViewData["Cinsiyetler"] = Enum.GetValues<Cinsiyet>()
            .Select(c => new SelectListItem
            {
                Value = ((int)c).ToString(),
                Text = c.ToDisplayString()
            })
            .ToList();
        
        ViewData["UzmanlikAlanlari"] = await _context.UzmanlikAlaniKategorileri
            .Where(u => u.AktifMi)
            .OrderBy(u => u.Siralama)
            .Select(u => new SelectListItem { Value = u.Id.ToString(), Text = u.Ad })
            .ToListAsync() ?? new List<SelectListItem>();
            
        return View();
    }

    /// <summary>
    /// 💾 Terapist kaydı oluşturur (POST).
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Ekle(TerapistViewModel model, IFormFile? foto)
    {
        if (!ModelState.IsValid)
        {
            // ViewData'ları doldur
            ViewData["Cinsiyetler"] = Enum.GetValues<Cinsiyet>()
                .Select(c => new SelectListItem
                {
                    Value = ((int)c).ToString(),
                    Text = c.ToDisplayString()
                })
                .ToList();
            ViewData["UzmanlikAlanlari"] = await _context.UzmanlikAlaniKategorileri
                .Where(u => u.AktifMi)
                .OrderBy(u => u.Siralama)
                .Select(u => new SelectListItem { Value = u.Id.ToString(), Text = u.Ad })
                .ToListAsync() ?? new List<SelectListItem>();
            return View(model);
        }

        // TC Kimlik benzersizlik kontrolü
        if (!string.IsNullOrEmpty(model.TcKimlikNo) && await _context.Terapistler.AnyAsync(t => t.TcKimlikNo == model.TcKimlikNo))
        {
            ModelState.AddModelError("TcKimlikNo", "Bu TC Kimlik No zaten kullanılıyor.");
            await PopulateViewDataAsync();
            return View(model);
        }

        // Email benzersizlik kontrolü
        if (!string.IsNullOrEmpty(model.Email) && await _context.Terapistler.AnyAsync(t => t.Email == model.Email))
        {
            ModelState.AddModelError("Email", "Bu e-posta adresi zaten kullanılıyor.");
            await PopulateViewDataAsync();
            return View(model);
        }

        // Telefon benzersizlik kontrolü
        if (!string.IsNullOrEmpty(model.Telefon) && await _context.Terapistler.AnyAsync(t => t.Telefon == model.Telefon))
        {
            ModelState.AddModelError("Telefon", "Bu telefon numarası zaten kullanılıyor.");
            await PopulateViewDataAsync();
            return View(model);
        }

        // Fotoğraf yükleme (DRY - refactored)
        if (foto != null && foto.Length > 0)
        {
            var (success, filePath, errorMessage) = await UploadTerapistFotoAsync(foto);
            if (!success)
            {
                ModelState.AddModelError("Fotograf", errorMessage!);
                await PopulateViewDataAsync();
                return View(model);
            }
            model.Fotograf = filePath;
        }

        var result = await ExecuteAddAsync<bool>(
            () => _terapistService.AddAsync(model, GetCurrentUserId() ?? 0),
            "Terapist"
        );

        // Cache'i temizle - Agresif yaklaşım
        Logger.LogInformation("Cache temizleniyor...");
        await _cacheService.InvalidateTerapistCacheAsync();
        
        // Ek cache temizleme - Tüm cache'i temizle
        Logger.LogInformation("Tüm cache temizleniyor...");
        await _cacheService.ClearAsync();

        return result;
    }

    /// <summary>
    /// ✏️ Terapist düzenleme formu (GET).
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Duzenle(int id)
    {
        try
        {
            var viewModel = await _terapistService.GetByIdAsync(id);
            if (viewModel == null)
            {
                AddErrorMessage("Terapist bulunamadı.");
                return RedirectToAction(nameof(Index));
            }

            // ViewData'ları doldur - DRY
            await PopulateViewDataAsync();

            return View(viewModel);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Terapist düzenleme formu yüklenirken hata oluştu");
            AddErrorMessage("Terapist düzenleme formu yüklenirken bir hata oluştu.");
            return RedirectToAction(nameof(Index));
        }
    }

    /// <summary>
    /// 💾 Terapist bilgilerini günceller (POST).
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Duzenle(int id, TerapistViewModel model, IFormFile? foto)
    {
        if (id != model.Id) return BadRequest();

        if (!ModelState.IsValid)
        {
            await PopulateViewDataAsync();
            return View(model);
        }

        // TC Kimlik benzersizlik kontrolü (kendisi hariç)
        if (!string.IsNullOrEmpty(model.TcKimlikNo) && await _context.Terapistler.AnyAsync(t => t.TcKimlikNo == model.TcKimlikNo && t.Id != id))
        {
            ModelState.AddModelError("TcKimlikNo", "Bu TC Kimlik No zaten kullanılıyor.");
            await PopulateViewDataAsync();
            return View(model);
        }

        // Email benzersizlik kontrolü (kendisi hariç)
        if (!string.IsNullOrEmpty(model.Email) && await _context.Terapistler.AnyAsync(t => t.Email == model.Email && t.Id != id))
        {
            ModelState.AddModelError("Email", "Bu e-posta adresi zaten kullanılıyor.");
            await PopulateViewDataAsync();
            return View(model);
        }

        // Telefon benzersizlik kontrolü (kendisi hariç)
        if (!string.IsNullOrEmpty(model.Telefon) && await _context.Terapistler.AnyAsync(t => t.Telefon == model.Telefon && t.Id != id))
        {
            ModelState.AddModelError("Telefon", "Bu telefon numarası zaten kullanılıyor.");
            await PopulateViewDataAsync();
            return View(model);
        }

        // Fotoğraf yükleme (DRY - refactored)
        if (foto != null && foto.Length > 0)
        {
            var (success, filePath, errorMessage) = await UploadTerapistFotoAsync(foto, model.Fotograf);
            if (!success)
            {
                ModelState.AddModelError("Fotograf", errorMessage!);
                await PopulateViewDataAsync();
                return View(model);
            }
            model.Fotograf = filePath;
        }

        var result = await ExecuteUpdateAsync<bool>(
            () => _terapistService.UpdateAsync(id, model, GetCurrentUserId() ?? 0),
            "Terapist"
        );

        // Cache'i temizle - Agresif yaklaşım
        Logger.LogInformation("Cache temizleniyor...");
        await _cacheService.InvalidateTerapistCacheAsync();
        
        // Ek cache temizleme - Tüm cache'i temizle
        Logger.LogInformation("Tüm cache temizleniyor...");
        await _cacheService.ClearAsync();

        return result;
    }

    /// <summary>
    /// 🗃️ Terapisti pasife alır (soft delete).
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Sil(int id)
    {
        try
        {
            var result = await _terapistService.DeleteAsync(id, GetCurrentUserId() ?? 0);
            
            // Cache'i temizle
            await _cacheService.InvalidateTerapistCacheAsync();

            if (result.IsSuccess)
            {
                return Json(new { success = true, message = "Terapist başarıyla silindi." });
            }
            else
            {
                return Json(new { success = false, message = result.ErrorMessage ?? "Terapist silinirken bir hata oluştu." });
            }
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Terapist silinirken hata oluştu");
            return Json(new { success = false, message = "Terapist silinirken bir hata oluştu." });
        }
    }

    /// <summary>
    /// 👁️ Terapist detaylarını gösterir
    /// </summary>
    public async Task<IActionResult> Detay(int id)
    {
        try
        {
            var terapist = await _context.Terapistler
                .IgnoreQueryFilters() // ✅ Global filter'ı atla - kurumdan ayrılan terapistler de görülebilsin
                .Include(t => t.Danisanlar)
                .Include(t => t.Randevular)
                .Include(t => t.SeansNotlari)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (terapist == null)
            {
                AddErrorMessage("Terapist bulunamadı.");
                return RedirectToAction(nameof(Index));
            }

            return View(terapist);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Terapist detayları alınırken hata oluştu");
            AddErrorMessage("Terapist detayları yüklenirken bir hata oluştu.");
            return RedirectToAction(nameof(Index));
        }
    }

    /// <summary>
    /// 🚪 Kurumdan ayrılan terapistleri listeler
    /// </summary>
    public async Task<IActionResult> KurumdanAyrilanlar(int page = 1, int pageSize = 20, string? searchTerm = null)
    {
        try
        {
            var cacheKey = $"terapist_ayrilanlar_page_{page}_size_{pageSize}_search_{searchTerm ?? "all"}_v2"; // ✅ Cache version güncellendi
            
            var result = await _cacheService.GetOrSetAsync(cacheKey, async () =>
            {
                var query = _context.Terapistler
                    .IgnoreQueryFilters() // ✅ Global filter'ı atla (KurumdanAyrildiMi kontrolü yapıyor)
                    .Include(t => t.UzmanlikAlaniKategorisi) // ✅ Eager loading eklendi
                    .Where(t => t.KurumdanAyrildiMi && !t.AktifMi);

                // Arama filtresi
                if (!string.IsNullOrWhiteSpace(searchTerm))
                {
                    query = query.Where(t => 
                        t.AdSoyad.Contains(searchTerm) ||
                        (t.Telefon != null && t.Telefon.Contains(searchTerm)) ||
                        (t.Email != null && t.Email.Contains(searchTerm)));
                }

                var totalCount = await query.CountAsync();
                var terapistler = await query
                    .OrderBy(t => t.AdSoyad)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                var vm = terapistler.Select(t => new TerapistViewModel
                {
                    Id = t.Id,
                    AdSoyad = t.AdSoyad,
                    UzmanlikAlaniKategorisiId = t.UzmanlikAlaniKategorisiId,
                    UzmanlikAlaniAdi = t.UzmanlikAlaniKategorisi?.Ad ?? "Belirtilmemiş", // ✅ Fallback değer eklendi
                    Telefon = t.Telefon ?? string.Empty,
                    Email = t.Email ?? string.Empty,
                    Maas = t.Maas,
                    AktifMi = t.AktifMi,
                    KurumdanAyrildiMi = t.KurumdanAyrildiMi,
                    AyrilmaTarihi = t.AyrilmaTarihi,
                    AyrilmaNedeni = t.AyrilmaNedeniKategorisi?.ToString(),
                    OlusturmaTarihi = t.OlusturmaTarihi
                }).ToList();

                return new
                {
                    Terapistler = vm,
                    TotalCount = totalCount,
                    CurrentPage = page,
                    PageSize = pageSize,
                    TotalPages = (int)Math.Ceiling((double)totalCount / pageSize)
                };
            }, TimeSpan.FromMinutes(2)); // ✅ Cache süresi 5 dk'dan 2 dk'ya düşürüldü

            ViewData["CurrentPage"] = result.CurrentPage;
            ViewData["TotalPages"] = result.TotalPages;
            ViewData["TotalCount"] = result.TotalCount;
            ViewData["PageSize"] = result.PageSize;
            ViewData["HasPreviousPage"] = result.CurrentPage > 1;
            ViewData["HasNextPage"] = result.CurrentPage < result.TotalPages;
            ViewData["SearchTerm"] = searchTerm;
            
            return View(result.Terapistler);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Kurumdan ayrılan terapist listesi alınırken hata oluştu");
            AddErrorMessage("Kurumdan ayrılan terapist listesi yüklenirken bir hata oluştu.");
            return View(new List<TerapistViewModel>());
        }
    }

    /// <summary>
    /// 🚪 Terapisti kurumdan ayrıldı olarak işaretler
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> KurumdanAyrildi(int id, string ayrilmaNedeni, DateTime? ayrilmaTarihi)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(ayrilmaNedeni))
            {
                AddErrorMessage("Ayrılma nedeni belirtilmelidir.");
                return RedirectToAction(nameof(Detay), new { id });
            }

            if (ayrilmaTarihi.HasValue && ayrilmaTarihi.Value > DateTime.Today)
            {
                AddErrorMessage("Ayrılma tarihi bugünden ileri olamaz.");
                return RedirectToAction(nameof(Detay), new { id });
            }

            var userId = GetCurrentUserId() ?? 0;
            var success = await _terapistService.KurumdanAyrildiAsync(id, ayrilmaNedeni, ayrilmaTarihi, userId, ayrilmaNedeni);

            if (success)
            {
                SetSuccessMessage("Terapist başarıyla kurumdan ayrıldı olarak işaretlendi.");
                return RedirectToAction("Index", "KurumdanAyrilanlar");
            }
            else
            {
                AddErrorMessage("Terapist kurumdan ayrıldı olarak işaretlenirken bir hata oluştu.");
                return RedirectToAction(nameof(Detay), new { id });
            }
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Terapist kurumdan ayrıldı olarak işaretlenirken hata oluştu");
            AddErrorMessage("Terapist kurumdan ayrıldı olarak işaretlenirken bir hata oluştu.");
            return RedirectToAction(nameof(Detay), new { id });
        }
    }



    /// <summary>
    /// ViewData'ları doldurur - DRY principle
    /// </summary>
    private async Task PopulateViewDataAsync()
    {
        ViewData["Cinsiyetler"] = Enum.GetValues<Cinsiyet>()
            .Select(c => new SelectListItem
            {
                Value = ((int)c).ToString(),
                Text = c.ToDisplayString()
            })
            .ToList();
        
        ViewData["UzmanlikAlanlari"] = await _context.UzmanlikAlaniKategorileri
            .Where(u => u.AktifMi)
            .OrderBy(u => u.Siralama)
            .Select(u => new SelectListItem { Value = u.Id.ToString(), Text = u.Ad })
            .ToListAsync() ?? new List<SelectListItem>();
    }

    /// <summary>
    /// Terapist fotoğrafı yükler - DRY principle
    /// </summary>
    private async Task<(bool success, string? filePath, string? errorMessage)> UploadTerapistFotoAsync(IFormFile foto, string? eskiFotograf = null)
    {
        try
        {
            // Dosya boyutu kontrolü (5MB)
            if (foto.Length > 5 * 1024 * 1024)
            {
                return (false, null, "Fotoğraf boyutu 5MB'dan büyük olamaz.");
            }

            // Dosya türü kontrolü
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
            var fileExtension = Path.GetExtension(foto.FileName).ToLowerInvariant();
            if (!allowedExtensions.Contains(fileExtension))
            {
                return (false, null, "Sadece JPG, JPEG, PNG ve GIF dosyaları kabul edilir.");
            }

            // Dosya adını benzersiz yap
            var fileName = $"{Guid.NewGuid():N}{fileExtension}";
            var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "terapistler");
            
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

            // Eski fotoğrafı sil
            if (!string.IsNullOrEmpty(eskiFotograf))
            {
                var oldPhotoPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", eskiFotograf.TrimStart('/'));
                if (System.IO.File.Exists(oldPhotoPath))
                {
                    try
                    {
                        System.IO.File.Delete(oldPhotoPath);
                    }
                    catch (Exception ex)
                    {
                        Logger.LogWarning(ex, "Eski fotoğraf silinirken hata oluştu: {FilePath}", oldPhotoPath);
                    }
                }
            }

            return (true, $"/uploads/terapistler/{fileName}", null);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Fotoğraf yüklenirken hata oluştu");
            return (false, null, "Fotoğraf yüklenirken bir hata oluştu.");
        }
    }

    /// <summary>
    /// 🚪 Terapist ayrılma geçmişi
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> AyrilmaGecmisi(int terapistId)
    {
        try
        {
            var ayrilmaGecmisi = await _ayrilmaGecmisiService.GetEntityAyrilmaGecmisiAsync(terapistId, "Terapist");
            var terapist = await _terapistService.GetByIdAsync(terapistId);

            ViewBag.Terapist = terapist;
            return View(ayrilmaGecmisi);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Ayrılma geçmişi yüklenirken hata");
            TempData["Error"] = "Ayrılma geçmişi yüklenirken bir hata oluştu.";
            return RedirectToAction("Index");
        }
    }

    /// <summary>
    /// 🔄 Terapisti tekrar aktif et
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Yetkili")]
    public async Task<IActionResult> TekrarAktifEt(int entityId, string? tekrarAktifEtmeNedeni)
    {
        try
        {
            // İş kuralları kontrolü - Global query filter'ı atla
            var terapist = await _context.Terapistler
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(t => t.Id == entityId);
            if (terapist == null)
            {
                TempData["Error"] = "Terapist bulunamadı.";
                return RedirectToAction("Index");
            }

            if (!terapist.KurumdanAyrildiMi)
            {
                TempData["Error"] = "Bu terapist zaten aktif durumda.";
                return RedirectToAction("Detay", new { id = entityId });
            }

            // Tekrar aktif et
            var currentUserId = GetCurrentUserId() ?? 0;
            var basarili = await _terapistService.TekrarAktifEtAsync(entityId, currentUserId, tekrarAktifEtmeNedeni);

            if (basarili)
            {
                TempData["Success"] = "Terapist başarıyla tekrar aktif edildi.";
                return RedirectToAction("Index");
            }
            else
            {
                TempData["Error"] = "Terapist tekrar aktif edilirken bir hata oluştu.";
                return RedirectToAction("Index");
            }
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Terapist tekrar aktif edilirken hata");
            TempData["Error"] = "Terapist tekrar aktif edilirken bir hata oluştu.";
            return RedirectToAction("Index");
        }
    }
}
