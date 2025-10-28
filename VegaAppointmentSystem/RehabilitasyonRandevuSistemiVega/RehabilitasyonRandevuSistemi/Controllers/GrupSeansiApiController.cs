using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RehabilitasyonRandevuSistemi.Data;
using RehabilitasyonRandevuSistemi.Models.ViewModels;
using RehabilitasyonRandevuSistemi.Services;

namespace RehabilitasyonRandevuSistemi.Controllers;

/// <summary>
/// 👥 Grup Seansı API Controller - Professional Implementation
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize] // Tüm endpoint'ler için authentication gerekli
public class GrupSeansiApiController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly IGrupSeansiService _grupSeansiService;
    private readonly ILogger<GrupSeansiApiController> _logger;

    public GrupSeansiApiController(
        ApplicationDbContext context,
        IGrupSeansiService grupSeansiService,
        ILogger<GrupSeansiApiController> logger)
    {
        _context = context;
        _grupSeansiService = grupSeansiService;
        _logger = logger;
    }

    #region 🏗️ Grup Seansı CRUD İşlemleri

    /// <summary>
    /// ➕ Yeni grup seansı oluşturur
    /// </summary>
    [HttpPost("create")]
    [Authorize(Roles = "Admin,Yetkili,Terapist")]
    public async Task<IActionResult> CreateGrupSeansi([FromBody] GrupSeansiViewModel model)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new { success = false, message = "Model validasyonu başarısız.", errors = ModelState });
            }

            var currentUserId = GetCurrentUserId();
            var (basarili, mesaj, randevuId) = await _grupSeansiService.CreateGrupSeansiAsync(model, currentUserId);

            if (basarili)
            {
                _logger.LogInformation("Grup seansı oluşturuldu. ID: {RandevuId}, Oluşturan: {KullaniciId}", randevuId, currentUserId);
                return Ok(new { success = true, message = mesaj, randevuId });
            }

            return BadRequest(new { success = false, message = mesaj });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Grup seansı oluşturulurken hata oluştu");
            return StatusCode(500, new { success = false, message = "Grup seansı oluşturulurken bir hata oluştu." });
        }
    }


    /// <summary>
    /// ✏️ Grup seansı günceller
    /// </summary>
    [HttpPut("{id}")]
    [Authorize(Roles = "Admin,Yetkili,Terapist")]
    public async Task<IActionResult> UpdateGrupSeansi(int id, [FromBody] GrupSeansiViewModel model)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new { success = false, message = "Model validasyonu başarısız.", errors = ModelState });
            }

            var currentUserId = GetCurrentUserId();
            var (basarili, mesaj) = await _grupSeansiService.UpdateGrupSeansiAsync(id, model, currentUserId);

            if (basarili)
            {
                _logger.LogInformation("Grup seansı güncellendi. ID: {RandevuId}, Güncelleyen: {KullaniciId}", id, currentUserId);
                return Ok(new { success = true, message = mesaj });
            }

            return BadRequest(new { success = false, message = mesaj });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Grup seansı güncellenirken hata oluştu");
            return StatusCode(500, new { success = false, message = "Grup seansı güncellenirken bir hata oluştu." });
        }
    }

    /// <summary>
    /// 🗑️ Grup seansı siler
    /// </summary>
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin,Yetkili")]
    public async Task<IActionResult> DeleteGrupSeansi(int id)
    {
        try
        {
            var currentUserId = GetCurrentUserId();
            var (basarili, mesaj) = await _grupSeansiService.DeleteGrupSeansiAsync(id, currentUserId);

            if (basarili)
            {
                _logger.LogInformation("Grup seansı silindi. ID: {RandevuId}, Silen: {KullaniciId}", id, currentUserId);
                return Ok(new { success = true, message = mesaj });
            }

            return BadRequest(new { success = false, message = mesaj });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Grup seansı silinirken hata oluştu");
            return StatusCode(500, new { success = false, message = "Grup seansı silinirken bir hata oluştu." });
        }
    }

    #endregion

    #region 👥 Katılımcı Yönetimi

    /// <summary>
    /// ➕ Grup seansına katılımcı ekler
    /// </summary>
    [HttpPost("{id}/katilimci-ekle")]
    [Authorize(Roles = "Admin,Yetkili,Terapist")]
    public async Task<IActionResult> AddKatilimci(int id, [FromBody] KatilimciEkleRequest request)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new { success = false, message = "Model validasyonu başarısız.", errors = ModelState });
            }

            var currentUserId = GetCurrentUserId();
            var (basarili, mesaj) = await _grupSeansiService.AddKatilimciAsync(id, request.DanisanId, request.Ucret, currentUserId);

            if (basarili)
            {
                _logger.LogInformation("Katılımcı eklendi. Randevu ID: {RandevuId}, Danışan ID: {DanisanId}", id, request.DanisanId);
                return Ok(new { success = true, message = mesaj });
            }

            return BadRequest(new { success = false, message = mesaj });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Katılımcı eklenirken hata oluştu");
            return StatusCode(500, new { success = false, message = "Katılımcı eklenirken bir hata oluştu." });
        }
    }

    /// <summary>
    /// ➖ Grup seansından katılımcı çıkarır
    /// </summary>
    [HttpDelete("{id}/katilimci/{katilimciId}")]
    [Authorize(Roles = "Admin,Yetkili,Terapist")]
    public async Task<IActionResult> RemoveKatilimci(int id, int katilimciId)
    {
        try
        {
            var currentUserId = GetCurrentUserId();
            var (basarili, mesaj) = await _grupSeansiService.RemoveKatilimciAsync(katilimciId, currentUserId);

            if (basarili)
            {
                _logger.LogInformation("Katılımcı çıkarıldı. Randevu ID: {RandevuId}, Katılımcı ID: {KatilimciId}", id, katilimciId);
                return Ok(new { success = true, message = mesaj });
            }

            return BadRequest(new { success = false, message = mesaj });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Katılımcı çıkarılırken hata oluştu");
            return StatusCode(500, new { success = false, message = "Katılımcı çıkarılırken bir hata oluştu." });
        }
    }

    /// <summary>
    /// 💰 Katılımcı ücretini günceller
    /// </summary>
    [HttpPut("{id}/katilimci/{katilimciId}/ucret")]
    [Authorize(Roles = "Admin,Yetkili,Terapist")]
    public async Task<IActionResult> UpdateKatilimciUcret(int id, int katilimciId, [FromBody] UcretGuncelleRequest request)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new { success = false, message = "Model validasyonu başarısız.", errors = ModelState });
            }

            var currentUserId = GetCurrentUserId();
            var (basarili, mesaj) = await _grupSeansiService.UpdateKatilimciUcretAsync(katilimciId, request.YeniUcret, request.OdemeAlindi, currentUserId);

            if (basarili)
            {
                _logger.LogInformation("Katılımcı ücreti güncellendi. Katılımcı ID: {KatilimciId}, Yeni Ücret: {YeniUcret}", katilimciId, request.YeniUcret);
                return Ok(new { success = true, message = mesaj });
            }

            return BadRequest(new { success = false, message = mesaj });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Katılımcı ücreti güncellenirken hata oluştu");
            return StatusCode(500, new { success = false, message = "Katılımcı ücreti güncellenirken bir hata oluştu." });
        }
    }

    /// <summary>
    /// ✅ Katılımcı katılım durumunu günceller
    /// </summary>
    [HttpPut("{id}/katilimci/{katilimciId}/katilim")]
    [Authorize(Roles = "Admin,Yetkili,Terapist")]
    public async Task<IActionResult> UpdateKatilimDurumu(int id, int katilimciId, [FromBody] KatilimDurumuRequest request)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new { success = false, message = "Model validasyonu başarısız.", errors = ModelState });
            }

            var currentUserId = GetCurrentUserId();
            var (basarili, mesaj) = await _grupSeansiService.UpdateKatilimciKatilimDurumuAsync(katilimciId, request.KatildiMi, request.Not, currentUserId);

            if (basarili)
            {
                _logger.LogInformation("Katılımcı katılım durumu güncellendi. Katılımcı ID: {KatilimciId}, Katıldı: {KatildiMi}", katilimciId, request.KatildiMi);
                return Ok(new { success = true, message = mesaj });
            }

            return BadRequest(new { success = false, message = mesaj });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Katılımcı katılım durumu güncellenirken hata oluştu");
            return StatusCode(500, new { success = false, message = "Katılımcı katılım durumu güncellenirken bir hata oluştu." });
        }
    }

    /// <summary>
    /// 📋 Grup seansı katılımcılarını getirir
    /// </summary>
    [HttpGet("{id}/katilimcilar")]
    [Authorize(Roles = "Admin,Yetkili,Terapist")]
    public async Task<IActionResult> GetKatilimcilar(int id)
    {
        try
        {
            var katilimcilar = await _grupSeansiService.GetKatilimcilarAsync(id);
            return Ok(new { success = true, data = katilimcilar });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Katılımcılar alınırken hata oluştu");
            return StatusCode(500, new { success = false, message = "Katılımcılar alınırken bir hata oluştu." });
        }
    }

    #endregion

    #region 📊 İstatistik ve Bilgi Metodları

    /// <summary>
    /// 📊 Grup seansı özet bilgilerini getirir
    /// </summary>
    [HttpGet("{id}/ozet")]
    [Authorize(Roles = "Admin,Yetkili,Terapist")]
    public async Task<IActionResult> GetGrupSeansiOzet(int id)
    {
        try
        {
            var ozet = await _grupSeansiService.GetGrupSeansiOzetAsync(id);
            return Ok(new { success = true, data = ozet });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Grup seansı özeti alınırken hata oluştu");
            return StatusCode(500, new { success = false, message = "Grup seansı özeti alınırken bir hata oluştu." });
        }
    }

    /// <summary>
    /// 🔍 Kapasite kontrolü yapar
    /// </summary>
    [HttpGet("{id}/kapasite-kontrol")]
    [Authorize(Roles = "Admin,Yetkili,Terapist")]
    public async Task<IActionResult> CheckKapasite(int id)
    {
        try
        {
            var (kapasiteMusait, mesaj) = await _grupSeansiService.CheckKapasiteAsync(id);
            return Ok(new { success = true, kapasiteMusait, mesaj });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Kapasite kontrolü yapılırken hata oluştu");
            return StatusCode(500, new { success = false, message = "Kapasite kontrolü yapılırken bir hata oluştu." });
        }
    }

    /// <summary>
    /// ⚠️ Katılımcı eklenebilir mi kontrol eder
    /// </summary>
    [HttpGet("{id}/katilimci-eklenebilir/{danisanId}")]
    [Authorize(Roles = "Admin,Yetkili,Terapist")]
    public async Task<IActionResult> CanAddKatilimci(int id, int danisanId)
    {
        try
        {
            var (eklenebilir, mesaj) = await _grupSeansiService.CanAddKatilimciAsync(id, danisanId);
            return Ok(new { success = true, eklenebilir, mesaj });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Katılımcı eklenebilirlik kontrolü yapılırken hata oluştu");
            return StatusCode(500, new { success = false, message = "Kontrol yapılırken bir hata oluştu." });
        }
    }

    /// <summary>
    /// 💰 Grup ücreti tutarlılık kontrolü (Grup toplamı ≈ Katılımcı ücret toplamı)
    /// </summary>
    [HttpGet("{id}/ucret-kontrol")]
    [Authorize(Roles = "Admin,Yetkili,Terapist")]
    public async Task<IActionResult> ValidateUcretTutarliligi(int id)
    {
        try
        {
            var (tutarli, mesaj, grupUcret, katilimciUcretToplami) = await _grupSeansiService.ValidateMevcutGrupSeansiUcretAsync(id);
            return Ok(new { success = true, tutarli, mesaj, grupUcret, katilimciUcretToplami });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Grup seansı ücret tutarlılığı kontrol edilirken hata oluştu");
            return StatusCode(500, new { success = false, message = "Ücret tutarlılığı kontrolü sırasında bir hata oluştu." });
        }
    }

    #endregion

    #region 🔧 Helper Metodları

    /// <summary>
    /// Mevcut kullanıcı ID'sini getirir
    /// </summary>
    private int GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst("UserId")?.Value;
        if (int.TryParse(userIdClaim, out int userId))
        {
            return userId;
        }
        
        // Fallback: User.Identity.Name'den ID çıkarmaya çalış
        var nameClaim = User.Identity?.Name;
        if (!string.IsNullOrEmpty(nameClaim) && int.TryParse(nameClaim, out int nameUserId))
        {
            return nameUserId;
        }
        
        return 1; // Default admin user ID
    }

    #endregion
}

#region 📝 Request/Response Models

/// <summary>
/// Katılımcı ekleme isteği
/// </summary>
public class KatilimciEkleRequest
{
    public int DanisanId { get; set; }
    public decimal Ucret { get; set; }
}

/// <summary>
/// Ücret güncelleme isteği
/// </summary>
public class UcretGuncelleRequest
{
    public decimal YeniUcret { get; set; }
    public bool OdemeAlindi { get; set; }
}

/// <summary>
/// Katılım durumu güncelleme isteği
/// </summary>
public class KatilimDurumuRequest
{
    public bool KatildiMi { get; set; }
    public string? Not { get; set; }
}

#endregion
