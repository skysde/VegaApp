using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace RehabilitasyonRandevuSistemi.Services;

/// <summary>
/// 🎯 Specification Evaluator - Query'leri specification'a göre oluşturur
/// </summary>
public static class SpecificationEvaluator<T> where T : class
{
    /// <summary>
    /// 🔍 Specification'ı query'ye uygula
    /// </summary>
    public static IQueryable<T> GetQuery(IQueryable<T> inputQuery, ISpecification<T> specification)
    {
        var query = inputQuery;

        // 🔍 Where koşulu
        if (specification.Criteria != null)
        {
            query = query.Where(specification.Criteria);
        }

        // 📎 Include'lar
        query = specification.Includes.Aggregate(query, (current, include) => current.Include(include));

        // 📎 String include'lar
        query = specification.IncludeStrings.Aggregate(query, (current, include) => current.Include(include));

        // 🔍 Arama
        if (!string.IsNullOrWhiteSpace(specification.SearchTerm) && specification.SearchProperties.Any())
        {
            query = ApplySearch(query, specification.SearchTerm, specification.SearchProperties);
        }

        // 📅 Tarih aralığı
        if (specification.StartDate.HasValue || specification.EndDate.HasValue)
        {
            query = ApplyDateRange(query, specification.StartDate, specification.EndDate, specification.DateProperty);
        }

        // ✅ Aktif kayıtlar
        if (specification.IsActiveOnly)
        {
            query = ApplyActiveFilter(query);
        }

        // 🔄 Sıralama
        if (specification.OrderBy != null)
        {
            query = query.OrderBy(specification.OrderBy);
        }
        else if (specification.OrderByDescending != null)
        {
            query = query.OrderByDescending(specification.OrderByDescending);
        }

        // 📄 Sayfalama
        if (specification.Skip > 0)
        {
            query = query.Skip(specification.Skip);
        }

        if (specification.Take > 0)
        {
            query = query.Take(specification.Take);
        }

        return query;
    }

    /// <summary>
    /// 🔍 Arama uygula
    /// </summary>
    private static IQueryable<T> ApplySearch(IQueryable<T> query, string searchTerm, List<Expression<Func<T, object>>> searchProperties)
    {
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

        return query;
    }

    /// <summary>
    /// 📅 Tarih aralığı uygula
    /// </summary>
    private static IQueryable<T> ApplyDateRange(IQueryable<T> query, DateTime? startDate, DateTime? endDate, Expression<Func<T, DateTime>>? dateProperty)
    {
        if (dateProperty == null) return query;

        if (startDate.HasValue)
        {
            var startDateExpression = Expression.GreaterThanOrEqual(dateProperty.Body, Expression.Constant(startDate.Value));
            var startDateLambda = Expression.Lambda<Func<T, bool>>(startDateExpression, dateProperty.Parameters[0]);
            query = query.Where(startDateLambda);
        }

        if (endDate.HasValue)
        {
            var endDateExpression = Expression.LessThanOrEqual(dateProperty.Body, Expression.Constant(endDate.Value));
            var endDateLambda = Expression.Lambda<Func<T, bool>>(endDateExpression, dateProperty.Parameters[0]);
            query = query.Where(endDateLambda);
        }

        return query;
    }

    /// <summary>
    /// ✅ Aktif kayıtlar filtresi uygula
    /// </summary>
    private static IQueryable<T> ApplyActiveFilter(IQueryable<T> query)
    {
        var parameter = Expression.Parameter(typeof(T), "x");
        var property = Expression.Property(parameter, "AktifMi");
        var condition = Expression.Equal(property, Expression.Constant(true));
        var lambda = Expression.Lambda<Func<T, bool>>(condition, parameter);
        
        return query.Where(lambda);
    }
}
