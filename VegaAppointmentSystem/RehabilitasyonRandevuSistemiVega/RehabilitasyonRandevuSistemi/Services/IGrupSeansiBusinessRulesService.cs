using RehabilitasyonRandevuSistemi.Models;

namespace RehabilitasyonRandevuSistemi.Services;

/// <summary>
/// 🏗️ Grup seansı business rules için servis arayüzü
/// </summary>
public interface IGrupSeansiBusinessRulesService
{
    /// <summary>
    /// ✅ Katılımcı ekleme validasyonu
    /// </summary>
    Task<(bool IsValid, string Message)> ValidateKatilimciEkleAsync(int randevuId, int danisanId);

    /// <summary>
    /// 📊 Kapasite kontrolü
    /// </summary>
    Task<(bool IsValid, string Message)> ValidateKapasiteMusaitMiAsync(int randevuId);

    /// <summary>
    /// ⚠️ Danışan çakışma kontrolü
    /// </summary>
    Task<(bool IsValid, string Message)> ValidateDanisanCakismasiAsync(int danisanId, DateTime baslangic, DateTime bitis, int? haricTutulanRandevuId = null);

    /// <summary>
    /// 🚫 Grup seansı iptal validasyonu
    /// </summary>
    Task<(bool IsValid, string Message)> ValidateGrupSeansiIptalAsync(int randevuId);

    /// <summary>
    /// 🔄 Grup seansı güncelleme validasyonu
    /// </summary>
    Task<(bool IsValid, string Message)> ValidateGrupSeansiGuncellemeAsync(int randevuId, DateTime yeniBaslangic, DateTime yeniBitis, int? yeniMaksimumKatilimci);

    /// <summary>
    /// 💰 Ücret validasyonu
    /// </summary>
    Task<(bool IsValid, string Message)> ValidateUcretAsync(decimal ucret, int randevuId);

    /// <summary>
    /// 📅 Tarih validasyonu
    /// </summary>
    Task<(bool IsValid, string Message)> ValidateTarihAsync(DateTime baslangic, DateTime bitis, int terapistId);

    /// <summary>
    /// 👥 Minimum katılımcı kontrolü
    /// </summary>
    Task<(bool IsValid, string Message)> ValidateMinimumKatilimciAsync(int randevuId, int mevcutKatilimciSayisi);

    /// <summary>
    /// 🔍 Genel business rules kontrolü
    /// </summary>
    Task<(bool IsValid, string Message)> ValidateGenelKurallarAsync(int randevuId, int danisanId, decimal ucret);
}
