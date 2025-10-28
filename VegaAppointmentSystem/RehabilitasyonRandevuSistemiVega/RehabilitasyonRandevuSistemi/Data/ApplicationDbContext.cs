using Microsoft.EntityFrameworkCore;
using RehabilitasyonRandevuSistemi.Models;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.Extensions.Logging;
using System.Linq.Expressions;

namespace RehabilitasyonRandevuSistemi.Data;

/// <summary>
/// 🗄️ Ana veritabanı context sınıfı
/// </summary>
public class ApplicationDbContext : DbContext
{
    private readonly ILogger<ApplicationDbContext> _logger;

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options, ILogger<ApplicationDbContext> logger)
        : base(options)
    {
        _logger = logger;
    }

    // 📊 Entity DbSet'leri
    public DbSet<Danisan> Danisanlar { get; set; }
    public DbSet<Terapist> Terapistler { get; set; }
    public DbSet<Randevu> Randevular { get; set; }
    // SeansTipi kaldırıldı - artık Terapist.UzmanlikAlani kullanılıyor
    public DbSet<UzmanlikAlaniKategorisi> UzmanlikAlaniKategorileri { get; set; }
    public DbSet<Odeme> Odemeler { get; set; }
    public DbSet<TerapistIzinBildirim> TerapistIzinBildirimleri { get; set; }
    public DbSet<DanisanTerapistDegisiklikLog> DanisanTerapistDegisiklikLoglar { get; set; }
    public DbSet<Rol> Roller { get; set; }
    public DbSet<Kullanici> Kullanicilar { get; set; }
    // RandevuDurumu artık enum olarak kullanılıyor, DbSet gerekmiyor
    public DbSet<SeansNotu> SeansNotlari { get; set; }
    public DbSet<Personel> Personeller { get; set; }
    public DbSet<PersonelDevamsizlik> PersonelDevamsizliklar { get; set; }
    public DbSet<PersonelIzin> PersonelIzinler { get; set; }
    public DbSet<PersonelMaas> PersonelMaaslar { get; set; }
    
    // Terapist ve Danışan takip modelleri
    public DbSet<TerapistDevamsizlik> TerapistDevamsizliklar { get; set; }
    public DbSet<DanisanDevamsizlik> DanisanDevamsizliklar { get; set; }
    public DbSet<DevamsizlikAuditLog> DevamsizlikAuditLoglar { get; set; }
    public DbSet<TerapistIzin> TerapistIzinler { get; set; }
    public DbSet<TerapistMaas> TerapistMaaslar { get; set; }
    
    // Aile toplantıları ve gelişim raporları
    public DbSet<AileToplantisi> AileToplantilari { get; set; }
    
    // AGTE (Ankara Gelişim Tarama Envanteri) testi - Basit versiyon
    public DbSet<AGTESimpleResult> AGTESimpleResults { get; set; }
    
    // Duyu Motor Test
    public DbSet<DuyuMotorTestResult> DuyuMotorTestResults { get; set; }
    
    // 🧠 Duyusal İşlem Testi
    public DbSet<DuyusalIslemTesti> DuyusalIslemTestleri { get; set; }
    
    // Test ve değerlendirme modelleri
    public DbSet<Test> Tests { get; set; }
    public DbSet<TestSonucu> TestSonuclari { get; set; }
    public DbSet<AileToplantisiKatilimci> AileToplantisiKatilimcilar { get; set; }
    public DbSet<DanisanGelisimRaporu> DanisanGelisimRaporlari { get; set; }
    
    // Rapor şablonları
    public DbSet<RaporSablonu> RaporSablonlari { get; set; }
    
    // Ev ödevleri
    public DbSet<EvOdevi> EvOdevleri { get; set; }
    
    // Ayrılma geçmişi
    public DbSet<AyrilmaGecmisi> AyrilmaGecmisi { get; set; }
    
    // Ev ödevi dosyaları
    public DbSet<EvOdeviDosya> EvOdeviDosyalari { get; set; }
    
    // Doktor yönetimi
    public DbSet<Doktor> Doktorlar { get; set; }
    public DbSet<DanisanDoktor> DanisanDoktorlar { get; set; }
    
    // Randevu aktarım logları
    public DbSet<RandevuAktarimLog> RandevuAktarimLoglar { get; set; }

    // Değerlendirme formları
    public DbSet<DegerlendirmeFormu> DegerlendirmeFormlari { get; set; }
    
    // Grup seansı katılımcıları
    public DbSet<GrupSeansiKatilimci> GrupSeansiKatilimcilar { get; set; }
    
    // 💰 Gider Paneli Modelleri
    public DbSet<Gider> Giderler { get; set; }
    public DbSet<GiderKategorisi> GiderKategorileri { get; set; }
    
    // Doktor raporları
    public DbSet<DoktorRaporu> DoktorRaporlari { get; set; }
    
    // Randevu renk ayarları
    public DbSet<RandevuRenkAyarlari> RandevuRenkAyarlari { get; set; }
    
    // 🔔 Bildirim sistemi
    public DbSet<Bildirim> Bildirimler { get; set; }
    public DbSet<BildirimAyarlari> BildirimAyarlari { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // 🔧 Global query filters
        ConfigureGlobalFilters(modelBuilder);

        // 📊 Index'ler
        ConfigureIndexes(modelBuilder);

        // 🔗 İlişkiler
        ConfigureRelationships(modelBuilder);

        // ✅ Constraint'ler
        ConfigureConstraints(modelBuilder);

        // 🎯 Seed data
        ConfigureSeedData(modelBuilder);

        // 💰 Gider Paneli Model Konfigürasyonları
        ConfigureGiderKategorisi(modelBuilder);
        ConfigureGider(modelBuilder);
        
        // 🧠 Bebeklik Çağı Duyu Profili Model Konfigürasyonları - GEÇİCİ OLARAK DEVRE DIŞI
        // ConfigureBebeklikCagiDuyuProfili(modelBuilder);
        
    }

    /// <summary>
    /// 🔧 Global query filters
    /// </summary>
    private void ConfigureGlobalFilters(ModelBuilder modelBuilder)
    {
        // Aktif kayıtlar için global filter (kurumdan ayrılmamış)
        // Not: Ayrılan danışanlar için AktifMi = false olacak ama global filter'da görünmeyecek
        modelBuilder.Entity<Danisan>().HasQueryFilter(e => e.AktifMi && !e.KurumdanAyrildiMi); // ✅ Hem AktifMi hem de KurumdanAyrildiMi kontrolü
        modelBuilder.Entity<Terapist>().HasQueryFilter(e => !e.KurumdanAyrildiMi); // ✅ KurumdanAyrildiMi kontrolüne geçildi
        // SeansTipi kaldırıldı - artık Terapist.UzmanlikAlani kullanılıyor
        modelBuilder.Entity<Odeme>().HasQueryFilter(e => e.AktifMi);
        modelBuilder.Entity<Rol>().HasQueryFilter(e => e.AktifMi);
        modelBuilder.Entity<Kullanici>().HasQueryFilter(e => e.AktifMi);
        modelBuilder.Entity<Randevu>().HasQueryFilter(e => e.AktifMi);
        modelBuilder.Entity<Personel>().HasQueryFilter(e => e.AktifMi);
        // Devamsızlık kayıtları için sadece AktifMi kontrolü - geçmiş verilere erişim için
        modelBuilder.Entity<PersonelDevamsizlik>().HasQueryFilter(e => e.AktifMi);
        modelBuilder.Entity<TerapistDevamsizlik>().HasQueryFilter(e => e.AktifMi);
        modelBuilder.Entity<DanisanDevamsizlik>().HasQueryFilter(e => e.AktifMi);
        
        // İzin ve maaş kayıtları için parent entity kontrolü korunuyor
        modelBuilder.Entity<PersonelIzin>().HasQueryFilter(e => e.Personel != null && e.Personel.AktifMi);
        modelBuilder.Entity<PersonelMaas>().HasQueryFilter(e => e.Personel != null && e.Personel.AktifMi);
        modelBuilder.Entity<TerapistIzin>().HasQueryFilter(e => e.Terapist != null && !e.Terapist.KurumdanAyrildiMi);
        modelBuilder.Entity<TerapistMaas>().HasQueryFilter(e => e.Terapist != null && !e.Terapist.KurumdanAyrildiMi);
        
        // RandevuAktarimLog için global filter - Kullanici ile ilişkili
        modelBuilder.Entity<RandevuAktarimLog>().HasQueryFilter(e => e.AktifMi);
        
        // Doktor raporları için global filter
        modelBuilder.Entity<DoktorRaporu>().HasQueryFilter(e => e.AktifMi);
        
        // Aile toplantıları ve gelişim raporları için global filter'lar
        modelBuilder.Entity<AileToplantisi>().HasQueryFilter(e => e.AktifMi);
        modelBuilder.Entity<DanisanGelisimRaporu>().HasQueryFilter(e => e.AktifMi);
        
        // Ev ödevleri için global filter'lar
        modelBuilder.Entity<EvOdevi>().HasQueryFilter(e => e.AktifMi);
        modelBuilder.Entity<EvOdeviDosya>().HasQueryFilter(e => e.AktifMi);
        
        // Seans notları için global filter
        modelBuilder.Entity<SeansNotu>().HasQueryFilter(e => e.AktifMi);
        
        // Bebeklik çağı duyu profili için global filter'lar - GEÇİCİ OLARAK DEVRE DIŞI
        // modelBuilder.Entity<BebeklikCagiDuyuProfili>().HasQueryFilter(e => e.AktifMi);
    }

    /// <summary>
    /// 📊 Index'leri yapılandır
    /// </summary>
    private void ConfigureIndexes(ModelBuilder modelBuilder)
    {
        // Danisan index'leri
        modelBuilder.Entity<Danisan>()
            .HasIndex(e => e.AdSoyad)
            .HasDatabaseName("IX_Danisanlar_AdSoyad");

        modelBuilder.Entity<Danisan>()
            .HasIndex(e => e.Telefon)
            .HasDatabaseName("IX_Danisanlar_Telefon");


        // Terapist index'leri
        modelBuilder.Entity<Terapist>()
            .HasIndex(e => e.AdSoyad)
            .HasDatabaseName("IX_Terapistler_AdSoyad");

        modelBuilder.Entity<Terapist>()
            .HasIndex(e => e.Telefon)
            .HasDatabaseName("IX_Terapistler_Telefon");

        // Randevu index'leri
        modelBuilder.Entity<Randevu>()
            .HasIndex(e => e.Baslangic)
            .HasDatabaseName("IX_Randevular_Baslangic");

        modelBuilder.Entity<Randevu>()
            .HasIndex(e => new { e.DanisanId, e.Baslangic })
            .HasDatabaseName("IX_Randevular_DanisanId_Baslangic");

        modelBuilder.Entity<Randevu>()
            .HasIndex(e => new { e.TerapistId, e.Baslangic })
            .HasDatabaseName("IX_Randevular_TerapistId_Baslangic");

        modelBuilder.Entity<Randevu>()
            .HasIndex(e => e.RandevuDurumu)
            .HasDatabaseName("IX_Randevular_RandevuDurumu");

        // Kullanici index'leri
        modelBuilder.Entity<Kullanici>()
            .HasIndex(e => e.KullaniciAdi)
            .IsUnique()
            .HasDatabaseName("IX_Kullanicilar_KullaniciAdi");


        // Odeme index'leri
        modelBuilder.Entity<Odeme>()
            .HasIndex(e => e.Tarih)
            .HasDatabaseName("IX_Odemeler_Tarih");

        // Personel index'leri
        modelBuilder.Entity<Personel>()
            .HasIndex(e => e.Ad)
            .HasDatabaseName("IX_Personeller_Ad");

        modelBuilder.Entity<Personel>()
            .HasIndex(e => e.Soyad)
            .HasDatabaseName("IX_Personeller_Soyad");

        modelBuilder.Entity<Personel>()
            .HasIndex(e => e.TcKimlikNo)
            .HasDatabaseName("IX_Personeller_TcKimlikNo");

        modelBuilder.Entity<Personel>()
            .HasIndex(e => e.PersonelKategorisi)
            .HasDatabaseName("IX_Personeller_PersonelKategorisi");

        modelBuilder.Entity<Personel>()
            .HasIndex(e => e.Departman)
            .HasDatabaseName("IX_Personeller_Departman");

        // PersonelDevamsizlik index'leri
        modelBuilder.Entity<PersonelDevamsizlik>()
            .HasIndex(e => new { e.PersonelId, e.Tarih })
            .HasDatabaseName("IX_PersonelDevamsizliklar_PersonelId_Tarih");

        // PersonelIzin index'leri
        modelBuilder.Entity<PersonelIzin>()
            .HasIndex(e => new { e.PersonelId, e.BaslangicTarihi })
            .HasDatabaseName("IX_PersonelIzinler_PersonelId_BaslangicTarihi");

        // PersonelMaas index'leri
        modelBuilder.Entity<PersonelMaas>()
            .HasIndex(e => new { e.PersonelId, e.MaasTarihi })
            .HasDatabaseName("IX_PersonelMaaslar_PersonelId_MaasTarihi");

        // TerapistDevamsizlik index'leri
        modelBuilder.Entity<TerapistDevamsizlik>()
            .HasIndex(e => new { e.TerapistId, e.Tarih })
            .HasDatabaseName("IX_TerapistDevamsizliklar_TerapistId_Tarih");

        // 🔔 Bildirim sistemi index'leri
        modelBuilder.Entity<Bildirim>()
            .HasIndex(e => new { e.AliciKullaniciId, e.OkunduMu, e.OlusturmaTarihi })
            .HasDatabaseName("IX_Bildirimler_AliciKullaniciId_OkunduMu_OlusturmaTarihi");

        modelBuilder.Entity<Bildirim>()
            .HasIndex(e => e.IlgiliEntityTipi)
            .HasDatabaseName("IX_Bildirimler_IlgiliEntityTipi");

        modelBuilder.Entity<Bildirim>()
            .HasIndex(e => new { e.Tip, e.Oncelik })
            .HasDatabaseName("IX_Bildirimler_Tip_Oncelik");

        modelBuilder.Entity<Bildirim>()
            .HasIndex(e => e.OlusturmaTarihi)
            .HasDatabaseName("IX_Bildirimler_OlusturmaTarihi");

        // BildirimAyarlari index'leri
        modelBuilder.Entity<BildirimAyarlari>()
            .HasIndex(e => e.KullaniciId)
            .IsUnique()
            .HasDatabaseName("IX_BildirimAyarlari_KullaniciId");

        // DanisanDevamsizlik index'leri
        modelBuilder.Entity<DanisanDevamsizlik>()
            .HasIndex(e => new { e.DanisanId, e.Tarih })
            .HasDatabaseName("IX_DanisanDevamsizliklar_DanisanId_Tarih");

        // TerapistIzin index'leri
        modelBuilder.Entity<TerapistIzin>()
            .HasIndex(e => new { e.TerapistId, e.BaslangicTarihi })
            .HasDatabaseName("IX_TerapistIzinler_TerapistId_BaslangicTarihi");

        // TerapistMaas index'leri
        modelBuilder.Entity<TerapistMaas>()
            .HasIndex(e => new { e.TerapistId, e.OdemeTarihi })
            .HasDatabaseName("IX_TerapistMaaslar_TerapistId_OdemeTarihi");

        modelBuilder.Entity<Odeme>()
            .HasIndex(e => e.DanisanId)
            .HasDatabaseName("IX_Odemeler_DanisanId");

        // DoktorRaporu index'leri
        modelBuilder.Entity<DoktorRaporu>()
            .HasIndex(e => e.DanisanId)
            .HasDatabaseName("IX_DoktorRaporlari_DanisanId");

        modelBuilder.Entity<DoktorRaporu>()
            .HasIndex(e => e.TerapistId)
            .HasDatabaseName("IX_DoktorRaporlari_TerapistId");

        modelBuilder.Entity<DoktorRaporu>()
            .HasIndex(e => e.RaporNumarasi)
            .IsUnique()
            .HasDatabaseName("IX_DoktorRaporlari_RaporNumarasi");

        modelBuilder.Entity<DoktorRaporu>()
            .HasIndex(e => e.RaporTarihi)
            .HasDatabaseName("IX_DoktorRaporlari_RaporTarihi");

        // 🚀 Performance Optimization - Missing Indexes
        // Odemeler tablosu için eksik index'ler
        modelBuilder.Entity<Odeme>()
                .HasIndex(e => e.OdemeAlindi)
            .HasDatabaseName("IX_Odemeler_Odendi");

        // Randevular tablosu için eksik index'ler
        modelBuilder.Entity<Randevu>()
            .HasIndex(e => e.OdemeAlindi)
            .HasDatabaseName("IX_Randevular_OdemeAlindi");

        // Devamsizlik tabloları için eksik index'ler
        modelBuilder.Entity<DanisanDevamsizlik>()
            .HasIndex(e => e.DevamsizlikTuru)
            .HasDatabaseName("IX_DanisanDevamsizliklar_DevamsizlikTuru");

        modelBuilder.Entity<TerapistDevamsizlik>()
            .HasIndex(e => e.DevamsizlikTuru)
            .HasDatabaseName("IX_TerapistDevamsizliklar_DevamsizlikTuru");

        modelBuilder.Entity<PersonelDevamsizlik>()
            .HasIndex(e => e.DevamsizlikTuru)
            .HasDatabaseName("IX_PersonelDevamsizliklar_DevamsizlikTuru");

        // Performans için ek index'ler
        modelBuilder.Entity<DanisanDevamsizlik>()
            .HasIndex(e => new { e.Tarih, e.AktifMi })
            .HasDatabaseName("IX_DanisanDevamsizliklar_Tarih_AktifMi");

        modelBuilder.Entity<TerapistDevamsizlik>()
            .HasIndex(e => new { e.Tarih, e.AktifMi })
            .HasDatabaseName("IX_TerapistDevamsizliklar_Tarih_AktifMi");

        modelBuilder.Entity<PersonelDevamsizlik>()
            .HasIndex(e => new { e.Tarih, e.AktifMi })
            .HasDatabaseName("IX_PersonelDevamsizliklar_Tarih_AktifMi");

        // Mazeret durumu için index
        modelBuilder.Entity<DanisanDevamsizlik>()
            .HasIndex(e => new { e.MazeretliMi, e.AktifMi })
            .HasDatabaseName("IX_DanisanDevamsizliklar_MazeretliMi_AktifMi");

        modelBuilder.Entity<TerapistDevamsizlik>()
            .HasIndex(e => new { e.MazeretliMi, e.AktifMi })
            .HasDatabaseName("IX_TerapistDevamsizliklar_MazeretliMi_AktifMi");

        modelBuilder.Entity<PersonelDevamsizlik>()
            .HasIndex(e => new { e.MazeretliMi, e.AktifMi })
            .HasDatabaseName("IX_PersonelDevamsizliklar_MazeretliMi_AktifMi");

        // Audit log için index'ler
        modelBuilder.Entity<DevamsizlikAuditLog>()
            .HasIndex(e => new { e.DevamsizlikId, e.Tip })
            .HasDatabaseName("IX_DevamsizlikAuditLoglar_DevamsizlikId_Tip");

        modelBuilder.Entity<DevamsizlikAuditLog>()
            .HasIndex(e => new { e.OlusturmaTarihi, e.AktifMi })
            .HasDatabaseName("IX_DevamsizlikAuditLoglar_OlusturmaTarihi_AktifMi");

        modelBuilder.Entity<DevamsizlikAuditLog>()
            .HasIndex(e => new { e.IslemTuru, e.IslemSonucu })
            .HasDatabaseName("IX_DevamsizlikAuditLoglar_IslemTuru_IslemSonucu");

        // İzin tabloları için eksik index'ler
        modelBuilder.Entity<TerapistIzin>()
            .HasIndex(e => e.Durum)
            .HasDatabaseName("IX_TerapistIzinler_Durum");

        modelBuilder.Entity<PersonelIzin>()
            .HasIndex(e => e.Durum)
            .HasDatabaseName("IX_PersonelIzinler_Durum");

        // Danışan kurumdan ayrıldı mı kontrolü için index
        modelBuilder.Entity<Danisan>()
            .HasIndex(e => e.KurumdanAyrildiMi)
            .HasDatabaseName("IX_Danisanlar_KurumdanAyrildiMi");

        // AyrilmaGecmisi index'leri
        modelBuilder.Entity<AyrilmaGecmisi>()
            .HasIndex(e => new { e.EntityId, e.EntityType })
            .HasDatabaseName("IX_AyrilmaGecmisi_EntityId_EntityType");

        modelBuilder.Entity<AyrilmaGecmisi>()
            .HasIndex(e => e.AyrilmaTarihi)
            .HasDatabaseName("IX_AyrilmaGecmisi_AyrilmaTarihi");

        modelBuilder.Entity<AyrilmaGecmisi>()
            .HasIndex(e => e.EntityType)
            .HasDatabaseName("IX_AyrilmaGecmisi_EntityType");

    }

    /// <summary>
    /// 🔗 İlişkileri yapılandır
    /// </summary>
    private void ConfigureRelationships(ModelBuilder modelBuilder)
    {

        // Randevu ilişkileri
        modelBuilder.Entity<Randevu>()
            .HasOne(r => r.Danisan)
            .WithMany(d => d.Randevular)
            .HasForeignKey(r => r.DanisanId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Randevu>()
            .HasOne(r => r.Terapist)
            .WithMany(t => t.Randevular)
            .HasForeignKey(r => r.TerapistId)
            .OnDelete(DeleteBehavior.Restrict);

        // SeansTipi ilişkisi kaldırıldı - artık Terapist.UzmanlikAlani kullanılıyor


        // Randevu - Kullanıcı ilişkileri
        modelBuilder.Entity<Randevu>()
            .HasOne(r => r.OlusturanKullanici)
            .WithMany()
            .HasForeignKey(r => r.OlusturanKullaniciId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Randevu>()
            .HasOne(r => r.GuncelleyenKullanici)
            .WithMany()
            .HasForeignKey(r => r.GuncelleyenKullaniciId)
            .OnDelete(DeleteBehavior.Restrict);

        // Kullanici - Rol ilişkisi
        modelBuilder.Entity<Kullanici>()
            .HasOne(k => k.Rol)
            .WithMany(r => r.Kullanicilar)
            .HasForeignKey(k => k.RolId)
            .OnDelete(DeleteBehavior.Restrict);

        // 🔔 Bildirim sistemi ilişkileri
        modelBuilder.Entity<Bildirim>()
            .HasOne(b => b.AliciKullanici)
            .WithMany()
            .HasForeignKey(b => b.AliciKullaniciId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Bildirim>()
            .HasOne(b => b.OlusturanKullanici)
            .WithMany()
            .HasForeignKey(b => b.OlusturanKullaniciId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<BildirimAyarlari>()
            .HasOne(ba => ba.Kullanici)
            .WithOne()
            .HasForeignKey<BildirimAyarlari>(ba => ba.KullaniciId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<BildirimAyarlari>()
            .HasOne(ba => ba.OlusturanKullanici)
            .WithMany()
            .HasForeignKey(ba => ba.OlusturanKullaniciId)
            .OnDelete(DeleteBehavior.Restrict);

        // Odeme ilişkileri
        modelBuilder.Entity<Odeme>()
            .HasOne(o => o.Danisan)
            .WithMany(d => d.Odemeler)
            .HasForeignKey(o => o.DanisanId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Odeme>()
            .HasOne(o => o.Randevu)
            .WithMany(r => r.Odemeler)
            .HasForeignKey(o => o.RandevuId)
            .OnDelete(DeleteBehavior.Restrict);

        // Personel ilişkileri
        modelBuilder.Entity<Personel>()
            .HasOne(p => p.OlusturanKullanici)
            .WithMany()
            .HasForeignKey(p => p.OlusturanKullaniciId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Personel>()
            .HasOne(p => p.GuncelleyenKullanici)
            .WithMany()
            .HasForeignKey(p => p.GuncelleyenKullaniciId)
            .OnDelete(DeleteBehavior.Restrict);

        // PersonelDevamsizlik ilişkileri
        modelBuilder.Entity<PersonelDevamsizlik>()
            .HasOne(pd => pd.Personel)
            .WithMany()
            .HasForeignKey(pd => pd.PersonelId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<PersonelDevamsizlik>()
            .HasOne(pd => pd.OlusturanKullanici)
            .WithMany()
            .HasForeignKey(pd => pd.OlusturanKullaniciId)
            .OnDelete(DeleteBehavior.Restrict);

        // PersonelIzin ilişkileri
        modelBuilder.Entity<PersonelIzin>()
            .HasOne(pi => pi.Personel)
            .WithMany()
            .HasForeignKey(pi => pi.PersonelId)
            .OnDelete(DeleteBehavior.Cascade);

        // OnaylayanKullanici referansı kaldırıldı - onay mekanizması kaldırıldı

        modelBuilder.Entity<PersonelIzin>()
            .HasOne(pi => pi.OlusturanKullanici)
            .WithMany()
            .HasForeignKey(pi => pi.OlusturanKullaniciId)
            .OnDelete(DeleteBehavior.Restrict);

        // PersonelMaas ilişkileri
        modelBuilder.Entity<PersonelMaas>()
            .HasOne(pm => pm.Personel)
            .WithMany()
            .HasForeignKey(pm => pm.PersonelId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<PersonelMaas>()
            .HasOne(pm => pm.OlusturanKullanici)
            .WithMany()
            .HasForeignKey(pm => pm.OlusturanKullaniciId)
            .OnDelete(DeleteBehavior.Restrict);

        // TerapistDevamsizlik ilişkileri
        modelBuilder.Entity<TerapistDevamsizlik>()
            .HasOne(td => td.Terapist)
            .WithMany(t => t.Devamsizliklar) // ✅ Navigation property eklendi
            .HasForeignKey(td => td.TerapistId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<TerapistDevamsizlik>()
            .HasOne(td => td.OlusturanKullanici)
            .WithMany()
            .HasForeignKey(td => td.OlusturanKullaniciId)
            .OnDelete(DeleteBehavior.Restrict);

        // DanisanDevamsizlik ilişkileri
        modelBuilder.Entity<DanisanDevamsizlik>()
            .HasOne(dd => dd.Danisan)
            .WithMany()
            .HasForeignKey(dd => dd.DanisanId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<DanisanDevamsizlik>()
            .HasOne(dd => dd.OlusturanKullanici)
            .WithMany()
            .HasForeignKey(dd => dd.OlusturanKullaniciId)
            .OnDelete(DeleteBehavior.Restrict);

        // TerapistIzin ilişkileri
        modelBuilder.Entity<TerapistIzin>()
            .HasOne(ti => ti.Terapist)
            .WithMany(t => t.Izinler) // ✅ Navigation property eklendi
            .HasForeignKey(ti => ti.TerapistId)
            .OnDelete(DeleteBehavior.Cascade);

        // OnaylayanKullanici referansı kaldırıldı - onay mekanizması kaldırıldı

        modelBuilder.Entity<TerapistIzin>()
            .HasOne(ti => ti.OlusturanKullanici)
            .WithMany()
            .HasForeignKey(ti => ti.OlusturanKullaniciId)
            .OnDelete(DeleteBehavior.Restrict);

        // TerapistMaas ilişkileri
        modelBuilder.Entity<TerapistMaas>()
            .HasOne(tm => tm.Terapist)
            .WithMany(t => t.Maaslar) // ✅ Navigation property eklendi
            .HasForeignKey(tm => tm.TerapistId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<TerapistMaas>()
            .HasOne(tm => tm.OlusturanKullanici)
            .WithMany()
            .HasForeignKey(tm => tm.OlusturanKullaniciId)
            .OnDelete(DeleteBehavior.Restrict);

        // EvOdevi ilişkileri
        modelBuilder.Entity<EvOdevi>()
            .HasOne(eo => eo.SeansNotu)
            .WithMany()
            .HasForeignKey(eo => eo.SeansNotuId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<EvOdevi>()
            .HasOne(eo => eo.Terapist)
            .WithMany()
            .HasForeignKey(eo => eo.TerapistId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<EvOdevi>()
            .HasOne(eo => eo.Danisan)
            .WithMany()
            .HasForeignKey(eo => eo.DanisanId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<EvOdevi>()
            .HasOne(eo => eo.OlusturanKullanici)
            .WithMany()
            .HasForeignKey(eo => eo.OlusturanKullaniciId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<EvOdevi>()
            .HasOne(eo => eo.GuncelleyenKullanici)
            .WithMany()
            .HasForeignKey(eo => eo.GuncelleyenKullaniciId)
            .OnDelete(DeleteBehavior.Restrict);

        // EvOdeviDosya ilişkileri
        modelBuilder.Entity<EvOdeviDosya>()
            .HasOne(eod => eod.EvOdevi)
            .WithMany(eo => eo.Dosyalar)
            .HasForeignKey(eod => eod.EvOdeviId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<EvOdeviDosya>()
            .HasOne(eod => eod.OlusturanKullanici)
            .WithMany()
            .HasForeignKey(eod => eod.OlusturanKullaniciId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<EvOdeviDosya>()
            .HasOne(eod => eod.GuncelleyenKullanici)
            .WithMany()
            .HasForeignKey(eod => eod.GuncelleyenKullaniciId)
            .OnDelete(DeleteBehavior.Restrict);

        // DoktorRaporu ilişkileri
        modelBuilder.Entity<DoktorRaporu>()
            .HasOne(dr => dr.Danisan)
            .WithMany()
            .HasForeignKey(dr => dr.DanisanId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<DoktorRaporu>()
            .HasOne(dr => dr.Terapist)
            .WithMany()
            .HasForeignKey(dr => dr.TerapistId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<DoktorRaporu>()
            .HasOne(dr => dr.OlusturanKullanici)
            .WithMany()
            .HasForeignKey(dr => dr.OlusturanKullaniciId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<DoktorRaporu>()
            .HasOne(dr => dr.GuncelleyenKullanici)
            .WithMany()
            .HasForeignKey(dr => dr.GuncelleyenKullaniciId)
            .OnDelete(DeleteBehavior.Restrict);

        // RandevuAktarimLog ilişkileri - CASCADE DELETE çakışmasını önlemek için NO ACTION
        modelBuilder.Entity<RandevuAktarimLog>()
            .HasOne(ral => ral.Randevu)
            .WithMany()
            .HasForeignKey(ral => ral.RandevuId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<RandevuAktarimLog>()
            .HasOne(ral => ral.EskiTerapist)
            .WithMany()
            .HasForeignKey(ral => ral.EskiTerapistId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<RandevuAktarimLog>()
            .HasOne(ral => ral.YeniTerapist)
            .WithMany()
            .HasForeignKey(ral => ral.YeniTerapistId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<RandevuAktarimLog>()
            .HasOne(ral => ral.AktaranKullanici)
            .WithMany()
            .HasForeignKey(ral => ral.AktaranKullaniciId)
            .OnDelete(DeleteBehavior.NoAction);

        // DanisanTerapistDegisiklikLog ilişkileri - CASCADE DELETE çakışmasını önlemek için NO ACTION
        modelBuilder.Entity<DanisanTerapistDegisiklikLog>()
            .HasOne(dtdl => dtdl.Danisan)
            .WithMany()
            .HasForeignKey(dtdl => dtdl.DanisanId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<DanisanTerapistDegisiklikLog>()
            .HasOne(dtdl => dtdl.EskiTerapist)
            .WithMany()
            .HasForeignKey(dtdl => dtdl.EskiTerapistId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<DanisanTerapistDegisiklikLog>()
            .HasOne(dtdl => dtdl.YeniTerapist)
            .WithMany()
            .HasForeignKey(dtdl => dtdl.YeniTerapistId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<DanisanTerapistDegisiklikLog>()
            .HasOne(dtdl => dtdl.OlusturanKullanici)
            .WithMany()
            .HasForeignKey(dtdl => dtdl.OlusturanKullaniciId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<DanisanTerapistDegisiklikLog>()
            .HasOne(dtdl => dtdl.GuncelleyenKullanici)
            .WithMany()
            .HasForeignKey(dtdl => dtdl.GuncelleyenKullaniciId)
            .OnDelete(DeleteBehavior.NoAction);

        // Randevu - Devamsızlık ilişkileri
        modelBuilder.Entity<DanisanDevamsizlik>()
            .HasOne(dd => dd.Randevu)
            .WithMany()
            .HasForeignKey(dd => dd.RandevuId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<TerapistDevamsizlik>()
            .HasOne(td => td.Randevu)
            .WithMany()
            .HasForeignKey(td => td.RandevuId)
            .OnDelete(DeleteBehavior.SetNull);
    }

    /// <summary>
    /// ✅ Constraint'leri yapılandır
    /// </summary>
    private void ConfigureConstraints(ModelBuilder modelBuilder)
    {
        // Danisan constraint'leri
        modelBuilder.Entity<Danisan>()
            .Property(d => d.AdSoyad)
            .IsRequired()
            .HasMaxLength(100);

        modelBuilder.Entity<Danisan>()
            .Property(d => d.Telefon)
            .HasMaxLength(20);

        modelBuilder.Entity<Danisan>()
            .Property(d => d.Email)
            .HasMaxLength(100);

        // Terapist constraint'leri
        modelBuilder.Entity<Terapist>()
            .Property(t => t.AdSoyad)
            .IsRequired()
            .HasMaxLength(100);

        modelBuilder.Entity<Terapist>()
            .Property(t => t.Telefon)
            .HasMaxLength(20);

        modelBuilder.Entity<Terapist>()
            .Property(t => t.Email)
            .HasMaxLength(100);

        // Randevu constraint'leri
        modelBuilder.Entity<Randevu>()
            .Property(r => r.Baslangic)
            .IsRequired();

        modelBuilder.Entity<Randevu>()
            .Property(r => r.Bitis)
            .IsRequired();

        // Kullanici constraint'leri
        modelBuilder.Entity<Kullanici>()
            .Property(k => k.KullaniciAdi)
            .IsRequired()
            .HasMaxLength(50);

        modelBuilder.Entity<Kullanici>()
            .Property(k => k.ParolaHash)
            .IsRequired()
            .HasMaxLength(255);

        modelBuilder.Entity<Kullanici>()
            .Property(k => k.AdSoyad)
            .IsRequired()
            .HasMaxLength(100);

        // DoktorRaporu constraint'leri
        modelBuilder.Entity<DoktorRaporu>()
            .Property(dr => dr.RaporNumarasi)
            .IsRequired()
            .HasMaxLength(50);

        modelBuilder.Entity<DoktorRaporu>()
            .Property(dr => dr.RaporTarihi)
            .IsRequired();

        modelBuilder.Entity<DoktorRaporu>()
            .Property(dr => dr.RaporIcerigi)
            .IsRequired()
            .HasMaxLength(5000);

        modelBuilder.Entity<DoktorRaporu>()
            .Property(dr => dr.KullanilanIlaclar)
            .HasMaxLength(1000);

        modelBuilder.Entity<DoktorRaporu>()
            .Property(dr => dr.Notlar)
            .HasMaxLength(1000);

        modelBuilder.Entity<DoktorRaporu>()
            .Property(dr => dr.KatilimOrani)
            .HasPrecision(5, 2);

        // ✅ TC Kimlik No Unique Constraint'leri
        modelBuilder.Entity<Danisan>()
            .HasIndex(d => d.TcKimlikNo)
            .IsUnique()
            .HasDatabaseName("IX_Danisanlar_TcKimlikNo_Unique")
            .HasFilter("TcKimlikNo IS NOT NULL AND TcKimlikNo != ''");

        modelBuilder.Entity<Terapist>()
            .HasIndex(t => t.TcKimlikNo)
            .IsUnique()
            .HasDatabaseName("IX_Terapistler_TcKimlikNo_Unique")
            .HasFilter("TcKimlikNo IS NOT NULL AND TcKimlikNo != ''");

        modelBuilder.Entity<Personel>()
            .HasIndex(p => p.TcKimlikNo)
            .IsUnique()
            .HasDatabaseName("IX_Personeller_TcKimlikNo_Unique")
            .HasFilter("TcKimlikNo IS NOT NULL AND TcKimlikNo != ''");

        // ✅ Email Unique Constraint'leri
        modelBuilder.Entity<Danisan>()
            .HasIndex(d => d.Email)
            .IsUnique()
            .HasDatabaseName("IX_Danisanlar_Email_Unique")
            .HasFilter("Email IS NOT NULL AND Email != ''");

        modelBuilder.Entity<Terapist>()
            .HasIndex(t => t.Email)
            .IsUnique()
            .HasDatabaseName("IX_Terapistler_Email_Unique")
            .HasFilter("Email IS NOT NULL AND Email != ''");

        // Personel modelinde Email property'si yok - referans kaldırıldı

        // ✅ Telefon Unique Constraint'leri
        modelBuilder.Entity<Danisan>()
            .HasIndex(d => d.Telefon)
            .IsUnique()
            .HasDatabaseName("IX_Danisanlar_Telefon_Unique")
            .HasFilter("Telefon IS NOT NULL AND Telefon != ''");

        modelBuilder.Entity<Terapist>()
            .HasIndex(t => t.Telefon)
            .IsUnique()
            .HasDatabaseName("IX_Terapistler_Telefon_Unique")
            .HasFilter("Telefon IS NOT NULL AND Telefon != ''");

        modelBuilder.Entity<Personel>()
            .HasIndex(p => p.Telefon)
            .IsUnique()
            .HasDatabaseName("IX_Personeller_Telefon_Unique")
            .HasFilter("Telefon IS NOT NULL AND Telefon != ''");
    }

    /// <summary>
    /// 🎯 Seed data yapılandırması
    /// </summary>
    private void ConfigureSeedData(ModelBuilder modelBuilder)
    {
        // ✅ Rol seed data - Sistem başlangıcında gerekli roller
        modelBuilder.Entity<Rol>().HasData(
            new Rol { Id = 1, Ad = "Admin", Aciklama = "Sistem yöneticisi", AktifMi = true, OlusturmaTarihi = new DateTime(2024, 1, 1) },
            new Rol { Id = 2, Ad = "Yetkili", Aciklama = "Yetkili kullanıcı", AktifMi = true, OlusturmaTarihi = new DateTime(2024, 1, 1) },
            new Rol { Id = 3, Ad = "Terapist", Aciklama = "Terapist", AktifMi = true, OlusturmaTarihi = new DateTime(2024, 1, 1) }
        );

        // ✅ Admin kullanıcısı seed data - Sistem başlangıcında gerekli admin kullanıcısı
        modelBuilder.Entity<Kullanici>().HasData(
            new Kullanici 
            { 
                Id = 1, 
                KullaniciAdi = "admin", 
                ParolaHash = BCrypt.Net.BCrypt.HashPassword("admin123"), // Şifre: admin123
                AdSoyad = "Sistem Yöneticisi", 
                AktifMi = true,
                OlusturmaTarihi = new DateTime(2024, 1, 1),
                RolId = 1 // Admin rolü
            }
        );


        // Aile Toplantısı konfigürasyonu
        modelBuilder.Entity<AileToplantisi>(entity =>
        {
            entity.HasIndex(e => e.DanisanId);
            entity.HasIndex(e => e.ToplantiTarihi);
            entity.HasIndex(e => e.OlusturmaTarihi);
            
            entity.Property(e => e.ToplantiKonusu).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Katilimcilar).IsRequired().HasMaxLength(1000);
            entity.Property(e => e.KonusulanKonular).IsRequired().HasMaxLength(2000);
            entity.Property(e => e.AlinanKararlar).HasMaxLength(1000);
            entity.Property(e => e.SonrakiAdimlar).HasMaxLength(1000);
            entity.Property(e => e.Notlar).HasMaxLength(500);
            entity.Property(e => e.ToplantiYeri).HasMaxLength(100);
            
            entity.HasOne(e => e.Danisan)
                .WithMany(d => d.AileToplantilari) // ✅ Navigation property eklendi
                .HasForeignKey(e => e.DanisanId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Danışan Gelişim Raporu konfigürasyonu
        modelBuilder.Entity<DanisanGelisimRaporu>(entity =>
        {
            entity.HasIndex(e => e.DanisanId);
            entity.HasIndex(e => e.RaporTarihi);
            entity.HasIndex(e => e.OlusturmaTarihi);
            
            entity.Property(e => e.RaporDonemi).IsRequired().HasMaxLength(200);
            entity.Property(e => e.GenelGelisimDurumu).IsRequired().HasMaxLength(1000);
            entity.Property(e => e.Hedefler).HasMaxLength(1000);
            entity.Property(e => e.UlasilanHedefler).HasMaxLength(1000);
            entity.Property(e => e.DevamEdenHedefler).HasMaxLength(1000);
            entity.Property(e => e.YeniHedefler).HasMaxLength(1000);
            entity.Property(e => e.Oneriler).HasMaxLength(1000);
            entity.Property(e => e.VeliOnerileri).HasMaxLength(1000);
            entity.Property(e => e.GelisimNotlari).HasMaxLength(1000);
            
            entity.Property(e => e.DevamOrani).HasPrecision(5, 2);
            
            entity.HasOne(e => e.Danisan)
                .WithMany(d => d.GelisimRaporlari) // ✅ Navigation property eklendi
                .HasForeignKey(e => e.DanisanId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // RandevuRenkAyarlari seed data - Sadece değerlendirme danışanları özel renk alsın
        modelBuilder.Entity<RandevuRenkAyarlari>().HasData(
            // Randevu Durumu Renkleri - Tüm danışanlar için (devamlı danışanlar dahil)
            new RandevuRenkAyarlari { Id = 1, RenkTipi = "RandevuDurumu", DegerId = (int)Models.Enums.RandevuDurumu.Planlandi, RenkKodu = "#007bff", SistemVarsayilanMi = true, AktifMi = true, Aciklama = "Planlandı durumu - Mavi", OlusturmaTarihi = DateTime.Now },
            new RandevuRenkAyarlari { Id = 2, RenkTipi = "RandevuDurumu", DegerId = (int)Models.Enums.RandevuDurumu.Geldi, RenkKodu = "#28a745", SistemVarsayilanMi = true, AktifMi = true, Aciklama = "Geldi durumu - Yeşil", OlusturmaTarihi = DateTime.Now },
            new RandevuRenkAyarlari { Id = 3, RenkTipi = "RandevuDurumu", DegerId = (int)Models.Enums.RandevuDurumu.Gelmedi, RenkKodu = "#dc3545", SistemVarsayilanMi = true, AktifMi = true, Aciklama = "Gelmedi durumu - Kırmızı", OlusturmaTarihi = DateTime.Now },
            new RandevuRenkAyarlari { Id = 4, RenkTipi = "RandevuDurumu", DegerId = (int)Models.Enums.RandevuDurumu.Iptal, RenkKodu = "#ffc107", SistemVarsayilanMi = true, AktifMi = true, Aciklama = "İptal durumu - Sarı", OlusturmaTarihi = DateTime.Now },
            
            // Sadece Değerlendirme Danışanı Özel Rengi
            new RandevuRenkAyarlari { Id = 9, RenkTipi = "RandevuTuru", DegerId = (int)Models.Enums.RandevuTuru.Degerlendirme, RenkKodu = "#FF6B35", SistemVarsayilanMi = true, AktifMi = true, Aciklama = "Değerlendirme randevusu - Turuncu (Özel)", OlusturmaTarihi = DateTime.Now }
        );
    }

    /// <summary>
    /// 📊 Query performans optimizasyonu
    /// </summary>
    public override int SaveChanges()
    {
        try
        {
            var result = base.SaveChanges();
            _logger.LogDebug("✅ {Count} değişiklik kaydedildi", result);
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Değişiklikler kaydedilirken hata");
            throw;
        }
    }

    /// <summary>
    /// 📊 Async query performans optimizasyonu
    /// </summary>
    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var result = await base.SaveChangesAsync(cancellationToken);
            _logger.LogDebug("✅ {Count} değişiklik async olarak kaydedildi", result);
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Değişiklikler async olarak kaydedilirken hata");
            throw;
        }
    }

    /// <summary>
    /// 🔍 Optimized query için extension method
    /// </summary>
    public IQueryable<T> GetOptimizedQuery<T>() where T : class
    {
        return Set<T>().AsNoTracking();
    }

    /// <summary>
    /// 💰 Gider Paneli Model Konfigürasyonları
    /// </summary>

    private void ConfigureGiderKategorisi(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<GiderKategorisi>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Ad).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Aciklama).HasMaxLength(500);
            entity.Property(e => e.RenkKodu).HasMaxLength(7);
            entity.Property(e => e.KayitTarihi).HasDefaultValueSql("GETDATE()");
            
            entity.HasIndex(e => e.Ad).IsUnique();
            entity.HasIndex(e => e.AktifMi);
        });
    }


    private void ConfigureGider(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Gider>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Aciklama).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Tutar).HasColumnType("decimal(10,2)");
            entity.Property(e => e.Not).HasMaxLength(500);
            entity.Property(e => e.KayitTarihi).HasDefaultValueSql("GETDATE()");
            
            entity.HasIndex(e => e.Tarih);
            entity.HasIndex(e => e.GiderKategorisiId);
            entity.HasIndex(e => e.OdendiMi);
            
            entity.HasOne(e => e.GiderKategorisi)
                  .WithMany(gk => gk.Giderler)
                  .HasForeignKey(e => e.GiderKategorisiId)
                  .OnDelete(DeleteBehavior.Restrict);
        });
    }

    /// <summary>
    /// 🧠 Bebeklik Çağı Duyu Profili Model Konfigürasyonu
    /// </summary>


    /// <summary>
    /// 📊 Batch operations için extension method
    /// </summary>
    public async Task<int> ExecuteBatchUpdateAsync<T>(Expression<Func<T, bool>> filter, Expression<Func<SetPropertyCalls<T>, SetPropertyCalls<T>>> setPropertyCalls) where T : class
    {
        return await Set<T>().Where(filter).ExecuteUpdateAsync(setPropertyCalls);
    }
}
