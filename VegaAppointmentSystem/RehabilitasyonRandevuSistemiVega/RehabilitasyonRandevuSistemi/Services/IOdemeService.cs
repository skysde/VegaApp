using RehabilitasyonRandevuSistemi.Models;
using RehabilitasyonRandevuSistemi.Models.ViewModels;

namespace RehabilitasyonRandevuSistemi.Services;

/// <summary>
/// 💰 Ödeme işlemleri için servis arayüzü
/// </summary>
public interface IOdemeService
{
    Task<List<Odeme>> GetAllAsync();
    Task<Odeme?> GetByIdAsync(int id);
    Task<bool> AddAsync(Odeme odeme);
    Task<bool> UpdateAsync(Odeme odeme);
    Task<bool> DeleteAsync(int id);
    Task<List<Odeme>> GetByDanisanIdAsync(int danisanId);
    Task<List<Odeme>> GetByDateRangeAsync(DateTime baslangic, DateTime bitis);
    Task<decimal> GetToplamOdemeAsync(int danisanId);
    Task<bool> OdemeAlindiAsync(int odemeId);
    
    // ViewModel metodları
    Task<List<OdemeViewModel>> GetAllViewModelsAsync();
    Task<OdemeViewModel?> GetViewModelByIdAsync(int id);
    Task<bool> AddViewModelAsync(OdemeViewModel model, int userId);
    Task<bool> UpdateViewModelAsync(int id, OdemeViewModel model, int userId);
    Task<bool> DeleteViewModelAsync(int id, int userId);
    
    // Bakiye doğrulama
    Task<(bool tutarli, decimal hesaplananBakiye, decimal mevcutBakiye)> ValidateDanisanBakiyeAsync(int danisanId);
} 