using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using RehabilitasyonRandevuSistemi.Models.Enums;
using RehabilitasyonRandevuSistemi.Models.Base;
using RehabilitasyonRandevuSistemi.Attributes;

namespace RehabilitasyonRandevuSistemi.Models
{
    public class Personel : AuditableEntity
    {

        // Temel Bilgiler
        [Required(ErrorMessage = "Ad alanı zorunludur.")]
        [StringLength(50, ErrorMessage = "Ad en fazla 50 karakter olabilir.")]
        public string Ad { get; set; } = string.Empty;

        [Required(ErrorMessage = "Soyad alanı zorunludur.")]
        [StringLength(50, ErrorMessage = "Soyad en fazla 50 karakter olabilir.")]
        public string Soyad { get; set; } = string.Empty;

        [NotMapped]
        public string AdSoyad => $"{Ad} {Soyad}";

        [StringLength(11, ErrorMessage = "TC Kimlik No 11 karakter olmalıdır.")]
        [TurkishTcKimlik(ErrorMessage = "Geçerli bir TC Kimlik No giriniz.")]
        public string? TcKimlikNo { get; set; }

        [DataType(DataType.Date)]
        public DateTime? DogumTarihi { get; set; }

        [StringLength(100, ErrorMessage = "Doğum yeri en fazla 100 karakter olabilir.")]
        public string? DogumYeri { get; set; }

        [Display(Name = "Cinsiyet")]
        public Cinsiyet Cinsiyet { get; set; } = Cinsiyet.Belirtilmemis;

        [StringLength(20, ErrorMessage = "Telefon en fazla 20 karakter olabilir.")]
        [TurkishPhone(ErrorMessage = "Geçerli bir telefon numarası giriniz.")]
        public string? Telefon { get; set; }

        [StringLength(100, ErrorMessage = "E-posta en fazla 100 karakter olabilir.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
        public string? Eposta { get; set; }

        [StringLength(500, ErrorMessage = "Adres en fazla 500 karakter olabilir.")]
        public string? Adres { get; set; }

        [StringLength(50, ErrorMessage = "Şehir en fazla 50 karakter olabilir.")]
        public string? Sehir { get; set; }

        [StringLength(50, ErrorMessage = "İlçe en fazla 50 karakter olabilir.")]
        public string? Ilce { get; set; }

        [StringLength(10, ErrorMessage = "Posta kodu en fazla 10 karakter olabilir.")]
        public string? PostaKodu { get; set; }

        [StringLength(200, ErrorMessage = "Fotoğraf yolu en fazla 200 karakter olabilir.")]
        public string? Fotograf { get; set; }

        // İş Bilgileri
        [Required(ErrorMessage = "Personel kategorisi zorunludur.")]
        [StringLength(50, ErrorMessage = "Personel kategorisi en fazla 50 karakter olabilir.")]
        [Display(Name = "Personel Kategorisi")]
        public string PersonelKategorisi { get; set; } = string.Empty;

        [StringLength(100, ErrorMessage = "Pozisyon en fazla 100 karakter olabilir.")]
        public string? Pozisyon { get; set; }

        [StringLength(100, ErrorMessage = "Departman en fazla 100 karakter olabilir.")]
        public string? Departman { get; set; }

        [DataType(DataType.Date)]
        public DateTime? IseBaslamaTarihi { get; set; }

        [DataType(DataType.Date)]
        public DateTime? AyrilmaTarihi { get; set; }

        [Display(Name = "Ayrılma Nedeni Kategorisi")]
        public AyrilmaNedeni? AyrilmaNedeniKategorisi { get; set; }

        [StringLength(500, ErrorMessage = "Ayrılma nedeni detayı en fazla 500 karakter olabilir.")]
        [Display(Name = "Ayrılma Nedeni Detayı")]
        public string? AyrilmaDetayi { get; set; }

        // 🔍 Audit Alanları
        [Display(Name = "Ayrılma İşlemini Yapan Kullanıcı")]
        public int? AyrilmaIsleminiYapanKullaniciId { get; set; }

        [ForeignKey(nameof(AyrilmaIsleminiYapanKullaniciId))]
        public virtual Kullanici? AyrilmaIsleminiYapanKullanici { get; set; }

        [DataType(DataType.DateTime)]
        [Display(Name = "Ayrılma İşlem Tarihi")]
        public DateTime? AyrilmaIslemTarihi { get; set; }

        public new bool AktifMi { get; set; } = true;
        public bool KurumdanAyrildiMi { get; set; } = false;

        // Maaş Bilgileri
        [Column(TypeName = "decimal(18,2)")]
        public decimal? Maas { get; set; }


        [DataType(DataType.Date)]
        public DateTime? SonMaasTarihi { get; set; }

        // Çalışma Bilgileri
        [Display(Name = "Çalışma Şekli")]
        public CalismaSekli? CalismaSekli { get; set; }

        public int? HaftalikCalismaSaati { get; set; }

        [StringLength(20, ErrorMessage = "Çalışma saatleri en fazla 20 karakter olabilir.")]
        public string? CalismaSaatleri { get; set; }

        [StringLength(100, ErrorMessage = "Çalışma günleri en fazla 100 karakter olabilir.")]
        public string? CalismaGunleri { get; set; }

        // Devamsızlık Takibi
        public int ToplamDevamsizlik { get; set; } = 0;
        public int ToplamGecikme { get; set; } = 0;

        [DataType(DataType.Date)]
        public DateTime? SonDevamsizlikTarihi { get; set; }

        [StringLength(500, ErrorMessage = "Son devamsızlık nedeni en fazla 500 karakter olabilir.")]
        public string? SonDevamsizlikNedeni { get; set; }

        // İzin Takibi
        public int ToplamIzinHakki { get; set; } = 0;
        public int KullanilanIzin { get; set; } = 0;
        public int KalanIzin { get; set; } = 0;

        [DataType(DataType.Date)]
        public DateTime? SonIzinTarihi { get; set; }

        [StringLength(500, ErrorMessage = "Son izin nedeni en fazla 500 karakter olabilir.")]
        public string? SonIzinNedeni { get; set; }

        // Sistem Bilgileri
        [StringLength(1000, ErrorMessage = "Not en fazla 1000 karakter olabilir.")]
        public string? Not { get; set; }

        // Navigation Properties
        public virtual ICollection<PersonelDevamsizlik> Devamsizliklar { get; set; } = new List<PersonelDevamsizlik>();
        public virtual ICollection<PersonelIzin> Izinler { get; set; } = new List<PersonelIzin>();
        public virtual ICollection<PersonelMaas> Maaslar { get; set; } = new List<PersonelMaas>();
    }
}
