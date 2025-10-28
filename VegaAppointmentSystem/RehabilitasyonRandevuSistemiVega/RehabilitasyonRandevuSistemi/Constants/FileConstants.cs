namespace RehabilitasyonRandevuSistemi.Constants;

/// <summary>
/// 📁 Dosya işlemleri için sabitler
/// </summary>
public static class FileConstants
{
    /// <summary>
    /// Maksimum dosya boyutu (500MB)
    /// </summary>
    public const long MaxFileSize = 500 * 1024 * 1024;

    /// <summary>
    /// İzin verilen dosya uzantıları
    /// </summary>
    public static readonly string[] AllowedExtensions = { 
        ".pdf", ".jpg", ".jpeg", ".png", ".doc", ".docx", ".xls", ".xlsx", 
        ".ppt", ".pptx", ".txt", ".zip", ".rar", ".mp4", ".avi", ".mov", 
        ".mp3", ".wav", ".ogg", ".gif", ".bmp", ".tiff", ".svg" 
    };

    /// <summary>
    /// İzin verilen dosya türleri (MIME types)
    /// </summary>
    public static readonly string[] AllowedMimeTypes = 
    {
        "application/pdf",
        "image/jpeg",
        "image/jpg", 
        "image/png",
        "image/gif",
        "image/bmp",
        "image/tiff",
        "image/svg+xml",
        "application/msword",
        "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
        "application/vnd.ms-excel",
        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
        "application/vnd.ms-powerpoint",
        "application/vnd.openxmlformats-officedocument.presentationml.presentation",
        "text/plain",
        "application/zip",
        "application/x-rar-compressed",
        "video/mp4",
        "video/avi",
        "video/quicktime",
        "audio/mpeg",
        "audio/wav",
        "audio/ogg"
    };

    /// <summary>
    /// Dosya türü magic number'ları
    /// </summary>
    public static class MagicNumbers
    {
        /// <summary>
        /// PDF dosya magic number (%PDF)
        /// </summary>
        public static readonly byte[] Pdf = { 0x25, 0x50, 0x44, 0x46 }; // %PDF

        /// <summary>
        /// JPEG dosya magic number (FF D8)
        /// </summary>
        public static readonly byte[] Jpeg = { 0xFF, 0xD8 };

        /// <summary>
        /// PNG dosya magic number (89 50 4E 47)
        /// </summary>
        public static readonly byte[] Png = { 0x89, 0x50, 0x4E, 0x47 };
    }

    /// <summary>
    /// Dosya yükleme yolları
    /// </summary>
    public static class UploadPaths
    {
        public const string EvOdevleri = "/uploads/evodevleri/";
        public const string DoktorRaporlari = "/uploads/doktorraporlari/";
        public const string ProfilResimleri = "/uploads/profilresimleri/";
    }

    /// <summary>
    /// Dosya boyutu formatları
    /// </summary>
    public static class FileSizeFormats
    {
        public const string Bytes = "B";
        public const string Kilobytes = "KB";
        public const string Megabytes = "MB";
        public const string Gigabytes = "GB";
    }
}
