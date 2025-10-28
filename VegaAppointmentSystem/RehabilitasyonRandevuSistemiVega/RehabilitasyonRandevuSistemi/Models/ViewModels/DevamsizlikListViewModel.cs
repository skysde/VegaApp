using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using RehabilitasyonRandevuSistemi.Models.Common;
using RehabilitasyonRandevuSistemi.Models.Enums;

namespace RehabilitasyonRandevuSistemi.Models.ViewModels;

/// <summary>
/// 📋 Devamsızlık listesi için ViewModel - Filtreleme ve pagination
/// </summary>
public class DevamsizlikListViewModel
{
    /// <summary>
    /// Sayfalanmış devamsızlık kayıtları
    /// </summary>
    public PagedResult<object> Devamsizliklar { get; set; } = new();

    /// <summary>
    /// Filtreleme parametreleri
    /// </summary>
    public DevamsizlikFilterViewModel Filter { get; set; } = new();

    /// <summary>
    /// İstatistikler
    /// </summary>
    public DevamsizlikIstatistikViewModel Istatistikler { get; set; } = new();


    /// <summary>
    /// Toplam kayıt sayısı
    /// </summary>
    public int ToplamKayit => Devamsizliklar.TotalCount;

    /// <summary>
    /// Mevcut sayfa bilgisi
    /// </summary>
    public string SayfaBilgisi => Devamsizliklar.PageInfo;
}

/// <summary>
/// 🔍 Devamsızlık filtreleme parametreleri
/// </summary>
public class DevamsizlikFilterViewModel
{
    /// <summary>
    /// Devamsızlık tipi
    /// </summary>
    public DevamsizlikTipi Tip { get; set; } = DevamsizlikTipi.Danisan;

    /// <summary>
    /// Başlangıç tarihi
    /// </summary>
    [DataType(DataType.Date)]
    [Display(Name = "Başlangıç Tarihi")]
    public DateTime? BaslangicTarihi { get; set; }

    /// <summary>
    /// Bitiş tarihi
    /// </summary>
    [DataType(DataType.Date)]
    [Display(Name = "Bitiş Tarihi")]
    public DateTime? BitisTarihi { get; set; }

    /// <summary>
    /// Devamsızlık türü
    /// </summary>
    [Display(Name = "Devamsızlık Türü")]
    public DevamsizlikTuru? DevamsizlikTuru { get; set; }

    /// <summary>
    /// Mazeretli mi?
    /// </summary>
    [Display(Name = "Mazeretli mi?")]
    public bool? MazeretliMi { get; set; }

    /// <summary>
    /// Arama terimi
    /// </summary>
    [StringLength(100, ErrorMessage = "Arama terimi en fazla 100 karakter olabilir.")]
    [Display(Name = "Ara")]
    public string? SearchTerm { get; set; }

    /// <summary>
    /// Sayfa numarası
    /// </summary>
    [Range(1, int.MaxValue, ErrorMessage = "Geçerli bir sayfa numarası giriniz.")]
    public int Page { get; set; } = 1;

    /// <summary>
    /// Sayfa boyutu
    /// </summary>
    [Range(5, 100, ErrorMessage = "Sayfa boyutu 5-100 arasında olmalıdır.")]
    public int PageSize { get; set; } = 25;

    /// <summary>
    /// Sıralama alanı
    /// </summary>
    public string SortBy { get; set; } = "Tarih";

    /// <summary>
    /// Sıralama yönü (asc/desc)
    /// </summary>
    public string SortDirection { get; set; } = "desc";

    /// <summary>
    /// Filtre aktif mi?
    /// </summary>
    [NotMapped]
    public bool HasActiveFilters => 
        BaslangicTarihi.HasValue || 
        BitisTarihi.HasValue || 
        DevamsizlikTuru.HasValue || 
        MazeretliMi.HasValue || 
        !string.IsNullOrWhiteSpace(SearchTerm);

    /// <summary>
    /// Filtreleri temizle
    /// </summary>
    public void ClearFilters()
    {
        BaslangicTarihi = null;
        BitisTarihi = null;
        DevamsizlikTuru = null;
        MazeretliMi = null;
        SearchTerm = null;
        Page = 1;
    }
}

/// <summary>
/// 📊 Devamsızlık listesi öğesi
/// </summary>
public class DevamsizlikListeItemViewModel
{
    public int Id { get; set; }
    public DevamsizlikTipi Tip { get; set; } = DevamsizlikTipi.Danisan;
    public int EntityId { get; set; }
    public string EntityAdi { get; set; } = string.Empty;
    public DateTime Tarih { get; set; }
    public DevamsizlikTuru DevamsizlikTuru { get; set; }
    public string? Aciklama { get; set; }
    public bool MazeretliMi { get; set; }
    public string? Not { get; set; }
    public DateTime OlusturmaTarihi { get; set; }
    public DateTime? GuncellenmeTarihi { get; set; }

    /// <summary>
    /// Devamsızlık türü görüntüleme adı
    /// </summary>
    [NotMapped]
    public string DevamsizlikTuruAdi => DevamsizlikTuru.ToDisplayString();

    /// <summary>
    /// Devamsızlık türü badge class
    /// </summary>
    [NotMapped]
    public string DevamsizlikTuruBadgeClass => DevamsizlikTuru.GetBadgeClass();

    /// <summary>
    /// Devamsızlık türü icon
    /// </summary>
    [NotMapped]
    public string DevamsizlikTuruIcon => DevamsizlikTuru.GetIcon();

    /// <summary>
    /// Mazeretli durumu badge class
    /// </summary>
    [NotMapped]
    public string MazeretBadgeClass => MazeretliMi ? "badge bg-success" : "badge bg-danger";

    /// <summary>
    /// Mazeretli durumu text
    /// </summary>
    [NotMapped]
    public string MazeretText => MazeretliMi ? "Mazeretli" : "Mazeretsiz";

    /// <summary>
    /// Kısa açıklama (50 karakter)
    /// </summary>
    [NotMapped]
    public string KisaAciklama => 
        string.IsNullOrEmpty(Aciklama) ? "-" : 
        Aciklama.Length > 50 ? Aciklama.Substring(0, 50) + "..." : Aciklama;

    /// <summary>
    /// Kısa not (30 karakter)
    /// </summary>
    [NotMapped]
    public string KisaNot => 
        string.IsNullOrEmpty(Not) ? "-" : 
        Not.Length > 30 ? Not.Substring(0, 30) + "..." : Not;
}

/// <summary>
/// 📈 Devamsızlık istatistikleri
/// </summary>
public class DevamsizlikIstatistikViewModel
{
    public int ToplamDevamsizlik { get; set; }
    public int MazeretliDevamsizlik { get; set; }
    public int MazeretsizDevamsizlik { get; set; }
    public int DanisanDevamsizlik { get; set; }
    public int TerapistDevamsizlik { get; set; }
    public int PersonelDevamsizlik { get; set; }

    /// <summary>
    /// Mazeretli oranı (%)
    /// </summary>
    [NotMapped]
    public double MazeretliOrani => ToplamDevamsizlik > 0 ? (double)MazeretliDevamsizlik / ToplamDevamsizlik * 100 : 0;

    /// <summary>
    /// Mazeretsiz oranı (%)
    /// </summary>
    [NotMapped]
    public double MazeretsizOrani => ToplamDevamsizlik > 0 ? (double)MazeretsizDevamsizlik / ToplamDevamsizlik * 100 : 0;
}
