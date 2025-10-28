using System.ComponentModel.DataAnnotations;

namespace RehabilitasyonRandevuSistemi.Models.ViewModels;

/// <summary>
/// 🔧 Tüm ViewModel'ler için ortak base class
/// </summary>
public abstract class BaseViewModel
{
    /// <summary>
    /// 🆔 Birincil anahtar
    /// </summary>
    public int? Id { get; set; }

    /// <summary>
    /// ✅ Aktif mi?
    /// </summary>
    public bool AktifMi { get; set; } = true;

    /// <summary>
    /// 📅 Oluşturma tarihi
    /// </summary>
    public DateTime? OlusturmaTarihi { get; set; }

    /// <summary>
    /// 👤 Oluşturan kullanıcı ID
    /// </summary>
    public int? OlusturanKullaniciId { get; set; }

    /// <summary>
    /// 📅 Güncelleme tarihi
    /// </summary>
    public DateTime? GuncellenmeTarihi { get; set; }

    /// <summary>
    /// 👤 Güncelleyen kullanıcı ID
    /// </summary>
    public int? GuncelleyenKullaniciId { get; set; }

    /// <summary>
    /// 🎯 Validation durumu
    /// </summary>
    public bool IsValid => !ValidationErrors.Any();

    /// <summary>
    /// ❌ Validation hataları
    /// </summary>
    public List<ValidationResult> ValidationErrors { get; set; } = new();

    /// <summary>
    /// 🔍 Validation kontrolü
    /// </summary>
    public virtual bool Validate()
    {
        var context = new ValidationContext(this);
        var results = new List<ValidationResult>();
        
        var isValid = Validator.TryValidateObject(this, context, results, true);
        ValidationErrors = results;
        
        return isValid;
    }
}

/// <summary>
/// 📊 Sayfalama için base ViewModel
/// </summary>
public abstract class BasePagedViewModel : BaseViewModel
{
    /// <summary>
    /// 📄 Mevcut sayfa
    /// </summary>
    public int CurrentPage { get; set; } = 1;

    /// <summary>
    /// 📊 Sayfa başına öğe sayısı
    /// </summary>
    public int PageSize { get; set; } = 20;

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
    /// 📅 Başlangıç tarihi
    /// </summary>
    public DateTime? StartDate { get; set; }

    /// <summary>
    /// 📅 Bitiş tarihi
    /// </summary>
    public DateTime? EndDate { get; set; }

    /// <summary>
    /// 🔄 Sıralama alanı
    /// </summary>
    public string? SortBy { get; set; }

    /// <summary>
    /// 🔄 Sıralama yönü
    /// </summary>
    public string? SortDirection { get; set; } = "asc";
}

/// <summary>
/// 📋 Liste görünümü için base ViewModel
/// </summary>
public abstract class BaseListViewModel<T> : BasePagedViewModel where T : class
{
    /// <summary>
    /// 📋 Öğe listesi
    /// </summary>
    public List<T> Items { get; set; } = new();

    /// <summary>
    /// 📊 Özet bilgiler
    /// </summary>
    public Dictionary<string, object> Summary { get; set; } = new();

    /// <summary>
    /// 🔍 Filtreler
    /// </summary>
    public Dictionary<string, object> Filters { get; set; } = new();
}

/// <summary>
/// 📝 Form işlemleri için base ViewModel
/// </summary>
public abstract class BaseFormViewModel : BaseViewModel
{
    /// <summary>
    /// 💾 Kaydetme durumu
    /// </summary>
    public bool IsSaved { get; set; }

    /// <summary>
    /// ❌ Hata mesajı
    /// </summary>
    public string? ErrorMessage { get; set; }

    /// <summary>
    /// ✅ Başarı mesajı
    /// </summary>
    public string? SuccessMessage { get; set; }

    /// <summary>
    /// 🔄 Yönlendirme URL'i
    /// </summary>
    public string? RedirectUrl { get; set; }

    /// <summary>
    /// 📋 Form durumu
    /// </summary>
    public string FormMode { get; set; } = "Create"; // Create, Edit, View
} 