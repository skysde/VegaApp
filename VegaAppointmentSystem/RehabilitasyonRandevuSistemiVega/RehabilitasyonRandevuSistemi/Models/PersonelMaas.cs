using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using RehabilitasyonRandevuSistemi.Models.Enums;
using RehabilitasyonRandevuSistemi.Models.Base;

namespace RehabilitasyonRandevuSistemi.Models
{
    public class PersonelMaas : AuditableEntity
    {

        [Required]
        public int PersonelId { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal MaasTutari { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime MaasTarihi { get; set; }

        [Required]
        [StringLength(10, ErrorMessage = "Maaş dönemi en fazla 10 karakter olabilir.")]
        public string MaasDonemi { get; set; } = string.Empty; // 2024-01, 2024-02

        [Display(Name = "Ödeme Şekli")]
        public OdemeSekli? OdemeSekli { get; set; }

        public bool OdendiMi { get; set; } = false;

        [DataType(DataType.Date)]
        public DateTime? OdemeTarihi { get; set; }

        [StringLength(1000, ErrorMessage = "Açıklama en fazla 1000 karakter olabilir.")]
        public string? Aciklama { get; set; }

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
