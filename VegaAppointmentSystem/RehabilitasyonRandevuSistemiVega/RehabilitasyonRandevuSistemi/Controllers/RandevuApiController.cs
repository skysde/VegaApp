using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using RehabilitasyonRandevuSistemi.Data;
using RehabilitasyonRandevuSistemi.Hubs;
using RehabilitasyonRandevuSistemi.Models;
using RehabilitasyonRandevuSistemi.Models.Enums;
using RehabilitasyonRandevuSistemi.Models.ViewModels;
using RehabilitasyonRandevuSistemi.Services;
using RehabilitasyonRandevuSistemi.Extensions;
using RehabilitasyonRandevuSistemi.Helpers;

namespace RehabilitasyonRandevuSistemi.Controllers;

/// <summary>
/// 📅 Randevu işlemleri için API controller
/// </summary>
[ApiController]
[Route("api/randevu")]
[Authorize(Roles = "Admin,Yetkili,Terapist")]
public class RandevuApiController : BaseController
{
    private readonly ApplicationDbContext _context;
    private readonly IRandevuService _randevuService;
    private readonly IRandevuFactoryService _randevuFactoryService;
    private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;
    private readonly IHubContext<RandevuHub> _hubContext;
    private readonly IBakiyeService _bakiyeService;
    private readonly IDevamsizlikService _devamsizlikService;
    private readonly IIzinService _izinService;
    private readonly IGrupSeansiService _grupSeansiService;

    public RandevuApiController(
        ApplicationDbContext context,
        IRandevuService randevuService,
        IRandevuFactoryService randevuFactoryService,
        IDbContextFactory<ApplicationDbContext> contextFactory,
        IHubContext<RandevuHub> hubContext,
        IBakiyeService bakiyeService,
        IDevamsizlikService devamsizlikService,
        IIzinService izinService,
        IGrupSeansiService grupSeansiService,
        ILogger<RandevuApiController> logger)
        : base(logger)
    {
        _context = context;
        _randevuService = randevuService;
        _randevuFactoryService = randevuFactoryService;
        _contextFactory = contextFactory;
        _hubContext = hubContext;
        _bakiyeService = bakiyeService;
        _devamsizlikService = devamsizlikService;
        _izinService = izinService;
        _grupSeansiService = grupSeansiService;
    }

    /// <summary>
    /// ⚡ Hızlı randevu oluşturur - Professional Implementation
    /// </summary>
    [HttpPost("CreateHizliRandevu")]
    [Authorize(Roles = "Admin,Yetkili,Terapist")]
    public async Task<IActionResult> CreateHizliRandevuAsync([FromBody] HizliRandevuRequest request)
    {
        try
        {
            // Model validasyonu
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();
                return Json(new { 
                    success = false, 
                    message = "Geçersiz form verisi.", 
                    errors = errors 
                });
            }

            var olusturanKullaniciId = GetCurrentUserId() ?? 0;
            
            if (request.GrupSeansiMi && request.DanisanIdleri.Count > 0)
            {
                // 👥 Grup seansı oluştur - GrupSeansiService kullan
                var grupViewModel = new GrupSeansiViewModel
                {
                    TerapistId = request.TerapistId,
                    UzmanlikAlaniKategorisiId = request.UzmanlikAlaniKategorisiId,
                    Baslangic = request.Baslangic,
                    Bitis = request.Bitis,
                    Not = request.Not,
                    MaksimumKatilimci = request.MaksimumKatilimci ?? 5,
                    Katilimcilar = request.DanisanUcretleri.Select(du => new GrupSeansiKatilimciInput
                    {
                        DanisanId = du.DanisanId,
                        Ucret = du.Ucret,
                        // Ödeme takibi Odeme tablosundan yapılacak
                        Not = ""
                    }).ToList()
                };
                
                var (basarili, mesaj, randevuId) = await _grupSeansiService.CreateGrupSeansiAsync(
                    grupViewModel, 
                    olusturanKullaniciId);
                
                if (basarili && randevuId.HasValue)
                {
                    // ❌ KALDIR - API'de SignalR gereksiz
                    return Json(new { success = true, message = mesaj, randevuId });
                }
                
                return Json(new { success = false, message = mesaj });
            }
            else
            {
                // 👤 Bireysel randevu oluştur - Factory Service kullan
                var (basarili, mesaj, randevuId) = await _randevuFactoryService.CreateHizliRandevuAsync(request, olusturanKullaniciId);
                
                if (basarili && randevuId.HasValue)
                {
                    // Sekreter ön-kayıt notunu istekten randevuya taşı
                    try
                    {
                        var r = await _context.Randevular.FirstOrDefaultAsync(x => x.Id == randevuId.Value);
                        if (r != null && !string.IsNullOrWhiteSpace(request.Not))
                        {
                            r.OnKayitNotu = request.Not;
                            r.OnKayitNotuOlusturanKullaniciId = olusturanKullaniciId;
                            r.OnKayitNotuTarihi = DateTime.Now;
                            await _context.SaveChangesAsync();
                        }
                    }
                    catch { }
                    // ❌ KALDIR - API'de SignalR gereksiz
                    return Json(new { success = true, message = mesaj, randevuId });
                }
                
                return Json(new { success = false, message = mesaj });
            }
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Hızlı randevu oluşturulurken hata oluştu");
            return Json(new { 
                success = false, 
                message = "Hata oluştu: " + ex.Message,
                error = ex.Message
            });
        }
    }

    /// <summary>
    /// 🔄 HizliRandevuRequest'i RandevuViewModel'e dönüştürür
    /// </summary>
    private RandevuViewModel ConvertToRandevuViewModel(HizliRandevuRequest request)
    {
        return new RandevuViewModel
        {
            DanisanId = request.DanisanId,
            TerapistId = request.TerapistId,
            UzmanlikAlaniKategorisiId = request.UzmanlikAlaniKategorisiId,
            Baslangic = request.Baslangic,
            Bitis = request.Bitis,
            Ucret = request.Ucret,
            OdemeAlindi = request.OdemeAlindi,
            Not = request.Not,
            RandevuDurumu = (RandevuDurumu)request.RandevuDurumuId,
            GrupSeansiMi = request.GrupSeansiMi,
            MaksimumKatilimci = request.MaksimumKatilimci,
            SureDakika = request.SureDakika
        };
    }


    /// <summary>
    /// 🔄 Randevu taşıma
    /// </summary>
    [HttpPost("MoveRandevu")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Yetkili,Terapist")]
    public async Task<IActionResult> MoveRandevu([FromBody] MoveRandevuRequest request)
    {
        try
        {
            var randevu = await _context.Randevular
                .Include(r => r.Danisan)
                .Include(r => r.Terapist)
                .FirstOrDefaultAsync(r => r.Id == request.RandevuId);

            if (randevu == null)
                return Json(new { success = false, message = "Randevu bulunamadı." });

            // Çakışma kontrolü
            var (cakisiyor, cakisanRandevular) = await _randevuService.CheckCakismaAsync(
                randevu.TerapistId, 
                request.YeniBaslangic, 
                request.YeniBitis, 
                request.RandevuId);

            if (cakisiyor)
            {
                var cakisanMesaj = $"Çakışan randevular: {string.Join(", ", cakisanRandevular.Select(r => $"{r.Danisan?.AdSoyad} ({r.Baslangic:HH:mm})"))}";
                return Json(new { success = false, message = cakisanMesaj });
            }

            // Randevu güncelle
            randevu.Baslangic = request.YeniBaslangic;
            randevu.Bitis = request.YeniBitis;
            randevu.GuncellenmeTarihi = DateTime.Now;
            randevu.GuncelleyenKullaniciId = GetCurrentUserId() ?? 0;

            await _context.SaveChangesAsync();

            // ❌ KALDIR - API'de SignalR gereksiz

            return Json(new { success = true, message = "Randevu başarıyla taşındı." });
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Randevu taşınırken hata oluştu");
            return Json(new { success = false, message = "Randevu taşınırken hata oluştu." });
        }
    }

    /// <summary>
    /// ⏱️ Randevu süre güncelleme
    /// </summary>
    [HttpPost("UpdateRandevuSure")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Yetkili,Terapist")]
    public async Task<IActionResult> UpdateRandevuSure([FromBody] UpdateRandevuSureRequest request)
    {
        try
        {
            var randevu = await _context.Randevular
                .Include(r => r.Danisan)
                .Include(r => r.Terapist)
                .FirstOrDefaultAsync(r => r.Id == request.RandevuId);

            if (randevu == null)
                return Json(new { success = false, message = "Randevu bulunamadı." });

            var yeniBitis = randevu.Baslangic.AddMinutes(request.YeniSureDakika);

            // Çakışma kontrolü
            var (cakisiyor, cakisanRandevular) = await _randevuService.CheckCakismaAsync(
                randevu.TerapistId, 
                randevu.Baslangic, 
                yeniBitis, 
                request.RandevuId);

            if (cakisiyor)
            {
                var cakisanMesaj = $"Çakışan randevular: {string.Join(", ", cakisanRandevular.Select(r => $"{r.Danisan?.AdSoyad} ({r.Baslangic:HH:mm})"))}";
                return Json(new { success = false, message = cakisanMesaj });
            }

            // Randevu güncelle
            randevu.Bitis = yeniBitis;
            randevu.GuncellenmeTarihi = DateTime.Now;
            randevu.GuncelleyenKullaniciId = GetCurrentUserId() ?? 0;

            await _context.SaveChangesAsync();

            // ❌ KALDIR - API'de SignalR gereksiz

            return Json(new { success = true, message = "Randevu süresi güncellendi." });
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Randevu süresi güncellenirken hata oluştu");
            return Json(new { success = false, message = "Randevu süresi güncellenirken hata oluştu." });
        }
    }

    /// <summary>
    /// 🚫 Randevu iptal
    /// </summary>
    [HttpPost("IptalRandevu")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Yetkili")]
    public async Task<IActionResult> IptalRandevu([FromBody] IptalRandevuRequest request)
    {
        try
        {
            var randevu = await _context.Randevular
                .Include(r => r.Danisan)
                .Include(r => r.Terapist)
                .FirstOrDefaultAsync(r => r.Id == request.RandevuId);

            if (randevu == null)
                return Json(new { success = false, message = "Randevu bulunamadı." });

            // Eski durumu kaydet
            var eskiDurum = randevu.RandevuDurumu.ToDisplayString();
            
            // Durum ID'sini al (request.Durum string'inden)
            var durumId = GetRandevuDurumuIdAsync(request.Durum);
            var yeniDurum = (Models.Enums.RandevuDurumu)durumId;

            // Zorunlu iptal nedeni kontrolü (backend)
            if ((request.Durum?.Equals("iptal", StringComparison.OrdinalIgnoreCase) ?? false))
            {
                var iptalNedeni = request.Not ?? string.Empty;
                if (string.IsNullOrWhiteSpace(iptalNedeni))
                {
                    return Json(new { success = false, message = "İptal edilen randevular için iptal nedeni zorunludur." });
                }
                randevu.IptalNedeni = iptalNedeni.Length > 250 ? iptalNedeni.Substring(0, 250) : iptalNedeni;
            }

            // Randevu güncelle
            randevu.RandevuDurumu = yeniDurum;
            randevu.Not = request.Not ?? randevu.Not;
            randevu.GuncellenmeTarihi = DateTime.Now;
            randevu.GuncelleyenKullaniciId = GetCurrentUserId() ?? 0;

            // 🔥 YENİ: İptal durumunda borç kaydını güncelle
            if (yeniDurum == Models.Enums.RandevuDurumu.Iptal)
            {
                await _bakiyeService.IptalEdilenRandevuBorcGuncelleAsync(randevu.Id, request.Not);
            }

            await _context.SaveChangesAsync();

            // 📅 Otomatik devamsızlık kaydı oluştur (İptal veya Gelmedi durumunda)
            if ((yeniDurum == Models.Enums.RandevuDurumu.Gelmedi || yeniDurum == Models.Enums.RandevuDurumu.Iptal) && randevu.DanisanId.HasValue)
            {
                try
                {
                    var currentUserId = GetCurrentUserId() ?? 0;
                    
                    // Mazeret türünü belirle
                    var mazeretTuru = DevamsizlikTuru.RandevuyaGelmedi;
                    if (!string.IsNullOrEmpty(request.MazeretTuru) && Enum.TryParse<DevamsizlikTuru>(request.MazeretTuru, out var parsedTuru))
                    {
                        mazeretTuru = parsedTuru;
                    }
                    
                    // Mazeretli mi kontrolü
                    var mazeretliMi = request.MazeretliMi || mazeretTuru.IsMazeretli();
                    
                    await _devamsizlikService.CreateFromRandevuIptalAsync(
                        randevu.Id,
                        mazeretTuru,
                        request.MazeretAciklama ?? $"Randevu durumu '{yeniDurum.ToDisplayString()}' olarak işaretlendi.",
                        mazeretliMi,
                        currentUserId
                    );
                    
                    Logger.LogInformation("Otomatik devamsızlık kaydı oluşturuldu. Danışan ID: {DanisanId}, Randevu ID: {RandevuId}, Mazeret Türü: {MazeretTuru}", 
                        randevu.DanisanId.Value, randevu.Id, mazeretTuru);
                }
                catch (Exception ex)
                {
                    Logger.LogError(ex, "Otomatik devamsızlık kaydı oluşturulurken hata oluştu. Danışan ID: {DanisanId}, Randevu ID: {RandevuId}", 
                        randevu.DanisanId, randevu.Id);
                }
            }

            // ❌ KALDIR - API'de SignalR gereksiz

            return Json(new { success = true, message = $"Randevu {request.Durum?.ToLower() ?? "güncellendi"} olarak işaretlendi." });
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Randevu iptal edilirken hata oluştu");
            return Json(new { success = false, message = "Randevu iptal edilirken hata oluştu." });
        }
    }

    /// <summary>
    /// 📝 Seans raporu kaydetme
    /// </summary>
    [HttpPost("KaydetSeansRaporu")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Yetkili,Terapist")]
    public async Task<IActionResult> KaydetSeansRaporu([FromBody] SeansRaporuRequest request)
    {
        try
        {
            var randevu = await _context.Randevular
                .Include(r => r.Danisan)
                .Include(r => r.Terapist)
                .FirstOrDefaultAsync(r => r.Id == request.RandevuId);

            if (randevu == null)
                return Json(new { success = false, message = "Randevu bulunamadı." });

            // Seans notu oluştur veya güncelle
            var seansNotu = await _context.SeansNotlari
                .FirstOrDefaultAsync(sn => sn.RandevuId == request.RandevuId);

            if (seansNotu == null)
            {
                seansNotu = new SeansNotu
                {
                    RandevuId = request.RandevuId,
                    TerapistId = randevu.TerapistId,
                    Not = request.Rapor,
                    Hedefler = request.Hedefler,
                    Ilerleme = request.İlerleme,
                    SonrakiPlan = request.SonrakiPlan,
                    Etiketler = string.Join(",", request.Etiketler),
                    SeansTarihi = randevu.Baslangic,
                    KayitTarihi = DateTime.Now,
                    OlusturanKullaniciId = GetCurrentUserId() ?? 0
                };
                _context.SeansNotlari.Add(seansNotu);
            }
            else
            {
                seansNotu.Not = request.Rapor;
                seansNotu.Hedefler = request.Hedefler;
                seansNotu.Ilerleme = request.İlerleme;
                seansNotu.SonrakiPlan = request.SonrakiPlan;
                seansNotu.Etiketler = string.Join(",", request.Etiketler);
                seansNotu.GuncellenmeTarihi = DateTime.Now;
                seansNotu.GuncelleyenKullaniciId = GetCurrentUserId() ?? 0;
            }

            await _context.SaveChangesAsync();

            return Json(new { success = true, message = "Seans raporu kaydedildi." });
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Seans raporu kaydedilirken hata oluştu");
            return Json(new { success = false, message = "Seans raporu kaydedilirken hata oluştu." });
        }
    }

    /// <summary>
    /// 📝 Sekreter ön-kayıt notu ekler/günceller
    /// </summary>
    [HttpPost("OnKayitNotuGuncelle")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Yetkili,Terapist")]
    public async Task<IActionResult> OnKayitNotuGuncelle(int randevuId, string? onKayitNotu)
    {
        try
        {
            var r = await _context.Randevular.FirstOrDefaultAsync(x => x.Id == randevuId);
            if (r == null)
                return Json(new { success = false, message = "Randevu bulunamadı." });

            r.OnKayitNotu = onKayitNotu;
            r.OnKayitNotuOlusturanKullaniciId = GetCurrentUserId() ?? r.OnKayitNotuOlusturanKullaniciId;
            r.OnKayitNotuTarihi = DateTime.Now;
            await _context.SaveChangesAsync();

            return Json(new { success = true, message = "Ön-kayıt notu kaydedildi." });
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Ön-kayıt notu kaydedilirken hata oluştu");
            return Json(new { success = false, message = "Ön-kayıt notu kaydedilirken hata oluştu." });
        }
    }

    /// <summary>
    /// 🔧 Varsayılan randevu durumu ID'sini getirir
    /// </summary>
    private static int GetVarsayilanRandevuDurumuIdAsync(ApplicationDbContext context)
    {
        return (int)Models.Enums.RandevuDurumu.Geldi;
    }

    /// <summary>
    /// 🎯 Randevu durumu ID'sini getirir
    /// </summary>
    private int GetRandevuDurumuIdAsync(string durumAdi)
    {
        // Enum değerlerini string ile eşleştir
        return durumAdi.ToLower() switch
        {
            "geldi" => (int)Models.Enums.RandevuDurumu.Geldi,
            "gelmedi" => (int)Models.Enums.RandevuDurumu.Gelmedi,
            "iptal" => (int)Models.Enums.RandevuDurumu.Iptal,
            _ => (int)Models.Enums.RandevuDurumu.Geldi
        };
    }

    // ❌ KALDIR - API'de SignalR gereksiz

    /// <summary>
    /// 🔍 Randevu çakışması kontrolü
    /// </summary>
    private async Task<bool> CheckRandevuCakismasiAsync(int terapistId, DateTime baslangic, DateTime bitis)
    {
        return await _context.Randevular
            .AnyAsync(r => r.TerapistId == terapistId &&
                          r.AktifMi &&
                          ((r.Baslangic <= baslangic && r.Bitis > baslangic) ||
                           (r.Baslangic < bitis && r.Bitis >= bitis) ||
                           (r.Baslangic >= baslangic && r.Bitis <= bitis)));
    }
    
    /// <summary>
    /// 🎯 Unified Randevu Durumu Kontrolü - Hem çakışma hem müsaitlik
    /// </summary>
    [HttpPost("randevu-durumu")]
    [Authorize(Roles = "Admin,Yetkili,Terapist")]
    public async Task<IActionResult> GetRandevuDurumu([FromBody] RandevuDurumuRequest request)
    {
        try
        {
            // 🔥 TIMEZONE DÜZELTMESİ: TimezoneHelper kullanarak standardizasyon
            var baslangic = TimezoneHelper.ConvertFromUtc(request.Baslangic);
            var bitis = TimezoneHelper.ConvertFromUtc(request.Bitis);
            
            Logger.LogInformation($"Unified randevu durumu kontrolü: TerapistId={request.TerapistId}, Başlangıç={baslangic:yyyy-MM-dd HH:mm}, Bitiş={bitis:yyyy-MM-dd HH:mm}");
            
            // 1. Çakışma kontrolü
            var (cakisiyor, cakisanRandevular) = await _randevuFactoryService.CheckCakismaAsync(
                request.TerapistId,
                baslangic,
                bitis
            );
            
            // 2. Müsaitlik kontrolü
            var tarih = baslangic.Date;
            var gunBaslangic = tarih;
            var gunBitis = gunBaslangic.AddDays(1);
            
            // Terapist bilgilerini al
            var terapist = await _context.Terapistler
                .FirstOrDefaultAsync(t => t.Id == request.TerapistId && t.AktifMi);
            
            if (terapist == null)
            {
                return Json(new { success = false, message = "Terapist bulunamadı" });
            }
            
            // Günlük randevuları al
            var gunlukRandevular = await _context.Randevular
                .Include(r => r.Danisan)
                .Where(r => r.TerapistId == request.TerapistId &&
                           r.AktifMi &&
                           r.Baslangic >= gunBaslangic &&
                           r.Baslangic < gunBitis)
                .OrderBy(r => r.Baslangic)
                .ToListAsync();
            
            // İzin/devamsızlık kontrolü
            var izinVar = false; // Geçici olarak false
            var devamsizlikVar = false; // Geçici olarak false
            
            // Çalışma saatleri: 09:00 - 18:00 (9 saat = 540 dakika)
            const int maksimumRandevu = 13;
            var toplamRandevu = gunlukRandevular.Count;
            var bosSlotSayisi = maksimumRandevu - toplamRandevu;
            var dolulukOrani = (toplamRandevu * 100.0) / maksimumRandevu;
            
            // Dolu zaman dilimleri
            var doluZamanDilimleri = gunlukRandevular.Select(r => new
            {
                baslangic = r.Baslangic.ToString("HH:mm"),
                bitis = r.Bitis.ToString("HH:mm"),
                danisanAdi = r.Danisan?.AdSoyad ?? "Danışan",
                randevuId = r.Id
            }).ToList();
            
            // Çakışan randevuların detaylarını hazırla
            var cakisanRandevuDetaylari = cakisanRandevular.Select(r => new
            {
                randevuId = r.Id,
                danisanAdi = r.Danisan != null ? r.Danisan.AdSoyad : "Bilinmiyor",
                baslangic = r.Baslangic,
                bitis = r.Bitis,
                durum = r.RandevuDurumu.ToDisplayString()
            }).ToList();
            
            return Json(new
            {
                success = true,
                hasConflict = cakisiyor,
                hasAvailabilityIssue = izinVar || devamsizlikVar || doluZamanDilimleri.Any(),
                conflicts = cakisanRandevuDetaylari,
                availability = new
                {
                    izinVar = izinVar,
                    devamsizlikVar = devamsizlikVar,
                    doluZamanDilimleri = doluZamanDilimleri,
                    dolulukOrani = dolulukOrani,
                    toplamRandevu = toplamRandevu,
                    bosSlotSayisi = bosSlotSayisi
                }
            });
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Unified randevu durumu kontrolü sırasında hata oluştu");
            return Json(new { 
                success = false, 
                message = "Randevu durumu kontrol edilirken bir hata oluştu.",
                hasConflict = false,
                hasAvailabilityIssue = false,
                conflicts = new List<object>(),
                availability = new { }
            });
        }
    }

    /// <summary>
    /// 🔍 Çakışma kontrolü API endpoint'i - Real-time UI için (DEPRECATED - Use randevu-durumu)
    /// </summary>
    [HttpPost("check-cakisma")]
    [Authorize(Roles = "Admin,Yetkili,Terapist")]
    public async Task<IActionResult> CheckCakisma([FromBody] CheckCakismaRequest request)
    {
        try
        {
            // 🔥 TIMEZONE DÜZELTMESİ: TimezoneHelper kullanarak standardizasyon
            var baslangic = TimezoneHelper.ConvertFromUtc(request.Baslangic);
            var bitis = TimezoneHelper.ConvertFromUtc(request.Bitis);
            
            Logger.LogInformation($"Çakışma kontrolü: TerapistId={request.TerapistId}, Başlangıç={baslangic:yyyy-MM-dd HH:mm}, Bitiş={bitis:yyyy-MM-dd HH:mm}");
            
            var (cakisiyor, cakisanRandevular) = await _randevuFactoryService.CheckCakismaAsync(
                request.TerapistId,
                baslangic,
                bitis
            );
            
            // Çakışan randevuların detaylarını hazırla
            var cakisanRandevuDetaylari = cakisanRandevular.Select(r => new
            {
                randevuId = r.Id,
                danisanAdi = r.Danisan != null ? r.Danisan.AdSoyad : "Bilinmiyor",
                baslangic = r.Baslangic,
                bitis = r.Bitis,
                durum = r.RandevuDurumu.ToDisplayString()
            }).ToList();
            
            return Json(new
            {
                cakisiyor = cakisiyor,
                cakisanRandevular = cakisanRandevuDetaylari
            });
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Çakışma kontrolü sırasında hata oluştu");
            return Json(new { cakisiyor = false, cakisanRandevular = new List<object>() });
        }
    }
    
    /// <summary>
    /// 📊 Gelişmiş terapist müsaitlik durumu - Real-time UI için
    /// </summary>
    [HttpGet("terapist-musaitlik")]
    [Authorize(Roles = "Admin,Yetkili,Terapist")]
    public async Task<IActionResult> TerapistMusaitlik(int terapistId, DateTime tarih)
    {
        try
        {
            var gunBaslangic = tarih.Date;
            var gunBitis = gunBaslangic.AddDays(1);
            
            // Terapist bilgilerini al
            var terapist = await _context.Terapistler
                .FirstOrDefaultAsync(t => t.Id == terapistId && t.AktifMi);
            
            if (terapist == null)
            {
                return Json(new { success = false, message = "Terapist bulunamadı" });
            }
            
            // Günlük randevuları al
            var gunlukRandevular = await _context.Randevular
                .Include(r => r.Danisan) // 🔥 Danışan bilgisini dahil et
                .Where(r => r.TerapistId == terapistId &&
                           r.AktifMi &&
                           r.Baslangic >= gunBaslangic &&
                           r.Baslangic < gunBitis)
                .OrderBy(r => r.Baslangic)
                .ToListAsync();
            
            // İzin/devamsızlık kontrolü - basit implementasyon
            var izinler = new List<object>(); // Geçici olarak boş liste
            var devamsizliklar = new List<object>(); // Geçici olarak boş liste
            
            // Çalışma saatleri: 09:00 - 18:00 (9 saat = 540 dakika)
            // Ortalama randevu süresi: 40 dakika
            // Maksimum randevu sayısı: 540 / 40 = 13.5 ≈ 13
            const int maksimumRandevu = 13;
            var toplamRandevu = gunlukRandevular.Count;
            var bosSlotSayisi = maksimumRandevu - toplamRandevu;
            var dolulukOrani = (toplamRandevu * 100.0) / maksimumRandevu;
            
            // Müsaitlik durumu
            var musaitlikDurumu = "Müsait";
            var musaitlikRengi = "success";
            
            if (izinler.Any())
            {
                musaitlikDurumu = "İzinli";
                musaitlikRengi = "warning";
            }
            else if (devamsizliklar.Any())
            {
                musaitlikDurumu = "Devamsız";
                musaitlikRengi = "danger";
            }
            else if (dolulukOrani >= 90)
            {
                musaitlikDurumu = "Dolu";
                musaitlikRengi = "danger";
            }
            else if (dolulukOrani >= 70)
            {
                musaitlikDurumu = "Yoğun";
                musaitlikRengi = "warning";
            }
            
            // 🔥 DEĞİŞİKLİK: Müsait slotlar yerine DOLU slotları döndür
            var doluZamanDilimleri = gunlukRandevular.Select(r => new
            {
                baslangic = r.Baslangic.ToString("HH:mm"),
                bitis = r.Bitis.ToString("HH:mm"),
                danisanAdi = r.Danisan?.AdSoyad ?? "Danışan",
                randevuId = r.Id
            }).ToList();
            
            // Geriye uyumluluk için musaitZamanDilimleri değişkenini boş bırak
            var musaitZamanDilimleri = new List<object>();
            
            // Eski kod (kullanılmıyor artık):
            /*
            var baslangicSaat = 9; // 09:00
            var bitisSaat = 18; // 18:00
            
            for (int saat = baslangicSaat; saat < bitisSaat; saat++)
            {
                var saatBaslangic = gunBaslangic.AddHours(saat);
                var saatBitis = saatBaslangic.AddHours(1);
                
                var cakisanRandevu = gunlukRandevular.Any(r => 
                    (r.Baslangic < saatBitis && r.Bitis > saatBaslangic));
                
                if (!cakisanRandevu)
                {
                    musaitZamanDilimleri.Add(new
                    {
                        baslangic = saatBaslangic.ToString("HH:mm"),
                        bitis = saatBitis.ToString("HH:mm"),
                        saat = saat
                    });
                }
            }
            */
            
            return Json(new
            {
                success = true,
                toplamRandevu = toplamRandevu,
                bosSlotSayisi = Math.Max(0, bosSlotSayisi),
                doluZamanDilimleri = doluZamanDilimleri, // 🔥 YENİ: Dolu slotlar
                dolulukOrani = Math.Round(dolulukOrani, 1),
                musaitlikDurumu = musaitlikDurumu,
                musaitlikRengi = musaitlikRengi,
                musaitZamanDilimleri = musaitZamanDilimleri,
                izinVar = izinler.Any(),
                devamsizlikVar = devamsizliklar.Any(),
                terapistAdi = terapist.AdSoyad,
                uzmanlikAlani = terapist.UzmanlikAlaniKategorisi != null ? terapist.UzmanlikAlaniKategorisi.Ad : "Uzmanlık alanı belirtilmemiş"
            });
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Müsaitlik kontrolü sırasında hata oluştu");
            return Json(new { success = false });
        }
    }
    
    
    /// <summary>
    /// 🧠 Terapist seçildiğinde uzmanlık alanını seans tipi olarak döndürür
    /// </summary>
    [HttpGet("terapist-uzmanlik-alani")]
    [Authorize(Roles = "Admin,Yetkili,Terapist")]
    public async Task<IActionResult> GetTerapistUzmanlikAlani(int terapistId)
    {
        try
        {
            var terapist = await _context.Terapistler
                .Include(t => t.UzmanlikAlaniKategorisi) // Include eklendi
                .FirstOrDefaultAsync(t => t.Id == terapistId && t.AktifMi);
            
            if (terapist == null)
            {
                return Json(new { success = false, message = "Terapist bulunamadı" });
            }
            
            // Null safety kontrolü
            if (terapist.UzmanlikAlaniKategorisi == null)
            {
                Logger.LogWarning("Terapist {TerapistId} için uzmanlık alanı tanımlanmamış", terapistId);
                return Json(new { 
                    success = false, 
                    message = "Bu terapist için uzmanlık alanı tanımlanmamış" 
                });
            }
            
            return Json(new
            {
                success = true,
                uzmanlikAlani = terapist.UzmanlikAlaniKategorisi.Ad,
                uzmanlikAlaniId = terapist.UzmanlikAlaniKategorisiId,
                terapistAdi = terapist.AdSoyad
            });
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Terapist uzmanlık alanı alınırken hata oluştu");
            return Json(new { success = false, message = "Bir hata oluştu" });
        }
    }

    /// <summary>
    /// 🔄 Drag & Drop ile randevu zamanını ve/veya terapistini günceller
    /// Modern FullCalendar için endpoint
    /// </summary>
    [HttpPost("UpdateRandevuZaman")]
    [Authorize(Roles = "Admin,Yetkili,Terapist")]
    public async Task<IActionResult> UpdateRandevuZamanAsync([FromBody] UpdateRandevuZamanRequest request)
    {
        try
        {
            Logger.LogInformation("🔄 Randevu güncelleme isteği alındı: RandevuId={RandevuId}, YeniBaslangic={YeniBaslangic}, YeniBitis={YeniBitis}, YeniTerapistId={YeniTerapistId}",
                request.RandevuId, request.YeniBaslangic, request.YeniBitis, request.YeniTerapistId);

            // Randevuyu bul
            var randevu = await _context.Randevular
                .Include(r => r.Danisan)
                .Include(r => r.Terapist)
                .Include(r => r.UzmanlikAlaniKategorisi)
                .FirstOrDefaultAsync(r => r.Id == request.RandevuId);

            if (randevu == null)
            {
                return Json(new { success = false, message = "Randevu bulunamadı" });
            }

            // İptal edilmiş randevuları taşınamaz
            if (randevu.Durum == RandevuDurumu.Iptal)
            {
                return Json(new { success = false, message = "İptal edilmiş randevular taşınamaz" });
            }

            // Eski değerleri kaydet (log için)
            var eskiBaslangic = randevu.Baslangic;
            var eskiBitis = randevu.Bitis;
            var eskiTerapistId = randevu.TerapistId;
            var eskiTerapistAdi = randevu.Terapist?.AdSoyad;

            // Yeni terapist kontrolü
            if (request.YeniTerapistId.HasValue && request.YeniTerapistId.Value != eskiTerapistId)
            {
                var yeniTerapist = await _context.Terapistler
                    .FirstOrDefaultAsync(t => t.Id == request.YeniTerapistId.Value && t.AktifMi);

                if (yeniTerapist == null)
                {
                    return Json(new { success = false, message = "Yeni terapist bulunamadı" });
                }

                // Terapist müsaitlik kontrolü
                var terapistMusaitMi = await _randevuService.CheckTerapistAvailabilityAsync(
                    request.YeniTerapistId.Value,
                    request.YeniBaslangic,
                    request.YeniBitis,
                    randevu.Id);

                if (!terapistMusaitMi)
                {
                    return Json(new { success = false, message = "Yeni terapist bu saatte müsait değil" });
                }

                randevu.TerapistId = request.YeniTerapistId.Value;
                Logger.LogInformation("✅ Terapist değiştirildi: {EskiTerapist} → {YeniTerapist}",
                    eskiTerapistAdi, yeniTerapist.AdSoyad);
            }

            // Çakışma kontrolü (aynı terapist için)
            var cakismaVar = await _context.Randevular
                .Where(r =>
                    r.Id != randevu.Id &&
                    r.TerapistId == (request.YeniTerapistId ?? randevu.TerapistId) &&
                    r.Durum != RandevuDurumu.Iptal &&
                    r.Baslangic < request.YeniBitis &&
                    r.Bitis > request.YeniBaslangic)
                .AnyAsync();

            if (cakismaVar)
            {
                return Json(new { success = false, message = "Bu zaman diliminde başka bir randevu var" });
            }

            // Zamanı güncelle
            randevu.Baslangic = request.YeniBaslangic;
            randevu.Bitis = request.YeniBitis;
            randevu.SureDakika = (int)(request.YeniBitis - request.YeniBaslangic).TotalMinutes;

            // Güncelleme zamanını kaydet
            randevu.GuncellenmeTarihi = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            Logger.LogInformation("✅ Randevu başarıyla güncellendi: Id={RandevuId}, {EskiBaslangic} → {YeniBaslangic}",
                randevu.Id, eskiBaslangic, request.YeniBaslangic);

            // SignalR ile bildirim gönder
            try
            {
                await _hubContext.Clients.All.SendAsync("RandevuGuncellendi", new
                {
                    randevuId = randevu.Id,
                    danisanAdi = randevu.Danisan?.AdSoyad,
                    terapistAdi = randevu.Terapist?.AdSoyad,
                    yeniBaslangic = request.YeniBaslangic,
                    yeniBitis = request.YeniBitis
                });
            }
            catch (Exception signalREx)
            {
                Logger.LogWarning(signalREx, "SignalR bildirimi gönderilemedi (Randevu güncelleme)");
                // SignalR hatası fatal değil, devam et
            }

            return Json(new
            {
                success = true,
                message = "Randevu başarıyla güncellendi",
                randevu = new
                {
                    id = randevu.Id,
                    baslangic = randevu.Baslangic,
                    bitis = randevu.Bitis,
                    terapistId = randevu.TerapistId,
                    terapistAdi = randevu.Terapist?.AdSoyad,
                    danisanAdi = randevu.Danisan?.AdSoyad,
                    sureDakika = randevu.SureDakika
                }
            });
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Randevu zamanı güncellenirken hata oluştu: RandevuId={RandevuId}", request.RandevuId);
            return Json(new { success = false, message = "Randevu güncellenirken hata oluştu: " + ex.Message });
        }
    }

    /// <summary>
    /// 📋 Randevu detayını getirir (İptal modal için)
    /// </summary>
    [HttpGet("GetRandevuDetay/{randevuId}")]
    [Authorize(Roles = "Admin,Yetkili,Terapist")]
    public async Task<IActionResult> GetRandevuDetayAsync(int randevuId)
    {
        try
        {
            var randevu = await _context.Randevular
                .Include(r => r.Danisan)
                .Include(r => r.Terapist)
                .Include(r => r.UzmanlikAlaniKategorisi)
                .FirstOrDefaultAsync(r => r.Id == randevuId);

            if (randevu == null)
            {
                return Json(new { success = false, message = "Randevu bulunamadı" });
            }

            return Json(new
            {
                success = true,
                data = new
                {
                    id = randevu.Id,
                    danisanId = randevu.DanisanId,
                    danisanAdi = randevu.Danisan?.AdSoyad,
                    terapistId = randevu.TerapistId,
                    terapistAdi = randevu.Terapist?.AdSoyad,
                    baslangic = randevu.Baslangic,
                    bitis = randevu.Bitis,
                    ucret = randevu.Ucret,
                    odemeAlindi = randevu.OdemeAlindi,
                    not = randevu.Not,
                    durum = randevu.Durum.ToString()
                }
            });
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Randevu detayı getirilirken hata oluştu: RandevuId={RandevuId}", randevuId);
            return Json(new { success = false, message = "Hata oluştu" });
        }
    }
}

/// <summary>
/// Drag & Drop randevu güncelleme request modeli
/// </summary>
public class UpdateRandevuZamanRequest
{
    public int RandevuId { get; set; }
    public DateTime YeniBaslangic { get; set; }
    public DateTime YeniBitis { get; set; }
    public int? YeniTerapistId { get; set; }
} 