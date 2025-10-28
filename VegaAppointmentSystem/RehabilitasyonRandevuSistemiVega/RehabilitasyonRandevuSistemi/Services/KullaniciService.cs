using Microsoft.EntityFrameworkCore;
using RehabilitasyonRandevuSistemi.Data;
using RehabilitasyonRandevuSistemi.Models;
using RehabilitasyonRandevuSistemi.Models.ViewModels;
using BCrypt.Net;

namespace RehabilitasyonRandevuSistemi.Services;

/// <summary>
/// 👤 Kullanıcı işlemleri için servis implementasyonu
/// </summary>
public class KullaniciService : IKullaniciService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<KullaniciService> _logger;

    public KullaniciService(IUnitOfWork unitOfWork, ILogger<KullaniciService> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    /// <summary>
    /// 📋 Kullanıcı listesini getirir (sayfalama ile)
    /// </summary>
    public async Task<(List<Kullanici> kullanicilar, int toplamSayfa)> GetKullanicilarAsync(int sayfa = 1, int sayfaBoyutu = 10)
    {
        try
        {
            var kullanicilar = await _unitOfWork.Kullanicilar.FindAsync(k => k.AktifMi);
            
            var toplamKayit = kullanicilar.Count;
            var toplamSayfa = (int)Math.Ceiling((double)toplamKayit / sayfaBoyutu);
            
            var sayfalanmisKullanicilar = kullanicilar
                .Skip((sayfa - 1) * sayfaBoyutu)
                .Take(sayfaBoyutu)
                .ToList();

            return (sayfalanmisKullanicilar, toplamSayfa);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Kullanıcı listesi alınırken hata oluştu");
            return (new List<Kullanici>(), 0);
        }
    }

    /// <summary>
    /// 🔍 Kullanıcı detayını getirir
    /// </summary>
    public async Task<Kullanici?> GetKullaniciByIdAsync(int id)
    {
        try
        {
            var kullanicilar = await _unitOfWork.Kullanicilar.FindAsync(k => k.Id == id && k.AktifMi);
            return kullanicilar.FirstOrDefault();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Kullanıcı detayı alınırken hata oluştu");
            return null;
        }
    }

    /// <summary>
    /// 🔍 Kullanıcı adına göre kullanıcı getirir
    /// </summary>
    public async Task<Kullanici?> GetKullaniciByUsernameAsync(string kullaniciAdi)
    {
        try
        {
            var kullanicilar = await _unitOfWork.Kullanicilar.FindAsync(k => k.KullaniciAdi == kullaniciAdi && k.AktifMi);
            return kullanicilar.FirstOrDefault();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Kullanıcı adına göre arama yapılırken hata oluştu");
            return null;
        }
    }

    /// <summary>
    /// ➕ Yeni kullanıcı oluşturur
    /// </summary>
    public async Task<(bool basarili, string mesaj, int? kullaniciId)> CreateKullaniciAsync(KullaniciViewModel model, int olusturanKullaniciId)
    {
        try
        {
            // Kullanıcı adı benzersizlik kontrolü
            var mevcutKullanici = await GetKullaniciByUsernameAsync(model.KullaniciAdi);
            if (mevcutKullanici != null)
            {
                return (false, "Bu kullanıcı adı zaten kullanılıyor.", null);
            }

            var kullanici = new Kullanici
            {
                KullaniciAdi = model.KullaniciAdi,
                AdSoyad = model.AdSoyad,
                ParolaHash = BCrypt.Net.BCrypt.HashPassword(model.Sifre),
                RolId = model.RolId,
                AktifMi = model.AktifMi,
                OlusturanKullaniciId = olusturanKullaniciId,
                OlusturmaTarihi = DateTime.Now
            };

            await _unitOfWork.Kullanicilar.AddAsync(kullanici);
            await _unitOfWork.SaveChangesAsync();

            return (true, "Kullanıcı başarıyla oluşturuldu.", kullanici.Id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Kullanıcı oluşturulurken hata oluştu");
            return (false, "Kullanıcı oluşturulurken bir hata oluştu.", null);
        }
    }

    /// <summary>
    /// ✏️ Kullanıcı günceller
    /// </summary>
    public async Task<(bool basarili, string mesaj)> UpdateKullaniciAsync(int id, KullaniciViewModel model, int guncelleyenKullaniciId)
    {
        try
        {
            var kullanici = await GetKullaniciByIdAsync(id);
            if (kullanici == null)
            {
                return (false, "Kullanıcı bulunamadı.");
            }

            // Kullanıcı adı benzersizlik kontrolü (kendisi hariç)
            var mevcutKullanici = await GetKullaniciByUsernameAsync(model.KullaniciAdi);
            if (mevcutKullanici != null && mevcutKullanici.Id != id)
            {
                return (false, "Bu kullanıcı adı zaten kullanılıyor.");
            }

            kullanici.KullaniciAdi = model.KullaniciAdi;
            kullanici.AdSoyad = model.AdSoyad;
            kullanici.RolId = model.RolId;
            kullanici.AktifMi = model.AktifMi;

            // Şifre değiştirilmişse güncelle
            if (!string.IsNullOrEmpty(model.Sifre))
            {
                kullanici.ParolaHash = BCrypt.Net.BCrypt.HashPassword(model.Sifre);
            }

            kullanici.GuncellenmeTarihi = DateTime.Now;
            kullanici.GuncelleyenKullaniciId = guncelleyenKullaniciId;
            await _unitOfWork.SaveChangesAsync();

            return (true, "Kullanıcı başarıyla güncellendi.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Kullanıcı güncellenirken hata oluştu");
            return (false, "Kullanıcı güncellenirken bir hata oluştu.");
        }
    }

    /// <summary>
    /// ❌ Kullanıcı siler
    /// </summary>
    public async Task<(bool basarili, string mesaj)> DeleteKullaniciAsync(int id, int silenKullaniciId)
    {
        try
        {
            var kullanici = await GetKullaniciByIdAsync(id);
            if (kullanici == null)
            {
                return (false, "Kullanıcı bulunamadı.");
            }

            // Kendini silmeye çalışıyorsa engelle
            if (kullanici.Id == silenKullaniciId)
            {
                return (false, "Kendi hesabınızı silemezsiniz.");
            }

            kullanici.AktifMi = false;
            kullanici.GuncellenmeTarihi = DateTime.Now;
            kullanici.GuncelleyenKullaniciId = silenKullaniciId;
            await _unitOfWork.SaveChangesAsync();

            return (true, "Kullanıcı başarıyla silindi.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Kullanıcı silinirken hata oluştu");
            return (false, "Kullanıcı silinirken bir hata oluştu.");
        }
    }

    /// <summary>
    /// 🔐 Şifre değiştirir
    /// </summary>
    public async Task<(bool basarili, string mesaj)> ChangePasswordAsync(int kullaniciId, string eskiSifre, string yeniSifre)
    {
        try
        {
            var kullanici = await GetKullaniciByIdAsync(kullaniciId);
            if (kullanici == null)
            {
                return (false, "Kullanıcı bulunamadı.");
            }

            // Eski şifre kontrolü
            if (!BCrypt.Net.BCrypt.Verify(eskiSifre, kullanici.ParolaHash))
            {
                return (false, "Eski şifre hatalı.");
            }

            kullanici.ParolaHash = BCrypt.Net.BCrypt.HashPassword(yeniSifre);
            await _unitOfWork.SaveChangesAsync();

            return (true, "Şifre başarıyla değiştirildi.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Şifre değiştirilirken hata oluştu");
            return (false, "Şifre değiştirilirken bir hata oluştu.");
        }
    }

    /// <summary>
    /// 🔒 Kullanıcı hesabını kilitler/açar
    /// </summary>
    public async Task<(bool basarili, string mesaj)> ToggleLockAsync(int kullaniciId, int islemYapanKullaniciId)
    {
        try
        {
            var kullanici = await GetKullaniciByIdAsync(kullaniciId);
            if (kullanici == null)
            {
                return (false, "Kullanıcı bulunamadı.");
            }

            // Kendini kilitlemeye çalışıyorsa engelle
            if (kullanici.Id == islemYapanKullaniciId)
            {
                return (false, "Kendi hesabınızı kilitleyemezsiniz.");
            }

            kullanici.KilitliMi = !kullanici.KilitliMi;
            kullanici.GuncellenmeTarihi = DateTime.Now;
            kullanici.GuncelleyenKullaniciId = islemYapanKullaniciId;
            await _unitOfWork.SaveChangesAsync();

            var mesaj = kullanici.KilitliMi ? "Kullanıcı hesabı kilitlendi." : "Kullanıcı hesabı açıldı.";
            return (true, mesaj);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Kullanıcı kilitleme/açma işlemi sırasında hata oluştu");
            return (false, "İşlem sırasında bir hata oluştu.");
        }
    }

    /// <summary>
    /// 🔍 Kullanıcı arama
    /// </summary>
    public async Task<List<Kullanici>> SearchKullanicilarAsync(string aramaMetni)
    {
        try
        {
            var kullanicilar = await _unitOfWork.Kullanicilar.FindAsync(k => 
                k.AktifMi && 
                (k.KullaniciAdi.Contains(aramaMetni) || 
                 k.AdSoyad.Contains(aramaMetni)));

            return kullanicilar.ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Kullanıcı arama yapılırken hata oluştu");
            return new List<Kullanici>();
        }
    }

    /// <summary>
    /// 📊 Kullanıcı istatistiklerini getirir
    /// </summary>
    public async Task<object> GetKullaniciIstatistikleriAsync(int? kullaniciId = null, string? kullaniciRolu = null)
    {
        try
        {
            var kullanicilar = await _unitOfWork.Kullanicilar.FindAsync(k => k.AktifMi);
            
            return new
            {
                ToplamKullanici = kullanicilar.Count,
                AktifKullanici = kullanicilar.Count(k => k.AktifMi),
                AdminSayisi = kullanicilar.Count(k => k.RolId == 1), // Admin rolü
                TerapistSayisi = kullanicilar.Count(k => k.RolId == 3) // Terapist rolü
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Kullanıcı istatistikleri alınırken hata oluştu");
            return new
            {
                ToplamKullanici = 0,
                AktifKullanici = 0,
                AdminSayisi = 0,
                TerapistSayisi = 0
            };
        }
    }
} 