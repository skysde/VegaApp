using BCrypt.Net;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RehabilitasyonRandevuSistemi.Data;
using RehabilitasyonRandevuSistemi.Models;
using RehabilitasyonRandevuSistemi.Models.ViewModels;
using RehabilitasyonRandevuSistemi.Services;
using RehabilitasyonRandevuSistemi.Extensions;

namespace RehabilitasyonRandevuSistemi.Controllers;

/// <summary>
/// 👤 Kullanıcı yönetimi controller'ı
/// </summary>
[Authorize(Roles = "Admin,Yetkili")]
public class KullaniciController : BaseController
{
    private readonly ApplicationDbContext _context;
    private readonly ICacheService _cacheService;

    public KullaniciController(ApplicationDbContext context, ICacheService cacheService, ILogger<KullaniciController> logger, IHelperService helperService)
        : base(logger, cacheService: null, unitOfWork: null, helperService: helperService)
    {
        _context = context;
        _cacheService = cacheService;
    }

    // 📋 Kullanıcı Listesi
    public async Task<IActionResult> Index(int page = 1, int pageSize = 20, string? searchTerm = null, string? rol = null, string? durum = null)
    {
        try
        {
            var currentUser = await GetCurrentUserAsync();
            var cacheKey = $"kullanicilar_page_{page}_size_{pageSize}_search_{searchTerm}_rol_{rol}_durum_{durum}_user_{currentUser.Id}";
            
            var result = await _cacheService.GetOrSetAsync(cacheKey, async () =>
            {
                var query = _context.Kullanicilar
                    .Include(k => k.Rol)
                    .AsQueryable();

                // 🔐 Rol bazlı filtreleme
                if (currentUser.Rol.Ad == "Terapist")
                {
                    // Terapist sadece kendi bilgilerini görebilir
                    query = query.Where(k => k.Id == currentUser.Id);
                }
                else if (currentUser.Rol.Ad == "Yetkili")
                {
                    // Yetkili Admin hariç tüm kullanıcıları görebilir
                    query = query.Where(k => k.Rol.Ad != "Admin");
                }
                // Admin: Tüm kullanıcılar (filtre yok)

                // Arama filtresi
                if (!string.IsNullOrWhiteSpace(searchTerm))
                {
                    query = query.Where(k => 
                        k.AdSoyad.Contains(searchTerm) ||
                        k.KullaniciAdi.Contains(searchTerm));
                }

                // Rol filtresi
                if (!string.IsNullOrWhiteSpace(rol))
                {
                    query = query.Where(k => k.Rol.Ad == rol);
                }

                // Durum filtresi
                if (!string.IsNullOrWhiteSpace(durum))
                {
                    if (durum == "aktif")
                        query = query.Where(k => k.AktifMi);
                    else if (durum == "pasif")
                        query = query.Where(k => !k.AktifMi);
                }

                var totalCount = await query.CountAsync();
                var kullanicilar = await query
                    .OrderByDescending(k => k.Id)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                return new
                {
                    Kullanicilar = kullanicilar,
                    TotalCount = totalCount,
                    CurrentPage = page,
                    PageSize = pageSize,
                    TotalPages = (int)Math.Ceiling((double)totalCount / pageSize)
                };
            }, TimeSpan.FromMinutes(5));

            ViewData["CurrentPage"] = result.CurrentPage;
            ViewData["TotalPages"] = result.TotalPages;
            ViewData["TotalCount"] = result.TotalCount;
            ViewData["PageSize"] = result.PageSize;
            ViewData["HasPreviousPage"] = result.CurrentPage > 1;
            ViewData["HasNextPage"] = result.CurrentPage < result.TotalPages;
            ViewData["SearchTerm"] = searchTerm;
            ViewData["Rol"] = rol;
            ViewData["Durum"] = durum;
            
            // Rol listesini ViewBag'e ekle
            try
            {
                ViewBag.Roller = await GetRolListAsync();
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Rol listesi alınırken hata oluştu");
                ViewBag.Roller = new List<SelectListItem>();
            }
            ViewBag.CurrentUserId = currentUser.Id;

            return View(result.Kullanicilar);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Kullanıcı listesi alınırken hata oluştu");
            AddErrorMessage("Kullanıcı listesi yüklenirken bir hata oluştu.");
            return View(new List<Kullanici>());
        }
    }

    // ➕ Yeni Kullanıcı (GET)
    [HttpGet]
    public async Task<IActionResult> Ekle()
    {
        ViewBag.Roller = await GetRolListAsync();
        return View();
    }

    // ➕ Yeni Kullanıcı (POST)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Ekle(KullaniciViewModel model)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Roller = await GetRolListAsync();
            return View(model);
        }

        // Kullanıcı adı benzersizlik kontrolü
        if (await _context.Kullanicilar.AnyAsync(k => k.KullaniciAdi == model.KullaniciAdi))
        {
            ModelState.AddModelError("KullaniciAdi", "Bu kullanıcı adı zaten kullanılıyor.");
            ViewBag.Roller = await GetRolListAsync();
            return View(model);
        }

        var kullanici = new Kullanici
        {
            AdSoyad = model.AdSoyad,
            KullaniciAdi = model.KullaniciAdi,
            ParolaHash = BCrypt.Net.BCrypt.HashPassword(model.Sifre),
            RolId = model.RolId,
            AktifMi = model.AktifMi,
            KayitTarihi = DateTime.Now,
            KullaniciGuid = Guid.NewGuid(),
            OlusturmaTarihi = DateTime.Now,
            OlusturanKullaniciId = GetCurrentUserId()
        };

        _context.Kullanicilar.Add(kullanici);
        await _context.SaveChangesAsync();

        // Cache'i temizle
            await _cacheService.InvalidateKullaniciCacheAsync();

        TempData["BasariMesaji"] = "✅ Kullanıcı başarıyla eklendi.";
        return RedirectToAction(nameof(Index));
    }

    // 📝 Kullanıcı Düzenle (GET)
    [HttpGet]
    public async Task<IActionResult> Duzenle(int id)
    {
        var currentUser = await GetCurrentUserAsync();
        var kullanici = await _context.Kullanicilar
            .Include(k => k.Rol)
            .FirstOrDefaultAsync(k => k.Id == id);
        
        if (kullanici == null)
            return NotFound();

        // 🔐 Rol bazlı erişim kontrolü
        if (currentUser.Rol.Ad == "Terapist" && kullanici.Id != currentUser.Id)
        {
            TempData["HataMesaji"] = "❌ Sadece kendi bilgilerinizi düzenleyebilirsiniz.";
            return RedirectToAction(nameof(Index));
        }
        
        if (currentUser.Rol.Ad == "Yetkili" && kullanici.Rol.Ad == "Admin")
        {
            TempData["HataMesaji"] = "❌ Admin kullanıcılarını düzenleyemezsiniz.";
            return RedirectToAction(nameof(Index));
        }

        var model = new KullaniciViewModel
        {
            Id = kullanici.Id,
            AdSoyad = kullanici.AdSoyad,
            KullaniciAdi = kullanici.KullaniciAdi,
            RolId = kullanici.RolId,
            AktifMi = kullanici.AktifMi
        };

        ViewBag.Roller = await GetRolListAsync();
        return View(model);
    }

    // 💾 Kullanıcı Güncelle (POST)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Duzenle(int id, KullaniciViewModel model)
    {
        if (id != model.Id)
            return NotFound();

        var currentUser = await GetCurrentUserAsync();
        var kullanici = await _context.Kullanicilar
            .Include(k => k.Rol)
            .FirstOrDefaultAsync(k => k.Id == id);
        
        if (kullanici == null)
            return NotFound();

        // 🔐 Rol bazlı erişim kontrolü
        if (currentUser.Rol.Ad == "Terapist" && kullanici.Id != currentUser.Id)
        {
            TempData["HataMesaji"] = "❌ Sadece kendi bilgilerinizi düzenleyebilirsiniz.";
            return RedirectToAction(nameof(Index));
        }
        
        if (currentUser.Rol.Ad == "Yetkili" && kullanici.Rol.Ad == "Admin")
        {
            TempData["HataMesaji"] = "❌ Admin kullanıcılarını düzenleyemezsiniz.";
            return RedirectToAction(nameof(Index));
        }

        if (!ModelState.IsValid)
        {
            ViewBag.Roller = await GetRolListAsync();
            return View(model);
        }

        // Kullanıcı adı benzersizlik kontrolü (kendisi hariç)
        if (await _context.Kullanicilar.AnyAsync(k => k.KullaniciAdi == model.KullaniciAdi && k.Id != id))
        {
            ModelState.AddModelError("KullaniciAdi", "Bu kullanıcı adı zaten kullanılıyor.");
            ViewBag.Roller = await GetRolListAsync();
            return View(model);
        }

        kullanici.AdSoyad = model.AdSoyad;
        kullanici.KullaniciAdi = model.KullaniciAdi;
        kullanici.RolId = model.RolId;
        kullanici.AktifMi = model.AktifMi;

        // Şifre değiştirilmişse güncelle
        if (!string.IsNullOrEmpty(model.Sifre))
        {
            kullanici.ParolaHash = BCrypt.Net.BCrypt.HashPassword(model.Sifre);
        }

        await _context.SaveChangesAsync();

        // Cache'i temizle
            await _cacheService.InvalidateKullaniciCacheAsync();

        TempData["BasariMesaji"] = "✅ Kullanıcı başarıyla güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    // ⛔ Kullanıcıyı Pasif Yap
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> PasifYap(int id)
    {
        var kullanici = await _context.Kullanicilar.FindAsync(id);
        if (kullanici == null)
            return NotFound();

        kullanici.AktifMi = false;
        await _context.SaveChangesAsync();

        // Cache'i temizle
            await _cacheService.InvalidateKullaniciCacheAsync();

        TempData["BilgiMesaji"] = "⚠️ Kullanıcı pasif hale getirildi.";
        return RedirectToAction(nameof(Index));
    }

    // ✔️ Kullanıcıyı Aktif Yap
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AktifYap(int id)
    {
        var kullanici = await _context.Kullanicilar.FindAsync(id);
        if (kullanici == null)
            return NotFound();

        kullanici.AktifMi = true;
        await _context.SaveChangesAsync();

        // Cache'i temizle
            await _cacheService.InvalidateKullaniciCacheAsync();

        TempData["BilgiMesaji"] = "✔️ Kullanıcı aktif hale getirildi.";
        return RedirectToAction(nameof(Index));
    }

    // 🗑️ Kullanıcıyı Kalıcı Olarak Sil
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Sil(int id)
    {
        var currentUser = await GetCurrentUserAsync();
        var kullanici = await _context.Kullanicilar
            .Include(k => k.Rol)
            .FirstOrDefaultAsync(k => k.Id == id);
        
        if (kullanici == null)
            return NotFound();

        // 🔐 Rol bazlı silme kontrolü
        if (currentUser.Rol.Ad == "Terapist")
        {
            TempData["HataMesaji"] = "❌ Kullanıcı silme yetkiniz bulunmamaktadır.";
            return RedirectToAction(nameof(Index));
        }
        
        if (currentUser.Rol.Ad == "Yetkili" && kullanici.Rol.Ad == "Admin")
        {
            TempData["HataMesaji"] = "❌ Admin kullanıcılarını silemezsiniz.";
            return RedirectToAction(nameof(Index));
        }

        // Kendi hesabını silme kontrolü
        if (kullanici.Id == GetCurrentUserId())
        {
            TempData["HataMesaji"] = "❌ Kendi hesabınızı silemezsiniz.";
            return RedirectToAction(nameof(Index));
        }

        _context.Kullanicilar.Remove(kullanici);
        await _context.SaveChangesAsync();

        // Cache'i temizle
        await _cacheService.InvalidateKullaniciCacheAsync();

        TempData["BilgiMesaji"] = "🗑️ Kullanıcı silindi.";
        return RedirectToAction(nameof(Index));
    }

    // 👤 Mevcut kullanıcıyı getirir
    private async Task<Kullanici> GetCurrentUserAsync()
    {
        try
        {
            var currentUserId = GetCurrentUserId();
            var kullanici = await _context.Kullanicilar
                .Include(k => k.Rol)
                .FirstOrDefaultAsync(k => k.Id == currentUserId);
            
            if (kullanici == null)
            {
                Logger.LogError("Mevcut kullanıcı bulunamadı. UserId: {UserId}", currentUserId);
                throw new UnauthorizedAccessException("Kullanıcı bulunamadı");
            }
            
            return kullanici;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Mevcut kullanıcı alınırken hata oluştu");
            throw;
        }
    }

    // 📋 Rolleri ViewBag için hazırlar
    private async Task<List<SelectListItem>> GetRolListAsync()
    {
        try
        {
            var currentUser = await GetCurrentUserAsync();
            var query = _context.Roller.AsQueryable();

            // 🔐 Rol bazlı rol listesi filtreleme
            if (currentUser.Rol.Ad == "Yetkili")
            {
                // Yetkili sadece Terapist rolünü görebilir
                query = query.Where(r => r.Ad == "Terapist");
            }
            else if (currentUser.Rol.Ad == "Terapist")
            {
                // Terapist rol değiştiremez
                return new List<SelectListItem>();
            }
            // Admin: Tüm roller

            return await query
                .Select(r => new SelectListItem
                {
                    Value = r.Id.ToString(),
                    Text = r.Ad
                }).ToListAsync();
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Rol listesi alınırken hata oluştu");
            return new List<SelectListItem>();
        }
    }
}
