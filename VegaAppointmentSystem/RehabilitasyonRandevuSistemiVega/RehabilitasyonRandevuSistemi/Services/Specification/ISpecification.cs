using System.Linq.Expressions;

namespace RehabilitasyonRandevuSistemi.Services;

/// <summary>
/// 🎯 Specification Pattern Interface
/// </summary>
public interface ISpecification<T>
{
    /// <summary>
    /// 🔍 Where koşulu
    /// </summary>
    Expression<Func<T, bool>>? Criteria { get; }
    
    /// <summary>
    /// 📎 Include edilecek navigation property'ler
    /// </summary>
    List<Expression<Func<T, object>>> Includes { get; }
    
    /// <summary>
    /// 📎 Include edilecek string navigation property'ler
    /// </summary>
    List<string> IncludeStrings { get; }
    
    /// <summary>
    /// 🔄 Order by koşulu
    /// </summary>
    Expression<Func<T, object>>? OrderBy { get; }
    
    /// <summary>
    /// 🔄 Order by descending koşulu
    /// </summary>
    Expression<Func<T, object>>? OrderByDescending { get; }
    
    /// <summary>
    /// 📄 Sayfalama - atlanacak kayıt sayısı
    /// </summary>
    int Take { get; }
    
    /// <summary>
    /// 📄 Sayfalama - alınacak kayıt sayısı
    /// </summary>
    int Skip { get; }
    
    /// <summary>
    /// 🔍 Arama terimi
    /// </summary>
    string? SearchTerm { get; }
    
    /// <summary>
    /// 🔍 Arama yapılacak property'ler
    /// </summary>
    List<Expression<Func<T, object>>> SearchProperties { get; }
    
    /// <summary>
    /// ✅ Aktif kayıtlar mı?
    /// </summary>
    bool IsActiveOnly { get; }
    
    /// <summary>
    /// 📅 Başlangıç tarihi
    /// </summary>
    DateTime? StartDate { get; }
    
    /// <summary>
    /// 📅 Bitiş tarihi
    /// </summary>
    DateTime? EndDate { get; }
    
    /// <summary>
    /// 📅 Tarih property'si
    /// </summary>
    Expression<Func<T, DateTime>>? DateProperty { get; }
}
