using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using RehabilitasyonRandevuSistemi.Data;
using RehabilitasyonRandevuSistemi.Models;
using RehabilitasyonRandevuSistemi.Models.Enums;

namespace RehabilitasyonRandevuSistemi.Services;

/// <summary>
/// 📅 İzin yönetimi servisi implementasyonu
/// </summary>
public class IzinService : IIzinService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<IzinService> _logger;
    private readonly IBildirimService _bildirimService;

    public IzinService(ApplicationDbContext context, ILogger<IzinService> logger, IBildirimService bildirimService)
    {
        _context = context;
        _logger = logger;
        _bildirimService = bildirimService;
    }

    /// <summary>
    /// Tüm izin kayıtlarını getirir (tip bazlı)
    /// </summary>
    public async Task<object> GetAllAsync(string tip)
    {
        try
        {
            switch (tip?.ToLower())
            {
                case "personel":
                    var personelIzinler = await _context.PersonelIzinler
                        .IgnoreQueryFilters()
                        .Where(pi => pi.AktifMi) // ✅ Sadece aktif kayıtları getir
                        .Include(pi => pi.Personel)
                        .OrderByDescending(pi => pi.BaslangicTarihi)
                        .ToListAsync();
                    return personelIzinler;

                default: // terapist
                    var terapistIzinler = await _context.TerapistIzinler
                        .IgnoreQueryFilters()
                        .Where(ti => ti.AktifMi) // ✅ Sadece aktif kayıtları getir
                        .Include(ti => ti.Terapist)
                        .OrderByDescending(ti => ti.BaslangicTarihi)
                        .ToListAsync();
                    return terapistIzinler;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "İzin kayıtları getirilirken hata oluştu. Tip: {Tip}", tip);
            throw;
        }
    }

    /// <summary>
    /// İzin kaydı oluşturur - Geliştirilmiş versiyon
    /// </summary>
    public async Task<bool> CreateAsync(string tip, int id, DateTime baslangicTarihi, DateTime bitisTarihi, 
        string izinTuru, string? aciklama, int? olusturanKullaniciId)
    {
        try
        {
            // 🔍 İzin eklenmeden ÖNCE randevu kontrolü yap
            if (tip?.ToLower() == "terapist")
            {
                var (etkilenenRandevuVar, etkilenenRandevular) = await CheckEtkilenenRandevularAsync(id, baslangicTarihi, bitisTarihi);
                if (etkilenenRandevuVar)
                {
                    _logger.LogWarning("Terapist {TerapistId} için izin eklenirken {RandevuSayisi} adet randevu etkileniyor. İzin eklenemedi.", 
                        id, etkilenenRandevular.Count);
                    
                    // Bildirim oluştur - kullanıcıya randevuları iptal etmesi veya aktarması gerektiğini bildir
                    await CreateIzinOncesiBildirimAsync(id, baslangicTarihi, bitisTarihi, etkilenenRandevular);
                    
                    return false; // İzin eklenmedi
                }
            }

            // 🔍 İzin türü parse işlemi - güvenli parse
            IzinTuru parsedIzinTuru;
            if (!Enum.TryParse<IzinTuru>(izinTuru, out parsedIzinTuru))
            {
                _logger.LogWarning("Geçersiz izin türü: {IzinTuru}, varsayılan olarak Özel İzin kullanılıyor", izinTuru);
                parsedIzinTuru = IzinTuru.OzelIznı;
            }

            _logger.LogInformation("İzin ekleme başladı. Tip: {Tip}, ID: {Id}, İzinTuru: {IzinTuru}, ParsedIzinTuru: {ParsedIzinTuru}", 
                tip, id, izinTuru, parsedIzinTuru);

            switch (tip?.ToLower())
            {
                case "personel":
                    var personelIzin = new PersonelIzin
                    {
                        PersonelId = id,
                        BaslangicTarihi = baslangicTarihi,
                        BitisTarihi = bitisTarihi,
                        IzinTuru = parsedIzinTuru,
                        Aciklama = aciklama,
                        Durum = IzinDurumu.Aktif, // ✅ Direkt aktif, onay mekanizması kaldırıldı
                        OlusturanKullaniciId = olusturanKullaniciId,
                        AktifMi = true
                    };
                    _context.PersonelIzinler.Add(personelIzin);
                    _logger.LogInformation("Personel izin entity oluşturuldu. PersonelId: {PersonelId}", id);
                    break;

                default: // terapist
                    var terapistIzin = new TerapistIzin
                    {
                        TerapistId = id,
                        BaslangicTarihi = baslangicTarihi,
                        BitisTarihi = bitisTarihi,
                        IzinTuru = parsedIzinTuru,
                        Aciklama = aciklama,
                        Durum = IzinDurumu.Aktif, // ✅ Direkt aktif, onay mekanizması kaldırıldı
                        OlusturanKullaniciId = olusturanKullaniciId,
                        AktifMi = true
                    };
                    _context.TerapistIzinler.Add(terapistIzin);
                    _logger.LogInformation("Terapist izin entity oluşturuldu. TerapistId: {TerapistId}", id);
                    break;
            }

            await _context.SaveChangesAsync();
            _logger.LogInformation("İzin veritabanına kaydedildi. Tip: {Tip}, ID: {Id}", tip, id);
            
            // Bildirim gönder
            try
            {
                await _bildirimService.IzinBildirimiGonderAsync(id, IzinBildirimTipi.TalepEdildi);
                _logger.LogInformation("İzin bildirimi gönderildi. ID: {Id}", id);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "İzin bildirimi gönderilemedi. İzin oluşturuldu ancak bildirim gönderilemedi.");
            }
            
            _logger.LogInformation("İzin talebi başarıyla oluşturuldu. Tip: {Tip}, ID: {Id}, Başlangıç: {Baslangic}, Bitiş: {Bitis}", 
                tip, id, baslangicTarihi, bitisTarihi);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "İzin talebi oluşturulurken hata oluştu. Tip: {Tip}, ID: {Id}", tip, id);
            return false;
        }
    }

    /// <summary>
    /// İzin eklenmeden önce etkilenen randevuları kontrol eder
    /// </summary>
    public async Task<(bool etkilenenRandevuVar, List<Randevu> etkilenenRandevular)> CheckEtkilenenRandevularAsync(int terapistId, DateTime baslangicTarihi, DateTime bitisTarihi)
    {
        try
        {
            var etkilenenRandevular = await _context.Randevular
                .Include(r => r.Danisan)
                .Where(r => r.TerapistId == terapistId &&
                           r.Baslangic >= baslangicTarihi &&
                           r.Baslangic <= bitisTarihi &&
                           r.AktifMi &&
                           r.RandevuDurumu != Models.Enums.RandevuDurumu.Iptal)
                .OrderBy(r => r.Baslangic)
                .ToListAsync();

            return (etkilenenRandevular.Any(), etkilenenRandevular);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Etkilenen randevular kontrol edilirken hata oluştu. Terapist ID: {TerapistId}", terapistId);
            return (false, new List<Randevu>());
        }
    }

    /// <summary>
    /// İzin öncesi bildirim oluşturur - kullanıcıya randevuları iptal etmesi gerektiğini bildirir
    /// </summary>
    private async Task CreateIzinOncesiBildirimAsync(int terapistId, DateTime baslangicTarihi, DateTime bitisTarihi, List<Randevu> etkilenenRandevular)
    {
        try
        {
            var bildirim = new TerapistIzinBildirim
            {
                TerapistId = terapistId,
                EtkilenenRandevuSayisi = etkilenenRandevular.Count,
                IzinBaslangic = baslangicTarihi,
                IzinBitis = bitisTarihi,
                Mesaj = $"İzin eklenemedi! {etkilenenRandevular.Count} randevu etkileniyor. " +
                        "Önce randevuları iptal edin veya başka terapistlere aktarın, sonra izin ekleyin.",
                Okundu = false,
                OlusturmaTarihi = DateTime.Now,
                AktifMi = true
            };

            _context.TerapistIzinBildirimleri.Add(bildirim);
            await _context.SaveChangesAsync();

            _logger.LogWarning("İzin öncesi bildirim oluşturuldu. ID: {BildirimId}, Etkilenen randevu sayısı: {RandevuSayisi}",
                bildirim.Id, etkilenenRandevular.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "İzin öncesi bildirim oluşturulurken hata oluştu. Terapist ID: {TerapistId}", terapistId);
        }
    }


    /// <summary>
    /// İzin kaydını iptal eder (soft delete)
    /// </summary>
    public async Task<bool> CancelAsync(string tip, int id, string? iptalNotu, int? iptalEdenKullaniciId)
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
                        personelIzin.Durum = IzinDurumu.Iptal; // ✅ Enum kullanımı
                        personelIzin.Aciklama = iptalNotu;
                        personelIzin.GuncellenmeTarihi = DateTime.Now;
                        personelIzin.GuncelleyenKullaniciId = iptalEdenKullaniciId;
                    }
                    break;

                default: // terapist
                    var terapistIzin = await _context.TerapistIzinler
                        .IgnoreQueryFilters()
                        .FirstOrDefaultAsync(ti => ti.Id == id);
                    if (terapistIzin != null)
                    {
                        terapistIzin.Durum = IzinDurumu.Iptal; // ✅ Enum kullanımı
                        terapistIzin.Aciklama = iptalNotu;
                        terapistIzin.GuncellenmeTarihi = DateTime.Now;
                        terapistIzin.GuncelleyenKullaniciId = iptalEdenKullaniciId;
                    }
                    break;
            }

            await _context.SaveChangesAsync();
            _logger.LogInformation("İzin kaydı iptal edildi. Tip: {Tip}, ID: {Id}", tip, id);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "İzin kaydı iptal edilirken hata oluştu. Tip: {Tip}, ID: {Id}", tip, id);
            return false;
        }
    }

    /// <summary>
    /// İzin kaydını siler (soft delete)
    /// </summary>
    public async Task<bool> DeleteAsync(string tip, int id, int? guncelleyenKullaniciId)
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
                        personelIzin.GuncelleyenKullaniciId = guncelleyenKullaniciId;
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
                        terapistIzin.GuncelleyenKullaniciId = guncelleyenKullaniciId;
                    }
                    break;
            }

            await _context.SaveChangesAsync();
            _logger.LogInformation("İzin kaydı silindi. Tip: {Tip}, ID: {Id}", tip, id);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "İzin kaydı silinirken hata oluştu. Tip: {Tip}, ID: {Id}", tip, id);
            return false;
        }
    }

    /// <summary>
    /// İzin istatistiklerini getirir
    /// </summary>
    public async Task<object> GetStatisticsAsync()
    {
        try
        {
            var terapistIzinler = await _context.TerapistIzinler
                .IgnoreQueryFilters()
                .CountAsync();

            var personelIzinler = await _context.PersonelIzinler
                .IgnoreQueryFilters()
                .CountAsync();

            var bekleyenTerapistIzinler = await _context.TerapistIzinler
                .IgnoreQueryFilters()
                .Where(i => i.Durum == IzinDurumu.Aktif) // ✅ Enum karşılaştırması
                .CountAsync();

            var bekleyenPersonelIzinler = await _context.PersonelIzinler
                .IgnoreQueryFilters()
                .Where(i => i.Durum == IzinDurumu.Aktif) // ✅ Enum karşılaştırması
                .CountAsync();

            return new
            {
                TerapistIzinSayisi = terapistIzinler,
                PersonelIzinSayisi = personelIzinler,
                BekleyenTerapistIzinSayisi = bekleyenTerapistIzinler,
                BekleyenPersonelIzinSayisi = bekleyenPersonelIzinler
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "İzin istatistikleri getirilirken hata oluştu");
            throw;
        }
    }

    /// <summary>
    /// Terapistin belirli tarihte izinde olup olmadığını kontrol eder
    /// </summary>
    public async Task<bool> IsTerapistOnLeaveAsync(int terapistId, DateTime tarih)
    {
        try
        {
            var izinVar = await _context.TerapistIzinler
                .IgnoreQueryFilters()
                .Where(ti => ti.TerapistId == terapistId && 
                           ti.Durum == IzinDurumu.Aktif && // ✅ Enum karşılaştırması
                           ti.BaslangicTarihi <= tarih && 
                           ti.BitisTarihi >= tarih)
                .AnyAsync();

            return izinVar;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Terapist izin kontrolü yapılırken hata oluştu. Terapist ID: {TerapistId}, Tarih: {Tarih}", 
                terapistId, tarih);
            return false;
        }
    }

    /// <summary>
    /// Personelin belirli tarihte izinde olup olmadığını kontrol eder
    /// </summary>
    public async Task<bool> IsPersonelOnLeaveAsync(int personelId, DateTime tarih)
    {
        try
        {
            var izinVar = await _context.PersonelIzinler
                .IgnoreQueryFilters()
                .Where(pi => pi.PersonelId == personelId && 
                           pi.Durum == IzinDurumu.Aktif && // ✅ Enum karşılaştırması
                           pi.BaslangicTarihi <= tarih && 
                           pi.BitisTarihi >= tarih)
                .AnyAsync();

            return izinVar;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Personel izin kontrolü yapılırken hata oluştu. Personel ID: {PersonelId}, Tarih: {Tarih}", 
                personelId, tarih);
            return false;
        }
    }

    /// <summary>
    /// İzin eklendiğinde etkilenen randevuları kontrol eder ve bildirim oluşturur
    /// </summary>
    private async Task CheckAndNotifyAffectedAppointments(int terapistId, DateTime baslangicTarihi, DateTime bitisTarihi)
    {
        try
        {
            // İzin tarihlerinde olan randevuları bul
            var etkilenenRandevular = await _context.Randevular
                .Include(r => r.Danisan)
                .Where(r => r.TerapistId == terapistId &&
                           r.Baslangic >= baslangicTarihi &&
                           r.Baslangic <= bitisTarihi &&
                           r.AktifMi &&
                           r.RandevuDurumu != Models.Enums.RandevuDurumu.Iptal)
                .OrderBy(r => r.Baslangic)
                .ToListAsync();

            if (!etkilenenRandevular.Any())
            {
                _logger.LogInformation("Terapist {TerapistId} için {BaslangicTarihi} - {BitisTarihi} tarihlerinde etkilenen randevu bulunamadı.",
                    terapistId, baslangicTarihi, bitisTarihi);
                return;
            }

            // Log kaydet
            _logger.LogWarning(
                "Terapist {TerapistId} için {BaslangicTarihi} - {BitisTarihi} tarihlerinde " +
                "{RandevuSayisi} adet randevu var. Aktarım gerekebilir.",
                terapistId, baslangicTarihi, bitisTarihi, etkilenenRandevular.Count
            );

            // Notification oluştur (UI'da gösterilmek üzere)
            var bildirim = new TerapistIzinBildirim
            {
                TerapistId = terapistId,
                EtkilenenRandevuSayisi = etkilenenRandevular.Count,
                IzinBaslangic = baslangicTarihi,
                IzinBitis = bitisTarihi,
                Mesaj = $"{etkilenenRandevular.Count} randevu etkileniyor. " +
                        "Lütfen randevuları başka terapistlere aktarın.",
                Okundu = false,
                OlusturmaTarihi = DateTime.Now,
                AktifMi = true
            };

            _context.TerapistIzinBildirimleri.Add(bildirim);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Terapist izin bildirimi oluşturuldu. ID: {BildirimId}, Etkilenen randevu sayısı: {RandevuSayisi}",
                bildirim.Id, etkilenenRandevular.Count);

            // Real-time notification - basit log ile değiştirildi
            _logger.LogInformation("Terapist izin bildirimi gönderildi. Terapist ID: {TerapistId}, Etkilenen randevu sayısı: {RandevuSayisi}",
                terapistId, etkilenenRandevular.Count);
            //     randevular = etkilenenRandevular.Select(r => new
            //     {
            //         id = r.Id,
            //         danisanAdi = r.Danisan?.AdSoyad,
            //         tarih = r.Baslangic
            //     }).ToList()
            // });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Etkilenen randevular kontrol edilirken hata oluştu. Terapist ID: {TerapistId}", terapistId);
        }
    }
}
