using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RehabilitasyonRandevuSistemi.Data;
using RehabilitasyonRandevuSistemi.Models;
using RehabilitasyonRandevuSistemi.Models.ViewModels;
using RehabilitasyonRandevuSistemi.Services;
using RehabilitasyonRandevuSistemi.Extensions;

namespace RehabilitasyonRandevuSistemi.Controllers;

/// <summary>
/// 🏷️ Uzmanlık alanı kategorisi yönetimi controller'ı
/// </summary>
[Authorize(Roles = "Admin,Yetkili")]
public class UzmanlikAlaniKategorisiController : BaseController
{
    private readonly ApplicationDbContext _context;
    private readonly ICacheService _cacheService;

    public UzmanlikAlaniKategorisiController(ApplicationDbContext context, ICacheService cacheService, ILogger<UzmanlikAlaniKategorisiController> logger)
        : base(logger)
    {
        _context = context;
        _cacheService = cacheService;
    }

    /// <summary>
    /// 🏷️ Tüm uzmanlık alanı kategorilerini listeler
    /// </summary>
    public async Task<IActionResult> Index()
    {
        try
        {
            Logger.LogInformation("Uzmanlık alanı kategorileri listesi yükleniyor...");
            
            // Cache'i bypass et - Her zaman veritabanından al
            Logger.LogInformation("Cache bypass - veritabanından kategoriler yükleniyor");
            var kategoriler = await _context.UzmanlikAlaniKategorileri
                .Include(u => u.Terapistler) // ✅ Terapistler navigation property yüklendi
                .Where(u => u.AktifMi)
                .OrderBy(u => u.Siralama)
                .ToListAsync();

            Logger.LogInformation("Toplam {Count} kategori yüklendi", kategoriler.Count);
            return View(kategoriler);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Uzmanlık alanı kategorileri listelenirken hata oluştu");
            TempData["ErrorMessage"] = "Kategoriler listelenirken bir hata oluştu.";
            return View(new List<UzmanlikAlaniKategorisi>());
        }
    }

    /// <summary>
    /// ➕ Yeni kategori ekleme formu
    /// </summary>
    [HttpGet]
    public IActionResult Ekle()
    {
        return View();
    }

    /// <summary>
    /// 💾 Kategori kaydı oluşturur (POST)
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Ekle(UzmanlikAlaniKategorisi model)
    {
        Logger.LogInformation("Uzmanlık alanı kategorisi ekleme işlemi başlatıldı. Model: {@Model}", model);
        
        if (!ModelState.IsValid)
        {
            Logger.LogWarning("Model validasyon hatası: {@ModelState}", ModelState);
            return View(model);
        }

        try
        {
            // Duplicate isim kontrolü
            var existingKategori = await _context.UzmanlikAlaniKategorileri
                .FirstOrDefaultAsync(u => u.Ad.ToLower() == model.Ad.ToLower() && u.AktifMi);
            
            if (existingKategori != null)
            {
                Logger.LogWarning("Duplicate kategori ismi: {Ad}", model.Ad);
                ModelState.AddModelError("Ad", "Bu isimde bir kategori zaten mevcut.");
                return View(model);
            }

            // Sıralama numarasını otomatik belirle
            var maxSiralama = await _context.UzmanlikAlaniKategorileri
                .Where(u => u.AktifMi)
                .MaxAsync(u => (int?)u.Siralama) ?? 0;

            model.Siralama = maxSiralama + 1;
            model.AktifMi = true;
            model.OlusturmaTarihi = DateTime.Now;

            Logger.LogInformation("Kategori veritabanına ekleniyor: {@Model}", model);
            _context.UzmanlikAlaniKategorileri.Add(model);
            
            var saveResult = await _context.SaveChangesAsync();
            Logger.LogInformation("SaveChangesAsync sonucu: {SaveResult}", saveResult);

            // Cache'i temizle - Agresif yaklaşım
            Logger.LogInformation("Cache temizleniyor...");
            await _cacheService.InvalidateUzmanlikAlaniCacheAsync();
            
            // Ek cache temizleme - Tüm cache'i temizle
            Logger.LogInformation("Tüm cache temizleniyor...");
            await _cacheService.ClearAsync();

            TempData["SuccessMessage"] = "Uzmanlık alanı kategorisi başarıyla eklendi.";
            Logger.LogInformation("Kategori başarıyla eklendi, Index sayfasına yönlendiriliyor");
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Uzmanlık alanı kategorisi eklenirken hata oluştu");
            TempData["ErrorMessage"] = "Kategori eklenirken bir hata oluştu.";
            return View(model);
        }
    }

    /// <summary>
    /// ✏️ Kategori düzenleme formu
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Duzenle(int id)
    {
        try
        {
            var kategori = await _context.UzmanlikAlaniKategorileri
                .FirstOrDefaultAsync(u => u.Id == id && u.AktifMi);

            if (kategori == null)
            {
                TempData["ErrorMessage"] = "Kategori bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            return View(kategori);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Kategori düzenleme sayfası açılırken hata oluştu");
            TempData["ErrorMessage"] = "Kategori düzenleme sayfası açılamadı.";
            return RedirectToAction(nameof(Index));
        }
    }

    /// <summary>
    /// 💾 Kategori güncelleme (POST)
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Duzenle(int id, UzmanlikAlaniKategorisi model)
    {
        if (id != model.Id)
        {
            TempData["ErrorMessage"] = "Geçersiz kategori ID.";
            return RedirectToAction(nameof(Index));
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            var kategori = await _context.UzmanlikAlaniKategorileri
                .FirstOrDefaultAsync(u => u.Id == id && u.AktifMi);

            if (kategori == null)
            {
                TempData["ErrorMessage"] = "Kategori bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            // Duplicate isim kontrolü (kendisi hariç)
            var existingKategori = await _context.UzmanlikAlaniKategorileri
                .FirstOrDefaultAsync(u => u.Ad.ToLower() == model.Ad.ToLower() && u.AktifMi && u.Id != id);
            
            if (existingKategori != null)
            {
                ModelState.AddModelError("Ad", "Bu isimde bir kategori zaten mevcut.");
                return View(model);
            }

            kategori.Ad = model.Ad;
            kategori.Aciklama = model.Aciklama;
            kategori.Siralama = model.Siralama;

            await _context.SaveChangesAsync();

            // Cache'i temizle
            await _cacheService.InvalidateUzmanlikAlaniCacheAsync();

            TempData["SuccessMessage"] = "Kategori başarıyla güncellendi.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Kategori güncellenirken hata oluştu");
            TempData["ErrorMessage"] = "Kategori güncellenirken bir hata oluştu.";
            return View(model);
        }
    }

    /// <summary>
    /// 🗑️ Kategori silme
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Sil(int id)
    {
        try
        {
            var kategori = await _context.UzmanlikAlaniKategorileri
                .FirstOrDefaultAsync(u => u.Id == id && u.AktifMi);

            if (kategori == null)
            {
                return Json(new { success = false, message = "Kategori bulunamadı." });
            }

            // Kategoriyi kullanan terapist var mı kontrol et
            var kullananTerapistSayisi = await _context.Terapistler
                .CountAsync(t => t.UzmanlikAlaniKategorisiId == id && t.AktifMi);

            if (kullananTerapistSayisi > 0)
            {
                return Json(new { 
                    success = false, 
                    message = $"Bu kategori {kullananTerapistSayisi} terapist tarafından kullanılıyor. Önce terapistleri düzenleyin." 
                });
            }

            // Soft delete
            kategori.AktifMi = false;

            await _context.SaveChangesAsync();

            // Cache'i temizle
            await _cacheService.InvalidateUzmanlikAlaniCacheAsync();

            return Json(new { success = true, message = "Kategori başarıyla silindi." });
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Kategori silinirken hata oluştu");
            return Json(new { success = false, message = "Kategori silinirken bir hata oluştu." });
        }
    }

    /// <summary>
    /// ⚡ Hızlı kategori ekleme (AJAX)
    /// </summary>
    [HttpPost]
    [IgnoreAntiforgeryToken]
    public async Task<IActionResult> QuickAdd([FromBody] UzmanlikAlaniQuickAddModel model)
    {
        if (string.IsNullOrWhiteSpace(model.Ad))
        {
            return Json(new { success = false, message = "Alan adı gereklidir." });
        }

        try
        {
            // Sıralama numarasını otomatik belirle
            var maxSiralama = await _context.UzmanlikAlaniKategorileri
                .Where(u => u.AktifMi)
                .MaxAsync(u => (int?)u.Siralama) ?? 0;

            var kategori = new UzmanlikAlaniKategorisi
            {
                Ad = model.Ad.Trim(),
                Aciklama = model.Aciklama?.Trim(),
                AktifMi = true,
                Siralama = maxSiralama + 1,
                OlusturmaTarihi = DateTime.Now
            };

            _context.UzmanlikAlaniKategorileri.Add(kategori);
            await _context.SaveChangesAsync();

            // Cache'i temizle
            await _cacheService.InvalidateUzmanlikAlaniCacheAsync();

            return Json(new { 
                success = true, 
                id = kategori.Id, 
                ad = kategori.Ad,
                message = "Uzmanlık alanı başarıyla eklendi."
            });
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Hızlı kategori eklenirken hata oluştu");
            return Json(new { success = false, message = "Kayıt sırasında hata oluştu." });
        }
    }
}

/// <summary>
/// 🏷️ Hızlı ekleme için model
/// </summary>
public class UzmanlikAlaniQuickAddModel
{
    public string Ad { get; set; } = string.Empty;
    public string? Aciklama { get; set; }
}
