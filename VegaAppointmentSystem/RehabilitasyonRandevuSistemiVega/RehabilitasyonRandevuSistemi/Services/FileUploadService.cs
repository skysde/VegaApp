using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.IO;
using System.Text;

namespace RehabilitasyonRandevuSistemi.Services;

/// <summary>
/// 🔒 Güvenli dosya upload servisi
/// </summary>
public interface IFileUploadService
{
    Task<FileUploadResult> UploadPhotoAsync(IFormFile file, string folderPath = "uploads/photos");
    bool IsValidImageFile(IFormFile file);
    string SanitizeFileName(string fileName);
    string GenerateUniqueFileName(string originalFileName);
}

public class FileUploadService : IFileUploadService
{
    private readonly ILogger<FileUploadService> _logger;
    private readonly IWebHostEnvironment _environment;
    
    // Güvenli dosya tipleri ve magic bytes
    private static readonly Dictionary<string, byte[]> AllowedImageTypes = new()
    {
        { ".jpg", new byte[] { 0xFF, 0xD8, 0xFF } },
        { ".jpeg", new byte[] { 0xFF, 0xD8, 0xFF } },
        { ".png", new byte[] { 0x89, 0x50, 0x4E, 0x47 } },
        { ".gif", new byte[] { 0x47, 0x49, 0x46, 0x38 } }
    };
    
    private const long MaxFileSize = 5 * 1024 * 1024; // 5MB
    private const string AllowedExtensions = ".jpg,.jpeg,.png,.gif";

    public FileUploadService(ILogger<FileUploadService> logger, IWebHostEnvironment environment)
    {
        _logger = logger;
        _environment = environment;
    }

    public async Task<FileUploadResult> UploadPhotoAsync(IFormFile file, string folderPath = "uploads/photos")
    {
        try
        {
            // 1. Dosya varlık kontrolü
            if (file == null || file.Length == 0)
            {
                return FileUploadResult.Failure("Dosya seçilmedi.");
            }

            // 2. Dosya boyutu kontrolü
            if (file.Length > MaxFileSize)
            {
                return FileUploadResult.Failure($"Dosya boyutu {MaxFileSize / (1024 * 1024)}MB'dan büyük olamaz.");
            }

            // 3. Dosya tipi kontrolü (extension)
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!AllowedImageTypes.ContainsKey(extension))
            {
                return FileUploadResult.Failure($"Sadece {AllowedExtensions} formatları desteklenir.");
            }

            // 4. Magic bytes kontrolü
            if (!IsValidImageFile(file))
            {
                return FileUploadResult.Failure("Dosya içeriği geçerli bir resim formatı değil.");
            }

            // 5. Dosya adı sanitization
            var sanitizedFileName = SanitizeFileName(file.FileName);
            var uniqueFileName = GenerateUniqueFileName(sanitizedFileName);

            // 6. Klasör oluşturma
            var uploadPath = Path.Combine(_environment.WebRootPath, folderPath);
            if (!Directory.Exists(uploadPath))
            {
                Directory.CreateDirectory(uploadPath);
            }

            // 7. Dosya kaydetme
            var filePath = Path.Combine(uploadPath, uniqueFileName);
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            // 8. Web path oluşturma
            var webPath = $"/{folderPath.Replace("\\", "/")}/{uniqueFileName}";

            _logger.LogInformation("Dosya başarıyla yüklendi: {FileName} -> {FilePath}", file.FileName, filePath);

            return FileUploadResult.Success(webPath, uniqueFileName);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Dosya yüklenirken hata oluştu: {FileName}", file?.FileName);
            return FileUploadResult.Failure("Dosya yüklenirken bir hata oluştu.");
        }
    }

    public bool IsValidImageFile(IFormFile file)
    {
        try
        {
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            
            if (!AllowedImageTypes.TryGetValue(extension, out var expectedMagicBytes))
                return false;

            // Dosyanın başını oku
            using var stream = file.OpenReadStream();
            var buffer = new byte[expectedMagicBytes.Length];
            stream.Read(buffer, 0, expectedMagicBytes.Length);
            stream.Position = 0; // Reset position

            // Magic bytes kontrolü
            return buffer.SequenceEqual(expectedMagicBytes);
        }
        catch
        {
            return false;
        }
    }

    public string SanitizeFileName(string fileName)
    {
        if (string.IsNullOrEmpty(fileName))
            return "unnamed";

        // Tehlikeli karakterleri temizle
        var invalidChars = Path.GetInvalidFileNameChars()
            .Concat(new[] { ' ', '(', ')', '[', ']', '{', '}', '&', '%', '$', '#', '@', '!', '~', '`' })
            .ToArray();

        var sanitized = new string(fileName.Where(c => !invalidChars.Contains(c)).ToArray());
        
        // Çok uzun ise kısalt
        if (sanitized.Length > 50)
        {
            var extension = Path.GetExtension(sanitized);
            var nameWithoutExt = Path.GetFileNameWithoutExtension(sanitized);
            sanitized = nameWithoutExt.Substring(0, 50 - extension.Length) + extension;
        }

        return string.IsNullOrEmpty(sanitized) ? "unnamed" : sanitized;
    }

    public string GenerateUniqueFileName(string originalFileName)
    {
        var extension = Path.GetExtension(originalFileName);
        var nameWithoutExt = Path.GetFileNameWithoutExtension(originalFileName);
        var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        var random = Guid.NewGuid().ToString("N")[..8];
        
        return $"{nameWithoutExt}_{timestamp}_{random}{extension}";
    }
}

/// <summary>
/// 📁 Dosya upload sonucu
/// </summary>
public class FileUploadResult
{
    public bool IsSuccess { get; private set; }
    public string? FilePath { get; private set; }
    public string? FileName { get; private set; }
    public string? ErrorMessage { get; private set; }

    private FileUploadResult(bool success, string? filePath = null, string? fileName = null, string? errorMessage = null)
    {
        IsSuccess = success;
        FilePath = filePath;
        FileName = fileName;
        ErrorMessage = errorMessage;
    }

    public static FileUploadResult Success(string filePath, string fileName)
    {
        return new FileUploadResult(true, filePath, fileName);
    }

    public static FileUploadResult Failure(string errorMessage)
    {
        return new FileUploadResult(false, errorMessage: errorMessage);
    }
}
