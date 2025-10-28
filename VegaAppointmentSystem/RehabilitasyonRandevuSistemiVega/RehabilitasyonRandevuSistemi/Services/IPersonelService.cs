using RehabilitasyonRandevuSistemi.Models;
using RehabilitasyonRandevuSistemi.Models.ViewModels;
using RehabilitasyonRandevuSistemi.Models.Common;

namespace RehabilitasyonRandevuSistemi.Services
{
    /// <summary>
    /// 🏢 Personel yönetimi için service interface
    /// </summary>
    public interface IPersonelService
    {
        // 📋 Temel CRUD İşlemleri
        Task<IEnumerable<PersonelViewModel>> GetAllAsync();
        Task<PersonelViewModel?> GetByIdAsync(int id);
        Task<bool> AddAsync(PersonelViewModel model, int userId);
        Task<bool> UpdateAsync(int id, PersonelViewModel model, int userId);
        Task<ServiceResult> DeleteAsync(int id, int userId);

        // 🔍 Arama ve Filtreleme
        Task<IEnumerable<PersonelViewModel>> SearchAsync(string searchTerm);
        Task<IEnumerable<PersonelViewModel>> GetByKategoriAsync(string kategori);
        Task<IEnumerable<PersonelViewModel>> GetByDepartmanAsync(string departman);
        Task<IEnumerable<PersonelViewModel>> GetAktifPersonelAsync();

        // 🚪 Kurumdan Ayrılma İşlemleri
        Task<IEnumerable<PersonelViewModel>> GetKurumdanAyrilanlarAsync();
        Task<bool> KurumdanAyrildiAsync(int id, string ayrilmaNedeni, DateTime? ayrilmaTarihi, int userId, string? ayrilmaDetayi = null);
        Task<bool> TekrarAktifEtAsync(int id, int userId, string? tekrarAktifEtmeNedeni = null);

        // 📊 İstatistikler
        Task<object> GetIstatistiklerAsync();
        Task<int> GetToplamPersonelSayisiAsync();
        Task<int> GetAktifPersonelSayisiAsync();
        Task<int> GetKurumdanAyrilanPersonelSayisiAsync();

        // 💰 Maaş İşlemleri
        Task<IEnumerable<PersonelMaas>> GetMaasGecmisiAsync(int personelId);
        Task<PersonelMaas> MaasEkleAsync(int personelId, decimal maasTutari, DateTime maasTarihi, string maasDonemi, string odemeSekli);
        Task<decimal> GetToplamMaasGideriAsync();
        Task<decimal> GetAylikMaasGideriAsync(int yil, int ay);

        // 📅 İzin İşlemleri
        Task<IEnumerable<PersonelIzin>> GetIzinGecmisiAsync(int personelId);
        Task<PersonelIzin> IzinEkleAsync(int personelId, DateTime baslangicTarihi, DateTime bitisTarihi, string izinTuru, string nedeni);
        Task<bool> IzinOnaylaAsync(int izinId, int onaylayanKullaniciId);
        Task<bool> IzinReddetAsync(int izinId, string redNedeni);
        Task<IEnumerable<PersonelIzin>> GetBekleyenIzinlerAsync();

        // ⏰ Devamsızlık İşlemleri
        Task<IEnumerable<PersonelDevamsizlik>> GetDevamsizlikGecmisiAsync(int personelId);
        Task<PersonelDevamsizlik> DevamsizlikEkleAsync(int personelId, DateTime tarih, string devamsizlikTuru, string nedeni, bool mazeretliMi);
        Task<int> GetToplamDevamsizlikSayisiAsync(int personelId);
        Task<int> GetToplamGecikmeSayisiAsync(int personelId);

        // 📸 Fotoğraf İşlemleri
        Task<bool> FotoYukleAsync(int personelId, string fotoPath);
        Task<bool> FotoSilAsync(int personelId);

        // 🔄 Model Dönüşümleri
        PersonelViewModel ToViewModel(Personel entity);
        Personel ToEntity(PersonelViewModel model);
    }
}
