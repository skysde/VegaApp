using System.ComponentModel.DataAnnotations;
using RehabilitasyonRandevuSistemi.Models.Enums;

namespace RehabilitasyonRandevuSistemi.Models.ViewModels;

/// <summary>
/// 🧠 Bebeklik Çağı Duyu Profili ViewModel
/// </summary>
public class BebeklikCagiDuyuProfiliViewModel : BaseViewModel
{
    // 👤 Danışan ve Terapist bilgileri
    [Required(ErrorMessage = "Danışan seçilmelidir.")]
    [Display(Name = "Danışan")]
    public int DanisanId { get; set; }

    [Required(ErrorMessage = "Terapist seçilmelidir.")]
    [Display(Name = "Terapist")]
    public int TerapistId { get; set; }

    [Required(ErrorMessage = "Test tarihi girilmelidir.")]
    [Display(Name = "Test Tarihi")]
    [DataType(DataType.Date)]
    public DateTime TestTarihi { get; set; } = DateTime.Today;

    // 🎯 Ana Kategoriler
    [Required(ErrorMessage = "Duyusal arayış skoru girilmelidir.")]
    [Range(0, 35, ErrorMessage = "Duyusal arayış skoru 0-35 arasında olmalıdır.")]
    [Display(Name = "Duyusal Arayış")]
    public int DuyusalArayis { get; set; }

    [Required(ErrorMessage = "Kaçınma skoru girilmelidir.")]
    [Range(0, 55, ErrorMessage = "Kaçınma skoru 0-55 arasında olmalıdır.")]
    [Display(Name = "Kaçınma")]
    public int Kacinma { get; set; }

    [Required(ErrorMessage = "Hassasiyet skoru girilmelidir.")]
    [Range(0, 65, ErrorMessage = "Hassasiyet skoru 0-65 arasında olmalıdır.")]
    [Display(Name = "Hassasiyet")]
    public int Hassasiyet { get; set; }

    [Required(ErrorMessage = "Kayıt skoru girilmelidir.")]
    [Range(0, 55, ErrorMessage = "Kayıt skoru 0-55 arasında olmalıdır.")]
    [Display(Name = "Kayıt")]
    public int Kayit { get; set; }

    // 🔍 Alt Parametreler
    [Required(ErrorMessage = "Genel süreç skoru girilmelidir.")]
    [Range(0, 50, ErrorMessage = "Genel süreç skoru 0-50 arasında olmalıdır.")]
    [Display(Name = "Genel Süreç")]
    public int GenelSurec { get; set; }

    [Required(ErrorMessage = "İşitsel süreç skoru girilmelidir.")]
    [Range(0, 35, ErrorMessage = "İşitsel süreç skoru 0-35 arasında olmalıdır.")]
    [Display(Name = "İşitsel Süreç")]
    public int IsitselSurec { get; set; }

    [Required(ErrorMessage = "Görsel süreç skoru girilmelidir.")]
    [Range(0, 30, ErrorMessage = "Görsel süreç skoru 0-30 arasında olmalıdır.")]
    [Display(Name = "Görsel Süreç")]
    public int GorselSurec { get; set; }

    [Required(ErrorMessage = "Dokunma gelişimi skoru girilmelidir.")]
    [Range(0, 30, ErrorMessage = "Dokunma gelişimi skoru 0-30 arasında olmalıdır.")]
    [Display(Name = "Dokunma Gelişimi")]
    public int DokunmaGelisimi { get; set; }

    [Required(ErrorMessage = "Hareket süreci skoru girilmelidir.")]
    [Range(0, 25, ErrorMessage = "Hareket süreci skoru 0-25 arasında olmalıdır.")]
    [Display(Name = "Hareket Süreci")]
    public int HareketSureci { get; set; }

    [Required(ErrorMessage = "Oral duyusal süreç skoru girilmelidir.")]
    [Range(0, 35, ErrorMessage = "Oral duyusal süreç skoru 0-35 arasında olmalıdır.")]
    [Display(Name = "Oral Duyusal Süreç")]
    public int OralDuyusalSurec { get; set; }

    [Required(ErrorMessage = "Duyusal süreçle ilişkili davranışsal cevaplar skoru girilmelidir.")]
    [Range(0, 30, ErrorMessage = "Duyusal süreçle ilişkili davranışsal cevaplar skoru 0-30 arasında olmalıdır.")]
    [Display(Name = "Duyusal Süreçle İlişkili Davranışsal Cevaplar")]
    public int DuyusalSurecleIliskiliDavranissalCevaplar { get; set; }

    // 📝 Notlar ve değerlendirmeler
    [Display(Name = "Terapist Notları")]
    [MaxLength(2000, ErrorMessage = "Terapist notları en fazla 2000 karakter olabilir.")]
    public string? TerapistNotlari { get; set; }

    [Display(Name = "Öneriler")]
    [MaxLength(2000, ErrorMessage = "Öneriler en fazla 2000 karakter olabilir.")]
    public string? Oneriler { get; set; }

    [Display(Name = "Genel Değerlendirme")]
    [MaxLength(1000, ErrorMessage = "Genel değerlendirme en fazla 1000 karakter olabilir.")]
    public string? GenelDegerlendirme { get; set; }

    // 🏷️ Durum
    [Display(Name = "Durum")]
    public DuyuProfiliDurumu Durum { get; set; } = DuyuProfiliDurumu.Baslatildi;

    // 📊 Dropdown listeler için
    public List<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem>? Danisanlar { get; set; }
    public List<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem>? Terapistler { get; set; }
}
