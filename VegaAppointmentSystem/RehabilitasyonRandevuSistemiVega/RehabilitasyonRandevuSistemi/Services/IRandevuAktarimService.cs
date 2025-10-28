using RehabilitasyonRandevuSistemi.Models.ViewModels;

namespace RehabilitasyonRandevuSistemi.Services;

/// <summary>
/// 🔄 Randevu aktarım işlemleri için servis interface'i
/// </summary>
public interface IRandevuAktarimService
{
    /// <summary>
    /// İzinli terapistin aktarılabilir randevularını getir
    /// </summary>
    Task<List<RandevuAktarimDto>> GetAktarilabilirRandevularAsync(int terapistId, DateTime baslangic, DateTime bitis);

    /// <summary>
    /// Terapistin belirli tarih aralığında müsait olup olmadığını kontrol et
    /// </summary>
    Task<bool> CheckTerapistMusaitlikAsync(int terapistId, DateTime baslangic, DateTime bitis);

    /// <summary>
    /// Tek randevuyu başka terapiste aktar
    /// </summary>
    Task<bool> AktarRandevuAsync(int randevuId, int yeniTerapistId, int aktaranKullaniciId);

    /// <summary>
    /// Toplu randevu aktarımı
    /// </summary>
    Task<bool> TopluAktarAsync(List<RandevuAktarimDto> aktarimlar, int aktaranKullaniciId);

    /// <summary>
    /// Aktarım geçmişini getir
    /// </summary>
    Task<List<RandevuAktarimLogDto>> GetAktarimGecmisiAsync(int? terapistId = null, DateTime? baslangic = null, DateTime? bitis = null);
}
