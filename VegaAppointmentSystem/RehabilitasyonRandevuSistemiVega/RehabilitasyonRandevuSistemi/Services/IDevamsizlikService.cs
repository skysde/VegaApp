using RehabilitasyonRandevuSistemi.Models;
using RehabilitasyonRandevuSistemi.Models.Common;
using RehabilitasyonRandevuSistemi.Models.Enums;
using RehabilitasyonRandevuSistemi.Models.ViewModels;

namespace RehabilitasyonRandevuSistemi.Services;

/// <summary>
/// 📅 Devamsızlık yönetimi servisi interface'i
/// </summary>
public interface IDevamsizlikService
{
    /// <summary>
    /// Tüm devamsızlık kayıtlarını getirir (tip bazlı)
    /// </summary>
    Task<object> GetAllAsync(DevamsizlikTipi tip);

    /// <summary>
    /// Devamsızlık kaydı oluşturur
    /// </summary>
    Task<Result<int>> CreateAsync(DevamsizlikTipi tip, int id, DateTime tarih, string devamsizlikTuru, 
        string? aciklama, bool mazeretliMi, string? not, int? olusturanKullaniciId);

    /// <summary>
    /// Devamsızlık kaydını siler (soft delete)
    /// </summary>
    Task<Result> DeleteAsync(DevamsizlikTipi tip, int id, int? guncelleyenKullaniciId);

    /// <summary>
    /// Danışan devamsızlık kaydı oluşturur (otomatik)
    /// </summary>
    Task<bool> CreateDanisanDevamsizlikAsync(int danisanId, DateTime tarih, string devamsizlikTuru, 
        string? aciklama, bool mazeretliMi, string? not, int? olusturanKullaniciId, int? randevuId = null);

    /// <summary>
    /// Randevu iptal edildiğinde otomatik devamsızlık kaydı oluşturur
    /// </summary>
    Task<bool> CreateFromRandevuIptalAsync(int randevuId, DevamsizlikTuru mazeretTuru, 
        string? mazeretAciklama, bool mazeretliMi, int? olusturanKullaniciId);

    /// <summary>
    /// Terapist devamsızlık kaydı oluşturur (otomatik)
    /// </summary>
    Task<bool> CreateTerapistDevamsizlikAsync(int terapistId, DateTime tarih, string devamsizlikTuru, 
        string? aciklama, bool mazeretliMi, string? not, int? olusturanKullaniciId);

    /// <summary>
    /// Personel devamsızlık kaydı oluşturur (otomatik)
    /// </summary>
    Task<bool> CreatePersonelDevamsizlikAsync(int personelId, DateTime tarih, string devamsizlikTuru, 
        string? aciklama, bool mazeretliMi, string? not, int? olusturanKullaniciId);

    /// <summary>
    /// Devamsızlık istatistiklerini getirir
    /// </summary>
    Task<object> GetStatisticsAsync();

    /// <summary>
    /// Danışan devamsızlık verilerini randevu verileri ile birleştirir
    /// </summary>
    Task<object> GetDanisanDevamsizlikWithAppointmentsAsync(DateTime? baslangic, DateTime? bitis);

    /// <summary>
    /// Raporlama için optimize edilmiş devamsızlık verilerini getirir
    /// </summary>
    Task<object> GetDevamsizlikForReportsAsync(string tip, DateTime? baslangic, DateTime? bitis);

    /// <summary>
    /// Devamsızlık kaydını günceller
    /// </summary>
    Task<Result> UpdateAsync(DevamsizlikTipi tip, int id, DateTime tarih, string devamsizlikTuru, 
        string? aciklama, bool mazeretliMi, string? not, int? guncelleyenKullaniciId);

    /// <summary>
    /// Sayfalanmış devamsızlık kayıtlarını getirir
    /// </summary>
    Task<PagedResult<object>> GetPagedAsync(string tip, int page, int pageSize, 
        DateTime? baslangicTarihi, DateTime? bitisTarihi, 
        DevamsizlikTuru? devamsizlikTuru, bool? mazeretliMi, string? searchTerm);

    /// <summary>
    /// Duplicate kayıt kontrolü yapar
    /// </summary>
    Task<bool> IsDuplicateAsync(string tip, int entityId, DateTime tarih, int? excludeId = null);



    /// <summary>
    /// Toplu devamsızlık kaydı oluşturur
    /// </summary>
    Task<DevamsizlikTopluIslemSonucViewModel> CreateBulkAsync(DevamsizlikTopluIslemViewModel model);

    /// <summary>
    /// Toplu devamsızlık kaydı siler
    /// </summary>
    Task<DevamsizlikTopluIslemSonucViewModel> DeleteBulkAsync(DevamsizlikTipi tip, List<int> devamsizlikIds);

    /// <summary>
    /// Excel'den toplu devamsızlık import eder
    /// </summary>
    Task<DevamsizlikTopluIslemSonucViewModel> ImportFromExcelAsync(DevamsizlikExcelImportViewModel model);

    /// <summary>
    /// Grafik verilerini getirir
    /// </summary>
    Task<DevamsizlikGrafikViewModel> GetGrafikVerileriAsync(DateTime? baslangic = null, DateTime? bitis = null);

    /// <summary>
    /// Dashboard widget verilerini getirir
    /// </summary>
    Task<List<DashboardWidgetVerisi>> GetDashboardWidgetVerileriAsync();
}
