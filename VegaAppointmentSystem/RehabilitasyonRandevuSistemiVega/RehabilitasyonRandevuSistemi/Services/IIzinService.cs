using RehabilitasyonRandevuSistemi.Models;

namespace RehabilitasyonRandevuSistemi.Services;

/// <summary>
/// 📅 İzin yönetimi servisi interface'i
/// </summary>
public interface IIzinService
{
    /// <summary>
    /// Tüm izin kayıtlarını getirir (tip bazlı)
    /// </summary>
    Task<object> GetAllAsync(string tip);

    /// <summary>
    /// İzin kaydı oluşturur
    /// </summary>
    Task<bool> CreateAsync(string tip, int id, DateTime baslangicTarihi, DateTime bitisTarihi, 
        string izinTuru, string? aciklama, int? olusturanKullaniciId);


    /// <summary>
    /// İzin kaydını iptal eder
    /// </summary>
    Task<bool> CancelAsync(string tip, int id, string? iptalNotu, int? iptalEdenKullaniciId);

    /// <summary>
    /// İzin kaydını siler (soft delete)
    /// </summary>
    Task<bool> DeleteAsync(string tip, int id, int? guncelleyenKullaniciId);

    /// <summary>
    /// İzin istatistiklerini getirir
    /// </summary>
    Task<object> GetStatisticsAsync();

    /// <summary>
    /// Terapistin belirli tarihte izinde olup olmadığını kontrol eder
    /// </summary>
    Task<bool> IsTerapistOnLeaveAsync(int terapistId, DateTime tarih);

    /// <summary>
    /// Personelin belirli tarihte izinde olup olmadığını kontrol eder
    /// </summary>
    Task<bool> IsPersonelOnLeaveAsync(int personelId, DateTime tarih);

    /// <summary>
    /// İzin eklenmeden önce etkilenen randevuları kontrol eder
    /// </summary>
    Task<(bool etkilenenRandevuVar, List<Randevu> etkilenenRandevular)> CheckEtkilenenRandevularAsync(int terapistId, DateTime baslangicTarihi, DateTime bitisTarihi);
}
