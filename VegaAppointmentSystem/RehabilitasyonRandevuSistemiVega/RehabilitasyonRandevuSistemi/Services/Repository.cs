using Microsoft.EntityFrameworkCore;
using RehabilitasyonRandevuSistemi.Data;
using System.Linq.Expressions;
using System.Reflection;

namespace RehabilitasyonRandevuSistemi.Services;

/// <summary>
/// 🏗️ Generic Repository Implementation - Enterprise Level
/// </summary>
public class Repository<T> : IRepository<T> where T : class
{
    protected readonly ApplicationDbContext _context;
    protected readonly DbSet<T> _dbSet;

    public Repository(ApplicationDbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    #region 🔍 Basic CRUD Operations

    public async Task<T?> GetByIdAsync(int id) => await _dbSet.FindAsync(id);

    public async Task<T?> GetByIdAsync(int id, params Expression<Func<T, object>>[] includes)
    {
        var query = _dbSet.AsQueryable();
        foreach (var include in includes)
        {
            query = query.Include(include);
        }
        return await query.FirstOrDefaultAsync(e => EF.Property<int>(e, "Id") == id);
    }

    public async Task<List<T>> GetAllAsync() => await _dbSet.ToListAsync();

    public async Task<List<T>> GetAllAsync(params Expression<Func<T, object>>[] includes)
    {
        var query = _dbSet.AsQueryable();
        foreach (var include in includes)
        {
            query = query.Include(include);
        }
        return await query.ToListAsync();
    }

    public async Task<List<T>> FindAsync(Expression<Func<T, bool>> predicate) => await _dbSet.Where(predicate).ToListAsync();

    public async Task<List<T>> FindAsync(Expression<Func<T, bool>> predicate, params Expression<Func<T, object>>[] includes)
    {
        var query = _dbSet.AsQueryable();
        foreach (var include in includes)
        {
            query = query.Include(include);
        }
        return await query.Where(predicate).ToListAsync();
    }

    public async Task<List<T>> FindAsyncIgnoreFilters(Expression<Func<T, bool>> predicate) => await _dbSet.IgnoreQueryFilters().Where(predicate).ToListAsync();

    public async Task<List<T>> FindAsyncIgnoreFilters(Expression<Func<T, bool>> predicate, params Expression<Func<T, object>>[] includes)
    {
        var query = _dbSet.IgnoreQueryFilters().AsQueryable();
        foreach (var include in includes)
        {
            query = query.Include(include);
        }
        return await query.Where(predicate).ToListAsync();
    }

    #endregion

    #region ➕ Add Operations

    public async Task AddAsync(T entity)
    {
        await _dbSet.AddAsync(entity);
    }

    public async Task AddRangeAsync(IEnumerable<T> entities)
    {
        await _dbSet.AddRangeAsync(entities);
    }

    #endregion

    #region ✏️ Update Operations

    public async Task UpdateAsync(T entity)
    {
        _dbSet.Update(entity);
        await Task.CompletedTask;
    }

    public async Task UpdateRangeAsync(IEnumerable<T> entities)
    {
        _dbSet.UpdateRange(entities);
        await Task.CompletedTask;
    }

    #endregion

    #region 🗑️ Delete Operations

    public async Task DeleteAsync(T entity)
    {
        _dbSet.Remove(entity);
        await Task.CompletedTask;
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await GetByIdAsync(id);
        if (entity != null)
        {
            _dbSet.Remove(entity);
        }
        await Task.CompletedTask;
    }

    public async Task DeleteRangeAsync(IEnumerable<T> entities)
    {
        _dbSet.RemoveRange(entities);
        await Task.CompletedTask;
    }

    public async Task SoftDeleteAsync(int id)
    {
        var entity = await GetByIdAsync(id);
        if (entity != null)
        {
            // Soft delete için AktifMi property'sini false yap
            var property = typeof(T).GetProperty("AktifMi");
            if (property != null && property.CanWrite)
            {
                property.SetValue(entity, false);
                await UpdateAsync(entity);
            }
            else
            {
                await DeleteAsync(entity);
            }
        }
    }

    #endregion

    #region 📊 Advanced Query Operations

    public async Task<T?> GetFirstOrDefaultAsync(Expression<Func<T, bool>> predicate) => await _dbSet.FirstOrDefaultAsync(predicate);

    public async Task<T?> GetFirstOrDefaultAsync(Expression<Func<T, bool>> predicate, params Expression<Func<T, object>>[] includes)
    {
        var query = _dbSet.AsQueryable();
        foreach (var include in includes)
        {
            query = query.Include(include);
        }
        return await query.FirstOrDefaultAsync(predicate);
    }

    public async Task<T?> GetLastOrDefaultAsync(Expression<Func<T, bool>> predicate) => await _dbSet.OrderByDescending(e => EF.Property<int>(e, "Id")).FirstOrDefaultAsync(predicate);

    public async Task<T?> GetLastOrDefaultAsync(Expression<Func<T, bool>> predicate, params Expression<Func<T, object>>[] includes)
    {
        var query = _dbSet.AsQueryable();
        foreach (var include in includes)
        {
            query = query.Include(include);
        }
        return await query.OrderByDescending(e => EF.Property<int>(e, "Id")).FirstOrDefaultAsync(predicate);
    }

    #endregion

    #region 📄 Pagination

    public async Task<(List<T> Items, int TotalCount)> GetPagedAsync(int page, int pageSize)
    {
        var totalCount = await _dbSet.CountAsync();
        var items = await _dbSet
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
        
        return (items, totalCount);
    }

    public async Task<(List<T> Items, int TotalCount)> GetPagedAsync(int page, int pageSize, Expression<Func<T, bool>> predicate)
    {
        var query = _dbSet.Where(predicate);
        var totalCount = await query.CountAsync();
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
        
        return (items, totalCount);
    }

    public async Task<(List<T> Items, int TotalCount)> GetPagedAsync(int page, int pageSize, Expression<Func<T, bool>> predicate, params Expression<Func<T, object>>[] includes)
    {
        var query = _dbSet.AsQueryable();
        foreach (var include in includes)
        {
            query = query.Include(include);
        }
        
        query = query.Where(predicate);
        var totalCount = await query.CountAsync();
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
        
        return (items, totalCount);
    }

    #endregion

    #region 🔢 Count Operations

    public async Task<int> CountAsync() => await _dbSet.CountAsync();

    public async Task<int> CountAsync(Expression<Func<T, bool>> predicate) => await _dbSet.CountAsync(predicate);

    #endregion

    #region ✅ Exists Operations

    public async Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate) => await _dbSet.AnyAsync(predicate);

    public async Task<bool> ExistsAsync(int id) => await _dbSet.AnyAsync(e => EF.Property<int>(e, "Id") == id);

    #endregion

    #region 🔍 Search Operations

    public async Task<List<T>> SearchAsync(string searchTerm, params Expression<Func<T, object>>[] searchProperties)
    {
        if (string.IsNullOrWhiteSpace(searchTerm) || !searchProperties.Any())
            return await GetAllAsync();

        var query = _dbSet.AsQueryable();
        var parameter = Expression.Parameter(typeof(T), "x");
        Expression? combinedExpression = null;

        foreach (var property in searchProperties)
        {
            var propertyAccess = Expression.Invoke(property, parameter);
            var containsMethod = typeof(string).GetMethod("Contains", new[] { typeof(string) });
            var toLowerMethod = typeof(string).GetMethod("ToLower", Type.EmptyTypes);
            
            if (propertyAccess.Type == typeof(string))
            {
                var toLowerCall = Expression.Call(propertyAccess, toLowerMethod!);
                var containsCall = Expression.Call(toLowerCall, containsMethod!, Expression.Constant(searchTerm.ToLower()));
                
                if (combinedExpression == null)
                    combinedExpression = containsCall;
                else
                    combinedExpression = Expression.OrElse(combinedExpression, containsCall);
            }
        }

        if (combinedExpression != null)
        {
            var lambda = Expression.Lambda<Func<T, bool>>(combinedExpression, parameter);
            query = query.Where(lambda);
        }

        return await query.ToListAsync();
    }

    public async Task<List<T>> SearchAsync(string searchTerm, Expression<Func<T, bool>> additionalPredicate, params Expression<Func<T, object>>[] searchProperties)
    {
        var searchResults = await SearchAsync(searchTerm, searchProperties);
        var query = searchResults.AsQueryable();
        return query.Where(additionalPredicate).ToList();
    }

    #endregion

    #region 📈 Aggregation Operations

    public async Task<decimal> SumAsync(Expression<Func<T, decimal>> selector) => await _dbSet.SumAsync(selector);

    public async Task<decimal> SumAsync(Expression<Func<T, decimal>> selector, Expression<Func<T, bool>> predicate) => await _dbSet.Where(predicate).SumAsync(selector);

    public async Task<double> AverageAsync(Expression<Func<T, double>> selector) => await _dbSet.AverageAsync(selector);

    public async Task<double> AverageAsync(Expression<Func<T, double>> selector, Expression<Func<T, bool>> predicate) => await _dbSet.Where(predicate).AverageAsync(selector);

    public async Task<TValue> MaxAsync<TValue>(Expression<Func<T, TValue>> selector) => await _dbSet.MaxAsync(selector);

    public async Task<TValue> MinAsync<TValue>(Expression<Func<T, TValue>> selector) => await _dbSet.MinAsync(selector);

    #endregion

    #region 🔄 Batch Operations

    public async Task<int> SaveChangesAsync() => await _context.SaveChangesAsync();

    public async Task<int> SaveChangesWithTransactionAsync()
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var result = await _context.SaveChangesAsync();
            await transaction.CommitAsync();
            return result;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    #endregion

    #region 🎯 Specification Pattern Support

    public async Task<List<T>> GetBySpecificationAsync(ISpecification<T> specification)
    {
        return await ApplySpecification(specification).ToListAsync();
    }

    public async Task<T?> GetFirstOrDefaultBySpecificationAsync(ISpecification<T> specification)
    {
        return await ApplySpecification(specification).FirstOrDefaultAsync();
    }

    public async Task<int> CountBySpecificationAsync(ISpecification<T> specification)
    {
        return await ApplySpecification(specification).CountAsync();
    }

    public async Task<bool> ExistsBySpecificationAsync(ISpecification<T> specification)
    {
        return await ApplySpecification(specification).AnyAsync();
    }

    private IQueryable<T> ApplySpecification(ISpecification<T> specification)
    {
        return SpecificationEvaluator<T>.GetQuery(_dbSet.AsQueryable(), specification);
    }

    #endregion
} 