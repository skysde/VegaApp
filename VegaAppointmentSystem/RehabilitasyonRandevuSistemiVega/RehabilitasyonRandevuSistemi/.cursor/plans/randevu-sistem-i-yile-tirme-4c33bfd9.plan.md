<!-- 4c33bfd9-efde-4fd3-be0c-d5052dc62033 b4385cde-7b5a-45db-abaf-8b11c62983cc -->
# Randevu Takip Sistemi - Kapsamlı İyileştirme Planı

## 📋 Genel Bakış

Bu plan, rehabilitasyon randevu sisteminin müşteri ihtiyaçlarına göre geliştirilmesi, kullanılmayan kodların temizlenmesi ve kod kalitesinin artırılması için hazırlanmıştır.

## 🎯 Kritik Eksik Özellikler (Öncelik: YÜKSEK)

### 1. Tekrarlayan Randevu Sistemi (MUST-HAVE)

**Problem:** Şu anda randevular tek tek oluşturuluyor. Müşteri her hafta aynı danışan için aynı saatte randevu oluşturmak zorunda kalıyor.

**Çözüm:** Otomatik tekrarlayan randevu sistemi

**Değişiklikler:**

#### A. Database Modeli Güncellemeleri

**Dosya:** `Models/Randevu.cs`

- Yeni alanlar ekle:
  - `TekrarlayanRandevuGrupId` (Guid?) - Aynı serideki tüm randevular için ortak ID
  - `TekrarlayanMi` (bool) - Bu randevu bir serinin parçası mı?
  - `TekrarPeriyodu` (enum: Haftalik, Aylik, Ozel) - Tekrar sıklığı
  - `TekrarSayisi` (int?) - Kaç hafta/ay tekrar edecek (null = süresiz)
  - `TekrarSiraNo` (int?) - Serideki sıra numarası (1, 2, 3...)
  - `AnaTekrarRandevuId` (int?) - İlk randevunun ID'si (referans)
```csharp
// Tekrarlayan randevu özellikleri
[Display(Name = "Tekrarlayan Randevu Grup ID")]
public Guid? TekrarlayanRandevuGrupId { get; set; }

[Display(Name = "Tekrarlayan mı?")]
public bool TekrarlayanMi { get; set; } = false;

[Display(Name = "Tekrar Periyodu")]
public TekrarPeriyodu? TekrarPeriyodu { get; set; }

[Display(Name = "Tekrar Sayısı")]
public int? TekrarSayisi { get; set; }

[Display(Name = "Sıra No")]
public int? TekrarSiraNo { get; set; }

[Display(Name = "Ana Randevu")]
public int? AnaTekrarRandevuId { get; set; }
```


#### B. Yeni Enum Oluştur

**Dosya:** `Models/Enums/TekrarPeriyodu.cs` (YENİ)

```csharp
public enum TekrarPeriyodu
{
    [Display(Name = "Haftalık")]
    Haftalik = 1,
    
    [Display(Name = "2 Haftada Bir")]
    IkiHaftadaBir = 2,
    
    [Display(Name = "Aylık")]
    Aylik = 3
}
```

#### C. Servis Metodu - Tekrarlayan Randevu Oluşturma

**Dosya:** `Services/IRandevuFactoryService.cs`

- Yeni interface metodu ekle:
```csharp
Task<(bool basarili, string mesaj, List<int> randevuIdleri)> CreateTekrarlayanRandevuAsync(
    RandevuViewModel model,
    TekrarPeriyodu periyod,
    int tekrarSayisi,
    int olusturanKullaniciId);
```


**Dosya:** `Services/RandevuFactoryService.cs`

- İmplementasyon ekle:
  - Guid oluştur (grup ID)
  - Döngü ile belirlenen sayıda randevu oluştur
  - Her randevu için:
    - Tarihi periyoda göre hesapla (haftalık +7 gün, aylık +30 gün)
    - Terapist müsaitlik kontrolü
    - Çakışma kontrolü
    - Başarısız olanları logla, devam et

#### D. Controller Güncelleme

**Dosya:** `Controllers/RandevuController.cs`

- `HizliEkle` metodunu güncelle:
  - Request modeline `tekrarlayanMi`, `tekrarPeriyodu`, `tekrarSayisi` parametreleri ekle
  - Eğer `tekrarlayanMi = true` ise `CreateTekrarlayanRandevuAsync` çağır
  - UI'a toplam oluşturulan randevu sayısını bildir

#### E. UI Güncellemeleri

**Dosya:** `Views/Home/Index.cshtml` (Randevu oluşturma modal)

- Checkbox ekle: "Tekrarlayan Randevu"
- Checkbox işaretlendiğinde göster:
  - Dropdown: Periyot seçimi (Haftalık, 2 Haftada Bir, Aylık)
  - Number input: Tekrar sayısı (1-52 arası)
  - Bilgi metni: "X hafta boyunca her Y'da randevu oluşturulacak"

### 2. İptal Edilmiş Randevuları Görünür Yapma

**Problem:** İptal edilmiş randevular sistemde `AktifMi = false` ile soft-delete yapılıyor, takvimde görünmüyor.

**Çözüm:** İptal durumunu yeni mantıkla yönetme

#### A. Model Güncellemesi

**Dosya:** `Models/Randevu.cs`

- `AktifMi` alanı silinmemeli AMA anlamı değişmeli:
  - `AktifMi = true` AND `RandevuDurumu = Iptal` → İptal ama görünür
  - `AktifMi = false` → Kalıcı olarak silinen (soft delete)

- Yeni alan ekle:
```csharp
[Display(Name = "Yerine Oluşturulan Randevu")]
public int? YerineOlusturulanRandevuId { get; set; }

[ForeignKey(nameof(YerineOlusturulanRandevuId))]
public virtual Randevu? YerineOlusturulanRandevu { get; set; }
```


#### B. Controller Güncelleme

**Dosya:** `Controllers/RandevuController.cs`

- `IptalEt` metodunu güncelle:
  - Randevuyu iptal et (`RandevuDurumu = Iptal`)
  - `AktifMi = true` olarak KORU (görünür kalsın)
  - İptal nedenini kaydet

- Yeni metod: `IptalEdipYeniEkle`
  - Eski randevuyu iptal et
  - Yeni randevu oluştur
  - `YerineOlusturulanRandevuId` linkini kur

#### C. Takvim Görünümü Güncelleme

**Dosya:** `Services/RandevuService.cs` → `GetGunlukTakvimAsync`

- Query'yi güncelle:
```csharp
.Where(r => r.AktifMi) // İptal edilmiş olanlar da gelsin
```


**Dosya:** `Views/Home/Index.cshtml` veya takvim rendering

- CSS class ekle iptal edilmiş randevular için:
```css
.randevu-iptal {
    background-color: #f8f9fa !important;
    opacity: 0.6;
    text-decoration: line-through;
    border: 2px dashed #dc3545;
}
```

- Kart üzerine badge ekle: "İPTAL EDİLDİ"
- İptal nedenini tooltip'te göster

#### D. Randevu Listesi Güncelleme

**Dosya:** `Controllers/RandevuController.cs` → `Index`

- Filtre ekle:
  - "Tümü" (varsayılan)
  - "Sadece Aktif"
  - "Sadece İptal Edilmiş"

### 3. Randevu Değiştirme İyileştirmeleri

**Dosya:** `Controllers/RandevuController.cs` → `Duzenle`

- Tarih/saat değişikliği için uyarı ekle:
  - "Bu bir tekrarlayan randevu. Sadece bu randevuyu mu, yoksa tüm seriyi mi değiştirmek istiyorsunuz?"
  - Seçenekler: "Sadece Bu", "Bu ve Sonrası", "Tüm Seri"

## 🗑️ Kullanılmayan Kod Temizliği (Öncelik: ORTA)

### 1. Obsolete SeansTipi Referanslarını Temizle

**Etkilenen Dosyalar (38 dosya):**

- `Models/Randevu.cs` (satır 40-43)
- `Models/Terapist.cs` (satır 31-34)
- Tüm migration dosyaları (dokümantasyon amaçlı koruyabiliriz)
- 20+ controller ve service dosyası

**Aksiyon:**

1. `[Obsolete]` attribute'lu tüm `UzmanlikAlani` (string) property'lerini SIL
2. İlgili tüm referansları `UzmanlikAlaniKategorisiId` kullanacak şekilde güncelle
3. Migration oluştur: `RemoveObsoleteUzmanlikAlaniStringField`

### 2. Kullanılmayan GrupId Alanını Kaldır

**Dosya:** `Models/Randevu.cs` (satır 46-47)

```csharp
// public int? GrupId { get; set; } // KALDIRILACAK
```

- Migration oluştur: `RemoveUnusedGrupIdField`

### 3. Gereksiz Cache Servislerini Birleştir

**Silinecek Dosyalar:**

- `Services/AdvancedCacheService.cs`
- `Services/IRandevuCacheService.cs`
- `Services/RandevuCacheService.cs`

**Korunacak:**

- `Services/ICacheService.cs` (temel interface)
- Tek bir implementasyon yeterli

**Aksiyon:**

1. Tüm cache işlemlerini `ICacheService` üzerinden yap
2. `RandevuCacheService` özel metodlarını `ICacheService`'e taşı veya sil
3. Bağımlılıkları güncelle

### 4. Audit Field Tutarlılığı

**Problem:** Bazı modeller `AuditableEntity`'den türüyor, bazıları manuel audit alanları içeriyor.

**Tutarsız Modeller:**

- `Odeme.cs` (satır 64-74)
- `AileToplantisi.cs` (satır 58-62)
- `SeansNotu.cs` (satır 75-84)

**Aksiyon:**

1. Tüm bu modelleri `AuditableEntity`'den türet
2. Duplicate audit alanlarını kaldır
3. Migration oluştur (alan isimleri aynıysa migration gereksiz)

## 🔄 Kod Tekrarı Giderme (Öncelik: DÜŞÜK)

### 1. Çakışma Kontrolü Birleştir

**Silinecek:** `Services/RandevuService.cs` → `CheckCakismaAsync` (satır 465-484)

**Korunacak:** `Services/RandevuFactoryService.cs` → `CheckCakismaAsync`

**Aksiyon:**

- `RandevuService`'teki metodu sil
- Tüm çağrıları `RandevuFactoryService` metodunu kullanacak şekilde değiştir

### 2. SelectList Helper Oluştur

**Yeni Dosya:** `Helpers/SelectListHelper.cs`

```csharp
public static class SelectListHelper
{
    public static async Task<List<SelectListItem>> GetDanisanlarAsync(ApplicationDbContext context)
    public static async Task<List<SelectListItem>> GetTerapistlerAsync(ApplicationDbContext context)
    public static async Task<List<SelectListItem>> GetUzmanlikAlanlariAsync(ApplicationDbContext context)
}
```

**Aksiyon:**

- Tüm controller'lardaki tekrarlayan SelectList kodlarını bu helper'a taşı
- Controller'larda helper'ı kullan

### 3. Validation Attributes Tutarlı Kullan

**Aksiyon:**

- `Danisan`, `Terapist`, `Personel` modellerinde TC Kimlik ve Telefon validasyonlarını kontrol et
- Tümünde `[TurkishTcKimlik]` ve `[TurkishPhone]` attribute'larını kullan
- Manual validation metodlarını kaldır (örn: `Danisan.ValidateTcKimlikNo`)

## 📊 Database Migration Planı

**Sıralı Migration'lar:**

1. `AddTekrarlayanRandevuFields` - Tekrarlayan randevu alanları
2. `AddYerineOlusturulanRandevuLink` - İptal-yeni randevu ilişkisi
3. `RemoveObsoleteUzmanlikAlaniString` - Eski UzmanlikAlani string alanları
4. `RemoveUnusedGrupIdField` - Kullanılmayan GrupId
5. `ConsolidateAuditFields` - Audit alanları standardizasyonu (gerekirse)

## 🧪 Test Senaryoları

### Tekrarlayan Randevu Test'leri:

1. ✅ Haftalık 4 randevu oluştur, hepsinin doğru tarihlerde olduğunu kontrol et
2. ✅ Tekrar serisinin ortasındaki bir randevuyu iptal et, diğerlerinin etkilenmediğini doğrula
3. ✅ Çakışan saatte tekrar randevu oluşturmaya çalış, hata verdiğini kontrol et
4. ✅ Terapist izinli olduğunda o hafta için randevu oluşturulmamalı

### İptal Randevu Test'leri:

1. ✅ Randevuyu iptal et, takvimde soluk/üstü çizili görünsün
2. ✅ İptal edilmiş randevu ile aynı saatte yeni randevu oluştur
3. ✅ İptal nedenini görüntüle
4. ✅ İptal edilmiş randevuyu yeniden aktif hale getir (gerekirse)

## 📝 Notlar

- **Personel modeli:** Non-therapist personel için kullanılıyor, SİLİNMEMELİ
- **Geçmiş veri uyumluluğu:** Müşteri geçmiş verilerini yükleyecek, migration'lar geri dönüştürülebilir olmalı
- **Performans:** Toplu randevu oluşturmada transaction kullan, başarısız olanları logla
- **UI/UX:** Tekrarlayan randevu oluştururken progress indicator göster

### To-dos

- [ ] Randevu modelini tekrarlayan randevu alanlarıyla güncelle (TekrarlayanRandevuGrupId, TekrarlayanMi, TekrarPeriyodu, vb.)
- [ ] TekrarPeriyodu enum'unu oluştur (Haftalik, IkiHaftadaBir, Aylik)
- [ ] RandevuFactoryService'e CreateTekrarlayanRandevuAsync metodunu ekle
- [ ] RandevuController'ı tekrarlayan randevu desteğiyle güncelle
- [ ] Randevu oluşturma modal'ına tekrarlayan randevu seçenekleri ekle
- [ ] Randevu modeline YerineOlusturulanRandevuId alanı ekle
- [ ] IptalEt ve IptalEdipYeniEkle metodlarını güncelle (AktifMi=true kalsın)
- [ ] Takvim görünümünde iptal edilmiş randevuları soluk/çizgili göster
- [ ] Obsolete UzmanlikAlani (string) alanlarını ve referanslarını kaldır
- [ ] Kullanılmayan GrupId alanını kaldır
- [ ] Gereksiz cache servislerini birleştir veya kaldır
- [ ] Audit field'ları için tüm modelleri AuditableEntity'den türet
- [ ] Çakışma kontrolü metodunu tek bir yerde topla
- [ ] SelectList oluşturma kodlarını SelectListHelper'a taşı
- [ ] Validation attribute'larını tutarlı kullan, manuel validation'ları kaldır
- [ ] AddTekrarlayanRandevuFields migration'unu oluştur ve çalıştır
- [ ] AddYerineOlusturulanRandevuLink migration'unu oluştur ve çalıştır
- [ ] RemoveObsoleteUzmanlikAlaniString migration'unu oluştur ve çalıştır
- [ ] Tekrarlayan randevu ve iptal görünürlüğü için test senaryolarını çalıştır