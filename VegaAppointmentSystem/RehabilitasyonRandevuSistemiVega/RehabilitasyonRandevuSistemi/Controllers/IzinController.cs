using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using RehabilitasyonRandevuSistemi.Models.Enums;
using Microsoft.EntityFrameworkCore;
using RehabilitasyonRandevuSistemi.Data;
using RehabilitasyonRandevuSistemi.Models;
using RehabilitasyonRandevuSistemi.Services;
using RehabilitasyonRandevuSistemi.Models.ViewModels;
using System.Security.Claims;

namespace RehabilitasyonRandevuSistemi.Controllers;

/// <summary>
/// 📅 İzin yönetimi controller'ı
/// </summary>
[Authorize(Roles = "Admin,Yetkili")]
public class IzinController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IIzinService _izinService;
    private readonly IRandevuAktarimService _randevuAktarimService;
    private readonly ILogger<IzinController> _logger;

    public IzinController(ApplicationDbContext context, IIzinService izinService, IRandevuAktarimService randevuAktarimService, ILogger<IzinController> logger)
    {
        _context = context;
        _izinService = izinService;
        _randevuAktarimService = randevuAktarimService;
        _logger = logger;
    }

    /// <summary>
    /// 📊 İzin listesi - sadece Terapist ve Personel (Danışan izin alamaz)
    /// </summary>
    public async Task<IActionResult> Index(string? tip = "terapist")
    {
        try
        {
            ViewData["Tip"] = tip;
            
            // İstatistikleri servis üzerinden al
            var statistics = await _izinService.GetStatisticsAsync();
            var stats = (dynamic)statistics;
            
            ViewData["TerapistIzinSayisi"] = stats.TerapistIzinSayisi;
            ViewData["PersonelIzinSayisi"] = stats.PersonelIzinSayisi;

            // Ana sayfa için model oluştur - servis üzerinden al
            var terapistIzinler = await _izinService.GetAllAsync("terapist") as List<TerapistIzin> ?? new List<TerapistIzin>();
            var personelIzinler = await _izinService.GetAllAsync("personel") as List<PersonelIzin> ?? new List<PersonelIzin>();
            
            _logger.LogInformation("İzin verileri yüklendi. Terapist: {TerapistCount}, Personel: {PersonelCount}", 
                terapistIzinler.Count, personelIzinler.Count);
            
            var model = new
            {
                TerapistIzinler = terapistIzinler,
                PersonelIzinler = personelIzinler
            };

            return View(model);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "İzin listesi yüklenirken hata oluştu");
            TempData["Error"] = "İzin listesi yüklenirken bir hata oluştu.";
            return View(new { TerapistIzinler = new List<TerapistIzin>(), PersonelIzinler = new List<PersonelIzin>() });
        }
    }

    /// <summary>
    /// ➕ Yeni izin ekleme formu
    /// </summary>
    public async Task<IActionResult> Ekle(string tip, int? id)
    {
        ViewData["Tip"] = tip;
        ViewData["Id"] = id;

        // Tip'e göre ilgili kişiyi getir ve kişi listesini hazırla
        switch (tip?.ToLower())
        {
            case "danisan":
                // ❌ Danışan izin alamaz - müşteri
                TempData["Error"] = "Danışanlar izin alamaz. Sadece Terapist ve Personel izin alabilir.";
                return RedirectToAction("Index", new { tip = "terapist" });

            case "personel":
                // Tüm personeli getir
                var personeller = await _context.Personeller
                    .IgnoreQueryFilters()
                    .Where(p => p.AktifMi)
                    .OrderBy(p => p.Ad)
                    .ThenBy(p => p.Soyad)
                    .ToListAsync();
                ViewData["Personeller"] = personeller;
                
                // Eğer id verilmişse, o personeli seçili olarak işaretle
                if (id.HasValue)
                {
                    var seciliPersonel = personeller.FirstOrDefault(p => p.Id == id);
                    ViewData["Personel"] = seciliPersonel;
                }
                break;

            default: // terapist
                // Tüm terapistleri getir
                var terapistler = await _context.Terapistler
                    .IgnoreQueryFilters()
                    .Where(t => t.AktifMi)
                    .OrderBy(t => t.AdSoyad)
                    .ToListAsync();
                ViewData["Terapistler"] = terapistler;
                
                // Eğer id verilmişse, o terapisti seçili olarak işaretle
                if (id.HasValue)
                {
                    var seciliTerapist = terapistler.FirstOrDefault(t => t.Id == id);
                    ViewData["Terapist"] = seciliTerapist;
                }
                break;
        }

        return View();
    }

    /// <summary>
    /// 💾 Yeni izin kaydetme
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Ekle(string tip, int id, DateTime baslangicTarihi, DateTime bitisTarihi, 
        string izinTuru, string? aciklama)
    {
        try
        {
            _logger.LogInformation("İzin ekleme isteği alındı. Tip: {Tip}, ID: {Id}, İzinTuru: {IzinTuru}, Başlangıç: {Baslangic}, Bitiş: {Bitis}", 
                tip, id, izinTuru, baslangicTarihi, bitisTarihi);

            // ✅ ID kontrolü - kişi seçilmemişse hata ver
            if (id <= 0)
            {
                _logger.LogWarning("Geçersiz ID: {Id}", id);
                TempData["Error"] = "Lütfen bir kişi seçin!";
                return RedirectToAction("Ekle", new { tip });
            }

            var currentUserId = GetCurrentUserId();
            _logger.LogInformation("Mevcut kullanıcı ID: {CurrentUserId}", currentUserId);

            // Terapist için etkilenen randevuları kontrol et
            if (tip?.ToLower() == "terapist")
            {
                var (etkilenenRandevuVar, etkilenenRandevular) = await _izinService.CheckEtkilenenRandevularAsync(id, baslangicTarihi, bitisTarihi);
                if (etkilenenRandevuVar)
                {
                    TempData["Error"] = $"Bu tarih aralığında {etkilenenRandevular.Count} adet randevu bulunmaktadır. " +
                                      "İzin eklemeden önce bu randevuları iptal etmeniz veya başka terapistlere aktarmanız gerekmektedir. " +
                                      "Lütfen önce randevuları yönetin, sonra izin ekleyin.";
                    return RedirectToAction("Ekle", new { tip, id });
                }
            }

            // Servis üzerinden izin talebi oluştur
            var success = await _izinService.CreateAsync(tip ?? "terapist", id, baslangicTarihi, bitisTarihi, 
                izinTuru, aciklama, currentUserId);

            if (success)
            {
                TempData["Success"] = "İzin talebi başarıyla eklendi.";
            }
            else
            {
                TempData["Error"] = "İzin talebi eklenirken bir hata oluştu.";
            }
            
            return RedirectToAction("Index", new { tip });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "İzin eklenirken hata oluştu. Tip: {Tip}, ID: {Id}, İzinTuru: {IzinTuru}", tip, id, izinTuru);
            TempData["Error"] = $"İzin eklenirken bir hata oluştu: {ex.Message}";
            return RedirectToAction("Ekle", new { tip, id });
        }
    }

    /// <summary>
    /// ✅ İzin onaylama
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Onayla(string tip, int id, string? onayNotu)
    {
        try
        {
            var currentUserId = GetCurrentUserId();

            // Onay mekanizması kaldırıldı - izinler direkt aktif olarak ekleniyor
            TempData["Info"] = "İzin sistemi artık onay mekanizması kullanmıyor. İzinler direkt aktif olarak ekleniyor.";
            
            return Task.FromResult<IActionResult>(RedirectToAction("Index", new { tip }));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "İzin onaylanırken hata oluştu");
            TempData["Error"] = "İzin onaylanırken bir hata oluştu.";
            return Task.FromResult<IActionResult>(RedirectToAction("Index", new { tip }));
        }
    }

    /// <summary>
    /// ❌ İzin reddetme
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reddet(string tip, int id, string? redNotu)
    {
        try
        {
            var currentUserId = GetCurrentUserId();

            // Servis üzerinden izin talebini iptal et
            var success = await _izinService.CancelAsync(tip, id, redNotu, currentUserId);

            if (success)
            {
                TempData["Success"] = "İzin talebi reddedildi.";
            }
            else
            {
                TempData["Error"] = "İzin talebi reddedilirken bir hata oluştu.";
            }
            
            return RedirectToAction("Index", new { tip });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "İzin reddedilirken hata oluştu");
            TempData["Error"] = "İzin reddedilirken bir hata oluştu.";
            return RedirectToAction("Index", new { tip });
        }
    }

    /// <summary>
    /// 🗑️ İzin silme
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Sil(string tip, int id)
    {
        try
        {
            switch (tip?.ToLower())
            {
                case "personel":
                    var personelIzin = await _context.PersonelIzinler
                        .IgnoreQueryFilters()
                        .FirstOrDefaultAsync(pi => pi.Id == id);
                    if (personelIzin != null)
                    {
                        personelIzin.AktifMi = false;
                        personelIzin.GuncellenmeTarihi = DateTime.Now;
                        personelIzin.GuncelleyenKullaniciId = GetCurrentUserId();
                    }
                    break;

                default: // terapist
                    var terapistIzin = await _context.TerapistIzinler
                        .IgnoreQueryFilters()
                        .FirstOrDefaultAsync(ti => ti.Id == id);
                    if (terapistIzin != null)
                    {
                        terapistIzin.AktifMi = false;
                        terapistIzin.GuncellenmeTarihi = DateTime.Now;
                        terapistIzin.GuncelleyenKullaniciId = GetCurrentUserId();
                    }
                    break;
            }

            await _context.SaveChangesAsync();
            TempData["Success"] = "İzin kaydı başarıyla silindi.";
            return RedirectToAction("Index", new { tip });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "İzin silinirken hata oluştu");
            TempData["Error"] = "İzin silinirken bir hata oluştu.";
            return RedirectToAction("Index", new { tip });
        }
    }

    /// <summary>
    /// 📊 İzin grafikleri sayfası
    /// </summary>
    public async Task<IActionResult> Grafikler()
    {
        try
        {
            // İstatistikleri al
            var statistics = await _izinService.GetStatisticsAsync();
            ViewData["Statistics"] = statistics;
            
            return View();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "İzin grafikleri yüklenirken hata oluştu");
            TempData["ErrorMessage"] = "Grafikler yüklenirken bir hata oluştu.";
            return View();
        }
    }

    /// <summary>
    /// 📈 İzin grafik verilerini getir (JSON API)
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetIzinGrafikData(string tip, DateTime? baslangic, DateTime? bitis)
    {
        try
        {
            var baslangicTarihi = baslangic ?? DateTime.Today.AddMonths(-6);
            var bitisTarihi = bitis ?? DateTime.Today;

            var data = new
            {
                // Aylık izin kullanımı trendi
                AylikTrend = await GetAylikIzinTrendi(tip, baslangicTarihi, bitisTarihi),
                
                // İzin türlerine göre dağılım
                TurDagilimi = await GetIzinTurDagilimi(tip, baslangicTarihi, bitisTarihi),
                
                // Kişi bazlı izin kullanımı
                KisiBazliKullanim = await GetKisiBazliIzinKullanim(tip, baslangicTarihi, bitisTarihi),
                
                // İzin durumları
                DurumDagilimi = await GetIzinDurumDagilimi(tip, baslangicTarihi, bitisTarihi)
            };

            return Json(data);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "İzin grafik verileri alınırken hata oluştu");
            return Json(new { error = "Veri alınırken bir hata oluştu." });
        }
    }

    /// <summary>
    /// 📊 Aylık izin kullanımı trendi verilerini getir
    /// </summary>
    private async Task<object> GetAylikIzinTrendi(string tip, DateTime baslangic, DateTime bitis)
    {
        var aylar = new List<string>();
        var izinSayilari = new List<int>();

        for (var tarih = baslangic; tarih <= bitis; tarih = tarih.AddMonths(1))
        {
            aylar.Add(tarih.ToString("MMM yyyy"));
            
            var sayi = tip switch
            {
                "terapist" => await _context.TerapistIzinler
                    .Where(i => i.BaslangicTarihi.Month == tarih.Month && i.BaslangicTarihi.Year == tarih.Year)
                    .CountAsync(),
                "personel" => await _context.PersonelIzinler
                    .Where(i => i.BaslangicTarihi.Month == tarih.Month && i.BaslangicTarihi.Year == tarih.Year)
                    .CountAsync(),
                _ => 0
            };
            
            izinSayilari.Add(sayi);
        }

        return new { aylar, izinSayilari };
    }

    /// <summary>
    /// 🎯 İzin türlerine göre dağılım verilerini getir
    /// </summary>
    private async Task<object> GetIzinTurDagilimi(string tip, DateTime baslangic, DateTime bitis)
    {
        var turler = new List<string>();
        var sayilar = new List<int>();

        var turlerListesi = Enum.GetValues<IzinTuru>();

        foreach (var tur in turlerListesi)
        {
            var sayi = tip switch
            {
                "terapist" => await _context.TerapistIzinler
                    .Where(i => i.IzinTuru == tur && i.BaslangicTarihi >= baslangic && i.BaslangicTarihi <= bitis)
                    .CountAsync(),
                "personel" => await _context.PersonelIzinler
                    .Where(i => i.IzinTuru == tur && i.BaslangicTarihi >= baslangic && i.BaslangicTarihi <= bitis)
                    .CountAsync(),
                _ => 0
            };

            if (sayi > 0)
            {
                turler.Add(tur.ToDisplayString());
                sayilar.Add(sayi);
            }
        }

        return new { turler, sayilar };
    }

    /// <summary>
    /// 👥 Kişi bazlı izin kullanımı verilerini getir
    /// </summary>
    private async Task<object> GetKisiBazliIzinKullanim(string tip, DateTime baslangic, DateTime bitis)
    {
        var kisiler = new List<string>();
        var izinGunleri = new List<int>();

        if (tip == "terapist")
        {
            var terapistler = await _context.TerapistIzinler
                .Include(i => i.Terapist)
                .Where(i => i.BaslangicTarihi >= baslangic && i.BaslangicTarihi <= bitis)
                .GroupBy(i => i.Terapist.AdSoyad)
                .Select(g => new { AdSoyad = g.Key, ToplamGun = g.Sum(i => i.GunSayisi) })
                .OrderByDescending(x => x.ToplamGun)
                .Take(10)
                .ToListAsync();

            kisiler = terapistler.Select(t => t.AdSoyad).ToList();
            izinGunleri = terapistler.Select(t => t.ToplamGun).ToList();
        }
        else if (tip == "personel")
        {
            var personeller = await _context.PersonelIzinler
                .Include(i => i.Personel)
                .Where(i => i.BaslangicTarihi >= baslangic && i.BaslangicTarihi <= bitis)
                .GroupBy(i => i.Personel.AdSoyad)
                .Select(g => new { AdSoyad = g.Key, ToplamGun = g.Sum(i => i.GunSayisi) })
                .OrderByDescending(x => x.ToplamGun)
                .Take(10)
                .ToListAsync();

            kisiler = personeller.Select(p => p.AdSoyad).ToList();
            izinGunleri = personeller.Select(p => p.ToplamGun).ToList();
        }

        return new { kisiler, izinGunleri };
    }

    /// <summary>
    /// 📊 İzin durumları dağılımı verilerini getir
    /// </summary>
    private async Task<object> GetIzinDurumDagilimi(string tip, DateTime baslangic, DateTime bitis)
    {
        var bekleyen = 0;
        var onaylandi = 0;
        var reddedildi = 0;

        if (tip == "terapist")
        {
            // Onay mekanizması kaldırıldı - tüm izinler aktif
            bekleyen = 0;
            onaylandi = await _context.TerapistIzinler
                .Where(i => i.Durum == Models.Enums.IzinDurumu.Aktif && i.BaslangicTarihi >= baslangic && i.BaslangicTarihi <= bitis)
                .CountAsync();
            reddedildi = await _context.TerapistIzinler
                .Where(i => i.Durum == Models.Enums.IzinDurumu.Iptal && i.BaslangicTarihi >= baslangic && i.BaslangicTarihi <= bitis)
                .CountAsync();
        }
        else if (tip == "personel")
        {
            // Onay mekanizması kaldırıldı - tüm izinler aktif
            bekleyen = 0;
            onaylandi = await _context.PersonelIzinler
                .Where(i => i.Durum == Models.Enums.IzinDurumu.Aktif && i.BaslangicTarihi >= baslangic && i.BaslangicTarihi <= bitis)
                .CountAsync();
            reddedildi = await _context.PersonelIzinler
                .Where(i => i.Durum == Models.Enums.IzinDurumu.Iptal && i.BaslangicTarihi >= baslangic && i.BaslangicTarihi <= bitis)
                .CountAsync();
        }

        return new { bekleyen, onaylandi, reddedildi };
    }

    /// <summary>
    /// 🔄 Randevu aktarım sayfası
    /// </summary>
    public async Task<IActionResult> RandevuAktar(int izinId)
    {
        try
        {
            // İzin bilgilerini getir
            var izin = await _context.TerapistIzinler
                .Include(i => i.Terapist)
                .FirstOrDefaultAsync(i => i.Id == izinId && i.AktifMi);

            if (izin == null)
            {
                TempData["Error"] = "İzin bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            _logger.LogInformation("🔄 Randevu aktarım sayfası yükleniyor: İzinId={IzinId}, TerapistId={TerapistId}, Tarih={Baslangic:yyyy-MM-dd} - {Bitis:yyyy-MM-dd}", 
                izinId, izin.TerapistId, izin.BaslangicTarihi, izin.BitisTarihi);

            // Aktarılabilir randevuları getir
            var randevular = await _randevuAktarimService.GetAktarilabilirRandevularAsync(
                izin.TerapistId, 
                izin.BaslangicTarihi, 
                izin.BitisTarihi);

            _logger.LogInformation("📊 Randevu aktarım sonucu: {RandevuSayisi} randevu bulundu", randevular.Count);

            var model = new RandevuAktarimRequest
            {
                IzinId = izinId,
                Aktarimlar = randevular
            };

            ViewData["Izin"] = izin;
            return View(model);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Randevu aktarım sayfası yüklenirken hata oluştu");
            TempData["Error"] = "Randevu aktarım sayfası yüklenirken bir hata oluştu.";
            return RedirectToAction(nameof(Index));
        }
    }

    /// <summary>
    /// 💾 Randevu aktarım kaydetme
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RandevuAktarKaydet(RandevuAktarimRequest model)
    {
        try
        {
            _logger.LogInformation("📝 Aktarım kaydetme başladı: {AktarimSayisi} aktarım", model.Aktarimlar.Count);
            
            var currentUserId = GetCurrentUserId();
            if (!currentUserId.HasValue)
            {
                TempData["Error"] = "Kullanıcı bilgisi bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            // Debug: Aktarım detaylarını logla
            foreach (var aktarim in model.Aktarimlar)
            {
                _logger.LogInformation("🔄 Aktarım: RandevuId={RandevuId}, SecilenTerapistId={SecilenTerapistId}", 
                    aktarim.RandevuId, aktarim.SecilenTerapistId);
            }

            // Sadece terapist seçilmiş olanları filtrele
            var secilenAktarimlar = model.Aktarimlar.Where(a => a.SecilenTerapistId.HasValue).ToList();
            _logger.LogInformation("✅ Seçilen aktarım sayısı: {SecilenSayisi}", secilenAktarimlar.Count);

            if (!secilenAktarimlar.Any())
            {
                TempData["Error"] = "Hiçbir randevu için terapist seçilmemiş.";
                return RedirectToAction(nameof(RandevuAktar), new { izinId = model.IzinId });
            }

            // Toplu aktarım yap
            var basarili = await _randevuAktarimService.TopluAktarAsync(secilenAktarimlar, currentUserId.Value);

            if (basarili)
            {
                TempData["Success"] = $"{secilenAktarimlar.Count} randevu başarıyla aktarıldı.";
                _logger.LogInformation("✅ Randevu aktarımı başarılı: {AktarimSayisi} aktarım", secilenAktarimlar.Count);
            }
            else
            {
                TempData["Error"] = "Randevu aktarımı sırasında bir hata oluştu.";
                _logger.LogWarning("❌ Randevu aktarımı başarısız");
            }

            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Randevu aktarımı kaydedilirken hata oluştu");
            TempData["Error"] = "Randevu aktarımı kaydedilirken bir hata oluştu.";
            return RedirectToAction(nameof(RandevuAktar), new { izinId = model.IzinId });
        }
    }

    /// <summary>
    /// 📋 Aktarım geçmişi
    /// </summary>
    public async Task<IActionResult> AktarimGecmisi(int? terapistId = null, DateTime? baslangic = null, DateTime? bitis = null)
    {
        try
        {
            var loglar = await _randevuAktarimService.GetAktarimGecmisiAsync(terapistId, baslangic, bitis);
            
            // Terapist listesi ekle
            var terapistler = await _context.Terapistler
                .Where(t => t.AktifMi)
                .OrderBy(t => t.AdSoyad)
                .Select(t => new { Id = t.Id, AdSoyad = t.AdSoyad })
                .ToListAsync();
            
            _logger.LogInformation("Aktarım geçmişi için {TerapistSayisi} terapist yüklendi", terapistler.Count);
            
            ViewData["TerapistId"] = terapistId;
            ViewData["Baslangic"] = baslangic;
            ViewData["Bitis"] = bitis;
            ViewData["Terapistler"] = terapistler;
            
            return View(loglar);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Aktarım geçmişi yüklenirken hata oluştu");
            TempData["Error"] = "Aktarım geçmişi yüklenirken bir hata oluştu.";
            return RedirectToAction(nameof(Index));
        }
    }

    /// <summary>
    /// 🔍 Terapist müsaitlik kontrolü (AJAX)
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> CheckTerapistMusaitlik(int terapistId, DateTime baslangic, DateTime bitis)
    {
        try
        {
            var musaitMi = await _randevuAktarimService.CheckTerapistMusaitlikAsync(terapistId, baslangic, bitis);
            return Json(new { musaitMi });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Terapist müsaitlik kontrolü yapılırken hata oluştu");
            return Json(new { musaitMi = false, hata = "Kontrol yapılırken bir hata oluştu." });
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
