using RehabilitasyonRandevuSistemi.Models;
using Microsoft.EntityFrameworkCore.Storage;

namespace RehabilitasyonRandevuSistemi.Services;

/// <summary>
/// 🏗️ Unit of Work pattern - Enterprise Level Transaction Management
/// </summary>
public interface IUnitOfWork : IDisposable
{
    #region 📋 Repository Properties
    
    IRepository<Danisan> Danisanlar { get; }
    IRepository<Terapist> Terapistler { get; }
    IRepository<Randevu> Randevular { get; }
    IRepository<Odeme> Odemeler { get; }
    // SeansTipi kaldırıldı - artık Terapist.UzmanlikAlani kullanılıyor
    IRepository<Kullanici> Kullanicilar { get; }
    IRepository<Rol> Roller { get; }
    IRepository<SeansNotu> SeansNotlari { get; }
    IRepository<EvOdevi> EvOdevleri { get; }
    IRepository<EvOdeviDosya> EvOdeviDosyalari { get; }
    IRepository<Personel> Personeller { get; }
    IRepository<PersonelMaas> PersonelMaaslar { get; }
    IRepository<TerapistMaas> TerapistMaaslar { get; }
    IRepository<Gider> Giderler { get; }
    IRepository<GiderKategorisi> GiderKategorileri { get; }
    IRepository<AileToplantisi> AileToplantilari { get; }
    IRepository<DanisanGelisimRaporu> DanisanGelisimRaporlari { get; }
    IRepository<DoktorRaporu> DoktorRaporlari { get; }
    IRepository<GrupSeansiKatilimci> GrupSeansiKatilimcilar { get; }
    
    #endregion

    #region 🔄 Transaction Management
    
    /// <summary>
    /// 🔄 Transaction başlat
    /// </summary>
    Task<IDbContextTransaction> BeginTransactionAsync();
    
    /// <summary>
    /// ✅ Transaction commit et
    /// </summary>
    Task CommitTransactionAsync();
    
    /// <summary>
    /// ❌ Transaction rollback et
    /// </summary>
    Task RollbackTransactionAsync();
    
    /// <summary>
    /// 🔄 Transaction ile kaydet
    /// </summary>
    Task<int> SaveChangesWithTransactionAsync();
    
    #endregion

    #region 💾 Save Operations
    
    /// <summary>
    /// 💾 Değişiklikleri kaydet
    /// </summary>
    Task<int> SaveChangesAsync();
    
    /// <summary>
    /// 💾 Değişiklikleri kaydet (async)
    /// </summary>
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
    
    #endregion

    #region 🔍 Query Operations
    
    /// <summary>
    /// 🔍 Raw SQL query çalıştır
    /// </summary>
    Task<List<T>> ExecuteRawQueryAsync<T>(string sql, params object[] parameters) where T : class;
    
    /// <summary>
    /// 🔍 Raw SQL command çalıştır
    /// </summary>
    Task<int> ExecuteRawCommandAsync(string sql, params object[] parameters);
    
    #endregion

    #region 📊 Batch Operations
    
    /// <summary>
    /// 📊 Toplu ekleme
    /// </summary>
    Task AddRangeAsync<T>(IEnumerable<T> entities) where T : class;
    
    /// <summary>
    /// 📊 Toplu güncelleme
    /// </summary>
    Task UpdateRangeAsync<T>(IEnumerable<T> entities) where T : class;
    
    /// <summary>
    /// 📊 Toplu silme
    /// </summary>
    Task DeleteRangeAsync<T>(IEnumerable<T> entities) where T : class;
    
    #endregion

    #region 🔄 Cache Operations
    
    /// <summary>
    /// 🗑️ Cache temizle
    /// </summary>
    Task ClearCacheAsync();
    
    /// <summary>
    /// 🗑️ Belirli pattern'e göre cache temizle
    /// </summary>
    Task ClearCacheByPatternAsync(string pattern);
    
    #endregion

    #region 📈 Performance Operations
    
    /// <summary>
    /// 📈 Query performansını optimize et
    /// </summary>
    Task OptimizeQueryAsync<T>(IQueryable<T> query) where T : class;
    
    /// <summary>
    /// 📈 Bulk operations için optimize et
    /// </summary>
    Task EnableBulkOperationsAsync();
    
    /// <summary>
    /// 📈 Bulk operations'ı kapat
    /// </summary>
    Task DisableBulkOperationsAsync();
    
    #endregion
} 