using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using RehabilitasyonRandevuSistemi.Models.Enums;

namespace RehabilitasyonRandevuSistemi.Models;

/// <summary>
/// 👥 Grup seansı katılımcılarını temsil eden model
/// Her grup seansındaki danışanlar için ayrı kayıt tutar
/// </summary>
public class GrupSeansiKatilimci
{
    [Key]
    public int Id { get; set; }

    // 🔗 Grup seansı randevusu
    [Required(ErrorMessage = "Grup seansı seçilmelidir.")]
    [Display(Name = "Grup Seansı")]
    public int RandevuId { get; set; }

    [ForeignKey(nameof(RandevuId))]
    public virtual Randevu Randevu { get; set; } = null!;

    // 👤 Katılımcı danışan
    [Required(ErrorMessage = "Danışan seçilmelidir.")]
    [Display(Name = "Danışan")]
    public int DanisanId { get; set; }

    [ForeignKey(nameof(DanisanId))]
    public virtual Danisan Danisan { get; set; } = null!;

    // 💰 Bu danışan için özel ücret (grup seansı ücretinin payı)
    [Required(ErrorMessage = "Ücret belirtilmelidir.")]
    [Range(0.01, 99999.99, ErrorMessage = "Ücret 0.01 ile 99.999,99 TL arasında olmalıdır.")]
    [Column(TypeName = "decimal(10,2)")]
    [Display(Name = "Ücret (₺)")]
    public decimal Ucret { get; set; }


    // 📝 Katılım notu (opsiyonel)
    [StringLength(500, ErrorMessage = "Not en fazla 500 karakter olabilir.")]
    [Display(Name = "Katılım Notu")]
    public string? Not { get; set; }

    // ✅ Katılım durumu - Enum ile güncellendi
    [Display(Name = "Katılım Durumu")]
    public RandevuDurumu KatilimDurumu { get; set; } = RandevuDurumu.Planlandi;

    // 📅 Katılım tarihi
    [Display(Name = "Katılım Tarihi")]
    [DataType(DataType.DateTime)]
    public DateTime KatilimTarihi { get; set; } = DateTime.Now;

    // 🔒 Sistem Alanları
    [Required]
    [Display(Name = "Aktif mi?")]
    public bool AktifMi { get; set; } = true;

    [Required]
    [Display(Name = "Oluşturma Tarihi")]
    public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

    [Display(Name = "Güncelleme Tarihi")]
    public DateTime? GuncellenmeTarihi { get; set; }

    [Required]
    [Display(Name = "Oluşturan Kullanıcı")]
    public int OlusturanKullaniciId { get; set; }

    [ForeignKey(nameof(OlusturanKullaniciId))]
    public virtual Kullanici OlusturanKullanici { get; set; } = null!;

    [Display(Name = "Güncelleyen Kullanıcı")]
    public int? GuncelleyenKullaniciId { get; set; }

    [ForeignKey(nameof(GuncelleyenKullaniciId))]
    public virtual Kullanici? GuncelleyenKullanici { get; set; }

    // 🎯 Computed Properties

    [NotMapped]
    public string KatilimDurumuText => KatilimDurumu switch
    {
        RandevuDurumu.Planlandi => "Planlandı",
        RandevuDurumu.Geldi => "Katıldı",
        RandevuDurumu.Gelmedi => "Katılmadı",
        RandevuDurumu.Iptal => "İptal",
        _ => "Bilinmiyor"
    };

    [NotMapped]
    public string KatilimDurumuRenk => KatilimDurumu switch
    {
        RandevuDurumu.Planlandi => "primary",
        RandevuDurumu.Geldi => "success",
        RandevuDurumu.Gelmedi => "warning",
        RandevuDurumu.Iptal => "danger",
        _ => "secondary"
    };
}
