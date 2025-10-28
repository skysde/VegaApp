using RehabilitasyonRandevuSistemi.Models.ViewModels;

namespace RehabilitasyonRandevuSistemi.Services;

/// <summary>
/// 🎯 Doktor öneri sistemi servis interface'i
/// </summary>
public interface IDoktorOneriService
{
    /// <summary>
    /// Danışan için doktor önerilerini getirir
    /// </summary>
    Task<List<DoktorOneriViewModel>> GetDoktorOnerileriAsync(int danisanId);

    /// <summary>
    /// Doktor arama yapar
    /// </summary>
    Task<List<DoktorOneriViewModel>> SearchDoktorlarAsync(string searchTerm);

    /// <summary>
    /// Doktor bilgilerini getirir
    /// </summary>
    Task<DoktorOneriViewModel?> GetDoktorBilgileriAsync(int doktorId);
}
