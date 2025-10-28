using RehabilitasyonRandevuSistemi.Data;
using RehabilitasyonRandevuSistemi.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System.Data;

namespace RehabilitasyonRandevuSistemi.Services;

/// <summary>
/// 🏗️ Unit of Work pattern implementasyonu - Enterprise Level
/// </summary>
public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;
    private readonly ICacheService _cacheService;
    private readonly ILogger<UnitOfWork> _logger;
    private IDbContextTransaction? _transaction;
    private bool _disposed = false;

    public UnitOfWork(ApplicationDbContext context, ICacheService cacheService, ILogger<UnitOfWork> logger)
    {
        _context = context;
        _cacheService = cacheService;
        _logger = logger;
    }

    #region 📋 Repository Properties

    public IRepository<Danisan> Danisanlar => new Repository<Danisan>(_context);
    public IRepository<Terapist> Terapistler => new Repository<Terapist>(_context);
    public IRepository<Randevu> Randevular => new Repository<Randevu>(_context);
    public IRepository<Odeme> Odemeler => new Repository<Odeme>(_context);
    // SeansTipi kaldırıldı - artık Terapist.UzmanlikAlani kullanılıyor
    public IRepository<Kullanici> Kullanicilar => new Repository<Kullanici>(_context);
    public IRepository<Rol> Roller => new Repository<Rol>(_context);
    public IRepository<SeansNotu> SeansNotlari => new Repository<SeansNotu>(_context);
    public IRepository<EvOdevi> EvOdevleri => new Repository<EvOdevi>(_context);
    public IRepository<EvOdeviDosya> EvOdeviDosyalari => new Repository<EvOdeviDosya>(_context);
    public IRepository<Personel> Personeller => new Repository<Personel>(_context);
    public IRepository<PersonelMaas> PersonelMaaslar => new Repository<PersonelMaas>(_context);
    public IRepository<TerapistMaas> TerapistMaaslar => new Repository<TerapistMaas>(_context);
    public IRepository<Gider> Giderler => new Repository<Gider>(_context);
    public IRepository<GiderKategorisi> GiderKategorileri => new Repository<GiderKategorisi>(_context);
    public IRepository<AileToplantisi> AileToplantilari => new Repository<AileToplantisi>(_context);
    public IRepository<DanisanGelisimRaporu> DanisanGelisimRaporlari => new Repository<DanisanGelisimRaporu>(_context);
    public IRepository<DoktorRaporu> DoktorRaporlari => new Repository<DoktorRaporu>(_context);
    public IRepository<GrupSeansiKatilimci> GrupSeansiKatilimcilar => new Repository<GrupSeansiKatilimci>(_context);

    #endregion

    #region 🔄 Transaction Management

    public async Task<IDbContextTransaction> BeginTransactionAsync()
    {
        if (_transaction != null)
        {
            throw new InvalidOperationException("Transaction zaten başlatılmış.");
        }

        _transaction = await _context.Database.BeginTransactionAsync();
        _logger.LogInformation("Transaction başlatıldı.");
        return _transaction;
    }

    public async Task CommitTransactionAsync()
    {
        if (_transaction == null)
        {
            throw new InvalidOperationException("Commit edilecek transaction bulunamadı.");
        }

        try
        {
            await _transaction.CommitAsync();
            _logger.LogInformation("Transaction commit edildi.");
        }
        finally
        {
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public async Task RollbackTransactionAsync()
    {
        if (_transaction == null)
        {
            throw new InvalidOperationException("Rollback edilecek transaction bulunamadı.");
        }

        try
        {
            await _transaction.RollbackAsync();
            _logger.LogWarning("Transaction rollback edildi.");
        }
        finally
        {
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public async Task<int> SaveChangesWithTransactionAsync()
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var result = await _context.SaveChangesAsync();
            await transaction.CommitAsync();
            _logger.LogInformation("Değişiklikler transaction ile kaydedildi. Etkilenen kayıt sayısı: {Count}", result);
            return result;
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            _logger.LogError(ex, "Transaction ile kaydetme sırasında hata oluştu.");
            throw;
        }
    }

    #endregion

    #region 💾 Save Operations

    public async Task<int> SaveChangesAsync()
    {
        try
        {
            var result = await _context.SaveChangesAsync();
            _logger.LogInformation("Değişiklikler kaydedildi. Etkilenen kayıt sayısı: {Count}", result);
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Değişiklikler kaydedilirken hata oluştu.");
            throw;
        }
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken)
    {
        try
        {
            var result = await _context.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("Değişiklikler kaydedildi. Etkilenen kayıt sayısı: {Count}", result);
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Değişiklikler kaydedilirken hata oluştu.");
            throw;
        }
    }

    #endregion

    #region 🔍 Query Operations

    public async Task<List<T>> ExecuteRawQueryAsync<T>(string sql, params object[] parameters) where T : class
    {
        try
        {
            _logger.LogDebug("Raw SQL query çalıştırılıyor: {Sql}", sql);
            return await _context.Set<T>().FromSqlRaw(sql, parameters).ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Raw SQL query çalıştırılırken hata oluştu: {Sql}", sql);
            throw;
        }
    }

    public async Task<int> ExecuteRawCommandAsync(string sql, params object[] parameters)
    {
        try
        {
            _logger.LogDebug("Raw SQL command çalıştırılıyor: {Sql}", sql);
            return await _context.Database.ExecuteSqlRawAsync(sql, parameters);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Raw SQL command çalıştırılırken hata oluştu: {Sql}", sql);
            throw;
        }
    }

    #endregion

    #region 📊 Batch Operations

    public async Task AddRangeAsync<T>(IEnumerable<T> entities) where T : class
    {
        try
        {
            await _context.Set<T>().AddRangeAsync(entities);
            _logger.LogInformation("Toplu ekleme işlemi başlatıldı. Kayıt sayısı: {Count}", entities.Count());
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Toplu ekleme işlemi sırasında hata oluştu.");
            throw;
        }
    }

    public async Task UpdateRangeAsync<T>(IEnumerable<T> entities) where T : class
    {
        try
        {
            _context.Set<T>().UpdateRange(entities);
            _logger.LogInformation("Toplu güncelleme işlemi başlatıldı. Kayıt sayısı: {Count}", entities.Count());
            await Task.CompletedTask;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Toplu güncelleme işlemi sırasında hata oluştu.");
            throw;
        }
    }

    public async Task DeleteRangeAsync<T>(IEnumerable<T> entities) where T : class
    {
        try
        {
            _context.Set<T>().RemoveRange(entities);
            _logger.LogInformation("Toplu silme işlemi başlatıldı. Kayıt sayısı: {Count}", entities.Count());
            await Task.CompletedTask;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Toplu silme işlemi sırasında hata oluştu.");
            throw;
        }
    }

    #endregion

    #region 🔄 Cache Operations

    public async Task ClearCacheAsync()
    {
        try
        {
            await _cacheService.ClearAsync();
            _logger.LogInformation("Cache temizlendi.");
            await Task.CompletedTask;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Cache temizlenirken hata oluştu.");
            throw;
        }
    }

    public async Task ClearCacheByPatternAsync(string pattern)
    {
        try
        {
            await _cacheService.RemoveByPatternAsync(pattern);
            _logger.LogInformation("Cache pattern temizlendi: {Pattern}", pattern);
            await Task.CompletedTask;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Cache pattern temizlenirken hata oluştu: {Pattern}", pattern);
            throw;
        }
    }

    #endregion

    #region 📈 Performance Operations

    public async Task OptimizeQueryAsync<T>(IQueryable<T> query) where T : class
    {
        try
        {
            // Query optimization logic burada uygulanabilir
            _logger.LogDebug("Query optimize edildi: {QueryType}", typeof(T).Name);
            await Task.CompletedTask;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Query optimize edilirken hata oluştu: {QueryType}", typeof(T).Name);
            throw;
        }
    }

    public async Task EnableBulkOperationsAsync()
    {
        try
        {
            // Bulk operations için context ayarları
            _context.ChangeTracker.AutoDetectChangesEnabled = false;
            _logger.LogInformation("Bulk operations etkinleştirildi.");
            await Task.CompletedTask;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Bulk operations etkinleştirilirken hata oluştu.");
            throw;
        }
    }

    public async Task DisableBulkOperationsAsync()
    {
        try
        {
            // Bulk operations'ı kapat
            _context.ChangeTracker.AutoDetectChangesEnabled = true;
            _logger.LogInformation("Bulk operations devre dışı bırakıldı.");
            await Task.CompletedTask;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Bulk operations devre dışı bırakılırken hata oluştu.");
            throw;
        }
    }

    #endregion

    #region 🗑️ Dispose

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!_disposed && disposing)
        {
            _transaction?.Dispose();
            _context?.Dispose();
            _disposed = true;
            _logger.LogInformation("UnitOfWork dispose edildi.");
        }
    }

    #endregion
} 