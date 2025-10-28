using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.Cookies;
using RehabilitasyonRandevuSistemi.Data;
using RehabilitasyonRandevuSistemi.Services;
using RehabilitasyonRandevuSistemi.Hubs;
using RehabilitasyonRandevuSistemi.Middleware;
using RehabilitasyonRandevuSistemi.Validators;
using RehabilitasyonRandevuSistemi.HealthChecks;
using RehabilitasyonRandevuSistemi.Configuration;
using RehabilitasyonRandevuSistemi.Extensions;
using FluentValidation.AspNetCore;
using FluentValidation;
using RehabilitasyonRandevuSistemi.Models.ViewModels;

var builder = WebApplication.CreateBuilder(args);

// 🌍 Timezone ayarları - Türkiye timezone'u için
TimeZoneInfo.ClearCachedData();
System.Globalization.CultureInfo.CurrentCulture = new System.Globalization.CultureInfo("tr-TR");
System.Globalization.CultureInfo.CurrentUICulture = new System.Globalization.CultureInfo("tr-TR");

// 🌐 Hizmetler (Services) konfigürasyonu

// 🔧 Configuration bindings
builder.Services.Configure<ApplicationSettings>(
    builder.Configuration.GetSection(ApplicationSettings.SectionName));
builder.Services.Configure<SecuritySettings>(
    builder.Configuration.GetSection(SecuritySettings.SectionName));

// 🔒 HSTS (HTTP Strict Transport Security)
builder.Services.Configure<HstsOptions>(options =>
{
    options.MaxAge = TimeSpan.FromDays(180);
    options.IncludeSubDomains = true;
});

// 🧩 Veritabanı bağlantısı (DbContext)
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 📁 Dosya upload limitleri
builder.Services.Configure<Microsoft.AspNetCore.Http.Features.FormOptions>(options =>
{
    options.MultipartBodyLengthLimit = 52428800; // 50MB
    options.ValueLengthLimit = int.MaxValue;
    options.ValueCountLimit = int.MaxValue;
    options.KeyLengthLimit = int.MaxValue;
});

// ✅ Alternatif olarak DbContextFactory (isteğe bağlı)
builder.Services.AddDbContextFactory<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")),
    ServiceLifetime.Scoped);

// 🔧 Service Registrations
builder.Services.AddScoped<IDanisanService, DanisanService>();
builder.Services.AddScoped<IRandevuService, RandevuService>();
builder.Services.AddScoped<IRandevuValidationService, RandevuValidationService>();
builder.Services.AddScoped<ITerapistService, TerapistService>();
builder.Services.AddScoped<IOdemeService, OdemeService>();
builder.Services.AddScoped<IBakiyeService>(provider => 
    new BakiyeService(
        provider.GetRequiredService<ApplicationDbContext>(),
        provider.GetRequiredService<ILogger<BakiyeService>>(),
        provider.GetRequiredService<ICacheService>()
    ));
// Yeni Raporlama sistemi için service registration
// builder.Services.AddScoped<IRaporlamaService, RaporlamaService>();
builder.Services.AddScoped<IKullaniciService, KullaniciService>();
builder.Services.AddScoped<IRolService, RolService>();
// SeansTipiService kaldırıldı - artık Terapist.UzmanlikAlani kullanılıyor

// 🏭 Professional Randevu Factory Service
builder.Services.AddScoped<IRandevuFactoryService, RandevuFactoryService>();

// 🔁 Tekrarlayan Randevu Service
builder.Services.AddScoped<ITekrarlayanRandevuService, TekrarlayanRandevuService>();

// 🔄 Randevu Durum Güncelleme Background Service
builder.Services.AddHostedService<RandevuDurumGuncellemeService>();

// 👥 Grup Seansı Service - Grup seansı işlemleri
builder.Services.AddScoped<IGrupSeansiService, GrupSeansiService>();

// 🏗️ Grup Seansı Business Rules Service - Business logic kuralları
builder.Services.AddScoped<IGrupSeansiBusinessRulesService, GrupSeansiBusinessRulesService>();

// 🚀 Professional Randevu Cache Service
builder.Services.AddScoped<IRandevuCacheService, RandevuCacheService>();

// 🚀 Senior Developer - Faz 1: API Versioning Services
builder.Services.AddApiVersioningServices();
builder.Services.AddScoped<IPersonelService, PersonelService>();
builder.Services.AddScoped<IAileToplantisiService, AileToplantisiService>();
builder.Services.AddScoped<IDanisanGelisimRaporuService, DanisanGelisimRaporuService>();
builder.Services.AddScoped<IEvOdeviService, EvOdeviService>();
builder.Services.AddScoped<IDoktorRaporuService, DoktorRaporuService>();
builder.Services.AddScoped<IDoktorOneriService, DoktorOneriService>();
builder.Services.AddScoped<IDoktorService, DoktorService>();
builder.Services.AddScoped<IRandevuAktarimService, RandevuAktarimService>();
builder.Services.AddScoped<IDegerlendirmeFormuService, DegerlendirmeFormuService>();
builder.Services.AddScoped<IGiderPaneliService, GiderPaneliService>();
builder.Services.AddScoped<IFinansalPanelService, FinansalPanelService>();
// builder.Services.AddScoped<IBebeklikCagiDuyuProfiliService, BebeklikCagiDuyuProfiliService>(); // GEÇİCİ OLARAK DEVRE DIŞI

// 🧠 AGTE (Ankara Gelişim Tarama Envanteri) Services - Basit versiyon
// Eski AGTE servisleri kaldırıldı, yeni basit versiyon kullanılıyor

// 🧠 Duyu Motor Test Services
builder.Services.AddScoped<IDuyuMotorTestService, DuyuMotorTestService>();


// 📅 Devamsızlık ve İzin Yönetimi Servisleri
builder.Services.AddScoped<IDevamsizlikService, DevamsizlikService>();
// ❌ Manuel devamsızlık servisleri kaldırıldı - sadece otomatik devamsızlık sistemi kullanılıyor
builder.Services.AddScoped<IRenkAyarlariService, RenkAyarlariService>();
builder.Services.AddScoped<IIzinService, IzinService>();
builder.Services.AddScoped<ISeansNotuService, SeansNotuService>();
builder.Services.AddScoped<IRaporSablonuService, RaporSablonuService>();


// 🔐 Authorization handler'ları - Geçici olarak devre dışı
// builder.Services.AddScoped<IAuthorizationHandler, DevamsizlikAuthorizationHandler>();
// builder.Services.AddScoped<IAuthorizationHandler, DevamsizlikOwnershipHandler>();

// 🚀 Memory Cache
builder.Services.AddMemoryCache();

// 🚀 Distributed Cache (Redis) - Local proje için gerekli değil

// 🚀 Cache Service
builder.Services.AddScoped<ICacheService, CacheService>();

// 📄 QuestPDF License Configuration
QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;

// ❌ Devamsızlık Validator kaldırıldı - manuel devamsızlık sistemi kaldırıldı

// 🚪 Ayrılma Geçmişi Servisi
builder.Services.AddScoped<AyrilmaGecmisiService>();

// CacheService.cs kaldırıldı - AdvancedCacheService kullanılıyor
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// 🚀 Enterprise-Level Services
builder.Services.AddScoped<IPerformanceService, PerformanceService>();
builder.Services.AddScoped<ISecurityService, SecurityService>();
builder.Services.AddScoped<IErrorHandlingService, ErrorHandlingService>();

// 🔒 File Upload Security Service
builder.Services.AddScoped<IFileUploadService, FileUploadService>();

// 🔄 Transaction Management Service
builder.Services.AddScoped<ITransactionService, TransactionService>();

// 🔑 Cache Key Management Service
builder.Services.AddScoped<ICacheKeyService, CacheKeyService>();

// 🛡️ Rate Limiting
builder.Services.AddRateLimiting(builder.Configuration);

// 🌐 HttpContext erişimi
builder.Services.AddHttpContextAccessor();

// 🔐 Authentication ve Authorization Konfigürasyonu
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Giris";
        options.LogoutPath = "/Account/Cikis";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.Cookie.SameSite = SameSiteMode.Strict;
        options.Cookie.Name = "RehabilitasyonAuth";
        options.ReturnUrlParameter = "returnUrl";
        options.LoginPath = "/Account/Giris";
        options.LogoutPath = "/Account/Cikis";
        options.AccessDeniedPath = "/Account/AccessDenied";
    });

// 🔐 Authorization policy'leri ekle
builder.Services.AddAuthorization(options =>
{
    // 👑 Admin Policy - Sadece Admin rolü
    options.AddPolicy("AdminPolicy", policy =>
        policy.RequireRole("Admin"));

    // 📅 Devamsızlık yetkilendirme policy'leri - Geçici olarak devre dışı
    // options.AddPolicy("DevamsizlikView", policy =>
    //     policy.Requirements.Add(new DevamsizlikAuthorizationRequirement("View")));
    
    // options.AddPolicy("DevamsizlikCreate", policy =>
    //     policy.Requirements.Add(new DevamsizlikAuthorizationRequirement("Create")));
    
    // options.AddPolicy("DevamsizlikEdit", policy =>
    //     policy.Requirements.Add(new DevamsizlikAuthorizationRequirement("Edit")));
    
    // options.AddPolicy("DevamsizlikDelete", policy =>
    //     policy.Requirements.Add(new DevamsizlikAuthorizationRequirement("Delete")));
    
    // options.AddPolicy("DevamsizlikExport", policy =>
    //     policy.Requirements.Add(new DevamsizlikAuthorizationRequirement("Export")));
    
    // options.AddPolicy("DevamsizlikReport", policy =>
    //     policy.Requirements.Add(new DevamsizlikAuthorizationRequirement("Report")));

    // 👑 Yetkili Policy - Admin ve Yetkili rolleri
    options.AddPolicy("YetkiliPolicy", policy =>
        policy.RequireRole("Admin", "Yetkili"));

    // 🩺 Terapist Policy - Tüm roller (Admin, Yetkili, Terapist)
    options.AddPolicy("TerapistPolicy", policy =>
        policy.RequireRole("Admin", "Yetkili", "Terapist"));

    // 👥 Kullanıcı Yönetimi Policy - Admin ve Yetkili
    options.AddPolicy("KullaniciYonetimiPolicy", policy =>
        policy.RequireRole("Admin", "Yetkili"));

    // 👤 Kendi Bilgilerini Görme Policy - Tüm roller
    options.AddPolicy("KendiBilgileriPolicy", policy =>
        policy.RequireRole("Admin", "Yetkili", "Terapist"));

    // 📝 Seans notu yazma yetkisi
    options.AddPolicy("CanWriteSeansNotu", policy =>
        policy.RequireRole("Admin", "Yetkili", "Terapist"));
});

// 🔐 Oturum ayarları
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// 🎯 MVC + Razor Runtime Compilation (geliştirme için)
builder.Services.AddControllersWithViews()
#if DEBUG
    .AddRazorRuntimeCompilation()
#endif
;

// 🛡️ CSRF Protection Configuration
builder.Services.AddAntiforgery(options =>
{
    options.HeaderName = "X-CSRF-TOKEN";
    options.Cookie.Name = "CSRF-TOKEN";
    options.Cookie.HttpOnly = false; // JavaScript'ten erişim için
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
    options.Cookie.SameSite = SameSiteMode.Strict;
    options.SuppressXFrameOptionsHeader = false;
    // options.RequireSsl = false; // Development için false, production'da true olmalı - .NET 8'de kaldırıldı
});

// 🔍 FluentValidation Configuration
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddFluentValidationClientsideAdapters();
builder.Services.AddValidatorsFromAssemblyContaining<DanisanViewModelValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<EnhancedDanisanValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<EnhancedRandevuValidator>();
// AGTEViewModelValidator kaldırıldı - basit versiyon kullanılıyor

// 🗺️ AutoMapper Configuration
builder.Services.AddAutoMapper(cfg =>
{
    cfg.AddMaps(typeof(Program).Assembly);
});

// 🗄️ Cache Service - Duplicate registration removed (already registered above)

// 📦 Response Compression
builder.Services.AddResponseCompression(options =>
{
    options.EnableForHttps = true;
    options.Providers.Add<Microsoft.AspNetCore.ResponseCompression.BrotliCompressionProvider>();
    options.Providers.Add<Microsoft.AspNetCore.ResponseCompression.GzipCompressionProvider>();
});

// 🏥 Health Checks
builder.Services.AddHealthChecks()
    .AddCheck<DatabaseHealthCheck>("Database");

// 📡 SignalR Configuration
builder.Services.AddSignalR(options =>
{
    options.EnableDetailedErrors = builder.Environment.IsDevelopment();
});

// 🔔 Bildirim Sistemi
builder.Services.AddScoped<IBildirimService, BildirimService>();
builder.Services.AddScoped<BildirimTemplateService>();


// 🌐 SystemHub Sistemi
builder.Services.AddScoped<ISystemHubService, SystemHubService>();

// 🔧 Helper Sistemi
builder.Services.AddScoped<IHelperService, HelperService>();

// 🔍 Query Optimizasyon Sistemi
builder.Services.AddScoped<IQueryOptimizationService, QueryOptimizationService>();

// 📦 Uygulama oluşturuluyor
var app = builder.Build();

// 🌐 Proxy başlıkları (Cloudflare, Nginx, IIS vs.)
app.UseForwardedHeaders(new ForwardedHeadersOptions
{
    ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
});

// ⚠️ Hata yönetimi
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseStatusCodePagesWithReExecute("/Home/StatusCode", "?code={0}");
    app.UseHsts();
}
else
{
    app.UseDeveloperExceptionPage();
}

// 🌍 Orta katmanlar (middlewares)
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}
app.UseStaticFiles();
app.UseRouting();
app.UseSession();

// 🔐 Security Headers
app.Use(async (context, next) =>
{
    context.Response.Headers.Append("X-Content-Type-Options", "nosniff");
    context.Response.Headers.Append("X-Frame-Options", "DENY");
    context.Response.Headers.Append("X-XSS-Protection", "1; mode=block");
    context.Response.Headers.Append("Referrer-Policy", "strict-origin-when-cross-origin");
    context.Response.Headers.Append("Content-Security-Policy", "default-src 'self'; script-src 'self' 'unsafe-inline' 'unsafe-eval' https://cdnjs.cloudflare.com https://cdn.jsdelivr.net https://npmcdn.com https://unpkg.com; style-src 'self' 'unsafe-inline' https://cdnjs.cloudflare.com https://cdn.jsdelivr.net; img-src 'self' data:; font-src 'self' data: https://cdnjs.cloudflare.com; connect-src 'self' https://cdnjs.cloudflare.com https://cdn.jsdelivr.net;");
    await next();
});

// 🛡️ CSRF Protection Middleware
app.UseAntiforgery();

// 🔐 Authentication ve Authorization (PRODUCTION'DA AKTİF)
app.UseAuthentication();
app.UseAuthorization();

// 🛡️ Security Middleware - Enterprise Level Security
app.UseMiddleware<SecurityMiddleware>();

// 🛡️ Rate Limiting Middleware - API throttling
app.UseRateLimiting();

// 🛡️ Global Exception Handler - Enhanced with Senior Developer Standards
app.UseMiddleware<EnhancedExceptionHandlerMiddleware>();

// 📊 Performance Monitoring
app.UseMiddleware<PerformanceMonitoringMiddleware>();

// 📦 Response Compression
app.UseResponseCompression();

// 🏥 Health Checks
app.MapHealthChecks("/health");

// 📡 SignalR Hub Mapping
app.MapHub<RandevuHub>("/randevuHub");
app.MapHub<BildirimHub>("/bildirimHub");
app.MapHub<SystemHub>("/systemHub");

// 📍 API Controller'ları
app.MapControllers();

// 📍 Varsayılan route tanımı
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// 📍 API route'ları
app.MapControllerRoute(
    name: "randevu-api",
    pattern: "api/randevu/{action=Index}/{id?}",
    defaults: new { controller = "RandevuApi" });

app.MapControllerRoute(
    name: "takvim-api",
    pattern: "api/takvim/{action=Index}/{id?}",
    defaults: new { controller = "TakvimApi" });

app.MapControllerRoute(
    name: "rapor-api",
    pattern: "api/rapor/{action=Index}/{id?}",
    defaults: new { controller = "RaporApi" });

app.MapControllerRoute(
    name: "util-api",
    pattern: "api/util/{action=Index}/{id?}",
    defaults: new { controller = "UtilApi" });

// 🌱 Seed data kaldırıldı - sistem boş olarak başlayacak
// Müşteri kendi verilerini girecek
// if (app.Environment.IsDevelopment())
// {
//     using var scope = app.Services.CreateScope();
//     var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
//     await RehabilitasyonRandevuSistemi.Data.DataSeeder.SeedDataAsync(context);
// }

// 🚀 Uygulamayı başlat
app.Run();
