using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RehabilitasyonRandevuSistemi.Data;
using RehabilitasyonRandevuSistemi.Models;
using System.Security.Claims;

namespace RehabilitasyonRandevuSistemi.Controllers;

/// <summary>
/// 💸 Gider Yönetimi - Basit ve anlaşılır
/// </summary>
[Authorize(Roles = "Admin,Yetkili")]
public class GiderController : BaseController
{
    private readonly ApplicationDbContext _context;

    public GiderController(ApplicationDbContext context, ILogger<GiderController> logger)
        : base(logger)
    {
        _context = context;
    }

    /// <summary>
    /// 📋 Gider listesi
    /// </summary>
    public async Task<IActionResult> Index(string? arama, int? kategori, bool? odendi, int sayfa = 1)
    {
        var query = _context.Giderler
            .Include(g => g.GiderKategorisi)
            .Where(g => g.AktifMi);

        // Arama filtresi
        if (!string.IsNullOrEmpty(arama))
        {
            query = query.Where(g => g.Aciklama.Contains(arama) || 
                                   (g.Not != null && g.Not.Contains(arama)));
        }

        // Kategori filtresi
        if (kategori.HasValue)
        {
            query = query.Where(g => g.GiderKategorisiId == kategori.Value);
        }

        // Ödeme durumu filtresi
        if (odendi.HasValue)
        {
            query = query.Where(g => g.OdendiMi == odendi.Value);
        }

        // Toplam kayıt sayısı
        var toplamKayit = await query.CountAsync();

        // Sayfalama
        var giderler = await query
            .OrderByDescending(g => g.Tarih)
            .ThenByDescending(g => g.KayitTarihi)
            .Skip((sayfa - 1) * 20)
            .Take(20)
            .ToListAsync();

        // ViewBag değerleri
        ViewBag.Kategoriler = await GetKategorilerAsync();
        ViewBag.Arama = arama;
        ViewBag.SeciliKategori = kategori;
        ViewBag.Odendi = odendi;
        ViewBag.Sayfa = sayfa;
        ViewBag.ToplamSayfa = (int)Math.Ceiling((double)toplamKayit / 20);

        return View(giderler);
    }

    /// <summary>
    /// ➕ Yeni gider formu
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Ekle()
    {
        var model = new Gider
        {
            Tarih = DateTime.Today,
            AktifMi = true
        };

        await FillSelectListsAsync(model);
        return View(model);
    }

    /// <summary>
    /// 💾 Yeni gider kaydet
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Ekle(Gider model)
    {
        try
        {
            // Checkbox değerlerini işle
            if (Request.Form.ContainsKey("OdendiMi"))
            {
                model.OdendiMi = ProcessCheckboxValue("OdendiMi");
            }
            if (Request.Form.ContainsKey("AktifMi"))
            {
                model.AktifMi = ProcessCheckboxValue("AktifMi");
            }

            // Ödeme tarihi kontrolü
            if (model.OdendiMi && !model.OdemeTarihi.HasValue)
            {
                model.OdemeTarihi = DateTime.Today;
            }
            else if (!model.OdendiMi)
            {
                model.OdemeTarihi = null;
            }

            // Model validasyonu
            if (!ModelState.IsValid)
            {
                await FillSelectListsAsync(model);
                return View(model);
            }

            // Yeni gider oluştur
            var yeniGider = new Gider
            {
                Aciklama = model.Aciklama.Trim(),
                Tutar = model.Tutar,
                Tarih = model.Tarih,
                GiderKategorisiId = model.GiderKategorisiId,
                OdendiMi = model.OdendiMi,
                OdemeTarihi = model.OdemeTarihi,
                Not = model.Not?.Trim(),
                AktifMi = model.AktifMi,
                KayitTarihi = DateTime.Now,
                OlusturanKullaniciId = GetCurrentUserId()
            };

            _context.Giderler.Add(yeniGider);
            await _context.SaveChangesAsync();

            TempData["BilgiMesaji"] = "✅ Gider kaydı başarıyla eklendi.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            LogError(ex, "Gider eklenirken hata oluştu");
            ModelState.AddModelError("", "Gider kaydı eklenirken bir hata oluştu.");
            await FillSelectListsAsync(model);
            return View(model);
        }
    }

    /// <summary>
    /// ✏️ Gider düzenleme formu
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Duzenle(int id)
    {
        var gider = await _context.Giderler
            .Include(g => g.GiderKategorisi)
            .FirstOrDefaultAsync(g => g.Id == id && g.AktifMi);

        if (gider == null)
        {
            TempData["HataMesaji"] = "❌ Gider kaydı bulunamadı.";
            return RedirectToAction(nameof(Index));
        }

        await FillSelectListsAsync(gider);
        return View(gider);
    }

    /// <summary>
    /// 💾 Gider güncelle
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Duzenle(int id, Gider model)
    {
        try
        {
            // Checkbox değerlerini işle
            if (Request.Form.ContainsKey("OdendiMi"))
            {
                model.OdendiMi = ProcessCheckboxValue("OdendiMi");
            }
            if (Request.Form.ContainsKey("AktifMi"))
            {
                model.AktifMi = ProcessCheckboxValue("AktifMi");
            }

            // Ödeme tarihi kontrolü
            if (model.OdendiMi && !model.OdemeTarihi.HasValue)
            {
                model.OdemeTarihi = DateTime.Today;
            }
            else if (!model.OdendiMi)
            {
                model.OdemeTarihi = null;
            }

            // Model validasyonu
            if (!ModelState.IsValid)
            {
                await FillSelectListsAsync(model);
                return View(model);
            }

            var gider = await _context.Giderler.FindAsync(id);
            if (gider == null)
            {
                TempData["HataMesaji"] = "❌ Gider kaydı bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            // Güncelle
            gider.Aciklama = model.Aciklama.Trim();
            gider.Tutar = model.Tutar;
            gider.Tarih = model.Tarih;
            gider.GiderKategorisiId = model.GiderKategorisiId;
            gider.OdendiMi = model.OdendiMi;
            gider.OdemeTarihi = model.OdemeTarihi;
            gider.Not = model.Not?.Trim();
            gider.AktifMi = model.AktifMi;
            gider.GuncellenmeTarihi = DateTime.Now;
            gider.GuncelleyenKullaniciId = GetCurrentUserId();

            await _context.SaveChangesAsync();
            TempData["BilgiMesaji"] = "✅ Gider kaydı başarıyla güncellendi.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            LogError(ex, "Gider güncellenirken hata oluştu");
            ModelState.AddModelError("", "Gider kaydı güncellenirken bir hata oluştu.");
            await FillSelectListsAsync(model);
            return View(model);
        }
    }

    /// <summary>
    /// 👁️ Gider detayı
    /// </summary>
    public async Task<IActionResult> Detay(int id)
    {
        var gider = await _context.Giderler
            .Include(g => g.GiderKategorisi)
            .Include(g => g.OlusturanKullanici)
            .Include(g => g.GuncelleyenKullanici)
            .FirstOrDefaultAsync(g => g.Id == id && g.AktifMi);

        if (gider == null)
        {
            TempData["HataMesaji"] = "❌ Gider kaydı bulunamadı.";
            return RedirectToAction(nameof(Index));
        }

        return View(gider);
    }

    /// <summary>
    /// 🗑️ Gider sil (soft delete)
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Sil(int id)
    {
        try
        {
            var gider = await _context.Giderler.FindAsync(id);
            if (gider == null)
            {
                TempData["HataMesaji"] = "❌ Gider kaydı bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            gider.AktifMi = false;
            gider.GuncellenmeTarihi = DateTime.Now;
            gider.GuncelleyenKullaniciId = GetCurrentUserId();

            await _context.SaveChangesAsync();
            TempData["BilgiMesaji"] = "✅ Gider kaydı başarıyla silindi.";
        }
        catch (Exception ex)
        {
            LogError(ex, "Gider silinirken hata oluştu");
            TempData["HataMesaji"] = "❌ Gider kaydı silinirken bir hata oluştu.";
        }

        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// 📊 Kategorileri getir
    /// </summary>
    private async Task<List<SelectListItem>> GetKategorilerAsync()
    {
        return await _context.GiderKategorileri
            .Where(k => k.AktifMi)
            .OrderBy(k => k.Ad)
            .Select(k => new SelectListItem
            {
                Value = k.Id.ToString(),
                Text = k.Ad
            })
            .ToListAsync();
    }

    /// <summary>
    /// 📋 Select listleri doldur
    /// </summary>
    private async Task FillSelectListsAsync(Gider model)
    {
        model.GiderKategorileri = await GetKategorilerAsync();
    }
}