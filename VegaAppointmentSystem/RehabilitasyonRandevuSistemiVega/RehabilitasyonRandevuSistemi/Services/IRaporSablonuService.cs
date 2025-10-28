using RehabilitasyonRandevuSistemi.Models;
using RehabilitasyonRandevuSistemi.Models.ViewModels;

namespace RehabilitasyonRandevuSistemi.Services;

/// <summary>
/// 📋 Rapor şablonu işlemleri için servis arayüzü
/// </summary>
public interface IRaporSablonuService
{
    #region 📋 CRUD İşlemleri
    
    /// <summary>
    /// Tüm rapor şablonlarını getirir
    /// </summary>
    Task<List<RaporSablonuViewModel>> GetAllAsync();
    
    /// <summary>
    /// Belirli bir rapor şablonunu getirir
    /// </summary>
    Task<RaporSablonuViewModel?> GetByIdAsync(int id);
    
    /// <summary>
    /// Rapor tipine göre şablonları getirir
    /// </summary>
    Task<List<RaporSablonuViewModel>> GetByRaporTipiAsync(string raporTipi);
    
    /// <summary>
    /// Varsayılan şablonu getirir
    /// </summary>
    Task<RaporSablonuViewModel?> GetVarsayilanSablonAsync(string raporTipi);
    
    /// <summary>
    /// Yeni rapor şablonu oluşturur
    /// </summary>
    Task<(bool basarili, string mesaj, int? sablonId)> CreateAsync(RaporSablonuViewModel model, int olusturanKullaniciId);
    
    /// <summary>
    /// Rapor şablonunu günceller
    /// </summary>
    Task<(bool basarili, string mesaj)> UpdateAsync(int id, RaporSablonuViewModel model, int guncelleyenKullaniciId);
    
    /// <summary>
    /// Rapor şablonunu siler (soft delete)
    /// </summary>
    Task<(bool basarili, string mesaj)> DeleteAsync(int id, int silenKullaniciId);
    
    #endregion
    
    #region 🔧 Şablon İşlemleri
    
    /// <summary>
    /// Şablonu varsayılan yapar
    /// </summary>
    Task<(bool basarili, string mesaj)> SetVarsayilanAsync(int id, int guncelleyenKullaniciId);
    
    /// <summary>
    /// Şablon içeriğini doğrular
    /// </summary>
    Task<(bool gecerli, string mesaj)> ValidateSablonIcerikAsync(string sablonIcerik);
    
    /// <summary>
    /// Şablonu kopyalar
    /// </summary>
    Task<(bool basarili, string mesaj, int? yeniSablonId)> CopySablonAsync(int id, string yeniAd, int kopyalayanKullaniciId);
    
    /// <summary>
    /// Şablonu dışa aktarır
    /// </summary>
    
    /// <summary>
    /// Şablonu içe aktarır
    /// </summary>
    Task<(bool basarili, string mesaj, int? sablonId)> ImportSablonAsync(string sablonJson, int iceriAktaranKullaniciId);
    
    #endregion
}
