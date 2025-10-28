using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using RehabilitasyonRandevuSistemi.Models.Enums;
using Microsoft.AspNetCore.Http;

namespace RehabilitasyonRandevuSistemi.Models.ViewModels;

/// <summary>
/// 📚 Ev ödevi için ViewModel sınıfı
/// </summary>
public class EvOdeviViewModel
{
    public int Id { get; set; }

    // 🔗 Seans bağlantısı
    [Display(Name = "Seans Notu")]
    public int? SeansNotuId { get; set; }

    // 👨‍⚕️ Terapist ilişkisi
    [Required(ErrorMessage = "Terapist seçilmelidir.")]
    [Display(Name = "Terapist")]
    public int TerapistId { get; set; }

    [Display(Name = "Terapist Adı")]
    public string TerapistAdi { get; set; } = string.Empty;

    // 👤 Danışan ilişkisi
    [Required(ErrorMessage = "Danışan seçilmelidir.")]
    [Display(Name = "Danışan")]
    public int DanisanId { get; set; }

    [Display(Name = "Danışan Adı")]
    public string DanisanAdi { get; set; } = string.Empty;

    // 📝 Ödev bilgileri
    [Required(ErrorMessage = "Ödev başlığı girilmelidir.")]
    [MaxLength(200, ErrorMessage = "Ödev başlığı en fazla 200 karakter olabilir.")]
    [Display(Name = "Ödev Başlığı")]
    public string Baslik { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ödev açıklaması girilmelidir.")]
    [MaxLength(2000, ErrorMessage = "Ödev açıklaması en fazla 2000 karakter olabilir.")]
    [Display(Name = "Ödev Açıklaması")]
    public string Aciklama { get; set; } = string.Empty;

    [Display(Name = "Veriliş Tarihi")]
    [DataType(DataType.Date)]
    public DateTime VerilisTarihi { get; set; } = DateTime.Now;

    [Display(Name = "Teslim Tarihi")]
    [DataType(DataType.Date)]
    public DateTime? TeslimTarihi { get; set; }

    [Display(Name = "Durum")]
    public OdevDurumu Durum { get; set; } = OdevDurumu.Verildi;

    // 📎 Dosya bilgileri
    [Display(Name = "Ödev Dosyaları")]
    public List<IFormFile>? OdevDosyalari { get; set; }

    [Display(Name = "Mevcut Dosya")]
    public string? MevcutDosyaYolu { get; set; }

    [Display(Name = "Dosya Adı")]
    public string? DosyaAdi { get; set; }

    [Display(Name = "Dosya Türü")]
    public string? DosyaTuru { get; set; }

    [Display(Name = "Dosya Boyutu")]
    public long? DosyaBoyutu { get; set; }

    // 📊 Değerlendirme
    [MaxLength(1000, ErrorMessage = "Terapist notu en fazla 1000 karakter olabilir.")]
    [Display(Name = "Terapist Notu")]
    public string? TerapistNotu { get; set; }

    [Range(1, 5, ErrorMessage = "Değerlendirme 1-5 arasında olmalıdır.")]
    [Display(Name = "Değerlendirme (1-5)")]
    public int? Degerlendirme { get; set; }

    // 📅 Sistem alanları
    [Display(Name = "Oluşturma Tarihi")]
    public DateTime OlusturmaTarihi { get; set; }

    [Display(Name = "Güncelleme Tarihi")]
    public DateTime? GuncellenmeTarihi { get; set; }

    [Display(Name = "Oluşturan Kullanıcı")]
    public string OlusturanKullaniciAdi { get; set; } = string.Empty;

    [Display(Name = "Güncelleyen Kullanıcı")]
    public string? GuncelleyenKullaniciAdi { get; set; }

    [Display(Name = "Aktif mi?")]
    public bool AktifMi { get; set; } = true;

    // NotMapped property'ler
    public string DurumAdi => Durum switch
    {
        OdevDurumu.Verildi => "Verildi",
        OdevDurumu.TeslimEdildi => "Teslim Edildi",
        OdevDurumu.Degerlendirildi => "Değerlendirildi",
        OdevDurumu.Tamamlandi => "Tamamlandı",
        _ => "Bilinmeyen"
    };

    public string DurumRenk => Durum switch
    {
        OdevDurumu.Verildi => "warning",
        OdevDurumu.TeslimEdildi => "info",
        OdevDurumu.Degerlendirildi => "primary",
        OdevDurumu.Tamamlandi => "success",
        _ => "secondary"
    };

    public string DurumIcon => Durum switch
    {
        OdevDurumu.Verildi => "fa-clock",
        OdevDurumu.TeslimEdildi => "fa-upload",
        OdevDurumu.Degerlendirildi => "fa-check-circle",
        OdevDurumu.Tamamlandi => "fa-star",
        _ => "fa-question"
    };

    public bool DosyaVarMi => !string.IsNullOrEmpty(MevcutDosyaYolu) && !string.IsNullOrEmpty(DosyaAdi);

    // 📎 Çoklu dosya bilgileri
    [Display(Name = "Yüklenen Dosyalar")]
    public List<EvOdeviDosyaViewModel>? YüklenenDosyalar { get; set; } = new List<EvOdeviDosyaViewModel>();

    [NotMapped]
    public bool DosyalarVarMi => YüklenenDosyalar?.Any(d => d.AktifMi) == true;

    [NotMapped]
    public int AktifDosyaSayisi => YüklenenDosyalar?.Count(d => d.AktifMi) ?? 0;

    public string DosyaBoyutuFormatli => DosyaBoyutu.HasValue ? FormatFileSize(DosyaBoyutu.Value) : "";

    public string DosyaIcon => DosyaTuru?.ToLower() switch
    {
        "pdf" => "fa-file-pdf",
        "jpg" or "jpeg" or "png" or "gif" => "fa-file-image",
        "doc" or "docx" => "fa-file-word",
        "xls" or "xlsx" => "fa-file-excel",
        _ => "fa-file"
    };

    private static string FormatFileSize(long bytes)
    {
        string[] sizes = { "B", "KB", "MB", "GB" };
        double len = bytes;
        int order = 0;
        while (len >= 1024 && order < sizes.Length - 1)
        {
            order++;
            len = len / 1024;
        }
        return $"{len:0.##} {sizes[order]}";
    }
}
