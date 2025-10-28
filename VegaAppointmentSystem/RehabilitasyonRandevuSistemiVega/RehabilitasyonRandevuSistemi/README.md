# 🏥 Rehabilitasyon Randevu Sistemi

Modern ve kullanıcı dostu rehabilitasyon merkezi randevu yönetim sistemi.

## 🚀 Özellikler

### 📋 Temel Özellikler
- **Danışan Yönetimi**: Danışan kayıtları, bilgi güncelleme, arama
- **Terapist Yönetimi**: Terapist profilleri, uzmanlık alanları
- **Randevu Sistemi**: Takvim görünümü, randevu oluşturma/düzenleme
- **Seans Tipleri**: Farklı rehabilitasyon seans türleri
- **Ödeme Takibi**: Seans ücretleri ve ödeme durumları
- **🏦 Hibrit Finansal Panel**: Kapsamlı finansal yönetim dashboard'u
- **Kullanıcı Yönetimi**: Rol tabanlı yetkilendirme sistemi

### 🔧 Teknik Özellikler
- **.NET 8.0**: En güncel .NET framework
- **Entity Framework Core 8.0.2**: Modern ORM
- **Clean Architecture**: Katmanlı mimari
- **Repository Pattern**: Veri erişim soyutlaması
- **Dependency Injection**: Loose coupling
- **Async/Await**: Asenkron programlama
- **Caching**: Memory cache optimizasyonu
- **Global Exception Handling**: Merkezi hata yönetimi
- **Performance Monitoring**: Performans izleme
- **Security Headers**: Güvenlik başlıkları

### 🏦 Hibrit Finansal Panel Özellikleri
- **📊 Dashboard Metrikleri**: Toplam bakiye, borç, ödeme, gelir-gider analizi
- **👥 Cari Hesaplar**: Danışan bazlı finansal durum takibi
- **💰 Ödeme İşlemleri**: Hızlı ödeme ekleme, ödeme geçmişi
- **📈 Trend Analizi**: 7 günlük gelir-gider trend grafikleri
- **📊 Kategori Dağılımı**: Gelir ve gider kategorileri analizi
- **🔄 Real-time Güncelleme**: Otomatik dashboard yenileme
- **📱 Responsive Tasarım**: Mobil ve desktop uyumlu
- **⚡ Cache Optimizasyonu**: 5 dakika cache ile performans
- **🎯 Tab Navigation**: 4 ana bölüm (Genel Bakış, Cari, Ödeme, Gider-Gelir)

## 🏗️ Mimari

### 📁 Proje Yapısı
```
RehabilitasyonRandevuSistemi/
├── Controllers/          # MVC Controllers
├── Data/                # Entity Framework Context
├── Models/              # Entity Models & ViewModels
├── Services/            # Business Logic Layer
├── Middleware/          # Custom Middleware
├── Extensions/          # Extension Methods
├── Helpers/             # Utility Classes
└── wwwroot/            # Static Files
```

### 🔄 Katmanlar
1. **Presentation Layer**: Controllers, Views
2. **Business Logic Layer**: Services, Helpers
3. **Data Access Layer**: Repository, Context
4. **Infrastructure Layer**: Middleware, Extensions

## 🛠️ Yerel Kurulum (Müşteri Bilgisayarı)

### Gereksinimler
- Windows 10/11
- .NET 8.0 Runtime (otomatik yüklenecek)
- SQL Server LocalDB (Windows ile birlikte gelir)

### Hızlı Kurulum
1. **Proje dosyalarını müşteri bilgisayarına kopyalayın**
   - Tüm proje klasörünü kopyalayın
   - Örnek: `C:\RehabilitasyonRandevuSistemi\`

2. **Veritabanını oluşturun**
   ```cmd
   cd C:\RehabilitasyonRandevuSistemi
   dotnet ef database update
   ```

3. **Uygulamayı başlatın**
   ```cmd
   dotnet run
   ```

4. **Tarayıcıda açın**
   - `http://localhost:5000` adresine gidin
   - İlk giriş için admin kullanıcısı oluşturun

### İlk Kullanıcı Oluşturma
Sistem ilk çalıştırıldığında otomatik olarak admin kullanıcısı oluşturulur:
- **Kullanıcı Adı**: admin
- **Şifre**: admin123
- **Rol**: Admin

⚠️ **Güvenlik**: İlk girişten sonra admin şifresini mutlaka değiştirin!

### Geliştirici Kurulumu
Geliştirme ortamı için:

1. **Repository'yi klonlayın**
   ```bash
   git clone [repository-url]
   cd RehabilitasyonRandevuSistemi
   ```

2. **Bağımlılıkları yükleyin**
   ```bash
   dotnet restore
   ```

3. **Migration'ları çalıştırın**
   ```bash
   dotnet ef database update
   ```

4. **Uygulamayı çalıştırın**
   ```bash
   dotnet run
   ```

## 🔧 Konfigürasyon

### Environment Variables
```bash
# Database
DB_SERVER=localhost
DB_NAME=RehabilitasyonDB
DB_USER=sa
DB_PASSWORD=YourPassword

# Application
ASPNETCORE_ENVIRONMENT=Production
ASPNETCORE_URLS=https://localhost:5001
```

### appsettings.json
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=${DB_SERVER};Database=${DB_NAME};User Id=${DB_USER};Password=${DB_PASSWORD};TrustServerCertificate=true;MultipleActiveResultSets=true"
  },
  "ApplicationSettings": {
    "Environment": "Production",
    "EnableDetailedErrors": false,
    "CacheTimeout": 30,
    "SessionTimeout": 20,
    "MaxFileUploadSize": 10485760,
    "AllowedFileTypes": [".jpg", ".png", ".pdf"]
  }
}
```

## 📊 Veritabanı

### Ana Tablolar
- **Danisanlar**: Danışan bilgileri
- **Terapistler**: Terapist profilleri
- **Randevular**: Randevu kayıtları
- **SeansTipleri**: Seans türleri
- **Odemeler**: Ödeme kayıtları
- **Kullanicilar**: Sistem kullanıcıları
- **Roller**: Kullanıcı rolleri

### İlişkiler
- Danışan ↔ Terapist (Many-to-One)
- Randevu ↔ Danışan (Many-to-One)
- Randevu ↔ Terapist (Many-to-One)
- Randevu ↔ SeansTipi (Many-to-One)
- Ödeme ↔ Randevu (One-to-One)

## 🔒 Güvenlik

### Authentication & Authorization
- **Cookie-based Authentication**
- **Role-based Authorization**
- **Policy-based Access Control**
- **HTTPS Enforcement**
- **Security Headers**

### Güvenlik Önlemleri
- **Input Validation**: FluentValidation
- **SQL Injection Protection**: Parameterized Queries
- **XSS Protection**: Content Security Policy
- **CSRF Protection**: Anti-forgery Tokens
- **Secure Headers**: X-Frame-Options, X-Content-Type-Options

## ⚡ Performans

### Optimizasyonlar
- **Caching Strategy**: Memory Cache
- **Database Indexing**: Otomatik index oluşturma
- **Query Optimization**: AsNoTracking, Global Filters
- **Response Compression**: Brotli, Gzip
- **Static File Caching**: Client-side caching

### Monitoring
- **Performance Middleware**: Response time tracking
- **Memory Usage Monitoring**: GC monitoring
- **Slow Query Detection**: >1000ms uyarıları
- **Cache Statistics**: Hit/miss oranları

## 🧪 Test

### Test Kategorileri
- **Unit Tests**: Service layer testleri
- **Integration Tests**: API endpoint testleri
- **Performance Tests**: Load testing

### Test Çalıştırma
```bash
dotnet test
```

## 📈 Deployment

### Production Checklist
- [ ] Environment variables yapılandırıldı
- [ ] Database migration'ları çalıştırıldı
- [ ] SSL sertifikası yüklendi
- [ ] Logging yapılandırıldı
- [ ] Monitoring aktif edildi
- [ ] Backup stratejisi belirlendi

### Docker Deployment
```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY . .
RUN dotnet publish -c Release -o out
EXPOSE 80
ENTRYPOINT ["dotnet", "out/RehabilitasyonRandevuSistemi.dll"]
```

## 🔄 Geliştirme

### Kod Standartları
- **C# Coding Conventions**: Microsoft guidelines
- **SOLID Principles**: Clean code practices
- **Async/Await**: Asenkron programlama
- **Error Handling**: Global exception handling
- **Logging**: Structured logging

### Git Workflow
1. Feature branch oluştur
2. Değişiklikleri commit et
3. Pull request oluştur
4. Code review
5. Merge to main

## 📝 API Dokümantasyonu

### Endpoints
- `GET /api/danisanlar` - Danışan listesi
- `POST /api/danisanlar` - Yeni danışan
- `GET /api/terapistler` - Terapist listesi
- `GET /api/randevular` - Randevu listesi
- `POST /api/randevular` - Yeni randevu

### Response Format
```json
{
  "success": true,
  "data": {},
  "message": "İşlem başarılı",
  "requestId": "guid"
}
```

## 🐛 Sorun Giderme

### Yaygın Sorunlar

#### 1. Veritabanı Bağlantı Hatası
```
Hata: Cannot connect to database
Çözüm: 
- LocalDB'nin çalıştığından emin olun
- Connection string'i kontrol edin
- `dotnet ef database update` komutunu çalıştırın
```

#### 2. Migration Hatası
```
Hata: Migration failed
Çözüm:
- Veritabanını silin ve yeniden oluşturun
- `dotnet ef database drop`
- `dotnet ef database update`
```

#### 3. Port Kullanımda Hatası
```
Hata: Port 5000 already in use
Çözüm:
- Farklı port kullanın: `dotnet run --urls "http://localhost:5001"`
- Veya mevcut uygulamayı kapatın
```

#### 4. İlk Giriş Sorunu
```
Hata: Admin kullanıcısı bulunamadı
Çözüm:
- Veritabanının oluşturulduğundan emin olun
- Migration'ların çalıştırıldığından emin olun
- Manuel olarak admin kullanıcısı oluşturun
```

### Log Dosyaları
- Console output: Terminal/Command Prompt
- Application logs: Console'da görünür
- Error logs: Tarayıcı Developer Tools

### Hızlı Test
```cmd
# Veritabanı bağlantısını test et
dotnet ef database update

# Uygulamayı test et
dotnet run

# Tarayıcıda aç
start http://localhost:5000
```

## 📞 Destek

### İletişim
- **Email**: support@rehabilitasyon.com
- **Documentation**: [Wiki](wiki-url)
- **Issues**: [GitHub Issues](issues-url)

### Katkıda Bulunma
1. Fork yapın
2. Feature branch oluşturun
3. Değişikliklerinizi commit edin
4. Pull request gönderin

## 📄 Lisans

Bu proje MIT lisansı altında lisanslanmıştır. Detaylar için [LICENSE](LICENSE) dosyasına bakın.

---

**Versiyon**: 1.0.0  
**Son Güncelleme**: 2024  
**Geliştirici**: Rehabilitasyon Sistemi Takımı 