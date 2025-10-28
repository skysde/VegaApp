using RehabilitasyonRandevuSistemi.Models.ViewModels;
using RehabilitasyonRandevuSistemi.Models.Common;

namespace RehabilitasyonRandevuSistemi.Services;

public interface ITerapistService
{
    Task<List<TerapistViewModel>> GetAllAsync();
    Task<TerapistViewModel?> GetByIdAsync(int id);
    Task<bool> AddAsync(TerapistViewModel model, int userId);
    Task<bool> UpdateAsync(int id, TerapistViewModel model, int userId);
    Task<ServiceResult> DeleteAsync(int id, int userId);
    
    // 🚪 Kurumdan Ayrılma İşlemleri
    Task<List<TerapistViewModel>> GetKurumdanAyrilanlarAsync();
    Task<bool> KurumdanAyrildiAsync(int id, string ayrilmaNedeni, DateTime? ayrilmaTarihi, int userId, string? ayrilmaDetayi = null);
    Task<bool> TekrarAktifEtAsync(int id, int userId, string? tekrarAktifEtmeNedeni = null);
} 