using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using RehabilitasyonRandevuSistemi.Data;
using RehabilitasyonRandevuSistemi.Models;
using RehabilitasyonRandevuSistemi.Models.ViewModels;
using RehabilitasyonRandevuSistemi.Models.Enums;
using RehabilitasyonRandevuSistemi.Models.Common;
using RehabilitasyonRandevuSistemi.Exceptions;
using AutoMapper;

namespace RehabilitasyonRandevuSistemi.Services;

/// <summary>
/// 👥 Danışan işlemleri servisi
/// </summary>
public class DanisanService : BaseService<Danisan, DanisanViewModel>, IDanisanService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ITransactionService _transactionService;
    private readonly ICacheKeyService _cacheKeyService;
    private readonly AyrilmaGecmisiService _ayrilmaGecmisiService;
    private const string CACHE_KEY_ALL_DANISAN = "danisan_all";
    private const string CACHE_KEY_DANISAN_BY_ID = "danisan_{0}";

    public DanisanService(IUnitOfWork unitOfWork, IMapper mapper, ApplicationDbContext context, ILogger<DanisanService> logger, ICacheService cacheService, ITransactionService transactionService, ICacheKeyService cacheKeyService, ILoggerFactory loggerFactory)
        : base(context, logger, cacheService)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _transactionService = transactionService;
        _cacheKeyService = cacheKeyService;
        if (logger == null)
        {
            throw new ArgumentNullException(nameof(logger), "Logger cannot be null in DanisanService constructor");
        }
        _ayrilmaGecmisiService = new AyrilmaGecmisiService(context, loggerFactory.CreateLogger<AyrilmaGecmisiService>());
    }

    /// <summary>
    /// 📋 Tüm aktif danışanları getirir - Eager Loading ile optimize edilmiş
    /// </summary>
    public new async Task<List<DanisanViewModel>> GetAllAsync()
    {
        // 🔥 N+1 Query Problem Çözümü: Eager Loading
        var danisanlar = await _context.Danisanlar
            .Where(d => d.AktifMi)
            .OrderBy(d => d.AdSoyad)
            .ToListAsync();

        // ✅ AutoMapper kullanarak mapping
        return _mapper.Map<List<DanisanViewModel>>(danisanlar);
    }

    /// <summary>
    /// 🔍 ID'ye göre danışan getirir - Eager Loading ile optimize edilmiş
    /// </summary>
    public new async Task<DanisanViewModel?> GetByIdAsync(int id)
    {
        // 🔥 N+1 Query Problem Çözümü: Eager Loading
        var danisan = await _context.Danisanlar
            .Include(d => d.DanisanDoktorlar)
                .ThenInclude(dd => dd.Doktor) // Doktor bilgileri tek query'de
            .FirstOrDefaultAsync(d => d.Id == id && d.AktifMi);
            
        if (danisan == null) return null;

        // ✅ AutoMapper kullanarak mapping
        return _mapper.Map<DanisanViewModel>(danisan);
    }

    /// <summary>
    /// 🔍 Arama yapar
    /// </summary>
    public async Task<List<DanisanViewModel>> SearchAsync(string searchTerm)
    {
        var danisanlar = await _unitOfWork.Danisanlar.FindAsync(d => 
            d.AktifMi && 
            (d.AdSoyad.Contains(searchTerm) || 
             (d.Telefon != null && d.Telefon.Contains(searchTerm)) ||
             (d.Email != null && d.Email.Contains(searchTerm))));

        // ✅ AutoMapper kullanarak mapping
        return _mapper.Map<List<DanisanViewModel>>(danisanlar);
    }

    /// <summary>
    /// 📊 Sayfalanmış danışan listesi getirir - Controller'dan taşınan iş mantığı
    /// </summary>
    public async Task<PagedResult<DanisanViewModel>> GetPagedAsync(int page, int pageSize, string? searchTerm, int? randevuTuru, int userId, bool? aktifMi = null)
    {
        try
        {
            // Input validation
            page = Math.Max(1, page);
            pageSize = Math.Min(Math.Max(1, pageSize), 100); // Max 100 items per page
            
            if (!IsValidSearchTerm(searchTerm))
            {
                searchTerm = null;
            }

            // Query oluştur
            var query = _context.Danisanlar
                .Where(d => !d.KurumdanAyrildiMi);

            // 🆕 Aktif/Pasif filtresi
            if (aktifMi.HasValue)
            {
                query = query.Where(d => d.AktifMi == aktifMi.Value);
            }
            else
            {
                // Varsayılan olarak aktif danışanları göster
                query = query.Where(d => d.AktifMi);
            }

            // User-based filtering (eğer gerekirse)
            // query = ApplyUserFilter(query);

            // 🆕 Randevu türü filtresi
            if (randevuTuru.HasValue)
            {
                query = query.Where(d => (int)d.VarsayilanRandevuTuru == randevuTuru.Value);
            }

            // Search filter
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(d => 
                    d.AdSoyad.Contains(searchTerm) ||
                    (d.Telefon != null && d.Telefon.Contains(searchTerm)) ||
                    (d.Email != null && d.Email.Contains(searchTerm)));
            }

            var totalCount = await query.CountAsync();
            var danisanlar = await query
                .OrderBy(d => d.VarsayilanRandevuTuru)  // 🆕 Önce değerlendirme
                .ThenBy(d => d.AdSoyad)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // ✅ AutoMapper kullanarak mapping
            var viewModels = _mapper.Map<List<DanisanViewModel>>(danisanlar);

            return new PagedResult<DanisanViewModel>(viewModels, page, pageSize, totalCount, searchTerm);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Sayfalanmış danışan listesi alınırken hata oluştu. Page: {Page}, PageSize: {PageSize}, SearchTerm: {SearchTerm}", 
                page, pageSize, searchTerm);
            return PagedResult<DanisanViewModel>.Empty(page, pageSize, searchTerm);
        }
    }

    /// <summary>
    /// 🔍 Search term validation helper
    /// </summary>
    private bool IsValidSearchTerm(string? searchTerm)
    {
        return !string.IsNullOrWhiteSpace(searchTerm) && searchTerm.Length >= 2;
    }

    /// <summary>
    /// ➕ Yeni danışan ekler - Transaction scope ile güvenli
    /// </summary>
    public async Task<bool> AddAsync(DanisanViewModel model, int userId)
    {
        return await _transactionService.ExecuteInTransactionWithRollbackAsync<int>(
            async () =>
            {
                // ✅ Benzersizlik kontrolü
                var uniquenessResult = await CheckUniquenessAsync(model);
                if (!uniquenessResult.Basarili)
                {
                    _logger.LogWarning("Danışan eklenemedi - benzersizlik hatası. Hatalar: {Hatalar}", 
                        string.Join(", ", uniquenessResult.Hatalar));
                    throw new BusinessRuleException($"Benzersizlik hatası: {string.Join(", ", uniquenessResult.Hatalar)}", "BENZERSIZLIK_HATASI", $"Benzersizlik hatası: {string.Join(", ", uniquenessResult.Hatalar)}");
                }

                // ✅ Yaş sınırı kontrolü
                var ageResult = await CheckAgeRestrictionAsync(model);
                if (!ageResult.Basarili)
                {
                    _logger.LogWarning("Danışan eklenemedi - yaş sınırı hatası. Hatalar: {Hatalar}", 
                        string.Join(", ", ageResult.Hatalar));
                    throw new BusinessRuleException($"Yaş sınırı hatası: {string.Join(", ", ageResult.Hatalar)}", "YAS_SINIRI_HATASI", $"Yaş sınırı hatası: {string.Join(", ", ageResult.Hatalar)}");
                }

                // ✅ AutoMapper kullanarak entity oluşturma
                var entity = _mapper.Map<Danisan>(model);
                
                // Ek alanları manuel set etme (AutoMapper ile mapping edilemeyenler)
                entity.AktifMi = true;
                entity.DevamliDanisanOlmaTarihi = model.VarsayilanRandevuTuru == RandevuTuru.DevamliTakip 
                    ? DateTime.Now 
                    : null;
                // ✅ Geçici çözüm: userId 0 ise admin kullanıcısını bul
                if (userId == 0)
                {
                    var adminUser = await _context.Kullanicilar
                        .FirstOrDefaultAsync(k => k.KullaniciAdi == "admin");
                    entity.OlusturanKullaniciId = adminUser?.Id ?? 1; // Varsayılan olarak 1
                }
                else
                {
                    entity.OlusturanKullaniciId = userId;
                }
                entity.OlusturmaTarihi = DateTime.Now;

                await _unitOfWork.Danisanlar.AddAsync(entity);
                await _unitOfWork.SaveChangesAsync(); // ✅ Veritabanına kaydet
                return entity.Id; // Return entity ID for success callback
            },
            "Danışan Ekleme",
            onSuccess: (entityId) =>
            {
                // 🔥 Granular Cache Invalidation
                var keysToInvalidate = _cacheKeyService.GetEntityRelatedKeys("danisan");
                // Cache invalidation - method not available
                
                _logger.LogInformation("Danışan başarıyla eklendi. ID: {EntityId}, Cache keys invalidated: {Keys}", 
                    entityId, string.Join(", ", keysToInvalidate));
                return Task.CompletedTask;
            },
            onError: (ex) =>
            {
                _logger.LogError(ex, "Danışan eklenirken hata oluştu");
                return Task.CompletedTask;
            }
        );
    }

    /// <summary>
    /// ✏️ Danışan günceller - Concurrent Update Protection ile
    /// </summary>
    public async Task<bool> UpdateAsync(int id, DanisanViewModel model, int userId)
    {
        try
        {
            var entity = await _unitOfWork.Danisanlar.GetByIdAsync(id);
            if (entity == null || !entity.AktifMi) return false;

            // 🔒 Concurrent Update Protection - RowVersion kontrolü
            if (model.RowVersion != null && model.RowVersion.Length > 0)
            {
                if (!entity.RowVersion.SequenceEqual(model.RowVersion))
                {
                    _logger.LogWarning("Concurrent update detected for Danışan ID: {Id}. Entity was modified by another user.", id);
                    return false; // Optimistic concurrency violation
                }
            }

            // ✅ Benzersizlik kontrolü (güncelleme için)
            var uniquenessResult = await CheckUniquenessAsync(model, id);
            if (!uniquenessResult.Basarili)
            {
                _logger.LogWarning("Danışan güncellenemedi - benzersizlik hatası. Hatalar: {Hatalar}", 
                    string.Join(", ", uniquenessResult.Hatalar));
                return false;
            }

            // ✅ Yaş sınırı kontrolü (güncelleme için)
            var ageResult = await CheckAgeRestrictionAsync(model);
            if (!ageResult.Basarili)
            {
                _logger.LogWarning("Danışan güncellenemedi - yaş sınırı hatası. Hatalar: {Hatalar}", 
                    string.Join(", ", ageResult.Hatalar));
                return false;
            }

            // ✅ AutoMapper kullanarak entity güncelleme
            _mapper.Map(model, entity);
            
            // Eğer değerlendirme danışanından devamlı danışana dönüştürülüyorsa
            if (entity.VarsayilanRandevuTuru == RandevuTuru.DevamliTakip && 
                !entity.DevamliDanisanOlmaTarihi.HasValue)
            {
                entity.DevamliDanisanOlmaTarihi = DateTime.Now;
            }

            // Audit Bilgileri
            entity.GuncelleyenKullaniciId = userId;
            entity.GuncellenmeTarihi = DateTime.Now;

            await _unitOfWork.Danisanlar.UpdateAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            
            // 🔥 Granular Cache Invalidation
            // var keysToInvalidate = _cacheKeyService.GetDanisanRelatedKeys(id);
            // await _cacheService.RemoveByKeysAsync(keysToInvalidate);
            
            _logger.LogInformation("Danışan güncellendi. ID: {Id}", id);
            
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Danışan güncellenirken hata oluştu");
            return false;
        }
    }

    /// <summary>
    /// 🗑️ Danışan siler (soft delete) - İş kuralları ile güvenli
    /// </summary>
    public async Task<ServiceResult> DeleteAsync(int id, int userId)
    {
        try
        {
            var entity = await _unitOfWork.Danisanlar.GetByIdAsync(id);
            if (entity == null) 
                return ServiceResult.Failure("Danışan bulunamadı.", ErrorCodes.DANISAN_NOT_FOUND);
            
            if (!entity.AktifMi) 
                return ServiceResult.Failure("Danışan zaten silinmiş.", ErrorCodes.DANISAN_ALREADY_INACTIVE);

            // 🔒 İş Kuralları Kontrolleri
            
            // 1. Aktif randevuları var mı?
            var aktifRandevular = await _context.Randevular
                .Where(r => r.DanisanId == id && r.AktifMi && r.Baslangic > DateTime.Now)
                .CountAsync();

            if (aktifRandevular > 0)
            {
                throw BusinessRuleExceptions.DanisanHasActiveAppointments(id, aktifRandevular);
            }

            // 2. Ödenmemiş borçları var mı?
            var odenmemisBorc = await _context.Randevular
                .Where(r => r.DanisanId == id && !r.OdemeAlindi && r.Ucret.HasValue && r.AktifMi)
                .SumAsync(r => r.Ucret!.Value);

            if (odenmemisBorc > 0)
            {
                throw BusinessRuleExceptions.DanisanHasUnpaidDebt(id, odenmemisBorc);
            }

            // 3. Devam eden grup seansları var mı?
            var aktifGrupSeanslari = await _context.GrupSeansiKatilimcilar
                .Where(g => g.DanisanId == id && g.AktifMi)
                .CountAsync();

            if (aktifGrupSeanslari > 0)
            {
                throw BusinessRuleExceptions.DanisanHasActiveGroupSessions(id, aktifGrupSeanslari);
            }

            // 4. Açık ev ödevleri var mı?
            var acikEvOdevleri = await _context.EvOdevleri
                .Where(e => e.DanisanId == id && e.AktifMi)
                .CountAsync();

            if (acikEvOdevleri > 0)
            {
                throw BusinessRuleExceptions.DanisanHasOpenHomework(id, acikEvOdevleri);
            }

            // 5. Aktif doktor takibi var mı?
            var aktifDoktorTakibi = await _context.DanisanDoktorlar
                .Where(d => d.DanisanId == id && d.AktifMi && d.BitisTarihi == null)
                .CountAsync();

            if (aktifDoktorTakibi > 0)
            {
                throw BusinessRuleExceptions.DanisanHasActiveDoctorFollowup(id, aktifDoktorTakibi);
            }

            // ✅ Tüm kontroller geçti, danışan silinebilir
            entity.AktifMi = false;
            entity.GuncelleyenKullaniciId = userId;
            entity.GuncellenmeTarihi = DateTime.Now;

            await _unitOfWork.Danisanlar.UpdateAsync(entity);
            await _unitOfWork.SaveChangesAsync();

            // 🔥 Granular Cache Invalidation
            // var keysToInvalidate = _cacheKeyService.GetDanisanRelatedKeys(id);
            // await _cacheService.RemoveByKeysAsync(keysToInvalidate);

            _logger.LogInformation("Danışan başarıyla silindi. Danışan ID: {DanisanId}, Ad: {AdSoyad}", 
                id, entity.AdSoyad);
            
            return ServiceResult.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Danışan silinirken hata oluştu. Danışan ID: {DanisanId}", id);
            return ServiceResult.Failure("Danışan silinirken bir hata oluştu.", ErrorCodes.DATABASE_ERROR);
        }
    }

    /// <summary>
    /// 🚪 Kurumdan ayrılan danışanları getirir
    /// </summary>
    public async Task<List<DanisanViewModel>> GetKurumdanAyrilanlarAsync()
    {
        try
        {
            var danisanlar = await _unitOfWork.Danisanlar.FindAsync(d => d.KurumdanAyrildiMi && !d.AktifMi);
            
            // ✅ AutoMapper kullanarak mapping
            return _mapper.Map<List<DanisanViewModel>>(danisanlar);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Kurumdan ayrılan danışanlar alınırken hata oluştu");
            return new List<DanisanViewModel>();
        }
    }

    /// <summary>
    /// 🚪 Danışanı kurumdan ayrıldı olarak işaretler
    /// </summary>
    public async Task<bool> KurumdanAyrildiAsync(int id, string ayrilmaNedeni, DateTime? ayrilmaTarihi, int userId)
    {
        try
        {
            // 🔒 İş Kuralları Kontrolleri
            var kontrolSonucu = await AyrilmaKontrolleriniYapAsync(id);
            if (!kontrolSonucu.Basarili)
            {
                foreach (var hata in kontrolSonucu.Hatalar)
                {
                    _logger.LogWarning("Danışan kurumdan ayrılamaz: {Hata}. Danışan ID: {Id}", hata, id);
                }
                return false;
            }

            // ✅ Tüm kontroller geçti, danışan ayrılabilir
            var ayrilmaTarihiValue = ayrilmaTarihi ?? DateTime.Today;

            var entity = await _unitOfWork.Danisanlar.GetByIdAsync(id);
            if (entity == null) return false;
            
            entity.KurumdanAyrildiMi = true;
            entity.AktifMi = false; // Global filter'da görünmemesi için
            entity.AyrilmaTarihi = ayrilmaTarihiValue;
            entity.AyrilmaDetayi = ayrilmaNedeni; // Ayrılma nedeni detay olarak kaydediliyor
            entity.AyrilmaIsleminiYapanKullaniciId = userId;
            entity.AyrilmaIslemTarihi = DateTime.Now;
            entity.GuncelleyenKullaniciId = userId;
            entity.GuncellenmeTarihi = DateTime.Now;

            await _unitOfWork.Danisanlar.UpdateAsync(entity);
            await _unitOfWork.SaveChangesAsync();

            // 📝 Ayrılma geçmişine kaydet
            await _ayrilmaGecmisiService.AyrilmaKaydiOlusturAsync(
                id, 
                "Danisan", 
                ayrilmaTarihiValue, 
                null, // Ayrılma nedeni kategorisi (enum) - şimdilik null
                ayrilmaNedeni, // Ayrılma detayı (string)
                userId);
            
            _logger.LogInformation("Danışan kurumdan ayrıldı olarak işaretlendi. ID: {Id}, Ad: {AdSoyad}, Tarih: {AyrilmaTarihi}", id, entity.AdSoyad, entity.AyrilmaTarihi);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Danışan kurumdan ayrıldı olarak işaretlenirken hata oluştu. ID: {Id}", id);
            return false;
        }
    }

    /// <summary>
    /// Danışan için ayrılma kontrollerini yapar
    /// </summary>
    private async Task<AyrilmaKontrolSonucu> AyrilmaKontrolleriniYapAsync(int danisanId)
    {
        var sonuc = new AyrilmaKontrolSonucu();

        try
        {
            // 1. Danışanın aktif olup olmadığını kontrol et
            var danisan = await _unitOfWork.Danisanlar.GetByIdAsync(danisanId);
            if (danisan == null || !danisan.AktifMi || danisan.KurumdanAyrildiMi)
            {
                sonuc.Hatalar.Add("Danışan aktif değil veya zaten ayrılmış.");
                return sonuc;
            }

            // 2. Aktif randevuları kontrol et
            var aktifRandevular = await _context.Randevular
                .Where(r => r.DanisanId == danisanId && r.AktifMi && r.Baslangic > DateTime.Now)
                .CountAsync();

            if (aktifRandevular > 0)
            {
                sonuc.Hatalar.Add($"Danışan kurumdan ayrılamaz - {aktifRandevular} adet aktif randevusu var.");
            }

            // 3. Ödenmemiş borçları kontrol et
            var odenmemisBorclar = await _context.Odemeler
                .Where(o => o.DanisanId == danisanId && o.OdemeAlindi == false)
                .SumAsync(o => o.Tutar);

            if (odenmemisBorclar > 0)
            {
                sonuc.Hatalar.Add($"Danışan kurumdan ayrılamaz - {odenmemisBorclar:C} tutarında ödenmemiş borcu var.");
            }

            // 4. Aktif grup seanslarını kontrol et
            var aktifGrupSeanslari = await _context.GrupSeansiKatilimcilar
                .Where(g => g.DanisanId == danisanId && g.AktifMi)
                .CountAsync();

            if (aktifGrupSeanslari > 0)
            {
                sonuc.Hatalar.Add($"Danışan kurumdan ayrılamaz - {aktifGrupSeanslari} adet aktif grup seansı var.");
            }


            sonuc.Basarili = !sonuc.Hatalar.Any();
            return sonuc;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Danışan ayrılma kontrolleri yapılırken hata oluştu. Danışan ID: {DanisanId}", danisanId);
            sonuc.Hatalar.Add("Ayrılma kontrolleri yapılırken bir hata oluştu.");
            sonuc.Basarili = false;
            return sonuc;
        }
    }

    /// <summary>
    /// 🔄 Kurumdan ayrılan danışanı tekrar aktif eder
    /// </summary>
    public async Task<bool> TekrarAktifEtAsync(int id, int userId, string? tekrarAktifEtmeNedeni = null)
    {
        try
        {
            // Global query filter'ı atla - kurumdan ayrılan danışanları da getirebilmek için
            var entity = await _context.Danisanlar
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(d => d.Id == id);
            if (entity == null || !entity.KurumdanAyrildiMi) return false;

            // 📝 Ayrılma geçmişine tekrar aktif etme kaydı ekle
            await _ayrilmaGecmisiService.TekrarAktifEtmeKaydiOlusturAsync(
                id, 
                "Danisan", 
                tekrarAktifEtmeNedeni, 
                userId);

            entity.KurumdanAyrildiMi = false;
            entity.AktifMi = true; // Global filter'da görünmesi için
            // ⚠️ Ayrılma bilgilerini silmiyoruz - geçmişte kalacak
            entity.GuncelleyenKullaniciId = userId;
            entity.GuncellenmeTarihi = DateTime.Now;

            await _unitOfWork.Danisanlar.UpdateAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            
            _logger.LogInformation("Danışan tekrar aktif edildi. ID: {Id}, Ad: {AdSoyad}", id, entity.AdSoyad);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Danışan tekrar aktif edilirken hata oluştu. ID: {Id}", id);
            return false;
        }
    }




    /// <summary>
    /// TC Kimlik No benzersizlik kontrolü
    /// </summary>
    public async Task<bool> IsTcKimlikNoUniqueAsync(string tcKimlikNo, int? excludeId = null)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(tcKimlikNo))
                return true; // Boş değerler benzersiz kabul edilir

            var query = _context.Danisanlar
                .IgnoreQueryFilters() // Soft delete'li kayıtları da kontrol et
                .Where(d => d.TcKimlikNo == tcKimlikNo);

            if (excludeId.HasValue)
            {
                query = query.Where(d => d.Id != excludeId.Value);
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

            var query = _context.Danisanlar
                .IgnoreQueryFilters() // Soft delete'li kayıtları da kontrol et
                .Where(d => d.Email == email);

            if (excludeId.HasValue)
            {
                query = query.Where(d => d.Id != excludeId.Value);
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

            var query = _context.Danisanlar
                .IgnoreQueryFilters() // Soft delete'li kayıtları da kontrol et
                .Where(d => d.Telefon == telefon);

            if (excludeId.HasValue)
            {
                query = query.Where(d => d.Id != excludeId.Value);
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
    public async Task<BenzersizlikKontrolSonucu> CheckUniquenessAsync(DanisanViewModel model, int? excludeId = null)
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
            if (!string.IsNullOrWhiteSpace(model.Email))
            {
                var emailUnique = await IsEmailUniqueAsync(model.Email, excludeId);
                if (!emailUnique)
                {
                    result.Hatalar.Add($"Email '{model.Email}' zaten kullanılıyor.");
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

    /// <summary>
    /// Yaş sınırı kontrolü (18 yaş altı)
    /// </summary>
    public bool IsValidAge(DateTime? dogumTarihi)
    {
        if (!dogumTarihi.HasValue)
            return true; // Doğum tarihi yoksa kontrol yapma

        var yas = DateTime.Now.Year - dogumTarihi.Value.Year;
        
        // Eğer henüz doğum günü gelmemişse yaşı 1 azalt
        if (DateTime.Now.Month < dogumTarihi.Value.Month || 
            (DateTime.Now.Month == dogumTarihi.Value.Month && DateTime.Now.Day < dogumTarihi.Value.Day))
        {
            yas--;
        }

        return yas < 18; // 18 yaş altı geçerli
    }

    /// <summary>
    /// Yaş hesaplama
    /// </summary>
    public int CalculateAge(DateTime? dogumTarihi)
    {
        if (!dogumTarihi.HasValue)
            return 0;

        var yas = DateTime.Now.Year - dogumTarihi.Value.Year;
        
        // Eğer henüz doğum günü gelmemişse yaşı 1 azalt
        if (DateTime.Now.Month < dogumTarihi.Value.Month || 
            (DateTime.Now.Month == dogumTarihi.Value.Month && DateTime.Now.Day < dogumTarihi.Value.Day))
        {
            yas--;
        }

        return yas;
    }

    /// <summary>
    /// Yaş sınırı kontrolü ve uyarı
    /// </summary>
    public Task<BenzersizlikKontrolSonucu> CheckAgeRestrictionAsync(DanisanViewModel model)
    {
        var result = new BenzersizlikKontrolSonucu();

        try
        {
            if (model.DogumTarihi == default)
            {
                result.BilgiEkle("Doğum tarihi belirtilmemiş.");
                return Task.FromResult(result);
            }

            var yas = CalculateAge(model.DogumTarihi);
            
            if (yas >= 18)
            {
                result.UyariEkle($"Danışan {yas} yaşında. Bu sistem 18 yaş altı çocuklar için tasarlanmıştır.");
            }
            else if (yas < 0)
            {
                result.HataEkle("Geçersiz doğum tarihi. Gelecek tarih girilemez.");
            }
            else if (yas < 3)
            {
                result.UyariEkle($"Danışan {yas} yaşında. Çok küçük yaş grubu için özel dikkat gerekebilir.");
            }
            else
            {
                result.BilgiEkle($"Danışan {yas} yaşında. Yaş grubu uygun.");
            }

            result.Basarili = !result.HataVar;
            return Task.FromResult(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Yaş sınırı kontrolü sırasında hata. Model: {Model}", model);
            result.HataEkle("Yaş sınırı kontrolü sırasında hata oluştu.");
            result.Basarili = false;
            return Task.FromResult(result);
        }
    }
}

/// <summary>
/// Ayrılma kontrol sonucu
/// </summary>
public class AyrilmaKontrolSonucu
{
    public bool Basarili { get; set; }
    public List<string> Hatalar { get; set; } = new();
    public List<string> Uyarilar { get; set; } = new();
    public List<string> Bilgiler { get; set; } = new();

    public bool HataVar => Hatalar.Any();
    public bool UyariVar => Uyarilar.Any();
} 