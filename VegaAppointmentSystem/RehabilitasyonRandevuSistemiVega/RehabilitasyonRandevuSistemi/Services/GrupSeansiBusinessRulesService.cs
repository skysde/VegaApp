using Microsoft.EntityFrameworkCore;
using RehabilitasyonRandevuSistemi.Data;
using RehabilitasyonRandevuSistemi.Models;
using RehabilitasyonRandevuSistemi.Models.Enums;

namespace RehabilitasyonRandevuSistemi.Services;

/// <summary>
/// 🏗️ Grup seansı business rules implementasyonu
/// </summary>
public class GrupSeansiBusinessRulesService : IGrupSeansiBusinessRulesService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<GrupSeansiBusinessRulesService> _logger;

    public GrupSeansiBusinessRulesService(ApplicationDbContext context, ILogger<GrupSeansiBusinessRulesService> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// ✅ Katılımcı ekleme validasyonu
    /// </summary>
    public async Task<(bool IsValid, string Message)> ValidateKatilimciEkleAsync(int randevuId, int danisanId)
    {
        try
        {
            // Randevu var mı ve grup seansı mı kontrol et
            var randevu = await _context.Randevular
                .FirstOrDefaultAsync(r => r.Id == randevuId && r.GrupSeansiMi && r.AktifMi);

            if (randevu == null)
            {
                return (false, "Grup seansı bulunamadı veya aktif değil.");
            }

            // Danışan var mı kontrol et
            var danisan = await _context.Danisanlar
                .FirstOrDefaultAsync(d => d.Id == danisanId && d.AktifMi);

            if (danisan == null)
            {
                return (false, "Danışan bulunamadı veya aktif değil.");
            }

            // Zaten katılımcı mı kontrol et
            var mevcutKatilimci = await _context.GrupSeansiKatilimcilar
                .FirstOrDefaultAsync(gk => gk.RandevuId == randevuId && gk.DanisanId == danisanId && gk.AktifMi);

            if (mevcutKatilimci != null)
            {
                return (false, "Danışan zaten bu grup seansına kayıtlı.");
            }

            // Kapasite kontrolü
            var mevcutKatilimciSayisi = await _context.GrupSeansiKatilimcilar
                .CountAsync(gk => gk.RandevuId == randevuId && gk.AktifMi);

            if (mevcutKatilimciSayisi >= randevu.MaksimumKatilimci)
            {
                return (false, $"Grup seansı kapasitesi dolu. Maksimum katılımcı sayısı: {randevu.MaksimumKatilimci}");
            }

            // Danışan çakışma kontrolü
            var cakismaKontrolu = await ValidateDanisanCakismasiAsync(danisanId, randevu.Baslangic, randevu.Bitis, randevuId);
            if (!cakismaKontrolu.IsValid)
            {
                return cakismaKontrolu;
            }

            return (true, "Katılımcı eklenebilir.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Katılımcı ekleme validasyonu sırasında hata oluştu: Randevu ID {randevuId}, Danışan ID {danisanId}");
            return (false, "Validasyon sırasında bir hata oluştu.");
        }
    }

    /// <summary>
    /// 📊 Kapasite kontrolü
    /// </summary>
    public async Task<(bool IsValid, string Message)> ValidateKapasiteMusaitMiAsync(int randevuId)
    {
        try
        {
            var randevu = await _context.Randevular
                .FirstOrDefaultAsync(r => r.Id == randevuId && r.GrupSeansiMi && r.AktifMi);

            if (randevu == null)
            {
                return (false, "Grup seansı bulunamadı.");
            }

            var mevcutKatilimciSayisi = await _context.GrupSeansiKatilimcilar
                .CountAsync(gk => gk.RandevuId == randevuId && gk.AktifMi);

            if (mevcutKatilimciSayisi >= randevu.MaksimumKatilimci)
            {
                return (false, $"Grup seansı kapasitesi dolu. Mevcut: {mevcutKatilimciSayisi}, Maksimum: {randevu.MaksimumKatilimci}");
            }

            return (true, $"Kapasite müsait. Mevcut: {mevcutKatilimciSayisi}, Maksimum: {randevu.MaksimumKatilimci}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Kapasite kontrolü sırasında hata oluştu: Randevu ID {randevuId}");
            return (false, "Kapasite kontrolü sırasında bir hata oluştu.");
        }
    }

    /// <summary>
    /// ⚠️ Danışan çakışma kontrolü
    /// </summary>
    public async Task<(bool IsValid, string Message)> ValidateDanisanCakismasiAsync(int danisanId, DateTime baslangic, DateTime bitis, int? haricTutulanRandevuId = null)
    {
        try
        {
            var query = _context.Randevular
                .Where(r => r.DanisanId == danisanId && 
                           r.AktifMi && 
                           r.RandevuDurumu != RandevuDurumu.Iptal &&
                           ((r.Baslangic < bitis && r.Bitis > baslangic) ||
                            (r.Baslangic == baslangic && r.Bitis == bitis)));

            if (haricTutulanRandevuId.HasValue)
            {
                query = query.Where(r => r.Id != haricTutulanRandevuId.Value);
            }

            var cakisanRandevu = await query.FirstOrDefaultAsync();

            if (cakisanRandevu != null)
            {
                var cakisanTarih = cakisanRandevu.Baslangic.ToString("dd.MM.yyyy HH:mm");
                return (false, $"Danışanın {cakisanTarih} tarihinde başka bir randevusu bulunmaktadır.");
            }

            return (true, "Danışan için çakışma yok.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Danışan çakışma kontrolü sırasında hata oluştu: Danışan ID {danisanId}");
            return (false, "Çakışma kontrolü sırasında bir hata oluştu.");
        }
    }

    /// <summary>
    /// 🚫 Grup seansı iptal validasyonu
    /// </summary>
    public async Task<(bool IsValid, string Message)> ValidateGrupSeansiIptalAsync(int randevuId)
    {
        try
        {
            var randevu = await _context.Randevular
                .Include(r => r.GrupKatilimcilar.Where(gk => gk.AktifMi))
                .FirstOrDefaultAsync(r => r.Id == randevuId && r.GrupSeansiMi && r.AktifMi);

            if (randevu == null)
            {
                return (false, "Grup seansı bulunamadı.");
            }

            // Zaten iptal edilmiş mi kontrol et
            if (randevu.RandevuDurumu == RandevuDurumu.Iptal)
            {
                return (false, "Grup seansı zaten iptal edilmiş.");
            }

            // Geçmiş tarihli randevu mu kontrol et
            if (randevu.Baslangic < DateTime.Now)
            {
                return (false, "Geçmiş tarihli grup seansları iptal edilemez.");
            }

            // Katılımcı sayısı kontrolü
            var katilimciSayisi = randevu.GrupKatilimcilar.Count;
            if (katilimciSayisi > 0)
            {
                return (true, $"Grup seansı iptal edilebilir. {katilimciSayisi} katılımcıya bildirim gönderilecek.");
            }

            return (true, "Grup seansı iptal edilebilir.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Grup seansı iptal validasyonu sırasında hata oluştu: Randevu ID {randevuId}");
            return (false, "İptal validasyonu sırasında bir hata oluştu.");
        }
    }

    /// <summary>
    /// 🔄 Grup seansı güncelleme validasyonu
    /// </summary>
    public async Task<(bool IsValid, string Message)> ValidateGrupSeansiGuncellemeAsync(int randevuId, DateTime yeniBaslangic, DateTime yeniBitis, int? yeniMaksimumKatilimci)
    {
        try
        {
            var randevu = await _context.Randevular
                .Include(r => r.GrupKatilimcilar.Where(gk => gk.AktifMi))
                .FirstOrDefaultAsync(r => r.Id == randevuId && r.GrupSeansiMi && r.AktifMi);

            if (randevu == null)
            {
                return (false, "Grup seansı bulunamadı.");
            }

            // Tarih validasyonu
            if (yeniBaslangic >= yeniBitis)
            {
                return (false, "Başlangıç tarihi bitiş tarihinden önce olmalıdır.");
            }

            // Geçmiş tarih kontrolü
            if (yeniBaslangic < DateTime.Now.AddMinutes(-5))
            {
                return (false, "Geçmiş bir tarihe grup seansı oluşturulamaz.");
            }

            // Maksimum katılımcı kontrolü
            if (yeniMaksimumKatilimci.HasValue)
            {
                var mevcutKatilimciSayisi = randevu.GrupKatilimcilar.Count;
                if (mevcutKatilimciSayisi > yeniMaksimumKatilimci.Value)
                {
                    return (false, $"Mevcut katılımcı sayısı ({mevcutKatilimciSayisi}) yeni maksimum katılımcı sayısından ({yeniMaksimumKatilimci.Value}) fazla.");
                }
            }

            // Terapist çakışma kontrolü
            var terapistCakisma = await _context.Randevular
                .AnyAsync(r => r.TerapistId == randevu.TerapistId &&
                              r.AktifMi &&
                              r.Id != randevuId &&
                              r.RandevuDurumu != RandevuDurumu.Iptal &&
                              ((r.Baslangic < yeniBitis && r.Bitis > yeniBaslangic) ||
                               (r.Baslangic == yeniBaslangic && r.Bitis == yeniBitis)));

            if (terapistCakisma)
            {
                return (false, "Terapistin bu saatler arasında başka bir randevusu bulunmaktadır.");
            }

            // Katılımcı çakışma kontrolü
            foreach (var katilimci in randevu.GrupKatilimcilar)
            {
                var danisanCakisma = await ValidateDanisanCakismasiAsync(katilimci.DanisanId, yeniBaslangic, yeniBitis, randevuId);
                if (!danisanCakisma.IsValid)
                {
                    return (false, $"Katılımcı {katilimci.Danisan?.AdSoyad}: {danisanCakisma.Message}");
                }
            }

            return (true, "Grup seansı güncellenebilir.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Grup seansı güncelleme validasyonu sırasında hata oluştu: Randevu ID {randevuId}");
            return (false, "Güncelleme validasyonu sırasında bir hata oluştu.");
        }
    }

    /// <summary>
    /// 💰 Ücret validasyonu
    /// </summary>
    public Task<(bool IsValid, string Message)> ValidateUcretAsync(decimal ucret, int randevuId)
    {
        try
        {
            if (ucret <= 0)
            {
                return Task.FromResult((false, "Ücret 0'dan büyük olmalıdır."));
            }

            if (ucret > 99999.99m)
            {
                return Task.FromResult((false, "Ücret 99.999,99 TL'den fazla olamaz."));
            }

            return Task.FromResult((true, "Ücret geçerli."));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Ücret validasyonu sırasında hata oluştu: Ücret {ucret}, Randevu ID {randevuId}");
            return Task.FromResult((false, "Ücret validasyonu sırasında bir hata oluştu."));
        }
    }

    /// <summary>
    /// 📅 Tarih validasyonu
    /// </summary>
    public Task<(bool IsValid, string Message)> ValidateTarihAsync(DateTime baslangic, DateTime bitis, int terapistId)
    {
        try
        {
            if (baslangic >= bitis)
            {
                return Task.FromResult((false, "Başlangıç tarihi bitiş tarihinden önce olmalıdır."));
            }

            if (baslangic < DateTime.Now.AddMinutes(-5))
            {
                return Task.FromResult((false, "Geçmiş bir tarihe randevu oluşturulamaz."));
            }

            // Terapist çalışma saatleri kontrolü (basit bir kontrol)
            if (baslangic.Hour < 9 || bitis.Hour > 18)
            {
                return Task.FromResult((false, "Randevu saatleri 09:00 - 18:00 arasında olmalıdır."));
            }

            return Task.FromResult((true, "Tarih geçerli."));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Tarih validasyonu sırasında hata oluştu: Başlangıç {baslangic}, Bitiş {bitis}, Terapist ID {terapistId}");
            return Task.FromResult((false, "Tarih validasyonu sırasında bir hata oluştu."));
        }
    }

    /// <summary>
    /// 👥 Minimum katılımcı kontrolü
    /// </summary>
    public Task<(bool IsValid, string Message)> ValidateMinimumKatilimciAsync(int randevuId, int mevcutKatilimciSayisi)
    {
        try
        {
            const int minimumKatilimci = 2;

            if (mevcutKatilimciSayisi < minimumKatilimci)
            {
                return Task.FromResult((false, $"Grup seansı için en az {minimumKatilimci} katılımcı gereklidir. Mevcut: {mevcutKatilimciSayisi}"));
            }

            return Task.FromResult((true, "Minimum katılımcı sayısı yeterli."));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Minimum katılımcı kontrolü sırasında hata oluştu: Randevu ID {randevuId}, Mevcut katılımcı {mevcutKatilimciSayisi}");
            return Task.FromResult((false, "Minimum katılımcı kontrolü sırasında bir hata oluştu."));
        }
    }

    /// <summary>
    /// 🔍 Genel business rules kontrolü
    /// </summary>
    public async Task<(bool IsValid, string Message)> ValidateGenelKurallarAsync(int randevuId, int danisanId, decimal ucret)
    {
        try
        {
            // Ücret validasyonu
            var ucretValidasyonu = await ValidateUcretAsync(ucret, randevuId);
            if (!ucretValidasyonu.IsValid)
            {
                return ucretValidasyonu;
            }

            // Katılımcı ekleme validasyonu
            var katilimciValidasyonu = await ValidateKatilimciEkleAsync(randevuId, danisanId);
            if (!katilimciValidasyonu.IsValid)
            {
                return katilimciValidasyonu;
            }

            return (true, "Tüm business rules geçerli.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Genel business rules kontrolü sırasında hata oluştu: Randevu ID {randevuId}, Danışan ID {danisanId}, Ücret {ucret}");
            return (false, "Genel business rules kontrolü sırasında bir hata oluştu.");
        }
    }
}
