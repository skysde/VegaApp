using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using RehabilitasyonRandevuSistemi.Models.Enums;
using RehabilitasyonRandevuSistemi.Models.Base;

namespace RehabilitasyonRandevuSistemi.Models
{
    public class PersonelDevamsizlik : AuditableEntity
    {

        [Required]
        public int PersonelId { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime Tarih { get; set; }

        [Required]
        [Display(Name = "Devamsızlık Türü")]
        public DevamsizlikTuru DevamsizlikTuru { get; set; }

        [StringLength(500)]
        public string? Aciklama { get; set; }

        public bool MazeretliMi { get; set; } = false;

        [StringLength(500)]
        public string? Not { get; set; }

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
