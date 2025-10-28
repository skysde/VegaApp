namespace RehabilitasyonRandevuSistemi.Models.Enums;

/// <summary>
/// 📋 Ev ödevi durumlarını temsil eden enum
/// </summary>
public enum OdevDurumu
{
    /// <summary>
    /// 📝 Ödev verildi
    /// </summary>
    Verildi = 1,

    /// <summary>
    /// 📤 Ödev teslim edildi
    /// </summary>
    TeslimEdildi = 2,

    /// <summary>
    /// ✅ Ödev değerlendirildi
    /// </summary>
    Degerlendirildi = 3,

    /// <summary>
    /// 🎯 Ödev tamamlandı
    /// </summary>
    Tamamlandi = 4
}
