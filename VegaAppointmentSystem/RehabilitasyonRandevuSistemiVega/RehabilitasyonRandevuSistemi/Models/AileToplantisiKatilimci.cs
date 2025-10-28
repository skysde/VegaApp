using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RehabilitasyonRandevuSistemi.Models;

/// <summary>
/// 👥 Aile toplantısı katılımcıları için model sınıfı
/// </summary>
public class AileToplantisiKatilimci
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int AileToplantisiId { get; set; }

    [Required]
    public int DanisanId { get; set; }

    [Required]
    [StringLength(50)]
    public string KatilimciTuru { get; set; } = string.Empty; // "Anne", "Baba", "Veli", "Danışan", vb.

    public bool KatildiMi { get; set; }

    public DateTime OlusturmaTarihi { get; set; }

    public int OlusturanKullaniciId { get; set; }

    public bool AktifMi { get; set; } = true;
    
    // Eksik property'ler
    public DateTime? GuncellenmeTarihi { get; set; }
    public int? GuncelleyenKullaniciId { get; set; }
    public DateTime? KatilimTarihi { get; set; }
    public string? Not { get; set; }

    // Navigation properties
    [ForeignKey("AileToplantisiId")]
    public virtual AileToplantisi AileToplantisi { get; set; } = null!;

    [ForeignKey("DanisanId")]
    public virtual Danisan Danisan { get; set; } = null!;

    [ForeignKey("OlusturanKullaniciId")]
    public virtual Kullanici OlusturanKullanici { get; set; } = null!;
    
    [ForeignKey("GuncelleyenKullaniciId")]
    public virtual Kullanici? GuncelleyenKullanici { get; set; }
}
