using RehabilitasyonRandevuSistemi.Models.ViewModels;

namespace RehabilitasyonRandevuSistemi.Services;

/// <summary>
/// 💰 Danışan bakiye hesaplama servisi
/// </summary>
public interface IBakiyeService
{
    /// <summary>
    /// Danışanın güncel bakiye durumunu hesaplar
    /// </summary>
    Task<CariOzetViewModel> GetDanisanBakiyeAsync(int danisanId);
    
    /// <summary>
    /// Danışanın detaylı cari hareketlerini getirir
    /// </summary>
    Task<CariDetayViewModel> GetDanisanCariDetayAsync(int danisanId, DateTime? baslangic = null, DateTime? bitis = null);
    
    /// <summary>
    /// Tüm danışanların bakiye özetini getirir
    /// </summary>
    Task<List<CariOzetViewModel>> GetAllDanisanBakiyeAsync();
    
    /// <summary>
    /// Randevu oluşturulduğunda borç kaydı oluşturur
    /// </summary>
    Task<bool> CreateBorcFromRandevuAsync(int randevuId);
    
    /// <summary>
    /// Ödeme alındığında randevu durumunu günceller
    /// </summary>
    Task<bool> UpdateRandevuOdemeDurumuAsync(int odemeId);
    
    /// <summary>
    /// Danışan bakiye durumunu günceller
    /// </summary>
    Task<bool> UpdateDanisanBakiyeAsync(int danisanId);
    
    /// <summary>
    /// İptal edilen randevuya ait borç kaydını günceller
    /// </summary>
    Task<bool> IptalEdilenRandevuBorcGuncelleAsync(int randevuId, string? iptalNedeni);
} 