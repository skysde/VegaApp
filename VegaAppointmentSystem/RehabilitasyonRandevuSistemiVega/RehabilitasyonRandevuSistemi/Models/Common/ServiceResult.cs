namespace RehabilitasyonRandevuSistemi.Models.Common;

/// <summary>
/// 🔄 Service işlem sonucu için result pattern
/// </summary>
public class ServiceResult
{
    public bool IsSuccess { get; private set; }
    public string? ErrorMessage { get; private set; }
    public string? ErrorCode { get; private set; }
    public List<string> ValidationErrors { get; private set; } = new();

    private ServiceResult(bool success, string? errorMessage = null, string? errorCode = null, List<string>? validationErrors = null)
    {
        IsSuccess = success;
        ErrorMessage = errorMessage;
        ErrorCode = errorCode;
        ValidationErrors = validationErrors ?? new List<string>();
    }

    public static ServiceResult Success()
    {
        return new ServiceResult(true);
    }

    public static ServiceResult Failure(string errorMessage, string? errorCode = null)
    {
        return new ServiceResult(false, errorMessage, errorCode);
    }

    public static ServiceResult ValidationFailure(List<string> validationErrors)
    {
        return new ServiceResult(false, validationErrors: validationErrors);
    }

    public static ServiceResult BusinessRuleFailure(string errorMessage, string errorCode)
    {
        return new ServiceResult(false, errorMessage: errorMessage, errorCode: errorCode);
    }
}

/// <summary>
/// 🏷️ Hata kodları sabitleri
/// </summary>
public static class ErrorCodes
{
    public const string DANISAN_HAS_ACTIVE_APPOINTMENTS = "DANISAN_HAS_ACTIVE_APPOINTMENTS";
    public const string DANISAN_HAS_UNPAID_DEBT = "DANISAN_HAS_UNPAID_DEBT";
    public const string DANISAN_HAS_ACTIVE_GROUP_SESSIONS = "DANISAN_HAS_ACTIVE_GROUP_SESSIONS";
    public const string DANISAN_HAS_OPEN_HOMEWORK = "DANISAN_HAS_OPEN_HOMEWORK";
    public const string DANISAN_HAS_ACTIVE_DOCTOR_FOLLOWUP = "DANISAN_HAS_ACTIVE_DOCTOR_FOLLOWUP";
    public const string DANISAN_NOT_FOUND = "DANISAN_NOT_FOUND";
    public const string DANISAN_ALREADY_INACTIVE = "DANISAN_ALREADY_INACTIVE";
    
    // Personel hata kodları
    public const string PERSONEL_NOT_FOUND = "PERSONEL_NOT_FOUND";
    public const string PERSONEL_ALREADY_INACTIVE = "PERSONEL_ALREADY_INACTIVE";
    public const string PERSONEL_HAS_ACTIVE_LEAVES = "PERSONEL_HAS_ACTIVE_LEAVES";
    public const string PERSONEL_HAS_UNPAID_SALARIES = "PERSONEL_HAS_UNPAID_SALARIES";
    public const string PERSONEL_HAS_RECENT_ABSENCES = "PERSONEL_HAS_RECENT_ABSENCES";
    
    // Terapist hata kodları
    public const string TERAPIST_NOT_FOUND = "TERAPIST_NOT_FOUND";
    public const string TERAPIST_ALREADY_INACTIVE = "TERAPIST_ALREADY_INACTIVE";
    public const string TERAPIST_HAS_ACTIVE_APPOINTMENTS = "TERAPIST_HAS_ACTIVE_APPOINTMENTS";
    
    // Genel hata kodları
    public const string VALIDATION_FAILED = "VALIDATION_FAILED";
    public const string DATABASE_ERROR = "DATABASE_ERROR";
    public const string UNAUTHORIZED = "UNAUTHORIZED";
}