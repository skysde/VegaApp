using Microsoft.EntityFrameworkCore;

namespace RehabilitasyonRandevuSistemi.Helpers;

/// <summary>
/// 🔍 Query optimizasyonu için helper sınıf
/// </summary>
public static class QueryOptimizationHelper
{
    /// <summary>
    /// Randevu query'sini optimize eder
    /// </summary>
    public static IQueryable<Models.Randevu> OptimizeRandevuQuery(IQueryable<Models.Randevu> query, bool isReadOnly = true)
    {
        query = query
            .Include(r => r.Danisan)
            .Include(r => r.Terapist)
            .Include(r => r.UzmanlikAlaniKategorisi)
            .Include(r => r.GrupKatilimcilar)
                .ThenInclude(gk => gk.Danisan);

        if (isReadOnly)
        {
            query = query.AsNoTracking();
        }

        return query;
    }

    /// <summary>
    /// Danışan query'sini optimize eder
    /// </summary>
    public static IQueryable<Models.Danisan> OptimizeDanisanQuery(IQueryable<Models.Danisan> query, bool isReadOnly = true)
    {
        query = query
            .Include(d => d.DanisanDoktorlar)
                .ThenInclude(dd => dd.Doktor)
            .Include(d => d.Devamsizliklar)
            .Include(d => d.GelisimRaporlari.Where(dgr => dgr.AktifMi));

        if (isReadOnly)
        {
            query = query.AsNoTracking();
        }

        return query;
    }

    /// <summary>
    /// Terapist query'sini optimize eder
    /// </summary>
    public static IQueryable<Models.Terapist> OptimizeTerapistQuery(IQueryable<Models.Terapist> query, bool isReadOnly = true)
    {
        // ✅ Single Include chain - Duplicate Include'ları kaldır
        query = query
            .Include(t => t.Randevular.Where(r => r.AktifMi))
                .ThenInclude(r => r.Danisan)
            .Include(t => t.Randevular.Where(r => r.AktifMi))
                .ThenInclude(r => r.UzmanlikAlaniKategorisi)
            .Include(t => t.Izinler.Where(i => i.AktifMi));

        if (isReadOnly)
        {
            query = query.AsNoTracking();
        }

        return query;
    }

    /// <summary>
    /// Seans notu query'sini optimize eder
    /// </summary>
    public static IQueryable<Models.SeansNotu> OptimizeSeansNotuQuery(IQueryable<Models.SeansNotu> query, bool isReadOnly = true)
    {
        query = query
            .Include(sn => sn.Randevu)
                .ThenInclude(r => r!.Danisan)
            .Include(sn => sn.Terapist);

        if (isReadOnly)
        {
            query = query.AsNoTracking();
        }

        return query;
    }

    /// <summary>
    /// Ev ödevi query'sini optimize eder
    /// </summary>
    public static IQueryable<Models.EvOdevi> OptimizeEvOdeviQuery(IQueryable<Models.EvOdevi> query, bool isReadOnly = true)
    {
        query = query
            .Include(eo => eo.Terapist)
            .Include(eo => eo.Danisan)
            .Include(eo => eo.SeansNotu)
            .Include(eo => eo.Dosyalar.Where(d => d.AktifMi));

        if (isReadOnly)
        {
            query = query.AsNoTracking();
        }

        return query;
    }

    /// <summary>
    /// Projection kullanarak sadece gerekli alanları getirir
    /// </summary>
    public static IQueryable<T> UseProjection<T>(IQueryable<T> query) where T : class
    {
        // Projection kullanımı için örnek - gerçek implementasyon entity'ye göre değişir
        return query;
    }

    /// <summary>
    /// Query'yi cache için optimize eder
    /// </summary>
    public static IQueryable<T> OptimizeForCache<T>(IQueryable<T> query) where T : class
    {
        return query.AsNoTracking();
    }

    /// <summary>
    /// 🚀 N+1 Query Prevention: Bulk renk lookup için optimize edilmiş randevu query
    /// </summary>
    public static IQueryable<Models.Randevu> OptimizeRandevuQueryForBulkColors(IQueryable<Models.Randevu> query, bool isReadOnly = true)
    {
        // Sadece renk lookup için gerekli alanları getir
        query = query
            .Include(r => r.Danisan)
            .Include(r => r.Terapist)
            .Include(r => r.UzmanlikAlaniKategorisi)
            .Include(r => r.GrupKatilimcilar)
                .ThenInclude(gk => gk.Danisan);

        if (isReadOnly)
        {
            query = query.AsNoTracking();
        }

        return query;
    }

    /// <summary>
    /// 🚀 Performance: Query execution plan analizi
    /// </summary>
    public static string AnalyzeQueryPerformance<T>(IQueryable<T> query) where T : class
    {
        var sql = query.ToQueryString();
        return $"Query Analysis:\nSQL: {sql}\nEstimated Rows: {query.Count()}";
    }

    /// <summary>
    /// 🚀 Memory Optimization: Large result set için pagination
    /// </summary>
    public static IQueryable<T> OptimizeForLargeResultSet<T>(IQueryable<T> query, int pageSize = 1000) where T : class
    {
        return query
            .Take(pageSize)
            .AsNoTracking();
    }
}
