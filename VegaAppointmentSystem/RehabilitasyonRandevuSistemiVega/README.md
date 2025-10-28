# 🏥 Rehabilitasyon Randevu Sistemi

Modern ve kapsamlı rehabilitasyon merkezi yönetim sistemi. ASP.NET Core 8.0 MVC, Entity Framework Core ve SignalR kullanılarak geliştirilmiştir.

## 🚀 Özellikler

### 👥 Kullanıcı Yönetimi
- **Rol Tabanlı Yetkilendirme**: Admin, Yetkili, Terapist rolleri
- **Güvenli Giriş/Çıkış**: Cookie tabanlı authentication
- **Şifre Yönetimi**: Güvenli şifre değiştirme ve sıfırlama

### 👤 Danışan Yönetimi
- Danışan kayıt ve profil yönetimi
- Detaylı kişisel bilgi takibi
- Veli bilgileri ve iletişim bilgileri
- Danışan geçmişi ve notlar

### 👨‍⚕️ Terapist Yönetimi
- Terapist profil yönetimi
- Uzmanlık alanları
- Çalışma programı takibi
- Performans raporları

### 📅 Randevu Sistemi
- **Gerçek Zamanlı Takvim**: SignalR ile canlı güncellemeler
- **Çakışma Kontrolü**: Otomatik randevu çakışması önleme
- **Durum Takibi**: Randevu durumları (Bekliyor, Onaylandı, İptal, Tamamlandı)
- **Bildirimler**: E-posta ve sistem içi bildirimler

### 💰 Ödeme Yönetimi
- Ödeme takibi ve kayıtları
- Farklı ödeme türleri (Nakit, Kredi Kartı, Havale)
- Borç/alacak takibi
- Ödeme raporları

### 📊 Raporlama ve Analiz
- **Dashboard**: Genel istatistikler ve grafikler
- **Terapist Raporları**: Performans ve randevu analizleri
- **Danışan Raporları**: Tedavi süreci takibi
- **Finansal Raporlar**: Gelir/gider analizleri
- **Seans Tipi Raporları**: Hizmet bazlı analizler

### 👥 Grup Seansları
- Grup seansı oluşturma ve yönetimi
- Katılımcı takibi
- Grup seansı raporları

## 🏗️ Teknik Mimari

### Katmanlı Mimari
```
📁 RehabilitasyonRandevuSistemi/
├── 📁 Controllers/          # MVC Controllers
├── 📁 Services/            # Business Logic Layer
├── 📁 Data/               # Data Access Layer
├── 📁 Models/             # Entity Models & ViewModels
├── 📁 Views/              # Razor Views
├── 📁 Hubs/               # SignalR Hubs
├── 📁 Middleware/         # Custom Middleware
└── 📁 Helpers/            # Utility Classes
```

### Kullanılan Teknolojiler
- **Backend**: ASP.NET Core 8.0 MVC
- **Veritabanı**: SQL Server + Entity Framework Core 8.0
- **Real-time**: SignalR
- **Frontend**: Bootstrap 5, jQuery, Chart.js
- **Caching**: Memory Cache
- **Testing**: xUnit, Moq, FluentAssertions

### Design Patterns
- **Repository Pattern**: Veri erişim katmanı
- **Unit of Work**: Transaction yönetimi
- **Service Layer**: Business logic separation
- **Dependency Injection**: Loose coupling

## 🛠️ Kurulum

### Gereksinimler
- .NET 8.0 SDK
- SQL Server 2019+ veya SQL Server Express
- Visual Studio 2022 veya VS Code

### Adımlar

1. **Projeyi Klonlayın**
```bash
git clone https://github.com/username/rehabilitasyon-randevu-sistemi.git
cd rehabilitasyon-randevu-sistemi
```

2. **Veritabanı Bağlantısını Yapılandırın**
```json
// appsettings.json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=RehabilitasyonDB;Trusted_Connection=true;MultipleActiveResultSets=true"
  }
}
```

3. **Migration'ları Çalıştırın**
```bash
dotnet ef database update
```

4. **Uygulamayı Başlatın**
```bash
dotnet run
```

5. **Tarayıcıda Açın**
```
https://localhost:5001
```

## 🔧 Konfigürasyon

### Environment Variables
```bash
# Development
ASPNETCORE_ENVIRONMENT=Development

# Production
ASPNETCORE_ENVIRONMENT=Production
```

### SignalR Konfigürasyonu
```csharp
// Program.cs
builder.Services.AddSignalR(options =>
{
    options.EnableDetailedErrors = true;
    options.KeepAliveInterval = TimeSpan.FromSeconds(10);
    options.ClientTimeoutInterval = TimeSpan.FromSeconds(30);
});
```

### Cache Konfigürasyonu
```csharp
// Memory Cache
builder.Services.AddMemoryCache();
builder.Services.AddScoped<ICacheService, CacheService>();
```

## 🧪 Test

### Unit Testleri Çalıştırma
```bash
dotnet test
```

### Test Coverage
```bash
dotnet test --collect:"XPlat Code Coverage"
```

## 📚 API Dokümantasyonu

### Randevu API Endpoints
```
GET    /api/randevu/liste
POST   /api/randevu/ekle
PUT    /api/randevu/guncelle/{id}
DELETE /api/randevu/sil/{id}
```

### Danışan API Endpoints
```
GET    /api/danisan/liste
GET    /api/danisan/{id}
POST   /api/danisan/ekle
PUT    /api/danisan/guncelle/{id}
DELETE /api/danisan/sil/{id}
```

## 🔒 Güvenlik

### Authentication
- Cookie tabanlı authentication
- JWT token desteği (opsiyonel)
- Session yönetimi

### Authorization
- Role-based authorization
- Policy-based authorization
- Resource-based authorization

### Güvenlik Önlemleri
- CSRF koruması
- XSS koruması
- SQL Injection koruması
- Input validation
- Output encoding

## 📊 Performans

### Caching Stratejisi
- **Memory Cache**: Sık kullanılan veriler
- **Cache Invalidation**: Otomatik cache temizleme
- **Cache Patterns**: Cache-Aside, Write-Through

### Database Optimizasyonu
- **Indexing**: Performanslı sorgular
- **Query Optimization**: EF Core query optimization
- **Connection Pooling**: Veritabanı bağlantı havuzu

## 🚀 Deployment

### Azure Deployment
```bash
# Azure CLI ile deployment
az webapp up --name rehab-randevu-sistemi --resource-group myResourceGroup --runtime "DOTNETCORE:8.0"
```

### Manuel Deployment
```bash
# Production build
dotnet publish -c Release -o ./publish

# IIS veya Apache'ye deploy edin
# Publish klasöründeki dosyaları web sunucusuna kopyalayın
```

## 🤝 Katkıda Bulunma

1. Fork yapın
2. Feature branch oluşturun (`git checkout -b feature/amazing-feature`)
3. Commit yapın (`git commit -m 'Add amazing feature'`)
4. Push yapın (`git push origin feature/amazing-feature`)
5. Pull Request oluşturun

## 📝 Lisans

Bu proje MIT lisansı altında lisanslanmıştır. Detaylar için [LICENSE](LICENSE) dosyasına bakın.

## 📞 İletişim

- **Proje Sahibi**: [Ad Soyad]
- **E-posta**: [email@example.com]
- **GitHub**: [github.com/username]

## 🙏 Teşekkürler

- ASP.NET Core ekibi
- Entity Framework Core ekibi
- Bootstrap ekibi
- Tüm açık kaynak katkıda bulunanlar

---

**Not**: Bu proje eğitim ve geliştirme amaçlı oluşturulmuştur. Prodüksiyon ortamında kullanmadan önce güvenlik testleri yapılması önerilir. 