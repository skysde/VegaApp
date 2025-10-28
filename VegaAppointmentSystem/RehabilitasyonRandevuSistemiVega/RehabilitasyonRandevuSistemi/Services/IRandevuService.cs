using RehabilitasyonRandevuSistemi.Models;
using RehabilitasyonRandevuSistemi.Models.ViewModels;
using RehabilitasyonRandevuSistemi.Models.Enums;

namespace RehabilitasyonRandevuSistemi.Services;

/// <summary>
/// 📅 Randevu işlemleri için servis interface'i
/// </summary>
public interface IRandevuService
{
    #region 📋 Listeleme İşlemleri
    

    
    /// <summary>
    /// 📅 Günlük terapist bazlı randevuları getirir
    /// </summary>
    Task<GunlukTakvimViewModel> GetGunlukTakvimAsync(DateTime tarih, int? kullaniciId = null, string? kullaniciRolu = null);

    /// <summary>
    /// 📅 Günlük anasayfa verilerini getirir
    /// </summary>
    Task<GunlukTakvimViewModel> GetGunlukAnasayfaAsync(DateTime tarih, int? kullaniciId = null, string? kullaniciRolu = null);
    

    
    /// <summary>
    /// 📋 Randevu listesini getirir (sayfalama ile)
    /// </summary>
    Task<(List<Randevu> randevular, int toplamSayfa)> GetRandevularAsync(int sayfa = 1, int sayfaBoyutu = 10, int? kullaniciId = null, string? kullaniciRolu = null);
    
    /// <summary>
    /// 📋 Tüm randevuları getirir
    /// </summary>
    Task<List<Randevu>> GetAllAsync();
    
    /// <summary>
    /// 🔍 Randevu detayını getirir
    /// </summary>
    Task<Randevu?> GetRandevuByIdAsync(int id, int? kullaniciId = null, string? kullaniciRolu = null);
    
    /// <summary>
    /// 📊 Dashboard özet bilgilerini getirir
    /// </summary>
    Task<DashboardOzetViewModel> GetDashboardOzetAsync(DateTime haftaBaslangici, DateTime haftaBitisi, int? kullaniciId = null, string? kullaniciRolu = null);
    
    #endregion
    
    #region ✏️ CRUD İşlemleri
    
    /// <summary>
    /// ➕ Yeni randevu oluşturur
    /// </summary>
    Task<(bool basarili, string mesaj, int? randevuId)> CreateRandevuAsync(RandevuViewModel model, int olusturanKullaniciId);
    
    /// <summary>
    /// ⚡ Hızlı randevu oluşturur (takvimden)
    /// </summary>
    Task<(bool basarili, string mesaj, int? randevuId)> CreateHizliRandevuAsync(DateTime baslangic, int sure, int danisanId, int terapistId, string uzmanlikAlani, decimal? ucret, string? not, int olusturanKullaniciId);
    
    /// <summary>
    /// ✏️ Randevu günceller
    /// </summary>
    Task<(bool basarili, string mesaj)> UpdateRandevuAsync(int id, RandevuViewModel model, int guncelleyenKullaniciId);
    
    /// <summary>
    /// 📝 Randevu durumu günceller
    /// </summary>
    Task<(bool basarili, string mesaj)> UpdateRandevuDurumuAsync(int id, RandevuDurumu yeniDurum, int guncelleyenKullaniciId);
    
    /// <summary>
    /// 🗑️ Randevu siler (soft delete)
    /// </summary>
    Task<(bool basarili, string mesaj)> DeleteRandevuAsync(int id, int silenKullaniciId);
    
    #endregion
    
    #region 🔍 Yardımcı Metodlar
    
    /// <summary>
    /// ⚠️ Randevu çakışması kontrol eder
    /// </summary>
    Task<(bool cakisiyor, List<Randevu> cakisanRandevular)> CheckCakismaAsync(int terapistId, DateTime baslangic, DateTime bitis, int? haricTutulacakRandevuId = null);
    
    /// <summary>
    /// ⚠️ Danışan çakışması kontrol eder
    /// </summary>
    Task<(bool cakisiyor, List<Randevu> cakisanRandevular)> CheckDanisanCakismaAsync(int danisanId, DateTime baslangic, DateTime bitis, int? haricTutulacakRandevuId = null);
    
    /// <summary>
    /// ⚠️ Kapsamlı çakışma kontrolü - Hem terapist hem danışan bazlı
    /// </summary>
    Task<(bool cakisiyor, List<Randevu> cakisanRandevular, string cakismaTuru)> CheckKapsamliCakismaAsync(int danisanId, int terapistId, DateTime baslangic, DateTime bitis, int? haricTutulacakRandevuId = null);
    
    /// <summary>
    /// 🕐 Müsait saatleri getirir
    /// </summary>
    Task<List<TimeSpan>> GetMusaitSaatlerAsync(int terapistId, DateTime tarih, int sure);
    
    #endregion

    #region 🔍 Randevu Türü Filtreleme

    /// <summary>
    /// Değerlendirme randevularını getirir
    /// </summary>
    Task<IEnumerable<Randevu>> GetDegerlendirmeRandevulariAsync();

    /// <summary>
    /// Devamlı takip randevularını getirir
    /// </summary>
    Task<IEnumerable<Randevu>> GetDevamliTakipRandevulariAsync();

    /// <summary>
    /// Randevu türüne göre randevuları getirir
    /// </summary>
    Task<IEnumerable<Randevu>> GetRandevularByTuruAsync(RandevuTuru randevuTuru);

    /// <summary>
    /// Randevu türü istatistiklerini getirir
    /// </summary>
    Task<object> GetRandevuTuruIstatistikleriAsync();

    #endregion
} 