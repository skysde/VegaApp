using RehabilitasyonRandevuSistemi.Models;
using RehabilitasyonRandevuSistemi.Models.ViewModels;
using RehabilitasyonRandevuSistemi.Models.Enums;

namespace RehabilitasyonRandevuSistemi.Services;

/// <summary>
/// 📚 Ev ödevleri için service interface
/// </summary>
public interface IEvOdeviService
{
    /// <summary>
    /// Tüm ev ödevlerini getir
    /// </summary>
    Task<IEnumerable<EvOdevi>> TumOdevleriGetirAsync();

    /// <summary>
    /// Aktif ev ödevlerini getir
    /// </summary>
    Task<IEnumerable<EvOdevi>> AktifOdevleriGetirAsync();

    /// <summary>
    /// ID'ye göre ev ödevi getir
    /// </summary>
    Task<EvOdevi?> OdevGetirAsync(int id);

    /// <summary>
    /// Terapist ID'sine göre ev ödevlerini getir
    /// </summary>
    Task<IEnumerable<EvOdevi>> TerapistOdevleriniGetirAsync(int terapistId);

    /// <summary>
    /// Danışan ID'sine göre ev ödevlerini getir
    /// </summary>
    Task<IEnumerable<EvOdevi>> DanisanOdevleriniGetirAsync(int danisanId);

    /// <summary>
    /// Duruma göre ev ödevlerini getir
    /// </summary>
    Task<IEnumerable<EvOdevi>> DurumaGoreOdevleriGetirAsync(OdevDurumu durum);

    /// <summary>
    /// Tarih aralığına göre ev ödevlerini getir
    /// </summary>
    Task<IEnumerable<EvOdevi>> TarihAraliginaGoreOdevleriGetirAsync(DateTime baslangic, DateTime bitis);

    /// <summary>
    /// Yeni ev ödevi ekle
    /// </summary>
    Task<bool> OdevEkleAsync(EvOdeviViewModel viewModel, int kullaniciId);

    /// <summary>
    /// Ev ödevi güncelle
    /// </summary>
    Task<bool> OdevGuncelleAsync(EvOdeviViewModel viewModel, int kullaniciId);

    /// <summary>
    /// Ev ödevi sil (soft delete)
    /// </summary>
    Task<bool> OdevSilAsync(int id, int kullaniciId);

    /// <summary>
    /// Ev ödevi durumunu güncelle
    /// </summary>
    Task<bool> OdevDurumuGuncelleAsync(int id, OdevDurumu yeniDurum, int kullaniciId);

    /// <summary>
    /// Ev ödevi değerlendir
    /// </summary>
    Task<bool> OdevDegerlendirAsync(int id, string terapistNotu, int degerlendirme, int kullaniciId);

    /// <summary>
    /// Dosya yükle
    /// </summary>
    Task<List<string>> DosyalarYukleAsync(List<IFormFile> dosyalar, int odevId, int kullaniciId);
    Task<string?> DosyaYukleAsync(IFormFile dosya, int odevId, int kullaniciId);

    /// <summary>
    /// Dosya sil
    /// </summary>
    Task<bool> DosyaSilAsync(int odevId, int kullaniciId);

    /// <summary>
    /// Dosya indir
    /// </summary>
    Task<(byte[] dosya, string dosyaAdi, string contentType)?> DosyaIndirAsync(int odevId);

    /// <summary>
    /// İstatistikleri getir
    /// </summary>
    Task<object> IstatistikleriGetirAsync();

    /// <summary>
    /// Terapist istatistiklerini getir
    /// </summary>
    Task<object> TerapistIstatistikleriniGetirAsync(int terapistId);

    /// <summary>
    /// Danışan istatistiklerini getir
    /// </summary>
    Task<object> DanisanIstatistikleriniGetirAsync(int danisanId);

    /// <summary>
    /// ViewModel'e dönüştür
    /// </summary>
    EvOdeviViewModel ModelToViewModel(EvOdevi model);

    /// <summary>
    /// ViewModel'den modele dönüştür
    /// </summary>
    EvOdevi ViewModelToModel(EvOdeviViewModel viewModel);
}
