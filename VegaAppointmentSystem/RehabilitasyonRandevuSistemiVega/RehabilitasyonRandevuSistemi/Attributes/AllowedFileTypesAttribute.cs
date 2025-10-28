using System.ComponentModel.DataAnnotations;

namespace RehabilitasyonRandevuSistemi.Attributes;

/// <summary>
/// 📁 İzin verilen dosya türleri validasyonu
/// </summary>
public class AllowedFileTypesAttribute : ValidationAttribute
{
    private readonly string[] _allowedExtensions;

    public AllowedFileTypesAttribute(params string[] allowedExtensions)
    {
        _allowedExtensions = allowedExtensions.Select(ext => ext.ToLowerInvariant()).ToArray();
    }

    public override bool IsValid(object? value)
    {
        if (value == null) return true; // Null değerler geçerli (Required attribute ile kontrol edilir)
        
        if (value is Microsoft.AspNetCore.Http.IFormFile file)
        {
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            return _allowedExtensions.Contains(extension);
        }
        
        return false;
    }

    public override string FormatErrorMessage(string name)
    {
        var allowedTypes = string.Join(", ", _allowedExtensions);
        return $"{name} dosyası şu türlerden biri olmalıdır: {allowedTypes}";
    }
}
