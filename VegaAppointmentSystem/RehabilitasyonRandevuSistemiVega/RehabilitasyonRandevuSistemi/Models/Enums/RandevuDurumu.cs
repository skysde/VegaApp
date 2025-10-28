namespace RehabilitasyonRandevuSistemi.Models.Enums;

/// <summary>
/// 📅 Randevu durumu enum'u - Basitleştirilmiş 4 durum
/// </summary>
public enum RandevuDurumu
{
    /// <summary>
    /// Planlandı - Yeni oluşturulan randevular
    /// </summary>
    Planlandi = 1,

    /// <summary>
    /// Geldi - Randevuya geldi (otomatik veya manuel)
    /// </summary>
    Geldi = 2,

    /// <summary>
    /// Gelmedi - Randevuya gelmedi
    /// </summary>
    Gelmedi = 3,

    /// <summary>
    /// İptal - İptal edildi
    /// </summary>
    Iptal = 4
}