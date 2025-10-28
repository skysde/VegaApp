namespace RehabilitasyonRandevuSistemi.Models.ViewModels;

/// <summary>
/// 🔔 Toplu hatırlatma request modeli
/// </summary>
public class BulkReminderRequest
{
    /// <summary>
    /// 👥 Seçilen danışan ID'leri
    /// </summary>
    public List<int> DanisanIds { get; set; } = new();
}

/// <summary>
/// 💰 Toplu ödeme request modeli
/// </summary>
public class BulkPaymentRequest
{
    /// <summary>
    /// 👥 Seçilen danışan ID'leri
    /// </summary>
    public List<int> DanisanIds { get; set; } = new();

    /// <summary>
    /// 💰 Ödeme tutarı
    /// </summary>
    public decimal Tutar { get; set; }

    /// <summary>
    /// 📅 Ödeme tarihi
    /// </summary>
    public DateTime Tarih { get; set; } = DateTime.Now;

    /// <summary>
    /// 📝 Açıklama
    /// </summary>
    public string? Aciklama { get; set; }
}
