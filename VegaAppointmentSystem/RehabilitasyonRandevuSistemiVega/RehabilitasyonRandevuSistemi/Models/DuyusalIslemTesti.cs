using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using RehabilitasyonRandevuSistemi.Models.Enums;

namespace RehabilitasyonRandevuSistemi.Models;

/// <summary>
/// 🧠 3-10 Yaş Duyusal İşlem Testi - Kapsamlı duyusal işleme değerlendirmesi
/// </summary>
[Table("DuyusalIslemTestleri")]
public class DuyusalIslemTesti
{
    [Key]
    public int Id { get; set; }

    // Temel Bilgiler
    [Required(ErrorMessage = "Danışan seçimi zorunludur.")]
    [Display(Name = "Danışan")]
    public int DanisanId { get; set; }

    [Required(ErrorMessage = "Terapist seçimi zorunludur.")]
    [Display(Name = "Terapist")]
    public int TerapistId { get; set; }

    [Required(ErrorMessage = "Test tarihi zorunludur.")]
    [Display(Name = "Test Tarihi")]
    [DataType(DataType.Date)]
    public DateTime TestTarihi { get; set; } = DateTime.Today;

    [Required(ErrorMessage = "Yaş (yıl) zorunludur.")]
    [Range(3, 10, ErrorMessage = "Yaş 3-10 arasında olmalıdır.")]
    [Display(Name = "Yaş (Yıl)")]
    public int YasYil { get; set; }

    [Display(Name = "Notlar")]
    [MaxLength(1000)]
    public string? Notlar { get; set; }

    [Display(Name = "Değerlendirmeler")]
    [MaxLength(2000)]
    public string? Degerlendirmeler { get; set; }

    // MODÜLASYON (9 Faktör)
    [Required(ErrorMessage = "Duyusal girdi arama skoru zorunludur.")]
    [Range(0, 85, ErrorMessage = "Duyusal girdi arama skoru 0-85 arasında olmalıdır.")]
    [Display(Name = "Duyusal Girdi Arama")]
    public int DuyusalGirdiArama { get; set; }

    [Required(ErrorMessage = "Duygusal tepki skoru zorunludur.")]
    [Range(0, 80, ErrorMessage = "Duygusal tepki skoru 0-80 arasında olmalıdır.")]
    [Display(Name = "Duygusal Tepki")]
    public int DuygusalTepki { get; set; }

    [Required(ErrorMessage = "Düşük endurans/tonus skoru zorunludur.")]
    [Range(0, 45, ErrorMessage = "Düşük endurans/tonus skoru 0-45 arasında olmalıdır.")]
    [Display(Name = "Düşük Endurans/Tonus")]
    public int DusukEnduransTonus { get; set; }

    [Required(ErrorMessage = "Oral duyusal hassasiyet skoru zorunludur.")]
    [Range(0, 45, ErrorMessage = "Oral duyusal hassasiyet skoru 0-45 arasında olmalıdır.")]
    [Display(Name = "Oral Duyusal Hassasiyet")]
    public int OralDuyusalHassasiyet { get; set; }

    [Required(ErrorMessage = "Dikkatsizlik/dikkat dağınıklığı skoru zorunludur.")]
    [Range(0, 35, ErrorMessage = "Dikkatsizlik/dikkat dağınıklığı skoru 0-35 arasında olmalıdır.")]
    [Display(Name = "Dikkatsizlik/Dikkat Dağınıklığı")]
    public int DikkatsizlikDagınıklık { get; set; }

    [Required(ErrorMessage = "Zayıf kayıt skoru zorunludur.")]
    [Range(0, 40, ErrorMessage = "Zayıf kayıt skoru 0-40 arasında olmalıdır.")]
    [Display(Name = "Zayıf Kayıt")]
    public int ZayifKayit { get; set; }

    [Required(ErrorMessage = "Duyu hassasiyeti skoru zorunludur.")]
    [Range(0, 20, ErrorMessage = "Duyu hassasiyeti skoru 0-20 arasında olmalıdır.")]
    [Display(Name = "Duyu Hassasiyeti")]
    public int DuyuHassasiyeti { get; set; }

    [Required(ErrorMessage = "Hareketsiz skoru zorunludur.")]
    [Range(0, 20, ErrorMessage = "Hareketsiz skoru 0-20 arasında olmalıdır.")]
    [Display(Name = "Hareketsiz")]
    public int Hareketsiz { get; set; }

    [Required(ErrorMessage = "Algısal ince motor skoru zorunludur.")]
    [Range(0, 15, ErrorMessage = "Algısal ince motor skoru 0-15 arasında olmalıdır.")]
    [Display(Name = "Algısal İnce Motor")]
    public int AlgisalInceMotor { get; set; }

    // DAVRANIŞSAL VE DUYGUSAL CEVAPLAR (4 Çeyrek)
    [Required(ErrorMessage = "Kayıt skoru zorunludur.")]
    [Range(0, 75, ErrorMessage = "Kayıt skoru 0-75 arasında olmalıdır.")]
    [Display(Name = "Kayıt")]
    public int Kayit { get; set; }

    [Required(ErrorMessage = "Arayış skoru zorunludur.")]
    [Range(0, 130, ErrorMessage = "Arayış skoru 0-130 arasında olmalıdır.")]
    [Display(Name = "Arayış")]
    public int Arayis { get; set; }

    [Required(ErrorMessage = "Hassasiyet skoru zorunludur.")]
    [Range(0, 100, ErrorMessage = "Hassasiyet skoru 0-100 arasında olmalıdır.")]
    [Display(Name = "Hassasiyet")]
    public int Hassasiyet { get; set; }

    [Required(ErrorMessage = "Kaçınma skoru zorunludur.")]
    [Range(0, 145, ErrorMessage = "Kaçınma skoru 0-145 arasında olmalıdır.")]
    [Display(Name = "Kaçınma")]
    public int Kacinma { get; set; }

    // DUYUSAL İŞLEM (14 Kategori A-N)
    [Required(ErrorMessage = "Duyma işlemi skoru zorunludur.")]
    [Range(0, 40, ErrorMessage = "Duyma işlemi skoru 0-40 arasında olmalıdır.")]
    [Display(Name = "A. Duyma İşlemi")]
    public int DuymaIslemi { get; set; }

    [Required(ErrorMessage = "Görme işlemi skoru zorunludur.")]
    [Range(0, 45, ErrorMessage = "Görme işlemi skoru 0-45 arasında olmalıdır.")]
    [Display(Name = "B. Görme İşlemi")]
    public int GormeIslemi { get; set; }

    [Required(ErrorMessage = "Vestibüler işlem skoru zorunludur.")]
    [Range(0, 55, ErrorMessage = "Vestibüler işlem skoru 0-55 arasında olmalıdır.")]
    [Display(Name = "C. Vestibüler İşlem")]
    public int VestibulerIslem { get; set; }

    [Required(ErrorMessage = "Dokunma işlem skoru zorunludur.")]
    [Range(0, 90, ErrorMessage = "Dokunma işlem skoru 0-90 arasında olmalıdır.")]
    [Display(Name = "D. Dokunma İşlem")]
    public int DokunmaIslem { get; set; }

    [Required(ErrorMessage = "Çoklu duyusal işlem skoru zorunludur.")]
    [Range(0, 35, ErrorMessage = "Çoklu duyusal işlem skoru 0-35 arasında olmalıdır.")]
    [Display(Name = "E. Çoklu Duyusal İşlem")]
    public int CokluDuyusalIslem { get; set; }

    [Required(ErrorMessage = "Oral duyusal işlem skoru zorunludur.")]
    [Range(0, 60, ErrorMessage = "Oral duyusal işlem skoru 0-60 arasında olmalıdır.")]
    [Display(Name = "F. Oral Duyusal İşlem")]
    public int OralDuyusalIslem { get; set; }

    [Required(ErrorMessage = "Endurans ve tonus skoru zorunludur.")]
    [Range(0, 45, ErrorMessage = "Endurans ve tonus skoru 0-45 arasında olmalıdır.")]
    [Display(Name = "G. Endurans ve Tonus")]
    public int EnduransTonus { get; set; }

    [Required(ErrorMessage = "Hareket ve vücut pozisyonu skoru zorunludur.")]
    [Range(0, 50, ErrorMessage = "Hareket ve vücut pozisyonu skoru 0-50 arasında olmalıdır.")]
    [Display(Name = "H. Hareket ve Vücut Pozisyonu")]
    public int HareketVucutPozisyonu { get; set; }

    [Required(ErrorMessage = "Aktivite seviyesi skoru zorunludur.")]
    [Range(0, 35, ErrorMessage = "Aktivite seviyesi skoru 0-35 arasında olmalıdır.")]
    [Display(Name = "I. Aktivite Seviyesi")]
    public int AktiviteSeviyesi { get; set; }

    [Required(ErrorMessage = "Duyusal girdi düzenleme skoru zorunludur.")]
    [Range(0, 20, ErrorMessage = "Duyusal girdi düzenleme skoru 0-20 arasında olmalıdır.")]
    [Display(Name = "J. Duyusal Girdi Düzenleme")]
    public int DuyusalGirdiDuzenleme { get; set; }

    [Required(ErrorMessage = "Görsel girdi düzenleme skoru zorunludur.")]
    [Range(0, 20, ErrorMessage = "Görsel girdi düzenleme skoru 0-20 arasında olmalıdır.")]
    [Display(Name = "K. Görsel Girdi Düzenleme")]
    public int GorselGirdiDuzenleme { get; set; }

    [Required(ErrorMessage = "Duygusal ve sosyal cevaplar skoru zorunludur.")]
    [Range(0, 85, ErrorMessage = "Duygusal ve sosyal cevaplar skoru 0-85 arasında olmalıdır.")]
    [Display(Name = "L. Duygusal ve Sosyal Cevaplar")]
    public int DuygusalSosyalCevaplar { get; set; }

    [Required(ErrorMessage = "Duyusal işlem davranışsal sonuçları skoru zorunludur.")]
    [Range(0, 30, ErrorMessage = "Duyusal işlem davranışsal sonuçları skoru 0-30 arasında olmalıdır.")]
    [Display(Name = "M. Duyusal İşlem Davranışsal Sonuçları")]
    public int DuyusalIslemDavranissalSonuclar { get; set; }

    [Required(ErrorMessage = "Tepki verme eşiği skoru zorunludur.")]
    [Range(0, 15, ErrorMessage = "Tepki verme eşiği skoru 0-15 arasında olmalıdır.")]
    [Display(Name = "N. Tepki Verme Eşiği")]
    public int TepkiVermeEsigi { get; set; }

    // Sistem Bilgileri
    [Display(Name = "Oluşturulma Tarihi")]
    public DateTime OlusturulmaTarihi { get; set; } = DateTime.Now;

    [Display(Name = "Güncellenme Tarihi")]
    public DateTime? GuncellenmeTarihi { get; set; }

    [Display(Name = "Durum")]
    public bool AktifMi { get; set; } = true;

    // 🔗 İlişkiler
    [ForeignKey("DanisanId")]
    public virtual Danisan Danisan { get; set; } = null!;

    [ForeignKey("TerapistId")]
    public virtual Terapist Terapist { get; set; } = null!;
}
