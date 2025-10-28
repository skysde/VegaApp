using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using RehabilitasyonRandevuSistemi.Models.Enums;

namespace RehabilitasyonRandevuSistemi.Models.ViewModels;

/// <summary>
/// 👤 Danışan oluşturma ve düzenleme için ViewModel
/// </summary>
public class DanisanViewModel : BaseViewModel
{

    [Display(Name = "Ad Soyad")]
    public string AdSoyad { get; set; } = string.Empty;

    [Display(Name = "Doğum Tarihi")]
    public DateTime DogumTarihi { get; set; }

    [Display(Name = "Cinsiyet")]
    public Models.Enums.Cinsiyet Cinsiyet { get; set; }

    // 🆔 Özlük Bilgileri
    [Display(Name = "TC Kimlik No")]
    public string? TcKimlikNo { get; set; }

    [Display(Name = "Doğum Yeri")]
    public string? DogumYeri { get; set; }

    [Display(Name = "Eğitim Durumu")]
    public string? EgitimDurumu { get; set; }

    [Display(Name = "Okul")]
    public string? Okul { get; set; }

    // 👪 Aile / Veli Bilgileri
    [Display(Name = "Anne Adı")]
    public string? AnneAdi { get; set; }

    [Display(Name = "Baba Adı")]
    public string? BabaAdi { get; set; }

    [Display(Name = "Veli Adı Soyadı")]
    public string? VeliAdi { get; set; }

    [Display(Name = "Veli Telefonu")]
    public string? Telefon { get; set; }

    [Display(Name = "İkinci Telefon")]
    public string? IkinciTelefon { get; set; }

    [Display(Name = "E-posta")]
    public string? Email { get; set; }

    [Display(Name = "Adres")]
    public string? Adres { get; set; }

    [Display(Name = "Şehir")]
    public string? Sehir { get; set; }

    [Display(Name = "İlçe")]
    public string? Ilce { get; set; }

    // 🏥 Tanı Bilgileri
    [Display(Name = "Ana Tanı")]
    public string? AnaTani { get; set; }

    [Display(Name = "Tanı Detayları")]
    public string? TaniDetaylari { get; set; }

    [Display(Name = "Tanı Tarihi")]
    public DateTime? TaniTarihi { get; set; }

    [Display(Name = "Ek Sağlık Bilgileri")]
    public string? EkSaglikBilgileri { get; set; }

    [Display(Name = "Engel Durumu")]
    public bool EngelDurumu { get; set; } = false;

    [Display(Name = "Engel Türü")]
    public string? EngelTuru { get; set; }

    [Display(Name = "Engel Oranı (%)")]
    public int? EngelOrani { get; set; }

    // 💊 İlaç Bilgileri
    [Display(Name = "Kullandığı İlaçlar")]
    public string? KullandigiIlaclar { get; set; }

    [Display(Name = "İlaç Dozları")]
    public string? IlacDozlari { get; set; }

    [Display(Name = "İlaç Yan Etkileri")]
    public string? IlacYanEtkileri { get; set; }

    [Display(Name = "Alerjik Reaksiyonlar")]
    public string? AlerjikReaksiyonlar { get; set; }

    [Display(Name = "İlaç Kullanımı Aktif mi?")]
    public bool IlacKullanimiAktifMi { get; set; } = false;

    // 📸 Fotoğraf
    [Display(Name = "Fotoğraf")]
    public string? Fotograf { get; set; }

    [Display(Name = "Notlar")]
    public string? Not { get; set; }

    // 💰 Bakiye (Finansal Bilgi)
    [Display(Name = "Bakiye")]
    [Column(TypeName = "decimal(10,2)")]
    public decimal Bakiye { get; set; } = 0;

    // 🏷️ Danışan Tipi
    [Display(Name = "Danışan Tipi")]
    public RandevuTuru VarsayilanRandevuTuru { get; set; } = RandevuTuru.DevamliTakip;

    [Display(Name = "Devamlı Danışan Olma Tarihi")]
    public DateTime? DevamliDanisanOlmaTarihi { get; set; }

    [Display(Name = "Değerlendirme Notları")]
    public string? DegerlendirmeNotlari { get; set; }

    [Display(Name = "Aktif")]
    public new bool AktifMi { get; set; } = true;

    // 🚪 Kurumdan Ayrılma Bilgileri
    [Display(Name = "Kurumdan Ayrıldı mı?")]
    public bool KurumdanAyrildiMi { get; set; } = false;

    [Display(Name = "Ayrılma Tarihi")]
    public DateTime? AyrilmaTarihi { get; set; }

    [Display(Name = "Ayrılma Nedeni")]
    public string? AyrilmaNedeni { get; set; }

    // Navigation properties
    
    [Display(Name = "Yaş")]
    public int Yas => DogumTarihi != default ? DateTime.Now.Year - DogumTarihi.Year : 0;

    // 🎯 Computed Properties - Extension method'lar için
    [NotMapped]
    public string RandevuTuruText => VarsayilanRandevuTuru.ToDisplayString();

    [NotMapped]
    public string RandevuTuruBadge => VarsayilanRandevuTuru.GetBadgeClass();

    [NotMapped]
    public string RandevuTuruIcon => VarsayilanRandevuTuru.GetIcon();

    [NotMapped]
    public bool DegerlendirmeDanisaniMi => VarsayilanRandevuTuru == RandevuTuru.Degerlendirme;

    // 🔒 Concurrent Update Protection
    public byte[] RowVersion { get; set; } = Array.Empty<byte>();

}
