namespace RehabilitasyonRandevuSistemi.Constants;

/// <summary>
/// 💼 Business logic için sabitler
/// </summary>
public static class BusinessConstants
{
    /// <summary>
    /// Randevu süreleri (dakika)
    /// </summary>
    public static class RandevuSureleri
    {
        public const int KisaSeans = 30;
        public const int StandartSeans = 45;
        public const int UzunSeans = 60;
        public const int GrupSeansi = 90;
    }

    /// <summary>
    /// Çalışma saatleri
    /// </summary>
    public static class CalismaSaatleri
    {
        public const int BaslangicSaat = 9;
        public const int BitisSaat = 18;
        public const int OgleMolasiBaslangic = 12;
        public const int OgleMolasiBitis = 13;
    }

    /// <summary>
    /// Grup seansı kapasiteleri
    /// </summary>
    public static class GrupSeansiKapasiteleri
    {
        public const int MinKapasite = 2;
        public const int MaxKapasite = 10;
        public const int VarsayilanKapasite = 6;
    }

    /// <summary>
    /// Ödeme tutarları
    /// </summary>
    public static class OdemeTutarlari
    {
        public const decimal MinTutar = 0.01m;
        public const decimal MaxTutar = 999999.99m;
        public const decimal VarsayilanUcret = 100.00m;
    }

    /// <summary>
    /// Bakiye limitleri
    /// </summary>
    public static class BakiyeLimitleri
    {
        public const decimal MinBakiye = -10000.00m;
        public const decimal MaxBakiye = 100000.00m;
    }

    /// <summary>
    /// Devamsızlık türleri
    /// </summary>
    public static class DevamsizlikTurleri
    {
        public const string RandevuyaGelmedi = "Randevuya Gelmedi";
        public const string Gecikme = "Gecikme";
        public const string ErkenAyrilma = "Erken Ayrılma";
        public const string Mazeretli = "Mazeretli";
        public const string Mazeretsiz = "Mazeretsiz";
    }

    /// <summary>
    /// İzin türleri
    /// </summary>
    public static class IzinTurleri
    {
        public const string YillikIzin = "Yıllık İzin";
        public const string HastalikIzin = "Hastalık İzni";
        public const string DogumIzin = "Doğum İzni";
        public const string BabalikIzin = "Babalık İzni";
        public const string UcretsizIzin = "Ücretsiz İzin";
        public const string ResmiTatil = "Resmi Tatil";
    }

    /// <summary>
    /// Bildirim türleri
    /// </summary>
    public static class BildirimTurleri
    {
        public const string RandevuOlusturuldu = "Randevu Oluşturuldu";
        public const string RandevuGuncellendi = "Randevu Güncellendi";
        public const string RandevuIptalEdildi = "Randevu İptal Edildi";
        public const string OdemeAlindi = "Ödeme Alındı";
        public const string IzinTalepEdildi = "İzin Talep Edildi";
        public const string DevamsizlikKaydedildi = "Devamsızlık Kaydedildi";
    }

    /// <summary>
    /// Cache süreleri (dakika)
    /// </summary>
    public static class CacheSureleri
    {
        public const int KisaSure = 5;
        public const int OrtaSure = 15;
        public const int UzunSure = 60;
        public const int CokUzunSure = 240;
    }

    /// <summary>
    /// Sayfalama limitleri
    /// </summary>
    public static class SayfalamaLimitleri
    {
        public const int VarsayilanSayfaBoyutu = 20;
        public const int MaxSayfaBoyutu = 100;
        public const int MinSayfaBoyutu = 5;
    }

    /// <summary>
    /// Arama limitleri
    /// </summary>
    public static class AramaLimitleri
    {
        public const int MinAramaUzunlugu = 2;
        public const int MaxAramaUzunlugu = 100;
        public const int VarsayilanAramaSonucu = 10;
    }
}
