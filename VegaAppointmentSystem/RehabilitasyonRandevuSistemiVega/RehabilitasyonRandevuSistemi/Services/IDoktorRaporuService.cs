using RehabilitasyonRandevuSistemi.Models;
using RehabilitasyonRandevuSistemi.Models.Enums;
using RehabilitasyonRandevuSistemi.Models.ViewModels;

namespace RehabilitasyonRandevuSistemi.Services;

/// <summary>
/// 🏥 Doktor raporu işlemleri için service interface
/// </summary>
public interface IDoktorRaporuService
{
    /// <summary>
    /// Tüm doktor raporlarını getirir
    /// </summary>
    Task<List<DoktorRaporuListViewModel>> GetAllAsync();

    /// <summary>
    /// ID'ye göre doktor raporu getirir
    /// </summary>
    Task<DoktorRaporuDetayViewModel?> GetByIdAsync(int id);

    /// <summary>
    /// Danışan ID'sine göre doktor raporlarını getirir
    /// </summary>
    Task<List<DoktorRaporuListViewModel>> GetByDanisanIdAsync(int danisanId);

    /// <summary>
    /// Terapist ID'sine göre doktor raporlarını getirir
    /// </summary>
    Task<List<DoktorRaporuListViewModel>> GetByTerapistIdAsync(int terapistId);

    /// <summary>
    /// Rapor durumuna göre doktor raporlarını getirir
    /// </summary>
    Task<List<DoktorRaporuListViewModel>> GetByRaporDurumuAsync(RaporDurumu raporDurumu);

    /// <summary>
    /// Yeni doktor raporu oluşturur
    /// </summary>
    Task<bool> CreateAsync(DoktorRaporuViewModel model, int currentUserId);

    /// <summary>
    /// Doktor raporu günceller
    /// </summary>
    Task<bool> UpdateAsync(DoktorRaporuViewModel model, int currentUserId);

    /// <summary>
    /// Doktor raporu siler (soft delete)
    /// </summary>
    Task<bool> DeleteAsync(int id, int currentUserId);

    /// <summary>
    /// Rapor durumunu günceller
    /// </summary>
    Task<bool> UpdateRaporDurumuAsync(int id, RaporDurumu yeniDurum, int currentUserId);

    /// <summary>
    /// Rapor numarası oluşturur
    /// </summary>
    Task<string> GenerateRaporNumarasiAsync();

    /// <summary>
    /// Danışan bilgilerini otomatik doldurur
    /// </summary>
    Task<DoktorRaporuViewModel> FillDanisanBilgileriAsync(int danisanId);

    /// <summary>
    /// Arama yapar
    /// </summary>
    Task<List<DoktorRaporuListViewModel>> SearchAsync(string searchTerm);

    /// <summary>
    /// Sayfalama ile raporları getirir
    /// </summary>
    Task<(List<DoktorRaporuListViewModel> Items, int TotalCount, int PageCount)> GetPaginatedAsync(
        int page, int pageSize, string? searchTerm = null, RaporDurumu? raporDurumu = null);


    /// <summary>
    /// Rapor PDF'ini oluşturur
    /// </summary>
    Task<byte[]> GeneratePdfAsync(int id);

    /// <summary>
    /// Rapor onaylar
    /// </summary>
    Task<bool> ApproveAsync(int id, int currentUserId);

    /// <summary>
    /// Rapor reddeder
    /// </summary>
    Task<bool> RejectAsync(int id, string reason, int currentUserId);

    /// <summary>
    /// Rapor yayınlar
    /// </summary>
    Task<bool> PublishAsync(int id, int currentUserId);

    /// <summary>
    /// Seans istatistiklerini getirir
    /// </summary>
    Task<SeansIstatistikViewModel> GetSeansIstatistikleriAsync(int danisanId);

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

