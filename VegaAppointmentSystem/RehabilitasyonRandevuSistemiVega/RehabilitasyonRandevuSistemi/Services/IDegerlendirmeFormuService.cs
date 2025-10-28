using RehabilitasyonRandevuSistemi.Models;
using RehabilitasyonRandevuSistemi.Models.ViewModels;

namespace RehabilitasyonRandevuSistemi.Services;

/// <summary>
/// 📋 Değerlendirme formu servisi interface
/// </summary>
public interface IDegerlendirmeFormuService
{
    Task<DegerlendirmeFormu?> GetByIdAsync(int id);
    Task<IEnumerable<DegerlendirmeFormu>> GetAllAsync();
    Task<IEnumerable<DegerlendirmeFormu>> GetByDanisanIdAsync(int danisanId);
    Task<IEnumerable<DegerlendirmeFormu>> GetByTerapistIdAsync(int terapistId);
    Task<DegerlendirmeFormu> AddAsync(DegerlendirmeFormuViewModel model);
    Task<DegerlendirmeFormu> UpdateAsync(int id, DegerlendirmeFormuViewModel model);
    Task<bool> DeleteAsync(int id);
    Task<bool> DevamliDanisanYapAsync(int degerlendirmeFormuId);
    Task<IEnumerable<DegerlendirmeFormu>> GetBekleyenDegerlendirmelerAsync();
}
