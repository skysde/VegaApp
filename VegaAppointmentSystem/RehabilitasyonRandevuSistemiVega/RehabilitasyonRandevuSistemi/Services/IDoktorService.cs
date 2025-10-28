using RehabilitasyonRandevuSistemi.Models;

namespace RehabilitasyonRandevuSistemi.Services;

/// <summary>
/// 👨‍⚕️ Doktor işlemleri servis interface'i
/// </summary>
public interface IDoktorService
{
    /// <summary>
    /// Tüm aktif doktorları getirir
    /// </summary>
    Task<List<Doktor>> GetAllAsync();

    /// <summary>
    /// ID'ye göre doktor getirir
    /// </summary>
    Task<Doktor?> GetByIdAsync(int id);

    /// <summary>
    /// Yeni doktor ekler
    /// </summary>
    Task<bool> AddAsync(Doktor doktor);

    /// <summary>
    /// Doktor günceller
    /// </summary>
    Task<bool> UpdateAsync(Doktor doktor);

    /// <summary>
    /// Doktor siler (soft delete)
    /// </summary>
    Task<bool> DeleteAsync(int id);

    /// <summary>
    /// Danışana doktor atar
    /// </summary>
    Task<bool> AssignToDanisanAsync(int danisanId, int doktorId, DateTime? baslangicTarihi = null, string? takipNotu = null);

    /// <summary>
    /// Danışanın doktor atamasını kaldırır
    /// </summary>
    Task<bool> RemoveFromDanisanAsync(int danisanId, int doktorId, DateTime bitisTarihi);

    /// <summary>
    /// Danışanın takip eden doktorlarını getirir
    /// </summary>
    Task<List<Doktor>> GetDanisanDoktorlariAsync(int danisanId);

    /// <summary>
    /// Doktorun takip ettiği danışanları getirir
    /// </summary>
    Task<List<Danisan>> GetDoktorDanisanlariAsync(int doktorId);

    /// <summary>
    /// Doktor istatistiklerini getirir
    /// </summary>
    Task<object> GetStatisticsAsync();

    /// <summary>
    /// Hızlı doktor ekleme - doktoru oluştur veya mevcut olanı getir
    /// </summary>
    Task<Doktor> GetOrCreateDoktorAsync(string adSoyad, string? uzmanlikAlani, string? hastaneKurum);
}
