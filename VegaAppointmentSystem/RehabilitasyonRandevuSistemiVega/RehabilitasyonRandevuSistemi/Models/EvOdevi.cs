using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using RehabilitasyonRandevuSistemi.Models.Enums;

namespace RehabilitasyonRandevuSistemi.Models;

/// <summary>
/// 📚 Terapistlerin danışanlarına verdiği ev ödevlerini temsil eden model
/// </summary>
public class EvOdevi
{
    [Key]
    public int Id { get; set; }

    // 🔗 Seans bağlantısı (isteğe bağlı - direkt seans olmadan da ödev verilebilir)
    [Display(Name = "Seans Notu")]
    public int? SeansNotuId { get; set; }

    [ForeignKey(nameof(SeansNotuId))]
    public virtual SeansNotu? SeansNotu { get; set; }

    // 👨‍⚕️ Terapist ilişkisi (zorunlu)
    [Required(ErrorMessage = "Terapist seçilmelidir.")]
    [Display(Name = "Terapist")]
    public int TerapistId { get; set; }

    [ForeignKey(nameof(TerapistId))]
    public virtual Terapist? Terapist { get; set; }

    // 👤 Danışan ilişkisi (zorunlu)
    [Required(ErrorMessage = "Danışan seçilmelidir.")]
    [Display(Name = "Danışan")]
    public int DanisanId { get; set; }

    [ForeignKey(nameof(DanisanId))]
    public virtual Danisan? Danisan { get; set; }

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
    public DateTime VerilisTarihi { get; set; } = DateTime.Now;

    [Display(Name = "Teslim Tarihi")]
    public DateTime? TeslimTarihi { get; set; }

    [Display(Name = "Durum")]
    public OdevDurumu Durum { get; set; } = OdevDurumu.Verildi;

    // 📎 Dosya bilgileri
    [MaxLength(500, ErrorMessage = "Dosya yolu en fazla 500 karakter olabilir.")]
    [Display(Name = "Dosya Yolu")]
    public string? DosyaYolu { get; set; }

    [MaxLength(100, ErrorMessage = "Dosya adı en fazla 100 karakter olabilir.")]
    [Display(Name = "Dosya Adı")]
    public string? DosyaAdi { get; set; }

    [MaxLength(50, ErrorMessage = "Dosya türü en fazla 50 karakter olabilir.")]
    [Display(Name = "Dosya Türü")]
    public string? DosyaTuru { get; set; }

    [Display(Name = "Dosya Boyutu (Byte)")]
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
    public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

    [Display(Name = "Güncelleme Tarihi")]
    public DateTime? GuncellenmeTarihi { get; set; }

    [Display(Name = "Oluşturan Kullanıcı")]
    public int OlusturanKullaniciId { get; set; }

    [ForeignKey(nameof(OlusturanKullaniciId))]
    public virtual Kullanici? OlusturanKullanici { get; set; }

    [Display(Name = "Güncelleyen Kullanıcı")]
    public int? GuncelleyenKullaniciId { get; set; }

    [ForeignKey(nameof(GuncelleyenKullaniciId))]
    public virtual Kullanici? GuncelleyenKullanici { get; set; }

    [Display(Name = "Aktif mi?")]
    public bool AktifMi { get; set; } = true;

    // 📎 Dosyalar koleksiyonu (birden çok dosya desteği)
    public virtual ICollection<EvOdeviDosya> Dosyalar { get; set; } = new List<EvOdeviDosya>();

    // NotMapped property'ler
    [NotMapped]
    public string TerapistAdi => Terapist?.AdSoyad ?? "";

    [NotMapped]
    public string DanisanAdi => Danisan?.AdSoyad ?? "";

    [NotMapped]
    public string DurumAdi => Durum switch
    {
        OdevDurumu.Verildi => "Verildi",
        OdevDurumu.TeslimEdildi => "Teslim Edildi",
        OdevDurumu.Degerlendirildi => "Değerlendirildi",
        OdevDurumu.Tamamlandi => "Tamamlandı",
        _ => "Bilinmeyen"
    };

    [NotMapped]
    public string DurumRenk => Durum switch
    {
        OdevDurumu.Verildi => "warning",
        OdevDurumu.TeslimEdildi => "info",
        OdevDurumu.Degerlendirildi => "primary",
        OdevDurumu.Tamamlandi => "success",
        _ => "secondary"
    };

    [NotMapped]
    public string DurumIcon => Durum switch
    {
        OdevDurumu.Verildi => "fa-clock",
        OdevDurumu.TeslimEdildi => "fa-upload",
        OdevDurumu.Degerlendirildi => "fa-check-circle",
        OdevDurumu.Tamamlandi => "fa-star",
        _ => "fa-question"
    };

    [NotMapped]
    public bool DosyaVarMi => !string.IsNullOrEmpty(DosyaYolu) && !string.IsNullOrEmpty(DosyaAdi);

    [NotMapped]
    public bool DosyalarVarMi => Dosyalar?.Any(d => d.AktifMi) == true;

    [NotMapped]
    public int AktifDosyaSayisi => Dosyalar?.Count(d => d.AktifMi) ?? 0;

    [NotMapped]
    public string DosyaBoyutuFormatli => DosyaBoyutu.HasValue ? FormatFileSize(DosyaBoyutu.Value) : "";

    [NotMapped]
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
