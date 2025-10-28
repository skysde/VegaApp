using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RehabilitasyonRandevuSistemi.Data;
using RehabilitasyonRandevuSistemi.Models;
using RehabilitasyonRandevuSistemi.Models.ViewModels;
using RehabilitasyonRandevuSistemi.Services;
using System.Security.Claims;

namespace RehabilitasyonRandevuSistemi.Controllers;

/// <summary>
/// 👨‍⚕️ Doktor yönetimi controller'ı
/// </summary>
[Authorize(Roles = "Admin")]
public class DoktorController : BaseController
{
    private readonly ApplicationDbContext _context;
    private readonly IDoktorService _doktorService;

    public DoktorController(ApplicationDbContext context, IDoktorService doktorService, ILogger<DoktorController> logger)
        : base(logger)
    {
        _context = context;
        _doktorService = doktorService;
    }

    /// <summary>
    /// 📋 Doktor listesi
    /// </summary>
    public async Task<IActionResult> Index(int page = 1, int pageSize = 20, string? searchTerm = null)
    {
        try
        {
            page = Math.Max(1, page);
            pageSize = Math.Min(Math.Max(1, pageSize), 100);

            var query = _context.Doktorlar.Where(d => d.AktifMi);

            // Arama filtresi
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(d => 
                    d.AdSoyad.Contains(searchTerm) ||
                    (d.UzmanlikAlani != null && d.UzmanlikAlani.Contains(searchTerm)) ||
                    (d.HastaneKurum != null && d.HastaneKurum.Contains(searchTerm)));
            }

            var totalCount = await query.CountAsync();
            var doktorlar = await query
                .OrderBy(d => d.AdSoyad)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // İstatistikleri al
            var statistics = await _doktorService.GetStatisticsAsync();

            ViewData["CurrentPage"] = page;
            ViewData["TotalPages"] = (int)Math.Ceiling((double)totalCount / pageSize);
            ViewData["TotalCount"] = totalCount;
            ViewData["PageSize"] = pageSize;
            ViewData["SearchTerm"] = searchTerm;
            ViewData["Statistics"] = statistics;

            return View(doktorlar);
        }
        catch (Exception ex)
        {
            LogError("Index", "Doktor", ex);
            SetErrorMessage("Doktor listesi yüklenirken bir hata oluştu.");
            return View(new List<Doktor>());
        }
    }

    /// <summary>
    /// 👁️ Doktor detayları
    /// </summary>
    public async Task<IActionResult> Detay(int id)
    {
        try
        {
            var doktor = await _doktorService.GetByIdAsync(id);
            if (doktor == null)
            {
                SetErrorMessage("Doktor bulunamadı.");
                return RedirectToAction(nameof(Index));
            }

            return View(doktor);
        }
        catch (Exception ex)
        {
            LogError("Detay", "Doktor", ex);
            SetErrorMessage("Doktor detayları yüklenirken bir hata oluştu.");
            return RedirectToAction(nameof(Index));
        }
    }

    /// <summary>
    /// ➕ Yeni doktor ekleme formu
    /// </summary>
    public IActionResult Ekle()
    {
        return View(new DoktorViewModel());
    }

    /// <summary>
    /// 💾 Yeni doktor kaydetme
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Ekle(DoktorViewModel model)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var doktor = new Doktor
            {
                AdSoyad = model.AdSoyad,
                UzmanlikAlani = model.UzmanlikAlani,
                HastaneKurum = model.HastaneKurum,
                AktifMi = true,
                OlusturmaTarihi = DateTime.Now,
                OlusturanKullaniciId = GetCurrentUserId() ?? 0
            };

            var success = await _doktorService.AddAsync(doktor);

            if (success)
            {
                SetSuccessMessage("Doktor başarıyla eklendi.");
                return RedirectToAction(nameof(Index));
            }
            else
            {
                SetErrorMessage("Doktor eklenirken bir hata oluştu.");
                return View(model);
            }
        }
        catch (Exception ex)
        {
            LogError("Ekle", "Doktor", ex);
            SetErrorMessage("Doktor eklenirken bir hata oluştu.");
            return View(model);
        }
    }

    /// <summary>
    /// ✏️ Doktor düzenleme formu
    /// </summary>
    public async Task<IActionResult> Duzenle(int id)
    {
        try
        {
            var doktor = await _doktorService.GetByIdAsync(id);
            if (doktor == null)
            {
                SetErrorMessage("Doktor bulunamadı.");
                return RedirectToAction(nameof(Index));
            }

            var model = new DoktorViewModel
            {
                Id = doktor.Id,
                AdSoyad = doktor.AdSoyad,
                UzmanlikAlani = doktor.UzmanlikAlani,
                HastaneKurum = doktor.HastaneKurum,
                AktifMi = doktor.AktifMi
            };

            return View(model);
        }
        catch (Exception ex)
        {
            LogError("Duzenle", "Doktor", ex);
            SetErrorMessage("Doktor düzenleme formu yüklenirken bir hata oluştu.");
            return RedirectToAction(nameof(Index));
        }
    }

    /// <summary>
    /// 💾 Doktor güncelleme
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Duzenle(DoktorViewModel model)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var doktor = await _doktorService.GetByIdAsync(model.Id ?? 0);
            if (doktor == null)
            {
                SetErrorMessage("Doktor bulunamadı.");
                return RedirectToAction(nameof(Index));
            }

            doktor.AdSoyad = model.AdSoyad;
            doktor.UzmanlikAlani = model.UzmanlikAlani;
            doktor.HastaneKurum = model.HastaneKurum;
            doktor.GuncellenmeTarihi = DateTime.Now;
            doktor.GuncelleyenKullaniciId = GetCurrentUserId() ?? 0;

            var success = await _doktorService.UpdateAsync(doktor);

            if (success)
            {
                SetSuccessMessage("Doktor başarıyla güncellendi.");
                return RedirectToAction(nameof(Index));
            }
            else
            {
                SetErrorMessage("Doktor güncellenirken bir hata oluştu.");
                return View(model);
            }
        }
        catch (Exception ex)
        {
            LogError("Duzenle", "Doktor", ex);
            SetErrorMessage("Doktor güncellenirken bir hata oluştu.");
            return View(model);
        }
    }

    /// <summary>
    /// 🗑️ Doktor silme
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Sil(int id)
    {
        try
        {
            var success = await _doktorService.DeleteAsync(id);

            if (success)
            {
                SetSuccessMessage("Doktor başarıyla silindi.");
            }
            else
            {
                SetErrorMessage("Doktor silinirken bir hata oluştu.");
            }

            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            LogError("Sil", "Doktor", ex);
            SetErrorMessage("Doktor silinirken bir hata oluştu.");
            return RedirectToAction(nameof(Index));
        }
    }

    /// <summary>
    /// 👤 Mevcut kullanıcı ID'sini al
    /// </summary>
    private new int? GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return int.TryParse(userIdClaim, out var userId) ? userId : null;
    }
}
