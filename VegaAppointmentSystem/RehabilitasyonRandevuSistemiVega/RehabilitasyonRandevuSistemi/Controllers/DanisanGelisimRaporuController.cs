using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RehabilitasyonRandevuSistemi.Data;
using RehabilitasyonRandevuSistemi.Models.ViewModels;
using RehabilitasyonRandevuSistemi.Services;
using System.Security.Claims;

namespace RehabilitasyonRandevuSistemi.Controllers;

/// <summary>
/// 📈 Danışan gelişim raporu yönetimi controller'ı
/// </summary>
public class DanisanGelisimRaporuController : Controller
{
    private readonly IDanisanGelisimRaporuService _gelisimRaporuService;
    private readonly ApplicationDbContext _context;
    private readonly ILogger<DanisanGelisimRaporuController> _logger;

    public DanisanGelisimRaporuController(
        IDanisanGelisimRaporuService gelisimRaporuService,
        ApplicationDbContext context,
        ILogger<DanisanGelisimRaporuController> logger)
    {
        _gelisimRaporuService = gelisimRaporuService;
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// 📋 Gelişim raporları listesi
    /// </summary>
    public async Task<IActionResult> Index()
    {
        try
        {
            var raporlar = await _gelisimRaporuService.GetAllAsync();
            var istatistikler = await _gelisimRaporuService.GetRaporIstatistikleriAsync();

            ViewData["ToplamRapor"] = istatistikler.GetValueOrDefault("ToplamRapor", 0);
            ViewData["BuAyRapor"] = istatistikler.GetValueOrDefault("BuAyRapor", 0);
            // OrtalamaGelisimPuani kaldırıldı - Test sonuçlarından hesaplanacak
            ViewData["OrtalamaDevamOrani"] = istatistikler.GetValueOrDefault("OrtalamaDevamOrani", 0);

            return View(raporlar);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Gelişim raporları listesi yüklenirken hata oluştu");
            TempData["Error"] = "Gelişim raporları listesi yüklenirken bir hata oluştu.";
            return View(new List<Models.DanisanGelisimRaporu>());
        }
    }

    /// <summary>
    /// 👁️ Gelişim raporu detayı
    /// </summary>
    public async Task<IActionResult> Detay(int id)
    {
        try
        {
            var rapor = await _gelisimRaporuService.GetByIdAsync(id);
            if (rapor == null)
            {
                TempData["Error"] = "Gelişim raporu bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            return View(rapor);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Gelişim raporu detayı yüklenirken hata oluştu: {Id}", id);
            TempData["Error"] = "Gelişim raporu detayı yüklenirken bir hata oluştu.";
            return RedirectToAction(nameof(Index));
        }
    }

    /// <summary>
    /// ➕ Yeni gelişim raporu ekleme formu
    /// </summary>
    public async Task<IActionResult> Ekle(int? danisanId = null)
    {
        try
        {
            var model = new DanisanGelisimRaporuViewModel
            {
                RaporTarihi = DateTime.Today
            };

            if (danisanId.HasValue)
            {
                model.DanisanId = danisanId.Value;
                var danisan = await _context.Danisanlar
                    .FirstOrDefaultAsync(d => d.Id == danisanId.Value);
                if (danisan != null)
                {
                    model.DanisanAdi = danisan.AdSoyad;
                }
            }

            await PopulateDropdownsAsync(model);
            return View(model);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Gelişim raporu ekleme formu yüklenirken hata oluştu");
            TempData["Error"] = "Form yüklenirken bir hata oluştu.";
            return RedirectToAction(nameof(Index));
        }
    }

    /// <summary>
    /// 💾 Yeni gelişim raporu kaydetme
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Ekle(DanisanGelisimRaporuViewModel model)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropdownsAsync(model);
                return View(model);
            }

            var kullaniciId = GetCurrentUserId();
            
            // Dosya upload işlemi
            if (model.EkDosyalar != null && model.EkDosyalar.Count > 0)
            {
                var dosyaYollari = new List<string>();
                
                foreach (var dosya in model.EkDosyalar)
                {
                    if (dosya.Length > 0)
                    {
                        // Dosya tipini kontrol et
                        var allowedExtensions = new[] { ".doc", ".docx", ".pdf", ".xls", ".xlsx", ".ppt", ".pptx", ".txt" };
                        var extension = Path.GetExtension(dosya.FileName).ToLowerInvariant();
                        
                        if (allowedExtensions.Contains(extension) && dosya.Length <= 10 * 1024 * 1024) // 10MB
                        {
                            var fileName = $"{Guid.NewGuid()}{extension}";
                            var filePath = Path.Combine("wwwroot", "uploads", "gelisim-raporlari", fileName);
                            
                            // Klasörü oluştur
                            Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);
                            
                            using (var stream = new FileStream(filePath, FileMode.Create))
                            {
                                await dosya.CopyToAsync(stream);
                            }
                            
                            dosyaYollari.Add($"uploads/gelisim-raporlari/{fileName}");
                        }
                    }
                }
                
                // Mevcut dosyaları güncelle
                model.MevcutDosyalar = dosyaYollari;
            }

            var rapor = await _gelisimRaporuService.CreateAsync(model, kullaniciId);

            TempData["Success"] = "Gelişim raporu başarıyla eklendi.";
            return RedirectToAction(nameof(Detay), new { id = rapor.Id });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Gelişim raporu eklenirken hata oluştu");
            TempData["Error"] = "Gelişim raporu eklenirken bir hata oluştu.";
            await PopulateDropdownsAsync(model);
            return View(model);
        }
    }

    /// <summary>
    /// ✏️ Gelişim raporu düzenleme formu
    /// </summary>
    public async Task<IActionResult> Duzenle(int id)
    {
        try
        {
            var rapor = await _gelisimRaporuService.GetByIdAsync(id);
            if (rapor == null)
            {
                TempData["Error"] = "Gelişim raporu bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            var model = new DanisanGelisimRaporuViewModel
            {
                Id = rapor.Id,
                DanisanId = rapor.DanisanId,
                RaporTarihi = rapor.RaporTarihi,
                RaporDonemi = rapor.RaporDonemi,
                GenelGelisimDurumu = rapor.GenelGelisimDurumu,
                Hedefler = rapor.Hedefler,
                UlasilanHedefler = rapor.UlasilanHedefler,
                DevamEdenHedefler = rapor.DevamEdenHedefler,
                YeniHedefler = rapor.YeniHedefler,
                Oneriler = rapor.Oneriler,
                VeliOnerileri = rapor.VeliOnerileri,
                ToplamSeansSayisi = rapor.ToplamSeansSayisi,
                KatildigiSeansSayisi = rapor.KatildigiSeansSayisi,
                DevamsizlikSayisi = rapor.DevamsizlikSayisi,
                MazeretliDevamsizlik = rapor.MazeretliDevamsizlik,
                MazeretsizDevamsizlik = rapor.MazeretsizDevamsizlik,
                DevamOrani = rapor.DevamOrani,
                // Gelişim puanları kaldırıldı - Test sonuçlarından otomatik gelecek
                GelisimNotlari = rapor.GelisimNotlari,
                DanisanAdi = rapor.DanisanAdi
            };

            await PopulateDropdownsAsync(model);
            return View(model);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Gelişim raporu düzenleme formu yüklenirken hata oluştu: {Id}", id);
            TempData["Error"] = "Form yüklenirken bir hata oluştu.";
            return RedirectToAction(nameof(Index));
        }
    }

    /// <summary>
    /// 💾 Gelişim raporu güncelleme
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Duzenle(int id, DanisanGelisimRaporuViewModel model)
    {
        try
        {
            if (id != model.Id)
            {
                TempData["Error"] = "Geçersiz işlem.";
                return RedirectToAction(nameof(Index));
            }

            if (!ModelState.IsValid)
            {
                await PopulateDropdownsAsync(model);
                return View(model);
            }

            var kullaniciId = GetCurrentUserId();
            await _gelisimRaporuService.UpdateAsync(id, model, kullaniciId);

            TempData["Success"] = "Gelişim raporu başarıyla güncellendi.";
            return RedirectToAction(nameof(Detay), new { id });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Gelişim raporu güncellenirken hata oluştu: {Id}", id);
            TempData["Error"] = "Gelişim raporu güncellenirken bir hata oluştu.";
            await PopulateDropdownsAsync(model);
            return View(model);
        }
    }

    /// <summary>
    /// 🗑️ Gelişim raporu silme
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Sil(int id)
    {
        try
        {
            var kullaniciId = GetCurrentUserId();
            var result = await _gelisimRaporuService.DeleteAsync(id, kullaniciId);

            if (result)
            {
                TempData["Success"] = "Gelişim raporu başarıyla silindi.";
            }
            else
            {
                TempData["Error"] = "Gelişim raporu silinirken bir hata oluştu.";
            }

            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Gelişim raporu silinirken hata oluştu: {Id}", id);
            TempData["Error"] = "Gelişim raporu silinirken bir hata oluştu.";
            return RedirectToAction(nameof(Index));
        }
    }

    /// <summary>
    /// 🔍 Gelişim raporu arama
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Ara(string? searchTerm)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return RedirectToAction(nameof(Index));
            }

            var raporlar = await _gelisimRaporuService.SearchAsync(searchTerm);
            ViewData["SearchTerm"] = searchTerm;
            ViewData["SearchResults"] = raporlar.Count;

            return View("Index", raporlar);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Gelişim raporu arama yapılırken hata oluştu: {SearchTerm}", searchTerm);
            TempData["Error"] = "Arama yapılırken bir hata oluştu.";
            return RedirectToAction(nameof(Index));
        }
    }

    /// <summary>
    /// 📄 Gelişim raporu çıktısı
    /// </summary>
    public async Task<IActionResult> Cikti(int id)
    {
        try
        {
            var rapor = await _gelisimRaporuService.GetByIdAsync(id);
            if (rapor == null)
            {
                TempData["Error"] = "Gelişim raporu bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            return View("Cikti", rapor);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Gelişim raporu çıktısı oluşturulurken hata oluştu: {Id}", id);
            TempData["Error"] = "Çıktı oluşturulurken bir hata oluştu.";
            return RedirectToAction(nameof(Index));
        }
    }

    /// <summary>
    /// 📊 Danışan gelişim raporları
    /// </summary>
    public async Task<IActionResult> DanisanRaporlari(int danisanId)
    {
        try
        {
            var raporlar = await _gelisimRaporuService.GetByDanisanIdAsync(danisanId);
            var danisan = await _context.Danisanlar
                .FirstOrDefaultAsync(d => d.Id == danisanId);

            ViewData["DanisanAdi"] = danisan?.AdSoyad ?? "Bilinmeyen Danışan";
            ViewData["DanisanId"] = danisanId;

            return View(raporlar);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Danışan gelişim raporları yüklenirken hata oluştu: {DanisanId}", danisanId);
            TempData["Error"] = "Danışan gelişim raporları yüklenirken bir hata oluştu.";
            return RedirectToAction(nameof(Index));
        }
    }

    /// <summary>
    /// 🤖 Otomatik rapor oluşturma
    /// </summary>
    public async Task<IActionResult> OtomatikOlustur(int danisanId, DateTime? baslangic = null, DateTime? bitis = null)
    {
        try
        {
            var startDate = baslangic ?? DateTime.Today.AddMonths(-1);
            var endDate = bitis ?? DateTime.Today;

            var kullaniciId = GetCurrentUserId();
            var rapor = await _gelisimRaporuService.GenerateRaporAsync(danisanId, startDate, endDate, kullaniciId);

            TempData["Success"] = "Otomatik gelişim raporu oluşturuldu. Detayları düzenleyebilirsiniz.";
            return RedirectToAction(nameof(Detay), new { id = rapor.Id });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Otomatik gelişim raporu oluşturulurken hata oluştu: {DanisanId}", danisanId);
            TempData["Error"] = "Otomatik rapor oluşturulurken bir hata oluştu.";
            return RedirectToAction(nameof(Index));
        }
    }

    /// <summary>
    /// 📋 Dropdown listelerini doldur
    /// </summary>
    private async Task PopulateDropdownsAsync(DanisanGelisimRaporuViewModel model)
    {
        try
        {
            model.Danisanlar = await _context.Danisanlar
                .Where(d => d.AktifMi)
                .Select(d => new SelectListItem
                {
                    Value = d.Id.ToString(),
                    Text = d.AdSoyad
                })
                .OrderBy(x => x.Text)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Dropdown listeleri doldurulurken hata oluştu");
        }
    }

    /// <summary>
    /// 📊 Danışan devamsızlık bilgilerini getir (AJAX)
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetDevamsizlikBilgisi(int danisanId)
    {
        try
        {
            // Son 3 ayın verilerini al
            var baslangic = DateTime.Today.AddMonths(-3);
            var bitis = DateTime.Today;

            // Randevu istatistiklerini hesapla
            var randevular = await _context.Randevular
                .Where(r => r.DanisanId == danisanId && r.Baslangic >= baslangic && r.Baslangic <= bitis)
                .ToListAsync();

            var toplamSeans = randevular.Count;
            var tamamlananSeans = randevular.Count(r => r.RandevuDurumu == Models.Enums.RandevuDurumu.Geldi);
            var devamsizlik = toplamSeans - tamamlananSeans;

            // Devamsızlık detaylarını al
            var devamsizliklar = await _context.DanisanDevamsizliklar
                .Where(dd => dd.DanisanId == danisanId && dd.Tarih >= baslangic && dd.Tarih <= bitis)
                .ToListAsync();

            var mazeretliDevamsizlik = devamsizliklar.Count(dd => dd.MazeretliMi);
            var mazeretsizDevamsizlik = devamsizliklar.Count(dd => !dd.MazeretliMi);

            // Devam oranını hesapla
            var devamOrani = toplamSeans > 0 ? (decimal)tamamlananSeans / toplamSeans * 100 : 0;

            return Json(new
            {
                success = true,
                toplamSeans = toplamSeans,
                katildigiSeans = tamamlananSeans,
                devamsizlik = devamsizlik,
                mazeretliDevamsizlik = mazeretliDevamsizlik,
                mazeretsizDevamsizlik = mazeretsizDevamsizlik,
                devamOrani = Math.Round(devamOrani, 1)
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Devamsızlık bilgileri alınırken hata oluştu: {DanisanId}", danisanId);
            return Json(new { success = false, message = "Devamsızlık bilgileri alınırken bir hata oluştu." });
        }
    }

    /// <summary>
    /// 👤 Mevcut kullanıcı ID'sini al
    /// </summary>
    private int? GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return int.TryParse(userIdClaim, out var userId) ? userId : null;
    }
}
