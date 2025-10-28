using RehabilitasyonRandevuSistemi.Models;
using RehabilitasyonRandevuSistemi.Models.ViewModels;

namespace RehabilitasyonRandevuSistemi.Services;

/// <summary>
/// 📈 Danışan gelişim raporu için servis arayüzü
/// </summary>
public interface IDanisanGelisimRaporuService
{
    Task<List<DanisanGelisimRaporu>> GetAllAsync();
    Task<List<DanisanGelisimRaporu>> GetByDanisanIdAsync(int danisanId);
    Task<List<DanisanGelisimRaporu>> GetByDateRangeAsync(DateTime baslangic, DateTime bitis);
    Task<DanisanGelisimRaporu?> GetByIdAsync(int id);
    Task<DanisanGelisimRaporu> CreateAsync(DanisanGelisimRaporuViewModel model, int? kullaniciId = null);
    Task<DanisanGelisimRaporu> UpdateAsync(int id, DanisanGelisimRaporuViewModel model, int? kullaniciId = null);
    Task<bool> DeleteAsync(int id, int? kullaniciId = null);
    Task<List<DanisanGelisimRaporu>> GetRecentRaporlarAsync(int count = 10);
    Task<Dictionary<string, object>> GetRaporIstatistikleriAsync();
    Task<List<DanisanGelisimRaporu>> SearchAsync(string searchTerm);
    Task<DanisanGelisimRaporu> GenerateRaporAsync(int danisanId, DateTime baslangic, DateTime bitis, int? kullaniciId = null);
}
