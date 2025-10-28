using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore.Query;

namespace RehabilitasyonRandevuSistemi.Services;

/// <summary>
/// 🏗️ Generic Repository Interface - Enterprise Level
/// </summary>
public interface IRepository<T> where T : class
{
    // 🔍 Basic CRUD Operations
    Task<T?> GetByIdAsync(int id);
    Task<T?> GetByIdAsync(int id, params Expression<Func<T, object>>[] includes);
    Task<List<T>> GetAllAsync();
    Task<List<T>> GetAllAsync(params Expression<Func<T, object>>[] includes);
    Task<List<T>> FindAsync(Expression<Func<T, bool>> predicate);
    Task<List<T>> FindAsync(Expression<Func<T, bool>> predicate, params Expression<Func<T, object>>[] includes);
    Task<List<T>> FindAsyncIgnoreFilters(Expression<Func<T, bool>> predicate);
    Task<List<T>> FindAsyncIgnoreFilters(Expression<Func<T, bool>> predicate, params Expression<Func<T, object>>[] includes);
    
    // ➕ Add Operations
    Task AddAsync(T entity);
    Task AddRangeAsync(IEnumerable<T> entities);
    
    // ✏️ Update Operations
    Task UpdateAsync(T entity);
    Task UpdateRangeAsync(IEnumerable<T> entities);
    
    // 🗑️ Delete Operations
    Task DeleteAsync(T entity);
    Task DeleteAsync(int id);
    Task DeleteRangeAsync(IEnumerable<T> entities);
    Task SoftDeleteAsync(int id);
    
    // 📊 Advanced Query Operations
    Task<T?> GetFirstOrDefaultAsync(Expression<Func<T, bool>> predicate);
    Task<T?> GetFirstOrDefaultAsync(Expression<Func<T, bool>> predicate, params Expression<Func<T, object>>[] includes);
    Task<T?> GetLastOrDefaultAsync(Expression<Func<T, bool>> predicate);
    Task<T?> GetLastOrDefaultAsync(Expression<Func<T, bool>> predicate, params Expression<Func<T, object>>[] includes);
    
    // 📄 Pagination
    Task<(List<T> Items, int TotalCount)> GetPagedAsync(int page, int pageSize);
    Task<(List<T> Items, int TotalCount)> GetPagedAsync(int page, int pageSize, Expression<Func<T, bool>> predicate);
    Task<(List<T> Items, int TotalCount)> GetPagedAsync(int page, int pageSize, Expression<Func<T, bool>> predicate, params Expression<Func<T, object>>[] includes);
    
    // 🔢 Count Operations
    Task<int> CountAsync();
    Task<int> CountAsync(Expression<Func<T, bool>> predicate);
    
    // ✅ Exists Operations
    Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate);
    Task<bool> ExistsAsync(int id);
    
    // 🔍 Search Operations
    Task<List<T>> SearchAsync(string searchTerm, params Expression<Func<T, object>>[] searchProperties);
    Task<List<T>> SearchAsync(string searchTerm, Expression<Func<T, bool>> additionalPredicate, params Expression<Func<T, object>>[] searchProperties);
    
    // 📈 Aggregation Operations
    Task<decimal> SumAsync(Expression<Func<T, decimal>> selector);
    Task<decimal> SumAsync(Expression<Func<T, decimal>> selector, Expression<Func<T, bool>> predicate);
    Task<double> AverageAsync(Expression<Func<T, double>> selector);
    Task<double> AverageAsync(Expression<Func<T, double>> selector, Expression<Func<T, bool>> predicate);
    Task<TValue> MaxAsync<TValue>(Expression<Func<T, TValue>> selector);
    Task<TValue> MinAsync<TValue>(Expression<Func<T, TValue>> selector);
    
    // 🔄 Batch Operations
    Task<int> SaveChangesAsync();
    Task<int> SaveChangesWithTransactionAsync();
    
    // 🎯 Specification Pattern Support
    Task<List<T>> GetBySpecificationAsync(ISpecification<T> specification);
    Task<T?> GetFirstOrDefaultBySpecificationAsync(ISpecification<T> specification);
    Task<int> CountBySpecificationAsync(ISpecification<T> specification);
    Task<bool> ExistsBySpecificationAsync(ISpecification<T> specification);
} 