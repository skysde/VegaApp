using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using RehabilitasyonRandevuSistemi.Data;
using RehabilitasyonRandevuSistemi.Hubs;
using RehabilitasyonRandevuSistemi.Models;
using RehabilitasyonRandevuSistemi.Models.Enums;

namespace RehabilitasyonRandevuSistemi.Services;

/// <summary>
/// 🔔 Bildirim Service - Real-time bildirim sistemi implementasyonu
/// </summary>
public class BildirimService : IBildirimService
{
    private readonly ApplicationDbContext _context;
    private readonly IHubContext<BildirimHub> _hubContext;
    private readonly ILogger<BildirimService> _logger;
    private readonly BildirimTemplateService _templateService;

    public BildirimService(
        ApplicationDbContext context,
        IHubContext<BildirimHub> hubContext,
        ILogger<BildirimService> logger,
        BildirimTemplateService templateService)
    {
        _context = context;
        _hubContext = hubContext;
        _logger = logger;
        _templateService = templateService;
    }

    /// <summary>
    /// Yeni bildirim oluştur ve real-time gönder
    /// </summary>
    public async Task<Bildirim> OlusturAsync(BildirimOlusturDto dto)
    {
        try
        {
            // Kullanıcının bildirim ayarlarını kontrol et
            var ayarlar = await GetBildirimAyarlariAsync(dto.AliciKullaniciId);
            if (!ayarlar.IsBildirimTipiAktif(dto.Tip))
            {
                _logger.LogInformation("Kullanıcı {KullaniciId} {Tip} bildirimlerini kapalı", 
                    dto.AliciKullaniciId, dto.Tip);
                return null!;
            }

            // Sessiz saatleri kontrol et
            if (ayarlar.IsSessizSaat())
            {
                _logger.LogInformation("Kullanıcı {KullaniciId} sessiz saatte, bildirim gönderilmedi", 
                    dto.AliciKullaniciId);
                return null!;
            }

            // Hafta sonu kontrolü
            if (!ayarlar.IsHaftaSonuBildirimiIzinli())
            {
                _logger.LogInformation("Kullanıcı {KullaniciId} hafta sonu bildirimlerini kapalı", 
                    dto.AliciKullaniciId);
                return null!;
            }

            // Öncelik filtreleme
            if (ayarlar.SadeceYuksekOncelikli && dto.Oncelik < BildirimOnceligi.Yuksek)
            {
                _logger.LogInformation("Kullanıcı {KullaniciId} sadece yüksek öncelikli bildirimler alıyor", 
                    dto.AliciKullaniciId);
                return null!;
            }

            var bildirim = new Bildirim
            {
                AliciKullaniciId = dto.AliciKullaniciId,
                Baslik = dto.Baslik,
                Mesaj = dto.Mesaj,
                Tip = dto.Tip,
                Oncelik = dto.Oncelik,
                IlgiliEntityTipi = dto.IlgiliEntityTipi,
                IlgiliEntityId = dto.IlgiliEntityId,
                ActionUrl = dto.ActionUrl,
                IconClass = dto.IconClass ?? GetDefaultIconClass(dto.Tip),
                RenkKodu = dto.RenkKodu ?? GetDefaultRenkKodu(dto.Oncelik),
                EkstraVeriler = dto.EkstraVeriler,
                OlusturanKullaniciId = dto.OlusturanKullaniciId,
                OlusturmaTarihi = DateTime.Now
            };

            _context.Bildirimler.Add(bildirim);
            await _context.SaveChangesAsync();

            // Real-time bildirim gönder
            await BildirimHub.SendToUserAsync(_hubContext, dto.AliciKullaniciId, "YeniBildirim", new
            {
                Id = bildirim.Id,
                Baslik = bildirim.Baslik,
                Mesaj = bildirim.Mesaj,
                Tip = bildirim.Tip.ToString(),
                Oncelik = bildirim.Oncelik.ToString(),
                IconClass = bildirim.IconClass,
                RenkKodu = bildirim.RenkKodu,
                OlusturmaTarihi = bildirim.OlusturmaTarihi,
                ActionUrl = bildirim.ActionUrl
            });

            // Okunmamış sayıyı güncelle
            var okunmamisSayi = await GetOkunmamisSayiAsync(dto.AliciKullaniciId);
            await BildirimHub.SendToUserAsync(_hubContext, dto.AliciKullaniciId, "OkunmamisSayiGuncellendi", okunmamisSayi);

            _logger.LogInformation("Bildirim {BildirimId} kullanıcı {KullaniciId}'ye gönderildi", 
                bildirim.Id, dto.AliciKullaniciId);

            return bildirim;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Bildirim oluşturma sırasında hata oluştu");
            throw;
        }
    }

    /// <summary>
    /// Kullanıcının bildirimlerini getir
    /// </summary>
    public async Task<List<Bildirim>> GetKullaniciBildirimleriAsync(int kullaniciId, int skip = 0, int take = 20)
    {
        return await _context.Bildirimler
            .Where(b => b.AliciKullaniciId == kullaniciId)
            .OrderByDescending(b => b.OlusturmaTarihi)
            .Skip(skip)
            .Take(take)
            .ToListAsync();
    }

    /// <summary>
    /// Okunmamış bildirimleri getir
    /// </summary>
    public async Task<List<Bildirim>> GetOkunmamislarAsync(int kullaniciId)
    {
        return await _context.Bildirimler
            .Where(b => b.AliciKullaniciId == kullaniciId && !b.OkunduMu)
            .OrderByDescending(b => b.OlusturmaTarihi)
            .ToListAsync();
    }

    /// <summary>
    /// Okunmamış bildirim sayısını getir
    /// </summary>
    public async Task<int> GetOkunmamisSayiAsync(int kullaniciId)
    {
        return await _context.Bildirimler
            .CountAsync(b => b.AliciKullaniciId == kullaniciId && !b.OkunduMu);
    }

    /// <summary>
    /// Bildirimi okundu olarak işaretle
    /// </summary>
    public async Task OkunduOlarakIsaretleAsync(int bildirimId, int kullaniciId)
    {
        var bildirim = await _context.Bildirimler
            .FirstOrDefaultAsync(b => b.Id == bildirimId && b.AliciKullaniciId == kullaniciId);

        if (bildirim != null && !bildirim.OkunduMu)
        {
            bildirim.OkunduMu = true;
            bildirim.OkunmaTarihi = DateTime.Now;
            await _context.SaveChangesAsync();

            _logger.LogInformation("Bildirim {BildirimId} okundu olarak işaretlendi", bildirimId);
        }
    }

    /// <summary>
    /// Tüm bildirimleri okundu olarak işaretle
    /// </summary>
    public async Task TumunuOkunduIsaretleAsync(int kullaniciId)
    {
        var bildirimler = await _context.Bildirimler
            .Where(b => b.AliciKullaniciId == kullaniciId && !b.OkunduMu)
            .ToListAsync();

        foreach (var bildirim in bildirimler)
        {
            bildirim.OkunduMu = true;
            bildirim.OkunmaTarihi = DateTime.Now;
        }

        await _context.SaveChangesAsync();
        _logger.LogInformation("Kullanıcı {KullaniciId} tüm bildirimlerini okundu olarak işaretledi", kullaniciId);
    }

    /// <summary>
    /// Bildirimi sil
    /// </summary>
    public async Task SilAsync(int bildirimId, int kullaniciId)
    {
        var bildirim = await _context.Bildirimler
            .FirstOrDefaultAsync(b => b.Id == bildirimId && b.AliciKullaniciId == kullaniciId);

        if (bildirim != null)
        {
            _context.Bildirimler.Remove(bildirim);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Bildirim {BildirimId} silindi", bildirimId);
        }
    }

    /// <summary>
    /// Role göre bildirim gönder
    /// </summary>
    public async Task RoleGoreGonderAsync(string rolAdi, BildirimOlusturDto dto)
    {
        var kullanicilar = await _context.Kullanicilar
            .Where(k => k.Rol.Ad == rolAdi)
            .Select(k => k.Id)
            .ToListAsync();

        foreach (var kullaniciId in kullanicilar)
        {
            dto.AliciKullaniciId = kullaniciId;
            await OlusturAsync(dto);
        }

        _logger.LogInformation("{RolAdi} rolündeki {KullaniciSayisi} kullanıcıya bildirim gönderildi", 
            rolAdi, kullanicilar.Count);
    }

    /// <summary>
    /// Tüm kullanıcılara bildirim gönder
    /// </summary>
    public async Task TumKullanicilaragGonderAsync(BildirimOlusturDto dto)
    {
        var kullanicilar = await _context.Kullanicilar
            .Select(k => k.Id)
            .ToListAsync();

        foreach (var kullaniciId in kullanicilar)
        {
            dto.AliciKullaniciId = kullaniciId;
            await OlusturAsync(dto);
        }

        _logger.LogInformation("Tüm {KullaniciSayisi} kullanıcıya bildirim gönderildi", kullanicilar.Count);
    }

    /// <summary>
    /// Devamsızlık bildirimi gönder
    /// </summary>
    public async Task DevamsizlikBildirimiGonderAsync(int devamsizlikId, DevamsizlikTipi tip)
    {
        try
        {
            // Devamsızlık detaylarını al
            var devamsizlik = await GetDevamsizlikDetaylariAsync(devamsizlikId, tip);
            if (devamsizlik == null) return;

            // Admin ve Yetkili'ye bildir
            var dto = new BildirimOlusturDto
            {
                Baslik = "Yeni Devamsızlık Kaydı",
                Mesaj = _templateService.DevamsizlikOlusturuldu(devamsizlik.KisiAdi, devamsizlik.Tarih),
                Tip = BildirimTipi.Devamsizlik,
                Oncelik = BildirimOnceligi.Normal,
                IlgiliEntityTipi = "Devamsizlik",
                IlgiliEntityId = devamsizlikId,
                ActionUrl = $"/Devamsizlik/Detay/{devamsizlikId}",
                IconClass = "fas fa-user-times",
                RenkKodu = "warning"
            };

            await RoleGoreGonderAsync("Admin", dto);
            await RoleGoreGonderAsync("Yetkili", dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Devamsızlık bildirimi gönderme sırasında hata oluştu. DevamsizlikId: {DevamsizlikId}", devamsizlikId);
        }
    }

    /// <summary>
    /// Randevu bildirimi gönder
    /// </summary>
    public async Task RandevuBildirimiGonderAsync(int randevuId, RandevuBildirimTipi bildirimTip)
    {
        try
        {
            var randevu = await GetRandevuDetaylariAsync(randevuId);
            if (randevu == null) return;

            var dto = new BildirimOlusturDto
            {
                Baslik = GetRandevuBildirimBaslik(bildirimTip),
                Mesaj = GetRandevuBildirimMesaj(bildirimTip, randevu),
                Tip = BildirimTipi.Randevu,
                Oncelik = GetRandevuBildirimOncelik(bildirimTip),
                IlgiliEntityTipi = "Randevu",
                IlgiliEntityId = randevuId,
                ActionUrl = $"/Randevu/Detay/{randevuId}",
                IconClass = GetRandevuBildirimIcon(bildirimTip),
                RenkKodu = GetRandevuBildirimRenk(bildirimTip)
            };

            await RoleGoreGonderAsync("Admin", dto);
            await RoleGoreGonderAsync("Yetkili", dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Randevu bildirimi gönderme sırasında hata oluştu. RandevuId: {RandevuId}", randevuId);
        }
    }

    /// <summary>
    /// Ödeme bildirimi gönder
    /// </summary>
    public async Task OdemeBildirimiGonderAsync(int odemeId, OdemeBildirimTipi bildirimTip)
    {
        try
        {
            var odeme = await GetOdemeDetaylariAsync(odemeId);
            if (odeme == null) return;

            var dto = new BildirimOlusturDto
            {
                Baslik = GetOdemeBildirimBaslik(bildirimTip),
                Mesaj = GetOdemeBildirimMesaj(bildirimTip, odeme),
                Tip = BildirimTipi.Odeme,
                Oncelik = GetOdemeBildirimOncelik(bildirimTip),
                IlgiliEntityTipi = "Odeme",
                IlgiliEntityId = odemeId,
                ActionUrl = $"/Odeme/Detay/{odemeId}",
                IconClass = GetOdemeBildirimIcon(bildirimTip),
                RenkKodu = GetOdemeBildirimRenk(bildirimTip)
            };

            await RoleGoreGonderAsync("Admin", dto);
            await RoleGoreGonderAsync("Yetkili", dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ödeme bildirimi gönderme sırasında hata oluştu. OdemeId: {OdemeId}", odemeId);
        }
    }

    /// <summary>
    /// İzin bildirimi gönder
    /// </summary>
    public async Task IzinBildirimiGonderAsync(int izinId, IzinBildirimTipi bildirimTip)
    {
        try
        {
            var izin = await GetIzinDetaylariAsync(izinId);
            if (izin == null) return;

            var dto = new BildirimOlusturDto
            {
                Baslik = GetIzinBildirimBaslik(bildirimTip),
                Mesaj = GetIzinBildirimMesaj(bildirimTip, izin),
                Tip = BildirimTipi.Izin,
                Oncelik = GetIzinBildirimOncelik(bildirimTip),
                IlgiliEntityTipi = "Izin",
                IlgiliEntityId = izinId,
                ActionUrl = $"/Izin/Detay/{izinId}",
                IconClass = GetIzinBildirimIcon(bildirimTip),
                RenkKodu = GetIzinBildirimRenk(bildirimTip)
            };

            await RoleGoreGonderAsync("Admin", dto);
            await RoleGoreGonderAsync("Yetkili", dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "İzin bildirimi gönderme sırasında hata oluştu. IzinId: {IzinId}", izinId);
        }
    }

    /// <summary>
    /// Bildirim ayarlarını getir
    /// </summary>
    public async Task<BildirimAyarlari> GetBildirimAyarlariAsync(int kullaniciId)
    {
        var ayarlar = await _context.BildirimAyarlari
            .FirstOrDefaultAsync(ba => ba.KullaniciId == kullaniciId);

        if (ayarlar == null)
        {
            ayarlar = new BildirimAyarlari
            {
                KullaniciId = kullaniciId
            };
            ayarlar.SetDefaultAyarlar();
            _context.BildirimAyarlari.Add(ayarlar);
            await _context.SaveChangesAsync();
        }

        return ayarlar;
    }

    /// <summary>
    /// Bildirim ayarını güncelle
    /// </summary>
    public async Task BildirimAyariniGuncelleAsync(int kullaniciId, string ayarTipi, bool aktif)
    {
        var ayarlar = await GetBildirimAyarlariAsync(kullaniciId);
        
        switch (ayarTipi.ToLower())
        {
            case "devamsizlik":
                ayarlar.DevamsizlikBildirimleri = aktif;
                break;
            case "randevu":
                ayarlar.RandevuBildirimleri = aktif;
                break;
            case "odeme":
                ayarlar.OdemeBildirimleri = aktif;
                break;
            case "izin":
                ayarlar.IzinBildirimleri = aktif;
                break;
            case "sistem":
                ayarlar.SistemBildirimleri = aktif;
                break;
        }

        ayarlar.GuncellenmeTarihi = DateTime.Now;
        await _context.SaveChangesAsync();
    }

    /// <summary>
    /// Bildirim ayarlarını kaydet
    /// </summary>
    public async Task BildirimAyarlariniKaydetAsync(BildirimAyarlari ayarlar)
    {
        ayarlar.GuncellenmeTarihi = DateTime.Now;
        await _context.SaveChangesAsync();
    }

    /// <summary>
    /// Bildirim istatistiklerini getir
    /// </summary>
    public async Task<BildirimIstatistikleri> GetIstatistiklerAsync(int kullaniciId)
    {
        var bugun = DateTime.Today;
        var buHafta = bugun.AddDays(-(int)bugun.DayOfWeek);
        var buAy = new DateTime(bugun.Year, bugun.Month, 1);

        var bildirimler = await _context.Bildirimler
            .Where(b => b.AliciKullaniciId == kullaniciId)
            .ToListAsync();

        return new BildirimIstatistikleri
        {
            ToplamBildirim = bildirimler.Count,
            OkunmamisBildirim = bildirimler.Count(b => !b.OkunduMu),
            OkunmusBildirim = bildirimler.Count(b => b.OkunduMu),
            BugunGelenBildirim = bildirimler.Count(b => b.OlusturmaTarihi.Date == bugun),
            BuHaftaGelenBildirim = bildirimler.Count(b => b.OlusturmaTarihi >= buHafta),
            BuAyGelenBildirim = bildirimler.Count(b => b.OlusturmaTarihi >= buAy),
            TipBazliSayilar = bildirimler.GroupBy(b => b.Tip).ToDictionary(g => g.Key, g => g.Count()),
            OncelikBazliSayilar = bildirimler.GroupBy(b => b.Oncelik).ToDictionary(g => g.Key, g => g.Count())
        };
    }

    /// <summary>
    /// Son bildirimleri getir
    /// </summary>
    public async Task<List<Bildirim>> GetSonBildirimlerAsync(int kullaniciId, int adet = 10)
    {
        return await _context.Bildirimler
            .Where(b => b.AliciKullaniciId == kullaniciId)
            .OrderByDescending(b => b.OlusturmaTarihi)
            .Take(adet)
            .ToListAsync();
    }

    /// <summary>
    /// Eski bildirimleri temizle
    /// </summary>
    public async Task EskiBildirimleriTemizleAsync(int gunSayisi = 30)
    {
        var tarih = DateTime.Now.AddDays(-gunSayisi);
        var eskiBildirimler = await _context.Bildirimler
            .Where(b => b.OlusturmaTarihi < tarih)
            .ToListAsync();

        _context.Bildirimler.RemoveRange(eskiBildirimler);
        await _context.SaveChangesAsync();

        _logger.LogInformation("{Adet} eski bildirim temizlendi", eskiBildirimler.Count);
    }

    /// <summary>
    /// Kullanıcının tüm bildirimlerini temizle
    /// </summary>
    public async Task KullaniciBildirimleriniTemizleAsync(int kullaniciId)
    {
        var bildirimler = await _context.Bildirimler
            .Where(b => b.AliciKullaniciId == kullaniciId)
            .ToListAsync();

        _context.Bildirimler.RemoveRange(bildirimler);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Kullanıcı {KullaniciId} tüm bildirimleri temizlendi", kullaniciId);
    }

    #region Helper Methods

    private string GetDefaultIconClass(BildirimTipi tip)
    {
        return tip switch
        {
            BildirimTipi.Devamsizlik => "fas fa-user-times",
            BildirimTipi.Randevu => "fas fa-calendar-alt",
            BildirimTipi.Odeme => "fas fa-money-bill-wave",
            BildirimTipi.Izin => "fas fa-calendar-check",
            BildirimTipi.Sistem => "fas fa-cog",
            _ => "fas fa-bell"
        };
    }

    private string GetDefaultRenkKodu(BildirimOnceligi oncelik)
    {
        return oncelik switch
        {
            BildirimOnceligi.Dusuk => "secondary",
            BildirimOnceligi.Normal => "primary",
            BildirimOnceligi.Yuksek => "warning",
            BildirimOnceligi.Kritik => "danger",
            _ => "primary"
        };
    }

    // Devamsızlık detayları için helper metodlar
    private Task<dynamic?> GetDevamsizlikDetaylariAsync(int devamsizlikId, DevamsizlikTipi tip)
    {
        // Bu metod gerçek implementasyonda devamsızlık detaylarını getirecek
        return Task.FromResult<dynamic?>(new { KisiAdi = "Test Kişi", Tarih = DateTime.Now });
    }

    // Randevu detayları için helper metodlar
    private Task<dynamic?> GetRandevuDetaylariAsync(int randevuId)
    {
        // Bu metod gerçek implementasyonda randevu detaylarını getirecek
        return Task.FromResult<dynamic?>(new { DanisanAdi = "Test Danışan", Tarih = DateTime.Now });
    }

    // Ödeme detayları için helper metodlar
    private Task<dynamic?> GetOdemeDetaylariAsync(int odemeId)
    {
        // Bu metod gerçek implementasyonda ödeme detaylarını getirecek
        return Task.FromResult<dynamic?>(new { DanisanAdi = "Test Danışan", Tutar = 100.0m });
    }

    // İzin detayları için helper metodlar
    private Task<dynamic?> GetIzinDetaylariAsync(int izinId)
    {
        // Bu metod gerçek implementasyonda izin detaylarını getirecek
        return Task.FromResult<dynamic?>(new { PersonelAdi = "Test Personel", BaslangicTarihi = DateTime.Now });
    }

    // Randevu bildirim helper metodları
    private string GetRandevuBildirimBaslik(RandevuBildirimTipi tip) => tip switch
    {
        RandevuBildirimTipi.Olusturuldu => "Yeni Randevu",
        RandevuBildirimTipi.Guncellendi => "Randevu Güncellendi",
        RandevuBildirimTipi.IptalEdildi => "Randevu İptal Edildi",
        _ => "Randevu Bildirimi"
    };

    private string GetRandevuBildirimMesaj(RandevuBildirimTipi tip, dynamic randevu) => tip switch
    {
        RandevuBildirimTipi.Olusturuldu => $"{randevu.DanisanAdi} için yeni randevu oluşturuldu",
        RandevuBildirimTipi.Guncellendi => $"{randevu.DanisanAdi} randevusu güncellendi",
        RandevuBildirimTipi.IptalEdildi => $"{randevu.DanisanAdi} randevusu iptal edildi",
        _ => "Randevu bildirimi"
    };

    private BildirimOnceligi GetRandevuBildirimOncelik(RandevuBildirimTipi tip) => tip switch
    {
        RandevuBildirimTipi.IptalEdildi => BildirimOnceligi.Normal,
        _ => BildirimOnceligi.Normal
    };

    private string GetRandevuBildirimIcon(RandevuBildirimTipi tip) => tip switch
    {
        RandevuBildirimTipi.Olusturuldu => "fas fa-calendar-plus",
        RandevuBildirimTipi.Guncellendi => "fas fa-calendar-edit",
        RandevuBildirimTipi.IptalEdildi => "fas fa-calendar-times",
        _ => "fas fa-calendar"
    };

    private string GetRandevuBildirimRenk(RandevuBildirimTipi tip) => tip switch
    {
        RandevuBildirimTipi.IptalEdildi => "warning",
        _ => "primary"
    };

    // Ödeme bildirim helper metodları
    private string GetOdemeBildirimBaslik(OdemeBildirimTipi tip) => tip switch
    {
        OdemeBildirimTipi.Alindi => "Ödeme Alındı",
        _ => "Ödeme Bildirimi"
    };

    private string GetOdemeBildirimMesaj(OdemeBildirimTipi tip, dynamic odeme) => tip switch
    {
        OdemeBildirimTipi.Alindi => $"{odeme.DanisanAdi} için {odeme.Tutar:C2} ödeme alındı",
        _ => "Ödeme bildirimi"
    };

    private BildirimOnceligi GetOdemeBildirimOncelik(OdemeBildirimTipi tip) => tip switch
    {
        _ => BildirimOnceligi.Normal
    };

    private string GetOdemeBildirimIcon(OdemeBildirimTipi tip) => tip switch
    {
        OdemeBildirimTipi.Alindi => "fas fa-money-bill-wave",
        _ => "fas fa-money-bill"
    };

    private string GetOdemeBildirimRenk(OdemeBildirimTipi tip) => tip switch
    {
        OdemeBildirimTipi.Alindi => "success",
        _ => "primary"
    };

    // İzin bildirim helper metodları
    private string GetIzinBildirimBaslik(IzinBildirimTipi tip) => tip switch
    {
        IzinBildirimTipi.TalepEdildi => "İzin Talebi",
        _ => "İzin Bildirimi"
    };

    private string GetIzinBildirimMesaj(IzinBildirimTipi tip, dynamic izin) => tip switch
    {
        IzinBildirimTipi.TalepEdildi => $"{izin.PersonelAdi} izin talebi oluşturdu",
        _ => "İzin bildirimi"
    };

    private BildirimOnceligi GetIzinBildirimOncelik(IzinBildirimTipi tip) => tip switch
    {
        IzinBildirimTipi.TalepEdildi => BildirimOnceligi.Normal,
        _ => BildirimOnceligi.Normal
    };

    private string GetIzinBildirimIcon(IzinBildirimTipi tip) => tip switch
    {
        IzinBildirimTipi.TalepEdildi => "fas fa-calendar-plus",
        _ => "fas fa-calendar"
    };

    private string GetIzinBildirimRenk(IzinBildirimTipi tip) => tip switch
    {
        _ => "primary"
    };

    #endregion
}