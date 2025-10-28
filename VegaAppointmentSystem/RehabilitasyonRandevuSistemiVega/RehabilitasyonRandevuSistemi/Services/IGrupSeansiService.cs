using RehabilitasyonRandevuSistemi.Models.ViewModels;

namespace RehabilitasyonRandevuSistemi.Services;

/// <summary>
/// 👥 Grup seansı işlemleri için servis interface'i
/// </summary>
public interface IGrupSeansiService
{
    #region 🏗️ Grup Seansı CRUD İşlemleri
    
    /// <summary>
    /// ➕ Yeni grup seansı oluşturur
    /// </summary>
    Task<(bool basarili, string mesaj, int? randevuId)> CreateGrupSeansiAsync(GrupSeansiViewModel model, int olusturanKullaniciId);
    
    /// <summary>
    /// ✏️ Grup seansı günceller
    /// </summary>
    Task<(bool basarili, string mesaj)> UpdateGrupSeansiAsync(int randevuId, GrupSeansiViewModel model, int guncelleyenKullaniciId);
    
    
    /// <summary>
    /// 🗑️ Grup seansı siler (soft delete)
    /// </summary>
    Task<(bool basarili, string mesaj)> DeleteGrupSeansiAsync(int randevuId, int silenKullaniciId);
    
    #endregion
    
    #region 👥 Katılımcı Yönetimi
    
    /// <summary>
    /// ➕ Grup seansına katılımcı ekler
    /// </summary>
    Task<(bool basarili, string mesaj)> AddKatilimciAsync(int randevuId, int danisanId, decimal ucret, int ekleyenKullaniciId);
    
    /// <summary>
    /// ➖ Grup seansından katılımcı çıkarır
    /// </summary>
    Task<(bool basarili, string mesaj)> RemoveKatilimciAsync(int katilimciId, int silenKullaniciId);
    
    /// <summary>
    /// 💰 Katılımcı ücretini günceller
    /// </summary>
    Task<(bool basarili, string mesaj)> UpdateKatilimciUcretAsync(int katilimciId, decimal yeniUcret, bool odemeAlindi, int guncelleyenKullaniciId);
    
    /// <summary>
    /// ✅ Katılımcı katılım durumunu günceller
    /// </summary>
    Task<(bool basarili, string mesaj)> UpdateKatilimciKatilimDurumuAsync(int katilimciId, bool katildiMi, string? not, int guncelleyenKullaniciId);
    
    /// <summary>
    /// 📋 Grup seansı katılımcılarını getirir
    /// </summary>
    Task<List<GrupSeansiKatilimciViewModel>> GetKatilimcilarAsync(int randevuId);
    
    #endregion
    
    #region 📊 İstatistik ve Bilgi Metodları
    
    /// <summary>
    /// 💰 Grup seansı toplam ücretini getirir
    /// </summary>
    Task<decimal> GetToplamUcretAsync(int randevuId);
    
    /// <summary>
    /// 👥 Grup seansı katılımcı sayısını getirir
    /// </summary>
    Task<int> GetKatilimciSayisiAsync(int randevuId);
    
    /// <summary>
    /// 🔍 Grup seansı kapasitesi dolu mu kontrol eder
    /// </summary>
    Task<bool> IsKapasiteDoluAsync(int randevuId);
    
    /// <summary>
    /// 📊 Grup seansı özet bilgilerini getirir
    /// </summary>
    Task<GrupSeansiOzetViewModel> GetGrupSeansiOzetAsync(int randevuId);
    
    #endregion
    
    #region 🔍 Business Rules ve Validasyon
    
    /// <summary>
    /// ⚠️ Katılımcı eklenebilir mi kontrol eder
    /// </summary>
    Task<(bool eklenebilir, string mesaj)> CanAddKatilimciAsync(int randevuId, int danisanId);
    
    /// <summary>
    /// ⚠️ Danışan çakışma kontrolü yapar
    /// </summary>
    Task<(bool cakisiyor, string mesaj)> CheckDanisanCakismasiAsync(int danisanId, DateTime baslangic, DateTime bitis, int? haricTutulacakRandevuId = null);
    
    /// <summary>
    /// ⚠️ Kapasite kontrolü yapar
    /// </summary>
    Task<(bool kapasiteMusait, string mesaj)> CheckKapasiteAsync(int randevuId);
    
    /// <summary>
    /// 💰 Mevcut grup seansı ücret tutarlılığını kontrol eder
    /// </summary>
    Task<(bool tutarli, string mesaj, decimal grupUcret, decimal katilimciUcretToplami)> ValidateMevcutGrupSeansiUcretAsync(int randevuId);
    
    #endregion
}

/// <summary>
/// 📊 Grup seansı özet bilgileri için ViewModel
/// </summary>
public class GrupSeansiOzetViewModel
{
    public int RandevuId { get; set; }
    public string TerapistAdi { get; set; } = string.Empty;
    public string UzmanlikAlani { get; set; } = string.Empty;
    public DateTime Baslangic { get; set; }
    public DateTime Bitis { get; set; }
    public int MaksimumKatilimci { get; set; }
    public int MevcutKatilimci { get; set; }
    public decimal ToplamUcret { get; set; }
    public decimal ToplamOdenen { get; set; }
    public decimal ToplamBorc { get; set; }
    public decimal KapasiteDolulukOrani { get; set; }
    public string KapasiteDurumu { get; set; } = string.Empty;
    public string OdemeDurumu { get; set; } = string.Empty;
    public bool IsKapasiteDolu { get; set; }
    public bool IsOdemeTamamlandi { get; set; }
}
