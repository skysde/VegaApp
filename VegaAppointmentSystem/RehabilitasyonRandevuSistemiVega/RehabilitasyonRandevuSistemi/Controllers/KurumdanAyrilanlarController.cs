using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RehabilitasyonRandevuSistemi.Data;
using RehabilitasyonRandevuSistemi.Models;
using RehabilitasyonRandevuSistemi.Models.ViewModels;
using RehabilitasyonRandevuSistemi.Services;

namespace RehabilitasyonRandevuSistemi.Controllers;

/// <summary>
/// 🚪 Kurumdan ayrılan danışan ve terapistleri tek sayfada gösteren controller - Basitleştirilmiş
/// </summary>
[Authorize(Roles = "Admin,Yetkili")]
public class KurumdanAyrilanlarController : BaseController
{
    private readonly ApplicationDbContext _context;

    public KurumdanAyrilanlarController(
        ApplicationDbContext context,
        ILogger<KurumdanAyrilanlarController> logger)
        : base(logger)
    {
        _context = context;
    }

    /// <summary>
    /// 🚪 Kurumdan ayrılan danışan ve terapistleri listeler - Basitleştirilmiş
    /// </summary>
    public async Task<IActionResult> Index(int page = 1, int pageSize = 20, string? searchTerm = null, string? tip = null)
    {
        try
        {
            // Danışan ayrılanları - Global filter'ı atla
            var danisanQuery = _context.Danisanlar
                .IgnoreQueryFilters()
                .Where(d => d.KurumdanAyrildiMi && !d.AktifMi);

            // Terapist ayrılanları - Global filter'ı atla
            var terapistQuery = _context.Terapistler
                .IgnoreQueryFilters()
                .Include(t => t.UzmanlikAlaniKategorisi)
                .Where(t => t.KurumdanAyrildiMi && !t.AktifMi);

            // Personel ayrılanları - Global filter'ı atla
            var personelQuery = _context.Personeller
                .IgnoreQueryFilters()
                .Where(p => p.KurumdanAyrildiMi && !p.AktifMi);

            // Arama filtresi
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                danisanQuery = danisanQuery.Where(d => 
                    d.AdSoyad.Contains(searchTerm) ||
                    (d.Telefon != null && d.Telefon.Contains(searchTerm)) ||
                    (d.Email != null && d.Email.Contains(searchTerm)));

                terapistQuery = terapistQuery.Where(t => 
                    t.AdSoyad.Contains(searchTerm) ||
                    (t.Telefon != null && t.Telefon.Contains(searchTerm)) ||
                    (t.Email != null && t.Email.Contains(searchTerm)));

                personelQuery = personelQuery.Where(p => 
                    (p.Ad + " " + p.Soyad).Contains(searchTerm) ||
                    (p.Telefon != null && p.Telefon.Contains(searchTerm)) ||
                    (p.Eposta != null && p.Eposta.Contains(searchTerm)));
            }

            // Tip filtresi
            List<KurumdanAyrilanViewModel> tumAyrilanlar = new List<KurumdanAyrilanViewModel>();
            
            if (string.IsNullOrEmpty(tip) || tip == "tum")
            {
                // Tüm ayrılanları getir
                var danisanlar = await danisanQuery.ToListAsync();
                var terapistler = await terapistQuery.ToListAsync();
                var personeller = await personelQuery.ToListAsync();
                
                Logger.LogInformation("KurumdanAyrilanlar: Danışan sayısı: {DanisanCount}, Terapist sayısı: {TerapistCount}, Personel sayısı: {PersonelCount}", 
                    danisanlar.Count, terapistler.Count, personeller.Count);

                tumAyrilanlar.AddRange(danisanlar.Select(d => new KurumdanAyrilanViewModel
                {
                    Id = d.Id,
                    AdSoyad = d.AdSoyad,
                    Tip = "Danışan",
                    Telefon = d.Telefon,
                    Email = d.Email,
                    AyrilmaTarihi = d.AyrilmaTarihi,
                    AyrilmaNedeni = d.AyrilmaNedeniKategorisi,
                    AyrilmaDetayi = d.AyrilmaDetayi,
                    EkBilgi = "",
                    EkBilgiLabel = ""
                }));

                tumAyrilanlar.AddRange(terapistler.Select(t => new KurumdanAyrilanViewModel
                {
                    Id = t.Id,
                    AdSoyad = t.AdSoyad,
                    Tip = "Terapist",
                    Telefon = t.Telefon,
                    Email = t.Email,
                    AyrilmaTarihi = t.AyrilmaTarihi,
                    AyrilmaNedeni = t.AyrilmaNedeniKategorisi,
                    AyrilmaDetayi = t.AyrilmaDetayi,
                    EkBilgi = t.UzmanlikAlaniKategorisi?.Ad ?? "Uzmanlık Belirtilmemiş",
                    EkBilgiLabel = "Uzmanlık Alanı"
                }));

                tumAyrilanlar.AddRange(personeller.Select(p => new KurumdanAyrilanViewModel
                {
                    Id = p.Id,
                    AdSoyad = p.Ad + " " + p.Soyad,
                    Tip = "Personel",
                    Telefon = p.Telefon,
                    Email = p.Eposta,
                    AyrilmaTarihi = p.AyrilmaTarihi,
                    AyrilmaNedeni = p.AyrilmaNedeniKategorisi,
                    AyrilmaDetayi = p.AyrilmaDetayi,
                    EkBilgi = p.PersonelKategorisi.ToString(),
                    EkBilgiLabel = "Personel Kategorisi"
                }));
            }
            else if (tip == "danisan")
            {
                var danisanlar = await danisanQuery.ToListAsync();
                tumAyrilanlar.AddRange(danisanlar.Select(d => new KurumdanAyrilanViewModel
                {
                    Id = d.Id,
                    AdSoyad = d.AdSoyad,
                    Tip = "Danışan",
                    Telefon = d.Telefon,
                    Email = d.Email,
                    AyrilmaTarihi = d.AyrilmaTarihi,
                    AyrilmaNedeni = d.AyrilmaNedeniKategorisi,
                    AyrilmaDetayi = d.AyrilmaDetayi,
                    EkBilgi = "",
                    EkBilgiLabel = ""
                }));
            }
            else if (tip == "terapist")
            {
                var terapistler = await terapistQuery.ToListAsync();
                tumAyrilanlar.AddRange(terapistler.Select(t => new KurumdanAyrilanViewModel
                {
                    Id = t.Id,
                    AdSoyad = t.AdSoyad,
                    Tip = "Terapist",
                    Telefon = t.Telefon,
                    Email = t.Email,
                    AyrilmaTarihi = t.AyrilmaTarihi,
                    AyrilmaNedeni = t.AyrilmaNedeniKategorisi,
                    AyrilmaDetayi = t.AyrilmaDetayi,
                    EkBilgi = t.UzmanlikAlaniKategorisi?.Ad ?? "Uzmanlık Belirtilmemiş",
                    EkBilgiLabel = "Uzmanlık Alanı"
                }));
            }
            else if (tip == "personel")
            {
                var personeller = await personelQuery.ToListAsync();
                tumAyrilanlar.AddRange(personeller.Select(p => new KurumdanAyrilanViewModel
                {
                    Id = p.Id,
                    AdSoyad = p.Ad + " " + p.Soyad,
                    Tip = "Personel",
                    Telefon = p.Telefon,
                    Email = p.Eposta,
                    AyrilmaTarihi = p.AyrilmaTarihi,
                    AyrilmaNedeni = p.AyrilmaNedeniKategorisi,
                    AyrilmaDetayi = p.AyrilmaDetayi,
                    EkBilgi = p.PersonelKategorisi.ToString(),
                    EkBilgiLabel = "Personel Kategorisi"
                }));
            }

            // Ayrılma tarihine göre sırala (en yeni önce)
            tumAyrilanlar = tumAyrilanlar
                .OrderByDescending(x => x.AyrilmaTarihi)
                .ToList();

            var totalCount = tumAyrilanlar.Count;
            var ayrilanlar = tumAyrilanlar
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            // İstatistikler için ayrı sorgular
            var danisanCount = await danisanQuery.CountAsync();
            var terapistCount = await terapistQuery.CountAsync();
            var personelCount = await personelQuery.CountAsync();

            ViewData["CurrentPage"] = page;
            ViewData["TotalPages"] = (int)Math.Ceiling((double)totalCount / pageSize);
            ViewData["TotalCount"] = totalCount;
            ViewData["PageSize"] = pageSize;
            ViewData["HasPreviousPage"] = page > 1;
            ViewData["HasNextPage"] = page < (int)Math.Ceiling((double)totalCount / pageSize);
            ViewData["SearchTerm"] = searchTerm;
            ViewData["Tip"] = tip;
            ViewData["DanisanCount"] = danisanCount;
            ViewData["TerapistCount"] = terapistCount;
            ViewData["PersonelCount"] = personelCount;

            return View(ayrilanlar);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Kurumdan ayrılanlar listesi alınırken hata oluştu");
            AddErrorMessage("Kurumdan ayrılanlar listesi yüklenirken bir hata oluştu.");
            return View(new List<KurumdanAyrilanViewModel>());
        }
    }

}
