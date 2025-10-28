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
/// 🩺 Terapist işlemleri servisi
/// </summary>
public class TerapistService : BaseService<Terapist, TerapistViewModel>, ITerapistService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILoggerFactory _loggerFactory;
    private readonly ITransactionService _transactionService;
    private readonly ICacheKeyService _cacheKeyService;
    private readonly AyrilmaGecmisiService _ayrilmaGecmisiService;

    public TerapistService(IUnitOfWork unitOfWork, IMapper mapper, ApplicationDbContext context, ILogger<TerapistService> logger, ICacheService cacheService, ILoggerFactory loggerFactory, ITransactionService transactionService, ICacheKeyService cacheKeyService)
        : base(context, logger, cacheService)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _loggerFactory = loggerFactory;
        _transactionService = transactionService;
        _cacheKeyService = cacheKeyService;
        _ayrilmaGecmisiService = new AyrilmaGecmisiService(_context, loggerFactory.CreateLogger<AyrilmaGecmisiService>());
    }

    public new async Task<List<TerapistViewModel>> GetAllAsync()
    {
        var terapistler = await _context.Terapistler
            .Include(t => t.UzmanlikAlaniKategorisi) // ✅ Eager loading eklendi
            .Where(t => t.AktifMi && !t.KurumdanAyrildiMi)
            .ToListAsync();
            
        return terapistler.Select(t => new TerapistViewModel
        {
            Id = t.Id,
            AdSoyad = t.AdSoyad,
            UzmanlikAlaniKategorisiId = t.UzmanlikAlaniKategorisiId,
            UzmanlikAlaniAdi = t.UzmanlikAlaniKategorisi?.Ad, // ✅ Navigation property kullanımı
            Telefon = t.Telefon ?? string.Empty,
            Email = t.Email ?? string.Empty,
            Not = t.Not,
            AktifMi = t.AktifMi,
            KurumdanAyrildiMi = t.KurumdanAyrildiMi,
            AyrilmaTarihi = t.AyrilmaTarihi,
            AyrilmaNedeni = t.AyrilmaNedeniKategorisi?.ToString(),
            KullaniciId = t.KullaniciId
        }).ToList();
    }

    public new async Task<TerapistViewModel?> GetByIdAsync(int id)
    {
        var terapist = await _context.Terapistler
            .Include(t => t.UzmanlikAlaniKategorisi)
            .FirstOrDefaultAsync(t => t.Id == id);
        if (terapist == null) return null;

        return new TerapistViewModel
        {
            Id = terapist.Id,
            AdSoyad = terapist.AdSoyad,
            UzmanlikAlaniKategorisiId = terapist.UzmanlikAlaniKategorisiId,
            Telefon = terapist.Telefon ?? string.Empty,
            Email = terapist.Email ?? string.Empty,
            TcKimlikNo = terapist.TcKimlikNo,
            DogumTarihi = terapist.DogumTarihi,
            DogumYeri = terapist.DogumYeri,
            Cinsiyet = terapist.Cinsiyet,
            MezunOlduguOkul = terapist.MezunOlduguOkul,
            Bolum = terapist.Bolum,
            MezuniyetYili = terapist.MezuniyetYili,
            LisansDerecesi = terapist.LisansDerecesi,
            Sertifikalar = terapist.Sertifikalar,
            CalistigiYerler = terapist.CalistigiYerler,
            IseBaslamaTarihi = terapist.IseBaslamaTarihi,
            Pozisyon = terapist.Pozisyon,
            Adres = terapist.Adres,
            Sehir = terapist.Sehir,
            Ilce = terapist.Ilce,
            PostaKodu = terapist.PostaKodu,
            Fotograf = terapist.Fotograf,
            Maas = terapist.Maas,
            Not = terapist.Not,
            AktifMi = terapist.AktifMi,
            KurumdanAyrildiMi = terapist.KurumdanAyrildiMi,
            AyrilmaTarihi = terapist.AyrilmaTarihi,
            AyrilmaNedeni = terapist.AyrilmaNedeniKategorisi?.ToString(),
            KullaniciId = terapist.KullaniciId,
            OlusturmaTarihi = terapist.OlusturmaTarihi
        };
    }

    public async Task<bool> AddAsync(TerapistViewModel model, int userId)
    {
        return await _transactionService.ExecuteInTransactionWithRollbackAsync<int>(
            async () =>
            {
                // ✅ Benzersizlik kontrolü
                var uniquenessResult = await CheckUniquenessAsync(model);
                if (!uniquenessResult.Basarili)
                {
                    _logger.LogWarning("Terapist eklenemedi - benzersizlik hatası. Hatalar: {Hatalar}", 
                        string.Join(", ", uniquenessResult.Hatalar));
                    throw new BusinessRuleException($"Benzersizlik hatası: {string.Join(", ", uniquenessResult.Hatalar)}", "BENZERSIZLIK_HATASI", $"Benzersizlik hatası: {string.Join(", ", uniquenessResult.Hatalar)}");
                }

                // Uzmanlık alanı kontrolü
                var uzmanlikAlani = await _context.UzmanlikAlaniKategorileri
                    .FirstOrDefaultAsync(u => u.Id == model.UzmanlikAlaniKategorisiId && u.AktifMi);
                
                if (uzmanlikAlani == null)
                {
                    _logger.LogWarning("Geçersiz uzmanlık alanı kategorisi ID: {Id}", model.UzmanlikAlaniKategorisiId);
                    throw new BusinessRuleException("GEÇERSIZ_UZMANLIK_ALANI", "Geçersiz uzmanlık alanı seçildi.");
                }

                // ✅ AutoMapper kullanarak entity oluşturma
                var entity = _mapper.Map<Terapist>(model);
                
                // Ek alanları manuel set etme
                entity.AktifMi = true;
                entity.KurumdanAyrildiMi = false;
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

                await _unitOfWork.Terapistler.AddAsync(entity);
                await _unitOfWork.SaveChangesAsync(); // ✅ Veritabanına kaydet
                return entity.Id; // Return entity ID for success callback
            },
            "Terapist Ekleme",
            onSuccess: (entityId) =>
            {
                _logger.LogInformation("Terapist başarıyla eklendi. ID: {EntityId}", entityId);
                return Task.CompletedTask;
            },
            onError: (ex) =>
            {
                _logger.LogError(ex, "Terapist eklenirken hata oluştu");
                return Task.CompletedTask;
            }
        );
    }

    public async Task<bool> UpdateAsync(int id, TerapistViewModel model, int userId)
    {
        try
        {
            var entity = await _unitOfWork.Terapistler.GetByIdAsync(id);
            if (entity == null || !entity.AktifMi) return false;

            // 🔒 Concurrent Update Protection - Basit timestamp kontrolü
            if (entity.GuncellenmeTarihi.HasValue && model.GuncellenmeTarihi.HasValue)
            {
                if (entity.GuncellenmeTarihi.Value != model.GuncellenmeTarihi.Value)
                {
                    _logger.LogWarning("Concurrent update detected for Terapist ID: {Id}. Entity was modified by another user.", id);
                    return false; // Optimistic concurrency violation
                }
            }

            // ✅ Benzersizlik kontrolü (güncelleme için)
            var uniquenessResult = await CheckUniquenessAsync(model, id);
            if (!uniquenessResult.Basarili)
            {
                _logger.LogWarning("Terapist güncellenemedi - benzersizlik hatası. Hatalar: {Hatalar}", 
                    string.Join(", ", uniquenessResult.Hatalar));
                return false;
            }

            // Uzmanlık alanı kontrolü (değiştiyse)
            if (entity.UzmanlikAlaniKategorisiId != model.UzmanlikAlaniKategorisiId)
            {
                var uzmanlikAlani = await _context.UzmanlikAlaniKategorileri
                    .FirstOrDefaultAsync(u => u.Id == model.UzmanlikAlaniKategorisiId && u.AktifMi);
                
                if (uzmanlikAlani == null)
                {
                    _logger.LogWarning("Geçersiz uzmanlık alanı kategorisi ID: {Id}", model.UzmanlikAlaniKategorisiId);
                    return false;
                }
            }

            // ✅ AutoMapper kullanarak entity güncelleme
            _mapper.Map(model, entity);
            
            // Audit Bilgileri
            entity.GuncelleyenKullaniciId = userId;
            entity.GuncellenmeTarihi = DateTime.Now;

            await _unitOfWork.Terapistler.UpdateAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            
            _logger.LogInformation("Terapist güncellendi. ID: {Id}", id);
            
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Terapist güncellenirken hata oluştu");
            return false;
        }
    }

    public async Task<ServiceResult> DeleteAsync(int id, int userId)
    {
        try
        {
            var entity = await _unitOfWork.Terapistler.GetByIdAsync(id);
            if (entity == null) 
                return ServiceResult.Failure("Terapist bulunamadı.", ErrorCodes.TERAPIST_NOT_FOUND);
            
            if (!entity.AktifMi) 
                return ServiceResult.Failure("Terapist zaten silinmiş.", ErrorCodes.TERAPIST_ALREADY_INACTIVE);

            // 🔒 İş Kuralları Kontrolleri
            
            // 1. Aktif randevuları var mı?
            var aktifRandevular = await _context.Randevular
                .Where(r => r.TerapistId == id && r.AktifMi && r.Baslangic > DateTime.Now)
                .CountAsync();

            if (aktifRandevular > 0)
            {
                throw BusinessRuleExceptions.TerapistHasActiveAppointments(id, aktifRandevular);
            }

            // ✅ Tüm kontroller geçti, terapist silinebilir
            entity.AktifMi = false;
            entity.GuncelleyenKullaniciId = userId;
            entity.GuncellenmeTarihi = DateTime.Now;

            await _unitOfWork.Terapistler.UpdateAsync(entity);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("Terapist başarıyla silindi. Terapist ID: {TerapistId}, Ad: {AdSoyad}", 
                id, entity.AdSoyad);
            
            return ServiceResult.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Terapist silinirken hata oluştu. Terapist ID: {TerapistId}", id);
            return ServiceResult.Failure("Terapist silinirken bir hata oluştu.", ErrorCodes.DATABASE_ERROR);
        }
    }

    /// <summary>
    /// 🚪 Kurumdan ayrılan terapistleri getirir
    /// </summary>
    public async Task<List<TerapistViewModel>> GetKurumdanAyrilanlarAsync()
    {
        var terapistler = await _context.Terapistler
            .IgnoreQueryFilters() // ✅ Global filter'ı atla
            .Include(t => t.UzmanlikAlaniKategorisi) // ✅ Eager loading eklendi
            .Where(t => t.KurumdanAyrildiMi && !t.AktifMi)
            .ToListAsync();
            
        return terapistler.Select(t => new TerapistViewModel
        {
            Id = t.Id,
            AdSoyad = t.AdSoyad,
            UzmanlikAlaniKategorisiId = t.UzmanlikAlaniKategorisiId,
            UzmanlikAlaniAdi = t.UzmanlikAlaniKategorisi?.Ad, // ✅ Navigation property kullanımı
            Telefon = t.Telefon ?? string.Empty,
            Email = t.Email ?? string.Empty,
            // 🆔 Özlük Bilgileri
            TcKimlikNo = t.TcKimlikNo,
            DogumTarihi = t.DogumTarihi,
            DogumYeri = t.DogumYeri,
            Cinsiyet = t.Cinsiyet,
            // 🎓 Eğitim Bilgileri
            MezunOlduguOkul = t.MezunOlduguOkul,
            Bolum = t.Bolum,
            MezuniyetYili = t.MezuniyetYili,
            LisansDerecesi = t.LisansDerecesi,
            Sertifikalar = t.Sertifikalar,
            // 💼 İş Deneyimi
            CalistigiYerler = t.CalistigiYerler,
            IseBaslamaTarihi = t.IseBaslamaTarihi,
            Pozisyon = t.Pozisyon,
            // 📍 Adres Bilgileri
            Adres = t.Adres,
            Sehir = t.Sehir,
            Ilce = t.Ilce,
            PostaKodu = t.PostaKodu,
            // 📸 Fotoğraf
            Fotograf = t.Fotograf,
            // 💰 Maaş Bilgileri
            Maas = t.Maas,
            Not = t.Not,
            AktifMi = t.AktifMi,
            KurumdanAyrildiMi = t.KurumdanAyrildiMi,
            AyrilmaTarihi = t.AyrilmaTarihi,
            AyrilmaNedeni = t.AyrilmaNedeniKategorisi?.ToString(),
            KullaniciId = t.KullaniciId,
            OlusturmaTarihi = t.OlusturmaTarihi
        }).ToList();
    }

    /// <summary>
    /// 🚪 Terapisti kurumdan ayrıldı olarak işaretler - İş kuralları ile güvenli
    /// </summary>
    public async Task<bool> KurumdanAyrildiAsync(int id, string ayrilmaNedeni, DateTime? ayrilmaTarihi, int userId, string? ayrilmaDetayi = null)
    {
        try
        {
            var terapist = await _unitOfWork.Terapistler.GetByIdAsync(id);
            if (terapist == null || !terapist.AktifMi || terapist.KurumdanAyrildiMi) return false;

            // 🔒 İş Kuralları Kontrolleri
            
            // 1. Aktif randevuları var mı?
            var aktifRandevular = await _context.Randevular
                .Where(r => r.TerapistId == id && r.AktifMi && r.Baslangic > DateTime.Now)
                .CountAsync();

            if (aktifRandevular > 0)
            {
                _logger.LogWarning("Terapist kurumdan ayrılamaz - aktif randevuları var. Terapist ID: {Id}, Aktif Randevu Sayısı: {Count}", id, aktifRandevular);
                return false;
            }

            // 2. Atanmış danışanları var mı? (Bu kontrol kaldırıldı - Danisan-Terapist ilişkisi doğrudan değil)

            // 3. Devam eden grup seansları var mı? (Bu kontrol kaldırıldı - GrupSeansiKatilimci modeli TerapistId içermiyor)



            // ✅ Tüm kontroller geçti, terapist ayrılabilir
            var ayrilmaTarihiValue = ayrilmaTarihi ?? DateTime.Today;
            terapist.KurumdanAyrildiMi = true;
            terapist.AktifMi = false;
            terapist.AyrilmaTarihi = ayrilmaTarihiValue;
            terapist.AyrilmaDetayi = ayrilmaDetayi; // Ayrılma nedeni detay olarak kaydediliyor
            terapist.AyrilmaIsleminiYapanKullaniciId = userId;
            terapist.AyrilmaIslemTarihi = DateTime.Now;
            terapist.GuncelleyenKullaniciId = userId;
            terapist.GuncellenmeTarihi = DateTime.Now;

            await _unitOfWork.Terapistler.UpdateAsync(terapist);
            await _unitOfWork.SaveChangesAsync();

            // 📝 Ayrılma geçmişine kaydet
            var ayrilmaGecmisiService = new AyrilmaGecmisiService(_context, _loggerFactory.CreateLogger<AyrilmaGecmisiService>());
            await ayrilmaGecmisiService.AyrilmaKaydiOlusturAsync(
                id, 
                "Terapist", 
                ayrilmaTarihiValue, 
                null, // Ayrılma nedeni kategorisi (enum) - şimdilik null
                ayrilmaDetayi, // Ayrılma detayı (string)
                userId);

            _logger.LogInformation("Terapist başarıyla kurumdan ayrıldı. Terapist ID: {Id}, Ad: {AdSoyad}, Tarih: {AyrilmaTarihi}", 
                id, terapist.AdSoyad, terapist.AyrilmaTarihi);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Terapist kurumdan ayrıldı olarak işaretlenirken hata oluştu. Terapist ID: {Id}", id);
            return false;
        }
    }

    /// <summary>
    /// ✅ Terapisti tekrar aktif eder
    /// </summary>
    public async Task<bool> TekrarAktifEtAsync(int id, int userId, string? tekrarAktifEtmeNedeni = null)
    {
        try
        {
            // Global query filter'ı atla - kurumdan ayrılan terapistleri de getirebilmek için
            var entity = await _context.Terapistler
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(t => t.Id == id);
            if (entity == null || !entity.KurumdanAyrildiMi) return false;

            // 📝 Ayrılma geçmişine tekrar aktif etme kaydı ekle
            await _ayrilmaGecmisiService.TekrarAktifEtmeKaydiOlusturAsync(
                id, 
                "Terapist", 
                tekrarAktifEtmeNedeni, 
                userId);

            entity.KurumdanAyrildiMi = false;
            entity.AktifMi = true; // Global filter'da görünmesi için
            // ⚠️ Ayrılma bilgilerini silmiyoruz - geçmişte kalacak (DanisanService gibi)
            entity.GuncelleyenKullaniciId = userId;
            entity.GuncellenmeTarihi = DateTime.Now;

            await _unitOfWork.Terapistler.UpdateAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            
            _logger.LogInformation("Terapist tekrar aktif edildi. ID: {Id}, Ad: {AdSoyad}", id, entity.AdSoyad);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Terapist tekrar aktif edilirken hata oluştu. ID: {Id}", id);
            return false;
        }
    }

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

            var query = _context.Terapistler
                .IgnoreQueryFilters() // Soft delete'li kayıtları da kontrol et
                .Where(t => t.TcKimlikNo == tcKimlikNo);

            if (excludeId.HasValue)
            {
                query = query.Where(t => t.Id != excludeId.Value);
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

            var query = _context.Terapistler
                .IgnoreQueryFilters() // Soft delete'li kayıtları da kontrol et
                .Where(t => t.Email == email);

            if (excludeId.HasValue)
            {
                query = query.Where(t => t.Id != excludeId.Value);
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

            var query = _context.Terapistler
                .IgnoreQueryFilters() // Soft delete'li kayıtları da kontrol et
                .Where(t => t.Telefon == telefon);

            if (excludeId.HasValue)
            {
                query = query.Where(t => t.Id != excludeId.Value);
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
    public async Task<BenzersizlikKontrolSonucu> CheckUniquenessAsync(TerapistViewModel model, int? excludeId = null)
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

    #endregion
} 