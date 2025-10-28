using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using RehabilitasyonRandevuSistemi.Models.Enums;
using RehabilitasyonRandevuSistemi.Models.Base;

namespace RehabilitasyonRandevuSistemi.Models
{
    public class PersonelIzin : AuditableEntity
    {

        [Required]
        public int PersonelId { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime BaslangicTarihi { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime BitisTarihi { get; set; }

        [Required]
        [Display(Name = "İzin Türü")]
        public IzinTuru IzinTuru { get; set; }

        [StringLength(500, ErrorMessage = "Neden en fazla 500 karakter olabilir.")]
        public string? Nedeni { get; set; }

        [Required]
        [Display(Name = "İzin Durumu")]
        public IzinDurumu Durum { get; set; } = IzinDurumu.Aktif; // Direkt aktif, onay mekanizması kaldırıldı

        [StringLength(1000, ErrorMessage = "Açıklama en fazla 1000 karakter olabilir.")]
        public string? Aciklama { get; set; }

        [NotMapped]
        public int GunSayisi => (BitisTarihi - BaslangicTarihi).Days + 1;

        [NotMapped]
        public string DurumAdi => Durum.ToDisplayString();

        [NotMapped]
        public string DurumBadgeClass => Durum.GetBadgeClass();

        [NotMapped]
        public string DurumIcon => Durum.GetIcon();

        [NotMapped]
        public string DurumColorCode => Durum.GetColorCode();

        // Audit Fields (moved to AuditableEntity)

        // Navigation Properties
        [ForeignKey("PersonelId")]
        public virtual Personel Personel { get; set; } = null!;

        [ForeignKey("OlusturanKullaniciId")]
        public new virtual Kullanici? OlusturanKullanici { get; set; }

        [ForeignKey("GuncelleyenKullaniciId")]
        public new virtual Kullanici? GuncelleyenKullanici { get; set; }
    }
}
