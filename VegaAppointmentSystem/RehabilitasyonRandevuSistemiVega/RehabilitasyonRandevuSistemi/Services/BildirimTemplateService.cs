using RehabilitasyonRandevuSistemi.Models.Enums;

namespace RehabilitasyonRandevuSistemi.Services;

/// <summary>
/// 📝 Bildirim Template Service - Bildirim mesajları için template sistemi
/// </summary>
public class BildirimTemplateService
{
    private readonly ILogger<BildirimTemplateService> _logger;

    public BildirimTemplateService(ILogger<BildirimTemplateService> logger)
    {
        _logger = logger;
    }

    #region Devamsızlık Template'leri

    /// <summary>
    /// Devamsızlık oluşturuldu bildirimi
    /// </summary>
    public string DevamsizlikOlusturuldu(string kisiAdi, DateTime tarih)
    {
        return $"{kisiAdi} için {tarih:dd.MM.yyyy} tarihinde devamsızlık kaydı oluşturuldu";
    }

    /// <summary>
    /// Devamsızlık güncellendi bildirimi
    /// </summary>
    public string DevamsizlikGuncellendi(string kisiAdi, DateTime tarih)
    {
        return $"{kisiAdi} için {tarih:dd.MM.yyyy} tarihindeki devamsızlık kaydı güncellendi";
    }

    /// <summary>
    /// Devamsızlık silindi bildirimi
    /// </summary>
    public string DevamsizlikSilindi(string kisiAdi, DateTime tarih)
    {
        return $"{kisiAdi} için {tarih:dd.MM.yyyy} tarihindeki devamsızlık kaydı silindi";
    }

    /// <summary>
    /// Devamsızlık türüne göre mesaj
    /// </summary>
    public string GetDevamsizlikMesaj(DevamsizlikTipi tip, string kisiAdi, DateTime tarih, string tur)
    {
        return tip switch
        {
            DevamsizlikTipi.Danisan => $"{kisiAdi} danışanı için {tarih:dd.MM.yyyy} tarihinde {tur} devamsızlığı kaydedildi",
            DevamsizlikTipi.Terapist => $"{kisiAdi} terapisti için {tarih:dd.MM.yyyy} tarihinde {tur} devamsızlığı kaydedildi",
            DevamsizlikTipi.Personel => $"{kisiAdi} personeli için {tarih:dd.MM.yyyy} tarihinde {tur} devamsızlığı kaydedildi",
            _ => $"{kisiAdi} için {tarih:dd.MM.yyyy} tarihinde {tur} devamsızlığı kaydedildi"
        };
    }

    #endregion

    #region Randevu Template'leri

    /// <summary>
    /// Randevu oluşturuldu bildirimi
    /// </summary>
    public string RandevuOlusturuldu(string danisanAdi, DateTime tarih, string saat)
    {
        return $"{danisanAdi} için {tarih:dd.MM.yyyy} tarihinde {saat} saatinde randevu oluşturuldu";
    }

    /// <summary>
    /// Randevu güncellendi bildirimi
    /// </summary>
    public string RandevuGuncellendi(string danisanAdi, DateTime tarih, string saat)
    {
        return $"{danisanAdi} için {tarih:dd.MM.yyyy} tarihinde {saat} saatindeki randevu güncellendi";
    }

    /// <summary>
    /// Randevu iptal edildi bildirimi
    /// </summary>
    public string RandevuIptalEdildi(string danisanAdi, DateTime tarih, string saat)
    {
        return $"{danisanAdi} için {tarih:dd.MM.yyyy} tarihinde {saat} saatindeki randevu iptal edildi";
    }

    /// <summary>
    /// Randevu tamamlandı bildirimi
    /// </summary>
    public string RandevuTamamlandi(string danisanAdi, DateTime tarih, string saat)
    {
        return $"{danisanAdi} için {tarih:dd.MM.yyyy} tarihinde {saat} saatindeki randevu tamamlandı";
    }

    /// <summary>
    /// Randevuya gelinmedi bildirimi
    /// </summary>
    public string RandevuyaGelinmedi(string danisanAdi, DateTime tarih, string saat)
    {
        return $"{danisanAdi} için {tarih:dd.MM.yyyy} tarihinde {saat} saatindeki randevuya gelinmedi";
    }


    #endregion

    #region Ödeme Template'leri

    /// <summary>
    /// Ödeme alındı bildirimi
    /// </summary>
    public string OdemeAlindi(decimal tutar, string danisanAdi)
    {
        return $"{danisanAdi} için {tutar:C2} ödeme alındı";
    }

    /// <summary>
    /// Ödeme gecikmesi bildirimi
    /// </summary>
    public string OdemeGecikmesi(decimal tutar, string danisanAdi, int gecikmeGunu)
    {
        return $"{danisanAdi} için {tutar:C2} ödeme {gecikmeGunu} gün gecikti";
    }

    /// <summary>
    /// Ödeme iadesi bildirimi
    /// </summary>
    public string OdemeIadesi(decimal tutar, string danisanAdi)
    {
        return $"{danisanAdi} için {tutar:C2} ödeme iadesi yapıldı";
    }

    /// <summary>
    /// Taksit ödemesi bildirimi
    /// </summary>
    public string TaksitOdemesi(decimal tutar, string danisanAdi, int taksitNo, int toplamTaksit)
    {
        return $"{danisanAdi} için {tutar:C2} {taksitNo}/{toplamTaksit} taksit ödemesi alındı";
    }

    #endregion

    #region İzin Template'leri

    /// <summary>
    /// İzin talebi bildirimi
    /// </summary>
    public string IzinTalebi(string personelAdi, DateTime baslangicTarihi, DateTime bitisTarihi)
    {
        return $"{personelAdi} {baslangicTarihi:dd.MM.yyyy} - {bitisTarihi:dd.MM.yyyy} tarihleri arasında izin talebi oluşturdu";
    }

    /// <summary>
    /// İzin onaylandı bildirimi
    /// </summary>
    public string IzinOnaylandi(string personelAdi, DateTime baslangicTarihi, DateTime bitisTarihi)
    {
        return $"{personelAdi} {baslangicTarihi:dd.MM.yyyy} - {bitisTarihi:dd.MM.yyyy} tarihleri arasındaki izni onaylandı";
    }

    /// <summary>
    /// İzin reddedildi bildirimi
    /// </summary>
    public string IzinReddedildi(string personelAdi, DateTime baslangicTarihi, DateTime bitisTarihi)
    {
        return $"{personelAdi} {baslangicTarihi:dd.MM.yyyy} - {bitisTarihi:dd.MM.yyyy} tarihleri arasındaki izni reddedildi";
    }

    /// <summary>
    /// İzin iptal edildi bildirimi
    /// </summary>
    public string IzinIptalEdildi(string personelAdi, DateTime baslangicTarihi, DateTime bitisTarihi)
    {
        return $"{personelAdi} {baslangicTarihi:dd.MM.yyyy} - {bitisTarihi:dd.MM.yyyy} tarihleri arasındaki izni iptal edildi";
    }


    #endregion

    #region Sistem Template'leri

    /// <summary>
    /// Sistem bakım bildirimi
    /// </summary>
    public string SistemBakim(DateTime baslangicTarihi, DateTime bitisTarihi)
    {
        return $"Sistem bakımı {baslangicTarihi:dd.MM.yyyy HH:mm} - {bitisTarihi:dd.MM.yyyy HH:mm} tarihleri arasında yapılacak";
    }

    /// <summary>
    /// Sistem güncellemesi bildirimi
    /// </summary>
    public string SistemGuncellemesi(string versiyon)
    {
        return $"Sistem {versiyon} versiyonuna güncellendi";
    }

    /// <summary>
    /// Güvenlik uyarısı bildirimi
    /// </summary>
    public string GuvenlikUyarisi(string mesaj)
    {
        return $"Güvenlik uyarısı: {mesaj}";
    }

    /// <summary>
    /// Performans uyarısı bildirimi
    /// </summary>
    public string PerformansUyarisi(string mesaj)
    {
        return $"Performans uyarısı: {mesaj}";
    }

    #endregion

    #region Genel Template'ler

    /// <summary>
    /// Hoş geldin mesajı
    /// </summary>
    public string HosGeldinMesaji(string kullaniciAdi)
    {
        return $"Hoş geldin {kullaniciAdi}! Bildirim sistemi aktif.";
    }

    /// <summary>
    /// Başarı mesajı
    /// </summary>
    public string BasariMesaji(string islem)
    {
        return $"{islem} işlemi başarıyla tamamlandı";
    }

    /// <summary>
    /// Hata mesajı
    /// </summary>
    public string HataMesaji(string islem, string hata)
    {
        return $"{islem} işlemi sırasında hata oluştu: {hata}";
    }

    /// <summary>
    /// Uyarı mesajı
    /// </summary>
    public string UyariMesaji(string mesaj)
    {
        return $"Uyarı: {mesaj}";
    }

    /// <summary>
    /// Bilgi mesajı
    /// </summary>
    public string BilgiMesaji(string mesaj)
    {
        return $"Bilgi: {mesaj}";
    }

    #endregion

    #region Özel Template'ler

    /// <summary>
    /// Doğum günü bildirimi
    /// </summary>
    public string DogumGunuBildirimi(string kisiAdi, int yas)
    {
        return $"{kisiAdi} bugün {yas} yaşına giriyor! 🎉";
    }

    /// <summary>
    /// Yıldönümü bildirimi
    /// </summary>
    public string YildonumuBildirimi(string kisiAdi, int yil)
    {
        return $"{kisiAdi} {yil} yıldır kurumda! 🎊";
    }

    /// <summary>
    /// Hedef bildirimi
    /// </summary>
    public string HedefBildirimi(string hedef, int yuzde)
    {
        return $"{hedef} hedefinin %{yuzde}'i tamamlandı! 🎯";
    }

    /// <summary>
    /// Motivasyon mesajı
    /// </summary>
    public string MotivasyonMesaji()
    {
        var mesajlar = new[]
        {
            "Harika bir gün geçiriyorsunuz! 🌟",
            "Başarılarınız devam etsin! 💪",
            "Mükemmel iş çıkarıyorsunuz! 👏",
            "Takımınızla gurur duyuyoruz! 🏆",
            "Süper performans! 🚀"
        };

        var random = new Random();
        return mesajlar[random.Next(mesajlar.Length)];
    }

    #endregion

    #region Format Helper'ları

    /// <summary>
    /// Tarih formatı
    /// </summary>
    public string FormatTarih(DateTime tarih)
    {
        return tarih.ToString("dd.MM.yyyy");
    }

    /// <summary>
    /// Tarih ve saat formatı
    /// </summary>
    public string FormatTarihSaat(DateTime tarih)
    {
        return tarih.ToString("dd.MM.yyyy HH:mm");
    }

    /// <summary>
    /// Para formatı
    /// </summary>
    public string FormatPara(decimal tutar)
    {
        return tutar.ToString("C2");
    }

    /// <summary>
    /// Yüzde formatı
    /// </summary>
    public string FormatYuzde(double yuzde)
    {
        return $"{yuzde:F1}%";
    }

    #endregion
}
