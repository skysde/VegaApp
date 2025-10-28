using RehabilitasyonRandevuSistemi.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace RehabilitasyonRandevuSistemi.Models.ViewModels;

/// <summary>
/// 📋 Toplu devamsızlık işlemleri için ViewModel
/// </summary>
public class DevamsizlikTopluIslemViewModel
{
    /// <summary>
    /// Devamsızlık tipi
    /// </summary>
    [Required(ErrorMessage = "Devamsızlık tipi seçilmelidir.")]
    public DevamsizlikTipi Tip { get; set; }

    /// <summary>
    /// Seçili kişi ID'leri
    /// </summary>
    [Required(ErrorMessage = "En az bir kişi seçilmelidir.")]
    [MinLength(1, ErrorMessage = "En az bir kişi seçilmelidir.")]
    public List<int> EntityIds { get; set; } = new();

    /// <summary>
    /// Başlangıç tarihi
    /// </summary>
    [Required(ErrorMessage = "Başlangıç tarihi girilmelidir.")]
    public DateTime BaslangicTarihi { get; set; } = DateTime.Today;

    /// <summary>
    /// Bitiş tarihi
    /// </summary>
    [Required(ErrorMessage = "Bitiş tarihi girilmelidir.")]
    public DateTime BitisTarihi { get; set; } = DateTime.Today;

    /// <summary>
    /// Devamsızlık türü
    /// </summary>
    [Required(ErrorMessage = "Devamsızlık türü seçilmelidir.")]
    public DevamsizlikTuru DevamsizlikTuru { get; set; } = DevamsizlikTuru.Hastalik;

    /// <summary>
    /// Açıklama
    /// </summary>
    [MaxLength(500, ErrorMessage = "Açıklama en fazla 500 karakter olabilir.")]
    public string? Aciklama { get; set; }

    /// <summary>
    /// Mazeretli mi
    /// </summary>
    public bool MazeretliMi { get; set; } = true;

    /// <summary>
    /// Not
    /// </summary>
    [MaxLength(500, ErrorMessage = "Not en fazla 500 karakter olabilir.")]
    public string? Not { get; set; }

    /// <summary>
    /// Hafta sonları dahil mi
    /// </summary>
    public bool HaftaSonlariDahil { get; set; } = false;

    /// <summary>
    /// Sadece iş günleri mi
    /// </summary>
    public bool SadeceIsGunleri { get; set; } = true;

    /// <summary>
    /// Özel günler (tatil günleri) dahil mi
    /// </summary>
    public bool OzelGunlerDahil { get; set; } = false;
}

/// <summary>
/// 📊 Toplu işlem sonucu
/// </summary>
public class DevamsizlikTopluIslemSonucViewModel
{
    /// <summary>
    /// Başarılı işlem sayısı
    /// </summary>
    public int BasariliIslemSayisi { get; set; }

    /// <summary>
    /// Başarısız işlem sayısı
    /// </summary>
    public int BasarisizIslemSayisi { get; set; }

    /// <summary>
    /// Toplam işlem sayısı
    /// </summary>
    public int ToplamIslemSayisi { get; set; }

    /// <summary>
    /// Başarısız işlemlerin detayları
    /// </summary>
    public List<DevamsizlikTopluIslemHataViewModel> Hatalar { get; set; } = new();

    /// <summary>
    /// Başarılı işlemlerin detayları
    /// </summary>
    public List<DevamsizlikTopluIslemBasariliViewModel> BasariliIslemler { get; set; } = new();

    /// <summary>
    /// Başarı oranı
    /// </summary>
    public double BasariOrani => ToplamIslemSayisi > 0 ? (double)BasariliIslemSayisi / ToplamIslemSayisi * 100 : 0;
}

/// <summary>
/// ❌ Toplu işlem hata detayı
/// </summary>
public class DevamsizlikTopluIslemHataViewModel
{
    /// <summary>
    /// Kişi ID'si
    /// </summary>
    public int EntityId { get; set; }

    /// <summary>
    /// Kişi adı
    /// </summary>
    public string EntityAdi { get; set; } = string.Empty;

    /// <summary>
    /// Tarih
    /// </summary>
    public DateTime Tarih { get; set; }

    /// <summary>
    /// Hata mesajı
    /// </summary>
    public string HataMesaji { get; set; } = string.Empty;

    /// <summary>
    /// Hata kodu
    /// </summary>
    public string HataKodu { get; set; } = string.Empty;
}

/// <summary>
/// ✅ Toplu işlem başarılı detayı
/// </summary>
public class DevamsizlikTopluIslemBasariliViewModel
{
    /// <summary>
    /// Kişi ID'si
    /// </summary>
    public int EntityId { get; set; }

    /// <summary>
    /// Kişi adı
    /// </summary>
    public string EntityAdi { get; set; } = string.Empty;

    /// <summary>
    /// Tarih
    /// </summary>
    public DateTime Tarih { get; set; }

    /// <summary>
    /// Oluşturulan devamsızlık ID'si
    /// </summary>
    public int DevamsizlikId { get; set; }
}

/// <summary>
/// 📤 Excel import için ViewModel
/// </summary>
public class DevamsizlikExcelImportViewModel
{
    /// <summary>
    /// Devamsızlık tipi
    /// </summary>
    [Required(ErrorMessage = "Devamsızlık tipi seçilmelidir.")]
    public DevamsizlikTipi Tip { get; set; }

    /// <summary>
    /// Excel dosyası
    /// </summary>
    [Required(ErrorMessage = "Excel dosyası seçilmelidir.")]
    public IFormFile ExcelDosyasi { get; set; } = null!;

    /// <summary>
    /// Varsayılan devamsızlık türü
    /// </summary>
    public DevamsizlikTuru VarsayilanDevamsizlikTuru { get; set; } = DevamsizlikTuru.Hastalik;

    /// <summary>
    /// Varsayılan açıklama
    /// </summary>
    [MaxLength(500, ErrorMessage = "Varsayılan açıklama en fazla 500 karakter olabilir.")]
    public string? VarsayilanAciklama { get; set; }

    /// <summary>
    /// Varsayılan mazeretli mi
    /// </summary>
    public bool VarsayilanMazeretliMi { get; set; } = true;

    /// <summary>
    /// Varsayılan not
    /// </summary>
    [MaxLength(500, ErrorMessage = "Varsayılan not en fazla 500 karakter olabilir.")]
    public string? VarsayilanNot { get; set; }
}
