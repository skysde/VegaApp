namespace RehabilitasyonRandevuSistemi.Models.Interfaces;

/// <summary>
/// 📝 Audit trail için interface
/// </summary>
public interface IAuditable
{
    /// <summary>
    /// 📅 Oluşturma tarihi
    /// </summary>
    DateTime OlusturmaTarihi { get; set; }

    /// <summary>
    /// 📅 Güncelleme tarihi
    /// </summary>
    DateTime? GuncellenmeTarihi { get; set; }

    /// <summary>
    /// 👤 Oluşturan kullanıcı ID
    /// </summary>
    int? OlusturanKullaniciId { get; set; }

    /// <summary>
    /// 👤 Güncelleyen kullanıcı ID
    /// </summary>
    int? GuncelleyenKullaniciId { get; set; }
}

/// <summary>
/// 🗑️ Soft delete için interface
/// </summary>
public interface ISoftDeletable
{
    /// <summary>
    /// ✅ Aktif mi?
    /// </summary>
    bool AktifMi { get; set; }
}

/// <summary>
/// 🆔 Base entity interface
/// </summary>
public interface IEntity
{
    /// <summary>
    /// 🆔 Birincil anahtar
    /// </summary>
    int Id { get; set; }
} 