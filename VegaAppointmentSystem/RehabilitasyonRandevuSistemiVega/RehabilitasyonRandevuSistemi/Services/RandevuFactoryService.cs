using Microsoft.EntityFrameworkCore;
using RehabilitasyonRandevuSistemi.Data;
using RehabilitasyonRandevuSistemi.Models;
using RehabilitasyonRandevuSistemi.Models.Enums;
using RehabilitasyonRandevuSistemi.Models.ViewModels;

namespace RehabilitasyonRandevuSistemi.Services;

/// <summary>
/// 🏭 Randevu Factory Service - Professional Appointment Creation
/// </summary>
public class RandevuFactoryService : IRandevuFactoryService
{
    private readonly ApplicationDbContext _context;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IBakiyeService _bakiyeService;
    private readonly ILogger<RandevuFactoryService> _logger;
    private readonly IIzinService _izinService;
    private readonly IRandevuService _randevuService;

    public RandevuFactoryService(
        ApplicationDbContext context,
        IUnitOfWork unitOfWork,
        IBakiyeService bakiyeService,
        ILogger<RandevuFactoryService> logger,
        IIzinService izinService,
        IRandevuService randevuService)
    {
        _context = context;
        _unitOfWork = unitOfWork;
        _bakiyeService = bakiyeService;
        _logger = logger;
        _izinService = izinService;
        _randevuService = randevuService;
    }

    /// <summary>
    /// Terapistin uzmanlık alanını getirir
    /// </summary>
    private async Task<int?> GetTerapistUzmanlikAlaniAsync(int terapistId)
    {
        var terapist = await _context.Terapistler
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == terapistId && t.AktifMi);
        
        return terapist?.UzmanlikAlaniKategorisiId;
    }

    #region 🎯 Bireysel Randevu Oluşturma

    /// <summary>
    /// 🎯 Bireysel randevu oluşturur - Professional Implementation
    /// </summary>
    public async Task<(bool basarili, string mesaj, int? randevuId)> CreateBireyselRandevuAsync(
        RandevuViewModel model, 
        int olusturanKullaniciId)
    {
        try
        {
            // 🔍 Terapist izin kontrolü
            var terapistIzinliMi = await _izinService.IsTerapistOnLeaveAsync(model.TerapistId, model.Baslangic);
            if (terapistIzinliMi)
            {
                return (false, "Seçilen tarihte terapist izinde. Randevu oluşturulamaz.", null);
            }

            // 🔍 Kapsamlı çakışma kontrolü - Hem terapist hem danışan bazlı
            var (cakisiyor, cakisanRandevular, cakismaTuru) = await _randevuService.CheckKapsamliCakismaAsync(
                model.DanisanId,
                model.TerapistId, 
                model.Baslangic, 
                model.Bitis);

            if (cakisiyor)
            {
                var cakisanRandevu = cakisanRandevular.FirstOrDefault();
                var cakismaMesaji = cakismaTuru == "Terapist" 
                    ? $"Terapist bu saatte başka bir randevuya sahip. (Danışan: {cakisanRandevu?.Danisan?.AdSoyad})"
                    : $"Danışan bu saatte başka bir randevuya sahip. (Terapist: {cakisanRandevu?.Terapist?.AdSoyad})";
                return (false, cakismaMesaji, null);
            }

            // 🏗️ Randevu entity'si oluştur
            var randevu = CreateRandevuEntity(
                model.DanisanId,
                model.TerapistId,
                model.UzmanlikAlaniKategorisiId,
                model.Baslangic,
                model.Bitis,
                model.Ucret,
                model.Not,
                olusturanKullaniciId,
                false, // Bireysel randevu
                null);

            // 📝 Ek alanları set et
            randevu.OdemeAlindi = model.OdemeAlindi;
            randevu.IptalNedeni = model.IptalNedeni;
            randevu.RandevuDurumu = RandevuDurumu.Planlandi;

            // 💾 Veritabanına kaydet
            await _unitOfWork.Randevular.AddAsync(randevu);
            await _unitOfWork.SaveChangesAsync();

            // 💰 Borç kaydı oluştur
            await CreateBorcIfNeededAsync(randevu);

            _logger.LogInformation("Bireysel randevu oluşturuldu. ID: {RandevuId}, Danışan: {DanisanId}", 
                randevu.Id, randevu.DanisanId);

            return (true, "Bireysel randevu başarıyla oluşturuldu.", randevu.Id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Bireysel randevu oluşturulurken hata oluştu");
            return (false, "Randevu oluşturulurken bir hata oluştu.", null);
        }
    }

    #endregion


    #region ⚡ Hızlı Randevu Oluşturma

    /// <summary>
    /// ⚡ Hızlı randevu oluşturur - Professional Implementation
    /// </summary>
    public async Task<(bool basarili, string mesaj, int? randevuId)> CreateHizliRandevuAsync(
        HizliRandevuRequest request, 
        int olusturanKullaniciId)
    {
        try
        {
            // 🎯 Danışan ID'sini belirle
            var danisanId = request.DanisanId > 0 ? request.DanisanId : request.DanisanIdleri?.FirstOrDefault() ?? 0;
            
            if (danisanId == 0)
            {
                return (false, "Danışan seçilmedi.", null);
            }

            // 🔥 FIX: Tarih ve saat string'lerinden DateTime oluştur (Türkiye timezone'unda)
            DateTime baslangic;
            DateTime bitis;
            
            if (!string.IsNullOrEmpty(request.Tarih) && !string.IsNullOrEmpty(request.Saat))
            {
                // String tarih/saat kullan (UTC conversion olmadan)
                var tarihSaat = $"{request.Tarih}T{request.Saat}:00";
                baslangic = DateTime.Parse(tarihSaat, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.AssumeLocal);
                bitis = baslangic.AddMinutes(request.SureDakika);
                
                _logger.LogInformation("📅 String'den parse edildi: {TarihSaat} -> {Baslangic}", tarihSaat, baslangic);
            }
            else
            {
                // Geriye uyumluluk: Baslangic/Bitis kullan
                baslangic = request.Baslangic;
                bitis = request.Bitis;
                
                _logger.LogInformation("📅 DateTime kullanıldı: {Baslangic}", baslangic);
            }

            // 🔍 Çakışma kontrolü
            var (cakisiyor, cakisanRandevular) = await CheckCakismaAsync(
                request.TerapistId, 
                baslangic, 
                bitis);

            if (cakisiyor)
            {
                var cakisanRandevu = cakisanRandevular.FirstOrDefault();
                return (false, $"Seçilen saatte başka bir randevu bulunmaktadır. (Danışan: {cakisanRandevu?.Danisan?.AdSoyad})", null);
            }

            // 🎯 Terapistin uzmanlık alanını al
            var uzmanlikAlaniId = await GetTerapistUzmanlikAlaniAsync(request.TerapistId);
            if (!uzmanlikAlaniId.HasValue)
            {
                _logger.LogWarning("Terapist {TerapistId} için uzmanlık alanı bulunamadı", request.TerapistId);
                return (false, "Terapist için uzmanlık alanı tanımlanmamış. Lütfen önce terapist uzmanlık alanını güncelleyin.", null);
            }

            // 🏗️ Randevu entity'si oluştur
            var randevu = CreateRandevuEntity(
                danisanId,
                request.TerapistId,
                uzmanlikAlaniId.Value,
                baslangic,  // 🔥 FIX: Parse edilmiş DateTime kullan
                bitis,      // 🔥 FIX: Parse edilmiş DateTime kullan
                request.Ucret,
                request.Not,
                olusturanKullaniciId,
                request.GrupSeansiMi,
                request.MaksimumKatilimci);

            // 📝 Ek alanları set et
            randevu.OdemeAlindi = request.OdemeAlindi;
            randevu.IptalNedeni = request.IptalNedeni;
            randevu.RandevuDurumu = request.RandevuDurumuId > 0 ? 
                (RandevuDurumu)request.RandevuDurumuId : 
                RandevuDurumu.Planlandi;
            
            // 🏷️ Randevu Türü Alanları
            randevu.RandevuTuru = (RandevuTuru)request.RandevuTuru;
            // DegerlendirmeMi computed property - atama gerekmez

            // 💾 Veritabanına kaydet
            await _unitOfWork.Randevular.AddAsync(randevu);
            await _unitOfWork.SaveChangesAsync();

            // 💰 Borç kaydı oluştur
            await CreateBorcIfNeededAsync(randevu);

            _logger.LogInformation("Hızlı randevu oluşturuldu. ID: {RandevuId}, Danışan: {DanisanId}, Grup: {GrupSeansiMi}", 
                randevu.Id, randevu.DanisanId, randevu.GrupSeansiMi);

            return (true, "Hızlı randevu başarıyla oluşturuldu.", randevu.Id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Hızlı randevu oluşturulurken hata oluştu");
            return (false, "Hızlı randevu oluşturulurken bir hata oluştu.", null);
        }
    }

    #endregion

    #region 🔁 Tekrarlayan Randevu Oluşturma

    /// <summary>
    /// 🔁 Tekrarlayan randevu oluşturur - Professional Implementation
    /// </summary>
    public async Task<(bool basarili, string mesaj, List<int> randevuIdleri)> CreateTekrarlayanRandevuAsync(
        RandevuViewModel model,
        TekrarPeriyodu periyod,
        int tekrarSayisi,
        int olusturanKullaniciId)
    {
        try
        {
            if (tekrarSayisi <= 0 || tekrarSayisi > 52)
            {
                return (false, "Tekrar sayısı 1-52 arasında olmalıdır.", new List<int>());
            }

            var randevuIdleri = new List<int>();
            var hatalar = new List<string>();
            var grupId = Guid.NewGuid();
            var baslangicTarihi = model.Baslangic;
            var gunSayisi = periyod.GetGunSayisi();

            _logger.LogInformation("Tekrarlayan randevu oluşturuluyor. Periyod: {Periyod}, Sayı: {Sayi}, Başlangıç: {Baslangic}", 
                periyod, tekrarSayisi, baslangicTarihi);

            for (int i = 0; i < tekrarSayisi; i++)
            {
                try
                {
                    var randevuTarihi = baslangicTarihi.AddDays(i * gunSayisi);
                    var randevuBitis = randevuTarihi.AddMinutes((int)(model.Bitis - model.Baslangic).TotalMinutes);

                    // Geçmiş tarih kontrolü
                    if (randevuTarihi < DateTime.Today)
                    {
                        hatalar.Add($"Hafta {i + 1}: Geçmiş tarih ({randevuTarihi:dd.MM.yyyy})");
                        continue;
                    }

                    // Çakışma kontrolü
                    var (cakisiyor, cakisanRandevular) = await CheckCakismaAsync(
                        model.TerapistId, 
                        randevuTarihi, 
                        randevuBitis);

                    if (cakisiyor)
                    {
                        var cakisanRandevu = cakisanRandevular.FirstOrDefault();
                        hatalar.Add($"Hafta {i + 1}: Çakışma ({randevuTarihi:dd.MM.yyyy}) - {cakisanRandevu?.Danisan?.AdSoyad}");
                        continue;
                    }

                    // 🏗️ Randevu entity'si oluştur
                    var randevu = CreateRandevuEntity(
                        model.DanisanId,
                        model.TerapistId,
                        model.UzmanlikAlaniKategorisiId,
                        randevuTarihi,
                        randevuBitis,
                        model.Ucret,
                        model.Not,
                        olusturanKullaniciId,
                        model.GrupSeansiMi,
                        model.MaksimumKatilimci);

                    // 🔁 Tekrarlayan randevu özellikleri
                    randevu.TekrarlayanMi = true;
                    randevu.TekrarlayanRandevuGrupId = grupId;
                    randevu.TekrarPeriyodu = periyod;
                    randevu.TekrarSayisi = tekrarSayisi;
                    randevu.TekrarSiraNo = i + 1;
                    randevu.OdemeAlindi = model.OdemeAlindi;
                    randevu.IptalNedeni = model.IptalNedeni;
                    randevu.RandevuDurumu = model.RandevuDurumu;

                    // İlk randevu ana randevu olarak işaretle
                    if (i == 0)
                    {
                        randevu.AnaTekrarRandevuId = null; // Ana randevu
                    }
                    else
                    {
                        // Ana randevu ID'sini bul (ilk oluşturulan randevu)
                        var anaRandevuId = randevuIdleri.FirstOrDefault();
                        if (anaRandevuId > 0)
                        {
                            randevu.AnaTekrarRandevuId = anaRandevuId;
                        }
                    }

                    // 💾 Veritabanına kaydet
                    await _unitOfWork.Randevular.AddAsync(randevu);
                    await _unitOfWork.SaveChangesAsync();

                    // 💰 Borç kaydı oluştur
                    await CreateBorcIfNeededAsync(randevu);

                    randevuIdleri.Add(randevu.Id);

                    _logger.LogInformation("Tekrarlayan randevu oluşturuldu. Sıra: {Sira}, Tarih: {Tarih}, ID: {RandevuId}", 
                        i + 1, randevuTarihi.ToString("dd.MM.yyyy"), randevu.Id);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Tekrarlayan randevu oluşturulurken hata. Sıra: {Sira}", i + 1);
                    hatalar.Add($"Hafta {i + 1}: Sistem hatası - {ex.Message}");
                }
            }

            // Sonuç mesajı oluştur
            var mesaj = $"Tekrarlayan randevu serisi oluşturuldu. {randevuIdleri.Count}/{tekrarSayisi} randevu başarılı.";
            if (hatalar.Any())
            {
                mesaj += $" Hatalar: {string.Join(", ", hatalar.Take(3))}";
                if (hatalar.Count > 3)
                {
                    mesaj += $" ve {hatalar.Count - 3} hata daha...";
                }
            }

            _logger.LogInformation("Tekrarlayan randevu serisi tamamlandı. Başarılı: {Basarili}, Toplam: {Toplam}", 
                randevuIdleri.Count, tekrarSayisi);

            return (randevuIdleri.Any(), mesaj, randevuIdleri);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Tekrarlayan randevu oluşturulurken hata oluştu");
            return (false, "Tekrarlayan randevu oluşturulurken bir hata oluştu.", new List<int>());
        }
    }

    #endregion

    #region 🔍 Çakışma Kontrolü

    /// <summary>
    /// 🔍 Çakışma kontrolü yapar - Professional Implementation
    /// </summary>
    public async Task<(bool cakisiyor, List<Randevu> cakisanRandevular)> CheckCakismaAsync(
        int terapistId, 
        DateTime baslangic, 
        DateTime bitis, 
        int? mevcutRandevuId = null)
    {
        try
        {
            var query = _context.Randevular
                .Include(r => r.Danisan)
                .Where(r => r.TerapistId == terapistId 
                    && r.AktifMi 
                    && r.RandevuDurumu != RandevuDurumu.Iptal);

            // Mevcut randevu güncelleniyorsa, kendisini hariç tut
            if (mevcutRandevuId.HasValue)
            {
                query = query.Where(r => r.Id != mevcutRandevuId.Value);
            }

            // Zaman çakışması kontrolü
            var cakisanRandevular = await query
                .Where(r => (r.Baslangic < bitis && r.Bitis > baslangic))
                .ToListAsync();

            return (cakisanRandevular.Any(), cakisanRandevular);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Çakışma kontrolü yapılırken hata oluştu");
            return (false, new List<Randevu>());
        }
    }

    #endregion

    #region 🏗️ Randevu Entity Oluşturma

    /// <summary>
    /// 🏗️ Randevu entity'si oluşturur - Professional Implementation
    /// </summary>
    public Randevu CreateRandevuEntity(
        int danisanId,
        int terapistId,
        int uzmanlikAlaniKategorisiId,
        DateTime baslangic,
        DateTime bitis,
        decimal? ucret,
        string? not,
        int olusturanKullaniciId,
        bool grupSeansiMi = false,
        int? maksimumKatilimci = null)
    {
            var randevu = new Randevu
            {
                DanisanId = danisanId,
                TerapistId = terapistId,
                UzmanlikAlaniKategorisiId = uzmanlikAlaniKategorisiId,
                Baslangic = baslangic,
                Bitis = bitis,
                Ucret = ucret,
                Not = not,
                AktifMi = true,
                OlusturanKullaniciId = olusturanKullaniciId,
                OlusturmaTarihi = DateTime.Now,
                KayitTarihi = DateTime.Now,
                // Grup seansı özellikleri
                GrupSeansiMi = grupSeansiMi,
                MaksimumKatilimci = maksimumKatilimci,
                // 🏷️ Randevu Türü Alanları (Varsayılan değerler)
                RandevuTuru = RandevuTuru.DevamliTakip,
                // DegerlendirmeMi computed property - atama gerekmez
            };

        return randevu;
    }

    #endregion

    #region 💰 Borç Kaydı Oluşturma

    /// <summary>
    /// 💰 Gerekirse borç kaydı oluşturur
    /// </summary>
    private async Task CreateBorcIfNeededAsync(Randevu randevu)
    {
        try
        {
            if (randevu.Ucret.HasValue && randevu.Ucret.Value > 0 && !randevu.OdemeAlindi)
            {
                await _bakiyeService.CreateBorcFromRandevuAsync(randevu.Id);
                _logger.LogInformation("Borç kaydı oluşturuldu. Randevu ID: {RandevuId}, Tutar: {Tutar}", 
                    randevu.Id, randevu.Ucret);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Borç kaydı oluşturulurken hata oluştu. Randevu ID: {RandevuId}", randevu.Id);
        }
    }

    #endregion

    #region 📊 İstatistikler

    /// <summary>
    /// 📊 Randevu istatistikleri getirir
    /// </summary>
    public async Task<RandevuIstatistikViewModel> GetRandevuIstatistikleriAsync(
        DateTime baslangicTarihi, 
        DateTime bitisTarihi, 
        int? terapistId = null)
    {
        try
        {
            var query = _context.Randevular
                .Include(r => r.Danisan)
                .Include(r => r.Terapist)
                .Where(r => r.AktifMi && r.Baslangic >= baslangicTarihi && r.Baslangic <= bitisTarihi);

            if (terapistId.HasValue)
            {
                query = query.Where(r => r.TerapistId == terapistId.Value);
            }

            var randevular = await query.ToListAsync();

            var istatistikler = new RandevuIstatistikViewModel
            {
                ToplamRandevu = randevular.Count,
                GeldiRandevu = randevular.Count(r => r.RandevuDurumu == RandevuDurumu.Geldi),
                GelmediRandevu = randevular.Count(r => r.RandevuDurumu == RandevuDurumu.Gelmedi),
                IptalRandevu = randevular.Count(r => r.RandevuDurumu == RandevuDurumu.Iptal),
                BireyselRandevu = randevular.Count(r => !r.GrupSeansiMi),
                GrupRandevu = randevular.Count(r => r.GrupSeansiMi),
                ToplamUcret = randevular.Where(r => r.Ucret.HasValue).Sum(r => r.Ucret!.Value),
                OdemeAlinanUcret = randevular.Where(r => r.OdemeAlindi && r.Ucret.HasValue).Sum(r => r.Ucret!.Value),
                BekleyenUcret = randevular.Where(r => !r.OdemeAlindi && r.Ucret.HasValue).Sum(r => r.Ucret!.Value)
            };

            return istatistikler;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Randevu istatistikleri getirilirken hata oluştu");
            return new RandevuIstatistikViewModel();
        }
    }

    #endregion
}
