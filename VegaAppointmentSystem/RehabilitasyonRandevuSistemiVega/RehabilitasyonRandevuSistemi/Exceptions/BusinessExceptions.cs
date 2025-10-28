namespace RehabilitasyonRandevuSistemi.Exceptions;

/// <summary>
    /// 🔒 İş kuralı ihlali exception'ı
    /// </summary>
    public class BusinessRuleException : Exception
    {
        public string ErrorCode { get; }
        public string UserMessage { get; }

        public BusinessRuleException(string errorCode, string userMessage, string? technicalMessage = null)
            : base(technicalMessage ?? userMessage)
        {
            ErrorCode = errorCode;
            UserMessage = userMessage;
        }
    }

    /// <summary>
    /// 🔍 Kayıt bulunamadı exception'ı
    /// </summary>
    public class EntityNotFoundException : Exception
    {
        public string EntityName { get; }
        public object EntityId { get; }

        public EntityNotFoundException(string entityName, object entityId)
            : base($"{entityName} bulunamadı. ID: {entityId}")
        {
            EntityName = entityName;
            EntityId = entityId;
        }
    }

    /// <summary>
    /// 🔄 Concurrent update exception'ı
    /// </summary>
    public class ConcurrentUpdateException : Exception
    {
        public string EntityName { get; }
        public object EntityId { get; }

        public ConcurrentUpdateException(string entityName, object entityId)
            : base($"{entityName} başka bir kullanıcı tarafından güncellenmiş. Lütfen sayfayı yenileyin.")
        {
            EntityName = entityName;
            EntityId = entityId;
        }
    }

    /// <summary>
    /// 🔒 Yetkisiz erişim exception'ı
    /// </summary>
    public class UnauthorizedAccessException : Exception
    {
        public string RequiredPermission { get; }
        public string UserId { get; }

        public UnauthorizedAccessException(string requiredPermission, string userId)
            : base($"Bu işlem için {requiredPermission} yetkisi gereklidir.")
        {
            RequiredPermission = requiredPermission;
            UserId = userId;
        }
    }

    /// <summary>
    /// 📊 Validation exception'ı
    /// </summary>
    public class ValidationException : Exception
    {
        public Dictionary<string, string[]> ValidationErrors { get; }

        public ValidationException(Dictionary<string, string[]> validationErrors)
            : base("Validation hatası oluştu")
        {
            ValidationErrors = validationErrors;
        }
    }

    /// <summary>
    /// 🔄 Duplicate entity exception'ı
    /// </summary>
    public class DuplicateEntityException : Exception
    {
        public string EntityName { get; }
        public string FieldName { get; }
        public object FieldValue { get; }

        public DuplicateEntityException(string entityName, string fieldName, object fieldValue)
            : base($"{entityName} için {fieldName} '{fieldValue}' zaten mevcut.")
        {
            EntityName = entityName;
            FieldName = fieldName;
            FieldValue = fieldValue;
        }
    }

    /// <summary>
    /// 📅 Devamsızlık bulunamadı exception'ı
    /// </summary>
    public class DevamsizlikNotFoundException : EntityNotFoundException
    {
        public DevamsizlikNotFoundException(int devamsizlikId) 
            : base("Devamsızlık", devamsizlikId)
        {
        }
    }

    /// <summary>
    /// 🔄 Duplicate devamsızlık exception'ı
    /// </summary>
    public class DuplicateDevamsizlikException : DuplicateEntityException
    {
        public DuplicateDevamsizlikException(string entityName, DateTime tarih) 
            : base(entityName, "Tarih", tarih.ToString("dd.MM.yyyy"))
        {
        }
    }

    /// <summary>
    /// ✅ Devamsızlık validation exception'ı
    /// </summary>
    public class DevamsizlikValidationException : ValidationException
    {
        public DevamsizlikValidationException(Dictionary<string, string[]> validationErrors) 
            : base(validationErrors)
        {
        }
    }

    /// <summary>
    /// 🔒 İş kuralı ihlali için özel exception'lar
    /// </summary>
    public static class BusinessRuleExceptions
    {
        public static BusinessRuleException DanisanHasActiveAppointments(int danisanId, int appointmentCount)
        {
            return new BusinessRuleException(
                "DANISAN_HAS_ACTIVE_APPOINTMENTS",
                $"Danışan silinemez: {appointmentCount} adet aktif randevusu bulunmaktadır. Önce randevuları iptal ediniz.",
                $"Danışan ID: {danisanId}, Aktif randevu sayısı: {appointmentCount}"
            );
        }

        public static BusinessRuleException DanisanHasUnpaidDebt(int danisanId, decimal debtAmount)
        {
            return new BusinessRuleException(
                "DANISAN_HAS_UNPAID_DEBT",
                $"Danışan silinemez: {debtAmount:C} ödenmemiş borcu bulunmaktadır. Önce borçları kapatınız.",
                $"Danışan ID: {danisanId}, Borç miktarı: {debtAmount}"
            );
        }

        public static BusinessRuleException DanisanHasActiveGroupSessions(int danisanId, int sessionCount)
        {
            return new BusinessRuleException(
                "DANISAN_HAS_ACTIVE_GROUP_SESSIONS",
                $"Danışan silinemez: {sessionCount} adet aktif grup seansı bulunmaktadır. Önce grup seanslarından çıkarınız.",
                $"Danışan ID: {danisanId}, Aktif grup seansı sayısı: {sessionCount}"
            );
        }

        public static BusinessRuleException DanisanHasOpenHomework(int danisanId, int homeworkCount)
        {
            return new BusinessRuleException(
                "DANISAN_HAS_OPEN_HOMEWORK",
                $"Danışan silinemez: {homeworkCount} adet açık ev ödevi bulunmaktadır. Önce ev ödevlerini tamamlayınız.",
                $"Danışan ID: {danisanId}, Açık ev ödevi sayısı: {homeworkCount}"
            );
        }

        public static BusinessRuleException DanisanHasActiveDoctorFollowup(int danisanId, int doctorCount)
        {
            return new BusinessRuleException(
                "DANISAN_HAS_ACTIVE_DOCTOR_FOLLOWUP",
                $"Danışan silinemez: {doctorCount} adet aktif doktor takibi bulunmaktadır. Önce doktor takibini sonlandırınız.",
                $"Danışan ID: {danisanId}, Aktif doktor takibi sayısı: {doctorCount}"
            );
        }

        public static BusinessRuleException ChildAgeLimitExceeded(int age)
        {
            return new BusinessRuleException(
                "CHILD_AGE_LIMIT_EXCEEDED",
                $"Sistem sadece 18 yaş altı çocuklar için kullanılabilir. Girdiğiniz yaş: {age}",
                $"Yaş limiti aşıldı: {age}"
            );
        }

        // Personel için iş kuralı exception'ları
        public static BusinessRuleException PersonelHasActiveLeaves(int personelId, int leaveCount)
        {
            return new BusinessRuleException(
                "PERSONEL_HAS_ACTIVE_LEAVES",
                $"Personel silinemez: {leaveCount} adet bekleyen izni bulunmaktadır. Önce izinleri iptal ediniz.",
                $"Personel ID: {personelId}, Bekleyen izin sayısı: {leaveCount}"
            );
        }

        public static BusinessRuleException PersonelHasUnpaidSalaries(int personelId, int salaryCount)
        {
            return new BusinessRuleException(
                "PERSONEL_HAS_UNPAID_SALARIES",
                $"Personel silinemez: {salaryCount} adet ödenmemiş maaş borcu bulunmaktadır. Önce maaşları ödeyiniz.",
                $"Personel ID: {personelId}, Ödenmemiş maaş sayısı: {salaryCount}"
            );
        }

        public static BusinessRuleException PersonelHasRecentAbsences(int personelId, int absenceCount)
        {
            return new BusinessRuleException(
                "PERSONEL_HAS_RECENT_ABSENCES",
                $"Personel silinemez: Son 30 günde {absenceCount} adet devamsızlık kaydı bulunmaktadır. Önce devamsızlıkları çözünüz.",
                $"Personel ID: {personelId}, Son 30 gündeki devamsızlık sayısı: {absenceCount}"
            );
        }

        // Terapist için iş kuralı exception'ları
        public static BusinessRuleException TerapistHasActiveAppointments(int terapistId, int appointmentCount)
        {
            return new BusinessRuleException(
                "TERAPIST_HAS_ACTIVE_APPOINTMENTS",
                $"Terapist silinemez: {appointmentCount} adet aktif randevusu bulunmaktadır. Önce randevuları iptal ediniz.",
                $"Terapist ID: {terapistId}, Aktif randevu sayısı: {appointmentCount}"
            );
        }
    }
