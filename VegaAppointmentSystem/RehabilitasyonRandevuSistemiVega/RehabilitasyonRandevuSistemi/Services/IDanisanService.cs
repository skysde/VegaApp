using RehabilitasyonRandevuSistemi.Models.ViewModels;
using RehabilitasyonRandevuSistemi.Models.Common;

namespace RehabilitasyonRandevuSistemi.Services;

public interface IDanisanService
{
    Task<List<DanisanViewModel>> GetAllAsync();
    Task<DanisanViewModel?> GetByIdAsync(int id);
    Task<List<DanisanViewModel>> SearchAsync(string searchTerm);
    Task<PagedResult<DanisanViewModel>> GetPagedAsync(int page, int pageSize, string? searchTerm, int? danisanTipi, int userId, bool? aktifMi = null);
    Task<bool> AddAsync(DanisanViewModel model, int userId);
    Task<bool> UpdateAsync(int id, DanisanViewModel model, int userId);
    Task<ServiceResult> DeleteAsync(int id, int userId);
    
    // 🚪 Kurumdan Ayrılma İşlemleri
    Task<List<DanisanViewModel>> GetKurumdanAyrilanlarAsync();
    Task<bool> KurumdanAyrildiAsync(int id, string ayrilmaNedeni, DateTime? ayrilmaTarihi, int userId);
    Task<bool> TekrarAktifEtAsync(int id, int userId, string? tekrarAktifEtmeNedeni = null);


    // 🔍 Benzersizlik Kontrolleri
    Task<bool> IsTcKimlikNoUniqueAsync(string tcKimlikNo, int? excludeId = null);
    Task<bool> IsEmailUniqueAsync(string email, int? excludeId = null);
    Task<bool> IsTelefonUniqueAsync(string telefon, int? excludeId = null);
    Task<BenzersizlikKontrolSonucu> CheckUniquenessAsync(DanisanViewModel model, int? excludeId = null);

    // 👶 Yaş Sınırı Kontrolleri
    bool IsValidAge(DateTime? dogumTarihi);
    int CalculateAge(DateTime? dogumTarihi);
    Task<BenzersizlikKontrolSonucu> CheckAgeRestrictionAsync(DanisanViewModel model);
} 