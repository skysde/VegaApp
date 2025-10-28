using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RehabilitasyonRandevuSistemi.Models.ViewModels;
using RehabilitasyonRandevuSistemi.Services;
using RehabilitasyonRandevuSistemi.Validators;
using FluentValidation;
using RehabilitasyonRandevuSistemi.Data;
using RehabilitasyonRandevuSistemi.Exceptions;

namespace RehabilitasyonRandevuSistemi.Controllers
{
    /// <summary>
    /// 🏢 Personel yönetimi controller
    /// </summary>
    [Authorize]
    public class PersonelController : BaseController
    {
        private readonly IPersonelService _personelService;
        private readonly ILogger<PersonelController> _logger;
        private readonly PersonelViewModelValidator _validator;
        private readonly AyrilmaGecmisiService _ayrilmaGecmisiService;
        private readonly ApplicationDbContext _context;

        public PersonelController(IPersonelService personelService, ILogger<PersonelController> logger, ApplicationDbContext context, ILoggerFactory loggerFactory)
            : base(logger)
        {
            _personelService = personelService;
            _logger = logger;
            _context = context;
            _validator = new PersonelViewModelValidator();
            _ayrilmaGecmisiService = new AyrilmaGecmisiService(_context, loggerFactory.CreateLogger<AyrilmaGecmisiService>());
        }

        #region 📋 Ana Sayfalar

        /// <summary>
        /// Personel listesi sayfası
        /// </summary>
        public async Task<IActionResult> Index(string searchTerm = "", string kategori = "")
        {
            try
            {
                ViewData["SearchTerm"] = searchTerm;
                ViewData["Kategori"] = kategori;

                IEnumerable<PersonelViewModel> personeller;

                if (!string.IsNullOrEmpty(searchTerm))
                {
                    personeller = await _personelService.SearchAsync(searchTerm);
                }
                else if (!string.IsNullOrEmpty(kategori))
                {
                    personeller = await _personelService.GetByKategoriAsync(kategori);
                }
                else
                {
                    personeller = await _personelService.GetAktifPersonelAsync();
                }

                // İstatistikler
                var istatistikler = await _personelService.GetIstatistiklerAsync();
                ViewData["Istatistikler"] = istatistikler;

                return View(personeller);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Personel listesi yüklenirken hata oluştu");
                TempData["ErrorMessage"] = "Personel listesi yüklenirken bir hata oluştu.";
                return View(new List<PersonelViewModel>());
            }
        }

        /// <summary>
        /// Personel detay sayfası
        /// </summary>
        public async Task<IActionResult> Detay(int id)
        {
            try
            {
                var personel = await _personelService.GetByIdAsync(id);
                if (personel == null)
                {
                    TempData["ErrorMessage"] = "Personel bulunamadı.";
                    return RedirectToAction(nameof(Index));
                }

                // Maaş geçmişi
                var maasGecmisi = await _personelService.GetMaasGecmisiAsync(id);
                ViewData["MaasGecmisi"] = maasGecmisi;

                // İzin geçmişi
                var izinGecmisi = await _personelService.GetIzinGecmisiAsync(id);
                ViewData["IzinGecmisi"] = izinGecmisi;

                // Devamsızlık geçmişi
                var devamsizlikGecmisi = await _personelService.GetDevamsizlikGecmisiAsync(id);
                ViewData["DevamsizlikGecmisi"] = devamsizlikGecmisi;

                return View(personel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Personel detayı yüklenirken hata oluştu. ID: {Id}", id);
                TempData["ErrorMessage"] = "Personel detayı yüklenirken bir hata oluştu.";
                return RedirectToAction(nameof(Index));
            }
        }

        #endregion

        #region ➕ Ekleme İşlemleri

        /// <summary>
        /// Yeni personel ekleme sayfası
        /// </summary>
        public IActionResult Ekle()
        {
            var model = new PersonelViewModel();
            return View(model);
        }

        /// <summary>
        /// Yeni personel ekleme işlemi
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Ekle(PersonelViewModel model, IFormFile? Fotograf)
        {
            try
            {
                // Validation
                var validationResult = await _validator.ValidateAsync(model);
                if (!validationResult.IsValid)
                {
                    foreach (var error in validationResult.Errors)
                    {
                        ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
                    }
                    return View(model);
                }

                // Fotoğraf yükleme işlemi
                if (Fotograf != null && Fotograf.Length > 0)
                {
                    var fileName = $"{Guid.NewGuid()}_{DateTime.Now:yyyyMMddHHmmss}{Path.GetExtension(Fotograf.FileName)}";
                    var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "personeller");
                    if (!Directory.Exists(uploadPath))
                    {
                        Directory.CreateDirectory(uploadPath);
                    }
                    
                    var filePath = Path.Combine(uploadPath, fileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await Fotograf.CopyToAsync(stream);
                    }
                    
                    model.Fotograf = $"/uploads/personeller/{fileName}";
                }

                var result = await _personelService.AddAsync(model, GetCurrentUserId() ?? 1);
                if (result)
                {
                    TempData["SuccessMessage"] = "Personel başarıyla eklendi.";
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    TempData["ErrorMessage"] = "Personel eklenirken bir hata oluştu.";
                    return View(model);
                }
            }
            catch (BusinessRuleException ex)
            {
                _logger.LogWarning(ex, "Personel ekleme iş kuralı hatası: {ErrorCode}", ex.ErrorCode);
                TempData["ErrorMessage"] = ex.UserMessage;
                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Personel eklenirken beklenmeyen hata oluştu");
                TempData["ErrorMessage"] = "Personel eklenirken bir hata oluştu. Lütfen tekrar deneyiniz.";
                return View(model);
            }
        }

        #endregion

        #region ✏️ Düzenleme İşlemleri

        /// <summary>
        /// Personel düzenleme sayfası
        /// </summary>
        public async Task<IActionResult> Duzenle(int id)
        {
            try
            {
                var personel = await _personelService.GetByIdAsync(id);
                if (personel == null)
                {
                    TempData["ErrorMessage"] = "Personel bulunamadı.";
                    return RedirectToAction(nameof(Index));
                }

                return View(personel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Personel düzenleme sayfası yüklenirken hata oluştu. ID: {Id}", id);
                TempData["ErrorMessage"] = "Personel düzenleme sayfası yüklenirken bir hata oluştu.";
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Personel düzenleme işlemi
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Duzenle(PersonelViewModel model)
        {
            try
            {
                // Validation
                var validationResult = await _validator.ValidateAsync(model);
                if (!validationResult.IsValid)
                {
                    foreach (var error in validationResult.Errors)
                    {
                        ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
                    }
                    return View(model);
                }

                var result = await _personelService.UpdateAsync(model.Id, model, GetCurrentUserId() ?? 1);
                if (result)
                {
                    TempData["SuccessMessage"] = "Personel başarıyla güncellendi.";
                    return RedirectToAction(nameof(Detay), new { id = model.Id });
                }
                else
                {
                    TempData["ErrorMessage"] = "Personel güncellenirken bir hata oluştu.";
                    return View(model);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Personel güncellenirken hata oluştu. ID: {Id}", model.Id);
                TempData["ErrorMessage"] = "Personel güncellenirken bir hata oluştu.";
                return View(model);
            }
        }

        #endregion

        #region 🗑️ Silme İşlemleri

        /// <summary>
        /// Personel silme işlemi
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Sil(int id)
        {
            try
            {
                var result = await _personelService.DeleteAsync(id, GetCurrentUserId() ?? 0);
                if (result.IsSuccess)
                {
                    TempData["SuccessMessage"] = "Personel başarıyla silindi.";
                }
                else
                {
                    TempData["ErrorMessage"] = result.ErrorMessage ?? "Personel silinirken bir hata oluştu.";
                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Personel silinirken hata oluştu. ID: {Id}", id);
                TempData["ErrorMessage"] = "Personel silinirken bir hata oluştu.";
                return RedirectToAction(nameof(Index));
            }
        }

        #endregion

        #region 🚪 Kurumdan Ayrılma İşlemleri

        /// <summary>
        /// Kurumdan ayrılan personel listesi
        /// </summary>
        public async Task<IActionResult> KurumdanAyrilanlar()
        {
            try
            {
                var personeller = await _personelService.GetKurumdanAyrilanlarAsync();
                return View(personeller);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Kurumdan ayrılan personel listesi yüklenirken hata oluştu");
                TempData["ErrorMessage"] = "Kurumdan ayrılan personel listesi yüklenirken bir hata oluştu.";
                return View(new List<PersonelViewModel>());
            }
        }

        /// <summary>
        /// Personel kurumdan ayrılma işlemi
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> KurumdanAyrildi(int id, string ayrilmaNedeni, DateTime? ayrilmaTarihi)
        {
            if (string.IsNullOrWhiteSpace(ayrilmaNedeni))
            {
                TempData["ErrorMessage"] = "Ayrılma nedeni belirtilmelidir.";
                return RedirectToAction(nameof(Detay), new { id });
            }

            // Ayrılma tarihi bugünden ileri olamaz
            if (ayrilmaTarihi.HasValue && ayrilmaTarihi.Value.Date > DateTime.Today)
            {
                TempData["ErrorMessage"] = "Ayrılma tarihi bugünden ileri olamaz.";
                return RedirectToAction(nameof(Detay), new { id });
            }

            try
            {
                var userId = GetCurrentUserId() ?? 0;
                var result = await _personelService.KurumdanAyrildiAsync(id, ayrilmaNedeni, ayrilmaTarihi, userId, ayrilmaNedeni);
                
                if (result)
                {
                    TempData["SuccessMessage"] = "✅ Personel kurumdan ayrıldı. Artık 'Kurumdan Ayrılanlar' sayfasında görünecek.";
                    return RedirectToAction("Index", "KurumdanAyrilanlar");
                }
                else
                {
                    TempData["ErrorMessage"] = "Personel kurumdan ayrılamadı. Lütfen kontrolleri kontrol edin.";
                    return RedirectToAction(nameof(Detay), new { id });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Personel kurumdan ayrılırken hata oluştu. ID: {Id}", id);
                TempData["ErrorMessage"] = "Personel kurumdan ayrılırken bir hata oluştu.";
                return RedirectToAction(nameof(Detay), new { id });
            }
        }


        #endregion

        #region 📸 Fotoğraf İşlemleri

        /// <summary>
        /// Personel fotoğraf yükleme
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

                if (foto.Length > 5 * 1024 * 1024) // 5MB limit
                {
                    return Json(new { success = false, message = "Fotoğraf boyutu 5MB'dan büyük olamaz." });
                }

                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
                var fileExtension = Path.GetExtension(foto.FileName).ToLowerInvariant();
                if (!allowedExtensions.Contains(fileExtension))
                {
                    return Json(new { success = false, message = "Sadece JPG, JPEG, PNG ve GIF dosyaları kabul edilir." });
                }

                var fileName = $"{id}_{DateTime.Now:yyyyMMddHHmmss}{fileExtension}";
                var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "personeller");
                if (!Directory.Exists(uploadPath))
                {
                    Directory.CreateDirectory(uploadPath);
                }

                var filePath = Path.Combine(uploadPath, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await foto.CopyToAsync(stream);
                }

                var photoPath = $"/uploads/personeller/{fileName}";
                var result = await _personelService.FotoYukleAsync(id, photoPath);

                if (result)
                {
                    return Json(new { success = true, message = "Fotoğraf başarıyla yüklendi.", photoPath = photoPath });
                }
                else
                {
                    return Json(new { success = false, message = "Personel bulunamadı." });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Fotoğraf yüklenirken hata oluştu");
                return Json(new { success = false, message = "Fotoğraf yüklenirken bir hata oluştu." });
            }
        }

        #endregion

        #region 📊 API Endpoints

        /// <summary>
        /// Personel istatistikleri API
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetIstatistikler()
        {
            try
            {
                var istatistikler = await _personelService.GetIstatistiklerAsync();
                return Json(istatistikler);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "İstatistikler alınırken hata oluştu");
                return Json(new { error = "İstatistikler alınırken bir hata oluştu." });
            }
        }

        /// <summary>
        /// Bekleyen izinler API
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetBekleyenIzinler()
        {
            try
            {
                var izinler = await _personelService.GetBekleyenIzinlerAsync();
                return Json(izinler);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Bekleyen izinler alınırken hata oluştu");
                return Json(new { error = "Bekleyen izinler alınırken bir hata oluştu." });
            }
        }

    /// <summary>
    /// 🚪 Personel ayrılma geçmişi
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> AyrilmaGecmisi(int personelId)
    {
        try
        {
            var ayrilmaGecmisi = await _ayrilmaGecmisiService.GetEntityAyrilmaGecmisiAsync(personelId, "Personel");
            var personel = await _personelService.GetByIdAsync(personelId);

            ViewBag.Personel = personel;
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
    /// 🔄 Personeli tekrar aktif et
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Yetkili")]
    public async Task<IActionResult> TekrarAktifEt(int entityId, string? tekrarAktifEtmeNedeni)
    {
        try
        {
            // İş kuralları kontrolü
            var personel = await _personelService.GetByIdAsync(entityId);
            if (personel == null)
            {
                TempData["Error"] = "Personel bulunamadı.";
                return RedirectToAction("Index");
            }

            if (!personel.KurumdanAyrildiMi)
            {
                TempData["Error"] = "Bu personel zaten aktif durumda.";
                return RedirectToAction("Index");
            }

            // Tekrar aktif et
            var basarili = await _personelService.TekrarAktifEtAsync(entityId, GetCurrentUserId() ?? 1, tekrarAktifEtmeNedeni);

            if (basarili)
            {
                TempData["Success"] = "Personel başarıyla tekrar aktif edildi.";
                return RedirectToAction("Index");
            }
            else
            {
                TempData["Error"] = "Personel tekrar aktif edilirken bir hata oluştu.";
                return RedirectToAction("Index");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Personel tekrar aktif edilirken hata");
            TempData["Error"] = "Personel tekrar aktif edilirken bir hata oluştu.";
            return RedirectToAction("Index");
        }
    }

        #endregion
    }
}
