using FluentValidation;
using RehabilitasyonRandevuSistemi.Models.ViewModels;
using RehabilitasyonRandevuSistemi.Models.Enums;

namespace RehabilitasyonRandevuSistemi.Validators;

/// <summary>
/// 📚 Ev ödevi ViewModel için FluentValidation kuralları
/// </summary>
public class EvOdeviViewModelValidator : AbstractValidator<EvOdeviViewModel>
{
    public EvOdeviViewModelValidator()
    {
        // Terapist seçimi
        RuleFor(x => x.TerapistId)
            .GreaterThan(0)
            .WithMessage("Geçerli bir terapist seçilmelidir.");

        // Danışan seçimi
        RuleFor(x => x.DanisanId)
            .GreaterThan(0)
            .WithMessage("Geçerli bir danışan seçilmelidir.");

        // Ödev başlığı
        RuleFor(x => x.Baslik)
            .NotEmpty()
            .WithMessage("Ödev başlığı boş olamaz.")
            .MaximumLength(200)
            .WithMessage("Ödev başlığı en fazla 200 karakter olabilir.")
            .Matches(@"^[a-zA-ZçÇğĞıİöÖşŞüÜ0-9\s\-.,!?()]+$")
            .WithMessage("Ödev başlığı sadece harf, rakam ve temel noktalama işaretleri içerebilir.");

        // Ödev açıklaması
        RuleFor(x => x.Aciklama)
            .NotEmpty()
            .WithMessage("Ödev açıklaması boş olamaz.")
            .MaximumLength(2000)
            .WithMessage("Ödev açıklaması en fazla 2000 karakter olabilir.")
            .MinimumLength(10)
            .WithMessage("Ödev açıklaması en az 10 karakter olmalıdır.");

        // Veriliş tarihi
        RuleFor(x => x.VerilisTarihi)
            .NotEmpty()
            .WithMessage("Veriliş tarihi boş olamaz.")
            .LessThanOrEqualTo(DateTime.Today.AddDays(1))
            .WithMessage("Veriliş tarihi gelecekte olamaz.");

        // Teslim tarihi (opsiyonel)
        RuleFor(x => x.TeslimTarihi)
            .GreaterThan(x => x.VerilisTarihi)
            .When(x => x.TeslimTarihi.HasValue)
            .WithMessage("Teslim tarihi veriliş tarihinden sonra olmalıdır.");

        // Durum
        RuleFor(x => x.Durum)
            .IsInEnum()
            .WithMessage("Geçerli bir durum seçilmelidir.");

        // Dosya boyutu kontrolü (eğer dosya yükleniyorsa)
        RuleFor(x => x.OdevDosyalari)
            .Must(BeValidFileSize)
            .When(x => x.OdevDosyalari != null && x.OdevDosyalari.Any())
            .WithMessage("Dosya boyutu 500MB'dan küçük olmalıdır.");

        // Dosya türü kontrolü (eğer dosya yükleniyorsa)
        RuleFor(x => x.OdevDosyalari)
            .Must(BeValidFileType)
            .When(x => x.OdevDosyalari != null && x.OdevDosyalari.Any())
            .WithMessage("Desteklenen dosya türleri: PDF, JPG, JPEG, PNG, DOC, DOCX, XLS, XLSX, PPT, PPTX, TXT, ZIP, RAR, MP4, AVI, MOV, MP3, WAV, OGG, GIF, BMP, TIFF, SVG.");

        // Terapist notu
        RuleFor(x => x.TerapistNotu)
            .MaximumLength(1000)
            .WithMessage("Terapist notu en fazla 1000 karakter olabilir.")
            .When(x => !string.IsNullOrEmpty(x.TerapistNotu));

        // Değerlendirme
        RuleFor(x => x.Degerlendirme)
            .InclusiveBetween(1, 5)
            .WithMessage("Değerlendirme 1-5 arasında olmalıdır.")
            .When(x => x.Degerlendirme.HasValue);
    }

    /// <summary>
    /// Dosya boyutu kontrolü
    /// </summary>
    private static bool BeValidFileSize(List<IFormFile>? files)
    {
        if (files == null || !files.Any()) return true;
        return files.All(file => file.Length <= 500 * 1024 * 1024); // 500MB
    }

    /// <summary>
    /// Dosya türü kontrolü
    /// </summary>
    private static bool BeValidFileType(List<IFormFile>? files)
    {
        if (files == null || !files.Any()) return true;
        
        var allowedExtensions = new[] { 
            ".pdf", ".jpg", ".jpeg", ".png", ".doc", ".docx", ".xls", ".xlsx", 
            ".ppt", ".pptx", ".txt", ".zip", ".rar", ".mp4", ".avi", ".mov", 
            ".mp3", ".wav", ".ogg", ".gif", ".bmp", ".tiff", ".svg" 
        };
        
        return files.All(file =>
        {
            var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();
            return allowedExtensions.Contains(fileExtension);
        });
    }
}
