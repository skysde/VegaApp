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
/// 📝 Seans notları ve raporları yönetimi controller'ı
/// </summary>
[Authorize(Roles = "Admin,Yetkili,Terapist")] // Terapist ve üstü erişebilir
public class SeansNotuController : BaseController
{
    private readonly ApplicationDbContext _context;
    private readonly ISeansNotuService _seansNotuService;

    public SeansNotuController(ApplicationDbContext context, ISeansNotuService seansNotuService, ILogger<SeansNotuController> logger)
        : base(logger)
    {
        _context = context;
        _seansNotuService = seansNotuService;
    }

    /// <summary>
    /// 📋 Seans notları listesi
    /// </summary>
    public async Task<IActionResult> Index(int? danisanId = null, int? terapistId = null, DateTime? baslangic = null, DateTime? bitis = null)
    {
        try
        {
            // 🔒 Terapist kullanıcıları sadece kendi notlarını görebilir
            if (User.IsInRole("Terapist") && !User.IsInRole("Admin") && !User.IsInRole("Yetkili"))
            {
                var currentUserId = GetCurrentUserId() ?? 0;
                var currentTerapist = await _context.Terapistler
                    .FirstOrDefaultAsync(t => t.KullaniciId == currentUserId.ToString());

                if (currentTerapist != null)
                {
                    terapistId = currentTerapist.Id;
                }
            }

            var seansNotlari = await _seansNotuService.GetAllAsync(danisanId, terapistId, baslangic, bitis);
            return View(seansNotlari);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Seans notları listesi getirilirken hata oluştu");
            TempData["HataMesaji"] = "Seans notları yüklenirken bir hata oluştu.";
            return View(new List<SeansNotuViewModel>());
        }
    }

    /// <summary>
    /// 📋 Belirli bir randevu için seans notlarını AJAX ile getir
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetSeansNotlari(int randevuId)
    {
        try
        {
            var seansNotlari = await _seansNotuService.GetByRandevuIdAsync(randevuId);
            
            var result = seansNotlari.Select(sn => new
            {
                id = sn.Id,
                randevuId = sn.RandevuId,
                terapistId = sn.TerapistId,
                terapistAdi = sn.TerapistAdi,
                not = sn.Not,
                hedefler = sn.Hedefler,
                ilerleme = sn.Ilerleme,
                sonrakiPlan = sn.SonrakiPlan,
                etiketler = string.Join(",", sn.Etiketler ?? new List<string>()),
                seansDegerlendirmesi = sn.SeansDegerlendirmesi,
                danisanKatilimi = sn.DanisanKatilimi,
                seansTarihi = sn.SeansTarihi
            }).ToList();

            return Json(new { success = true, seansNotlari = result });
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Seans notları getirilirken hata oluştu. RandevuId: {RandevuId}", randevuId);
            return Json(new { success = false, message = "Seans notları yüklenirken bir hata oluştu." });
        }
    }

    /// <summary>
    /// ➕ Yeni seans notu formu (GET)
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Ekle(int? randevuId = null)
    {
        await HazirlaSelectListelerAsync();
        
        var model = new SeansNotuViewModel
        {
            SeansTarihi = DateTime.Today,
            DanisanKatilimi = true
        };

        if (randevuId.HasValue)
        {
            var randevu = await _context.Randevular
                .Include(r => r.Danisan)
                // SeansTipi kaldırıldı - artık UzmanlikAlani kullanılıyor
                .FirstOrDefaultAsync(r => r.Id == randevuId.Value);

            if (randevu != null)
            {
                model.RandevuId = randevu.Id;
                model.TerapistId = randevu.TerapistId;
                model.DanisanAdi = randevu.Danisan?.AdSoyad;
                model.UzmanlikAlani = randevu.UzmanlikAlaniKategorisi?.Ad ?? "";
                model.RandevuTarihi = randevu.Baslangic;
                model.RandevuSaati = randevu.Baslangic.ToString("HH:mm");
            }
        }

        return View(model);
    }

    /// <summary>
    /// 💾 Yeni seans notu ekleme (POST)
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Ekle(SeansNotuViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await HazirlaSelectListelerAsync();
            return View(model);
        }

        try
        {
            var result = await _seansNotuService.CreateAsync(model, GetCurrentUserId() ?? 0);
            
            if (result.basarili)
            {
                TempData["BasariMesaji"] = "✅ Seans notu başarıyla kaydedildi.";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                TempData["HataMesaji"] = $"❌ {result.mesaj}";
                await HazirlaSelectListelerAsync();
                return View(model);
            }
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Seans notu eklenirken hata oluştu");
            TempData["HataMesaji"] = "❌ Seans notu kaydedilirken bir hata oluştu.";
            await HazirlaSelectListelerAsync();
            return View(model);
        }
    }

    /// <summary>
    /// ✏️ Seans notu düzenleme formu (GET)
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Duzenle(int id)
    {
        try
        {
            var seansNotu = await _seansNotuService.GetByIdAsync(id);
            if (seansNotu == null)
            {
                return NotFound();
            }

            // 🔒 Terapist kullanıcıları sadece kendi notlarını düzenleyebilir
            if (User.IsInRole("Terapist") && !User.IsInRole("Admin") && !User.IsInRole("Yetkili"))
            {
                var currentUserId = GetCurrentUserId() ?? 0;
                var currentTerapist = await _context.Terapistler
                    .FirstOrDefaultAsync(t => t.KullaniciId == currentUserId.ToString());

                if (currentTerapist == null || seansNotu.TerapistId != currentTerapist.Id)
                {
                    return UnauthorizedAction();
                }
            }

            await HazirlaSelectListelerAsync();
            return View(seansNotu);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Seans notu düzenleme formu getirilirken hata oluştu. ID: {Id}", id);
            TempData["HataMesaji"] = "Seans notu yüklenirken bir hata oluştu.";
            return RedirectToAction(nameof(Index));
        }
    }

    /// <summary>
    /// 💾 Seans notu güncelleme (POST)
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Duzenle(SeansNotuViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await HazirlaSelectListelerAsync();
            return View(model);
        }

        try
        {
            var currentUserId = GetCurrentUserId();
            
            // 🔒 Terapist kullanıcıları sadece kendi notlarını düzenleyebilir
            if (User.IsInRole("Terapist") && !User.IsInRole("Admin") && !User.IsInRole("Yetkili"))
            {
                var currentUserIdInt = currentUserId ?? 0;
                var currentTerapist = await _context.Terapistler
                    .FirstOrDefaultAsync(t => t.KullaniciId == currentUserIdInt.ToString());

                if (currentTerapist == null || model.TerapistId != currentTerapist.Id)
                {
                    return UnauthorizedAction();
                }
            }
            if (currentUserId == null)
            {
                TempData["HataMesaji"] = "❌ Kullanıcı kimliği bulunamadı.";
                await HazirlaSelectListelerAsync();
                return View(model);
            }
            
            var result = await _seansNotuService.UpdateAsync(model.Id.GetValueOrDefault(), model, currentUserId.Value);
            
            if (result.basarili)
            {
                TempData["BasariMesaji"] = "✅ Seans notu başarıyla güncellendi.";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                TempData["HataMesaji"] = $"❌ {result.mesaj}";
                await HazirlaSelectListelerAsync();
                return View(model);
            }
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Seans notu güncellenirken hata oluştu");
            TempData["HataMesaji"] = "❌ Seans notu güncellenirken bir hata oluştu.";
            await HazirlaSelectListelerAsync();
            return View(model);
        }
    }

    /// <summary>
    /// 👁️ Seans notu detayı
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Detay(int id)
    {
        try
        {
            var seansNotu = await _seansNotuService.GetByIdAsync(id);
            if (seansNotu == null)
            {
                return NotFound();
            }

            // 🔒 Terapist kullanıcıları sadece kendi notlarını görebilir
            if (User.IsInRole("Terapist") && !User.IsInRole("Admin") && !User.IsInRole("Yetkili"))
            {
                var currentUserId = GetCurrentUserId() ?? 0;
                var currentTerapist = await _context.Terapistler
                    .FirstOrDefaultAsync(t => t.KullaniciId == currentUserId.ToString());

                if (currentTerapist == null || seansNotu.TerapistId != currentTerapist.Id)
                {
                    return UnauthorizedAction();
                }
            }

            // Bu seans notu ile ilgili ev ödevlerini getir
            var evOdevleri = await _context.EvOdevleri
                .Include(eo => eo.Terapist)
                .Include(eo => eo.Danisan)
                .Where(eo => eo.SeansNotuId == id && eo.AktifMi)
                .OrderByDescending(eo => eo.VerilisTarihi)
                .ToListAsync();

            // Ev ödevlerini ViewData'ya ekle
            ViewData["EvOdevleri"] = evOdevleri;

            return View(seansNotu);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Seans notu detayı getirilirken hata oluştu. ID: {Id}", id);
            TempData["HataMesaji"] = "Seans notu yüklenirken bir hata oluştu.";
            return RedirectToAction(nameof(Index));
        }
    }

    /// <summary>
    /// 🗑️ Seans notu silme
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Sil(int id)
    {
        try
        {
            // 🔒 Terapist kullanıcıları sadece kendi notlarını silebilir
            if (User.IsInRole("Terapist") && !User.IsInRole("Admin") && !User.IsInRole("Yetkili"))
            {
                var seansNotu = await _seansNotuService.GetByIdAsync(id);
                if (seansNotu == null)
                {
                    return NotFound();
                }

                var currentUserId = GetCurrentUserId() ?? 0;
                var currentTerapist = await _context.Terapistler
                    .FirstOrDefaultAsync(t => t.KullaniciId == currentUserId.ToString());

                if (currentTerapist == null || seansNotu.TerapistId != currentTerapist.Id)
                {
                    return UnauthorizedAction();
                }
            }

            var result = await _seansNotuService.DeleteAsync(id, GetCurrentUserId() ?? 0);
            
            if (result.basarili)
            {
                TempData["BasariMesaji"] = "✅ Seans notu başarıyla silindi.";
            }
            else
            {
                TempData["HataMesaji"] = $"❌ {result.mesaj}";
            }

            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Seans notu silinirken hata oluştu");
            TempData["HataMesaji"] = "❌ Seans notu silinirken bir hata oluştu.";
            return RedirectToAction(nameof(Index));
        }
    }

    /// <summary>
    /// 📋 Select listelerini hazırlar
    /// </summary>
    private async Task HazirlaSelectListelerAsync()
    {
        // Randevular
        var randevular = await _context.Randevular
            .Include(r => r.Danisan)
            // SeansTipi kaldırıldı - artık UzmanlikAlani kullanılıyor
            .Where(r => r.AktifMi)
            .OrderByDescending(r => r.Baslangic)
            .Select(r => new
            {
                Id = r.Id,
                Text = (r.Danisan != null ? r.Danisan.AdSoyad : "Grup Seansı") + " - " + r.Baslangic.ToString("dd.MM.yyyy HH:mm") + " - " + (r.UzmanlikAlaniKategorisi != null ? r.UzmanlikAlaniKategorisi.Ad : "Bilinmeyen")
            })
            .ToListAsync();

        ViewBag.Randevular = randevular.Select(r => new SelectListItem(r.Text, r.Id.ToString())).ToList();

        // Terapistler
        var terapistler = await _context.Terapistler
            .Where(t => t.AktifMi && !t.KurumdanAyrildiMi)
            .OrderBy(t => t.AdSoyad)
            .Select(t => new SelectListItem(t.AdSoyad, t.Id.ToString()))
            .ToListAsync();

        ViewBag.Terapistler = terapistler;
    }
} 