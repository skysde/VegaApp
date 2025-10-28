namespace RehabilitasyonRandevuSistemi.Configuration;

/// <summary>
/// 🔧 Uygulama ayarları konfigürasyon sınıfı
/// </summary>
public class ApplicationSettings
{
    public const string SectionName = "ApplicationSettings";

    /// <summary>
    /// 🌍 Çalışma ortamı (Development, Staging, Production)
    /// </summary>
    public string Environment { get; set; } = "Development";

    /// <summary>
    /// 🐛 Detaylı hata mesajları gösterilsin mi?
    /// </summary>
    public bool EnableDetailedErrors { get; set; } = true;

    /// <summary>
    /// 🔧 Developer exception page aktif mi?
    /// </summary>
    public bool EnableDeveloperExceptionPage { get; set; } = true;

    /// <summary>
    /// ⏰ Cache timeout süresi
    /// </summary>
    public TimeSpan CacheTimeout { get; set; } = TimeSpan.FromMinutes(5);

    /// <summary>
    /// 🔐 Session timeout süresi
    /// </summary>
    public TimeSpan SessionTimeout { get; set; } = TimeSpan.FromHours(2); // 8 saatten 2 saate düşürüldü

    /// <summary>
    /// 📁 Maksimum dosya upload boyutu (bytes)
    /// </summary>
    public long MaxFileUploadSize { get; set; } = 52428800; // 50MB

    /// <summary>
    /// 📎 İzin verilen dosya türleri
    /// </summary>
    public string[] AllowedFileTypes { get; set; } = { ".jpg", ".jpeg", ".png", ".pdf" };
}


 