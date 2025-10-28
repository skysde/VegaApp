using RehabilitasyonRandevuSistemi.Models;
using RehabilitasyonRandevuSistemi.Models.ViewModels;

namespace RehabilitasyonRandevuSistemi.Services;

/// <summary>
/// 👤 Kullanıcı işlemleri için service interface
/// </summary>
public interface IKullaniciService
{
    /// <summary>
    /// 📋 Kullanıcı listesini getirir
    /// </summary>
    Task<(List<Kullanici> kullanicilar, int toplamSayfa)> GetKullanicilarAsync(int sayfa = 1, int sayfaBoyutu = 10);

    /// <summary>
    /// 🔍 Kullanıcı detayını getirir
    /// </summary>
    Task<Kullanici?> GetKullaniciByIdAsync(int id);

    /// <summary>
    /// 🔍 Kullanıcı adına göre kullanıcı getirir
    /// </summary>
    Task<Kullanici?> GetKullaniciByUsernameAsync(string kullaniciAdi);

    /// <summary>
    /// ➕ Yeni kullanıcı oluşturur
    /// </summary>
    Task<(bool basarili, string mesaj, int? kullaniciId)> CreateKullaniciAsync(KullaniciViewModel model, int olusturanKullaniciId);

    /// <summary>
    /// ✏️ Kullanıcı günceller
    /// </summary>
    Task<(bool basarili, string mesaj)> UpdateKullaniciAsync(int id, KullaniciViewModel model, int guncelleyenKullaniciId);

    /// <summary>
    /// ❌ Kullanıcı siler
    /// </summary>
    Task<(bool basarili, string mesaj)> DeleteKullaniciAsync(int id, int silenKullaniciId);

    /// <summary>
    /// 🔐 Şifre değiştirir
    /// </summary>
    Task<(bool basarili, string mesaj)> ChangePasswordAsync(int kullaniciId, string eskiSifre, string yeniSifre);

    /// <summary>
    /// 🔒 Kullanıcı hesabını kilitler/açar
    /// </summary>
    Task<(bool basarili, string mesaj)> ToggleLockAsync(int kullaniciId, int islemYapanKullaniciId);

    /// <summary>
    /// 🔍 Kullanıcı arama
    /// </summary>
    Task<List<Kullanici>> SearchKullanicilarAsync(string aramaMetni);

    /// <summary>
    /// 📊 Kullanıcı istatistiklerini getirir
    /// </summary>
    Task<object> GetKullaniciIstatistikleriAsync(int? kullaniciId = null, string? kullaniciRolu = null);
} 