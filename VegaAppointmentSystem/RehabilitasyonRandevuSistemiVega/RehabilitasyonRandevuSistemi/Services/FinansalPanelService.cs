using Microsoft.EntityFrameworkCore;
using RehabilitasyonRandevuSistemi.Data;
using RehabilitasyonRandevuSistemi.Models.ViewModels;
using RehabilitasyonRandevuSistemi.Models.Common;
using RehabilitasyonRandevuSistemi.Services;

namespace RehabilitasyonRandevuSistemi.Services;

/// <summary>
/// 🏦 Hibrit Finansal Panel Service Implementation
/// Mevcut servisleri kullanarak kod tekrarı olmadan hibrit panel oluşturur
/// </summary>
public class FinansalPanelService : IFinansalPanelService
{
    private readonly IBakiyeService _bakiyeService;
    private readonly IOdemeService _odemeService;
    private readonly IGiderPaneliService _giderPaneliService;
    private readonly ICacheService _cacheService;
    private readonly ApplicationDbContext _context;
    private readonly ILogger<FinansalPanelService> _logger;

    public FinansalPanelService(
        IBakiyeService bakiyeService,
        IOdemeService odemeService,
        IGiderPaneliService giderPaneliService,
        ICacheService cacheService,
        ApplicationDbContext context,
        ILogger<FinansalPanelService> logger)
    {
        _bakiyeService = bakiyeService;
        _odemeService = odemeService;
        _giderPaneliService = giderPaneliService;
        _cacheService = cacheService;
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// 🏠 Ana dashboard verilerini getirir
    /// </summary>
    public async Task<FinansalPanelViewModel> GetDashboardDataAsync(int userId, FinansalFiltreViewModel? filtreler = null)
    {
        try
        {
            var cacheKey = $"finansal_panel_dashboard_{userId}_{filtreler?.BaslangicTarihi?.ToString("yyyyMMdd")}_{filtreler?.BitisTarihi?.ToString("yyyyMMdd")}";
            var cached = await _cacheService.GetAsync<FinansalPanelViewModel>(cacheKey);
            
            if (cached != null)
            {
                _logger.LogInformation("Dashboard verileri cache'den getirildi. UserId: {UserId}", userId);
                return cached;
            }

            _logger.LogInformation("Dashboard verileri hesaplanıyor. UserId: {UserId}", userId);

            // Mevcut servisleri kullanarak veri toplama - kod tekrarı YOK
            var ozetKartlari = await GetOzetKartlariAsync(userId);
            var cariOzetleri = await GetCariOzetleriAsync(userId, 1, 10, filtreler);
            var sonOdemeler = await GetSonOdemelerAsync(userId, 10, filtreler);
            var sonGiderler = await GetSonGiderlerAsync(userId, 10, filtreler);
            var trendVerileri = await GetTrendVerileriAsync(userId, 7);
            var kategoriDagilimi = await GetKategoriDagilimiAsync(userId, filtreler);

            var model = new FinansalPanelViewModel
            {
                OzetKartlari = ozetKartlari,
                CariOzetleri = cariOzetleri.Items,
                SonOdemeler = sonOdemeler,
                SonGiderler = sonGiderler,
                TrendVerileri = trendVerileri,
                KategoriDagilimi = kategoriDagilimi,
                Filtreler = filtreler ?? new FinansalFiltreViewModel(),
                TotalCount = cariOzetleri.TotalCount,
                CurrentPage = 1,
                PageSize = 10
            };

            // Cache'e kaydet (5 dakika)
            await _cacheService.SetAsync(cacheKey, model, TimeSpan.FromMinutes(5));

            _logger.LogInformation("Dashboard verileri başarıyla oluşturuldu. UserId: {UserId}", userId);
            return model;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Dashboard verileri getirilirken hata oluştu. UserId: {UserId}", userId);
            throw;
        }
    }

    /// <summary>
    /// 📊 Özet kartları verilerini getirir
    /// </summary>
    public async Task<OzetKartlariViewModel> GetOzetKartlariAsync(int userId)
    {
        try
        {
            var cacheKey = $"finansal_panel_ozet_kartlari_{userId}";
            var cached = await _cacheService.GetAsync<OzetKartlariViewModel>(cacheKey);
            
            if (cached != null)
            {
                return cached;
            }

            // Mevcut servisleri kullanarak hesaplama
            var tumCariOzetleri = await _bakiyeService.GetAllDanisanBakiyeAsync();
            var giderPaneliData = await _giderPaneliService.GetDashboardDataAsync();

            var model = new OzetKartlariViewModel
            {
                ToplamBakiye = tumCariOzetleri.Sum(c => c.Bakiye),
                ToplamBorc = tumCariOzetleri.Sum(c => c.ToplamBorc),
                ToplamOdeme = tumCariOzetleri.Sum(c => c.ToplamOdeme),
                BuAyGelir = giderPaneliData.BuAyGelir,
                BuAyGider = giderPaneliData.BuAyGider,
                BorcluDanisanSayisi = tumCariOzetleri.Count(c => c.Bakiye < 0),
                ToplamDanisanSayisi = tumCariOzetleri.Count,
                GelirDegisimi = giderPaneliData.GelirDegisim,
                GiderDegisimi = giderPaneliData.GiderDegisim
            };

            // Cache'e kaydet (5 dakika)
            await _cacheService.SetAsync(cacheKey, model, TimeSpan.FromMinutes(5));

            return model;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Özet kartları hesaplanırken hata oluştu. UserId: {UserId}", userId);
            throw;
        }
    }

    /// <summary>
    /// 👥 Cari hesaplar listesini getirir
    /// </summary>
    public async Task<(List<CariOzetViewModel> Items, int TotalCount)> GetCariOzetleriAsync(int userId, int page = 1, int pageSize = 20, FinansalFiltreViewModel? filtreler = null)
    {
        try
        {
            var cacheKey = $"finansal_panel_cari_{userId}_{page}_{pageSize}_{filtreler?.BakiyeDurumu}_{filtreler?.AramaTerimi}";
            var cached = await _cacheService.GetAsync<(List<CariOzetViewModel> Items, int TotalCount)>(cacheKey);
            
            if (cached.Items != null)
            {
                return cached;
            }

            // Mevcut servisi kullan
            var tumCariOzetleri = await _bakiyeService.GetAllDanisanBakiyeAsync();

            // Filtreleme
            var filtrelenmis = tumCariOzetleri.AsQueryable();

            if (filtreler != null)
            {
                if (!string.IsNullOrEmpty(filtreler.AramaTerimi))
                {
                    filtrelenmis = filtrelenmis.Where(c => c.AdSoyad.Contains(filtreler.AramaTerimi, StringComparison.OrdinalIgnoreCase));
                }

                if (!string.IsNullOrEmpty(filtreler.BakiyeDurumu))
                {
                    filtrelenmis = filtreler.BakiyeDurumu switch
                    {
                        "Borclu" => filtrelenmis.Where(c => c.Bakiye < 0),
                        "Alacakli" => filtrelenmis.Where(c => c.Bakiye > 0),
                        "Sifir" => filtrelenmis.Where(c => c.Bakiye == 0),
                        _ => filtrelenmis
                    };
                }
            }

            var totalCount = filtrelenmis.Count();
            var items = filtrelenmis
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            var result = (Items: items, TotalCount: totalCount);

            // Cache'e kaydet (2 dakika)
            await _cacheService.SetAsync(cacheKey, result, TimeSpan.FromMinutes(2));

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Cari hesaplar getirilirken hata oluştu. UserId: {UserId}", userId);
            throw;
        }
    }

    /// <summary>
    /// 💰 Son ödemeler listesini getirir
    /// </summary>
    public async Task<List<OdemeViewModel>> GetSonOdemelerAsync(int userId, int adet = 10, FinansalFiltreViewModel? filtreler = null)
    {
        try
        {
            var cacheKey = $"finansal_panel_son_odemeler_{userId}_{adet}_{filtreler?.BaslangicTarihi?.ToString("yyyyMMdd")}_{filtreler?.BitisTarihi?.ToString("yyyyMMdd")}";
            var cached = await _cacheService.GetAsync<List<OdemeViewModel>>(cacheKey);
            
            if (cached != null)
            {
                return cached;
            }

            // Mevcut servisi kullan
            var tumOdemeler = await _odemeService.GetAllViewModelsAsync();

            // Filtreleme
            var filtrelenmis = tumOdemeler.AsQueryable();

            if (filtreler != null)
            {
                if (filtreler.BaslangicTarihi.HasValue)
                {
                    filtrelenmis = filtrelenmis.Where(o => o.Tarih >= filtreler.BaslangicTarihi.Value);
                }

                if (filtreler.BitisTarihi.HasValue)
                {
                    filtrelenmis = filtrelenmis.Where(o => o.Tarih <= filtreler.BitisTarihi.Value);
                }

                if (!string.IsNullOrEmpty(filtreler.OdemeDurumu))
                {
                    filtrelenmis = filtreler.OdemeDurumu switch
                    {
                        "Odendi" => filtrelenmis.Where(o => o.OdemeAlindi),
                        "Odenmedi" => filtrelenmis.Where(o => !o.OdemeAlindi),
                        _ => filtrelenmis
                    };
                }
            }

            var sonOdemeler = filtrelenmis
                .OrderByDescending(o => o.Tarih)
                .Take(adet)
                .ToList();

            // Cache'e kaydet (2 dakika)
            await _cacheService.SetAsync(cacheKey, sonOdemeler, TimeSpan.FromMinutes(2));

            return sonOdemeler;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Son ödemeler getirilirken hata oluştu. UserId: {UserId}", userId);
            throw;
        }
    }

    /// <summary>
    /// 💸 Son giderler listesini getirir
    /// </summary>
    public async Task<List<GiderPaneliSonIslemViewModel>> GetSonGiderlerAsync(int userId, int adet = 10, FinansalFiltreViewModel? filtreler = null)
    {
        try
        {
            var cacheKey = $"finansal_panel_son_giderler_{userId}_{adet}";
            var cached = await _cacheService.GetAsync<List<GiderPaneliSonIslemViewModel>>(cacheKey);
            
            if (cached != null)
            {
                return cached;
            }

            // Mevcut servisi kullan
            var sonIslemler = await _giderPaneliService.GetSonIslemlerAsync(adet);
            var sonGiderler = sonIslemler.SonGiderler;

            // Cache'e kaydet (2 dakika)
            await _cacheService.SetAsync(cacheKey, sonGiderler, TimeSpan.FromMinutes(2));

            return sonGiderler;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Son giderler getirilirken hata oluştu. UserId: {UserId}", userId);
            throw;
        }
    }



    /// <summary>
    /// 🔄 Dashboard verilerini yeniler
    /// </summary>
    public async Task<bool> RefreshDashboardAsync(int userId)
    {
        try
        {
            // Cache'i temizle
            var cacheKeys = new[]
            {
                $"finansal_panel_dashboard_{userId}",
                $"finansal_panel_ozet_kartlari_{userId}",
                $"finansal_panel_cari_{userId}",
                $"finansal_panel_son_odemeler_{userId}",
                $"finansal_panel_son_giderler_{userId}",
                $"finansal_panel_trend_{userId}",
                $"finansal_panel_kategori_{userId}"
            };

            foreach (var key in cacheKeys)
            {
                await _cacheService.RemoveAsync(key);
            }

            _logger.LogInformation("Dashboard cache temizlendi. UserId: {UserId}", userId);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Dashboard cache temizlenirken hata oluştu. UserId: {UserId}", userId);
            return false;
        }
    }

    /// <summary>
    /// 📊 Finansal özet raporu getirir
    /// </summary>
    public async Task<FinansalPanelViewModel> GetFinansalOzetRaporuAsync(int userId, DateTime baslangic, DateTime bitis)
    {
        try
        {
            var filtreler = new FinansalFiltreViewModel
            {
                BaslangicTarihi = baslangic,
                BitisTarihi = bitis
            };

            return await GetDashboardDataAsync(userId, filtreler);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Finansal özet raporu getirilirken hata oluştu. UserId: {UserId}", userId);
            throw;
        }
    }

    /// <summary>
    /// 📈 Trend verilerini getirir
    /// </summary>
    public async Task<List<FinansalTrendViewModel>> GetTrendVerileriAsync(int userId, int gunSayisi = 7)
    {
        try
        {
            var cacheKey = $"finansal_panel_trend_{userId}_{gunSayisi}";
            var cached = await _cacheService.GetAsync<List<FinansalTrendViewModel>>(cacheKey);
            
            if (cached != null)
            {
                return cached;
            }

            var baslangicTarihi = DateTime.Today.AddDays(-gunSayisi);
            var trendVerileri = new List<FinansalTrendViewModel>();

            for (int i = 0; i < gunSayisi; i++)
            {
                var tarih = baslangicTarihi.AddDays(i);
                
                // Günlük gelir hesaplama (sadece randevu gelirleri)
                var gunlukGelir = await _context.Randevular
                    .Where(r => r.AktifMi && r.Baslangic.Date == tarih.Date && 
                               r.Ucret.HasValue && r.Ucret > 0 && r.RandevuDurumu == Models.Enums.RandevuDurumu.Geldi)
                    .SumAsync(r => r.Ucret ?? 0);

                // Günlük gider hesaplama
                var gunlukGider = await _context.Giderler
                    .Where(g => g.AktifMi && g.Tarih.Date == tarih.Date)
                    .SumAsync(g => g.Tutar);

                trendVerileri.Add(new FinansalTrendViewModel
                {
                    Tarih = tarih,
                    Gelir = gunlukGelir,
                    Gider = gunlukGider,
                    NetKar = gunlukGelir - gunlukGider
                });
            }

            // Cache'e kaydet (10 dakika)
            await _cacheService.SetAsync(cacheKey, trendVerileri, TimeSpan.FromMinutes(10));

            return trendVerileri;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Trend verileri getirilirken hata oluştu. UserId: {UserId}", userId);
            throw;
        }
    }

    /// <summary>
    /// 📋 Cari özetlerini getirir (sayfalama ile)
    /// </summary>
    public async Task<PagedResult<CariOzetViewModel>> GetCariOzetleriAsync(int userId, int page = 1, int pageSize = 20, string? filter = null)
    {
        try
        {
            var cacheKey = $"finansal_panel_cari_{userId}_{page}_{pageSize}_{filter}";
            var cached = await _cacheService.GetAsync<PagedResult<CariOzetViewModel>>(cacheKey);
            
            if (cached != null)
            {
                return cached;
            }

            // Tüm danışanları getir
            var danisanlar = _context.Danisanlar
                .Where(d => d.AktifMi)
                .AsQueryable();

            // Filtre uygula
            if (!string.IsNullOrEmpty(filter))
            {
                danisanlar = danisanlar.Where(d => d.AdSoyad.Contains(filter));
            }

            var totalCount = await danisanlar.CountAsync();
            var items = await danisanlar
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var cariOzetleri = new List<CariOzetViewModel>();

            foreach (var danisan in items)
            {
                var bakiye = await _bakiyeService.GetDanisanBakiyeAsync(danisan.Id);
                
                cariOzetleri.Add(new CariOzetViewModel
                {
                    DanisanId = danisan.Id,
                    AdSoyad = danisan.AdSoyad,
                    Telefon = danisan.Telefon,
                    Email = danisan.Email,
                    ToplamBorc = bakiye.ToplamBorc,
                    ToplamOdeme = bakiye.ToplamOdeme,
                    Bakiye = bakiye.Bakiye,
                    TerapistAdi = "Atanmamış" // TODO: Terapist bilgisini ekle
                });
            }

            var result = new PagedResult<CariOzetViewModel>
            {
                Items = cariOzetleri,
                TotalCount = totalCount,
                CurrentPage = page,
                PageSize = pageSize
            };

            // Cache'e kaydet (2 dakika)
            await _cacheService.SetAsync(cacheKey, result, TimeSpan.FromMinutes(2));

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Cari özetleri getirilirken hata oluştu. UserId: {UserId}", userId);
            throw;
        }
    }

    /// <summary>
    /// 💰 Son ödemeleri getirir (sayfalama ile)
    /// </summary>
    public async Task<PagedResult<OdemeViewModel>> GetSonOdemelerPagedAsync(int userId, int page = 1, int pageSize = 20, DateTime? baslangic = null, DateTime? bitis = null)
    {
        try
        {
            var cacheKey = $"finansal_panel_odeme_{userId}_{page}_{pageSize}_{baslangic?.ToString("yyyyMMdd")}_{bitis?.ToString("yyyyMMdd")}";
            var cached = await _cacheService.GetAsync<PagedResult<OdemeViewModel>>(cacheKey);
            
            if (cached != null)
            {
                return cached;
            }

            var query = _context.Odemeler
                .Include(o => o.Danisan)
                .Where(o => o.AktifMi)
                .AsQueryable();

            // Tarih filtresi
            if (baslangic.HasValue)
                query = query.Where(o => o.Tarih >= baslangic.Value);
            if (bitis.HasValue)
                query = query.Where(o => o.Tarih <= bitis.Value);

            var totalCount = await query.CountAsync();
            var items = await query
                .OrderByDescending(o => o.Tarih)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(o => new OdemeViewModel
                {
                    Id = o.Id,
                    DanisanAdSoyad = o.Danisan.AdSoyad,
                    Tutar = o.Tutar,
                    Tarih = o.Tarih,
                    Aciklama = o.Aciklama,
                })
                .ToListAsync();

            var result = new PagedResult<OdemeViewModel>
            {
                Items = items,
                TotalCount = totalCount,
                CurrentPage = page,
                PageSize = pageSize
            };

            // Cache'e kaydet (2 dakika)
            await _cacheService.SetAsync(cacheKey, result, TimeSpan.FromMinutes(2));

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Son ödemeler getirilirken hata oluştu. UserId: {UserId}", userId);
            throw;
        }
    }

    /// <summary>
    /// 🎨 Rastgele renk üretir
    /// </summary>
    private string GetRandomColor()
    {
        var colors = new[]
        {
            "#4A90E2", "#7B68EE", "#50C878", "#FF6B6B", "#4ECDC4",
            "#45B7D1", "#96CEB4", "#FFEAA7", "#DDA0DD", "#98D8C8",
            "#F7DC6F", "#BB8FCE", "#85C1E9", "#F8C471", "#82E0AA"
        };
        return colors[new Random().Next(colors.Length)];
    }

    /// <summary>
    /// 📊 Kategori dağılımını getirir
    /// </summary>
    public async Task<FinansalKategoriViewModel> GetKategoriDagilimiAsync(int userId, FinansalFiltreViewModel? filtreler = null)
    {
        try
        {
            var cacheKey = $"finansal_panel_kategori_{userId}_{filtreler?.BaslangicTarihi?.ToString("yyyyMMdd")}_{filtreler?.BitisTarihi?.ToString("yyyyMMdd")}";
            var cached = await _cacheService.GetAsync<FinansalKategoriViewModel>(cacheKey);
            
            if (cached != null)
            {
                return cached;
            }

            var baslangicTarihi = filtreler?.BaslangicTarihi ?? DateTime.Today.AddMonths(-1);
            var bitisTarihi = filtreler?.BitisTarihi ?? DateTime.Today;

            // Randevu gelirleri (sadece randevu gelirleri)
            var randevuGelirleri = await _context.Randevular
                .Where(r => r.AktifMi && r.Baslangic.Date >= baslangicTarihi && r.Baslangic.Date <= bitisTarihi && 
                           r.Ucret.HasValue && r.Ucret > 0 && r.RandevuDurumu == Models.Enums.RandevuDurumu.Geldi)
                .SumAsync(r => r.Ucret ?? 0);

            var gelirKategorileri = new List<FinansalKategoriItemViewModel>();
            if (randevuGelirleri > 0)
            {
                gelirKategorileri.Add(new FinansalKategoriItemViewModel
                {
                    Kategori = "Randevu Geliri",
                    Tutar = randevuGelirleri,
                    Renk = "#28a745"
                });
            }

            // Gider kategorileri
            var giderKategorileri = await _context.Giderler
                .Include(g => g.GiderKategorisi)
                .Where(g => g.AktifMi && g.Tarih >= baslangicTarihi && g.Tarih <= bitisTarihi)
                .GroupBy(g => g.GiderKategorisi != null ? g.GiderKategorisi.Ad : "Bilinmeyen")
                .Select(g => new FinansalKategoriItemViewModel
                {
                    Kategori = g.Key,
                    Tutar = g.Sum(x => x.Tutar),
                    Renk = GetRandomColor()
                })
                .ToListAsync();

            var model = new FinansalKategoriViewModel
            {
                GelirKategorileri = gelirKategorileri,
                GiderKategorileri = giderKategorileri
            };

            // Cache'e kaydet (10 dakika)
            await _cacheService.SetAsync(cacheKey, model, TimeSpan.FromMinutes(10));

            return model;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Kategori dağılımı getirilirken hata oluştu. UserId: {UserId}", userId);
            throw;
        }
    }


    /// <summary>
    /// 💰 Hızlı ödeme ekleme
    /// </summary>
    public async Task<(bool Basarili, string Mesaj)> HizliOdemeEkleAsync(OdemeViewModel odeme, int userId)
    {
        try
        {
            var result = await _odemeService.AddViewModelAsync(odeme, userId);
            
            if (result)
            {
                // Cache'i temizle
                await RefreshDashboardAsync(userId);
                return (true, "Ödeme başarıyla eklendi.");
            }
            
            return (false, "Ödeme eklenirken hata oluştu.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Hızlı ödeme eklenirken hata oluştu. UserId: {UserId}", userId);
            return (false, "Ödeme eklenirken hata oluştu: " + ex.Message);
        }
    }

    /// <summary>
    /// 📊 Borçlu danışanlar listesi
    /// </summary>
    public async Task<List<CariOzetViewModel>> GetBorcluDanisanlarAsync(int userId, decimal minBorc = 0)
    {
        try
        {
            var tumCariOzetleri = await _bakiyeService.GetAllDanisanBakiyeAsync();
            
            return tumCariOzetleri
                .Where(c => c.Bakiye < -minBorc)
                .OrderBy(c => c.Bakiye)
                .ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Borçlu danışanlar getirilirken hata oluştu. UserId: {UserId}", userId);
            throw;
        }
    }

    /// <summary>
    /// 📈 Performans metrikleri
    /// </summary>
    public async Task<Dictionary<string, object>> GetPerformansMetrikleriAsync(int userId)
    {
        try
        {
            var ozetKartlari = await GetOzetKartlariAsync(userId);
            var borcluDanisanlar = await GetBorcluDanisanlarAsync(userId);

            return new Dictionary<string, object>
            {
                ["ToplamBakiye"] = ozetKartlari.ToplamBakiye,
                ["ToplamBorc"] = ozetKartlari.ToplamBorc,
                ["ToplamOdeme"] = ozetKartlari.ToplamOdeme,
                ["NetKar"] = ozetKartlari.NetKar,
                ["BorcluDanisanSayisi"] = ozetKartlari.BorcluDanisanSayisi,
                ["ToplamDanisanSayisi"] = ozetKartlari.ToplamDanisanSayisi,
                ["BorcluOrani"] = ozetKartlari.BorcluOrani,
                ["GelirDegisimi"] = ozetKartlari.GelirDegisimi,
                ["GiderDegisimi"] = ozetKartlari.GiderDegisimi,
                ["EnBorcluDanisan"] = borcluDanisanlar.FirstOrDefault()?.AdSoyad ?? "Yok",
                ["EnBorcluTutar"] = borcluDanisanlar.FirstOrDefault()?.Bakiye ?? 0
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Performans metrikleri getirilirken hata oluştu. UserId: {UserId}", userId);
            throw;
        }
    }
}
