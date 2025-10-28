using System.ComponentModel.DataAnnotations;

namespace RehabilitasyonRandevuSistemi.Models;

/// <summary>
/// 👤 Sistemdeki kullanıcı rollerini ve yetki düzeylerini tanımlar.
/// Menü görünürlüğü, işlem izinleri ve sayfa erişimi bu roller aracılığıyla kontrol edilir.
/// </summary>
public class Rol
{
    [Key]
    public int Id { get; set; }

    // 🎓 Rol adı (örn: Admin, Terapist, Sekreter)
    [Required(ErrorMessage = "Rol adı zorunludur.")]
    [StringLength(50, ErrorMessage = "Rol adı en fazla 50 karakter olabilir.")]
    [Display(Name = "Rol Adı")]
    public string Ad { get; set; } = string.Empty;

    // 📝 Açıklama (örnek: Bu rol tüm yetkilere sahiptir.)
    [StringLength(250, ErrorMessage = "Açıklama en fazla 250 karakter olabilir.")]
    [Display(Name = "Açıklama")]
    public string? Aciklama { get; set; }

    // ✅ Rol aktif mi (pasif roller sistemden gizlenebilir)
    [Display(Name = "Aktif mi?")]
    public bool AktifMi { get; set; } = true;

    // 📅 Kayıt tarihi (otomatik atanır)
    [Display(Name = "Kayıt Tarihi")]
    public DateTime KayitTarihi { get; set; } = DateTime.Now;

    // 📝 Audit alanları
    [Display(Name = "Oluşturma Tarihi")]
    public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

    [Display(Name = "Güncelleme Tarihi")]
    public DateTime? GuncellenmeTarihi { get; set; }

    [Display(Name = "Oluşturan Kullanıcı")]
    public int? OlusturanKullaniciId { get; set; }

    [Display(Name = "Güncelleyen Kullanıcı")]
    public int? GuncelleyenKullaniciId { get; set; }

    // 🔗 Role ait kullanıcı listesi (birçok kullanıcıya atanabilir)
    public ICollection<Kullanici> Kullanicilar { get; set; } = new List<Kullanici>();
}
