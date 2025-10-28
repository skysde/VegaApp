using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.Rendering;
using RehabilitasyonRandevuSistemi.Models;

namespace RehabilitasyonRandevuSistemi.Models.ViewModels
{
    public class PersonelViewModel
    {
        public int Id { get; set; }

        // Temel Bilgiler
        [Required(ErrorMessage = "Ad alanı zorunludur.")]
        [StringLength(50, ErrorMessage = "Ad en fazla 50 karakter olabilir.")]
        public string Ad { get; set; } = string.Empty;

        [Required(ErrorMessage = "Soyad alanı zorunludur.")]
        [StringLength(50, ErrorMessage = "Soyad en fazla 50 karakter olabilir.")]
        public string Soyad { get; set; } = string.Empty;

        [StringLength(11, ErrorMessage = "TC Kimlik No 11 karakter olmalıdır.")]
        public string? TcKimlikNo { get; set; }

        [DataType(DataType.Date)]
        public DateTime? DogumTarihi { get; set; }

        [StringLength(100, ErrorMessage = "Doğum yeri en fazla 100 karakter olabilir.")]
        public string? DogumYeri { get; set; }

        [StringLength(10, ErrorMessage = "Cinsiyet en fazla 10 karakter olabilir.")]
        public string? Cinsiyet { get; set; }

        [StringLength(20, ErrorMessage = "Telefon en fazla 20 karakter olabilir.")]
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
        public string PersonelKategorisi { get; set; } = string.Empty;

        [StringLength(100, ErrorMessage = "Pozisyon en fazla 100 karakter olabilir.")]
        public string? Pozisyon { get; set; }

        [StringLength(100, ErrorMessage = "Departman en fazla 100 karakter olabilir.")]
        public string? Departman { get; set; }

        [DataType(DataType.Date)]
        public DateTime? IseBaslamaTarihi { get; set; }

        [DataType(DataType.Date)]
        public DateTime? AyrilmaTarihi { get; set; }

        [StringLength(500, ErrorMessage = "Ayrılma nedeni en fazla 500 karakter olabilir.")]
        public string? AyrilmaNedeni { get; set; }

        public bool AktifMi { get; set; } = true;
        public bool KurumdanAyrildiMi { get; set; } = false;

        // Maaş Bilgileri
        [Column(TypeName = "decimal(18,2)")]
        public decimal? Maas { get; set; }


        [DataType(DataType.Date)]
        public DateTime? SonMaasTarihi { get; set; }

        // Çalışma Bilgileri
        [StringLength(50, ErrorMessage = "Çalışma şekli en fazla 50 karakter olabilir.")]
        public string? CalismaSekli { get; set; }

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

        public DateTime OlusturmaTarihi { get; set; }
        public DateTime? GuncellenmeTarihi { get; set; } = DateTime.Now;
        public DateTime? GuncellemeTarihi { get; set; }

        // Dropdown Lists

        public List<SelectListItem> Cinsiyetler { get; set; } = new List<SelectListItem>
        {
            new SelectListItem { Value = "Erkek", Text = "Erkek" },
            new SelectListItem { Value = "Kadın", Text = "Kadın" }
        };


        public List<SelectListItem> CalismaSekilleri { get; set; } = new List<SelectListItem>
        {
            new SelectListItem { Value = "Tam Zamanlı", Text = "Tam Zamanlı" },
            new SelectListItem { Value = "Yarı Zamanlı", Text = "Yarı Zamanlı" },
            new SelectListItem { Value = "Geçici", Text = "Geçici" }
        };
    }
}
