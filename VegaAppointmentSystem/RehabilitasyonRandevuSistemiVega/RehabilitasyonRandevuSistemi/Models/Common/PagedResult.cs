namespace RehabilitasyonRandevuSistemi.Models.Common;

/// <summary>
/// 📊 Sayfalama sonucu için generic sınıf
/// </summary>
/// <typeparam name="T">Sayfalanacak veri tipi</typeparam>
public class PagedResult<T>
{
    /// <summary>
    /// 📋 Sayfa verileri
    /// </summary>
    public List<T> Items { get; set; } = new();

    /// <summary>
    /// 📄 Mevcut sayfa
    /// </summary>
    public int CurrentPage { get; set; }

    /// <summary>
    /// 📄 Sayfa (CurrentPage alias)
    /// </summary>
    public int Page
    {
        get => CurrentPage;
        set => CurrentPage = value;
    }

    /// <summary>
    /// 📊 Sayfa başına öğe sayısı
    /// </summary>
    public int PageSize { get; set; }

    /// <summary>
    /// 📈 Toplam öğe sayısı
    /// </summary>
    public int TotalCount { get; set; }

    /// <summary>
    /// 📄 Toplam sayfa sayısı
    /// </summary>
    public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);

    /// <summary>
    /// 🔍 Arama terimi
    /// </summary>
    public string? SearchTerm { get; set; }

    /// <summary>
    /// ⬅️ Önceki sayfa var mı?
    /// </summary>
    public bool HasPreviousPage => CurrentPage > 1;

    /// <summary>
    /// ➡️ Sonraki sayfa var mı?
    /// </summary>
    public bool HasNextPage => CurrentPage < TotalPages;

    /// <summary>
    /// 📊 Sayfa bilgileri
    /// </summary>
    public string PageInfo => $"{CurrentPage} / {TotalPages} (Toplam: {TotalCount})";

    /// <summary>
    /// 🎯 Boş sonuç mu?
    /// </summary>
    public bool IsEmpty => !Items.Any();

    /// <summary>
    /// 📊 Dolu sonuç mu?
    /// </summary>
    public bool HasItems => Items.Any();

    /// <summary>
    /// 🔢 Başlangıç indeksi
    /// </summary>
    public int StartIndex => (CurrentPage - 1) * PageSize + 1;

    /// <summary>
    /// 🔢 Bitiş indeksi
    /// </summary>
    public int EndIndex => Math.Min(StartIndex + PageSize - 1, TotalCount);

    /// <summary>
    /// 📊 Sayfa yüzdesi
    /// </summary>
    public double PagePercentage => TotalCount > 0 ? (double)CurrentPage / TotalPages * 100 : 0;

    /// <summary>
    /// 📊 Öğe yüzdesi
    /// </summary>
    public double ItemPercentage => TotalCount > 0 ? (double)Items.Count / TotalCount * 100 : 0;

    /// <summary>
    /// 🏗️ Constructor
    /// </summary>
    public PagedResult()
    {
    }

    /// <summary>
    /// 🏗️ Constructor with parameters
    /// </summary>
    public PagedResult(List<T> items, int currentPage, int pageSize, int totalCount, string? searchTerm = null)
    {
        Items = items;
        CurrentPage = currentPage;
        PageSize = pageSize;
        TotalCount = totalCount;
        SearchTerm = searchTerm;
    }

    /// <summary>
    /// 📊 Repository tuple'dan PagedResult oluştur
    /// </summary>
    public static PagedResult<T> FromTuple((List<T> Items, int TotalCount) tuple, int currentPage, int pageSize, string? searchTerm = null)
    {
        return new PagedResult<T>(tuple.Items, currentPage, pageSize, tuple.TotalCount, searchTerm);
    }

    /// <summary>
    /// 📊 Boş PagedResult oluştur
    /// </summary>
    public static PagedResult<T> Empty(int currentPage = 1, int pageSize = 20, string? searchTerm = null)
    {
        return new PagedResult<T>(new List<T>(), currentPage, pageSize, 0, searchTerm);
    }
}
