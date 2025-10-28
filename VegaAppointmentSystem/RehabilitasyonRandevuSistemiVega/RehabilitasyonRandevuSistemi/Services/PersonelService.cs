using Microsoft.EntityFrameworkCore;
using RehabilitasyonRandevuSistemi.Data;
using RehabilitasyonRandevuSistemi.Models;
using RehabilitasyonRandevuSistemi.Models.ViewModels;
using RehabilitasyonRandevuSistemi.Models.Enums;
using RehabilitasyonRandevuSistemi.Models.Common;
using RehabilitasyonRandevuSistemi.Exceptions;
using System.Security.Claims;
using AutoMapper;

namespace RehabilitasyonRandevuSistemi.Services
{
    /// <summary>
    /// 🏢 Personel yönetimi için service implementasyonu
    /// </summary>
    public class PersonelService : IPersonelService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<PersonelService> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILoggerFactory _loggerFactory;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ITransactionService _transactionService;
        private readonly ICacheKeyService _cacheKeyService;
        private readonly AyrilmaGecmisiService _ayrilmaGecmisiService;

        public PersonelService(ApplicationDbContext context, ILogger<PersonelService> logger, IHttpContextAccessor httpContextAccessor, ILoggerFactory loggerFactory, IUnitOfWork unitOfWork, IMapper mapper, ICacheService cacheService, ITransactionService transactionService, ICacheKeyService cacheKeyService)
        {
            _context = context;
            _logger = logger;
            _httpContextAccessor = httpContextAccessor;
            _loggerFactory = loggerFactory;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _transactionService = transactionService;
            _cacheKeyService = cacheKeyService;
            _ayrilmaGecmisiService = new AyrilmaGecmisiService(_context, loggerFactory.CreateLogger<AyrilmaGecmisiService>());
        }

        #region 📋 Temel CRUD İşlemleri

        public async Task<IEnumerable<PersonelViewModel>> GetAllAsync()
        {
            try
            {
                var personeller = await _context.Personeller
                    .Include(p => p.OlusturanKullanici)
                    .Include(p => p.GuncelleyenKullanici)
                    .OrderBy(p => p.Ad)
                    .ThenBy(p => p.Soyad)
                    .ToListAsync();

                return personeller.Select(ToViewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Personel listesi alınırken hata oluştu");
                throw;
            }
        }

        public async Task<PersonelViewModel?> GetByIdAsync(int id)
        {
            try
            {
                var personel = await _context.Personeller
                    .Include(p => p.OlusturanKullanici)
                    .Include(p => p.GuncelleyenKullanici)
                    .FirstOrDefaultAsync(p => p.Id == id);

                return personel != null ? ToViewModel(personel) : null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Personel detayı alınırken hata oluştu. ID: {Id}", id);
                throw;
            }
        }

        public async Task<bool> AddAsync(PersonelViewModel model, int userId)
        {
            return await _transactionService.ExecuteInTransactionWithRollbackAsync<int>(
                async () =>
                {
                    // ✅ Benzersizlik kontrolü
                    var uniquenessResult = await CheckUniquenessAsync(model);
                    if (!uniquenessResult.Basarili)
                    {
                        _logger.LogWarning("Personel eklenemedi - benzersizlik hatası. Hatalar: {Hatalar}", 
                            string.Join(", ", uniquenessResult.Hatalar));
                        throw new BusinessRuleException($"Benzersizlik hatası: {string.Join(", ", uniquenessResult.Hatalar)}", "BENZERSIZLIK_HATASI", $"Benzersizlik hatası: {string.Join(", ", uniquenessResult.Hatalar)}");
                    }

                    // ✅ AutoMapper kullanarak entity oluşturma
                    var entity = _mapper.Map<Personel>(model);
                    
                    // Ek alanları manuel set etme
                    entity.AktifMi = true;
                    entity.KurumdanAyrildiMi = false;
                    entity.OlusturanKullaniciId = userId;
                    entity.OlusturmaTarihi = DateTime.Now;

                    await _unitOfWork.Personeller.AddAsync(entity);
                    return entity.Id; // Return entity ID for success callback
                },
                "Personel Ekleme",
                onSuccess: (entityId) =>
                {
                    _logger.LogInformation("Personel başarıyla eklendi. ID: {EntityId}", entityId);
                    return Task.CompletedTask;
                },
                onError: (ex) =>
                {
                    _logger.LogError(ex, "Personel eklenirken hata oluştu");
                    return Task.CompletedTask;
                }
            );
        }

        public async Task<bool> UpdateAsync(int id, PersonelViewModel model, int userId)
        {
            try
            {
                var entity = await _unitOfWork.Personeller.GetByIdAsync(id);
                if (entity == null || !entity.AktifMi) return false;

                // 🔒 Concurrent Update Protection - Basit timestamp kontrolü
                if (entity.GuncellenmeTarihi.HasValue && model.GuncellenmeTarihi.HasValue)
                {
                    if (entity.GuncellenmeTarihi.Value != model.GuncellenmeTarihi.Value)
                    {
                        _logger.LogWarning("Concurrent update detected for Personel ID: {Id}. Entity was modified by another user.", id);
                        return false; // Optimistic concurrency violation
                    }
                }

                // ✅ Benzersizlik kontrolü (güncelleme için)
                var uniquenessResult = await CheckUniquenessAsync(model, id);
                if (!uniquenessResult.Basarili)
                {
                    _logger.LogWarning("Personel güncellenemedi - benzersizlik hatası. Hatalar: {Hatalar}", 
                        string.Join(", ", uniquenessResult.Hatalar));
                    return false;
                }

                // ✅ AutoMapper kullanarak entity güncelleme
                _mapper.Map(model, entity);
                
                // Audit Bilgileri
                entity.GuncelleyenKullaniciId = userId;
                entity.GuncellenmeTarihi = DateTime.Now;

                await _unitOfWork.Personeller.UpdateAsync(entity);
                await _unitOfWork.SaveChangesAsync();
                
                _logger.LogInformation("Personel güncellendi. ID: {Id}", id);
                
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Personel güncellenirken hata oluştu. ID: {Id}", id);
                return false;
            }
        }

        public async Task<ServiceResult> DeleteAsync(int id, int userId)
        {
            try
            {
                var entity = await _unitOfWork.Personeller.GetByIdAsync(id);
                if (entity == null) 
                    return ServiceResult.Failure("Personel bulunamadı.", ErrorCodes.PERSONEL_NOT_FOUND);
                
                if (!entity.AktifMi) 
                    return ServiceResult.Failure("Personel zaten silinmiş.", ErrorCodes.PERSONEL_ALREADY_INACTIVE);

                // 🔒 İş Kuralları Kontrolleri
                
                // 1. Bekleyen izinleri var mı?
                var bekleyenIzinler = await _context.PersonelIzinler
                    .Where(pi => pi.PersonelId == id && pi.Durum == Models.Enums.IzinDurumu.Aktif)
                    .CountAsync();

                if (bekleyenIzinler > 0)
                {
                    throw BusinessRuleExceptions.PersonelHasActiveLeaves(id, bekleyenIzinler);
                }

                // 2. Ödenmemiş maaş borçları var mı?
                var odenmemisMaaslar = await _context.PersonelMaaslar
                    .Where(pm => pm.PersonelId == id && !pm.OdendiMi)
                    .CountAsync();

                if (odenmemisMaaslar > 0)
                {
                    throw BusinessRuleExceptions.PersonelHasUnpaidSalaries(id, odenmemisMaaslar);
                }

                // 3. Aktif devamsızlık kayıtları var mı?
                var aktifDevamsizliklar = await _context.PersonelDevamsizliklar
                    .Where(pd => pd.PersonelId == id && pd.Tarih >= DateTime.Today.AddDays(-30))
                    .CountAsync();

                if (aktifDevamsizliklar > 0)
                {
                    throw BusinessRuleExceptions.PersonelHasRecentAbsences(id, aktifDevamsizliklar);
                }

                // ✅ Tüm kontroller geçti, personel silinebilir
                entity.AktifMi = false;
                entity.GuncelleyenKullaniciId = userId;
                entity.GuncellenmeTarihi = DateTime.Now;

                await _unitOfWork.Personeller.UpdateAsync(entity);
                await _unitOfWork.SaveChangesAsync();

                _logger.LogInformation("Personel başarıyla silindi. Personel ID: {PersonelId}, Ad: {AdSoyad}", 
                    id, $"{entity.Ad} {entity.Soyad}");
                
                return ServiceResult.Success();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Personel silinirken hata oluştu. Personel ID: {PersonelId}", id);
                return ServiceResult.Failure("Personel silinirken bir hata oluştu.", ErrorCodes.DATABASE_ERROR);
            }
        }

        #endregion

        #region 🔍 Arama ve Filtreleme

        public async Task<IEnumerable<PersonelViewModel>> SearchAsync(string searchTerm)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(searchTerm))
                    return await GetAllAsync();

                var personeller = await _context.Personeller
                    .Where(p => (p.Ad != null && p.Ad.Contains(searchTerm)) ||
                               (p.Soyad != null && p.Soyad.Contains(searchTerm)) ||
                               (p.TcKimlikNo != null && p.TcKimlikNo.Contains(searchTerm)) ||
                               (p.Telefon != null && p.Telefon.Contains(searchTerm)) ||
                               (p.Eposta != null && p.Eposta.Contains(searchTerm)) ||
                               (p.PersonelKategorisi != null && p.PersonelKategorisi.Contains(searchTerm)) ||
                               (p.Pozisyon != null && p.Pozisyon.Contains(searchTerm)) ||
                               (p.Departman != null && p.Departman.Contains(searchTerm)))
                    .OrderBy(p => p.Ad)
                    .ThenBy(p => p.Soyad)
                    .ToListAsync();

                return personeller.Select(ToViewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Personel arama yapılırken hata oluştu. Arama terimi: {SearchTerm}", searchTerm);
                throw;
            }
        }

        public async Task<IEnumerable<PersonelViewModel>> GetByKategoriAsync(string kategori)
        {
            try
            {
                var personeller = await _context.Personeller
                    .Where(p => p.PersonelKategorisi == kategori)
                    .OrderBy(p => p.Ad)
                    .ThenBy(p => p.Soyad)
                    .ToListAsync();

                return personeller.Select(ToViewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Kategoriye göre personel listesi alınırken hata oluştu. Kategori: {Kategori}", kategori);
                throw;
            }
        }

        public async Task<IEnumerable<PersonelViewModel>> GetByDepartmanAsync(string departman)
        {
            try
            {
                var personeller = await _context.Personeller
                    .Where(p => p.Departman == departman)
                    .OrderBy(p => p.Ad)
                    .ThenBy(p => p.Soyad)
                    .ToListAsync();

                return personeller.Select(ToViewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Departmana göre personel listesi alınırken hata oluştu. Departman: {Departman}", departman);
                throw;
            }
        }

        public async Task<IEnumerable<PersonelViewModel>> GetAktifPersonelAsync()
        {
            try
            {
                var personeller = await _context.Personeller
                    .Where(p => p.AktifMi && !p.KurumdanAyrildiMi)
                    .OrderBy(p => p.Ad)
                    .ThenBy(p => p.Soyad)
                    .ToListAsync();

                return personeller.Select(ToViewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Aktif personel listesi alınırken hata oluştu");
                throw;
            }
        }

        #endregion

        #region 🚪 Kurumdan Ayrılma İşlemleri

        public async Task<IEnumerable<PersonelViewModel>> GetKurumdanAyrilanlarAsync()
        {
            try
            {
                var personeller = await _context.Personeller
                    .IgnoreQueryFilters()
                    .Where(p => p.KurumdanAyrildiMi)
                    .OrderBy(p => p.AyrilmaTarihi)
                    .ToListAsync();

                return personeller.Select(ToViewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Kurumdan ayrılan personel listesi alınırken hata oluştu");
                throw;
            }
        }

        public async Task<bool> KurumdanAyrildiAsync(int id, string ayrilmaNedeni, DateTime? ayrilmaTarihi, int userId, string? ayrilmaDetayi = null)
        {
            try
            {
                var entity = await _context.Personeller.FindAsync(id);
                if (entity == null || !entity.AktifMi || entity.KurumdanAyrildiMi)
                    return false;

                // 🔒 İş Kuralları Kontrolleri
                
                // 1. Bekleyen izinleri var mı?
                var bekleyenIzinler = await _context.PersonelIzinler
                    .Where(pi => pi.PersonelId == id && pi.Durum == Models.Enums.IzinDurumu.Aktif)
                    .CountAsync();

                if (bekleyenIzinler > 0)
                {
                    _logger.LogWarning("Personel kurumdan ayrılamaz - bekleyen izinleri var. Personel ID: {Id}, Bekleyen İzin Sayısı: {Count}", id, bekleyenIzinler);
                    return false;
                }

                // 2. Devam eden devamsızlık kayıtları var mı?
                var aktifDevamsizliklar = await _context.PersonelDevamsizliklar
                    .Where(pd => pd.PersonelId == id && pd.Tarih >= DateTime.Today.AddDays(-30))
                    .CountAsync();

                if (aktifDevamsizliklar > 0)
                {
                    _logger.LogWarning("Personel kurumdan ayrılamaz - son 30 günde devamsızlık kayıtları var. Personel ID: {Id}, Devamsızlık Sayısı: {Count}", id, aktifDevamsizliklar);
                    return false;
                }

                // 3. Ödenmemiş maaş borçları var mı? (eğer maaş sistemi aktifse)
                var odenmemisMaaslar = await _context.PersonelMaaslar
                    .Where(pm => pm.PersonelId == id && !pm.OdendiMi)
                    .CountAsync();

                if (odenmemisMaaslar > 0)
                {
                    _logger.LogWarning("Personel kurumdan ayrılamaz - ödenmemiş maaş borçları var. Personel ID: {Id}, Ödenmemiş Maaş Sayısı: {Count}", id, odenmemisMaaslar);
                    return false;
                }

                // 4. Aktif görevleri var mı? (eğer görev sistemi varsa)
                // Bu kontrol gelecekte görev sistemi eklendiğinde aktif edilebilir
                // var aktifGorevler = await _context.PersonelGorevler
                //     .Where(pg => pg.PersonelId == id && pg.AktifMi && pg.BitisTarihi == null)
                //     .CountAsync();

                // 5. Ayrılma tarihi geçerli mi?
                var ayrilmaTarihiValue = ayrilmaTarihi ?? DateTime.Today;
                if (ayrilmaTarihiValue > DateTime.Today)
                {
                    _logger.LogWarning("Personel kurumdan ayrılamaz - ayrılma tarihi gelecek tarih olamaz. Personel ID: {Id}, Ayrılma Tarihi: {AyrilmaTarihi}", id, ayrilmaTarihiValue);
                    return false;
                }

                if (ayrilmaTarihiValue < DateTime.Today.AddYears(-2))
                {
                    _logger.LogWarning("Personel kurumdan ayrılamaz - ayrılma tarihi çok eski. Personel ID: {Id}, Ayrılma Tarihi: {AyrilmaTarihi}", id, ayrilmaTarihiValue);
                    return false;
                }

                // ✅ Tüm kontroller geçti, personel ayrılabilir
                entity.KurumdanAyrildiMi = true;
                entity.AktifMi = false;
                entity.AyrilmaTarihi = ayrilmaTarihiValue;
                entity.AyrilmaDetayi = ayrilmaDetayi; // Ayrılma nedeni detay olarak kaydediliyor
                entity.AyrilmaIsleminiYapanKullaniciId = userId;
                entity.AyrilmaIslemTarihi = DateTime.Now;
                entity.GuncellenmeTarihi = DateTime.Now;
                entity.GuncelleyenKullaniciId = userId;

                await _context.SaveChangesAsync();

                // 📝 Ayrılma geçmişine kaydet
                var ayrilmaGecmisiService = new AyrilmaGecmisiService(_context, _loggerFactory.CreateLogger<AyrilmaGecmisiService>());
                await ayrilmaGecmisiService.AyrilmaKaydiOlusturAsync(
                    id, 
                    "Personel", 
                    ayrilmaTarihiValue, 
                    null, // Ayrılma nedeni kategorisi (enum) - şimdilik null
                    ayrilmaDetayi, // Ayrılma detayı (string)
                    userId);

                _logger.LogInformation("Personel başarıyla kurumdan ayrıldı. ID: {Id}, Ad: {Ad} {Soyad}, Tarih: {AyrilmaTarihi}", 
                    entity.Id, entity.Ad, entity.Soyad, entity.AyrilmaTarihi);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Personel kurumdan ayrılırken hata oluştu. ID: {Id}", id);
                throw;
            }
        }

        public async Task<bool> TekrarAktifEtAsync(int id, int userId, string? tekrarAktifEtmeNedeni = null)
        {
            try
            {
                // Global query filter'ı atla - kurumdan ayrılan personelleri de getirebilmek için
                var entity = await _context.Personeller
                    .IgnoreQueryFilters()
                    .FirstOrDefaultAsync(p => p.Id == id);
                if (entity == null || !entity.KurumdanAyrildiMi) return false;

                // 📝 Ayrılma geçmişine tekrar aktif etme kaydı ekle
                await _ayrilmaGecmisiService.TekrarAktifEtmeKaydiOlusturAsync(
                    id, 
                    "Personel", 
                    tekrarAktifEtmeNedeni, 
                    userId);

                entity.KurumdanAyrildiMi = false;
                entity.AktifMi = true; // Global filter'da görünmesi için
                // ⚠️ Ayrılma bilgilerini silmiyoruz - geçmişte kalacak
                entity.GuncelleyenKullaniciId = userId;
                entity.GuncellenmeTarihi = DateTime.Now;

                await _unitOfWork.Personeller.UpdateAsync(entity);
                await _unitOfWork.SaveChangesAsync();
                
                _logger.LogInformation("Personel tekrar aktif edildi. ID: {Id}, Ad: {AdSoyad}", id, $"{entity.Ad} {entity.Soyad}");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Personel tekrar aktif edilirken hata oluştu. ID: {Id}", id);
                return false;
            }
        }

        #endregion

        #region 📊 İstatistikler

        public async Task<object> GetIstatistiklerAsync()
        {
            try
            {
                var toplamPersonel = await _context.Personeller.CountAsync();
                var aktifPersonel = await _context.Personeller.CountAsync(p => p.AktifMi && !p.KurumdanAyrildiMi);
                var kurumdanAyrilanPersonel = await _context.Personeller.IgnoreQueryFilters().CountAsync(p => p.KurumdanAyrildiMi);

                var kategoriIstatistikleri = await _context.Personeller
                    .Where(p => p.AktifMi && !p.KurumdanAyrildiMi)
                    .GroupBy(p => p.PersonelKategorisi)
                    .Select(g => new { Kategori = g.Key, Sayi = g.Count() })
                    .ToListAsync();

                var departmanIstatistikleri = await _context.Personeller
                    .Where(p => p.AktifMi && !p.KurumdanAyrildiMi)
                    .GroupBy(p => p.Departman)
                    .Select(g => new { Departman = g.Key, Sayi = g.Count() })
                    .ToListAsync();

                return new
                {
                    ToplamPersonel = toplamPersonel,
                    AktifPersonel = aktifPersonel,
                    KurumdanAyrilanPersonel = kurumdanAyrilanPersonel,
                    KategoriIstatistikleri = kategoriIstatistikleri,
                    DepartmanIstatistikleri = departmanIstatistikleri
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Personel istatistikleri alınırken hata oluştu");
                throw;
            }
        }

        public async Task<int> GetToplamPersonelSayisiAsync()
        {
            try
            {
                return await _context.Personeller.CountAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Toplam personel sayısı alınırken hata oluştu");
                throw;
            }
        }

        public async Task<int> GetAktifPersonelSayisiAsync()
        {
            try
            {
                return await _context.Personeller.CountAsync(p => p.AktifMi && !p.KurumdanAyrildiMi);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Aktif personel sayısı alınırken hata oluştu");
                throw;
            }
        }

        public async Task<int> GetKurumdanAyrilanPersonelSayisiAsync()
        {
            try
            {
                return await _context.Personeller.IgnoreQueryFilters().CountAsync(p => p.KurumdanAyrildiMi);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Kurumdan ayrılan personel sayısı alınırken hata oluştu");
                throw;
            }
        }

        #endregion

        #region 💰 Maaş İşlemleri

        public async Task<IEnumerable<PersonelMaas>> GetMaasGecmisiAsync(int personelId)
        {
            try
            {
                return await _context.PersonelMaaslar
                    .Where(pm => pm.PersonelId == personelId)
                    .OrderByDescending(pm => pm.MaasTarihi)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Personel maaş geçmişi alınırken hata oluştu. Personel ID: {PersonelId}", personelId);
                throw;
            }
        }

        public async Task<PersonelMaas> MaasEkleAsync(int personelId, decimal maasTutari, DateTime maasTarihi, string maasDonemi, string odemeSekli)
        {
            try
            {
                var maas = new PersonelMaas
                {
                    PersonelId = personelId,
                    MaasTutari = maasTutari,
                    MaasTarihi = maasTarihi,
                    MaasDonemi = maasDonemi,
                    OdemeSekli = Enum.Parse<OdemeSekli>(odemeSekli),
                    OlusturmaTarihi = DateTime.Now,
                    OlusturanKullaniciId = GetCurrentUserId() ?? 1
                };

                _context.PersonelMaaslar.Add(maas);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Personel maaşı eklendi. Personel ID: {PersonelId}, Maaş: {Maas}", personelId, maasTutari);
                return maas;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Personel maaşı eklenirken hata oluştu. Personel ID: {PersonelId}", personelId);
                throw;
            }
        }

        public async Task<decimal> GetToplamMaasGideriAsync()
        {
            try
            {
                return await _context.PersonelMaaslar.SumAsync(pm => pm.MaasTutari);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Toplam maaş gideri hesaplanırken hata oluştu");
                throw;
            }
        }

        public async Task<decimal> GetAylikMaasGideriAsync(int yil, int ay)
        {
            try
            {
                return await _context.PersonelMaaslar
                    .Where(pm => pm.MaasTarihi.Year == yil && pm.MaasTarihi.Month == ay)
                    .SumAsync(pm => pm.MaasTutari);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Aylık maaş gideri hesaplanırken hata oluştu. Yıl: {Yil}, Ay: {Ay}", yil, ay);
                throw;
            }
        }

        #endregion

        #region 📅 İzin İşlemleri

        public async Task<IEnumerable<PersonelIzin>> GetIzinGecmisiAsync(int personelId)
        {
            try
            {
                return await _context.PersonelIzinler
                    .Where(pi => pi.PersonelId == personelId)
                    .OrderByDescending(pi => pi.BaslangicTarihi)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Personel izin geçmişi alınırken hata oluştu. Personel ID: {PersonelId}", personelId);
                throw;
            }
        }

        public async Task<PersonelIzin> IzinEkleAsync(int personelId, DateTime baslangicTarihi, DateTime bitisTarihi, string izinTuru, string nedeni)
        {
            try
            {
                var izin = new PersonelIzin
                {
                    PersonelId = personelId,
                    BaslangicTarihi = baslangicTarihi,
                    BitisTarihi = bitisTarihi,
                    IzinTuru = Enum.Parse<IzinTuru>(izinTuru),
                    Nedeni = nedeni,
                    OlusturmaTarihi = DateTime.Now,
                    OlusturanKullaniciId = GetCurrentUserId() ?? 1
                };

                _context.PersonelIzinler.Add(izin);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Personel izni eklendi. Personel ID: {PersonelId}, İzin Türü: {IzinTuru}", personelId, izinTuru);
                return izin;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Personel izni eklenirken hata oluştu. Personel ID: {PersonelId}", personelId);
                throw;
            }
        }

        public async Task<bool> IzinOnaylaAsync(int izinId, int onaylayanKullaniciId)
        {
            try
            {
                var izin = await _context.PersonelIzinler.FindAsync(izinId);
                if (izin == null)
                    return false;

                izin.Durum = Models.Enums.IzinDurumu.Aktif;
                // OnaylayanKullaniciId ve OnayTarihi property'leri kaldırıldı

                await _context.SaveChangesAsync();

                _logger.LogInformation("Personel izni onaylandı. İzin ID: {IzinId}", izinId);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Personel izni onaylanırken hata oluştu. İzin ID: {IzinId}", izinId);
                throw;
            }
        }

        public async Task<bool> IzinReddetAsync(int izinId, string redNedeni)
        {
            try
            {
                var izin = await _context.PersonelIzinler.FindAsync(izinId);
                if (izin == null)
                    return false;

                izin.Durum = Models.Enums.IzinDurumu.Iptal;
                izin.Aciklama = redNedeni;

                await _context.SaveChangesAsync();

                _logger.LogInformation("Personel izni reddedildi. İzin ID: {IzinId}", izinId);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Personel izni reddedilirken hata oluştu. İzin ID: {IzinId}", izinId);
                throw;
            }
        }

        public async Task<IEnumerable<PersonelIzin>> GetBekleyenIzinlerAsync()
        {
            try
            {
                return await _context.PersonelIzinler
                    .Where(pi => pi.Durum == Models.Enums.IzinDurumu.Aktif && pi.BaslangicTarihi >= DateTime.Today)
                    .OrderBy(pi => pi.BaslangicTarihi)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Bekleyen izinler alınırken hata oluştu");
                throw;
            }
        }

        #endregion

        #region ⏰ Devamsızlık İşlemleri

        public async Task<IEnumerable<PersonelDevamsizlik>> GetDevamsizlikGecmisiAsync(int personelId)
        {
            try
            {
                return await _context.PersonelDevamsizliklar
                    .Where(pd => pd.PersonelId == personelId)
                    .OrderByDescending(pd => pd.Tarih)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Personel devamsızlık geçmişi alınırken hata oluştu. Personel ID: {PersonelId}", personelId);
                throw;
            }
        }

        public async Task<PersonelDevamsizlik> DevamsizlikEkleAsync(int personelId, DateTime tarih, string devamsizlikTuru, string nedeni, bool mazeretliMi)
        {
            try
            {
                var devamsizlik = new PersonelDevamsizlik
                {
                    PersonelId = personelId,
                    Tarih = tarih,
                    DevamsizlikTuru = Enum.Parse<DevamsizlikTuru>(devamsizlikTuru),
                    Aciklama = nedeni,
                    MazeretliMi = mazeretliMi,
                    OlusturmaTarihi = DateTime.Now,
                    OlusturanKullaniciId = GetCurrentUserId() ?? 1
                };

                _context.PersonelDevamsizliklar.Add(devamsizlik);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Personel devamsızlığı eklendi. Personel ID: {PersonelId}, Tür: {Turu}", personelId, devamsizlikTuru);
                return devamsizlik;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Personel devamsızlığı eklenirken hata oluştu. Personel ID: {PersonelId}", personelId);
                throw;
            }
        }

        public async Task<int> GetToplamDevamsizlikSayisiAsync(int personelId)
        {
            try
            {
                return await _context.PersonelDevamsizliklar
                    .CountAsync(pd => pd.PersonelId == personelId && !pd.MazeretliMi);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Toplam devamsızlık sayısı alınırken hata oluştu. Personel ID: {PersonelId}", personelId);
                throw;
            }
        }

        public async Task<int> GetToplamGecikmeSayisiAsync(int personelId)
        {
            try
            {
                return await _context.PersonelDevamsizliklar
                    .CountAsync(pd => pd.PersonelId == personelId && pd.DevamsizlikTuru == DevamsizlikTuru.GecKalma);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Toplam gecikme sayısı alınırken hata oluştu. Personel ID: {PersonelId}", personelId);
                throw;
            }
        }

        #endregion

        #region 📸 Fotoğraf İşlemleri

        public async Task<bool> FotoYukleAsync(int personelId, string fotoPath)
        {
            try
            {
                var entity = await _context.Personeller.FindAsync(personelId);
                if (entity == null)
                    return false;

                entity.Fotograf = fotoPath;
                entity.GuncellenmeTarihi = DateTime.Now;
                entity.GuncelleyenKullaniciId = GetCurrentUserId() ?? 1;

                await _context.SaveChangesAsync();

                _logger.LogInformation("Personel fotoğrafı güncellendi. Personel ID: {PersonelId}", personelId);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Personel fotoğrafı güncellenirken hata oluştu. Personel ID: {PersonelId}", personelId);
                throw;
            }
        }

        public async Task<bool> FotoSilAsync(int personelId)
        {
            try
            {
                var entity = await _context.Personeller.FindAsync(personelId);
                if (entity == null)
                    return false;

                entity.Fotograf = null;
                entity.GuncellenmeTarihi = DateTime.Now;
                entity.GuncelleyenKullaniciId = GetCurrentUserId() ?? 1;

                await _context.SaveChangesAsync();

                _logger.LogInformation("Personel fotoğrafı silindi. Personel ID: {PersonelId}", personelId);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Personel fotoğrafı silinirken hata oluştu. Personel ID: {PersonelId}", personelId);
                throw;
            }
        }

        #endregion

        #region 🔄 Model Dönüşümleri

        public PersonelViewModel ToViewModel(Personel entity)
        {
            return new PersonelViewModel
            {
                Id = entity.Id,
                Ad = entity.Ad,
                Soyad = entity.Soyad,
                TcKimlikNo = entity.TcKimlikNo,
                DogumTarihi = entity.DogumTarihi,
                DogumYeri = entity.DogumYeri,
                Cinsiyet = entity.Cinsiyet.ToString(),
                Telefon = entity.Telefon,
                Eposta = entity.Eposta,
                Adres = entity.Adres,
                Sehir = entity.Sehir,
                Ilce = entity.Ilce,
                PostaKodu = entity.PostaKodu,
                Fotograf = entity.Fotograf,
                PersonelKategorisi = entity.PersonelKategorisi,
                Pozisyon = entity.Pozisyon,
                Departman = entity.Departman,
                IseBaslamaTarihi = entity.IseBaslamaTarihi,
                AyrilmaTarihi = entity.AyrilmaTarihi,
                AyrilmaNedeni = entity.AyrilmaNedeniKategorisi?.ToString(),
                AktifMi = entity.AktifMi,
                KurumdanAyrildiMi = entity.KurumdanAyrildiMi,
                Maas = entity.Maas,
                SonMaasTarihi = entity.SonMaasTarihi,
                CalismaSekli = entity.CalismaSekli?.ToString(),
                HaftalikCalismaSaati = entity.HaftalikCalismaSaati,
                CalismaSaatleri = entity.CalismaSaatleri,
                CalismaGunleri = entity.CalismaGunleri,
                ToplamDevamsizlik = entity.ToplamDevamsizlik,
                ToplamGecikme = entity.ToplamGecikme,
                SonDevamsizlikTarihi = entity.SonDevamsizlikTarihi,
                SonDevamsizlikNedeni = entity.SonDevamsizlikNedeni,
                ToplamIzinHakki = entity.ToplamIzinHakki,
                KullanilanIzin = entity.KullanilanIzin,
                KalanIzin = entity.KalanIzin,
                SonIzinTarihi = entity.SonIzinTarihi,
                SonIzinNedeni = entity.SonIzinNedeni,
                Not = entity.Not,
                OlusturmaTarihi = entity.OlusturmaTarihi,
                GuncellenmeTarihi = entity.GuncellenmeTarihi
            };
        }

        public Personel ToEntity(PersonelViewModel model)
        {
            return new Personel
            {
                Id = model.Id,
                Ad = model.Ad,
                Soyad = model.Soyad,
                TcKimlikNo = model.TcKimlikNo,
                DogumTarihi = model.DogumTarihi,
                DogumYeri = model.DogumYeri,
                Cinsiyet = Enum.Parse<Cinsiyet>(model.Cinsiyet ?? "Belirtilmemis"),
                Telefon = model.Telefon,
                Eposta = model.Eposta,
                Adres = model.Adres,
                Sehir = model.Sehir,
                Ilce = model.Ilce,
                PostaKodu = model.PostaKodu,
                Fotograf = model.Fotograf,
                PersonelKategorisi = model.PersonelKategorisi,
                Pozisyon = model.Pozisyon,
                Departman = model.Departman,
                IseBaslamaTarihi = model.IseBaslamaTarihi,
                AyrilmaTarihi = model.AyrilmaTarihi,
                AyrilmaNedeniKategorisi = string.IsNullOrEmpty(model.AyrilmaNedeni) ? null : Enum.Parse<AyrilmaNedeni>(model.AyrilmaNedeni),
                AktifMi = model.AktifMi,
                KurumdanAyrildiMi = model.KurumdanAyrildiMi,
                Maas = model.Maas,
                SonMaasTarihi = model.SonMaasTarihi,
                CalismaSekli = !string.IsNullOrEmpty(model.CalismaSekli) ? Enum.Parse<CalismaSekli>(model.CalismaSekli) : null,
                HaftalikCalismaSaati = model.HaftalikCalismaSaati,
                CalismaSaatleri = model.CalismaSaatleri,
                CalismaGunleri = model.CalismaGunleri,
                ToplamDevamsizlik = model.ToplamDevamsizlik,
                ToplamGecikme = model.ToplamGecikme,
                SonDevamsizlikTarihi = model.SonDevamsizlikTarihi,
                SonDevamsizlikNedeni = model.SonDevamsizlikNedeni,
                ToplamIzinHakki = model.ToplamIzinHakki,
                KullanilanIzin = model.KullanilanIzin,
                KalanIzin = model.KalanIzin,
                SonIzinTarihi = model.SonIzinTarihi,
                SonIzinNedeni = model.SonIzinNedeni,
                Not = model.Not,
                OlusturmaTarihi = model.OlusturmaTarihi,
                GuncellenmeTarihi = model.GuncellenmeTarihi
            };
        }

        #endregion

        #region 🔧 Yardımcı Metodlar

        private int? GetCurrentUserId()
        {
            var userIdString = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (int.TryParse(userIdString, out int userId))
            {
                return userId;
            }
            return null;
        }

        #endregion

        #region 🔍 Benzersizlik Kontrolleri

        /// <summary>
        /// TC Kimlik No benzersizlik kontrolü
        /// </summary>
        public async Task<bool> IsTcKimlikNoUniqueAsync(string tcKimlikNo, int? excludeId = null)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(tcKimlikNo))
                    return true; // Boş değerler benzersiz kabul edilir

                var query = _context.Personeller
                    .IgnoreQueryFilters() // Soft delete'li kayıtları da kontrol et
                    .Where(p => p.TcKimlikNo == tcKimlikNo);

                if (excludeId.HasValue)
                {
                    query = query.Where(p => p.Id != excludeId.Value);
                }

                var exists = await query.AnyAsync();
                return !exists; // Varsa benzersiz değil, yoksa benzersiz
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "TC Kimlik No benzersizlik kontrolü sırasında hata. TC: {TcKimlikNo}", tcKimlikNo);
                return false; // Hata durumunda güvenli tarafta kal
            }
        }

        /// <summary>
        /// Email benzersizlik kontrolü
        /// </summary>
        public async Task<bool> IsEmailUniqueAsync(string email, int? excludeId = null)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(email))
                    return true; // Boş değerler benzersiz kabul edilir

                var query = _context.Personeller
                    .IgnoreQueryFilters() // Soft delete'li kayıtları da kontrol et
                    .Where(p => p.Eposta == email);

                if (excludeId.HasValue)
                {
                    query = query.Where(p => p.Id != excludeId.Value);
                }

                var exists = await query.AnyAsync();
                return !exists; // Varsa benzersiz değil, yoksa benzersiz
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Email benzersizlik kontrolü sırasında hata. Email: {Email}", email);
                return false; // Hata durumunda güvenli tarafta kal
            }
        }

        /// <summary>
        /// Telefon benzersizlik kontrolü
        /// </summary>
        public async Task<bool> IsTelefonUniqueAsync(string telefon, int? excludeId = null)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(telefon))
                    return true; // Boş değerler benzersiz kabul edilir

                var query = _context.Personeller
                    .IgnoreQueryFilters() // Soft delete'li kayıtları da kontrol et
                    .Where(p => p.Telefon == telefon);

                if (excludeId.HasValue)
                {
                    query = query.Where(p => p.Id != excludeId.Value);
                }

                var exists = await query.AnyAsync();
                return !exists; // Varsa benzersiz değil, yoksa benzersiz
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Telefon benzersizlik kontrolü sırasında hata. Telefon: {Telefon}", telefon);
                return false; // Hata durumunda güvenli tarafta kal
            }
        }

        /// <summary>
        /// Tüm benzersizlik kontrollerini yapar
        /// </summary>
        public async Task<BenzersizlikKontrolSonucu> CheckUniquenessAsync(PersonelViewModel model, int? excludeId = null)
        {
            var result = new BenzersizlikKontrolSonucu();

            try
            {
                // TC Kimlik No kontrolü
                if (!string.IsNullOrWhiteSpace(model.TcKimlikNo))
                {
                    var tcUnique = await IsTcKimlikNoUniqueAsync(model.TcKimlikNo, excludeId);
                    if (!tcUnique)
                    {
                        result.Hatalar.Add($"TC Kimlik No '{model.TcKimlikNo}' zaten kullanılıyor.");
                    }
                }

                // Email kontrolü
                if (!string.IsNullOrWhiteSpace(model.Eposta))
                {
                    var emailUnique = await IsEmailUniqueAsync(model.Eposta, excludeId);
                    if (!emailUnique)
                    {
                        result.Hatalar.Add($"Email '{model.Eposta}' zaten kullanılıyor.");
                    }
                }

                // Telefon kontrolü
                if (!string.IsNullOrWhiteSpace(model.Telefon))
                {
                    var telefonUnique = await IsTelefonUniqueAsync(model.Telefon, excludeId);
                    if (!telefonUnique)
                    {
                        result.Hatalar.Add($"Telefon '{model.Telefon}' zaten kullanılıyor.");
                    }
                }

                result.Basarili = !result.Hatalar.Any();
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Benzersizlik kontrolü sırasında hata. Model: {Model}", model);
                result.Hatalar.Add("Benzersizlik kontrolü sırasında hata oluştu.");
                result.Basarili = false;
                return result;
            }
        }

        #endregion
    }
}
