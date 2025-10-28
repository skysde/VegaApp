using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using RehabilitasyonRandevuSistemi.Data;
using RehabilitasyonRandevuSistemi.Models;
using RehabilitasyonRandevuSistemi.Models.ViewModels;
using RehabilitasyonRandevuSistemi.Helpers;
using System.Linq.Expressions;

namespace RehabilitasyonRandevuSistemi.Services;

/// <summary>
/// 🔧 Tüm Service'ler için ortak base class
/// </summary>
public abstract class BaseService<TEntity, TViewModel> : IBaseService<TEntity, TViewModel>
    where TEntity : class
    where TViewModel : BaseViewModel
{
    protected readonly ApplicationDbContext _context;
    protected readonly ILogger _logger;
    protected readonly ICacheService _cacheService;
    protected readonly IQueryOptimizationService? _queryOptimizationService;

    protected BaseService(
        ApplicationDbContext context,
        ILogger logger,
        ICacheService cacheService,
        IQueryOptimizationService? queryOptimizationService = null)
    {
        _context = context;
        _logger = logger;
        _cacheService = cacheService;
        _queryOptimizationService = queryOptimizationService;
    }

    /// <summary>
    /// 📋 Tüm kayıtları getir
    /// </summary>
    public virtual async Task<List<TEntity>> GetAllAsync()
    {
        return await ExceptionHelper.ExecuteAsync(async () =>
        {
            var cacheKey = $"all_{typeof(TEntity).Name.ToLower()}";
            var cachedData = await _cacheService.GetAsync<List<TEntity>>(cacheKey);
            
            if (cachedData != null)
                return cachedData;

            var data = await _context.Set<TEntity>().ToListAsync();
            await _cacheService.SetAsync(cacheKey, data, TimeSpan.FromMinutes(30));
            
            return data;
        }, _logger, $"GetAllAsync - {typeof(TEntity).Name}", new List<TEntity>());
    }

    /// <summary>
    /// 🔍 ID'ye göre getir
    /// </summary>
    public virtual async Task<TEntity?> GetByIdAsync(int id)
    {
        return await ExceptionHelper.ExecuteAsync(async () =>
        {
            var cacheKey = $"{typeof(TEntity).Name.ToLower()}_{id}";
            var cachedData = await _cacheService.GetAsync<TEntity>(cacheKey);
            
            if (cachedData != null)
                return cachedData;

            var data = await _context.Set<TEntity>().FindAsync(id);
            if (data != null)
                await _cacheService.SetAsync(cacheKey, data, TimeSpan.FromMinutes(30));
            
            return data;
        }, _logger, $"GetByIdAsync - {typeof(TEntity).Name} - ID: {id}", null);
    }

    /// <summary>
    /// ➕ Yeni kayıt ekle
    /// </summary>
    public virtual async Task<bool> AddAsync(TEntity entity)
    {
        try
        {
            _context.Set<TEntity>().Add(entity);
            var result = await _context.SaveChangesAsync() > 0;
            
            if (result)
            {
                await InvalidateCacheAsync();
                _logger.LogInformation("Yeni kayıt eklendi: {EntityType}", typeof(TEntity).Name);
            }
            
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "AddAsync hatası: {EntityType}", typeof(TEntity).Name);
            throw;
        }
    }

    /// <summary>
    /// ✏️ Kayıt güncelle
    /// </summary>
    public virtual async Task<bool> UpdateAsync(TEntity entity)
    {
        try
        {
            _context.Set<TEntity>().Update(entity);
            var result = await _context.SaveChangesAsync() > 0;
            
            if (result)
            {
                await InvalidateCacheAsync();
                _logger.LogInformation("Kayıt güncellendi: {EntityType}", typeof(TEntity).Name);
            }
            
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "UpdateAsync hatası: {EntityType}", typeof(TEntity).Name);
            throw;
        }
    }

    /// <summary>
    /// 🗑️ Kayıt sil
    /// </summary>
    public virtual async Task<bool> DeleteAsync(int id)
    {
        try
        {
            var entity = await GetByIdAsync(id);
            if (entity == null)
                return false;

            _context.Set<TEntity>().Remove(entity);
            var result = await _context.SaveChangesAsync() > 0;
            
            if (result)
            {
                await InvalidateCacheAsync();
                _logger.LogInformation("Kayıt silindi: {EntityType}, ID: {Id}", typeof(TEntity).Name, id);
            }
            
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "DeleteAsync hatası: {EntityType}, ID: {Id}", typeof(TEntity).Name, id);
            throw;
        }
    }

    /// <summary>
    /// 🔍 Koşula göre getir
    /// </summary>
    public virtual async Task<List<TEntity>> GetByConditionAsync(Expression<Func<TEntity, bool>> predicate)
    {
        try
        {
            return await _context.Set<TEntity>().Where(predicate).ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "GetByConditionAsync hatası: {EntityType}", typeof(TEntity).Name);
            throw;
        }
    }

    /// <summary>
    /// 📊 Sayfalama ile getir
    /// </summary>
    public virtual async Task<(List<TEntity> Items, int TotalCount)> GetPagedAsync(
        int page, int pageSize, Expression<Func<TEntity, bool>>? predicate = null)
    {
        try
        {
            var query = _context.Set<TEntity>().AsQueryable();
            
            if (predicate != null)
                query = query.Where(predicate);

            var totalCount = await query.CountAsync();
            var items = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "GetPagedAsync hatası: {EntityType}", typeof(TEntity).Name);
            throw;
        }
    }

    /// <summary>
    /// 🔍 Arama yap
    /// </summary>
    public virtual async Task<List<TEntity>> SearchAsync(string searchTerm, 
        Expression<Func<TEntity, bool>>? additionalPredicate = null)
    {
        try
        {
            var query = _context.Set<TEntity>().AsQueryable();
            
            if (additionalPredicate != null)
                query = query.Where(additionalPredicate);

            // Alt sınıflar bu metodu override ederek kendi arama mantığını uygulayabilir
            return await query.ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "SearchAsync hatası: {EntityType}", typeof(TEntity).Name);
            throw;
        }
    }

    /// <summary>
    /// 🔄 Cache temizle
    /// </summary>
    protected virtual async Task InvalidateCacheAsync()
    {
        var pattern = $"{typeof(TEntity).Name.ToLower()}_*";
        await _cacheService.RemoveByPatternAsync(pattern);
        await _cacheService.RemoveAsync($"all_{typeof(TEntity).Name.ToLower()}");
    }

    /// <summary>
    /// 🎯 Validation
    /// </summary>
    public virtual bool Validate(TViewModel viewModel)
    {
        return viewModel.Validate();
    }

    /// <summary>
    /// 🔍 Query optimizasyonu uygula
    /// </summary>
    protected virtual IQueryable<TEntity> OptimizeQuery(IQueryable<TEntity> query)
    {
        if (_queryOptimizationService != null)
        {
            return _queryOptimizationService.OptimizeQuery(query);
        }
        return query;
    }

    /// <summary>
    /// 🔍 Query performansını analiz et
    /// </summary>
    protected virtual async Task<QueryPerformanceReport> AnalyzeQueryPerformanceAsync(IQueryable<TEntity> query)
    {
        if (_queryOptimizationService != null)
        {
            return await _queryOptimizationService.AnalyzeQueryPerformanceAsync(query);
        }
        
        return new QueryPerformanceReport
        {
            QueryString = query?.ToString() ?? string.Empty,
            AnalyzedAt = DateTime.Now
        };
    }

    /// <summary>
    /// 📝 Loglama
    /// </summary>
    protected void LogInfo(string message, params object[] args)
    {
        _logger.LogInformation(message, args);
    }

    protected void LogWarning(string message, params object[] args)
    {
        _logger.LogWarning(message, args);
    }

    protected void LogError(Exception ex, string message, params object[] args)
    {
        _logger.LogError(ex, message, args);
    }
}

/// <summary>
/// 🔧 Base Service Interface
/// </summary>
public interface IBaseService<TEntity, TViewModel>
    where TEntity : class
    where TViewModel : BaseViewModel
{
    Task<List<TEntity>> GetAllAsync();
    Task<TEntity?> GetByIdAsync(int id);
    Task<bool> AddAsync(TEntity entity);
    Task<bool> UpdateAsync(TEntity entity);
    Task<bool> DeleteAsync(int id);
    Task<List<TEntity>> GetByConditionAsync(Expression<Func<TEntity, bool>> predicate);
    Task<(List<TEntity> Items, int TotalCount)> GetPagedAsync(int page, int pageSize, Expression<Func<TEntity, bool>>? predicate = null);
    Task<List<TEntity>> SearchAsync(string searchTerm, Expression<Func<TEntity, bool>>? additionalPredicate = null);
    bool Validate(TViewModel viewModel);
} 