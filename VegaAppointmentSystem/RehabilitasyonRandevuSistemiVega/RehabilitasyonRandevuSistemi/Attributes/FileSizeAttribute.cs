using System.ComponentModel.DataAnnotations;

namespace RehabilitasyonRandevuSistemi.Attributes;

/// <summary>
/// 📁 Dosya boyutu validasyonu için custom attribute
/// </summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
public class FileSizeAttribute : ValidationAttribute
{
    private readonly long _maxSizeInBytes;

    public FileSizeAttribute(long maxSizeInBytes)
    {
        _maxSizeInBytes = maxSizeInBytes;
    }

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value == null)
        {
            return ValidationResult.Success; // Null değerler için geçerli
        }

        if (value is long fileSize)
        {
            if (fileSize > _maxSizeInBytes)
            {
                var maxSizeMB = _maxSizeInBytes / (1024.0 * 1024.0);
                return new ValidationResult(ErrorMessage ?? $"Dosya boyutu en fazla {maxSizeMB:F1} MB olabilir.");
            }
        }

        return ValidationResult.Success;
    }
}
