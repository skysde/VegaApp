using System.Linq.Expressions;

namespace RehabilitasyonRandevuSistemi.Services;

/// <summary>
/// 🎯 Base Specification Implementation
/// </summary>
public abstract class BaseSpecification<T> : ISpecification<T>
{
    public Expression<Func<T, bool>>? Criteria { get; }
    public List<Expression<Func<T, object>>> Includes { get; } = new();
    public List<string> IncludeStrings { get; } = new();
    public Expression<Func<T, object>>? OrderBy { get; }
    public Expression<Func<T, object>>? OrderByDescending { get; }
    public int Take { get; }
    public int Skip { get; }
    public string? SearchTerm { get; }
    public List<Expression<Func<T, object>>> SearchProperties { get; } = new();
    public bool IsActiveOnly { get; }
    public DateTime? StartDate { get; }
    public DateTime? EndDate { get; }
    public Expression<Func<T, DateTime>>? DateProperty { get; }

    protected BaseSpecification(Expression<Func<T, bool>>? criteria = null)
    {
        Criteria = criteria;
    }

    protected BaseSpecification(
        Expression<Func<T, bool>>? criteria = null,
        List<Expression<Func<T, object>>>? includes = null,
        List<string>? includeStrings = null,
        Expression<Func<T, object>>? orderBy = null,
        Expression<Func<T, object>>? orderByDescending = null,
        int take = 0,
        int skip = 0,
        string? searchTerm = null,
        List<Expression<Func<T, object>>>? searchProperties = null,
        bool isActiveOnly = true,
        DateTime? startDate = null,
        DateTime? endDate = null,
        Expression<Func<T, DateTime>>? dateProperty = null)
    {
        Criteria = criteria;
        Includes = includes ?? new();
        IncludeStrings = includeStrings ?? new();
        OrderBy = orderBy;
        OrderByDescending = orderByDescending;
        Take = take;
        Skip = skip;
        SearchTerm = searchTerm;
        SearchProperties = searchProperties ?? new();
        IsActiveOnly = isActiveOnly;
        StartDate = startDate;
        EndDate = endDate;
        DateProperty = dateProperty;
    }

    /// <summary>
    /// 📎 Include ekle
    /// </summary>
    protected void AddInclude(Expression<Func<T, object>> includeExpression)
    {
        Includes.Add(includeExpression);
    }

    /// <summary>
    /// 📎 String include ekle
    /// </summary>
    protected void AddInclude(string includeString)
    {
        IncludeStrings.Add(includeString);
    }

    /// <summary>
    /// 🔄 Order by ekle
    /// </summary>
    protected void AddOrderBy(Expression<Func<T, object>> orderByExpression)
    {
        // OrderBy property'si readonly olduğu için bu metod kullanılamaz
        // Alt sınıflarda constructor'da ayarlanmalı
    }

    /// <summary>
    /// 🔄 Order by descending ekle
    /// </summary>
    protected void AddOrderByDescending(Expression<Func<T, object>> orderByDescendingExpression)
    {
        // OrderByDescending property'si readonly olduğu için bu metod kullanılamaz
        // Alt sınıflarda constructor'da ayarlanmalı
    }

    /// <summary>
    /// 🔍 Arama property'si ekle
    /// </summary>
    protected void AddSearchProperty(Expression<Func<T, object>> searchProperty)
    {
        SearchProperties.Add(searchProperty);
    }
}
