using Microsoft.EntityFrameworkCore;
using RehabilitasyonRandevuSistemi.Data;
using RehabilitasyonRandevuSistemi.Models;
using RehabilitasyonRandevuSistemi.Models.ViewModels;

namespace RehabilitasyonRandevuSistemi.Services;

/// <summary>
/// 📊 Gider Paneli Service - Business Logic
/// </summary>
public class GiderPaneliService : IGiderPaneliService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<GiderPaneliService> _logger;
    private readonly ICacheService _cacheService;

    public GiderPaneliService(
        ApplicationDbContext context,
        ILogger<GiderPaneliService> logger,
        ICacheService cacheService)
    {
        _context = context;
        _logger = logger;
        _cacheService = cacheService;
    }

    /// <summary>
    /// 🏠 Ana dashboard verilerini getir
    /// </summary>
    public async Task<GiderPaneliDashboardViewModel> GetDashboardDataAsync()
    {
        try
        {
            var cacheKey = "gider_paneli_dashboard";
            var cachedData = await _cacheService.GetAsync<GiderPaneliDashboardViewModel>(cacheKey);
            
            if (cachedData != null)
                return cachedData;

            var bugun = DateTime.Today;
            var buAy = new DateTime(bugun.Year, bugun.Month, 1);
            var gecenAy = buAy.AddMonths(-1);

            var viewModel = new GiderPaneliDashboardViewModel
            {
                // Bugünkü veriler
                BugunGelir = await GetGelirToplamiAsync(bugun, bugun),
                BugunGider = await GetGiderToplamiAsync(bugun, bugun),

                // Bu ayın verileri
                BuAyGelir = await GetGelirToplamiAsync(buAy, buAy.AddMonths(1).AddDays(-1)),
                BuAyGider = await GetGiderToplamiAsync(buAy, buAy.AddMonths(1).AddDays(-1)),

                // Geçen ayın verileri
                GecenAyGelir = await GetGelirToplamiAsync(gecenAy, buAy.AddDays(-1)),
                GecenAyGider = await GetGiderToplamiAsync(gecenAy, buAy.AddDays(-1)),

                // Ödenecek giderler
                OdenecekGider = await GetOdenecekGiderToplamiAsync(),

                // Trend verileri
                GunlukTrend = await GetTrendDataAsync(7),

                // Kategori dağılımları
                GelirKategorileri = await GetGelirKategoriDagilimiAsync(buAy, buAy.AddMonths(1).AddDays(-1)),
                GiderKategorileri = await GetGiderKategoriDagilimiAsync(buAy, buAy.AddMonths(1).AddDays(-1)),

                // Son işlemler
                SonGelirler = await GetSonGelirlerAsync(5),
                SonGiderler = await GetSonGiderlerAsync(5)
            };

            // Cache'e kaydet (5 dakika)
            await _cacheService.SetAsync(cacheKey, viewModel, TimeSpan.FromMinutes(5));

            return viewModel;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "GetDashboardDataAsync hatası");
            return new GiderPaneliDashboardViewModel(); // Boş model döndür
        }
    }

    /// <summary>
    /// 📈 Trend verilerini getir
    /// </summary>
    public async Task<List<GiderPaneliTrendViewModel>> GetTrendDataAsync(int gunSayisi = 30)
    {
        try
        {
            var cacheKey = $"gider_paneli_trend_{gunSayisi}";
            var cachedData = await _cacheService.GetAsync<List<GiderPaneliTrendViewModel>>(cacheKey);
            
            if (cachedData != null)
                return cachedData;

            var baslangic = DateTime.Today.AddDays(-gunSayisi + 1);
            var bitis = DateTime.Today;

            var trendData = new List<GiderPaneliTrendViewModel>();

            for (var tarih = baslangic; tarih <= bitis; tarih = tarih.AddDays(1))
            {
                var gelir = await GetGelirToplamiAsync(tarih, tarih);
                var gider = await GetGiderToplamiAsync(tarih, tarih);

                trendData.Add(new GiderPaneliTrendViewModel
                {
                    Tarih = tarih,
                    Gelir = gelir,
                    Gider = gider
                });
            }

            // Cache'e kaydet (10 dakika)
            await _cacheService.SetAsync(cacheKey, trendData, TimeSpan.FromMinutes(10));

            return trendData;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "GetTrendDataAsync hatası");
            return new List<GiderPaneliTrendViewModel>();
        }
    }

    /// <summary>
    /// 📊 Kategori dağılım verilerini getir
    /// </summary>
    public async Task<GiderPaneliKategoriViewModel> GetKategoriDataAsync(DateTime? baslangic = null, DateTime? bitis = null)
    {
        try
        {
            var baslangicTarih = baslangic ?? new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            var bitisTarih = bitis ?? DateTime.Today;

            var gelirKategorileri = await GetGelirKategoriDagilimiAsync(baslangicTarih, bitisTarih);
            var giderKategorileri = await GetGiderKategoriDagilimiAsync(baslangicTarih, bitisTarih);

            return new GiderPaneliKategoriViewModel
            {
                GelirKategorileri = gelirKategorileri,
                GiderKategorileri = giderKategorileri
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "GetKategoriDataAsync hatası");
            return new GiderPaneliKategoriViewModel();
        }
    }

    /// <summary>
    /// 📋 Son işlemleri getir
    /// </summary>
    public async Task<GiderPaneliSonIslemlerViewModel> GetSonIslemlerAsync(int adet = 10)
    {
        try
        {
            var sonGelirler = await GetSonGelirlerAsync(adet);
            var sonGiderler = await GetSonGiderlerAsync(adet);

            return new GiderPaneliSonIslemlerViewModel
            {
                SonGelirler = sonGelirler,
                SonGiderler = sonGiderler
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "GetSonIslemlerAsync hatası");
            return new GiderPaneliSonIslemlerViewModel();
        }
    }

    /// <summary>
    /// 📊 Aylık karşılaştırma verilerini getir
    /// </summary>
    public async Task<GiderPaneliKarsilastirmaViewModel> GetKarsilastirmaDataAsync()
    {
        try
        {
            var buAy = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            var gecenAy = buAy.AddMonths(-1);

            return new GiderPaneliKarsilastirmaViewModel
            {
                BuAyGelir = await GetGelirToplamiAsync(buAy, buAy.AddMonths(1).AddDays(-1)),
                BuAyGider = await GetGiderToplamiAsync(buAy, buAy.AddMonths(1).AddDays(-1)),
                GecenAyGelir = await GetGelirToplamiAsync(gecenAy, buAy.AddDays(-1)),
                GecenAyGider = await GetGiderToplamiAsync(gecenAy, buAy.AddDays(-1))
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "GetKarsilastirmaDataAsync hatası");
            return new GiderPaneliKarsilastirmaViewModel();
        }
    }


    #region Private Helper Methods

    /// <summary>
    /// 💰 Gelir toplamını hesapla (Sadece Randevu Gelirleri)
    /// </summary>
    private async Task<decimal> GetGelirToplamiAsync(DateTime baslangic, DateTime bitis)
    {
        // Sadece randevu gelirleri - manuel gelir kaldırıldı
        return await _context.Randevular
            .Where(r => r.AktifMi && r.Baslangic.Date >= baslangic && r.Baslangic.Date <= bitis && 
                       r.Ucret.HasValue && r.Ucret > 0 && r.RandevuDurumu == Models.Enums.RandevuDurumu.Geldi)
            .SumAsync(r => (decimal?)r.Ucret) ?? 0m;
    }

    /// <summary>
    /// 💸 Gider toplamını hesapla (Manuel + Otomatik Maaşlar)
    /// </summary>
    private async Task<decimal> GetGiderToplamiAsync(DateTime baslangic, DateTime bitis)
    {
        // Manuel giderler - sadece ödenen giderler
        var manuelGiderler = await _context.Giderler
            .Where(g => g.AktifMi && g.OdendiMi && g.Tarih >= baslangic && g.Tarih <= bitis)
            .SumAsync(g => (decimal?)g.Tutar) ?? 0m;

        // Otomatik terapist maaşları - sadece ödenen maaşlar
        var terapistMaaslari = await _context.TerapistMaaslar
            .Where(tm => tm.AktifMi && tm.OdendiMi && tm.OdemeTarihi >= baslangic && tm.OdemeTarihi <= bitis)
            .SumAsync(tm => (decimal?)tm.Miktar) ?? 0m;

        // Otomatik personel maaşları - sadece ödenen maaşlar
        var personelMaaslari = await _context.PersonelMaaslar
            .Where(pm => pm.AktifMi && pm.OdendiMi && pm.MaasTarihi >= baslangic && pm.MaasTarihi <= bitis)
            .SumAsync(pm => (decimal?)pm.MaasTutari) ?? 0m;

        return manuelGiderler + terapistMaaslari + personelMaaslari;
    }

    /// <summary>
    /// ⚠️ Ödenecek gider toplamını hesapla (Manuel + Otomatik Maaşlar)
    /// </summary>
    private async Task<decimal> GetOdenecekGiderToplamiAsync()
    {
        // Manuel ödenecek giderler
        var manuelOdenecekGiderler = await _context.Giderler
            .Where(g => g.AktifMi && !g.OdendiMi)
            .SumAsync(g => (decimal?)g.Tutar) ?? 0m;

        // Ödenecek terapist maaşları
        var odenecekTerapistMaaslari = await _context.TerapistMaaslar
            .Where(tm => tm.AktifMi && !tm.OdendiMi)
            .SumAsync(tm => (decimal?)tm.Miktar) ?? 0m;

        // Ödenecek personel maaşları
        var odenecekPersonelMaaslari = await _context.PersonelMaaslar
            .Where(pm => pm.AktifMi && !pm.OdendiMi)
            .SumAsync(pm => (decimal?)pm.MaasTutari) ?? 0m;

        return manuelOdenecekGiderler + odenecekTerapistMaaslari + odenecekPersonelMaaslari;
    }

    /// <summary>
    /// 📊 Gelir kategori dağılımını hesapla (Sadece Randevu Gelirleri)
    /// </summary>
    private async Task<List<GiderPaneliKategoriItemViewModel>> GetGelirKategoriDagilimiAsync(DateTime baslangic, DateTime bitis)
    {
        var toplamGelir = await GetGelirToplamiAsync(baslangic, bitis);
        var kategoriler = new List<GiderPaneliKategoriItemViewModel>();
        
        // Sadece randevu gelirleri - manuel gelir kategorileri kaldırıldı
        var randevuGelirleri = await _context.Randevular
            .Where(r => r.AktifMi && r.Baslangic.Date >= baslangic && r.Baslangic.Date <= bitis && 
                       r.Ucret.HasValue && r.Ucret > 0 && r.RandevuDurumu == Models.Enums.RandevuDurumu.Geldi)
            .SumAsync(r => (decimal?)r.Ucret) ?? 0m;

        if (randevuGelirleri > 0)
        {
            kategoriler.Add(new GiderPaneliKategoriItemViewModel
            {
                Kategori = "Randevu Geliri",
                Tutar = randevuGelirleri,
                Renk = "#28a745", // Sabit yeşil renk
                Yuzde = toplamGelir > 0 ? (randevuGelirleri / toplamGelir * 100) : 0
            });
        }

        return kategoriler.OrderByDescending(x => x.Tutar).ToList();
    }

    /// <summary>
    /// 📊 Gider kategori dağılımını hesapla (Manuel + Otomatik Maaşlar)
    /// </summary>
    private async Task<List<GiderPaneliKategoriItemViewModel>> GetGiderKategoriDagilimiAsync(DateTime baslangic, DateTime bitis)
    {
        var toplamGider = await GetGiderToplamiAsync(baslangic, bitis);
        var kategoriler = new List<GiderPaneliKategoriItemViewModel>();
        
        // Manuel gider kategorileri - sadece ödenen giderler
        var manuelKategoriler = await _context.Giderler
            .Include(g => g.GiderKategorisi)
            .Where(g => g.AktifMi && g.OdendiMi && g.Tarih >= baslangic && g.Tarih <= bitis && g.GiderKategorisi != null)
            .GroupBy(g => g.GiderKategorisi!.Ad)
            .Select(g => new GiderPaneliKategoriItemViewModel
            {
                Kategori = g.Key,
                Tutar = g.Sum(x => x.Tutar),
                Renk = g.First().GiderKategorisi!.RenkKodu ?? "#dc3545"
            })
            .ToListAsync();

        kategoriler.AddRange(manuelKategoriler);

        // Otomatik terapist maaşları - sadece ödenen maaşlar
        var terapistMaasKategori = await _context.GiderKategorileri
            .FirstOrDefaultAsync(k => k.Ad == "Terapist Maaşı");
        
        if (terapistMaasKategori != null)
        {
            var otomatikTerapistMaaslari = await _context.TerapistMaaslar
                .Where(tm => tm.AktifMi && tm.OdendiMi && tm.OdemeTarihi >= baslangic && tm.OdemeTarihi <= bitis)
                .SumAsync(tm => (decimal?)tm.Miktar) ?? 0m;

            if (otomatikTerapistMaaslari > 0)
            {
                var mevcutTerapistKategori = kategoriler.FirstOrDefault(k => k.Kategori == "Terapist Maaşı");
                if (mevcutTerapistKategori != null)
                {
                    mevcutTerapistKategori.Tutar += otomatikTerapistMaaslari;
                }
                else
                {
                    kategoriler.Add(new GiderPaneliKategoriItemViewModel
                    {
                        Kategori = "Terapist Maaşı",
                        Tutar = otomatikTerapistMaaslari,
                        Renk = terapistMaasKategori.RenkKodu ?? "#fd7e14"
                    });
                }
            }
        }

        // Otomatik personel maaşları - sadece ödenen maaşlar
        var personelMaasKategori = await _context.GiderKategorileri
            .FirstOrDefaultAsync(k => k.Ad == "Personel Maaşı");
        
        if (personelMaasKategori != null)
        {
            var otomatikPersonelMaaslari = await _context.PersonelMaaslar
                .Where(pm => pm.AktifMi && pm.OdendiMi && pm.MaasTarihi >= baslangic && pm.MaasTarihi <= bitis)
                .SumAsync(pm => (decimal?)pm.MaasTutari) ?? 0m;

            if (otomatikPersonelMaaslari > 0)
            {
                var mevcutPersonelKategori = kategoriler.FirstOrDefault(k => k.Kategori == "Personel Maaşı");
                if (mevcutPersonelKategori != null)
                {
                    mevcutPersonelKategori.Tutar += otomatikPersonelMaaslari;
                }
                else
                {
                    kategoriler.Add(new GiderPaneliKategoriItemViewModel
                    {
                        Kategori = "Personel Maaşı",
                        Tutar = otomatikPersonelMaaslari,
                        Renk = personelMaasKategori.RenkKodu ?? "#e83e8c"
                    });
                }
            }
        }

        // Yüzde hesapla ve sırala
        foreach (var kategori in kategoriler)
        {
            kategori.Yuzde = toplamGider > 0 ? (kategori.Tutar / toplamGider * 100) : 0;
        }

        return kategoriler.OrderByDescending(x => x.Tutar).ToList();
    }

    /// <summary>
    /// 📋 Son gelirleri getir (Sadece Randevu Gelirleri)
    /// </summary>
    private async Task<List<GiderPaneliSonIslemViewModel>> GetSonGelirlerAsync(int adet)
    {
        // Sadece randevu gelirleri - manuel gelir kaldırıldı
        return await _context.Randevular
            .Include(r => r.Danisan)
            .Include(r => r.UzmanlikAlaniKategorisi)
            .Where(r => r.AktifMi && r.Baslangic.Date >= DateTime.Today.AddDays(-7) && 
                       r.Ucret.HasValue && r.Ucret > 0 && r.RandevuDurumu == Models.Enums.RandevuDurumu.Geldi)
            .OrderByDescending(r => r.Baslangic)
            .Take(adet)
            .Select(r => new GiderPaneliSonIslemViewModel
            {
                Id = r.Id,
                Aciklama = $"Randevu #{r.Id} - {(r.Danisan != null ? r.Danisan.AdSoyad : "Bilinmiyor")} ({(r.UzmanlikAlaniKategorisi != null ? r.UzmanlikAlaniKategorisi.Ad : "")})",
                Tutar = r.Ucret!.Value,
                Tarih = r.Baslangic.Date,
                Kategori = "Randevu Geliri",
                Renk = "#28a745"
            })
            .ToListAsync();
    }

    /// <summary>
    /// 📋 Son giderleri getir (Manuel + Otomatik Maaşlar)
    /// </summary>
    private async Task<List<GiderPaneliSonIslemViewModel>> GetSonGiderlerAsync(int adet)
    {
        var sonIslemler = new List<GiderPaneliSonIslemViewModel>();
        
        // Manuel giderler - sadece ödenen giderler
        var manuelGiderler = await _context.Giderler
            .Include(g => g.GiderKategorisi)
            .Where(g => g.AktifMi && g.OdendiMi && g.GiderKategorisi != null)
            .OrderByDescending(g => g.OdemeTarihi ?? g.KayitTarihi)
            .Take(adet)
            .Select(g => new GiderPaneliSonIslemViewModel
            {
                Id = g.Id,
                Aciklama = g.Aciklama,
                Tutar = g.Tutar,
                Tarih = g.OdemeTarihi != null ? g.OdemeTarihi.Value : g.Tarih,
                Kategori = g.GiderKategorisi != null ? g.GiderKategorisi.Ad : "Bilinmeyen",
                Renk = g.GiderKategorisi != null && g.GiderKategorisi.RenkKodu != null ? g.GiderKategorisi.RenkKodu : "#dc3545",
                OdendiMi = g.OdendiMi
            })
            .ToListAsync();

        sonIslemler.AddRange(manuelGiderler);

        // Otomatik terapist maaşları (son 30 gün) - sadece ödenen maaşlar
        var sonTerapistMaaslari = await _context.TerapistMaaslar
            .Include(tm => tm.Terapist)
            .Where(tm => tm.AktifMi && tm.OdendiMi && tm.OdemeTarihi >= DateTime.Today.AddDays(-30))
            .OrderByDescending(tm => tm.OdemeTarihi)
            .Take(adet)
            .Select(tm => new GiderPaneliSonIslemViewModel
            {
                Id = tm.Id,
                Aciklama = $"Terapist Maaşı - {tm.Terapist.AdSoyad} ({tm.Donem})",
                Tutar = tm.Miktar,
                Tarih = tm.OdemeTarihi,
                Kategori = "Terapist Maaşı",
                Renk = "#fd7e14",
                OdendiMi = tm.OdendiMi
            })
            .ToListAsync();

        sonIslemler.AddRange(sonTerapistMaaslari);

        // Otomatik personel maaşları (son 30 gün) - sadece ödenen maaşlar
        var sonPersonelMaaslari = await _context.PersonelMaaslar
            .Include(pm => pm.Personel)
            .Where(pm => pm.AktifMi && pm.OdendiMi && pm.MaasTarihi >= DateTime.Today.AddDays(-30))
            .OrderByDescending(pm => pm.MaasTarihi)
            .Take(adet)
            .Select(pm => new GiderPaneliSonIslemViewModel
            {
                Id = pm.Id,
                Aciklama = $"Personel Maaşı - {pm.Personel.Ad} {pm.Personel.Soyad} ({pm.MaasDonemi})",
                Tutar = pm.MaasTutari,
                Tarih = pm.MaasTarihi,
                Kategori = "Personel Maaşı",
                Renk = "#e83e8c",
                OdendiMi = pm.OdendiMi
            })
            .ToListAsync();

        sonIslemler.AddRange(sonPersonelMaaslari);

        return sonIslemler
            .OrderByDescending(s => s.Tarih)
            .ThenByDescending(s => s.Id)
            .Take(adet)
            .ToList();
    }

    #endregion
}
