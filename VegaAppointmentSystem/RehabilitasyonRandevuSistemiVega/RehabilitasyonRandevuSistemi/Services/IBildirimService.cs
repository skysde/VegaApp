using RehabilitasyonRandevuSistemi.Models;
using RehabilitasyonRandevuSistemi.Models.Enums;

namespace RehabilitasyonRandevuSistemi.Services;

/// <summary>
/// 🔔 Bildirim Service Interface - Real-time bildirim sistemi için
/// </summary>
public interface IBildirimService
{
    // 📝 Temel CRUD işlemleri
    Task<Bildirim> OlusturAsync(BildirimOlusturDto dto);
    Task<List<Bildirim>> GetKullaniciBildirimleriAsync(int kullaniciId, int skip = 0, int take = 20);
    Task<List<Bildirim>> GetOkunmamislarAsync(int kullaniciId);
    Task<int> GetOkunmamisSayiAsync(int kullaniciId);
    Task OkunduOlarakIsaretleAsync(int bildirimId, int kullaniciId);
    Task TumunuOkunduIsaretleAsync(int kullaniciId);
    Task SilAsync(int bildirimId, int kullaniciId);
    
    // 🎯 Role-based bildirim gönderme
    Task RoleGoreGonderAsync(string rolAdi, BildirimOlusturDto dto);
    Task TumKullanicilaragGonderAsync(BildirimOlusturDto dto);
    
    // 🔔 Özel bildirim tipleri
    Task DevamsizlikBildirimiGonderAsync(int devamsizlikId, DevamsizlikTipi tip);
    Task RandevuBildirimiGonderAsync(int randevuId, RandevuBildirimTipi bildirimTip);
    Task OdemeBildirimiGonderAsync(int odemeId, OdemeBildirimTipi bildirimTip);
    Task IzinBildirimiGonderAsync(int izinId, IzinBildirimTipi bildirimTip);
    
    // ⚙️ Bildirim ayarları
    Task<BildirimAyarlari> GetBildirimAyarlariAsync(int kullaniciId);
    Task BildirimAyariniGuncelleAsync(int kullaniciId, string ayarTipi, bool aktif);
    Task BildirimAyarlariniKaydetAsync(BildirimAyarlari ayarlar);
    
    // 📊 İstatistikler
    Task<BildirimIstatistikleri> GetIstatistiklerAsync(int kullaniciId);
    Task<List<Bildirim>> GetSonBildirimlerAsync(int kullaniciId, int adet = 10);
    
    // 🧹 Temizlik işlemleri
    Task EskiBildirimleriTemizleAsync(int gunSayisi = 30);
    Task KullaniciBildirimleriniTemizleAsync(int kullaniciId);
}

/// <summary>
/// 📝 Bildirim oluşturma DTO'su
/// </summary>
public class BildirimOlusturDto
{
    public int AliciKullaniciId { get; set; }
    public string Baslik { get; set; } = string.Empty;
    public string Mesaj { get; set; } = string.Empty;
    public BildirimTipi Tip { get; set; }
    public BildirimOnceligi Oncelik { get; set; } = BildirimOnceligi.Normal;
    public string? IlgiliEntityTipi { get; set; }
    public int? IlgiliEntityId { get; set; }
    public string? ActionUrl { get; set; }
    public string? IconClass { get; set; }
    public string? RenkKodu { get; set; }
    public string? EkstraVeriler { get; set; }
    public int? OlusturanKullaniciId { get; set; }
}

/// <summary>
/// 📊 Bildirim istatistikleri
/// </summary>
public class BildirimIstatistikleri
{
    public int ToplamBildirim { get; set; }
    public int OkunmamisBildirim { get; set; }
    public int OkunmusBildirim { get; set; }
    public int BugunGelenBildirim { get; set; }
    public int BuHaftaGelenBildirim { get; set; }
    public int BuAyGelenBildirim { get; set; }
    public Dictionary<BildirimTipi, int> TipBazliSayilar { get; set; } = new();
    public Dictionary<BildirimOnceligi, int> OncelikBazliSayilar { get; set; } = new();
}

/// <summary>
/// 🔔 Randevu bildirim tipleri
/// </summary>
public enum RandevuBildirimTipi
{
    Olusturuldu = 1,
    Guncellendi = 2,
    IptalEdildi = 3
}

/// <summary>
/// 💰 Ödeme bildirim tipleri
/// </summary>
public enum OdemeBildirimTipi
{
    Alindi = 1
}

/// <summary>
/// 🏖️ İzin bildirim tipleri
/// </summary>
public enum IzinBildirimTipi
{
    TalepEdildi = 1
}
