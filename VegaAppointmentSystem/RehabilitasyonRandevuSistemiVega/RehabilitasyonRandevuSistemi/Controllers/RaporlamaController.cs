using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RehabilitasyonRandevuSistemi.Data;
using RehabilitasyonRandevuSistemi.Models.ViewModels;
using RehabilitasyonRandevuSistemi.Models.Enums;
using System.Diagnostics;

namespace RehabilitasyonRandevuSistemi.Controllers;

/// <summary>
/// 📊 Yeni Raporlama Controller - Temiz ve Optimized
/// </summary>
[Authorize(Roles = "Admin,Yetkili")]
public class RaporlamaController : BaseController
{
    private readonly ApplicationDbContext _context;

    public RaporlamaController(
        ApplicationDbContext context,
        ILogger<RaporlamaController> logger)
        : base(logger)
    {
        _context = context;
    }

    /// <summary>
    /// 📊 Ana Raporlama Dashboard
    /// </summary>
    public async Task<IActionResult> Index()
    {
        try
        {
            var dashboardData = await GetDashboardDataAsync();
            return View(dashboardData);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Dashboard verileri yüklenirken hata oluştu");
            return View(new DashboardRaporViewModel());
        }
    }

    /// <summary>
    /// 📈 Randevu Raporu
    /// </summary>
    public async Task<IActionResult> RandevuRaporu(DateTime? baslangicTarihi, DateTime? bitisTarihi, int? terapistId, RandevuDurumu? durum)
    {
        try
        {
            var raporData = await GetRandevuRaporDataAsync(baslangicTarihi, bitisTarihi, terapistId, durum);
            
            // Terapist listesini ViewBag'e ekle
            ViewBag.Terapistler = await _context.Terapistler
                .Where(t => t.AktifMi)
                .Select(t => new { t.Id, t.AdSoyad })
                .OrderBy(t => t.AdSoyad)
                .ToListAsync();

            return View(raporData);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Randevu raporu oluşturulurken hata oluştu");
            return View(new RandevuRaporViewModel());
        }
    }

    /// <summary>
    /// 👥 Danışan Raporu
    /// </summary>
    public async Task<IActionResult> DanisanRaporu(DateTime? baslangicTarihi, DateTime? bitisTarihi, bool? aktifMi)
    {
        try
        {
            var raporData = await GetDanisanRaporDataAsync(baslangicTarihi, bitisTarihi, aktifMi);
            return View(raporData);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Danışan raporu oluşturulurken hata oluştu");
            return View(new DanisanRaporViewModel());
        }
    }

    /// <summary>
    /// 🎯 Seans Analizi
    /// </summary>
    public async Task<IActionResult> SeansAnalizi(DateTime? baslangicTarihi, DateTime? bitisTarihi, int? terapistId)
    {
        try
        {
            var raporData = await GetSeansAnalizDataAsync(baslangicTarihi, bitisTarihi, terapistId);
            
            // Terapist listesini ViewBag'e ekle
            ViewBag.Terapistler = await _context.Terapistler
                .Where(t => t.AktifMi)
                .Select(t => new { t.Id, t.AdSoyad })
                .OrderBy(t => t.AdSoyad)
                .ToListAsync();

            return View(raporData);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Seans analizi oluşturulurken hata oluştu");
            return View(new SeansAnalizViewModel());
        }
    }

    /// <summary>
    /// 💰 Finansal Rapor
    /// </summary>
    public async Task<IActionResult> FinansalRapor(DateTime? baslangicTarihi, DateTime? bitisTarihi, int? terapistId)
    {
        try
        {
            var raporData = await GetFinansalRaporDataAsync(baslangicTarihi, bitisTarihi, terapistId);
            
            // Terapist listesini ViewBag'e ekle
            ViewBag.Terapistler = await _context.Terapistler
                .Where(t => t.AktifMi)
                .Select(t => new { t.Id, t.AdSoyad })
                .OrderBy(t => t.AdSoyad)
                .ToListAsync();

            return View(raporData);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Finansal rapor oluşturulurken hata oluştu");
            return View(new FinansalRaporViewModel());
        }
    }

    #region Private Methods

    /// <summary>
    /// 📊 Dashboard verilerini getir - Geliştirilmiş
    /// </summary>
    private async Task<DashboardRaporViewModel> GetDashboardDataAsync()
    {
        var bugun = DateTime.Today;
        var buAyBaslangici = new DateTime(bugun.Year, bugun.Month, 1);
        var buHaftaBaslangici = bugun.AddDays(-(int)bugun.DayOfWeek);
        var gecenAyBaslangici = buAyBaslangici.AddMonths(-1);
        var gecenAyBitisi = buAyBaslangici.AddDays(-1);

        // Paralel sorgular - Temel veriler
        var danisanSayisiTask = _context.Danisanlar.CountAsync(d => d.AktifMi && !d.KurumdanAyrildiMi);
        var terapistSayisiTask = _context.Terapistler.CountAsync(t => t.AktifMi);
        var bugunkuRandevuTask = _context.Randevular.CountAsync(r => r.AktifMi && r.Baslangic.Date == bugun);
        var buAyRandevuTask = _context.Randevular.CountAsync(r => r.AktifMi && r.Baslangic >= buAyBaslangici);
        var buAyGelirTask = _context.Randevular
            .Where(r => r.AktifMi && r.Baslangic >= buAyBaslangici)
            .SumAsync(r => r.Ucret ?? 0);

        // Yeni KPI'lar
        var buHaftaRandevuTask = _context.Randevular.CountAsync(r => r.AktifMi && r.Baslangic >= buHaftaBaslangici);
        var buHaftaGelirTask = _context.Randevular
            .Where(r => r.AktifMi && r.Baslangic >= buHaftaBaslangici)
            .SumAsync(r => r.Ucret ?? 0);
        var aktifDanisanTask = _context.Danisanlar.CountAsync(d => d.AktifMi && !d.KurumdanAyrildiMi);
        var yeniDanisanBuAyTask = _context.Danisanlar.CountAsync(d => d.OlusturmaTarihi >= buAyBaslangici);
        var tamamlananRandevuBuAyTask = _context.Randevular.CountAsync(r => 
            r.AktifMi && r.Baslangic >= buAyBaslangici && r.RandevuDurumu == Models.Enums.RandevuDurumu.Geldi);

        // Trend verileri
        var gecenAyRandevuTask = _context.Randevular.CountAsync(r => r.AktifMi && r.Baslangic >= gecenAyBaslangici && r.Baslangic <= gecenAyBitisi);
        var gecenAyGelirTask = _context.Randevular
            .Where(r => r.AktifMi && r.Baslangic >= gecenAyBaslangici && r.Baslangic <= gecenAyBitisi)
            .SumAsync(r => r.Ucret ?? 0);
        var gecenAyDanisanTask = _context.Danisanlar.CountAsync(d => d.OlusturmaTarihi >= gecenAyBaslangici && d.OlusturmaTarihi <= gecenAyBitisi);

        await Task.WhenAll(
            danisanSayisiTask, terapistSayisiTask, bugunkuRandevuTask, buAyRandevuTask, buAyGelirTask,
            buHaftaRandevuTask, buHaftaGelirTask, aktifDanisanTask, yeniDanisanBuAyTask, tamamlananRandevuBuAyTask,
            gecenAyRandevuTask, gecenAyGelirTask, gecenAyDanisanTask
        );

        // Hesaplanan değerler
        var buAyGelir = await buAyGelirTask;
        var buAyRandevu = await buAyRandevuTask;
        var gecenAyGelir = await gecenAyGelirTask;
        var gecenAyRandevu = await gecenAyRandevuTask;
        var gecenAyDanisan = await gecenAyDanisanTask;

        var gelirArtisOrani = gecenAyGelir > 0 ? ((buAyGelir - gecenAyGelir) / gecenAyGelir) * 100 : 0;
        var randevuArtisOrani = gecenAyRandevu > 0 ? ((buAyRandevu - gecenAyRandevu) / (decimal)gecenAyRandevu) * 100 : 0;
        var danisanArtisOrani = gecenAyDanisan > 0 ? ((await yeniDanisanBuAyTask - gecenAyDanisan) / (decimal)gecenAyDanisan) * 100 : 0;

        // Durum dağılımı
        var randevuDurumDagilimi = await _context.Randevular
            .Where(r => r.AktifMi && r.Baslangic >= buAyBaslangici)
            .GroupBy(r => r.RandevuDurumu)
            .ToDictionaryAsync(g => g.Key.ToString(), g => g.Count());

        // Terapist gelir dağılımı
        var terapistGelirDagilimi = await _context.Randevular
            .Where(r => r.AktifMi && r.Baslangic >= buAyBaslangici && r.Terapist != null)
            .GroupBy(r => r.Terapist.AdSoyad)
            .ToDictionaryAsync(g => g.Key, g => g.Sum(r => r.Ucret ?? 0));

        // Haftalık trend (son 7 gün)
        var haftalikTrend = await _context.Randevular
            .Where(r => r.AktifMi && r.Baslangic >= bugun.AddDays(-7))
            .GroupBy(r => r.Baslangic.Date)
            .Select(g => new GunlukIstatistik
            {
                Tarih = g.Key,
                RandevuSayisi = g.Count(),
                Gelir = g.Sum(r => r.Ucret ?? 0),
                DanisanSayisi = g.Select(r => r.DanisanId).Distinct().Count()
            })
            .OrderBy(x => x.Tarih)
            .ToListAsync();

        // Ödeme alınan tutar
        var odemeAlinan = await _context.Randevular
            .Where(r => r.AktifMi && r.Baslangic >= buAyBaslangici && r.OdemeAlindi)
            .SumAsync(r => r.Ucret ?? 0);

        return new DashboardRaporViewModel
        {
            // Temel veriler
            ToplamDanisan = await danisanSayisiTask,
            ToplamTerapist = await terapistSayisiTask,
            BugunkuRandevu = await bugunkuRandevuTask,
            BuAyRandevu = buAyRandevu,
            BuAyGelir = buAyGelir,
            GuncellemeZamani = DateTime.Now,

            // Yeni KPI'lar
            BuHaftaRandevu = await buHaftaRandevuTask,
            BuHaftaGelir = await buHaftaGelirTask,
            AktifDanisan = await aktifDanisanTask,
            YeniDanisanBuAy = await yeniDanisanBuAyTask,
            TamamlananRandevuBuAy = await tamamlananRandevuBuAyTask,
            OrtalamaRandevuUcreti = buAyRandevu > 0 ? buAyGelir / buAyRandevu : 0,
            TahsilatOrani = buAyGelir > 0 ? (odemeAlinan / buAyGelir) * 100 : 0,

            // Trend verileri
            GelirArtisOrani = gelirArtisOrani,
            RandevuArtisOrani = randevuArtisOrani,
            DanisanArtisOrani = danisanArtisOrani,

            // Dağılımlar
            RandevuDurumDagilimi = randevuDurumDagilimi,
            TerapistGelirDagilimi = terapistGelirDagilimi,
            HaftalikTrend = haftalikTrend
        };
    }

    /// <summary>
    /// 📈 Randevu rapor verilerini getir
    /// </summary>
    private async Task<RandevuRaporViewModel> GetRandevuRaporDataAsync(DateTime? baslangicTarihi, DateTime? bitisTarihi, int? terapistId, RandevuDurumu? durum)
    {
        var baslangic = baslangicTarihi ?? DateTime.Today.AddDays(-30);
        var bitis = bitisTarihi ?? DateTime.Today;

        var query = _context.Randevular
            .Where(r => r.AktifMi && r.Baslangic >= baslangic && r.Baslangic <= bitis);

            if (terapistId.HasValue)
            query = query.Where(r => r.TerapistId == terapistId);

        if (durum.HasValue)
            query = query.Where(r => r.RandevuDurumu == durum);

        var randevular = await query
            .Include(r => r.Danisan)
            .Include(r => r.Terapist)
            .OrderByDescending(r => r.Baslangic)
            .ToListAsync();

        return new RandevuRaporViewModel
        {
            BaslangicTarihi = baslangic,
            BitisTarihi = bitis,
            Randevular = randevular,
            ToplamRandevu = randevular.Count,
            ToplamGelir = randevular.Sum(r => r.Ucret ?? 0)
        };
    }

    /// <summary>
    /// 👥 Danışan rapor verilerini getir
    /// </summary>
    private async Task<DanisanRaporViewModel> GetDanisanRaporDataAsync(DateTime? baslangicTarihi, DateTime? bitisTarihi, bool? aktifMi)
    {
        var baslangic = baslangicTarihi ?? DateTime.Today.AddDays(-30);
        var bitis = bitisTarihi ?? DateTime.Today;

        var query = _context.Danisanlar.AsQueryable();

        if (aktifMi.HasValue)
            query = query.Where(d => d.AktifMi == aktifMi);

        var danisanlar = await query
            .Where(d => !d.KurumdanAyrildiMi)
            .OrderBy(d => d.AdSoyad)
                .ToListAsync();

        return new DanisanRaporViewModel
        {
            BaslangicTarihi = baslangic,
            BitisTarihi = bitis,
            Danisanlar = danisanlar,
            ToplamDanisan = danisanlar.Count,
            AktifDanisan = danisanlar.Count(d => d.AktifMi)
        };
    }

    /// <summary>
    /// 🎯 Seans analiz verilerini getir
    /// </summary>
    private async Task<SeansAnalizViewModel> GetSeansAnalizDataAsync(DateTime? baslangicTarihi, DateTime? bitisTarihi, int? terapistId)
    {
        var baslangic = baslangicTarihi ?? DateTime.Today.AddDays(-30);
        var bitis = bitisTarihi ?? DateTime.Today;

        var query = _context.Randevular
            .Where(r => r.AktifMi && r.Baslangic >= baslangic && r.Baslangic <= bitis);

        if (terapistId.HasValue)
            query = query.Where(r => r.TerapistId == terapistId);

        var randevular = await query
            .Include(r => r.Danisan)
            .Include(r => r.Terapist)
            .ToListAsync();

        return new SeansAnalizViewModel
        {
            BaslangicTarihi = baslangic,
            BitisTarihi = bitis,
            Randevular = randevular,
            ToplamSeans = randevular.Count,
            TamamlananSeans = randevular.Count(r => r.RandevuDurumu == Models.Enums.RandevuDurumu.Geldi),
            ToplamGelir = randevular.Sum(r => r.Ucret ?? 0)
        };
    }

    /// <summary>
    /// 💰 Finansal rapor verilerini getir
    /// </summary>
    private async Task<FinansalRaporViewModel> GetFinansalRaporDataAsync(DateTime? baslangicTarihi, DateTime? bitisTarihi, int? terapistId)
    {
        var baslangic = baslangicTarihi ?? DateTime.Today.AddDays(-30);
        var bitis = bitisTarihi ?? DateTime.Today;

        var query = _context.Randevular
            .Where(r => r.AktifMi && r.Baslangic >= baslangic && r.Baslangic <= bitis);

            if (terapistId.HasValue)
            query = query.Where(r => r.TerapistId == terapistId);

        var randevular = await query
            .Include(r => r.Danisan)
            .Include(r => r.Terapist)
                .ToListAsync();

        return new FinansalRaporViewModel
        {
            BaslangicTarihi = baslangic,
            BitisTarihi = bitis,
            Randevular = randevular,
            ToplamGelir = randevular.Sum(r => r.Ucret ?? 0),
            OdemeAlinan = randevular.Where(r => r.OdemeAlindi).Sum(r => r.Ucret ?? 0),
            BekleyenOdeme = randevular.Where(r => !r.OdemeAlindi).Sum(r => r.Ucret ?? 0)
        };
    }

    /// <summary>
    /// 📊 Dashboard verilerini Excel olarak export et
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> ExportDashboardExcel()
    {
        try
        {
            var dashboardData = await GetDashboardDataAsync();
            
            // Excel export için basit CSV formatında döndür
            var csv = $"Dashboard Raporu,{DateTime.Now:dd.MM.yyyy HH:mm}\n";
            csv += $"Toplam Danışan,{dashboardData.ToplamDanisan}\n";
            csv += $"Toplam Terapist,{dashboardData.ToplamTerapist}\n";
            csv += $"Bugünkü Randevu,{dashboardData.BugunkuRandevu}\n";
            csv += $"Bu Ay Randevu,{dashboardData.BuAyRandevu}\n";
            csv += $"Bu Ay Gelir,{dashboardData.BuAyGelir}\n";
            csv += $"Bu Hafta Randevu,{dashboardData.BuHaftaRandevu}\n";
            csv += $"Bu Hafta Gelir,{dashboardData.BuHaftaGelir}\n";
            csv += $"Aktif Danışan,{dashboardData.AktifDanisan}\n";
            csv += $"Yeni Danışan Bu Ay,{dashboardData.YeniDanisanBuAy}\n";
            csv += $"Tamamlanan Randevu Bu Ay,{dashboardData.TamamlananRandevuBuAy}\n";
            csv += $"Ortalama Randevu Ücreti,{dashboardData.OrtalamaRandevuUcreti}\n";
            csv += $"Tahsilat Oranı,{dashboardData.TahsilatOrani}%\n";

            var bytes = System.Text.Encoding.UTF8.GetBytes(csv);
            return File(bytes, "text/csv", $"Dashboard_Raporu_{DateTime.Now:yyyyMMdd_HHmm}.csv");
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Dashboard Excel export hatası");
            return BadRequest("Export işlemi başarısız oldu.");
        }
    }

    /// <summary>
    /// 📈 Randevu raporunu Excel olarak export et
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> ExportRandevuExcel(DateTime? baslangicTarihi, DateTime? bitisTarihi, int? terapistId, RandevuDurumu? durum)
    {
        try
        {
            var raporData = await GetRandevuRaporDataAsync(baslangicTarihi, bitisTarihi, terapistId, durum);
            
            var csv = $"Randevu Raporu,{raporData.BaslangicTarihi:dd.MM.yyyy} - {raporData.BitisTarihi:dd.MM.yyyy}\n";
            csv += $"Tarih,Saat,Danışan,Terapist,Durum,Ücret,Ödeme Durumu\n";
            
            foreach (var randevu in raporData.Randevular)
            {
                csv += $"{randevu.Baslangic:dd.MM.yyyy},{randevu.Baslangic:HH:mm}-{randevu.Bitis:HH:mm},{randevu.Danisan?.AdSoyad},{randevu.Terapist?.AdSoyad},{randevu.RandevuDurumu},{randevu.Ucret},{randevu.OdemeAlindi}\n";
            }

            var bytes = System.Text.Encoding.UTF8.GetBytes(csv);
            return File(bytes, "text/csv", $"Randevu_Raporu_{DateTime.Now:yyyyMMdd_HHmm}.csv");
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Randevu Excel export hatası");
            return BadRequest("Export işlemi başarısız oldu.");
        }
    }

    /// <summary>
    /// 👥 Danışan raporunu Excel olarak export et
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> ExportDanisanExcel(DateTime? baslangicTarihi, DateTime? bitisTarihi, bool? aktifMi)
    {
        try
        {
            var raporData = await GetDanisanRaporDataAsync(baslangicTarihi, bitisTarihi, aktifMi);
            
            var csv = $"Danışan Raporu,{raporData.BaslangicTarihi:dd.MM.yyyy} - {raporData.BitisTarihi:dd.MM.yyyy}\n";
            csv += $"Ad Soyad,Telefon,E-posta,Doğum Tarihi,Durum,Kayıt Tarihi,Son Randevu\n";
            
            foreach (var danisan in raporData.Danisanlar)
            {
                csv += $"{danisan.AdSoyad},{danisan.Telefon},{danisan.Email},{danisan.DogumTarihi:dd.MM.yyyy},{danisan.AktifMi},{danisan.OlusturmaTarihi:dd.MM.yyyy},-\n";
            }

            var bytes = System.Text.Encoding.UTF8.GetBytes(csv);
            return File(bytes, "text/csv", $"Danisan_Raporu_{DateTime.Now:yyyyMMdd_HHmm}.csv");
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Danışan Excel export hatası");
            return BadRequest("Export işlemi başarısız oldu.");
        }
    }

    /// <summary>
    /// 💰 Finansal raporu Excel olarak export et
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> ExportFinansalExcel(DateTime? baslangicTarihi, DateTime? bitisTarihi, int? terapistId)
    {
        try
        {
            var raporData = await GetFinansalRaporDataAsync(baslangicTarihi, bitisTarihi, terapistId);
            
            var csv = $"Finansal Rapor,{raporData.BaslangicTarihi:dd.MM.yyyy} - {raporData.BitisTarihi:dd.MM.yyyy}\n";
            csv += $"Tarih,Saat,Danışan,Terapist,Ücret,Ödeme Durumu,Ödeme Tarihi\n";
            
            foreach (var randevu in raporData.Randevular)
            {
                csv += $"{randevu.Baslangic:dd.MM.yyyy},{randevu.Baslangic:HH:mm}-{randevu.Bitis:HH:mm},{randevu.Danisan?.AdSoyad},{randevu.Terapist?.AdSoyad},{randevu.Ucret},{randevu.OdemeAlindi},{randevu.GuncellenmeTarihi:dd.MM.yyyy}\n";
            }

            var bytes = System.Text.Encoding.UTF8.GetBytes(csv);
            return File(bytes, "text/csv", $"Finansal_Rapor_{DateTime.Now:yyyyMMdd_HHmm}.csv");
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Finansal Excel export hatası");
            return BadRequest("Export işlemi başarısız oldu.");
        }
    }

    #endregion
}
