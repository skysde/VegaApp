using System.ComponentModel.DataAnnotations;

namespace RehabilitasyonRandevuSistemi.Models.ViewModels;

/// <summary>
/// 👨‍⚕️ Terapist oluşturma ve düzenleme için ViewModel
/// </summary>
public class TerapistViewModel : BaseViewModel
{

    // 👤 Temel Bilgiler
    [Required(ErrorMessage = "Ad Soyad zorunludur")]
    [StringLength(100, ErrorMessage = "Ad Soyad en fazla 100 karakter olabilir")]
    [Display(Name = "Ad Soyad")]
    public string AdSoyad { get; set; } = string.Empty;

    [Required(ErrorMessage = "Uzmanlık alanı seçimi zorunludur")]
    [Display(Name = "Uzmanlık Alanı Kategorisi")]
    public int UzmanlikAlaniKategorisiId { get; set; }

    [Display(Name = "Uzmanlık Alanı")]
    public string? UzmanlikAlaniAdi { get; set; }

    // 📞 İletişim Bilgileri (Opsiyonel)
    [StringLength(100, ErrorMessage = "E-posta en fazla 100 karakter olabilir")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz")]
    [Display(Name = "E-posta")]
    public string? Email { get; set; }

    [StringLength(20, ErrorMessage = "Telefon en fazla 20 karakter olabilir")]
    [RegularExpression(@"^5[0-9]{9}$", ErrorMessage = "Telefon numarası 5XXXXXXXXX formatında olmalıdır (10 haneli, başında 0 olmadan).")]
    [Display(Name = "Telefon")]
    public string? Telefon { get; set; }

    // 🆔 Özlük Bilgileri
    [StringLength(11, ErrorMessage = "TC Kimlik No 11 haneli olmalıdır")]
    [Display(Name = "TC Kimlik No")]
    [RegularExpression(@"^\d{11}$", ErrorMessage = "TC Kimlik No 11 haneli olmalıdır.")]
    public string? TcKimlikNo { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Doğum Tarihi")]
    public DateTime? DogumTarihi { get; set; }

    [StringLength(50, ErrorMessage = "Doğum yeri en fazla 50 karakter olabilir")]
    [Display(Name = "Doğum Yeri")]
    public string? DogumYeri { get; set; }

    [Display(Name = "Cinsiyet")]
    public Models.Enums.Cinsiyet Cinsiyet { get; set; }

    // 🎓 Eğitim Bilgileri
    [StringLength(200, ErrorMessage = "Mezun olduğu okul en fazla 200 karakter olabilir")]
    [Display(Name = "Mezun Olduğu Okul")]
    public string? MezunOlduguOkul { get; set; }

    [StringLength(100, ErrorMessage = "Bölüm en fazla 100 karakter olabilir")]
    [Display(Name = "Bölüm")]
    public string? Bolum { get; set; }

    [StringLength(100, ErrorMessage = "Mezuniyet yılı en fazla 100 karakter olabilir")]
    [Display(Name = "Mezuniyet Yılı")]
    public string? MezuniyetYili { get; set; }

    [StringLength(200, ErrorMessage = "Lisans derecesi en fazla 200 karakter olabilir")]
    [Display(Name = "Lisans Derecesi")]
    public string? LisansDerecesi { get; set; }

    [StringLength(500, ErrorMessage = "Sertifikalar en fazla 500 karakter olabilir")]
    [Display(Name = "Sertifikalar")]
    public string? Sertifikalar { get; set; }

    // 💼 İş Deneyimi
    [StringLength(2000, ErrorMessage = "İş deneyimi en fazla 2000 karakter olabilir")]
    [Display(Name = "İş Deneyimi")]
    public string? CalistigiYerler { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "İşe Başlama Tarihi")]
    public DateTime? IseBaslamaTarihi { get; set; }

    [StringLength(100, ErrorMessage = "Pozisyon en fazla 100 karakter olabilir")]
    [Display(Name = "Pozisyon")]
    public string? Pozisyon { get; set; }

    // 📍 Adres Bilgileri
    [StringLength(500, ErrorMessage = "Adres en fazla 500 karakter olabilir")]
    [Display(Name = "Adres")]
    public string? Adres { get; set; }

    [StringLength(100, ErrorMessage = "Şehir en fazla 100 karakter olabilir")]
    [Display(Name = "Şehir")]
    public string? Sehir { get; set; }

    [StringLength(100, ErrorMessage = "İlçe en fazla 100 karakter olabilir")]
    [Display(Name = "İlçe")]
    public string? Ilce { get; set; }

    [StringLength(10, ErrorMessage = "Posta kodu en fazla 10 karakter olabilir")]
    [Display(Name = "Posta Kodu")]
    public string? PostaKodu { get; set; }

    // 📸 Fotoğraf
    [StringLength(500, ErrorMessage = "Fotoğraf yolu en fazla 500 karakter olabilir")]
    [Display(Name = "Fotoğraf")]
    public string? Fotograf { get; set; }

    // 💰 Maaş Bilgileri
    [Range(0, 100000, ErrorMessage = "Maaş 0 ile 100.000 TL arasında olmalıdır")]
    [Display(Name = "Maaş (₺)")]
    [DataType(DataType.Currency)]
    public decimal? Maas { get; set; }


    [Display(Name = "Aktif")]
    public new bool AktifMi { get; set; } = true;

    // 🚪 Kurumdan Ayrılma Bilgileri
    [Display(Name = "Kurumdan Ayrıldı mı?")]
    public bool KurumdanAyrildiMi { get; set; } = false;

    [DataType(DataType.Date)]
    [Display(Name = "Ayrılma Tarihi")]
    public DateTime? AyrilmaTarihi { get; set; }

    [MaxLength(1000)]
    [Display(Name = "Ayrılma Nedeni")]
    public string? AyrilmaNedeni { get; set; }

    [Display(Name = "Not")]
    [StringLength(1000, ErrorMessage = "Not en fazla 1000 karakter olabilir")]
    public string? Not { get; set; }

    [Display(Name = "Kullanıcı ID")]
    public string? KullaniciId { get; set; }

    [Display(Name = "Oluşturma Tarihi")]
    public new DateTime? OlusturmaTarihi { get; set; }

    // 📊 İstatistik Bilgileri
    [Display(Name = "Toplam Danışan Sayısı")]
    public int ToplamDanisanSayisi { get; set; }

    [Display(Name = "Toplam Randevu Sayısı")]
    public int ToplamRandevuSayisi { get; set; }

    [Display(Name = "Toplam Seans Notu Sayısı")]
    public int ToplamSeansNotuSayisi { get; set; }

    // 📞 Formatlanmış Telefon (Display için)
    [Display(Name = "Formatlanmış Telefon")]
    public string? FormatlanmisTelefon => !string.IsNullOrEmpty(Telefon) ? 
        RehabilitasyonRandevuSistemi.Helpers.PhoneNumberHelper.FormatTurkishPhone(Telefon) : "-";

    // 🎯 Uzmanlık Alanı Renk Kodu (UI için)
    [Display(Name = "Uzmanlık Alanı Renk Kodu")]
    public string? UzmanlikAlaniRenkKodu { get; set; }

    // 🎨 Uzmanlık Alanı Icon (UI için)
    [Display(Name = "Uzmanlık Alanı Icon")]
    public string? UzmanlikAlaniIcon { get; set; }

    // Dropdown listesi için
    public List<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem>? Cinsiyetler { get; set; }
} 