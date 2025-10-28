using Microsoft.EntityFrameworkCore;
using RehabilitasyonRandevuSistemi.Data;
using RehabilitasyonRandevuSistemi.Models;
using RehabilitasyonRandevuSistemi.Models.Enums;
using Microsoft.Extensions.Logging;

namespace RehabilitasyonRandevuSistemi.Services
{
    /// <summary>
    /// Ayrılma geçmişi yönetim servisi - Basitleştirilmiş versiyon
    /// </summary>
    public class AyrilmaGecmisiService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<AyrilmaGecmisiService> _logger;

        public AyrilmaGecmisiService(ApplicationDbContext context, ILogger<AyrilmaGecmisiService> logger)
        {
            _context = context;
            if (logger == null)
            {
                throw new ArgumentNullException(nameof(logger), "Logger cannot be null");
            }
            _logger = logger;
        }

        /// <summary>
        /// Ayrılma geçmişi kaydı oluşturur
        /// </summary>
        public async Task<bool> AyrilmaKaydiOlusturAsync(
            int entityId, 
            string entityType, 
            DateTime ayrilmaTarihi, 
            AyrilmaNedeni? ayrilmaNedeni, 
            string? ayrilmaDetayi, 
            int? ayrilmaIsleminiYapanKullaniciId)
        {
            try
            {
                var ayrilmaKaydi = new AyrilmaGecmisi
                {
                    EntityId = entityId,
                    EntityType = entityType,
                    AyrilmaTarihi = ayrilmaTarihi,
                    AyrilmaNedeniKategorisi = ayrilmaNedeni,
                    AyrilmaDetayi = ayrilmaDetayi,
                    AyrilmaIsleminiYapanKullaniciId = ayrilmaIsleminiYapanKullaniciId,
                    AyrilmaIslemTarihi = DateTime.Now,
                    OlusturanKullaniciId = ayrilmaIsleminiYapanKullaniciId ?? 1,
                    OlusturmaTarihi = DateTime.Now
                };

                _context.AyrilmaGecmisi.Add(ayrilmaKaydi);
                await _context.SaveChangesAsync();

                _logger?.LogInformation("Ayrılma geçmişi kaydı oluşturuldu. Entity: {EntityType} ID: {EntityId}", 
                    entityType, entityId);
                return true;
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Ayrılma geçmişi kaydı oluşturulurken hata oluştu. Entity: {EntityType} ID: {EntityId}", 
                    entityType, entityId);
                return false;
            }
        }

        /// <summary>
        /// Tekrar aktif etme kaydı oluşturur
        /// </summary>
        public async Task<bool> TekrarAktifEtmeKaydiOlusturAsync(
            int entityId, 
            string entityType, 
            string? tekrarAktifEtmeNedeni, 
            int? tekrarAktifEdenKullaniciId)
        {
            try
            {
                // Basit bir kayıt oluştur - tekrar aktif etme için
                var ayrilmaKaydi = new AyrilmaGecmisi
                {
                    EntityId = entityId,
                    EntityType = entityType,
                    AyrilmaTarihi = DateTime.Today,
                    AyrilmaNedeniKategorisi = null,
                    AyrilmaDetayi = $"Tekrar aktif edildi: {tekrarAktifEtmeNedeni}",
                    AyrilmaIsleminiYapanKullaniciId = tekrarAktifEdenKullaniciId,
                    AyrilmaIslemTarihi = DateTime.Now,
                    OlusturanKullaniciId = tekrarAktifEdenKullaniciId ?? 1,
                    OlusturmaTarihi = DateTime.Now
                };

                _context.AyrilmaGecmisi.Add(ayrilmaKaydi);
                await _context.SaveChangesAsync();

                _logger?.LogInformation("Tekrar aktif etme kaydı oluşturuldu. Entity: {EntityType} ID: {EntityId}", 
                    entityType, entityId);
                return true;
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Tekrar aktif etme kaydı oluşturulurken hata oluştu. Entity: {EntityType} ID: {EntityId}", 
                    entityType, entityId);
                return false;
            }
        }

        /// <summary>
        /// Entity'nin ayrılma geçmişini getirir
        /// </summary>
        public async Task<List<AyrilmaGecmisi>> GetEntityAyrilmaGecmisiAsync(int entityId, string entityType)
        {
            try
            {
                return await _context.AyrilmaGecmisi
                    .Where(ag => ag.EntityId == entityId && ag.EntityType == entityType)
                    .Include(ag => ag.AyrilmaIsleminiYapanKullanici)
                    .OrderByDescending(ag => ag.AyrilmaTarihi)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Entity ayrılma geçmişi getirilirken hata oluştu. Entity: {EntityType} ID: {EntityId}", 
                    entityType, entityId);
                return new List<AyrilmaGecmisi>();
            }
        }

        /// <summary>
        /// Tüm ayrılma geçmişini getirir
        /// </summary>
        public async Task<List<AyrilmaGecmisi>> GetTumAyrilmaGecmisiAsync(
            DateTime? baslangicTarihi = null, 
            DateTime? bitisTarihi = null, 
            string? entityType = null)
        {
            try
            {
                var query = _context.AyrilmaGecmisi
                    .Include(ag => ag.AyrilmaIsleminiYapanKullanici)
                    .AsQueryable();

                if (baslangicTarihi.HasValue)
                    query = query.Where(ag => ag.AyrilmaTarihi >= baslangicTarihi.Value);

                if (bitisTarihi.HasValue)
                    query = query.Where(ag => ag.AyrilmaTarihi <= bitisTarihi.Value);

                if (!string.IsNullOrEmpty(entityType))
                    query = query.Where(ag => ag.EntityType == entityType);

                return await query
                    .OrderByDescending(ag => ag.AyrilmaTarihi)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Tüm ayrılma geçmişi getirilirken hata oluştu");
                return new List<AyrilmaGecmisi>();
            }
        }
    }
}
