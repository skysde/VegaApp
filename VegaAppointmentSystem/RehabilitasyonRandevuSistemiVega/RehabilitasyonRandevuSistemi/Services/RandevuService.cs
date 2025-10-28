using Microsoft.EntityFrameworkCore;
using RehabilitasyonRandevuSistemi.Data;
using RehabilitasyonRandevuSistemi.Models;
using RehabilitasyonRandevuSistemi.Models.Enums;
using RehabilitasyonRandevuSistemi.Models.ViewModels;
using RehabilitasyonRandevuSistemi.Extensions;
using RehabilitasyonRandevuSistemi.Helpers;

namespace RehabilitasyonRandevuSistemi.Services;

/// <summary>
/// 📅 Randevu işlemleri için servis implementasyonu
/// </summary>
public class RandevuService : IRandevuService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ApplicationDbContext _context;
    private readonly IIzinService _izinService;
    private readonly ILogger<RandevuService> _logger;
    private readonly IBildirimService _bildirimService;
    private readonly IRenkAyarlariService _renkAyarlariService;

    public RandevuService(IUnitOfWork unitOfWork, ApplicationDbContext context, IIzinService izinService, ILogger<RandevuService> logger, IBildirimService bildirimService, IRenkAyarlariService renkAyarlariService)
    {
        _unitOfWork = unitOfWork;
        _context = context;
        _izinService = izinService;
        _logger = logger;
        _bildirimService = bildirimService;
        _renkAyarlariService = renkAyarlariService;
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

    /// <summary>
    /// Randevu türünü belirler (Değerlendirme vs Devamlı Takip)
    /// </summary>
    private async Task<RandevuTuru> BelirleRandevuTuruAsync(int? danisanId, bool tekSeferlikMi = false)
    {
        // Tek seferlik danışan → Değerlendirme randevusu
        if (tekSeferlikMi)
            return RandevuTuru.Degerlendirme;

        // Danışan yoksa (grup seansı) → Devamlı takip
        if (!danisanId.HasValue)
            return RandevuTuru.DevamliTakip;

        // ✅ BASİTLEŞTİRİLDİ - Sadece varsayılan randevu türünü kullan
        var danisan = await _context.Danisanlar
            .AsNoTracking()
            .FirstOrDefaultAsync(d => d.Id == danisanId.Value);

        if (danisan == null)
            return RandevuTuru.DevamliTakip; // Varsayılan

        // ✅ SADECE RANDEVU TÜRÜ KULLAN
        return danisan.VarsayilanRandevuTuru;
    }

    /// <summary>
    /// Randevu türüne göre değerlendirme etiketini belirler
    /// </summary>
    private bool BelirleDegerlendirmeMi(RandevuTuru randevuTuru)
    {
        return randevuTuru == RandevuTuru.Degerlendirme;
    }

    #region 📋 Listeleme İşlemleri





    /// <summary>
    /// 📅 Günlük terapist bazlı randevuları getirir
    /// </summary>
    public async Task<GunlukTakvimViewModel> GetGunlukTakvimAsync(DateTime tarih, int? kullaniciId = null, string? kullaniciRolu = null)
    {
        // Mevcut implementasyon...
        return await GetGunlukAnasayfaAsync(tarih, kullaniciId, kullaniciRolu);
    }

    /// <summary>
    /// 📅 Günlük anasayfa verilerini getirir
    /// </summary>
    public async Task<GunlukTakvimViewModel> GetGunlukAnasayfaAsync(DateTime tarih, int? kullaniciId = null, string? kullaniciRolu = null)
    {
        try
        {
            // 🔒 Optimized query - get all data at once to prevent N+1 problem
            var randevular = await _context.Randevular
                .Include(r => r.Danisan)
                .Include(r => r.Terapist)
                // SeansTipi kaldırıldı - artık Terapist.UzmanlikAlani kullanılıyor
                .Include(r => r.GrupKatilimcilar)
                    .ThenInclude(gk => gk.Danisan)
                .Where(r => r.Baslangic.Date == tarih.Date && r.AktifMi)
                .ToListAsync();

            // Rol bazlı filtreleme
            if (kullaniciRolu == "Terapist" && kullaniciId.HasValue)
            {
                randevular = randevular.Where(r => r.TerapistId == kullaniciId).ToList();
            }

            // Terapistleri getir (optimized) - _context kullan
            var terapistler = await _context.Terapistler
                .Where(t => t.AktifMi)
                .ToListAsync();
            if (kullaniciRolu == "Terapist" && kullaniciId.HasValue)
            {
                terapistler = terapistler.Where(t => t.Id == kullaniciId).ToList();
            }

            // Saat slotlarını oluştur (08:00-20:00 arası, 1 saatlik aralıklarla)
            var saatSlotlari = new List<TimeSpan>();
            for (int saat = 8; saat <= 20; saat++)
            {
                saatSlotlari.Add(new TimeSpan(saat, 0, 0));
            }

            // 🚀 N+1 Query Fix: Tüm renkleri tek seferde getir - DbContext concurrency sorunu çözüldü
            var randevuDurumuRenkleri = await _renkAyarlariService.GetRandevuDurumuRenkleriAsync();
            var randevuTuruRenkleri = await _renkAyarlariService.GetRandevuTuruRenkleriAsync();

            // Terapist bazlı programları oluştur
            var terapistProgramlari = new List<TerapistGunlukProgramViewModel>();

            foreach (var terapist in terapistler.Where(t => t.AktifMi))
            {
                var terapistRandevulari = randevular.Where(r => r.TerapistId == terapist.Id).ToList();
                
                var randevuKartlari = new List<RandevuKartViewModel>();
                foreach (var r in terapistRandevulari)
                {
                    // ✅ Tüm danışanlar randevu durumuna göre renk alır
                    string renk = randevuDurumuRenkleri.GetValueOrDefault(r.RandevuDurumu, "#6c757d");
                    
                    randevuKartlari.Add(new RandevuKartViewModel
                    {
                        Id = r.Id,
                        DanisanAdi = r.Danisan?.AdSoyad ?? "Grup Seansı",
                        TerapistAdi = r.Terapist?.AdSoyad ?? "",
                        UzmanlikAlani = r.UzmanlikAlaniKategorisi?.Ad ?? "",
                        Baslangic = r.Baslangic,
                        Bitis = r.Bitis,
                        DurumAdi = r.RandevuDurumu.GetDisplayName(),
                        DurumRengi = renk,
                        CssClass = GetRandevuCssClass(r),
                        Ucret = r.Ucret ?? 0,
                        OdemeAlindi = r.OdemeAlindi,
                        Not = r.Not ?? "",
                        GrupKatilimciSayisi = r.GrupKatilimciSayisi,
                        SaatAraligi = $"{r.Baslangic:HH:mm} - {r.Bitis:HH:mm}",
                        UcretText = r.Ucret?.ToString("C") ?? "0 ₺",
                        GrupSeansiMi = r.GrupSeansiMi,
                        SureDakika = (int)(r.Bitis - r.Baslangic).TotalMinutes,
                        GrupKatilimciIsimleri = r.GrupSeansiMi ? 
                            r.GrupKatilimcilar.Select(gk => gk.Danisan?.AdSoyad ?? "Bilinmeyen").ToList() : 
                            new List<string>(),
                        RandevuDurumu = r.RandevuDurumu,
                        RandevuTuru = r.RandevuTuru
                    });
                }
                
                randevuKartlari = randevuKartlari.OrderBy(r => r.Baslangic).ToList();

                terapistProgramlari.Add(new TerapistGunlukProgramViewModel
                {
                    TerapistId = terapist.Id,
                    TerapistAdi = terapist.AdSoyad,
                    Randevular = randevuKartlari,
                    ToplamRandevuSayisi = randevuKartlari.Count,
                    ToplamGelir = randevuKartlari.Sum(r => r.Ucret),
                    CalismaSaatleri = new List<string> { "08:00-20:00" }
                });
            }

            return new GunlukTakvimViewModel
            {
                Tarih = tarih,
                SecilenTarih = tarih,
                TarihEtiketi = tarih.ToString("dddd, dd MMMM yyyy"),
                OncekiGun = tarih.AddDays(-1),
                SonrakiGun = tarih.AddDays(1),
                TerapistProgramlari = terapistProgramlari,
                SaatSlotlari = saatSlotlari.Select(s => s.ToString(@"hh\:mm")).ToList(),
                ToplamRandevuSayisi = randevular.Count,
                ToplamGelir = randevular.Sum(r => r.Ucret ?? 0)
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Günlük takvim verileri alınırken hata oluştu");
            return new GunlukTakvimViewModel
            {
                Tarih = tarih,
                SecilenTarih = tarih,
                TarihEtiketi = tarih.ToString("dddd, dd MMMM yyyy"),
                OncekiGun = tarih.AddDays(-1),
                SonrakiGun = tarih.AddDays(1),
                TerapistProgramlari = new List<TerapistGunlukProgramViewModel>(),
                SaatSlotlari = new List<string>(),
                ToplamRandevuSayisi = 0,
                ToplamGelir = 0
            };
        }
    }

    /// <summary>
    /// 📋 Randevu listesini getirir (sayfalama ile)
    /// </summary>
    public async Task<(List<Randevu> randevular, int toplamSayfa)> GetRandevularAsync(int sayfa = 1, int sayfaBoyutu = 10, int? kullaniciId = null, string? kullaniciRolu = null)
    {
        try
        {
            var randevular = await _unitOfWork.Randevular.FindAsync(r => r.AktifMi);
            
            // Rol bazlı filtreleme
            if (kullaniciRolu == "Terapist" && kullaniciId.HasValue)
            {
                randevular = randevular.Where(r => r.TerapistId == kullaniciId).ToList();
            }

            var toplamKayit = randevular.Count;
            var toplamSayfa = (int)Math.Ceiling((double)toplamKayit / sayfaBoyutu);
            
            var sayfalanmisRandevular = randevular
                .Skip((sayfa - 1) * sayfaBoyutu)
                .Take(sayfaBoyutu)
                .ToList();

            return (sayfalanmisRandevular, toplamSayfa);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Randevu listesi alınırken hata oluştu");
            return (new List<Randevu>(), 0);
        }
    }

    /// <summary>
    /// 🔍 Randevu detayını getirir
    /// </summary>
    public async Task<Randevu?> GetRandevuByIdAsync(int id, int? kullaniciId = null, string? kullaniciRolu = null)
    {
        try
        {
            var randevular = await _unitOfWork.Randevular.FindAsync(r => r.Id == id && r.AktifMi);
            var randevu = randevular.FirstOrDefault();
            
            if (randevu == null) return null;

            // Rol bazlı erişim kontrolü
            if (kullaniciRolu == "Terapist" && kullaniciId.HasValue && randevu.TerapistId != kullaniciId)
            {
                return null; // Yetkisiz erişim
            }

            return randevu;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Randevu detayı alınırken hata oluştu");
            return null;
        }
    }

    /// <summary>
    /// 📊 Dashboard özet bilgilerini getirir
    /// </summary>
    public async Task<DashboardOzetViewModel> GetDashboardOzetAsync(DateTime haftaBaslangici, DateTime haftaBitisi, int? kullaniciId = null, string? kullaniciRolu = null)
    {
        try
        {
            var randevular = await _unitOfWork.Randevular.FindAsync(r => 
                r.Baslangic >= haftaBaslangici && 
                r.Baslangic <= haftaBitisi && 
                r.AktifMi);

            // Rol bazlı filtreleme
            if (kullaniciRolu == "Terapist" && kullaniciId.HasValue)
            {
                randevular = randevular.Where(r => r.TerapistId == kullaniciId).ToList();
            }

            return new DashboardOzetViewModel
            {
                ToplamRandevu = randevular.Count,
                TamamlananRandevu = randevular.Count(r => r.RandevuDurumu == RandevuDurumu.Geldi),
                IptalEdilenRandevu = randevular.Count(r => r.RandevuDurumu == RandevuDurumu.Iptal)
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Dashboard özet verileri alınırken hata oluştu");
            return new DashboardOzetViewModel();
        }
    }

    #endregion

    #region ✏️ CRUD İşlemleri

    /// <summary>
    /// ➕ Yeni randevu oluşturur
    /// </summary>
    public async Task<(bool basarili, string mesaj, int? randevuId)> CreateRandevuAsync(RandevuViewModel model, int olusturanKullaniciId)
    {
        try
        {
            // ✅ GEÇMİŞ TARİH KISITLAMASI KALDIRILDI
            // Sistem artık geçmiş tarihli randevuları da destekliyor

            // Danışan kurumdan ayrıldı mı kontrolü
            if (model.DanisanId > 0)
            {
                var danisan = await _context.Danisanlar.FindAsync(model.DanisanId);
                if (danisan != null && danisan.KurumdanAyrildiMi)
                {
                    return (false, "Bu danışan kurumdan ayrılmış. Randevu oluşturulamaz.", null);
                }
            }

            // Terapist izin kontrolü
            var terapistIzinliMi = await _izinService.IsTerapistOnLeaveAsync(model.TerapistId, model.Baslangic);
            if (terapistIzinliMi)
            {
                return (false, "Seçilen tarihte terapist izinde. Randevu oluşturulamaz.", null);
            }

            // Kapsamlı çakışma kontrolü
            var (cakisiyor, cakisanRandevular, cakismaTuru) = await CheckKapsamliCakismaAsync(model.DanisanId, model.TerapistId, model.Baslangic, model.Bitis);
            if (cakisiyor)
            {
                var cakisanRandevu = cakisanRandevular.FirstOrDefault();
                var cakismaMesaji = cakismaTuru == "Terapist" 
                    ? $"Terapist bu saatte başka bir randevuya sahip. (Danışan: {cakisanRandevu?.Danisan?.AdSoyad})"
                    : $"Danışan bu saatte başka bir randevuya sahip. (Terapist: {cakisanRandevu?.Terapist?.AdSoyad})";
                return (false, cakismaMesaji, null);
            }

            // Randevu türünü belirle
            var randevuTuru = await BelirleRandevuTuruAsync(model.DanisanId);
            var degerlendirmeMi = BelirleDegerlendirmeMi(randevuTuru);

            var randevu = new Randevu
            {
                DanisanId = model.DanisanId,
                TerapistId = model.TerapistId,
                UzmanlikAlaniKategorisiId = model.UzmanlikAlaniKategorisiId,
                Baslangic = model.Baslangic,
                Bitis = model.Bitis,
                Ucret = model.Ucret,
                Not = model.Not,
                RandevuTuru = randevuTuru,
                // DegerlendirmeMi computed property - atama gerekmez
                AktifMi = true,
                OlusturanKullaniciId = olusturanKullaniciId,
                OlusturmaTarihi = DateTimeHelper.Now
            };

            await _unitOfWork.Randevular.AddAsync(randevu);
            await _unitOfWork.SaveChangesAsync();

            // Bildirim gönder
            try
            {
                await _bildirimService.RandevuBildirimiGonderAsync(randevu.Id, RandevuBildirimTipi.Olusturuldu);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Randevu bildirimi gönderilemedi. Randevu oluşturuldu ancak bildirim gönderilemedi.");
            }

            return (true, "Randevu başarıyla oluşturuldu.", randevu.Id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Randevu oluşturulurken hata oluştu");
            return (false, "Randevu oluşturulurken bir hata oluştu.", null);
        }
    }

    /// <summary>
    /// ⚡ Hızlı randevu oluşturur
    /// </summary>
    public async Task<(bool basarili, string mesaj, int? randevuId)> CreateHizliRandevuAsync(
        DateTime baslangic, 
        int sure, 
        int danisanId, 
        int terapistId, 
        string uzmanlikAlani, 
        decimal? ucret, 
        string? not, 
        int olusturanKullaniciId)
    {
        try
        {
            var bitis = baslangic.AddMinutes(sure);

            // ✅ GEÇMİŞ TARİH KISITLAMASI KALDIRILDI
            // Sistem artık geçmiş tarihli randevuları da destekliyor

            // Danışan kurumdan ayrıldı mı kontrolü
            var danisan = await _context.Danisanlar.FindAsync(danisanId);
            if (danisan != null && danisan.KurumdanAyrildiMi)
            {
                return (false, "Bu danışan kurumdan ayrılmış. Randevu oluşturulamaz.", null);
            }

            // Terapist izin kontrolü
            var terapistIzinliMi = await _izinService.IsTerapistOnLeaveAsync(terapistId, baslangic);
            if (terapistIzinliMi)
            {
                return (false, "Seçilen tarihte terapist izinde. Randevu oluşturulamaz.", null);
            }

            // Çakışma kontrolü
            var (cakisiyor, cakisanRandevular) = await CheckCakismaAsync(terapistId, baslangic, bitis);
            if (cakisiyor)
            {
                return (false, "Seçilen saatte başka bir randevu bulunmaktadır.", null);
            }

            // Terapistin uzmanlık alanını al
            var uzmanlikAlaniId = await GetTerapistUzmanlikAlaniAsync(terapistId);
            if (!uzmanlikAlaniId.HasValue)
            {
                _logger.LogWarning("Terapist {TerapistId} için uzmanlık alanı bulunamadı", terapistId);
                return (false, "Terapist için uzmanlık alanı tanımlanmamış.", null);
            }

            // Randevu türünü belirle
            var randevuTuru = await BelirleRandevuTuruAsync(danisanId);
            var degerlendirmeMi = BelirleDegerlendirmeMi(randevuTuru);

            var randevu = new Randevu
            {
                DanisanId = danisanId,
                TerapistId = terapistId,
                UzmanlikAlaniKategorisiId = uzmanlikAlaniId.Value,
                Baslangic = baslangic,
                Bitis = bitis,
                Ucret = ucret,
                Not = not,
                RandevuTuru = randevuTuru,
                // DegerlendirmeMi computed property - atama gerekmez
                RandevuDurumu = Models.Enums.RandevuDurumu.Planlandi,
                AktifMi = true,
                OlusturanKullaniciId = olusturanKullaniciId,
                OlusturmaTarihi = DateTimeHelper.Now
            };

            await _unitOfWork.Randevular.AddAsync(randevu);
            await _unitOfWork.SaveChangesAsync();

            return (true, "Randevu başarıyla oluşturuldu.", randevu.Id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Hızlı randevu oluşturulurken hata oluştu");
            return (false, "Randevu oluşturulurken bir hata oluştu.", null);
        }
    }

    /// <summary>
    /// 🔄 Randevu günceller
    /// </summary>
    public async Task<(bool basarili, string mesaj)> UpdateRandevuAsync(int id, RandevuViewModel model, int guncelleyenKullaniciId)
    {
        try
        {
            var randevular = await _unitOfWork.Randevular.FindAsync(r => r.Id == id && r.AktifMi);
            var randevu = randevular.FirstOrDefault();
            
            if (randevu == null)
            {
                return (false, "Randevu bulunamadı.");
            }

            // Kapsamlı çakışma kontrolü (kendisi hariç)
            var (cakisiyor, cakisanRandevular, cakismaTuru) = await CheckKapsamliCakismaAsync(model.DanisanId, model.TerapistId, model.Baslangic, model.Bitis, id);
            if (cakisiyor)
            {
                var cakisanRandevu = cakisanRandevular.FirstOrDefault();
                var cakismaMesaji = cakismaTuru == "Terapist" 
                    ? $"Terapist bu saatte başka bir randevuya sahip. (Danışan: {cakisanRandevu?.Danisan?.AdSoyad})"
                    : $"Danışan bu saatte başka bir randevuya sahip. (Terapist: {cakisanRandevu?.Terapist?.AdSoyad})";
                return (false, cakismaMesaji);
            }

            randevu.DanisanId = model.DanisanId;
            randevu.TerapistId = model.TerapistId;
            randevu.UzmanlikAlaniKategorisiId = model.UzmanlikAlaniKategorisiId;
            randevu.Baslangic = model.Baslangic;
            randevu.Bitis = model.Bitis;
            randevu.Ucret = model.Ucret;
            randevu.Not = model.Not;
            randevu.GuncelleyenKullaniciId = guncelleyenKullaniciId;
            randevu.GuncellenmeTarihi = DateTimeHelper.Now;

            await _unitOfWork.Randevular.UpdateAsync(randevu);
            await _unitOfWork.SaveChangesAsync();

            // Bildirim gönder
            try
            {
                await _bildirimService.RandevuBildirimiGonderAsync(randevu.Id, RandevuBildirimTipi.Guncellendi);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Randevu güncelleme bildirimi gönderilemedi. Randevu güncellendi ancak bildirim gönderilemedi.");
            }

            return (true, "Randevu başarıyla güncellendi.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Randevu güncellenirken hata oluştu");
            return (false, "Randevu güncellenirken bir hata oluştu.");
        }
    }

    /// <summary>
    /// 📝 Randevu durumu günceller
    /// </summary>
    public async Task<(bool basarili, string mesaj)> UpdateRandevuDurumuAsync(int id, RandevuDurumu yeniDurum, int guncelleyenKullaniciId)
    {
        try
        {
            var randevular = await _unitOfWork.Randevular.FindAsync(r => r.Id == id && r.AktifMi);
            var randevu = randevular.FirstOrDefault();
            
            if (randevu == null)
            {
                return (false, "Randevu bulunamadı.");
            }

            var eskiDurum = randevu.RandevuDurumu;
            randevu.RandevuDurumu = yeniDurum;
            randevu.GuncelleyenKullaniciId = guncelleyenKullaniciId;
            randevu.GuncellenmeTarihi = DateTimeHelper.Now;

            await _unitOfWork.Randevular.UpdateAsync(randevu);
            await _unitOfWork.SaveChangesAsync();

            // 🔄 Otomatik devamsızlık kaydı oluştur
            if (yeniDurum == RandevuDurumu.Gelmedi && eskiDurum != RandevuDurumu.Gelmedi)
            {
                try
                {
                    await CreateOtomatikDevamsizlikAsync(randevu, guncelleyenKullaniciId);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Otomatik devamsızlık kaydı oluşturulamadı. Randevu ID: {RandevuId}", id);
                }
            }

            // Bildirim gönder
            try
            {
                await _bildirimService.RandevuBildirimiGonderAsync(randevu.Id, RandevuBildirimTipi.Guncellendi);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Randevu durum değişikliği bildirimi gönderilemedi. Randevu güncellendi ancak bildirim gönderilemedi.");
            }

            return (true, "Randevu durumu başarıyla güncellendi.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Randevu durumu güncellenirken hata oluştu");
            return (false, "Randevu durumu güncellenirken bir hata oluştu.");
        }
    }

    /// <summary>
    /// 🗑️ Randevu siler (soft delete)
    /// </summary>
    public async Task<(bool basarili, string mesaj)> DeleteRandevuAsync(int id, int silenKullaniciId)
    {
        try
        {
            var randevular = await _unitOfWork.Randevular.FindAsync(r => r.Id == id && r.AktifMi);
            var randevu = randevular.FirstOrDefault();
            
            if (randevu == null)
            {
                return (false, "Randevu bulunamadı.");
            }

            randevu.AktifMi = false;
            randevu.GuncelleyenKullaniciId = silenKullaniciId;
            randevu.GuncellenmeTarihi = DateTimeHelper.Now;

            await _unitOfWork.Randevular.UpdateAsync(randevu);
            await _unitOfWork.SaveChangesAsync();

            // Bildirim gönder
            try
            {
                await _bildirimService.RandevuBildirimiGonderAsync(randevu.Id, RandevuBildirimTipi.IptalEdildi);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Randevu silme bildirimi gönderilemedi. Randevu silindi ancak bildirim gönderilemedi.");
            }

            return (true, "Randevu başarıyla silindi.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Randevu silinirken hata oluştu");
            return (false, "Randevu silinirken bir hata oluştu.");
        }
    }

    #endregion

    #region 🔄 Otomatik Devamsızlık Yönetimi

    /// <summary>
    /// 🔄 Otomatik devamsızlık kaydı oluşturur
    /// </summary>
    private async Task CreateOtomatikDevamsizlikAsync(Randevu randevu, int olusturanKullaniciId)
    {
        try
        {
            // Danışan devamsızlığı oluştur
            var danisanDevamsizlik = new DanisanDevamsizlik
            {
                DanisanId = randevu.DanisanId ?? 0,
                Tarih = randevu.Baslangic.Date,
                DevamsizlikTuru = DevamsizlikTuru.RandevuyaGelmedi,
                Aciklama = $"Randevu ID: {randevu.Id} - Otomatik oluşturuldu",
                MazeretliMi = false,
                Not = "Randevu durumu 'Gelmedi' olarak işaretlendi",
                OlusturanKullaniciId = olusturanKullaniciId,
                OlusturmaTarihi = DateTimeHelper.Now,
                AktifMi = true
            };

            _context.DanisanDevamsizliklar.Add(danisanDevamsizlik);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Otomatik devamsızlık kaydı oluşturuldu. Danışan ID: {DanisanId}, Randevu ID: {RandevuId}", 
                randevu.DanisanId, randevu.Id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Otomatik devamsızlık kaydı oluşturulurken hata oluştu. Randevu ID: {RandevuId}", randevu.Id);
            throw;
        }
    }

    #endregion

    #region 🔍 Yardımcı Metodlar

    /// <summary>
    /// ⚠️ Randevu çakışması kontrol eder - Terapist ve Danışan bazlı
    /// </summary>
    public async Task<(bool cakisiyor, List<Randevu> cakisanRandevular)> CheckCakismaAsync(int terapistId, DateTime baslangic, DateTime bitis, int? haricTutulacakRandevuId = null)
    {
        try
        {
            // Terapist bazlı çakışma kontrolü
            var terapistRandevular = await _unitOfWork.Randevular.FindAsync(r => 
                r.TerapistId == terapistId && 
                r.AktifMi && 
                r.Id != haricTutulacakRandevuId);

            var terapistCakisanRandevular = terapistRandevular.Where(r =>
                (r.Baslangic < bitis && r.Bitis > baslangic)).ToList();

            if (terapistCakisanRandevular.Any())
            {
                return (true, terapistCakisanRandevular);
            }

            return (false, new List<Randevu>());
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Çakışma kontrolü yapılırken hata oluştu");
            return (false, new List<Randevu>());
        }
    }

    /// <summary>
    /// ⚠️ Danışan çakışması kontrol eder - Aynı danışan aynı saatte başka randevu almasın
    /// </summary>
    public async Task<(bool cakisiyor, List<Randevu> cakisanRandevular)> CheckDanisanCakismaAsync(int danisanId, DateTime baslangic, DateTime bitis, int? haricTutulacakRandevuId = null)
    {
        try
        {
            var danisanRandevular = await _unitOfWork.Randevular.FindAsync(r => 
                r.DanisanId == danisanId && 
                r.AktifMi && 
                r.Id != haricTutulacakRandevuId);

            var cakisanRandevular = danisanRandevular.Where(r =>
                (r.Baslangic < bitis && r.Bitis > baslangic)).ToList();

            return (cakisanRandevular.Any(), cakisanRandevular);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Danışan çakışma kontrolü yapılırken hata oluştu");
            return (false, new List<Randevu>());
        }
    }

    /// <summary>
    /// ⚠️ Kapsamlı çakışma kontrolü - Hem terapist hem danışan bazlı
    /// </summary>
    public async Task<(bool cakisiyor, List<Randevu> cakisanRandevular, string cakismaTuru)> CheckKapsamliCakismaAsync(
        int danisanId, 
        int terapistId, 
        DateTime baslangic, 
        DateTime bitis, 
        int? haricTutulacakRandevuId = null)
    {
        try
        {
            // 1. Terapist çakışması kontrol et
            var (terapistCakisiyor, terapistCakisanRandevular) = await CheckCakismaAsync(terapistId, baslangic, bitis, haricTutulacakRandevuId);
            if (terapistCakisiyor)
            {
                return (true, terapistCakisanRandevular, "Terapist");
            }

            // 2. Danışan çakışması kontrol et
            var (danisanCakisiyor, danisanCakisanRandevular) = await CheckDanisanCakismaAsync(danisanId, baslangic, bitis, haricTutulacakRandevuId);
            if (danisanCakisiyor)
            {
                return (true, danisanCakisanRandevular, "Danışan");
            }

            return (false, new List<Randevu>(), "");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Kapsamlı çakışma kontrolü yapılırken hata oluştu");
            return (false, new List<Randevu>(), "");
        }
    }

    /// <summary>
    /// 🕐 Müsait saatleri getirir
    /// </summary>
    public async Task<List<TimeSpan>> GetMusaitSaatlerAsync(int terapistId, DateTime tarih, int sure)
    {
        try
        {
            var gunBaslangici = tarih.Date;
            var gunBitisi = tarih.Date.AddDays(1);

            var randevular = await _unitOfWork.Randevular.FindAsync(r => 
                r.TerapistId == terapistId && 
                r.AktifMi && 
                r.Baslangic >= gunBaslangici && 
                r.Baslangic < gunBitisi);

            var musaitSaatler = new List<TimeSpan>();
            var calismaBaslangici = new TimeSpan(8, 0, 0); // 08:00
            var calismaBitisi = new TimeSpan(20, 0, 0); // 20:00

            for (var saat = calismaBaslangici; saat <= calismaBitisi.Add(TimeSpan.FromMinutes(-sure)); saat = saat.Add(TimeSpan.FromMinutes(30)))
            {
                var testBaslangic = gunBaslangici.Add(saat);
                var testBitis = testBaslangic.AddMinutes(sure);

                var cakisiyor = randevular.Any(r => r.Baslangic < testBitis && r.Bitis > testBaslangic);
                if (!cakisiyor)
                {
                    musaitSaatler.Add(saat);
                }
            }

            return musaitSaatler;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Müsait saatler alınırken hata oluştu");
            return new List<TimeSpan>();
        }
    }



    /// <summary>
    /// 🎨 Randevu için CSS class'ını belirler
    /// </summary>
    private static string GetRandevuCssClass(Randevu randevu)
    {
        if (randevu.TekrarlayanRandevuGrupId.HasValue)
            return "grup-seansi";
        
        if (randevu.RandevuDurumu == RandevuDurumu.Iptal)
            return "iptal-edildi";
        
        if (randevu.RandevuDurumu == RandevuDurumu.Geldi)
            return "tamamlandi";
        
        return "";
    }

    #endregion

    #region 🔍 Randevu Türü Filtreleme

    /// <summary>
    /// Değerlendirme randevularını getirir
    /// </summary>
    public async Task<IEnumerable<Randevu>> GetDegerlendirmeRandevulariAsync()
    {
        return await _context.Randevular
            .Include(r => r.Danisan)
            .Include(r => r.Terapist)
            .Include(r => r.UzmanlikAlaniKategorisi)
            .Where(r => r.AktifMi && r.RandevuTuru == RandevuTuru.Degerlendirme)
            .ToListAsync();
    }

    /// <summary>
    /// Devamlı takip randevularını getirir
    /// </summary>
    public async Task<IEnumerable<Randevu>> GetDevamliTakipRandevulariAsync()
    {
        return await _context.Randevular
            .Include(r => r.Danisan)
            .Include(r => r.Terapist)
            .Include(r => r.UzmanlikAlaniKategorisi)
            .Where(r => r.AktifMi && r.RandevuTuru == RandevuTuru.DevamliTakip)
            .ToListAsync();
    }

    /// <summary>
    /// Randevu türüne göre randevuları getirir
    /// </summary>
    public async Task<IEnumerable<Randevu>> GetRandevularByTuruAsync(RandevuTuru randevuTuru)
    {
        return await _unitOfWork.Randevular.FindAsync(r => 
            r.AktifMi && 
            r.RandevuTuru == randevuTuru);
    }

    /// <summary>
    /// Randevu türü istatistiklerini getirir
    /// </summary>
    public async Task<object> GetRandevuTuruIstatistikleriAsync()
    {
        var degerlendirmeSayisi = await _unitOfWork.Randevular.CountAsync(r => 
            r.AktifMi && r.RandevuTuru == RandevuTuru.Degerlendirme);
        
        var devamliTakipSayisi = await _unitOfWork.Randevular.CountAsync(r => 
            r.AktifMi && r.RandevuTuru == RandevuTuru.DevamliTakip);

        return new
        {
            DegerlendirmeRandevulari = degerlendirmeSayisi,
            DevamliTakipRandevulari = devamliTakipSayisi,
            Toplam = degerlendirmeSayisi + devamliTakipSayisi
        };
    }

    /// <summary>
    /// 📋 Tüm randevuları getirir
    /// </summary>
    public async Task<List<Randevu>> GetAllAsync()
    {
        return await _unitOfWork.Randevular.FindAsync(r => r.AktifMi);
    }

    #endregion
} 