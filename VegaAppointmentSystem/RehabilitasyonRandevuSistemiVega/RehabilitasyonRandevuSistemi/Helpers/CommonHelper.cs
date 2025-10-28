using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace RehabilitasyonRandevuSistemi.Helpers;

/// <summary>
/// 🔧 Ortak yardımcı fonksiyonlar
/// </summary>
public static class CommonHelper
{
    /// <summary>
    /// 🔐 Şifre hash'leme
    /// </summary>
    public static string HashPassword(string password)
    {
        return BCrypt.Net.BCrypt.HashPassword(password);
    }

    /// <summary>
    /// 🔐 Şifre doğrulama
    /// </summary>
    public static bool VerifyPassword(string password, string hashedPassword)
    {
        return BCrypt.Net.BCrypt.Verify(password, hashedPassword);
    }

    /// <summary>
    /// 📧 Email formatı kontrolü
    /// </summary>
    public static bool IsValidEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return false;

        try
        {
            var addr = new System.Net.Mail.MailAddress(email);
            return addr.Address == email;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// 📱 Telefon numarası formatı kontrolü
    /// </summary>
    public static bool IsValidPhone(string phone)
    {
        if (string.IsNullOrWhiteSpace(phone))
            return false;

        // Türkiye telefon numarası formatı: 5XX XXX XX XX
        var pattern = @"^5[0-9]{2}[0-9]{3}[0-9]{2}[0-9]{2}$";
        return Regex.IsMatch(phone.Replace(" ", "").Replace("-", "").Replace("(", "").Replace(")", ""), pattern);
    }

    /// <summary>
    /// 📱 Telefon numarasını formatla
    /// </summary>
    public static string FormatPhone(string phone)
    {
        if (string.IsNullOrWhiteSpace(phone))
            return string.Empty;

        var cleanPhone = phone.Replace(" ", "").Replace("-", "").Replace("(", "").Replace(")", "");
        
        if (cleanPhone.Length == 10 && cleanPhone.StartsWith("5"))
        {
            return $"{cleanPhone.Substring(0, 3)} {cleanPhone.Substring(3, 3)} {cleanPhone.Substring(6, 2)} {cleanPhone.Substring(8, 2)}";
        }

        return phone;
    }

    /// <summary>
    /// 🆔 TC Kimlik No kontrolü
    /// </summary>
    public static bool IsValidTcKimlik(string tcKimlik)
    {
        if (string.IsNullOrWhiteSpace(tcKimlik) || tcKimlik.Length != 11)
            return false;

        if (!tcKimlik.All(char.IsDigit))
            return false;

        // TC Kimlik algoritması kontrolü
        var digits = tcKimlik.Select(x => int.Parse(x.ToString())).ToArray();
        
        // İlk hane 0 olamaz
        if (digits[0] == 0)
            return false;

        // 1, 3, 5, 7, 9. hanelerin toplamının 7 katından, 2, 4, 6, 8. hanelerin toplamı çıkartıldığında, elde edilen sonucun 10'a bölümünden kalan, 10. haneyi vermelidir.
        var oddSum = digits[0] + digits[2] + digits[4] + digits[6] + digits[8];
        var evenSum = digits[1] + digits[3] + digits[5] + digits[7];
        var digit10 = ((oddSum * 7) - evenSum) % 10;
        
        if (digit10 != digits[9])
            return false;

        // İlk 10 hanenin toplamının birler basamağı 11. haneyi vermelidir.
        var sum = digits.Take(10).Sum();
        var digit11 = sum % 10;
        
        return digit11 == digits[10];
    }

    /// <summary>
    /// 💰 Para formatı
    /// </summary>
    public static string FormatCurrency(decimal amount)
    {
        return amount.ToString("C2", new CultureInfo("tr-TR"));
    }

    /// <summary>
    /// 📅 Tarih formatı
    /// </summary>
    public static string FormatDate(DateTime date)
    {
        return date.ToString("dd.MM.yyyy", new CultureInfo("tr-TR"));
    }

    /// <summary>
    /// ⏰ Tarih ve saat formatı
    /// </summary>
    public static string FormatDateTime(DateTime dateTime)
    {
        return dateTime.ToString("dd.MM.yyyy HH:mm", new CultureInfo("tr-TR"));
    }

    /// <summary>
    /// 🕐 Saat formatı
    /// </summary>
    public static string FormatTime(DateTime time)
    {
        return time.ToString("HH:mm", new CultureInfo("tr-TR"));
    }

    /// <summary>
    /// 📊 Dosya boyutu formatı
    /// </summary>
    public static string FormatFileSize(long bytes)
    {
        string[] sizes = { "B", "KB", "MB", "GB", "TB" };
        double len = bytes;
        int order = 0;
        
        while (len >= 1024 && order < sizes.Length - 1)
        {
            order++;
            len = len / 1024;
        }

        return $"{len:0.##} {sizes[order]}";
    }

    /// <summary>
    /// 🔤 Türkçe karakterleri normalize et
    /// </summary>
    public static string NormalizeTurkishCharacters(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return text;

        return text
            .Replace("ç", "c").Replace("Ç", "C")
            .Replace("ğ", "g").Replace("Ğ", "G")
            .Replace("ı", "i").Replace("I", "I")
            .Replace("ö", "o").Replace("Ö", "O")
            .Replace("ş", "s").Replace("Ş", "S")
            .Replace("ü", "u").Replace("Ü", "U");
    }

    /// <summary>
    /// 🔍 Slug oluştur
    /// </summary>
    public static string CreateSlug(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return string.Empty;

        // Türkçe karakterleri normalize et
        text = NormalizeTurkishCharacters(text);
        
        // Küçük harfe çevir
        text = text.ToLowerInvariant();
        
        // Alfanumerik olmayan karakterleri tire ile değiştir
        text = Regex.Replace(text, @"[^a-z0-9\s-]", "");
        
        // Birden fazla boşluk veya tireyi tek tireye çevir
        text = Regex.Replace(text, @"[-\s]+", "-");
        
        // Başındaki ve sonundaki tireleri kaldır
        return text.Trim('-');
    }

    /// <summary>
    /// 🎲 Rastgele string oluştur
    /// </summary>
    public static string GenerateRandomString(int length = 8)
    {
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
        var random = new Random();
        return new string(Enumerable.Repeat(chars, length)
            .Select(s => s[random.Next(s.Length)]).ToArray());
    }

    /// <summary>
    /// 🔐 Güvenli rastgele string oluştur
    /// </summary>
    public static string GenerateSecureRandomString(int length = 32)
    {
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
        var randomBytes = new byte[length];
        using (var rng = RandomNumberGenerator.Create())
        {
            rng.GetBytes(randomBytes);
        }
        
        var result = new char[length];
        for (int i = 0; i < length; i++)
        {
            result[i] = chars[randomBytes[i] % chars.Length];
        }
        
        return new string(result);
    }

    /// <summary>
    /// 📊 Yaş hesapla
    /// </summary>
    public static int CalculateAge(DateTime birthDate)
    {
        var today = DateTime.Today;
        var age = today.Year - birthDate.Year;
        
        if (birthDate.Date > today.AddYears(-age))
            age--;

        return age;
    }

    /// <summary>
    /// 📅 Haftanın gününü Türkçe olarak getir
    /// </summary>
    public static string GetTurkishDayOfWeek(DayOfWeek dayOfWeek)
    {
        return dayOfWeek switch
        {
            DayOfWeek.Monday => "Pazartesi",
            DayOfWeek.Tuesday => "Salı",
            DayOfWeek.Wednesday => "Çarşamba",
            DayOfWeek.Thursday => "Perşembe",
            DayOfWeek.Friday => "Cuma",
            DayOfWeek.Saturday => "Cumartesi",
            DayOfWeek.Sunday => "Pazar",
            _ => string.Empty
        };
    }

    /// <summary>
    /// 📅 Ay adını Türkçe olarak getir
    /// </summary>
    public static string GetTurkishMonthName(int month)
    {
        return month switch
        {
            1 => "Ocak",
            2 => "Şubat",
            3 => "Mart",
            4 => "Nisan",
            5 => "Mayıs",
            6 => "Haziran",
            7 => "Temmuz",
            8 => "Ağustos",
            9 => "Eylül",
            10 => "Ekim",
            11 => "Kasım",
            12 => "Aralık",
            _ => string.Empty
        };
    }

    /// <summary>
    /// ⏱️ Süreyi dakika cinsinden hesapla
    /// </summary>
    public static int CalculateDurationInMinutes(DateTime startTime, DateTime endTime)
    {
        return (int)(endTime - startTime).TotalMinutes;
    }

    /// <summary>
    /// ⏱️ Dakikayı saat:dakika formatına çevir
    /// </summary>
    public static string FormatDuration(int totalMinutes)
    {
        var hours = totalMinutes / 60;
        var minutes = totalMinutes % 60;
        
        if (hours > 0)
            return $"{hours}s {minutes}dk";
        
        return $"{minutes}dk";
    }

    /// <summary>
    /// 📊 Yüzde hesapla
    /// </summary>
    public static decimal CalculatePercentage(decimal value, decimal total)
    {
        if (total == 0)
            return 0;
        
        return Math.Round((value / total) * 100, 2);
    }

    /// <summary>
    /// 🔍 String içinde arama yap (case-insensitive)
    /// </summary>
    public static bool ContainsIgnoreCase(string source, string searchTerm)
    {
        if (string.IsNullOrEmpty(source) || string.IsNullOrEmpty(searchTerm))
            return false;

        return source.IndexOf(searchTerm, StringComparison.OrdinalIgnoreCase) >= 0;
    }

    /// <summary>
    /// 📝 Metni kısalt
    /// </summary>
    public static string TruncateText(string text, int maxLength, string suffix = "...")
    {
        if (string.IsNullOrEmpty(text) || text.Length <= maxLength)
            return text;

        return text.Substring(0, maxLength - suffix.Length) + suffix;
    }

    /// <summary>
    /// 🎨 HTML renk kodunu doğrula
    /// </summary>
    public static bool IsValidHexColor(string color)
    {
        if (string.IsNullOrWhiteSpace(color))
            return false;

        return Regex.IsMatch(color, "^#([A-Fa-f0-9]{6}|[A-Fa-f0-9]{3})$");
    }

    /// <summary>
    /// 🔗 URL doğrula
    /// </summary>
    public static bool IsValidUrl(string url)
    {
        if (string.IsNullOrWhiteSpace(url))
            return false;

        return Uri.TryCreate(url, UriKind.Absolute, out _);
    }
} 