using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using RehabilitasyonRandevuSistemi.Models.ViewModels;
using RehabilitasyonRandevuSistemi.Models;
using RehabilitasyonRandevuSistemi.Data;
using RehabilitasyonRandevuSistemi.Services;
using RehabilitasyonRandevuSistemi.Models.Enums;

namespace RehabilitasyonRandevuSistemi.Controllers;

/// <summary>
/// 🧠 Duyusal İşlem Test Controller - 3-10 yaş duyusal işleme değerlendirmesi
/// </summary>
[Authorize(Roles = "Terapist,Admin")]
public class DuyusalIslemTestController : BaseController
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<DuyusalIslemTestController> _logger;

    public DuyusalIslemTestController(
        ApplicationDbContext context,
        ILogger<DuyusalIslemTestController> logger) : base(logger)
    {
        _context = context;
        _logger = logger;
    }

    #region Ana Sayfalar

    /// <summary>
    /// 📋 Test listesi sayfası
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        try
        {
            var testler = await _context.DuyusalIslemTestleri
                .Include(t => t.Danisan)
                .Include(t => t.Terapist)
                .Where(t => t.AktifMi)
                .OrderByDescending(t => t.TestTarihi)
                .Select(t => new DuyusalIslemTestViewModel
                {
                    Id = t.Id,
                    DanisanId = t.DanisanId,
                    TerapistId = t.TerapistId,
                    TestTarihi = t.TestTarihi,
                    YasYil = t.YasYil,
                    Notlar = t.Notlar,
                    Degerlendirmeler = t.Degerlendirmeler,
                    DanisanAdi = t.Danisan.AdSoyad,
                    TerapistAdi = t.Terapist.AdSoyad,
                    DanisanYasi = $"{t.YasYil} yaş"
                })
                .ToListAsync();

            return View(testler);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Duyusal işlem test listesi yüklenirken hata oluştu");
            TempData["ErrorMessage"] = "Test listesi yüklenirken bir hata oluştu.";
            return View(new List<DuyusalIslemTestViewModel>());
        }
    }

    #endregion

    #region Test İşlemleri

    /// <summary>
    /// ➕ Yeni test ekleme sayfası
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> TestEkle()
    {
        try
        {
            var model = new DuyusalIslemTestViewModel();
            await DropdownVerileriniHazirlaAsync();
            
            return View(model);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Duyusal işlem test ekleme sayfası yüklenirken hata oluştu");
            TempData["ErrorMessage"] = "Test ekleme sayfası yüklenirken bir hata oluştu.";
            return RedirectToAction(nameof(Index));
        }
    }

    /// <summary>
    /// 💾 Yeni test kaydetme
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> TestEkle(DuyusalIslemTestViewModel model)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                await DropdownVerileriniHazirlaAsync();
                return View(model);
            }

            var test = new DuyusalIslemTesti
            {
                DanisanId = model.DanisanId,
                TerapistId = model.TerapistId,
                TestTarihi = model.TestTarihi,
                YasYil = model.YasYil,
                Notlar = model.Notlar,
                Degerlendirmeler = model.Degerlendirmeler,
                
                // MODÜLASYON
                DuyusalGirdiArama = model.DuyusalGirdiArama,
                DuygusalTepki = model.DuygusalTepki,
                DusukEnduransTonus = model.DusukEnduransTonus,
                OralDuyusalHassasiyet = model.OralDuyusalHassasiyet,
                DikkatsizlikDagınıklık = model.DikkatsizlikDagınıklık,
                ZayifKayit = model.ZayifKayit,
                DuyuHassasiyeti = model.DuyuHassasiyeti,
                Hareketsiz = model.Hareketsiz,
                AlgisalInceMotor = model.AlgisalInceMotor,
                
                // DAVRANIŞSAL VE DUYGUSAL CEVAPLAR
                Kayit = model.Kayit,
                Arayis = model.Arayis,
                Hassasiyet = model.Hassasiyet,
                Kacinma = model.Kacinma,
                
                // DUYUSAL İŞLEM
                DuymaIslemi = model.DuymaIslemi,
                GormeIslemi = model.GormeIslemi,
                VestibulerIslem = model.VestibulerIslem,
                DokunmaIslem = model.DokunmaIslem,
                CokluDuyusalIslem = model.CokluDuyusalIslem,
                OralDuyusalIslem = model.OralDuyusalIslem,
                EnduransTonus = model.EnduransTonus,
                HareketVucutPozisyonu = model.HareketVucutPozisyonu,
                AktiviteSeviyesi = model.AktiviteSeviyesi,
                DuyusalGirdiDuzenleme = model.DuyusalGirdiDuzenleme,
                GorselGirdiDuzenleme = model.GorselGirdiDuzenleme,
                DuygusalSosyalCevaplar = model.DuygusalSosyalCevaplar,
                DuyusalIslemDavranissalSonuclar = model.DuyusalIslemDavranissalSonuclar,
                TepkiVermeEsigi = model.TepkiVermeEsigi
            };

            _context.DuyusalIslemTestleri.Add(test);
            await _context.SaveChangesAsync();
            
            TempData["SuccessMessage"] = "Duyusal işlem testi başarıyla kaydedildi.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Duyusal işlem test kaydedilirken hata oluştu");
            TempData["ErrorMessage"] = "Test kaydedilirken bir hata oluştu.";
            await DropdownVerileriniHazirlaAsync();
            return View(model);
        }
    }

    /// <summary>
    /// ✏️ Test düzenleme sayfası
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> TestDuzenle(int id)
    {
        try
        {
            var test = await _context.DuyusalIslemTestleri
                .Include(t => t.Danisan)
                .Include(t => t.Terapist)
                .FirstOrDefaultAsync(t => t.Id == id && t.AktifMi);

            if (test == null)
            {
                TempData["ErrorMessage"] = "Test bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            var model = new DuyusalIslemTestViewModel
            {
                Id = test.Id,
                DanisanId = test.DanisanId,
                TerapistId = test.TerapistId,
                TestTarihi = test.TestTarihi,
                YasYil = test.YasYil,
                Notlar = test.Notlar,
                Degerlendirmeler = test.Degerlendirmeler,
                
                // MODÜLASYON
                DuyusalGirdiArama = test.DuyusalGirdiArama,
                DuygusalTepki = test.DuygusalTepki,
                DusukEnduransTonus = test.DusukEnduransTonus,
                OralDuyusalHassasiyet = test.OralDuyusalHassasiyet,
                DikkatsizlikDagınıklık = test.DikkatsizlikDagınıklık,
                ZayifKayit = test.ZayifKayit,
                DuyuHassasiyeti = test.DuyuHassasiyeti,
                Hareketsiz = test.Hareketsiz,
                AlgisalInceMotor = test.AlgisalInceMotor,
                
                // DAVRANIŞSAL VE DUYGUSAL CEVAPLAR
                Kayit = test.Kayit,
                Arayis = test.Arayis,
                Hassasiyet = test.Hassasiyet,
                Kacinma = test.Kacinma,
                
                // DUYUSAL İŞLEM
                DuymaIslemi = test.DuymaIslemi,
                GormeIslemi = test.GormeIslemi,
                VestibulerIslem = test.VestibulerIslem,
                DokunmaIslem = test.DokunmaIslem,
                CokluDuyusalIslem = test.CokluDuyusalIslem,
                OralDuyusalIslem = test.OralDuyusalIslem,
                EnduransTonus = test.EnduransTonus,
                HareketVucutPozisyonu = test.HareketVucutPozisyonu,
                AktiviteSeviyesi = test.AktiviteSeviyesi,
                DuyusalGirdiDuzenleme = test.DuyusalGirdiDuzenleme,
                GorselGirdiDuzenleme = test.GorselGirdiDuzenleme,
                DuygusalSosyalCevaplar = test.DuygusalSosyalCevaplar,
                DuyusalIslemDavranissalSonuclar = test.DuyusalIslemDavranissalSonuclar,
                TepkiVermeEsigi = test.TepkiVermeEsigi,
                
                DanisanAdi = test.Danisan.AdSoyad,
                TerapistAdi = test.Terapist.AdSoyad,
                DanisanYasi = $"{test.YasYil} yaş"
            };

            await DropdownVerileriniHazirlaAsync();
            return View(model);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Duyusal işlem test düzenleme sayfası yüklenirken hata oluştu. ID: {Id}", id);
            TempData["ErrorMessage"] = "Test düzenleme sayfası yüklenirken bir hata oluştu.";
            return RedirectToAction(nameof(Index));
        }
    }

    /// <summary>
    /// 💾 Test güncelleme
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> TestDuzenle(int id, DuyusalIslemTestViewModel model)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                await DropdownVerileriniHazirlaAsync();
                return View(model);
            }

            var test = await _context.DuyusalIslemTestleri
                .FirstOrDefaultAsync(t => t.Id == id && t.AktifMi);

            if (test == null)
            {
                TempData["ErrorMessage"] = "Test bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            // Güncelleme
            test.DanisanId = model.DanisanId;
            test.TerapistId = model.TerapistId;
            test.TestTarihi = model.TestTarihi;
            test.YasYil = model.YasYil;
            test.Notlar = model.Notlar;
            test.Degerlendirmeler = model.Degerlendirmeler;
            
            // MODÜLASYON
            test.DuyusalGirdiArama = model.DuyusalGirdiArama;
            test.DuygusalTepki = model.DuygusalTepki;
            test.DusukEnduransTonus = model.DusukEnduransTonus;
            test.OralDuyusalHassasiyet = model.OralDuyusalHassasiyet;
            test.DikkatsizlikDagınıklık = model.DikkatsizlikDagınıklık;
            test.ZayifKayit = model.ZayifKayit;
            test.DuyuHassasiyeti = model.DuyuHassasiyeti;
            test.Hareketsiz = model.Hareketsiz;
            test.AlgisalInceMotor = model.AlgisalInceMotor;
            
            // DAVRANIŞSAL VE DUYGUSAL CEVAPLAR
            test.Kayit = model.Kayit;
            test.Arayis = model.Arayis;
            test.Hassasiyet = model.Hassasiyet;
            test.Kacinma = model.Kacinma;
            
            // DUYUSAL İŞLEM
            test.DuymaIslemi = model.DuymaIslemi;
            test.GormeIslemi = model.GormeIslemi;
            test.VestibulerIslem = model.VestibulerIslem;
            test.DokunmaIslem = model.DokunmaIslem;
            test.CokluDuyusalIslem = model.CokluDuyusalIslem;
            test.OralDuyusalIslem = model.OralDuyusalIslem;
            test.EnduransTonus = model.EnduransTonus;
            test.HareketVucutPozisyonu = model.HareketVucutPozisyonu;
            test.AktiviteSeviyesi = model.AktiviteSeviyesi;
            test.DuyusalGirdiDuzenleme = model.DuyusalGirdiDuzenleme;
            test.GorselGirdiDuzenleme = model.GorselGirdiDuzenleme;
            test.DuygusalSosyalCevaplar = model.DuygusalSosyalCevaplar;
            test.DuyusalIslemDavranissalSonuclar = model.DuyusalIslemDavranissalSonuclar;
            test.TepkiVermeEsigi = model.TepkiVermeEsigi;
            
            test.GuncellenmeTarihi = DateTime.Now;

            await _context.SaveChangesAsync();
            
            TempData["SuccessMessage"] = "Duyusal işlem testi başarıyla güncellendi.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Duyusal işlem test güncellenirken hata oluştu. ID: {Id}", id);
            TempData["ErrorMessage"] = "Test güncellenirken bir hata oluştu.";
            await DropdownVerileriniHazirlaAsync();
            return View(model);
        }
    }

    /// <summary>
    /// 🗑️ Test silme
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> TestSil(int id)
    {
        try
        {
            var test = await _context.DuyusalIslemTestleri
                .FirstOrDefaultAsync(t => t.Id == id && t.AktifMi);

            if (test == null)
            {
                TempData["ErrorMessage"] = "Test bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            test.AktifMi = false;
            test.GuncellenmeTarihi = DateTime.Now;

            await _context.SaveChangesAsync();
            
            TempData["SuccessMessage"] = "Duyusal işlem testi başarıyla silindi.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Duyusal işlem test silinirken hata oluştu. ID: {Id}", id);
            TempData["ErrorMessage"] = "Test silinirken bir hata oluştu.";
            return RedirectToAction(nameof(Index));
        }
    }

    /// <summary>
    /// 📊 Test analizi ve sonuçları
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> AnalizSonucu(int id)
    {
        try
        {
            var test = await _context.DuyusalIslemTestleri
                .Include(t => t.Danisan)
                .Include(t => t.Terapist)
                .FirstOrDefaultAsync(t => t.Id == id && t.AktifMi);

            if (test == null)
            {
                TempData["ErrorMessage"] = "Test bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            var analiz = new DuyusalIslemTestAnalizi
            {
                Test = test,
                ModulasyonAnalizi = ModulasyonAnaliziHesapla(test),
                DavranissalAnaliz = DavranissalAnalizHesapla(test),
                DuyusalIslemAnalizi = DuyusalIslemAnaliziHesapla(test)
            };

            return View(analiz);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Duyusal işlem test analizi yüklenirken hata oluştu. ID: {Id}", id);
            TempData["ErrorMessage"] = "Test analizi yüklenirken bir hata oluştu.";
            return RedirectToAction(nameof(Index));
        }
    }

    #endregion

    #region API Endpoints

    /// <summary>
    /// 🔄 Anlık kategori hesaplama API
    /// </summary>
    [HttpPost]
    public IActionResult CalculateCategory([FromBody] SkorHesaplamaRequest request)
    {
        try
        {
            var kategori = DuyusalIslemTestSkorHesaplama.SkorKategorisiniHesapla(request.FieldName, request.Score);
            var renk = DuyusalIslemTestSkorHesaplama.KategoriRenginiAl(kategori);
            var aciklama = DuyusalIslemTestSkorHesaplama.KategoriAciklamasiniAl(kategori);

            return Json(new { 
                category = kategori.ToString(), 
                color = renk,
                description = aciklama
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Kategori hesaplama hatası. Field: {Field}, Score: {Score}", request.FieldName, request.Score);
            return Json(new { error = "Kategori hesaplanamadı." });
        }
    }

    #endregion

    #region Yardımcı Metodlar

    private async Task DropdownVerileriniHazirlaAsync()
    {
        ViewBag.Danisanlar = await _context.Danisanlar
            .Where(d => d.AktifMi)
            .Select(d => new SelectListItem
            {
                Value = d.Id.ToString(),
                Text = d.AdSoyad
            })
            .ToListAsync();

        ViewBag.Terapistler = await _context.Terapistler
            .Where(t => t.AktifMi)
            .Select(t => new SelectListItem
            {
                Value = t.Id.ToString(),
                Text = t.AdSoyad
            })
            .ToListAsync();
    }

    private Dictionary<string, DuyusalIslemKategori> ModulasyonAnaliziHesapla(DuyusalIslemTesti test)
    {
        return new Dictionary<string, DuyusalIslemKategori>
        {
            { "DuyusalGirdiArama", DuyusalIslemTestSkorHesaplama.SkorKategorisiniHesapla("DuyusalGirdiArama", test.DuyusalGirdiArama) },
            { "DuygusalTepki", DuyusalIslemTestSkorHesaplama.SkorKategorisiniHesapla("DuygusalTepki", test.DuygusalTepki) },
            { "DusukEnduransTonus", DuyusalIslemTestSkorHesaplama.SkorKategorisiniHesapla("DusukEnduransTonus", test.DusukEnduransTonus) },
            { "OralDuyusalHassasiyet", DuyusalIslemTestSkorHesaplama.SkorKategorisiniHesapla("OralDuyusalHassasiyet", test.OralDuyusalHassasiyet) },
            { "DikkatsizlikDagınıklık", DuyusalIslemTestSkorHesaplama.SkorKategorisiniHesapla("DikkatsizlikDagınıklık", test.DikkatsizlikDagınıklık) },
            { "ZayifKayit", DuyusalIslemTestSkorHesaplama.SkorKategorisiniHesapla("ZayifKayit", test.ZayifKayit) },
            { "DuyuHassasiyeti", DuyusalIslemTestSkorHesaplama.SkorKategorisiniHesapla("DuyuHassasiyeti", test.DuyuHassasiyeti) },
            { "Hareketsiz", DuyusalIslemTestSkorHesaplama.SkorKategorisiniHesapla("Hareketsiz", test.Hareketsiz) },
            { "AlgisalInceMotor", DuyusalIslemTestSkorHesaplama.SkorKategorisiniHesapla("AlgisalInceMotor", test.AlgisalInceMotor) }
        };
    }

    private Dictionary<string, DuyusalIslemKategori> DavranissalAnalizHesapla(DuyusalIslemTesti test)
    {
        return new Dictionary<string, DuyusalIslemKategori>
        {
            { "Kayit", DuyusalIslemTestSkorHesaplama.SkorKategorisiniHesapla("Kayit", test.Kayit) },
            { "Arayis", DuyusalIslemTestSkorHesaplama.SkorKategorisiniHesapla("Arayis", test.Arayis) },
            { "Hassasiyet", DuyusalIslemTestSkorHesaplama.SkorKategorisiniHesapla("Hassasiyet", test.Hassasiyet) },
            { "Kacinma", DuyusalIslemTestSkorHesaplama.SkorKategorisiniHesapla("Kacinma", test.Kacinma) }
        };
    }

    private Dictionary<string, DuyusalIslemKategori> DuyusalIslemAnaliziHesapla(DuyusalIslemTesti test)
    {
        return new Dictionary<string, DuyusalIslemKategori>
        {
            { "DuymaIslemi", DuyusalIslemTestSkorHesaplama.SkorKategorisiniHesapla("DuymaIslemi", test.DuymaIslemi) },
            { "GormeIslemi", DuyusalIslemTestSkorHesaplama.SkorKategorisiniHesapla("GormeIslemi", test.GormeIslemi) },
            { "VestibulerIslem", DuyusalIslemTestSkorHesaplama.SkorKategorisiniHesapla("VestibulerIslem", test.VestibulerIslem) },
            { "DokunmaIslem", DuyusalIslemTestSkorHesaplama.SkorKategorisiniHesapla("DokunmaIslem", test.DokunmaIslem) },
            { "CokluDuyusalIslem", DuyusalIslemTestSkorHesaplama.SkorKategorisiniHesapla("CokluDuyusalIslem", test.CokluDuyusalIslem) },
            { "OralDuyusalIslem", DuyusalIslemTestSkorHesaplama.SkorKategorisiniHesapla("OralDuyusalIslem", test.OralDuyusalIslem) },
            { "EnduransTonus", DuyusalIslemTestSkorHesaplama.SkorKategorisiniHesapla("EnduransTonus", test.EnduransTonus) },
            { "HareketVucutPozisyonu", DuyusalIslemTestSkorHesaplama.SkorKategorisiniHesapla("HareketVucutPozisyonu", test.HareketVucutPozisyonu) },
            { "AktiviteSeviyesi", DuyusalIslemTestSkorHesaplama.SkorKategorisiniHesapla("AktiviteSeviyesi", test.AktiviteSeviyesi) },
            { "DuyusalGirdiDuzenleme", DuyusalIslemTestSkorHesaplama.SkorKategorisiniHesapla("DuyusalGirdiDuzenleme", test.DuyusalGirdiDuzenleme) },
            { "GorselGirdiDuzenleme", DuyusalIslemTestSkorHesaplama.SkorKategorisiniHesapla("GorselGirdiDuzenleme", test.GorselGirdiDuzenleme) },
            { "DuygusalSosyalCevaplar", DuyusalIslemTestSkorHesaplama.SkorKategorisiniHesapla("DuygusalSosyalCevaplar", test.DuygusalSosyalCevaplar) },
            { "DuyusalIslemDavranissalSonuclar", DuyusalIslemTestSkorHesaplama.SkorKategorisiniHesapla("DuyusalIslemDavranissalSonuclar", test.DuyusalIslemDavranissalSonuclar) },
            { "TepkiVermeEsigi", DuyusalIslemTestSkorHesaplama.SkorKategorisiniHesapla("TepkiVermeEsigi", test.TepkiVermeEsigi) }
        };
    }

    #endregion
}

/// <summary>
/// 📊 Skor hesaplama isteği
/// </summary>
public class SkorHesaplamaRequest
{
    public string FieldName { get; set; } = string.Empty;
    public int Score { get; set; }
}

/// <summary>
/// 📈 Duyusal İşlem Test Analizi
/// </summary>
public class DuyusalIslemTestAnalizi
{
    public DuyusalIslemTesti Test { get; set; } = null!;
    public Dictionary<string, DuyusalIslemKategori> ModulasyonAnalizi { get; set; } = new();
    public Dictionary<string, DuyusalIslemKategori> DavranissalAnaliz { get; set; } = new();
    public Dictionary<string, DuyusalIslemKategori> DuyusalIslemAnalizi { get; set; } = new();
}
