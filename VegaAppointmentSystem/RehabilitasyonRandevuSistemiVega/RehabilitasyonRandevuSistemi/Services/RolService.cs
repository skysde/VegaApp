using Microsoft.EntityFrameworkCore;
using RehabilitasyonRandevuSistemi.Data;
using RehabilitasyonRandevuSistemi.Models;
using RehabilitasyonRandevuSistemi.Models.ViewModels;

namespace RehabilitasyonRandevuSistemi.Services;

/// <summary>
/// 🎭 Rol işlemleri servisi
/// </summary>
public class RolService : BaseService<Rol, RolViewModel>, IRolService
{
    public RolService(ApplicationDbContext context, ILogger<RolService> logger, ICacheService cacheService)
        : base(context, logger, cacheService)
    {
    }

    /// <summary>
    /// 📋 Tüm aktif rolleri getirir
    /// </summary>
    public new async Task<IEnumerable<Rol>> GetAllAsync()
    {
        return await _context.Roller
            .Where(r => r.AktifMi)
            .OrderBy(r => r.Ad)
            .ToListAsync();
    }

    /// <summary>
    /// 🔍 ID'ye göre rol getirir
    /// </summary>
    public new async Task<Rol?> GetByIdAsync(int id)
    {
        return await _context.Roller
            .FirstOrDefaultAsync(r => r.Id == id && r.AktifMi);
    }

    /// <summary>
    /// ➕ Yeni rol ekler
    /// </summary>
    public new async Task<bool> AddAsync(Rol rol)
    {
        try
        {
            rol.AktifMi = true;
            rol.OlusturmaTarihi = DateTime.Now;

            _context.Roller.Add(rol);
            return await _context.SaveChangesAsync() > 0;
        }
        catch (Exception)
        {
            return false;
        }
    }

    /// <summary>
    /// ✏️ Rol günceller
    /// </summary>
    public new async Task<bool> UpdateAsync(Rol rol)
    {
        try
        {
            var existingRol = await _context.Roller.FindAsync(rol.Id);
            if (existingRol == null) return false;

            existingRol.Ad = rol.Ad;
            existingRol.Aciklama = rol.Aciklama;
            existingRol.GuncellenmeTarihi = DateTime.Now;

            return await _context.SaveChangesAsync() > 0;
        }
        catch (Exception)
        {
            return false;
        }
    }

    /// <summary>
    /// 🗑️ Rol siler (soft delete)
    /// </summary>
    public new async Task<bool> DeleteAsync(int id)
    {
        try
        {
            var rol = await _context.Roller.FindAsync(id);
            if (rol == null) return false;

            rol.AktifMi = false;
            rol.GuncellenmeTarihi = DateTime.Now;

            return await _context.SaveChangesAsync() > 0;
        }
        catch (Exception)
        {
            return false;
        }
    }

    /// <summary>
    /// 🔍 Rol adına göre arama yapar
    /// </summary>
    public async Task<IEnumerable<Rol>> SearchAsync(string searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
            return await GetAllAsync();

        return await _context.Roller
            .Where(r => r.AktifMi && 
                       (r.Ad.Contains(searchTerm) || (r.Aciklama != null && r.Aciklama.Contains(searchTerm))))
            .OrderBy(r => r.Ad)
            .ToListAsync();
    }
} 
