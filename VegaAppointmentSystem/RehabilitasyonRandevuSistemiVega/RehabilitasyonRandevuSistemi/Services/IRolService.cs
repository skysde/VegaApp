using RehabilitasyonRandevuSistemi.Models;

namespace RehabilitasyonRandevuSistemi.Services;

/// <summary>
/// 🎭 Rol yönetimi için service interface'i
/// </summary>
public interface IRolService
{
    /// <summary>
    /// 📋 Tüm aktif rolleri getirir
    /// </summary>
    Task<IEnumerable<Rol>> GetAllAsync();

    /// <summary>
    /// 🔍 ID'ye göre rol getirir
    /// </summary>
    Task<Rol?> GetByIdAsync(int id);

    /// <summary>
    /// ➕ Yeni rol ekler
    /// </summary>
    Task<bool> AddAsync(Rol rol);

    /// <summary>
    /// ✏️ Rol günceller
    /// </summary>
    Task<bool> UpdateAsync(Rol rol);

    /// <summary>
    /// 🗑️ Rol siler (soft delete)
    /// </summary>
    Task<bool> DeleteAsync(int id);

    /// <summary>
    /// 🔍 Rol adına göre arama yapar
    /// </summary>
    Task<IEnumerable<Rol>> SearchAsync(string searchTerm);
} 