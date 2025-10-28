using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RehabilitasyonRandevuSistemi.Data;
using RehabilitasyonRandevuSistemi.Models;
using RehabilitasyonRandevuSistemi.Models.ViewModels;
using System.Security.Claims;

namespace RehabilitasyonRandevuSistemi.Controllers;

public class AccountController : BaseController
{
    private readonly ApplicationDbContext _context;
    private static readonly Dictionary<string, (int attempts, DateTime lastAttempt)> _loginAttempts = [];

    public AccountController(ApplicationDbContext context, ILogger<AccountController> logger)
        : base(logger)
    {
        _context = context;
    }

    /// <summary>
    /// 🔐 Giriş sayfası (GET)
    /// </summary>
    [HttpGet]
    [AllowAnonymous]
    public IActionResult Giris()
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Home");

        // Clear any existing TempData messages to prevent showing validation errors from other pages
        TempData.Clear();

        return View();
    }

    /// <summary>
    /// 🔑 Giriş işlemi (POST)
    /// </summary>
    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Giris(LoginViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        // Rate limiting kontrolü
        var clientIp = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        if (IsRateLimited(clientIp))
        {
            TempData["HataMesaji"] = "Çok fazla giriş denemesi. Lütfen 15 dakika bekleyin.";
            return View(model);
        }

        var kullanici = await _context.Kullanicilar
            .Include(k => k.Rol)
            .FirstOrDefaultAsync(k => k.KullaniciAdi == model.KullaniciAdi);

        if (kullanici == null || !kullanici.AktifMi)
        {
            RecordFailedAttempt(clientIp);
            TempData["HataMesaji"] = "Kullanıcı bulunamadı veya pasif durumda.";
            return View(model);
        }

        // ⛔ Hesap kilitli mi kontrolü
        if (kullanici.KilitliMi)
        {
            TempData["HataMesaji"] = "Bu hesap kilitlenmiştir. Lütfen yönetici ile iletişime geçiniz.";
            return View(model);
        }

        // 🔐 Şifre doğrulama
        bool sifreDogruMu = false;
        
        try
        {
            sifreDogruMu = BCrypt.Net.BCrypt.Verify(model.Sifre, kullanici.ParolaHash);
        }
        catch (Exception)
        {
            // Eski plain text şifre kontrolü (geçici çözüm)
            if (kullanici.ParolaHash == model.Sifre)
            {
                sifreDogruMu = true;
                // Plain text şifreyi hash'e çevir
                kullanici.ParolaHash = BCrypt.Net.BCrypt.HashPassword(model.Sifre);
                await _context.SaveChangesAsync();
            }
        }
        
        if (!sifreDogruMu)
        {
            RecordFailedAttempt(clientIp);
            kullanici.HataliGirisSayisi++;

            if (kullanici.HataliGirisSayisi >= 5)
            {
                kullanici.KilitliMi = true;
                TempData["HataMesaji"] = "Hesabınız çok sayıda hatalı giriş nedeniyle kilitlendi.";
            }
            else
            {
                TempData["HataMesaji"] = $"Şifre hatalı. ({kullanici.HataliGirisSayisi}/5)";
            }

            await _context.SaveChangesAsync();
            return View(model);
        }

        // ✅ Giriş başarılı - giriş bilgilerini sıfırla
        ClearFailedAttempts(clientIp);
        kullanici.HataliGirisSayisi = 0;
        kullanici.KilitliMi = false;
        kullanici.SonGirisTarihi = DateTime.Now;
        await _context.SaveChangesAsync();

        // 🪪 Claims kimlik oluşturma
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, kullanici.Id.ToString()),
            new(ClaimTypes.Name, kullanici.KullaniciAdi),
            new("AdSoyad", kullanici.AdSoyad),
            new(ClaimTypes.Role, kullanici.Rol?.Ad ?? "Kullanici")
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

        TempData["BasariMesaji"] = "Giriş başarılı.";
        return RedirectToAction("Index", "Home");
    }

    /// <summary>
    /// 🚪 Çıkış işlemi
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cikis()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        TempData["BilgiMesaji"] = "Çıkış yapıldı.";
        return RedirectToAction(nameof(Giris));
    }

    /// <summary>
    /// 🔄 Şifre değişim ekranı (GET)
    /// </summary>
    [HttpGet]
    public IActionResult SifreDegistir()
    {
        if (!User.Identity?.IsAuthenticated ?? true)
            return RedirectToAction(nameof(Giris));

        return View();
    }

    /// <summary>
    /// 🔄 Şifre değişim işlemi (POST)
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SifreDegistir(SifreDegistirViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var kullaniciAdi = User.Identity?.Name;
        if (string.IsNullOrEmpty(kullaniciAdi))
        {
            TempData["HataMesaji"] = "Kimlik doğrulama başarısız.";
            return RedirectToAction(nameof(Giris));
        }

        var kullanici = await _context.Kullanicilar.FirstOrDefaultAsync(k => k.KullaniciAdi == kullaniciAdi);
        if (kullanici == null)
        {
            TempData["HataMesaji"] = "Kullanıcı bulunamadı.";
            return RedirectToAction(nameof(Giris));
        }

        if (!BCrypt.Net.BCrypt.Verify(model.EskiSifre, kullanici.ParolaHash))
        {
            TempData["HataMesaji"] = "Eski şifre hatalı.";
            return View(model);
        }

        kullanici.ParolaHash = BCrypt.Net.BCrypt.HashPassword(model.YeniSifre);
        await _context.SaveChangesAsync();

        TempData["BasariMesaji"] = "Şifre başarıyla değiştirildi.";
        return RedirectToAction("Index", "Home");
    }

    /// <summary>
    /// 🚫 Erişim reddedildi sayfası
    /// </summary>
    public IActionResult AccessDenied()
    {
        ViewBag.Mesaj = "Bu sayfaya erişim için gerekli yetkiye sahip değilsiniz.";
        return View();
    }

    #region Rate Limiting Methods

    private static bool IsRateLimited(string clientIp)
    {
        if (_loginAttempts.TryGetValue(clientIp, out var attempts))
        {
            var timeSinceLastAttempt = DateTime.Now - attempts.lastAttempt;
            if (timeSinceLastAttempt.TotalMinutes < 15 && attempts.attempts >= 10)
            {
                return true;
            }
            
            // 15 dakika geçmişse sıfırla
            if (timeSinceLastAttempt.TotalMinutes >= 15)
            {
                _loginAttempts.Remove(clientIp);
            }
        }
        return false;
    }

    private static void RecordFailedAttempt(string clientIp)
    {
        if (_loginAttempts.TryGetValue(clientIp, out var attempts))
        {
            _loginAttempts[clientIp] = (attempts.attempts + 1, DateTime.Now);
        }
        else
        {
            _loginAttempts[clientIp] = (1, DateTime.Now);
        }
    }

    private static void ClearFailedAttempts(string clientIp)
    {
        _loginAttempts.Remove(clientIp);
    }

    #endregion
}
