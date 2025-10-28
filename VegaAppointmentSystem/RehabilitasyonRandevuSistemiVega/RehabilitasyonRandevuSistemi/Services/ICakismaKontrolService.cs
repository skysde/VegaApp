using RehabilitasyonRandevuSistemi.Models;

namespace RehabilitasyonRandevuSistemi.Services;

/// <summary>
/// ⚠️ Çakışma kontrolü için interface
/// </summary>
public interface ICakismaKontrolService
{
    /// <summary>
    /// Terapist çakışması kontrol eder
    /// </summary>
    Task<(bool cakisiyor, List<Randevu> cakisanRandevular)> CheckTerapistCakismasiAsync(
        int terapistId, DateTime baslangic, DateTime bitis, int? haricTutulacakRandevuId = null);

    /// <summary>
    /// Danışan çakışması kontrol eder
    /// </summary>
    Task<(bool cakisiyor, List<Randevu> cakisanRandevular)> CheckDanisanCakismasiAsync(
        int danisanId, DateTime baslangic, DateTime bitis, int? haricTutulacakRandevuId = null);

    /// <summary>
    /// Kapsamlı çakışma kontrolü - Hem terapist hem danışan bazlı
    /// </summary>
    Task<(bool cakisiyor, List<Randevu> cakisanRandevular, string cakismaTuru)> CheckKapsamliCakismaAsync(
        int danisanId, int terapistId, DateTime baslangic, DateTime bitis, int? haricTutulacakRandevuId = null);

    /// <summary>
    /// Grup seansı katılımcı çakışması kontrol eder
    /// </summary>
    Task<(bool cakisiyor, List<Randevu> cakisanRandevular)> CheckGrupKatilimciCakismasiAsync(
        int danisanId, DateTime baslangic, DateTime bitis, int? haricTutulacakRandevuId = null);

    /// <summary>
    /// İzin çakışması kontrol eder
    /// </summary>
    Task<(bool cakisiyor, string cakismaTuru)> CheckIzinCakismasiAsync(
        int personelId, DateTime baslangicTarihi, DateTime bitisTarihi, string tip);
}
