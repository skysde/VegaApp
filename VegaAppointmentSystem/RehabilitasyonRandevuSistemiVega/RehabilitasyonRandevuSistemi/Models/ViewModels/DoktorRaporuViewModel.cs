using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.Rendering;
using RehabilitasyonRandevuSistemi.Models.Enums;

namespace RehabilitasyonRandevuSistemi.Models.ViewModels;

/// <summary>
/// 🏥 Doktor raporu için ViewModel
/// </summary>
public class DoktorRaporuViewModel : BaseViewModel
{
    public new int Id { get; set; }

    // 👤 Danışan Bilgileri
    [Required(ErrorMessage = "Danışan seçilmelidir.")]
    [Display(Name = "Danışan")]
    public int DanisanId { get; set; }

    [Display(Name = "Danışan Adı")]
    public string DanisanAdi { get; set; } = string.Empty;

    // 👨‍⚕️ Terapist Bilgileri
    [Required(ErrorMessage = "Terapist seçilmelidir.")]
    [Display(Name = "Raporu Yazan Terapist")]
    public int TerapistId { get; set; }

    [Display(Name = "Terapist Adı")]
    public string TerapistAdi { get; set; } = string.Empty;

    // 📋 Rapor Bilgileri
    [Required(ErrorMessage = "Rapor numarası zorunludur.")]
    [MaxLength(50, ErrorMessage = "Rapor numarası en fazla 50 karakter olabilir.")]
    [Display(Name = "Rapor Numarası")]
    public string RaporNumarasi { get; set; } = string.Empty;

    [Required(ErrorMessage = "Rapor tarihi zorunludur.")]
    [DataType(DataType.Date)]
    [Display(Name = "Rapor Tarihi")]
    public DateTime RaporTarihi { get; set; } = DateTime.Today;

    [MaxLength(200, ErrorMessage = "Rapor türü en fazla 200 karakter olabilir.")]
    [Display(Name = "Rapor Türü")]
    public string? RaporTuru { get; set; } = "Otizm Tanı ve Rehabilitasyon Raporu";

    // 🏥 Tıbbi Bilgiler (Danışan bilgilerinden otomatik doldurulacak)
    [Required(ErrorMessage = "Ana tanı zorunludur.")]
    [MaxLength(500, ErrorMessage = "Ana tanı en fazla 500 karakter olabilir.")]
    [Display(Name = "Ana Tanı")]
    public string AnaTani { get; set; } = string.Empty;

    [MaxLength(1000, ErrorMessage = "Tanı detayları en fazla 1000 karakter olabilir.")]
    [Display(Name = "Tanı Detayları")]
    public string? TaniDetaylari { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Tanı Tarihi")]
    public DateTime? TaniTarihi { get; set; }

    [MaxLength(200, ErrorMessage = "Engel türü en fazla 200 karakter olabilir.")]
    [Display(Name = "Engel Türü")]
    public string? EngelTuru { get; set; }

    [Range(0, 100, ErrorMessage = "Engel oranı 0-100 arasında olmalıdır.")]
    [Display(Name = "Engel Oranı (%)")]
    public int? EngelOrani { get; set; }

    // 🏥 Rehabilitasyon Süreci
    [Required(ErrorMessage = "Rehabilitasyon başlangıç tarihi zorunludur.")]
    [DataType(DataType.Date)]
    [Display(Name = "Rehabilitasyon Başlangıç Tarihi")]
    public DateTime RehabilitasyonBaslangicTarihi { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Rehabilitasyon Bitiş Tarihi")]
    public DateTime? RehabilitasyonBitisTarihi { get; set; }

    [MaxLength(1000, ErrorMessage = "Uygulanan terapiler en fazla 1000 karakter olabilir.")]
    [Display(Name = "Uygulanan Terapiler")]
    public string? UygulananTerapiler { get; set; }

    [MaxLength(500, ErrorMessage = "Kullanılan ilaçlar en fazla 500 karakter olabilir.")]
    [Display(Name = "Kullanılan İlaçlar")]
    public string? KullanilanIlaclar { get; set; }

    [MaxLength(1000, ErrorMessage = "Seans sayısı ve sıklığı en fazla 1000 karakter olabilir.")]
    [Display(Name = "Seans Sayısı ve Sıklığı")]
    public string? SeansSayisiVeSikligi { get; set; }

    // 📊 Mevcut Durum
    [Required(ErrorMessage = "Mevcut durum değerlendirmesi zorunludur.")]
    [MaxLength(2000, ErrorMessage = "Mevcut durum en fazla 2000 karakter olabilir.")]
    [Display(Name = "Mevcut Durum Değerlendirmesi")]
    public string MevcutDurumDegerlendirmesi { get; set; } = string.Empty;

    [MaxLength(1000, ErrorMessage = "Gelişim alanları en fazla 1000 karakter olabilir.")]
    [Display(Name = "Gelişim Alanları")]
    public string? GelisimAlanlari { get; set; }

    [MaxLength(1000, ErrorMessage = "Zorluk alanları en fazla 1000 karakter olabilir.")]
    [Display(Name = "Zorluk Alanları")]
    public string? ZorlukAlanlari { get; set; }

    // 💊 İlaç ve Tedavi Bilgileri
    [MaxLength(1000, ErrorMessage = "Kullandığı ilaçlar en fazla 1000 karakter olabilir.")]
    [Display(Name = "Kullandığı İlaçlar")]
    public string? KullandigiIlaclar { get; set; }

    [MaxLength(500, ErrorMessage = "İlaç dozları en fazla 500 karakter olabilir.")]
    [Display(Name = "İlaç Dozları")]
    public string? IlacDozlari { get; set; }

    [MaxLength(1000, ErrorMessage = "Diğer tedaviler en fazla 1000 karakter olabilir.")]
    [Display(Name = "Diğer Tedaviler")]
    public string? DigerTedaviler { get; set; }

    // 🎯 Öneriler ve Sonuç
    [Required(ErrorMessage = "Öneriler zorunludur.")]
    [MaxLength(2000, ErrorMessage = "Öneriler en fazla 2000 karakter olabilir.")]
    [Display(Name = "Öneriler")]
    public string Oneriler { get; set; } = string.Empty;

    [MaxLength(1000, ErrorMessage = "Takip önerileri en fazla 1000 karakter olabilir.")]
    [Display(Name = "Takip Önerileri")]
    public string? TakipOnerileri { get; set; }

    [MaxLength(1000, ErrorMessage = "Aile önerileri en fazla 1000 karakter olabilir.")]
    [Display(Name = "Aile Önerileri")]
    public string? AileOnerileri { get; set; }

    // 📄 Rapor Durumu
    [Display(Name = "Rapor Durumu")]
    public RaporDurumu RaporDurumu { get; set; } = RaporDurumu.Taslak;

    [MaxLength(500, ErrorMessage = "Notlar en fazla 500 karakter olabilir.")]
    [Display(Name = "Notlar")]
    public string? Notlar { get; set; }

    // 📅 Sistem Bilgileri
    [Display(Name = "Oluşturma Tarihi")]
    public new DateTime OlusturmaTarihi { get; set; }

    [Display(Name = "Güncelleme Tarihi")]
    public new DateTime? GuncellenmeTarihi { get; set; }

    [Display(Name = "Oluşturan Kullanıcı")]
    public string OlusturanKullaniciAdi { get; set; } = string.Empty;

    [Display(Name = "Güncelleyen Kullanıcı")]
    public string? GuncelleyenKullaniciAdi { get; set; }

    [Display(Name = "Aktif mi?")]
    public new bool AktifMi { get; set; } = true;

    // NotMapped Properties
    [NotMapped]
    public string RaporDurumuAdi => RaporDurumu switch
    {
        RaporDurumu.Taslak => "Taslak",
        RaporDurumu.OnayBekliyor => "Onay Bekliyor",
        RaporDurumu.Onaylandi => "Onaylandı",
        RaporDurumu.Reddedildi => "Reddedildi",
        RaporDurumu.Yayinlandi => "Yayınlandı",
        _ => "Bilinmeyen"
    };

    [NotMapped]
    public string RaporDurumuRenk => RaporDurumu switch
    {
        RaporDurumu.Taslak => "warning",
        RaporDurumu.OnayBekliyor => "info",
        RaporDurumu.Onaylandi => "success",
        RaporDurumu.Reddedildi => "danger",
        RaporDurumu.Yayinlandi => "primary",
        _ => "secondary"
    };

    [NotMapped]
    public string RaporDurumuIcon => RaporDurumu switch
    {
        RaporDurumu.Taslak => "fa-edit",
        RaporDurumu.OnayBekliyor => "fa-clock",
        RaporDurumu.Onaylandi => "fa-check",
        RaporDurumu.Reddedildi => "fa-times",
        RaporDurumu.Yayinlandi => "fa-file-pdf",
        _ => "fa-question"
    };

    [NotMapped]
    public bool RaporYayinlanabilirMi => RaporDurumu == RaporDurumu.Onaylandi;

    [NotMapped]
    public bool RaporDuzenlenebilirMi => RaporDurumu == RaporDurumu.Taslak || RaporDurumu == RaporDurumu.Reddedildi;

    // Dropdown listeleri
    [NotMapped]
    public List<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem>? Danisanlar { get; set; }

    [NotMapped]
    public List<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem>? Terapistler { get; set; }

    [NotMapped]
    public List<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem>? RaporDurumlari { get; set; }

    // Eksik property'ler
    [Display(Name = "Doğum Tarihi")]
    public DateTime? DogumTarihi { get; set; }

    [Display(Name = "TC Kimlik No")]
    public string? TcKimlikNo { get; set; }

    [Display(Name = "Telefon")]
    public string? Telefon { get; set; }

    [Display(Name = "E-posta")]
    public string? Eposta { get; set; }

    [Display(Name = "Adres")]
    public string? Adres { get; set; }

    [Display(Name = "Rapor İçeriği")]
    public string? RaporIcerigi { get; set; }

    [Display(Name = "Toplam Seans Sayısı")]
    public int ToplamSeansSayisi { get; set; }

    [Display(Name = "Katılım Sağlanan Seans Sayısı")]
    public int KatilimSaglananSeansSayisi { get; set; }

    [Display(Name = "Katılım Oranı")]
    public decimal KatilimOrani { get; set; }

    // 👨‍⚕️ Doktor Seçimi (Yeni)
    [Display(Name = "Doktor")]
    public int? DoktorId { get; set; }

    [NotMapped]
    public List<SelectListItem>? DanisanDoktorlari { get; set; }

    [NotMapped]
    public List<DoktorOneriViewModel>? OnerilenDoktorlar { get; set; }

    [NotMapped]
    public bool ManuelDoktorGirisi { get; set; } = false;

    // 👨‍⚕️ Doktor Bilgileri (Fallback - Manuel giriş için)
    [MaxLength(200, ErrorMessage = "Doktor adı en fazla 200 karakter olabilir.")]
    [Display(Name = "Doktor Adı Soyadı")]
    public string? DoktorAdi { get; set; }

    [MaxLength(50, ErrorMessage = "Doktor sicil no en fazla 50 karakter olabilir.")]
    [Display(Name = "Doktor Sicil No")]
    public string? DoktorSicilNo { get; set; }

    [MaxLength(100, ErrorMessage = "Uzmanlık alanı en fazla 100 karakter olabilir.")]
    [Display(Name = "Uzmanlık Alanı")]
    public string? DoktorUzmanlik { get; set; }

    [MaxLength(200, ErrorMessage = "Hastane/Kurum en fazla 200 karakter olabilir.")]
    [Display(Name = "Hastane/Kurum")]
    public string? DoktorKurum { get; set; }

    [Display(Name = "İmza Tarihi")]
    public DateTime? DoktorImzaTarihi { get; set; }

    // Computed Properties
    [NotMapped]
    public bool DoktorBilgileriReferansMi => DoktorId.HasValue;

    [NotMapped]
    public string DoktorAdiGosterim => DoktorBilgileriReferansMi ? "" : (DoktorAdi ?? "");

    [NotMapped]
    public string DoktorUzmanlikGosterim => DoktorBilgileriReferansMi ? "" : (DoktorUzmanlik ?? "");

    [NotMapped]
    public string DoktorKurumGosterim => DoktorBilgileriReferansMi ? "" : (DoktorKurum ?? "");
}


/// <summary>
/// 👨‍⚕️ Doktor seçenekleri için ViewModel
/// </summary>
public class DoktorSecenekViewModel
{
    public int DoktorId { get; set; }
    public string AdSoyad { get; set; } = string.Empty;
    public string? Uzmanlik { get; set; }
    public string? Kurum { get; set; }
    public string? SicilNo { get; set; }
    public DoktorTipi Tip { get; set; }
    public int Oncelik { get; set; }
    public string? Aciklama { get; set; }
    public DateTime? SonKullanmaTarihi { get; set; }
    public int KullanımSayisi { get; set; }
}

/// <summary>
/// 🎯 Doktor önerisi için ViewModel
/// </summary>
public class DoktorOneriViewModel
{
    public int DoktorId { get; set; }
    public string AdSoyad { get; set; } = string.Empty;
    public string? Uzmanlik { get; set; }
    public string? Kurum { get; set; }
    public string? SicilNo { get; set; }
    public DoktorTipi Tip { get; set; }
    public int Oncelik { get; set; }
    public string? Aciklama { get; set; }
    public string? Renk { get; set; }
    public string? Icon { get; set; }
}

/// <summary>
/// 📊 Doktor tipi enum
/// </summary>
public enum DoktorTipi
{
    AktifTakip = 1,
    GecmisRapor = 2,
    Sistem = 3,
    Manuel = 4
}

/// <summary>
/// 📊 Seans istatistikleri için ViewModel
/// </summary>
public class SeansIstatistikViewModel
{
    [Display(Name = "Toplam Seans")]
    public int ToplamSeans { get; set; }

    [Display(Name = "Katılım Sağlanan Seans")]
    public int KatilimSaglananSeans { get; set; }

    [Display(Name = "Katılım Oranı (%)")]
    public decimal KatilimOrani { get; set; }

    [Display(Name = "Devamsızlık Sayısı")]
    public int DevamsizlikSayisi => ToplamSeans - KatilimSaglananSeans;
}

/// <summary>
/// 📊 Doktor raporu listesi için ViewModel
/// </summary>
public class DoktorRaporuListViewModel
{
    public int Id { get; set; }
    public string RaporNumarasi { get; set; } = string.Empty;
    public string DanisanAdi { get; set; } = string.Empty;
    public string TerapistAdi { get; set; } = string.Empty;
    public DateTime RaporTarihi { get; set; }
    public RaporDurumu RaporDurumu { get; set; }
    public string RaporDurumuAdi { get; set; } = string.Empty;
    public string RaporDurumuRenk { get; set; } = string.Empty;
    public string RaporDurumuIcon { get; set; } = string.Empty;
    public DateTime OlusturmaTarihi { get; set; }
    public bool AktifMi { get; set; }

    // Eksik property'ler
    public decimal KatilimOrani { get; set; }
    public int DanisanId { get; set; }
    public int DoktorId { get; set; }
    public string DoktorAdi { get; set; } = string.Empty;
    public string RaporTuru { get; set; } = string.Empty;

    [NotMapped]
    public bool RaporYayinlanabilirMi => RaporDurumu == RaporDurumu.Onaylandi;

    [NotMapped]
    public bool RaporDuzenlenebilirMi => RaporDurumu == RaporDurumu.Taslak || RaporDurumu == RaporDurumu.Reddedildi;
}

/// <summary>
/// 📄 Doktor raporu detayı için ViewModel
/// </summary>
public class DoktorRaporuDetayViewModel : DoktorRaporuViewModel
{
    // Danışan detay bilgileri (otomatik doldurulacak)
    [Display(Name = "Doğum Tarihi")]
    public DateTime? DanisanDogumTarihi { get; set; }

    [Display(Name = "Cinsiyet")]
    public string? DanisanCinsiyet { get; set; }

    [Display(Name = "TC Kimlik No")]
    public string? DanisanTcKimlikNo { get; set; }

    [Display(Name = "Anne Adı")]
    public string? DanisanAnneAdi { get; set; }

    [Display(Name = "Baba Adı")]
    public string? DanisanBabaAdi { get; set; }

    [Display(Name = "Veli Adı")]
    public string? DanisanVeliAdi { get; set; }

    [Display(Name = "Veli Telefonu")]
    public string? DanisanTelefon { get; set; }

    [Display(Name = "Adres")]
    public string? DanisanAdres { get; set; }

    [Display(Name = "Şehir")]
    public string? DanisanSehir { get; set; }

    [Display(Name = "İlçe")]
    public string? DanisanIlce { get; set; }

    // Terapist detay bilgileri
    [Display(Name = "Terapist Uzmanlık Alanı")]
    public string? TerapistUzmanlikAlani { get; set; }

    [Display(Name = "Terapist Telefonu")]
    public string? TerapistTelefon { get; set; }

    [Display(Name = "Terapist E-posta")]
    public string? TerapistEmail { get; set; }

    [Display(Name = "Terapist E-posta")]
    public string? TerapistEposta { get; set; }

    // Eksik property'ler - new keyword ile inheritance hiding çözüldü
    [Display(Name = "Rapor İçeriği")]
    public new string? RaporIcerigi { get; set; }

    [Display(Name = "Toplam Seans Sayısı")]
    public new int ToplamSeansSayisi { get; set; }

    [Display(Name = "Katılım Sağlanan Seans Sayısı")]
    public new int KatilimSaglananSeansSayisi { get; set; }

    [Display(Name = "Katılım Oranı")]
    public new decimal KatilimOrani { get; set; }

    // Hesaplanan alanlar
    [NotMapped]
    public int DanisanYasi => DanisanDogumTarihi.HasValue ? 
        DateTime.Now.Year - DanisanDogumTarihi.Value.Year : 0;

    [NotMapped]
    public string DanisanYasVeCinsiyet => $"{DanisanYasi} yaşında, {DanisanCinsiyet}";

    [NotMapped]
    public string RehabilitasyonSuresi => RehabilitasyonBitisTarihi.HasValue ?
        $"{(RehabilitasyonBitisTarihi.Value - RehabilitasyonBaslangicTarihi).Days} gün" :
        $"{(DateTime.Today - RehabilitasyonBaslangicTarihi).Days} gün (devam ediyor)";
}
