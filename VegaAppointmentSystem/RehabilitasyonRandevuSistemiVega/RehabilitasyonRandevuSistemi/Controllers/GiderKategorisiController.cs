using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RehabilitasyonRandevuSistemi.Data;
using RehabilitasyonRandevuSistemi.Models;
using System.Security.Claims;

namespace RehabilitasyonRandevuSistemi.Controllers;

/// <summary>
/// 💸 Gider Kategorisi Yönetimi - Admin ve Yetkili kullanıcılar için
/// </summary>
[Authorize(Roles = "Admin,Yetkili")]
public class GiderKategorisiController : BaseController
{
    private readonly ApplicationDbContext _context;

    public GiderKategorisiController(ApplicationDbContext context, ILogger<GiderKategorisiController> logger)
        : base(logger)
    {
        _context = context;
    }

    /// <summary>
    /// 📋 Gider kategorilerini listeler
    /// </summary>
    public async Task<IActionResult> Index()
    {
        var kategoriler = await _context.GiderKategorileri
            .Where(k => k.AktifMi)
            .OrderBy(k => k.Ad)
            .ToListAsync();

        return View(kategoriler);
    }

    /// <summary>
    /// ➕ Yeni kategori formu
    /// </summary>
    [HttpGet]
    public IActionResult Ekle()
    {
        var model = new GiderKategorisi
        {
            AktifMi = true,
            RenkKodu = "#dc3545" // Varsayılan kırmızı
        };

        return View(model);
    }

    /// <summary>
    /// 💾 Yeni kategori kaydı
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Ekle(GiderKategorisi model)
    {
        if (!ModelState.IsValid)
            return View(model);

        // Kategori adı benzersizlik kontrolü
        var mevcutKategori = await _context.GiderKategorileri
            .FirstOrDefaultAsync(k => k.Ad.ToLower() == model.Ad.ToLower());

        if (mevcutKategori != null)
        {
            ModelState.AddModelError("Ad", "Bu kategori adı zaten kullanılıyor.");
            return View(model);
        }

        // Audit alanları
        model.KayitTarihi = DateTime.Now;
        model.OlusturanKullaniciId = GetCurrentUserId();

        _context.GiderKategorileri.Add(model);
        await _context.SaveChangesAsync();

        TempData["BilgiMesaji"] = "✅ Gider kategorisi başarıyla eklendi.";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// ✏️ Kategori düzenleme formu
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Duzenle(int id)
    {
        var kategori = await _context.GiderKategorileri.FindAsync(id);
        if (kategori == null)
        {
            TempData["HataMesaji"] = "❌ Kategori bulunamadı.";
            return RedirectToAction(nameof(Index));
        }

        return View(kategori);
    }

    /// <summary>
    /// 💾 Kategori güncelleme
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Duzenle(int id, GiderKategorisi model)
    {
        if (id != model.Id)
        {
            TempData["HataMesaji"] = "❌ Geçersiz kategori ID.";
            return RedirectToAction(nameof(Index));
        }

        if (!ModelState.IsValid)
            return View(model);

        // Kategori adı benzersizlik kontrolü (kendisi hariç)
        var mevcutKategori = await _context.GiderKategorileri
            .FirstOrDefaultAsync(k => k.Ad.ToLower() == model.Ad.ToLower() && k.Id != id);

        if (mevcutKategori != null)
        {
            ModelState.AddModelError("Ad", "Bu kategori adı zaten kullanılıyor.");
            return View(model);
        }

        try
        {
            var kategori = await _context.GiderKategorileri.FindAsync(id);
            if (kategori == null)
            {
                TempData["HataMesaji"] = "❌ Kategori bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            // Güncelleme
            kategori.Ad = model.Ad;
            kategori.Aciklama = model.Aciklama;
            kategori.RenkKodu = model.RenkKodu;
            kategori.AktifMi = model.AktifMi;
            kategori.GuncellenmeTarihi = DateTime.Now;
            kategori.GuncelleyenKullaniciId = GetCurrentUserId();

            await _context.SaveChangesAsync();
            TempData["BilgiMesaji"] = "✅ Gider kategorisi başarıyla güncellendi.";
        }
        catch (DbUpdateConcurrencyException)
        {
            TempData["HataMesaji"] = "❌ Kategori güncellenirken bir hata oluştu.";
        }

        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// 🗑️ Kategori silme (soft delete)
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Sil(int id)
    {
        var kategori = await _context.GiderKategorileri.FindAsync(id);
        if (kategori == null)
        {
            return Json(new { success = false, message = "Kategori bulunamadı." });
        }

        // Kategori kullanımda mı kontrol et
        var kullanilanKategori = await _context.Giderler
            .AnyAsync(g => g.GiderKategorisiId == id && g.AktifMi);

        if (kullanilanKategori)
        {
            return Json(new { success = false, message = "Bu kategori kullanımda olduğu için silinemez." });
        }

        // Soft delete
        kategori.AktifMi = false;
        kategori.GuncellenmeTarihi = DateTime.Now;
        kategori.GuncelleyenKullaniciId = GetCurrentUserId();

        await _context.SaveChangesAsync();

        return Json(new { success = true, message = "Kategori başarıyla silindi." });
    }

    /// <summary>
    /// 🔍 Kategori detayları
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Detay(int id)
    {
        var kategori = await _context.GiderKategorileri
            .Include(k => k.Giderler.Where(g => g.AktifMi))
            .FirstOrDefaultAsync(k => k.Id == id && k.AktifMi);

        if (kategori == null)
        {
            TempData["HataMesaji"] = "❌ Kategori bulunamadı.";
            return RedirectToAction(nameof(Index));
        }

        return View(kategori);
    }

    /// <summary>
    /// 📊 Kategori istatistikleri (AJAX)
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetKategoriIstatistikleri()
    {
        var istatistikler = await _context.GiderKategorileri
            .Where(k => k.AktifMi)
            .Select(k => new
            {
                k.Id,
                k.Ad,
                k.RenkKodu,
                ToplamGider = k.Giderler.Where(g => g.AktifMi).Sum(g => g.Tutar),
                GiderSayisi = k.Giderler.Count(g => g.AktifMi),
                OdenecekGider = k.Giderler.Where(g => g.AktifMi && !g.OdendiMi).Sum(g => g.Tutar)
            })
            .OrderByDescending(x => x.ToplamGider)
            .ToListAsync();

        return Json(istatistikler);
    }

    /// <summary>
    /// 🎨 Renk paleti (AJAX)
    /// </summary>
    [HttpGet]
    public IActionResult GetRenkPaleti()
    {
        var renkler = new[]
        {
            "#28a745", "#dc3545", "#007bff", "#ffc107", "#17a2b8",
            "#6f42c1", "#e83e8c", "#fd7e14", "#20c997", "#6c757d",
            "#343a40", "#f8f9fa", "#dee2e6", "#adb5bd", "#495057"
        };

        return Json(renkler);
    }

    /// <summary>
    /// 👤 Mevcut kullanıcı ID'sini al
    /// </summary>
    private new int GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return int.TryParse(userIdClaim, out var userId) ? userId : 1;
    }
}
