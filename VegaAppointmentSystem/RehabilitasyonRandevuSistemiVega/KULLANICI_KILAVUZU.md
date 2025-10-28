# 🏥 Rehabilitasyon Randevu Sistemi - Kullanıcı Kılavuzu

## 📋 İçindekiler
1. [Sistem Gereksinimleri](#sistem-gereksinimleri)
2. [Kurulum](#kurulum)
3. [İlk Giriş](#ilk-giriş)
4. [Temel İşlemler](#temel-işlemler)
5. [Gelişmiş Özellikler](#gelişmiş-özellikler)
6. [Sorun Giderme](#sorun-giderme)

---

## 🖥️ Sistem Gereksinimleri

### Minimum Gereksinimler
- **İşletim Sistemi:** Windows 10/11, macOS 10.15+, Ubuntu 18.04+
- **RAM:** 4 GB
- **Depolama:** 10 GB boş alan
- **İnternet:** Aktif bağlantı (ilk kurulum için)

### Önerilen Gereksinimler
- **İşletim Sistemi:** Windows 11, macOS 12+, Ubuntu 20.04+
- **RAM:** 8 GB
- **Depolama:** 20 GB boş alan
- **İnternet:** Hızlı bağlantı

---

## 🚀 Kurulum

### Kurulum Adımları
```bash
# 1. .NET 8.0 SDK'yı indirin
# https://dotnet.microsoft.com/download

# 2. SQL Server'ı kurun
# https://www.microsoft.com/sql-server

# 3. Projeyi klonlayın
git clone [proje-url]
cd RehabilitasyonRandevuSistemiVega/RehabilitasyonRandevuSistemi

# 4. Bağımlılıkları yükleyin
dotnet restore

# 5. Veritabanını oluşturun
dotnet ef database update

# 6. Uygulamayı başlatın
dotnet run
```

### Tarayıcıda Açın
```
https://localhost:5001
```

---

## 🔐 İlk Giriş

### Varsayılan Kullanıcı Bilgileri
- **Kullanıcı Adı:** `admin`
- **Şifre:** `admin123`
- **Rol:** Sistem Yöneticisi

### Güvenlik Önerileri
1. İlk girişten sonra şifrenizi değiştirin
2. Güçlü bir şifre kullanın (büyük/küçük harf, rakam, özel karakter)
3. Şifrenizi kimseyle paylaşmayın

---

## 📅 Temel İşlemler

### 1. Randevu Oluşturma
1. **Ana Sayfa** → **Randevu Ekle** butonuna tıklayın
2. **Danışan** seçin (yoksa önce danışan ekleyin)
3. **Terapist** seçin
4. **Seans Tipi** belirleyin
5. **Tarih ve Saat** seçin
6. **Ücret** bilgisini girin
7. **Kaydet** butonuna tıklayın

### 2. Danışan Ekleme
1. **Danışanlar** menüsüne gidin
2. **Yeni Danışan** butonuna tıklayın
3. Gerekli bilgileri doldurun:
   - Ad Soyad
   - Telefon
   - E-posta
   - Doğum Tarihi
   - Cinsiyet
   - Terapist
4. **Kaydet** butonuna tıklayın

### 3. Terapist Ekleme
1. **Terapistler** menüsüne gidin
2. **Yeni Terapist** butonuna tıklayın
3. Gerekli bilgileri doldurun:
   - Ad Soyad
   - E-posta
   - Telefon
   - Uzmanlık Alanı
4. **Kaydet** butonuna tıklayın

### 4. Ödeme Alma
1. **Ödemeler** menüsüne gidin
2. **Yeni Ödeme** butonuna tıklayın
3. **Danışan** seçin
4. **Ödeme Tutarı** girin
5. **Ödeme Tipi** seçin (Nakit, Kredi Kartı, vb.)
6. **Kaydet** butonuna tıklayın

---

## 🎯 Gelişmiş Özellikler

### 1. Haftalık Takvim Görünümü
- **Ana Sayfa**'da haftalık takvim görünür
- Randevuları sürükle-bırak ile düzenleyebilirsiniz
- Boş saatlere tıklayarak hızlı randevu oluşturabilirsiniz

### 2. Grup Seansları
1. **Grup Seansları** menüsüne gidin
2. **Yeni Grup Seansı** oluşturun
3. **Katılımcıları** ekleyin
4. **Tarih ve Saat** belirleyin

### 3. Raporlama
- **Raporlama** menüsünden çeşitli raporlara erişebilirsiniz:
  - Randevu Raporu
  - Terapist Raporu
  - Danışan Raporu
  - Ödeme Analizi
  - Seans Tipi Raporu

### 4. Arama ve Filtreleme
- Her sayfada **arama kutusu** bulunur
- **Tarih aralığı** filtreleme yapabilirsiniz
- **Durum** bazlı filtreleme mevcuttur

---

## 🔧 Sorun Giderme

### Sık Karşılaşılan Sorunlar

#### 1. Uygulama Açılmıyor
**Çözüm:**
- .NET 8.0 SDK'nın kurulu olduğundan emin olun
- Port 5000/5001'in boş olduğunu kontrol edin
- Firewall ayarlarını kontrol edin

#### 2. Veritabanı Bağlantı Hatası
**Çözüm:**
- SQL Server'ın çalıştığından emin olun
- Connection string'i kontrol edin
- Migration'ları çalıştırın: `dotnet ef database update`

#### 3. Randevu Çakışması
**Çözüm:**
- Aynı terapist için aynı saatte birden fazla randevu olamaz
- Farklı bir saat seçin
- Terapist değiştirin

#### 4. Performans Sorunları
**Çözüm:**
- Tarayıcı önbelleğini temizleyin
- Uygulamayı yeniden başlatın
- Veritabanı indekslerini kontrol edin

### Teknik Destek
- **E-posta:** support@rehabilitasyon.com
- **Telefon:** +90 xxx xxx xx xx
- **Çalışma Saatleri:** Pazartesi-Cuma 09:00-18:00

---

## 📞 İletişim

### Geliştirici Bilgileri
- **Firma:** Vega Yazılım
- **E-posta:** info@vegayazilim.com
- **Web:** www.vegayazilim.com

### Lisans
Bu yazılım özel lisans altında dağıtılmaktadır.
Tüm hakları saklıdır.

---

## 📝 Sürüm Geçmişi

### v1.0.0 (2024-01-15)
- ✅ İlk sürüm
- ✅ Temel randevu yönetimi
- ✅ Danışan ve terapist yönetimi
- ✅ Ödeme takibi
- ✅ Raporlama sistemi
- ✅ Haftalık takvim görünümü
- ✅ Real-time güncellemeler
- ✅ Güvenlik ve yetkilendirme

---

**🎉 Rehabilitasyon Randevu Sistemi'ni kullandığınız için teşekkürler!** 