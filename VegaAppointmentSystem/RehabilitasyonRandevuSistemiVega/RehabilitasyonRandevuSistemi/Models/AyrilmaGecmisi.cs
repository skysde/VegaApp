using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using RehabilitasyonRandevuSistemi.Models.Base;
using RehabilitasyonRandevuSistemi.Models.Enums;

namespace RehabilitasyonRandevuSistemi.Models
{
    /// <summary>
    /// Ayrılma geçmişi kayıtları - Basitleştirilmiş versiyon
    /// </summary>
    [Table("AyrilmaGecmisi")]
    public class AyrilmaGecmisi : AuditableEntity
    {

        /// <summary>
        /// Ayrılan entity'nin ID'si
        /// </summary>
        [Required]
        [Display(Name = "Entity ID")]
        public int EntityId { get; set; }

        /// <summary>
        /// Entity tipi (Danisan, Terapist, Personel)
        /// </summary>
        [Required]
        [StringLength(50)]
        [Display(Name = "Entity Tipi")]
        public string EntityType { get; set; } = string.Empty;

        /// <summary>
        /// Ayrılma tarihi
        /// </summary>
        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Ayrılma Tarihi")]
        public DateTime AyrilmaTarihi { get; set; }

        /// <summary>
        /// Ayrılma nedeni kategorisi
        /// </summary>
        [Display(Name = "Ayrılma Nedeni")]
        public AyrilmaNedeni? AyrilmaNedeniKategorisi { get; set; }

        /// <summary>
        /// Ayrılma nedeni detayı
        /// </summary>
        [MaxLength(1000)]
        [Display(Name = "Ayrılma Nedeni Detayı")]
        public string? AyrilmaDetayi { get; set; }

        /// <summary>
        /// Ayrılma işlemini yapan kullanıcı ID
        /// </summary>
        [Display(Name = "Ayrılma İşlemini Yapan")]
        public int? AyrilmaIsleminiYapanKullaniciId { get; set; }

        [ForeignKey(nameof(AyrilmaIsleminiYapanKullaniciId))]
        public virtual Kullanici? AyrilmaIsleminiYapanKullanici { get; set; }

        /// <summary>
        /// Ayrılma işlem tarihi
        /// </summary>
        [DataType(DataType.DateTime)]
        [Display(Name = "Ayrılma İşlem Tarihi")]
        public DateTime? AyrilmaIslemTarihi { get; set; }

        // Navigation Properties
        [NotMapped]
        public string EntityAdi => $"{EntityType} (ID: {EntityId})";

        [NotMapped]
        public string AyrilmaNedeniAdi => AyrilmaNedeniKategorisi?.ToString() ?? "Belirtilmemiş";
    }
}