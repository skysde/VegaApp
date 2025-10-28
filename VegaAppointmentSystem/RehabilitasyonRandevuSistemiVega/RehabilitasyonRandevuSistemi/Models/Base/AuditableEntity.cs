using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using RehabilitasyonRandevuSistemi.Models.Interfaces;

namespace RehabilitasyonRandevuSistemi.Models.Base;

/// <summary>
/// 📝 Audit trail ve soft delete desteği olan base entity sınıfı
/// Tüm entity'ler bu sınıftan türetilmelidir
/// </summary>
public abstract class AuditableEntity : IAuditable, ISoftDeletable, IEntity
{
    /// <summary>
    /// 🆔 Birincil anahtar
    /// </summary>
    [Key]
    public int Id { get; set; }

    /// <summary>
    /// 📅 Oluşturma tarihi
    /// </summary>
    [Display(Name = "Oluşturma Tarihi")]
    public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

    /// <summary>
    /// 📅 Güncelleme tarihi
    /// </summary>
    [Display(Name = "Güncelleme Tarihi")]
    public DateTime? GuncellenmeTarihi { get; set; }

    /// <summary>
    /// 👤 Oluşturan kullanıcı ID
    /// </summary>
    [Display(Name = "Oluşturan Kullanıcı")]
    public int? OlusturanKullaniciId { get; set; }

    /// <summary>
    /// 👤 Güncelleyen kullanıcı ID
    /// </summary>
    [Display(Name = "Güncelleyen Kullanıcı")]
    public int? GuncelleyenKullaniciId { get; set; }

    /// <summary>
    /// ✅ Aktif mi? (Soft delete için)
    /// </summary>
    [Display(Name = "Aktif mi?")]
    public bool AktifMi { get; set; } = true;

    // Navigation Properties
    [ForeignKey(nameof(OlusturanKullaniciId))]
    public virtual Kullanici? OlusturanKullanici { get; set; }

    [ForeignKey(nameof(GuncelleyenKullaniciId))]
    public virtual Kullanici? GuncelleyenKullanici { get; set; }
}
