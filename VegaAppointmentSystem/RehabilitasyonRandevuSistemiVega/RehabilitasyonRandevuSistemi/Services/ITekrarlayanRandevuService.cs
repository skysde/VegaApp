using RehabilitasyonRandevuSistemi.Models;
using RehabilitasyonRandevuSistemi.Models.ViewModels;

namespace RehabilitasyonRandevuSistemi.Services;

/// <summary>
/// 🔁 Tekrarlayan randevu yönetimi için servis interface'i
/// </summary>
public interface ITekrarlayanRandevuService
{
    /// <summary>
    /// Tekrarlayan randevu serisini getirir
    /// </summary>
    Task<List<Randevu>> GetTekrarlayanRandevuSerisiAsync(Guid grupId);
    
    /// <summary>
    /// Tekrarlayan randevu serisini siler (soft delete)
    /// </summary>
    Task<(bool basarili, string mesaj)> DeleteTekrarlayanRandevuSerisiAsync(Guid grupId);
    
    /// <summary>
    /// Tekrarlayan randevu serisini günceller
    /// </summary>
    Task<(bool basarili, string mesaj)> UpdateTekrarlayanRandevuSerisiAsync(Guid grupId, RandevuViewModel yeniModel);
    
    /// <summary>
    /// Gelecekteki tekrarlayan randevuları günceller
    /// </summary>
    Task<(bool basarili, string mesaj)> UpdateFutureTekrarlayanRandevularAsync(Guid grupId, RandevuViewModel yeniModel);
    
    /// <summary>
    /// Gelecekteki tekrarlayan randevuları iptal eder
    /// </summary>
    Task<(bool basarili, string mesaj)> CancelFutureTekrarlayanRandevularAsync(Guid grupId, string iptalNedeni);
    
    /// <summary>
    /// Tekrarlayan randevu istatistiklerini getirir
    /// </summary>
    Task<object> GetTekrarlayanRandevuIstatistikleriAsync();
    
    /// <summary>
    /// Tekrarlayan randevu serisinin durumunu kontrol eder
    /// </summary>
    Task<(bool tamamlandi, int tamamlananSayisi, int toplamSayisi)> GetTekrarlayanRandevuSerisiDurumuAsync(Guid grupId);
}
