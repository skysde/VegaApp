using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RehabilitasyonRandevuSistemi.Models;

/// <summary>
/// 📈 Danışan gelişim raporu için model sınıfı
/// </summary>
public class DanisanGelisimRaporu
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int DanisanId { get; set; }

    [Required]
    [DataType(DataType.Date)]
    [Display(Name = "Rapor Tarihi")]
    public DateTime RaporTarihi { get; set; }

    [Required]
    [StringLength(200)]
    [Display(Name = "Rapor Dönemi")]
    public string RaporDonemi { get; set; } = string.Empty; // "Ocak 2024", "1. Çeyrek 2024", vs.

    [Required]
    [StringLength(1000)]
    [Display(Name = "Genel Gelişim Durumu")]
    public string GenelGelisimDurumu { get; set; } = string.Empty;

    [StringLength(1000)]
    [Display(Name = "Hedefler")]
    public string? Hedefler { get; set; }

    [StringLength(1000)]
    [Display(Name = "Ulaşılan Hedefler")]
    public string? UlasilanHedefler { get; set; }

    [StringLength(1000)]
    [Display(Name = "Devam Eden Hedefler")]
    public string? DevamEdenHedefler { get; set; }

    [StringLength(1000)]
    [Display(Name = "Yeni Hedefler")]
    public string? YeniHedefler { get; set; }

    [StringLength(1000)]
    [Display(Name = "Öneriler")]
    public string? Oneriler { get; set; }

    [StringLength(1000)]
    [Display(Name = "Veli Önerileri")]
    public string? VeliOnerileri { get; set; }

    // Devamsızlık Özeti
    [Display(Name = "Toplam Seans Sayısı")]
    public int ToplamSeansSayisi { get; set; } = 0;

    [Display(Name = "Katıldığı Seans Sayısı")]
    public int KatildigiSeansSayisi { get; set; } = 0;

    [Display(Name = "Devamsızlık Sayısı")]
    public int DevamsizlikSayisi { get; set; } = 0;

    [Display(Name = "Mazeretli Devamsızlık")]
    public int MazeretliDevamsizlik { get; set; } = 0;

    [Display(Name = "Mazeretsiz Devamsızlık")]
    public int MazeretsizDevamsizlik { get; set; } = 0;

    [Display(Name = "Devam Oranı (%)")]
    [Range(0, 100)]
    public decimal DevamOrani { get; set; } = 0;

    // Gelişim Puanları kaldırıldı - Test sonuçlarından otomatik gelecek

    [StringLength(1000)]
    [Display(Name = "Gelişim Notları")]
    public string? GelisimNotlari { get; set; }

    [StringLength(500)]
    [Display(Name = "Ek Dosyalar")]
    public string? EkDosyalar { get; set; } = string.Empty; // JSON formatında dosya yolları

    // Audit Fields
    public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;
    public DateTime? GuncellemeTarihi { get; set; }
    public int? OlusturanKullaniciId { get; set; }
    public int? GuncelleyenKullaniciId { get; set; }
    public bool AktifMi { get; set; } = true;

    // Navigation Properties
    [ForeignKey("DanisanId")]
    public virtual Danisan Danisan { get; set; } = null!;

    [ForeignKey("OlusturanKullaniciId")]
    public virtual Kullanici? OlusturanKullanici { get; set; }

    [ForeignKey("GuncelleyenKullaniciId")]
    public virtual Kullanici? GuncelleyenKullanici { get; set; }

    // NotMapped Properties
    [NotMapped]
    public string DanisanAdi => Danisan?.AdSoyad ?? "";

    [NotMapped]
    public string RaporTarihiFormatted => RaporTarihi.ToString("dd.MM.yyyy");

    // OrtalamaGelisimPuani kaldırıldı - Test sonuçlarından hesaplanacak

    [NotMapped]
    public string DevamOraniFormatted => $"{DevamOrani:F1}%";

    [NotMapped]
    public List<string> EkDosyaListesi => !string.IsNullOrEmpty(EkDosyalar) 
        ? System.Text.Json.JsonSerializer.Deserialize<List<string>>(EkDosyalar) ?? new List<string>()
        : new List<string>();

    [NotMapped]
    public bool EkDosyaVar => EkDosyaListesi.Any();
}
