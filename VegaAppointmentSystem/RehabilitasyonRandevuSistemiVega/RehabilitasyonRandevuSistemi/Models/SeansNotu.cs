using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RehabilitasyonRandevuSistemi.Models;

/// <summary>
/// 📝 Terapistlerin seans notları ve raporları için model
/// </summary>
public class SeansNotu
{
    [Key]
    public int Id { get; set; }

    // 🔗 Randevu ilişkisi
    [Required]
    [Display(Name = "Randevu")]
    public int RandevuId { get; set; }

    [ForeignKey(nameof(RandevuId))]
    public Randevu Randevu { get; set; } = null!;

    // 👨‍⚕️ Terapist ilişkisi
    [Required]
    [Display(Name = "Terapist")]
    public int TerapistId { get; set; }

    [ForeignKey(nameof(TerapistId))]
    public Terapist Terapist { get; set; } = null!;

    // 📝 Seans notu
    [Required]
    [MaxLength(2000)]
    [Display(Name = "Seans Notu")]
    public string Not { get; set; } = string.Empty;

    // 🎯 Hedefler
    [MaxLength(1000)]
    [Display(Name = "Hedefler")]
    public string? Hedefler { get; set; }

    // 📈 İlerleme
    [MaxLength(1000)]
    [Display(Name = "İlerleme")]
    public string? Ilerleme { get; set; }

    // 📋 Sonraki Plan
    [MaxLength(1000)]
    [Display(Name = "Sonraki Plan")]
    public string? SonrakiPlan { get; set; }

    // 🏷️ Etiketler (JSON formatında)
    [MaxLength(500)]
    [Display(Name = "Etiketler")]
    public string? Etiketler { get; set; }

    // 📊 Seans Değerlendirmesi
    [Range(1, 5)]
    [Display(Name = "Seans Değerlendirmesi")]
    public int? SeansDegerlendirmesi { get; set; }

    // ✅ Danışan Katılımı
    [Display(Name = "Danışan Katılımı")]
    public bool DanisanKatilimi { get; set; } = true;

    // 📅 Seans Tarihi
    [Required]
    [Display(Name = "Seans Tarihi")]
    public DateTime SeansTarihi { get; set; }

    // 📅 Kayıt Tarihi
    [Display(Name = "Kayıt Tarihi")]
    public DateTime KayitTarihi { get; set; } = DateTime.Now;

    // 👤 Oluşturan Kullanıcı
    [Display(Name = "Oluşturan Kullanıcı")]
    public int OlusturanKullaniciId { get; set; }

    // 📅 Güncelleme Tarihi
    [Display(Name = "Güncelleme Tarihi")]
    public DateTime? GuncellenmeTarihi { get; set; }

    // 👤 Güncelleyen Kullanıcı
    [Display(Name = "Güncelleyen Kullanıcı")]
    public int? GuncelleyenKullaniciId { get; set; }

    // ✅ Aktif mi?
    [Display(Name = "Aktif mi?")]
    public bool AktifMi { get; set; } = true;

    // NotMapped property'ler
    [NotMapped]
    public string DanisanAdi => Randevu?.Danisan?.AdSoyad ?? "Grup Seansı";

    [NotMapped]
    public string TerapistAdi => Terapist?.AdSoyad ?? "";

    [NotMapped]
    public string UzmanlikAlani => Randevu?.UzmanlikAlaniKategorisi?.Ad ?? "";

    [NotMapped]
    public List<string> EtiketListesi => !string.IsNullOrEmpty(Etiketler) 
        ? Etiketler.Split(',').Select(e => e.Trim()).ToList() 
        : new List<string>();
} 