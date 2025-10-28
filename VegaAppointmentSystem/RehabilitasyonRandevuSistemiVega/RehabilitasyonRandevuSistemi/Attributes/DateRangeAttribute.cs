using System.ComponentModel.DataAnnotations;

namespace RehabilitasyonRandevuSistemi.Attributes;

/// <summary>
/// 📅 Tarih aralığı validasyonu için custom attribute
/// Başlangıç tarihi bitiş tarihinden önce olmalıdır
/// </summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
public class DateRangeAttribute : ValidationAttribute
{
    private readonly string _startDatePropertyName;
    private readonly string _endDatePropertyName;

    public DateRangeAttribute(string startDatePropertyName, string endDatePropertyName)
    {
        _startDatePropertyName = startDatePropertyName;
        _endDatePropertyName = endDatePropertyName;
    }

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        var startDateProperty = validationContext.ObjectType.GetProperty(_startDatePropertyName);
        var endDateProperty = validationContext.ObjectType.GetProperty(_endDatePropertyName);

        if (startDateProperty == null || endDateProperty == null)
        {
            return new ValidationResult($"Property '{_startDatePropertyName}' or '{_endDatePropertyName}' not found.");
        }

        var startDate = startDateProperty.GetValue(validationContext.ObjectInstance) as DateTime?;
        var endDate = endDateProperty.GetValue(validationContext.ObjectInstance) as DateTime?;

        if (startDate.HasValue && endDate.HasValue)
        {
            if (startDate.Value >= endDate.Value)
            {
                return new ValidationResult(ErrorMessage ?? $"{_startDatePropertyName} tarihi {_endDatePropertyName} tarihinden önce olmalıdır.");
            }
        }

        return ValidationResult.Success;
    }
}


