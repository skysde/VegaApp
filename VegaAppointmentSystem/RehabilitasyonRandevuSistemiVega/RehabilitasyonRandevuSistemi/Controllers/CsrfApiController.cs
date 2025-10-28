using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography;
using System.Text;

namespace RehabilitasyonRandevuSistemi.Controllers;

/// <summary>
/// 🛡️ CSRF Token API Controller - Güvenlik için CSRF token yönetimi
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class CsrfApiController : ControllerBase
{
    private readonly IAntiforgery _antiforgery;
    private readonly ILogger<CsrfApiController> _logger;

    public CsrfApiController(IAntiforgery antiforgery, ILogger<CsrfApiController> logger)
    {
        _antiforgery = antiforgery;
        _logger = logger;
    }

    /// <summary>
    /// 🔄 CSRF token'ını yeniler
    /// </summary>
    [HttpPost("refresh")]
    public IActionResult RefreshToken()
    {
        try
        {
            var tokens = _antiforgery.GetAndStoreTokens(HttpContext);
            
            _logger.LogInformation("CSRF token yenilendi. IP: {IP}", HttpContext.Connection.RemoteIpAddress);
            
            return Ok(new
            {
                success = true,
                token = tokens.RequestToken,
                headerName = tokens.HeaderName,
                cookieName = "CSRF-TOKEN",
                message = "CSRF token başarıyla yenilendi"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "CSRF token yenilenirken hata oluştu");
            return BadRequest(new
            {
                success = false,
                message = "CSRF token yenilenemedi"
            });
        }
    }

    /// <summary>
    /// ✅ CSRF token'ını doğrular
    /// </summary>
    [HttpPost("validate")]
    public IActionResult ValidateToken()
    {
        try
        {
            var isValid = _antiforgery.IsRequestValidAsync(HttpContext).Result;
            
            if (isValid)
            {
                _logger.LogInformation("CSRF token doğrulandı. IP: {IP}", HttpContext.Connection.RemoteIpAddress);
                return Ok(new
                {
                    success = true,
                    valid = true,
                    message = "CSRF token geçerli"
                });
            }
            else
            {
                _logger.LogWarning("Geçersiz CSRF token. IP: {IP}", HttpContext.Connection.RemoteIpAddress);
                return BadRequest(new
                {
                    success = false,
                    valid = false,
                    message = "CSRF token geçersiz"
                });
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "CSRF token doğrulanırken hata oluştu");
            return BadRequest(new
            {
                success = false,
                message = "CSRF token doğrulanamadı"
            });
        }
    }

    /// <summary>
    /// 📋 Mevcut CSRF token'ını getirir
    /// </summary>
    [HttpGet("current")]
    public IActionResult GetCurrentToken()
    {
        try
        {
            var tokens = _antiforgery.GetTokens(HttpContext);
            
            if (tokens.RequestToken != null)
            {
                return Ok(new
                {
                    success = true,
                    token = tokens.RequestToken,
                    headerName = tokens.HeaderName,
                    cookieName = "CSRF-TOKEN",
                    message = "CSRF token başarıyla alındı"
                });
            }
            else
            {
                return BadRequest(new
                {
                    success = false,
                    message = "CSRF token bulunamadı"
                });
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "CSRF token alınırken hata oluştu");
            return BadRequest(new
            {
                success = false,
                message = "CSRF token alınamadı"
            });
        }
    }

    /// <summary>
    /// 🔐 Güvenli CSRF token oluşturur (özel durumlar için)
    /// </summary>
    [HttpPost("generate")]
    public IActionResult GenerateSecureTokenEndpoint()
    {
        try
        {
            // Güvenli token oluştur
            var secureToken = GenerateSecureToken();
            
            _logger.LogInformation("Güvenli CSRF token oluşturuldu. IP: {IP}", HttpContext.Connection.RemoteIpAddress);
            
            return Ok(new
            {
                success = true,
                token = secureToken,
                message = "Güvenli CSRF token oluşturuldu"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Güvenli CSRF token oluşturulurken hata oluştu");
            return BadRequest(new
            {
                success = false,
                message = "Güvenli CSRF token oluşturulamadı"
            });
        }
    }

    /// <summary>
    /// 🔒 Güvenli token oluşturur
    /// </summary>
    private string GenerateSecureToken()
    {
        using var rng = RandomNumberGenerator.Create();
        var bytes = new byte[32];
        rng.GetBytes(bytes);
        return Convert.ToBase64String(bytes);
    }

    /// <summary>
    /// 📊 CSRF token istatistiklerini getirir
    /// </summary>
    [HttpGet("stats")]
    public IActionResult GetTokenStats()
    {
        try
        {
            var userAgent = HttpContext.Request.Headers["User-Agent"].ToString();
            var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
            var timestamp = DateTime.UtcNow;

            _logger.LogInformation("CSRF token istatistikleri alındı. IP: {IP}, UserAgent: {UserAgent}", 
                ipAddress, userAgent);

            return Ok(new
            {
                success = true,
                stats = new
                {
                    ipAddress,
                    userAgent,
                    timestamp,
                    sessionId = HttpContext.Session.Id,
                    isHttps = HttpContext.Request.IsHttps,
                    requestMethod = HttpContext.Request.Method,
                    requestPath = HttpContext.Request.Path
                },
                message = "CSRF token istatistikleri başarıyla alındı"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "CSRF token istatistikleri alınırken hata oluştu");
            return BadRequest(new
            {
                success = false,
                message = "CSRF token istatistikleri alınamadı"
            });
        }
    }
}
