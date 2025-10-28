namespace RehabilitasyonRandevuSistemi.Models.Enums;

/// <summary>
/// 🔔 Randevu bildirim tipleri
/// </summary>
public enum RandevuBildirimTipi
{
    /// <summary>
    /// Randevu oluşturuldu
    /// </summary>
    Olusturuldu = 1,

    /// <summary>
    /// Randevu güncellendi
    /// </summary>
    Guncellendi = 2,

    /// <summary>
    /// Randevu iptal edildi
    /// </summary>
    IptalEdildi = 3,

    /// <summary>
    /// Randevu durumu değişti
    /// </summary>
    DurumDegisti = 4,

    /// <summary>
    /// Randevu tamamlandı
    /// </summary>
    Tamamlandi = 5
}
