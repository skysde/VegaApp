using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RehabilitasyonRandevuSistemi.Data;
using RehabilitasyonRandevuSistemi.Models.ViewModels;
using RehabilitasyonRandevuSistemi.Services;
using System.Security.Claims;
using RehabilitasyonRandevuSistemi.Extensions;
using RehabilitasyonRandevuSistemi.Models.Enums;

namespace RehabilitasyonRandevuSistemi.Controllers;

/// <summary>
/// 📅 Takvim görünümleri için controller (Günlük, Haftalık, Aylık)
/// </summary>
[Authorize]
public class TakvimGorunumController : BaseController
{
    private readonly IRandevuService _randevuService;
    private readonly ApplicationDbContext _context;

    public TakvimGorunumController(
        IRandevuService randevuService,
        ApplicationDbContext context,
        ILogger<TakvimGorunumController> logger) : base(logger)
    {
        _randevuService = randevuService;
        _context = context;
    }

    /// <summary>
    /// 📅 Haftalık takvim görünümü
    /// </summary>
    public async Task<IActionResult> Haftalik(DateTime? baslangicTarihi = null)
    {
        try
        {
            var tarih = baslangicTarihi ?? DateTime.Today;
            var haftaBaslangici = tarih.AddDays(-(int)tarih.DayOfWeek + 1); // Pazartesi
            var haftaBitisi = haftaBaslangici.AddDays(6); // Pazar

            var userId = GetCurrentUserId();
            var userRole = GetCurrentUserRole();

            var model = await GetHaftalikTakvimModel(haftaBaslangici, haftaBitisi, userId, userRole);

            ViewData["Title"] = $"📅 Haftalık Takvim - {haftaBaslangici:dd MMM} - {haftaBitisi:dd MMM yyyy}";
            return View(model);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Haftalık takvim yüklenirken hata oluştu");
            return View("Error");
        }
    }


    /// <summary>
    /// 📊 Haftalık takvim verilerini JSON olarak getir
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetHaftalikData(DateTime? baslangicTarihi = null)
    {
        try
        {
            var tarih = baslangicTarihi ?? DateTime.Today;
            var haftaBaslangici = tarih.AddDays(-(int)tarih.DayOfWeek + 1);
            var haftaBitisi = haftaBaslangici.AddDays(6);

            var userId = GetCurrentUserId();
            var userRole = GetCurrentUserRole();

            var model = await GetHaftalikTakvimModel(haftaBaslangici, haftaBitisi, userId, userRole);

            return Json(new { success = true, data = model });
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Haftalık takvim verileri getirilirken hata oluştu");
            return Json(new { success = false, message = "Veriler yüklenemedi." });
        }
    }


    /// <summary>
    /// 📅 Haftalık takvim modelini oluştur
    /// </summary>
    private async Task<HaftalikTakvimViewModel> GetHaftalikTakvimModel(DateTime haftaBaslangici, DateTime haftaBitisi, int? userId, string? userRole)
    {
        // Haftalık randevuları getir
        var randevular = await _context.Randevular
            .Include(r => r.Danisan)
            .Include(r => r.Terapist)
            // SeansTipi kaldırıldı - artık Terapist.UzmanlikAlani kullanılıyor
            .Where(r => r.Baslangic.Date >= haftaBaslangici.Date && 
                       r.Baslangic.Date <= haftaBitisi.Date && 
                       r.AktifMi)
            .ToListAsync();

        // Rol bazlı filtreleme
        if (userRole == "Terapist" && userId.HasValue)
        {
            randevular = randevular.Where(r => r.TerapistId == userId).ToList();
        }

        // Terapistleri getir
        var terapistler = await _context.Terapistler
            .Include(t => t.UzmanlikAlaniKategorisi)
            .Where(t => t.AktifMi)
            .ToListAsync();

        if (userRole == "Terapist" && userId.HasValue)
        {
            terapistler = terapistler.Where(t => t.Id == userId).ToList();
        }

        // Haftalık günleri oluştur
        var haftalikGunler = new List<GunlukTakvimViewModel>();
        for (int i = 0; i < 7; i++)
        {
            var gunTarihi = haftaBaslangici.AddDays(i);
            var gunRandevulari = randevular.Where(r => r.Baslangic.Date == gunTarihi.Date).ToList();

            var gunlukModel = new GunlukTakvimViewModel
            {
                SecilenTarih = gunTarihi,
                TarihEtiketi = gunTarihi.ToString("dddd, dd MMMM yyyy"),
                OncekiGun = gunTarihi.AddDays(-1),
                SonrakiGun = gunTarihi.AddDays(1),
                TerapistProgramlari = GetTerapistProgramlari(gunTarihi, terapistler, gunRandevulari),
                SaatSlotlari = GetSaatSlotlari(),
                DashboardOzet = new DashboardOzetViewModel()
            };

            haftalikGunler.Add(gunlukModel);
        }

        return new HaftalikTakvimViewModel
        {
            HaftaBaslangici = haftaBaslangici,
            HaftaBitisi = haftaBitisi,
            HaftalikGunler = haftalikGunler,
            ToplamRandevuSayisi = randevular.Count,
            ToplamGelir = randevular.Sum(r => r.Ucret ?? 0),
            OncekiHafta = haftaBaslangici.AddDays(-7),
            SonrakiHafta = haftaBaslangici.AddDays(7)
        };
    }


    /// <summary>
    /// 👨‍⚕️ Terapist programlarını oluştur
    /// </summary>
    private List<TerapistGunlukProgramViewModel> GetTerapistProgramlari(DateTime tarih, List<Models.Terapist> terapistler, List<Models.Randevu> randevular)
    {
        var terapistProgramlari = new List<TerapistGunlukProgramViewModel>();

        foreach (var terapist in terapistler)
        {
            var terapistRandevulari = randevular.Where(r => r.TerapistId == terapist.Id).ToList();

            var randevuKartlari = terapistRandevulari.Select(r => new RandevuKartViewModel
            {
                Id = r.Id,
                DanisanAdi = r.Danisan?.AdSoyad ?? "Grup Seansı",
                TerapistAdi = r.Terapist?.AdSoyad ?? "",
                UzmanlikAlani = r.UzmanlikAlaniKategorisi?.Ad ?? "",
                Baslangic = r.Baslangic,
                Bitis = r.Bitis,
                DurumAdi = r.RandevuDurumu.GetDisplayName(),
                DurumRengi = r.RandevuDurumu.GetDefaultColorCode(),
                Ucret = r.Ucret ?? 0,
                OdemeAlindi = r.OdemeAlindi,
                Not = r.Not ?? "",
                GrupKatilimciSayisi = 0,
                SaatAraligi = $"{r.Baslangic:HH:mm} - {r.Bitis:HH:mm}",
                UcretText = r.Ucret?.ToString("C") ?? "0 ₺",
                GrupSeansiMi = false,
                SureDakika = (int)(r.Bitis - r.Baslangic).TotalMinutes
            }).OrderBy(r => r.Baslangic).ToList();

            terapistProgramlari.Add(new TerapistGunlukProgramViewModel
            {
                TerapistId = terapist.Id,
                TerapistAdi = terapist.AdSoyad,
                UzmanlikAlani = terapist.UzmanlikAlaniKategorisi?.Ad ?? "",
                Randevular = randevuKartlari,
                ToplamRandevuSayisi = randevuKartlari.Count,
                ToplamGelir = randevuKartlari.Sum(r => r.Ucret),
                CalismaSaatleri = new List<string> { "08:00-20:00" }
            });
        }

        return terapistProgramlari;
    }

    /// <summary>
    /// ⏰ Saat slotlarını oluştur
    /// </summary>
    private List<string> GetSaatSlotlari()
    {
        var saatSlotlari = new List<string>();
        for (int saat = 8; saat <= 20; saat++)
        {
            saatSlotlari.Add($"{saat:00}:00");
        }
        return saatSlotlari;
    }
}

/// <summary>
/// 🔍 Filtreleme Model
/// </summary>
public class FiltrelemeModel
{
    public int? TerapistId { get; set; }
    public RandevuDurumu? Durum { get; set; }
} 