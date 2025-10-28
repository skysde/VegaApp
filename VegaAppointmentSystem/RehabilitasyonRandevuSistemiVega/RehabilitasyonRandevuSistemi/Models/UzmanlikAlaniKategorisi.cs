using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using RehabilitasyonRandevuSistemi.Models.Base;

namespace RehabilitasyonRandevuSistemi.Models;

/// <summary>
/// 🧠 Uzmanlık alanı kategorileri - Terapist uzmanlık alanları için normalizasyon
/// </summary>
public class UzmanlikAlaniKategorisi : AuditableEntity
{
    /// <summary>
    /// 🏷️ Kategori adı
    /// </summary>
    [Required(ErrorMessage = "Kategori adı zorunludur.")]
    [MaxLength(100, ErrorMessage = "Kategori adı en fazla 100 karakter olabilir.")]
    [Display(Name = "Kategori Adı")]
    public string Ad { get; set; } = string.Empty;

    /// <summary>
    /// 📝 Açıklama
    /// </summary>
    [MaxLength(500, ErrorMessage = "Açıklama en fazla 500 karakter olabilir.")]
    [Display(Name = "Açıklama")]
    public string? Aciklama { get; set; }


    /// <summary>
    /// 📊 Sıralama düzeni
    /// </summary>
    [Display(Name = "Sıralama")]
    public int Siralama { get; set; } = 0;

    /// <summary>
    /// 🔗 Navigation Properties
    /// </summary>
    public virtual ICollection<Terapist> Terapistler { get; set; } = new List<Terapist>();
    public virtual ICollection<Randevu> Randevular { get; set; } = new List<Randevu>();

    /// <summary>
    /// 🎯 Computed Properties
    /// </summary>

    [NotMapped]
    public string TerapistSayisi => Terapistler?.Count.ToString() ?? "0";

    [NotMapped]
    public string RandevuSayisi => Randevular?.Count.ToString() ?? "0";
}
