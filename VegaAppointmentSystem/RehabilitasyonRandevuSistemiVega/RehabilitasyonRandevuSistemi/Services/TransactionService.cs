using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Logging;
using RehabilitasyonRandevuSistemi.Data;

namespace RehabilitasyonRandevuSistemi.Services;

/// <summary>
/// 🔄 Distributed transaction yönetimi için servis
/// </summary>
public interface ITransactionService
{
    Task<T> ExecuteInTransactionAsync<T>(Func<Task<T>> operation, string operationName);
    Task ExecuteInTransactionAsync(Func<Task> operation, string operationName);
    Task<bool> ExecuteInTransactionWithRollbackAsync<T>(Func<Task<T>> operation, string operationName, Func<T, Task>? onSuccess = null, Func<Exception, Task>? onError = null);
}

public class TransactionService : ITransactionService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<TransactionService> _logger;
    private readonly ICacheService _cacheService;

    public TransactionService(ApplicationDbContext context, ILogger<TransactionService> logger, ICacheService cacheService)
    {
        _context = context;
        _logger = logger;
        _cacheService = cacheService;
    }

    /// <summary>
    /// 🔄 Generic transaction wrapper - Return value ile
    /// </summary>
    public async Task<T> ExecuteInTransactionAsync<T>(Func<Task<T>> operation, string operationName)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            _logger.LogInformation("Transaction başlatıldı: {OperationName}", operationName);
            
            var result = await operation();
            
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
            
            _logger.LogInformation("Transaction başarıyla tamamlandı: {OperationName}", operationName);
            return result;
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            _logger.LogError(ex, "Transaction rollback yapıldı: {OperationName}", operationName);
            throw;
        }
    }

    /// <summary>
    /// 🔄 Generic transaction wrapper - Void operation
    /// </summary>
    public async Task ExecuteInTransactionAsync(Func<Task> operation, string operationName)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            _logger.LogInformation("Transaction başlatıldı: {OperationName}", operationName);
            
            await operation();
            
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
            
            _logger.LogInformation("Transaction başarıyla tamamlandı: {OperationName}", operationName);
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            _logger.LogError(ex, "Transaction rollback yapıldı: {OperationName}", operationName);
            throw;
        }
    }

    /// <summary>
    /// 🔄 Transaction with rollback support - Cache invalidation dahil
    /// </summary>
    public async Task<bool> ExecuteInTransactionWithRollbackAsync<T>(
        Func<Task<T>> operation, 
        string operationName, 
        Func<T, Task>? onSuccess = null, 
        Func<Exception, Task>? onError = null)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            _logger.LogInformation("Transaction başlatıldı: {OperationName}", operationName);
            
            var result = await operation();
            
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
            
            // Success callback (örn: cache invalidation)
            if (onSuccess != null)
            {
                await onSuccess(result);
            }
            
            _logger.LogInformation("Transaction başarıyla tamamlandı: {OperationName}", operationName);
            return true;
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            _logger.LogError(ex, "Transaction rollback yapıldı: {OperationName}", operationName);
            
            // Error callback (örn: notification, logging)
            if (onError != null)
            {
                await onError(ex);
            }
            
            return false;
        }
    }
}

/// <summary>
    /// 🔄 Transaction scope helper - Using pattern
    /// </summary>
    public class TransactionScope : IAsyncDisposable
    {
        private readonly IDbContextTransaction _transaction;
        private readonly ILogger _logger;
        private readonly string _operationName;
        private bool _committed = false;

        public TransactionScope(IDbContextTransaction transaction, ILogger logger, string operationName)
        {
            _transaction = transaction;
            _logger = logger;
            _operationName = operationName;
        }

        public async Task CommitAsync()
        {
            await _transaction.CommitAsync();
            _committed = true;
            _logger.LogInformation("Transaction commit edildi: {OperationName}", _operationName);
        }

        public async ValueTask DisposeAsync()
        {
            if (!_committed)
            {
                await _transaction.RollbackAsync();
                _logger.LogWarning("Transaction rollback yapıldı (dispose): {OperationName}", _operationName);
            }
            await _transaction.DisposeAsync();
        }
    }
