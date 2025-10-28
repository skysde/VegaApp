using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RehabilitasyonRandevuSistemi.Models;

/// <summary>
/// 💵 Danışanlara ait ödeme ve borç kayıtlarını temsil eder.
/// Ödeme hem doğrudan hem de randevuya bağlı olabilir.
/// </summary>
public class Odeme
{
    [Key]
    public int Id { get; set; }

    // 👤 Danışan bilgisi (zorunlu)
    [Required(ErrorMessage = "Danışan seçilmelidir.")]
    [Display(Name = "Danışan")]
    public int DanisanId { get; set; }

    [ForeignKey(nameof(DanisanId))]
    public Danisan Danisan { get; set; } = null!;

    // 💰 Ödeme/Borç Tutarı
    [Required(ErrorMessage = "Tutar girilmelidir.")]
    [Range(0.01, 99999.99, ErrorMessage = "Tutar 0.01 ile 99.999,99 TL arasında olmalıdır.")]
    [Column(TypeName = "decimal(10,2)")]
    [Display(Name = "Tutar (₺)")]
    public decimal Tutar { get; set; }

    // 📅 İşlem tarihi (fiili ödeme tarihi)
    [Required(ErrorMessage = "İşlem tarihi girilmelidir.")]
    [DataType(DataType.Date)]
    [Display(Name = "İşlem Tarihi")]
    public DateTime Tarih { get; set; } = DateTime.Today;

    // 📥 Kayıt tarihi (sistem içi)
    [Display(Name = "Kayıt Tarihi")]
    [DataType(DataType.DateTime)]
    public DateTime KayitTarihi { get; set; } = DateTime.Now;

    // 🧾 Açıklama (opsiyonel not)
    [StringLength(500)]
    [Display(Name = "Açıklama")]
    public string? Aciklama { get; set; }

    // 🏷️ Ödeme tipi kaldırıldı - sadece nakit ödeme

    // 🔗 İlişkili randevu (opsiyonel)
    [Display(Name = "İlişkili Randevu")]
    public int? RandevuId { get; set; }

    [ForeignKey(nameof(RandevuId))]
    public Randevu? Randevu { get; set; }

    // ✅ Kayıt aktif mi?
    [Display(Name = "Aktif mi?")]
    public bool AktifMi { get; set; } = true;

    // 💸 Tahsilat durumu (borç girildi ama ödeme alınmadıysa false olur)
    [Display(Name = "Ödeme Alındı mı?")]
    public bool OdemeAlindi { get; set; } = false;

    // 📝 Audit alanları
    [Display(Name = "Oluşturma Tarihi")]
    public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

    [Display(Name = "Güncelleme Tarihi")]
    public DateTime? GuncellenmeTarihi { get; set; }

    [Display(Name = "Oluşturan Kullanıcı")]
    public int? OlusturanKullaniciId { get; set; }

    [Display(Name = "Güncelleyen Kullanıcı")]
    public int? GuncelleyenKullaniciId { get; set; }

    // NotMapped property'ler (UI için) - Ödeme tipi kaldırıldı
}
