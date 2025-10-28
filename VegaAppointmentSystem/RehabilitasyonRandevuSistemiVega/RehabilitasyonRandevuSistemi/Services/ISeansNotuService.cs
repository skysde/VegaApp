using RehabilitasyonRandevuSistemi.Models;
using RehabilitasyonRandevuSistemi.Models.ViewModels;

namespace RehabilitasyonRandevuSistemi.Services;

/// <summary>
/// 📝 Seans notları için service interface'i
/// </summary>
public interface ISeansNotuService
{
    #region 📋 Seans Notu CRUD İşlemleri
    
    /// <summary>
    /// Tüm seans notlarını getirir
    /// </summary>
    Task<IEnumerable<SeansNotuViewModel>> GetAllAsync(int? danisanId = null, int? terapistId = null, DateTime? baslangic = null, DateTime? bitis = null);
    
    /// <summary>
    /// Belirli bir seans notunu getirir
    /// </summary>
    Task<SeansNotuViewModel?> GetByIdAsync(int id);
    
    /// <summary>
    /// Randevuya ait seans notlarını getirir
    /// </summary>
    Task<IEnumerable<SeansNotuViewModel>> GetByRandevuIdAsync(int randevuId);
    
    /// <summary>
    /// Danışana ait seans notlarını getirir
    /// </summary>
    Task<IEnumerable<SeansNotuViewModel>> GetByDanisanIdAsync(int danisanId);
    
    /// <summary>
    /// Terapiste ait seans notlarını getirir
    /// </summary>
    Task<IEnumerable<SeansNotuViewModel>> GetByTerapistIdAsync(int terapistId);
    
    /// <summary>
    /// Yeni seans notu oluşturur
    /// </summary>
    Task<(bool basarili, string mesaj, int? seansNotuId)> CreateAsync(SeansNotuViewModel model, int olusturanKullaniciId);
    
    /// <summary>
    /// Seans notunu günceller
    /// </summary>
    Task<(bool basarili, string mesaj)> UpdateAsync(int id, SeansNotuViewModel model, int guncelleyenKullaniciId);
    
    /// <summary>
    /// Seans notunu siler (soft delete)
    /// </summary>
    Task<(bool basarili, string mesaj)> DeleteAsync(int id, int silenKullaniciId);
    
    #endregion
    
    #region 📊 İstatistik ve Raporlama
    
    /// <summary>
    /// Danışanın seans istatistiklerini getirir
    /// </summary>
    Task<DanisanSeansAnaliziViewModel?> GetDanisanSeansAnaliziAsync(int danisanId);
    
    /// <summary>
    /// Terapistin seans istatistiklerini getirir
    /// </summary>
    Task<TerapistSeansAnaliziViewModel?> GetTerapistSeansAnaliziAsync(int terapistId);
    
    /// <summary>
    /// Seans notlarında arama yapar
    /// </summary>
    Task<IEnumerable<SeansNotuViewModel>> SearchAsync(string searchTerm, int? terapistId = null);
    
    #endregion
    
    #region ✅ Validasyon
    
    /// <summary>
    /// Randevu için seans notu var mı kontrol eder
    /// </summary>
    Task<bool> HasSeansNotuAsync(int randevuId);
    
    /// <summary>
    /// Seans notu oluşturulabilir mi kontrol eder
    /// </summary>
    Task<(bool gecerli, string mesaj)> ValidateSeansNotuAsync(SeansNotuViewModel model);
    
    #endregion
}

