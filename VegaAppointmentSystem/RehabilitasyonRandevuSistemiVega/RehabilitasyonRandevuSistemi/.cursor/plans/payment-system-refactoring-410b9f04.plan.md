<!-- 410b9f04-0850-4001-aa4f-6960fc4ead94 4769c7cf-b0f6-4edf-8662-c1cb19540de4 -->
# Ödeme ve Grup Seansı Sistemi Yeniden Yapılandırma

## 🎯 Hedefler

1. **Bireysel Randevular**: Her randevuda ücret manuel girilecek (sabit ücret yok)
2. **Grup Seansları**: Sadece danışan bazlı bireysel ücret (her katılımcı için ayrı ücret)
3. **Temizlik**: UcretTuru alanı kaldırılacak, RandevuKatilimci modeli silinecek
4. **Görünüm**: "Ana danışan + X kişi" yerine tüm katılımcı isimleri gösterilecek

## 📋 Uygulama Adımları

### Faz 1: Database ve Model Temizliği

**Hedef**: Gereksiz alanları ve modelleri kaldır, veritabanını temizle

#### 1.1 RandevuKatilimci Modelini Kaldır

- `Models/RandevuKatilimci.cs` dosyasını sil
- `ApplicationDbContext.cs`'den `DbSet<RandevuKatilimci>` kaldır
- İlgili konfigürasyonları temizle

#### 1.2 Randevu Modelini Güncelle

- `Models/Randevu.cs`:
- `UcretTuru` property'sini kaldır
- `GrupKatilimcilar` navigation property'sini `ICollection<GrupSeansiKatilimci>` olarak güncelle
- İlgili display attribute'ları temizle

#### 1.3 HizliRandevuRequest Modelini Güncelle

- `Models/ViewModels/ApiRequestModels.cs`:
- `UcretTuru` property'sini kaldır
- `DanisanUcretleri` listesini kullanılabilir hale getir

#### 1.4 Migration Oluştur

- Yeni migration: `RemoveUcretTuruAndCleanup`
- `UcretTuru` kolonunu Randevular tablosundan kaldır
- `RandevuKatilimci` tablosunu sil (varsa)
- Mevcut grup randevu verilerini temizle

#### 1.5 Database'i Temizle ve Migrate Et

- Mevcut veritabanını sil (test verisi)
- Migration'ları sıfırdan uygula
- DataSeeder'ı güncelle

### Faz 2: Backend Business Logic Güncellemeleri

**Hedef**: Grup randevu oluşturma ve ücret hesaplama mantığını yeniden yaz

#### 2.1 RandevuController Güncellemeleri

- `CreateGrupSeansiKatilimcilarAsync()` metodunu tamamen yeniden yaz
- UcretTuru kontrollerini kaldır
- `List<DanisanUcretModel>` parametresi al
- Her danışan için ayrı ücret kaydet

#### 2.2 RandevuFactoryService Güncellemeleri

- `CreateHizliRandevuAsync()` metodunu güncelle
- UcretTuru parametresini kaldır
- Grup seansları için DanisanUcretleri listesini işle
- Grup toplam ücret hesaplamasını ekle

#### 2.3 GrupKatilimcilar API Endpoint Ekle

- `RandevuController.cs`'e yeni endpoint:
- `GET /Randevu/GrupKatilimcilar/{id}`
- Katılımcı detaylarını JSON olarak döndür
- Include Danisan entity

#### 2.4 ViewModel Güncellemeleri

- `RandevuViewModel` ve diğer ViewModellere ekle:
- `List<string> GrupKatilimciIsimleri`
- `string GrupKatilimciIsimleriText`
- Service'lerde ViewModel mapping'leri güncelle

### Faz 3: Frontend (UI) Değişiklikleri

**Hedef**: Kullanıcı arayüzünü yeni sisteme göre güncelle

#### 3.1 Randevu Oluşturma Modal'ı (Views/Home/Index.cshtml)

- UcretTuru dropdown'unu tamamen kaldır
- Grup seansı seçildiğinde:
- Her seçilen danışan için dinamik ücret input alanı oluştur
- Toplam ücreti otomatik hesapla ve göster

#### 3.2 JavaScript Fonksiyonları Güncelle

- `ucretTuruDegisti()` fonksiyonunu kaldır
- `collectUcretData()` fonksiyonunu sadeleştir
- Yeni fonksiyon: `updateDanisanUcretInputs()` - Danışan seçildiğinde ücret inputları oluştur
- Form validasyonunu güncelle

#### 3.3 Takvim Görünümlerini Güncelle

- **Günlük Takvim** (Views/Home/Index.cshtml, satır ~427-446):
- "Ana danışan + X kişi" gösterimini kaldır
- Tüm katılımcı isimlerini göster: "Ahmet, Mehmet, Ayşe"
- **Haftalık Takvim** (Views/TakvimGorunum/Haftalik.cshtml):
- Aynı değişiklikleri uygula
- **Aylık Takvim** (Views/TakvimGorunum/Aylik.cshtml):
- Aynı değişiklikleri uygula

#### 3.4 Randevu Listesi Güncelle (Views/Randevu/Index.cshtml)

- Grup seansı gösterimini düzelt (satır ~653-677)
- "Ana danışan" metnini kaldır
- Tüm katılımcı isimlerini virgülle ayırarak göster

#### 3.5 Randevu Detay Sayfası Güncelle (Views/Randevu/Detay.cshtml)

- "Ana danışan" referanslarını kaldır (satır ~39-42)
- Tüm katılımcıları eşit şekilde göster
- Ücret bilgilerini her katılımcı için ayrı göster

#### 3.6 Danışan Detay Sayfası Güncelle (Views/Danisan/Detay.cshtml)

- Grup seansları tablosunu güncelle
- Diğer katılımcıları göster

### Faz 4: Service Layer Güncellemeleri

**Hedef**: Service katmanındaki ilgili metodları güncelle

#### 4.1 RandevuService Güncellemeleri

- Grup randevu sorgularını güncelle
- GrupKatilimcilar'ı Include et
- ViewModel mapping'lerde katılımcı isimlerini ekle

#### 4.2 BakiyeService Güncellemeleri

- Grup seansı borç hesaplamasını kontrol et
- Her katılımcı için ayrı borç kaydı oluştur

### Faz 5: Test ve Validasyon

**Hedef**: Tüm değişiklikleri test et ve doğrula

#### 5.1 Unit Testler

- Grup randevu oluşturma testleri
- Ücret hesaplama testleri
- ViewModel mapping testleri

#### 5.2 Integration Testler

- API endpoint testleri
- Database işlemleri testleri
- SignalR bildirimleri testleri

#### 5.3 Manuel UI Testleri

- Bireysel randevu oluşturma
- Grup randevu oluşturma (her danışan için farklı ücret)
- Takvimde görünüm kontrolü
- Liste görünümü kontrolü
- Detay sayfası kontrolü

#### 5.4 Edge Case Testleri

- Tek kişilik grup seansı
- 10+ kişilik grup seansı
- Ücret 0 olan katılımcı
- Kısmi ödeme senaryoları

### Faz 6: Documentation ve Son Rötuşlar

**Hedef**: Dokümantasyon ve kod kalitesi

#### 6.1 Kod Dokümantasyonu

- XML yorumlarını güncelle
- Değişiklik notları ekle
- API dokümantasyonu güncelle

#### 6.2 README Güncelleme

- Yeni ücret sistemi dokümante et
- Kullanım örnekleri ekle

#### 6.3 DataSeeder Güncelleme

- Yeni sisteme uygun test verileri oluştur
- Örnek grup seansları ekle

## ⚠️ Kritik Noktalar

1. **Migration Sırası**: Önce UcretTuru kaldır, sonra RandevuKatilimci
2. **Navigation Properties**: Randevu.GrupKatilimcilar mutlaka güncellenecek
3. **API Contract**: Frontend'deki JSON beklentilerini kırma
4. **SignalR**: Grup randevu bildirimlerini güncelle
5. **Caching**: Cache invalidation'ları kontrol et

## 📝 Notlar

- Test verileri silineceği için migration'da veri dönüşümü gerekmez
- Mevcut database drop edilip sıfırdan oluşturulacak
- Tüm değişiklikler backward compatible olmak zorunda değil
- Performance optimizasyonu için N+1 query'lere dikkat et

### To-dos

- [ ] RandevuKatilimci modelini ve UcretTuru alanını kaldır, Randevu modelini güncelle
- [ ] Database migration oluştur: UcretTuru kaldır, RandevuKatilimci tablosunu sil
- [ ] Database'i temizle, migration'ları uygula, DataSeeder'ı güncelle
- [ ] RandevuController'da grup seansı metodlarını yeniden yaz, UcretTuru logic'ini kaldır
- [ ] RandevuFactoryService'i güncelle, danışan bazlı ücret sistemini implement et
- [ ] GrupKatilimcilar API endpoint'i ekle (/Randevu/GrupKatilimcilar/{id})
- [ ] ViewModel'lere GrupKatilimciIsimleri ekle, mapping'leri güncelle
- [ ] Randevu oluşturma modal'ını güncelle: UcretTuru dropdown kaldır, danışan bazlı ücret inputları ekle
- [ ] JavaScript fonksiyonlarını güncelle: ucretTuruDegisti kaldır, yeni ücret input sistemi ekle
- [ ] Takvim görünümlerini güncelle: tüm katılımcı isimlerini göster, ana danışan konseptini kaldır
- [ ] Liste ve detay sayfalarını güncelle: grup seansı gösterimini düzelt
- [ ] RandevuService ve BakiyeService'i güncelle, grup randevu sorgularını optimize et
- [ ] Tüm senaryoları test et: bireysel/grup randevu oluşturma, görünümler, ödeme takibi
- [ ] Kod dokümantasyonu, README ve DataSeeder güncelle