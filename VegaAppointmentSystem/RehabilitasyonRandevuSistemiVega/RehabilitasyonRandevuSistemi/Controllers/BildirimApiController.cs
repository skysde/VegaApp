using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RehabilitasyonRandevuSistemi.Services;
using RehabilitasyonRandevuSistemi.Models;
using RehabilitasyonRandevuSistemi.Models.Enums;
using RehabilitasyonRandevuSistemi.Data;

namespace RehabilitasyonRandevuSistemi.Controllers;

/// <summary>
/// 🔔 Bildirim API Controller - REST API endpoints for AJAX calls
/// </summary>
[Authorize]
[ApiController]
[Route("api/bildirim")]
public class BildirimApiController : BaseApiController
{
    private readonly IBildirimService _bildirimService;

    public BildirimApiController(
        IBildirimService bildirimService,
        ILogger<BildirimApiController> logger,
        ApplicationDbContext context,
        ICacheService cacheService) : base(context, cacheService, logger)
    {
        _bildirimService = bildirimService;
    }

    /// <summary>
    /// Kullanıcının bildirimlerini getir
    /// GET /api/bildirim
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetBildirimler([FromQuery] int skip = 0, [FromQuery] int take = 20)
    {
        try
        {
            var kullaniciId = GetCurrentUserId();
            if (!kullaniciId.HasValue)
            {
                return Unauthorized(new { message = "Kullanıcı bulunamadı" });
            }

            var bildirimler = await _bildirimService.GetKullaniciBildirimleriAsync(kullaniciId.Value, skip, take);
            return Ok(new { success = true, data = bildirimler });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Bildirimler getirilirken hata oluştu");
            return StatusCode(500, new { message = "Sunucu hatası" });
        }
    }

    /// <summary>
    /// Okunmamış bildirimleri getir
    /// GET /api/bildirim/okunmamislar
    /// </summary>
    [HttpGet("okunmamislar")]
    public async Task<IActionResult> GetOkunmamislar()
    {
        try
        {
            var kullaniciId = GetCurrentUserId();
            if (!kullaniciId.HasValue)
            {
                return Unauthorized(new { message = "Kullanıcı bulunamadı" });
            }

            var bildirimler = await _bildirimService.GetOkunmamislarAsync(kullaniciId.Value);
            return Ok(new { success = true, data = bildirimler });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Okunmamış bildirimler getirilirken hata oluştu");
            return StatusCode(500, new { message = "Sunucu hatası" });
        }
    }

    /// <summary>
    /// Okunmamış bildirim sayısını getir
    /// GET /api/bildirim/okunmamis-sayi
    /// </summary>
    [HttpGet("okunmamis-sayi")]
    public async Task<IActionResult> GetOkunmamisSayi()
    {
        try
        {
            var kullaniciId = GetCurrentUserId();
            if (!kullaniciId.HasValue)
            {
                return Unauthorized(new { message = "Kullanıcı bulunamadı" });
            }

            var sayi = await _bildirimService.GetOkunmamisSayiAsync(kullaniciId.Value);
            return Ok(new { success = true, count = sayi });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Okunmamış bildirim sayısı getirilirken hata oluştu");
            return StatusCode(500, new { message = "Sunucu hatası" });
        }
    }

    /// <summary>
    /// Bildirimi okundu olarak işaretle
    /// POST /api/bildirim/{id}/okundu
    /// </summary>
    [HttpPost("{id}/okundu")]
    public async Task<IActionResult> OkunduIsaretle(int id)
    {
        try
        {
            var kullaniciId = GetCurrentUserId();
            if (!kullaniciId.HasValue)
            {
                return Unauthorized(new { message = "Kullanıcı bulunamadı" });
            }

            await _bildirimService.OkunduOlarakIsaretleAsync(id, kullaniciId.Value);
            return Ok(new { success = true });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Bildirim okundu işaretlenirken hata oluştu. BildirimId: {BildirimId}", id);
            return StatusCode(500, new { message = "İşlem başarısız" });
        }
    }

    /// <summary>
    /// Tüm bildirimleri okundu olarak işaretle
    /// POST /api/bildirim/tumunu-okundu
    /// </summary>
    [HttpPost("tumunu-okundu")]
    public async Task<IActionResult> TumunuOkunduIsaretle()
    {
        try
        {
            var kullaniciId = GetCurrentUserId();
            if (!kullaniciId.HasValue)
            {
                return Unauthorized(new { message = "Kullanıcı bulunamadı" });
            }

            await _bildirimService.TumunuOkunduIsaretleAsync(kullaniciId.Value);
            return Ok(new { success = true });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Tüm bildirimler okundu işaretlenirken hata oluştu");
            return StatusCode(500, new { message = "İşlem başarısız" });
        }
    }

    /// <summary>
    /// Bildirimi sil
    /// DELETE /api/bildirim/{id}
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> Sil(int id)
    {
        try
        {
            var kullaniciId = GetCurrentUserId();
            if (!kullaniciId.HasValue)
            {
                return Unauthorized(new { message = "Kullanıcı bulunamadı" });
            }

            await _bildirimService.SilAsync(id, kullaniciId.Value);
            return Ok(new { success = true });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Bildirim silinirken hata oluştu. BildirimId: {BildirimId}", id);
            return StatusCode(500, new { message = "İşlem başarısız" });
        }
    }

    /// <summary>
    /// Bildirim ayarlarını getir
    /// GET /api/bildirim/ayarlar
    /// </summary>
    [HttpGet("ayarlar")]
    public async Task<IActionResult> GetAyarlar()
    {
        try
        {
            var kullaniciId = GetCurrentUserId();
            if (!kullaniciId.HasValue)
            {
                return Unauthorized(new { message = "Kullanıcı bulunamadı" });
            }

            var ayarlar = await _bildirimService.GetBildirimAyarlariAsync(kullaniciId.Value);
            return Ok(new { success = true, data = ayarlar });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Bildirim ayarları getirilirken hata oluştu");
            return StatusCode(500, new { message = "Sunucu hatası" });
        }
    }

    /// <summary>
    /// Bildirim ayarını güncelle
    /// PUT /api/bildirim/ayarlar/{ayarTipi}
    /// </summary>
    [HttpPut("ayarlar/{ayarTipi}")]
    public async Task<IActionResult> AyarGuncelle(string ayarTipi, [FromBody] bool aktif)
    {
        try
        {
            var kullaniciId = GetCurrentUserId();
            if (!kullaniciId.HasValue)
            {
                return Unauthorized(new { message = "Kullanıcı bulunamadı" });
            }

            await _bildirimService.BildirimAyariniGuncelleAsync(kullaniciId.Value, ayarTipi, aktif);
            return Ok(new { success = true });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Bildirim ayarı güncellenirken hata oluştu. AyarTipi: {AyarTipi}", ayarTipi);
            return StatusCode(500, new { message = "İşlem başarısız" });
        }
    }

    /// <summary>
    /// Bildirim istatistiklerini getir
    /// GET /api/bildirim/istatistikler
    /// </summary>
    [HttpGet("istatistikler")]
    public async Task<IActionResult> GetIstatistikler()
    {
        try
        {
            var kullaniciId = GetCurrentUserId();
            if (!kullaniciId.HasValue)
            {
                return Unauthorized(new { message = "Kullanıcı bulunamadı" });
            }

            var istatistikler = await _bildirimService.GetIstatistiklerAsync(kullaniciId.Value);
            return Ok(new { success = true, data = istatistikler });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Bildirim istatistikleri getirilirken hata oluştu");
            return StatusCode(500, new { message = "Sunucu hatası" });
        }
    }

    /// <summary>
    /// Son bildirimleri getir
    /// GET /api/bildirim/son-bildirimler
    /// </summary>
    [HttpGet("son-bildirimler")]
    public async Task<IActionResult> GetSonBildirimler([FromQuery] int adet = 10)
    {
        try
        {
            var kullaniciId = GetCurrentUserId();
            if (!kullaniciId.HasValue)
            {
                return Unauthorized(new { message = "Kullanıcı bulunamadı" });
            }

            var bildirimler = await _bildirimService.GetSonBildirimlerAsync(kullaniciId.Value, adet);
            return Ok(new { success = true, data = bildirimler });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Son bildirimler getirilirken hata oluştu");
            return StatusCode(500, new { message = "Sunucu hatası" });
        }
    }

    /// <summary>
    /// Bildirimleri temizle
    /// DELETE /api/bildirim/temizle
    /// </summary>
    [HttpDelete("temizle")]
    public async Task<IActionResult> Temizle()
    {
        try
        {
            var kullaniciId = GetCurrentUserId();
            if (!kullaniciId.HasValue)
            {
                return Unauthorized(new { message = "Kullanıcı bulunamadı" });
            }

            await _bildirimService.KullaniciBildirimleriniTemizleAsync(kullaniciId.Value);
            return Ok(new { success = true });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Bildirimler temizlenirken hata oluştu");
            return StatusCode(500, new { message = "İşlem başarısız" });
        }
    }

    /// <summary>
    /// Test bildirimi gönder (sadece geliştirme için)
    /// POST /api/bildirim/test
    /// </summary>
    [HttpPost("test")]
    public async Task<IActionResult> TestBildirimi([FromBody] TestBildirimDto dto)
    {
        try
        {
            var kullaniciId = GetCurrentUserId();
            if (!kullaniciId.HasValue)
            {
                return Unauthorized(new { message = "Kullanıcı bulunamadı" });
            }

            var bildirimDto = new BildirimOlusturDto
            {
                AliciKullaniciId = kullaniciId.Value,
                Baslik = dto.Baslik,
                Mesaj = dto.Mesaj,
                Tip = dto.Tip,
                Oncelik = dto.Oncelik,
                ActionUrl = dto.ActionUrl,
                IconClass = dto.IconClass,
                RenkKodu = dto.RenkKodu
            };

            var bildirim = await _bildirimService.OlusturAsync(bildirimDto);
            return Ok(new { success = true, data = bildirim });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Test bildirimi gönderilirken hata oluştu");
            return StatusCode(500, new { message = "İşlem başarısız" });
        }
    }
}

/// <summary>
/// 🧪 Test Bildirim DTO
/// </summary>
public class TestBildirimDto
{
    public string Baslik { get; set; } = string.Empty;
    public string Mesaj { get; set; } = string.Empty;
    public BildirimTipi Tip { get; set; } = BildirimTipi.Sistem;
    public BildirimOnceligi Oncelik { get; set; } = BildirimOnceligi.Normal;
    public string? ActionUrl { get; set; }
    public string? IconClass { get; set; }
    public string? RenkKodu { get; set; }
}
