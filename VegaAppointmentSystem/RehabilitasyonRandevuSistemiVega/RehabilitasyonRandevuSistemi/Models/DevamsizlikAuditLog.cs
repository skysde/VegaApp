using RehabilitasyonRandevuSistemi.Models.Base;
using RehabilitasyonRandevuSistemi.Models.Enums;

namespace RehabilitasyonRandevuSistemi.Models;

/// <summary>
/// 📝 Devamsızlık audit log modeli
/// </summary>
public class DevamsizlikAuditLog : AuditableEntity
{
    /// <summary>
    /// Devamsızlık kaydı ID'si
    /// </summary>
    public int DevamsizlikId { get; set; }

    /// <summary>
    /// Devamsızlık tipi
    /// </summary>
    public DevamsizlikTipi Tip { get; set; }

    /// <summary>
    /// İşlem türü (Create, Update, Delete)
    /// </summary>
    public string IslemTuru { get; set; } = string.Empty;

    /// <summary>
    /// Eski değerler (JSON format)
    /// </summary>
    public string? EskiDegerler { get; set; }

    /// <summary>
    /// Yeni değerler (JSON format)
    /// </summary>
    public string? YeniDegerler { get; set; }

    /// <summary>
    /// Değişiklik açıklaması
    /// </summary>
    public string? Aciklama { get; set; }

    /// <summary>
    /// IP adresi
    /// </summary>
    public string? IpAdresi { get; set; }

    /// <summary>
    /// User agent
    /// </summary>
    public string? UserAgent { get; set; }

    /// <summary>
    /// İşlem detayları (JSON format)
    /// </summary>
    public string? IslemDetaylari { get; set; }

    /// <summary>
    /// İşlem sonucu (Success, Failed, Warning)
    /// </summary>
    public string IslemSonucu { get; set; } = "Success";

    /// <summary>
    /// Hata mesajı (varsa)
    /// </summary>
    public string? HataMesaji { get; set; }

    /// <summary>
    /// İşlem süresi (milisaniye)
    /// </summary>
    public long? IslemSuresi { get; set; }
}

/// <summary>
/// 📊 Audit log istatistikleri
/// </summary>
public class DevamsizlikAuditIstatistik
{
    /// <summary>
    /// Toplam işlem sayısı
    /// </summary>
    public int ToplamIslem { get; set; }

    /// <summary>
    /// Başarılı işlem sayısı
    /// </summary>
    public int BasariliIslem { get; set; }

    /// <summary>
    /// Başarısız işlem sayısı
    /// </summary>
    public int BasarisizIslem { get; set; }

    /// <summary>
    /// Uyarılı işlem sayısı
    /// </summary>
    public int UyariliIslem { get; set; }

    /// <summary>
    /// En aktif kullanıcı
    /// </summary>
    public string EnAktifKullanici { get; set; } = string.Empty;

    /// <summary>
    /// En çok işlem yapılan gün
    /// </summary>
    public DateTime EnAktifGun { get; set; }

    /// <summary>
    /// Ortalama işlem süresi
    /// </summary>
    public double OrtalamaIslemSuresi { get; set; }

    /// <summary>
    /// Son işlem tarihi
    /// </summary>
    public DateTime? SonIslemTarihi { get; set; }
}
