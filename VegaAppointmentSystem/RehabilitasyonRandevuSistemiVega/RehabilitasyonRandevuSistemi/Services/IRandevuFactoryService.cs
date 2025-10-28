using RehabilitasyonRandevuSistemi.Models;
using RehabilitasyonRandevuSistemi.Models.Enums;
using RehabilitasyonRandevuSistemi.Models.ViewModels;

namespace RehabilitasyonRandevuSistemi.Services;

/// <summary>
/// 🏭 Randevu Factory Service - Professional Appointment Creation
/// </summary>
public interface IRandevuFactoryService
{
    /// <summary>
    /// 🎯 Bireysel randevu oluşturur
    /// </summary>
    Task<(bool basarili, string mesaj, int? randevuId)> CreateBireyselRandevuAsync(
        RandevuViewModel model, 
        int olusturanKullaniciId);


    /// <summary>
    /// ⚡ Hızlı randevu oluşturur
    /// </summary>
    Task<(bool basarili, string mesaj, int? randevuId)> CreateHizliRandevuAsync(
        HizliRandevuRequest request, 
        int olusturanKullaniciId);

    /// <summary>
    /// 🔁 Tekrarlayan randevu oluşturur
    /// </summary>
    Task<(bool basarili, string mesaj, List<int> randevuIdleri)> CreateTekrarlayanRandevuAsync(
        RandevuViewModel model,
        TekrarPeriyodu periyod,
        int tekrarSayisi,
        int olusturanKullaniciId);

    /// <summary>
    /// 🔍 Çakışma kontrolü yapar
    /// </summary>
    Task<(bool cakisiyor, List<Randevu> cakisanRandevular)> CheckCakismaAsync(
        int terapistId, 
        DateTime baslangic, 
        DateTime bitis, 
        int? mevcutRandevuId = null);

    /// <summary>
    /// 🏗️ Randevu entity'si oluşturur
    /// </summary>
    Randevu CreateRandevuEntity(
        int danisanId,
        int terapistId,
        int uzmanlikAlaniKategorisiId,
        DateTime baslangic,
        DateTime bitis,
        decimal? ucret,
        string? not,
        int olusturanKullaniciId,
        bool grupSeansiMi = false,
        int? maksimumKatilimci = null);

    /// <summary>
    /// 📊 Randevu istatistikleri getirir
    /// </summary>
    Task<RandevuIstatistikViewModel> GetRandevuIstatistikleriAsync(
        DateTime baslangicTarihi, 
        DateTime bitisTarihi, 
        int? terapistId = null);
}
