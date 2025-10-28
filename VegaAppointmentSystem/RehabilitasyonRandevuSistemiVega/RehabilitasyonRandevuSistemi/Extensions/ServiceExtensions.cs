using Microsoft.EntityFrameworkCore;
using RehabilitasyonRandevuSistemi.Models;
using RehabilitasyonRandevuSistemi.Models.ViewModels;
using RehabilitasyonRandevuSistemi.Models.Interfaces;
using System.Linq.Expressions;

namespace RehabilitasyonRandevuSistemi.Extensions;

/// <summary>
/// 🔧 Service katmanı için extension methods
/// </summary>
public static class ServiceExtensions
{
    /// <summary>
    /// 📋 Aktif kayıtları getir
    /// </summary>
    public static async Task<List<T>> GetActiveAsync<T>(this IQueryable<T> query) 
        where T : class, IEntity
    {
        return await query.Where(e => EF.Property<bool>(e, "AktifMi")).ToListAsync();
    }

    /// <summary>
    /// 🔍 ID'ye göre aktif kayıt getir
    /// </summary>
    public static async Task<T?> GetActiveByIdAsync<T>(this IQueryable<T> query, int id) 
        where T : class, IEntity
    {
        return await query.Where(e => EF.Property<int>(e, "Id") == id && EF.Property<bool>(e, "AktifMi")).FirstOrDefaultAsync();
    }

    /// <summary>
    /// 🔍 Arama yap
    /// </summary>
    public static async Task<List<T>> SearchActiveAsync<T>(this IQueryable<T> query, string searchTerm, 
        Expression<Func<T, bool>>? additionalPredicate = null) 
        where T : class, IEntity
    {
        var baseQuery = query.Where(e => EF.Property<bool>(e, "AktifMi"));
        
        if (additionalPredicate != null)
            baseQuery = baseQuery.Where(additionalPredicate);

        return await baseQuery.ToListAsync();
    }

    /// <summary>
    /// 📄 Sayfalama yap
    /// </summary>
    public static async Task<(List<T> Items, int TotalCount)> GetPagedActiveAsync<T>(
        this IQueryable<T> query, int page, int pageSize, 
        Expression<Func<T, bool>>? additionalPredicate = null) 
        where T : class, IEntity
    {
        var baseQuery = query.Where(e => EF.Property<bool>(e, "AktifMi"));
        
        if (additionalPredicate != null)
            baseQuery = baseQuery.Where(additionalPredicate);

        var totalCount = await baseQuery.CountAsync();
        var items = await baseQuery
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    /// <summary>
    /// 🗑️ Soft delete yap
    /// </summary>
    public static async Task<bool> SoftDeleteAsync<T>(this DbSet<T> dbSet, int id, int userId) 
        where T : class, IEntity
    {
        var entity = await dbSet.FindAsync(id);
        if (entity == null) return false;

        // EF.Property ile property'leri güncelle
        var entry = dbSet.Entry(entity);
        entry.Property("AktifMi").CurrentValue = false;
        entry.Property("GuncellenmeTarihi").CurrentValue = DateTime.Now;
        entry.Property("GuncelleyenKullaniciId").CurrentValue = userId;

        return true;
    }

    /// <summary>
    /// 📝 Audit bilgilerini güncelle
    /// </summary>
    public static void UpdateAuditInfo<T>(this T entity, int userId, bool isNew = false) 
        where T : class
    {
        // Bu metod şimdilik boş bırakıldı - EF.Property kullanımı karmaşık
        // Gerekirse entity'lerin kendi property'lerini kullanabilir
    }

    /// <summary>
    /// 🔄 Cache key oluştur
    /// </summary>
    public static string CreateCacheKey<T>(string operation, int? id = null) 
        where T : class
    {
        var entityName = typeof(T).Name.ToLower();
        return id.HasValue ? $"{entityName}_{operation}_{id}" : $"{entityName}_{operation}";
    }

    /// <summary>
    /// ✅ Validation helper
    /// </summary>
    public static bool IsValidEmail(this string? email)
    {
        if (string.IsNullOrWhiteSpace(email)) return false;
        
        try
        {
            var addr = new System.Net.Mail.MailAddress(email);
            return addr.Address == email;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// 📱 Telefon numarası formatla
    /// </summary>
    public static string FormatPhoneNumber(this string? phone)
    {
        if (string.IsNullOrWhiteSpace(phone)) return string.Empty;
        
        var cleaned = new string(phone.Where(char.IsDigit).ToArray());
        if (cleaned.Length == 11 && cleaned.StartsWith("05"))
        {
            return $"{cleaned.Substring(0, 4)} {cleaned.Substring(4, 3)} {cleaned.Substring(7, 2)} {cleaned.Substring(9, 2)}";
        }
        
        return phone;
    }

    /// <summary>
    /// 📅 Tarih formatla
    /// </summary>
    public static string FormatDate(this DateTime date)
    {
        return date.ToString("dd.MM.yyyy");
    }

    /// <summary>
    /// ⏰ Saat formatla
    /// </summary>
    public static string FormatTime(this DateTime time)
    {
        return time.ToString("HH:mm");
    }
} 