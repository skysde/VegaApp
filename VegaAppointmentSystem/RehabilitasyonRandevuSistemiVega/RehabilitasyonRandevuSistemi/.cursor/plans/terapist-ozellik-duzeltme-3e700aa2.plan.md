<!-- 3e700aa2-1050-490e-bcaa-f78c5beda8df b1e3ebd2-a867-4c6d-97e7-17c84af0779b -->
# Terapist Ozellik Duzeltme Plani

## Faz 1: UzmanlikAlaniKategorisi View Dosyalari (KRITIK)

### 1.1 Index.cshtml Olustur

**Dosya:** `Views/UzmanlikAlaniKategorisi/Index.cshtml`

- Liste goruntuleme sayfasi olustur
- CRUD butonlari ekle (Yeni Ekle, Duzenle, Sil)
- Bos liste durumu icin empty state tasarimi
- Siralama, arama ve filtreleme
- Terapist Ekle/Duzenle sayfalarindaki stil ile tutarli olacak

### 1.2 Ekle.cshtml Olustur  

**Dosya:** `Views/UzmanlikAlaniKategorisi/Ekle.cshtml`

- Ad (zorunlu)
- Aciklama (opsiyonel)
- RenkKodu (varsayilan deger ile)
- IconClass (varsayilan deger ile)
- Siralama (otomatik)
- Form validation
- Geri don butonu

### 1.3 Duzenle.cshtml Olustur

**Dosya:** `Views/UzmanlikAlaniKategorisi/Duzenle.cshtml`

- Ekle.cshtml ile ayni alanlar
- Mevcut degerleri doldur
- Kullanilan uzmanlik alani silinemesin uyarisi

## Faz 2: Model ve ViewModel Temizligi

### 2.1 TerapistViewModel Duzelt

**Dosya:** `Models/ViewModels/TerapistViewModel.cs`

- `UzmanlikAlani` string property'sini KALDIR (kullanilmiyor)
- `UzmanlikAlaniKategorisiId` Required yap: `[Required(ErrorMessage = "Uzmanlik alani secimi zorunludur")]`
- `Telefon` ve `Email` validation attribute'lerini KALDIR (opsiyonel olacak)
- Property'leri mantiksal gruplara ayir ve yorum satirlari ekle

### 2.2 Terapist Model Duzelt

**Dosya:** `Models/Terapist.cs`

- `UzmanlikAlaniKategorisiId` Required yap: `[Required(ErrorMessage = "Uzmanlik alani zorunludur")]`
- Navigation property null kontrollerini guncelle
- Telefon ve Email Optional birakilacak (mevcut hali dogru)

## Faz 3: Validator Duzeltmeleri

### 3.1 TerapistViewModelValidator Guncelle

**Dosya:** `Validators/TerapistViewModelValidator.cs`

- `UzmanlikAlaniKategorisiId` validation EKLE (zorunlu)
- `UzmanlikAlani` string validation KALDIR
- `Telefon.NotEmpty()` KALDIR - sadece format kontrolu kalsin
- `Email.NotEmpty()` KALDIR - sadece format kontrolu kalsin (When ile kosullu)
- Tutarlilik sagla: Model ile Validator eslessin

## Faz 4: Controller Iyilestirmeleri

### 4.1 TerapistController Optimize Et

**Dosya:** `Controllers/TerapistController.cs`

**Line 43-59 Index Query:**

```csharp
var query = _context.Terapistler
    .Include(t => t.UzmanlikAlaniKategorisi) // EKLE: N+1 query coz
    .Where(t => t.AktifMi && !t.KurumdanAyrildiMi);
```

**Line 114-118 Ekle GET - UzmanlikAlanlari Load:**

```csharp
ViewData["UzmanlikAlanlari"] = await _context.UzmanlikAlaniKategorileri
    .Where(u => u.AktifMi)
    .OrderBy(u => u.Siralama)
    .Select(u => new SelectListItem { Value = u.Id.ToString(), Text = u.Ad })
    .ToListAsync() ?? new List<SelectListItem>();
```

- Liste bossa kullanici dostu mesaj goster
- "Uzmanlik Alani Ekle" linkini UzmanlikAlaniKategorisi/Ekle'ye yonlendir

**Line 128-233 Ekle POST - Fotograf Yükleme:**

- Fotografı yukleme kodunu ayri private metoda cikart (DRY)
- `UploadTerapistFotoAsync(IFormFile foto, string? eskiFotograf = null)` metodu olustur

**Line 239-284 Duzenle GET:**

- Include ekle: `.Include(t => t.UzmanlikAlaniKategorisi)`

**Line 291-334 Duzenle POST:**

- Fotograf yukleme varsa ayni `UploadTerapistFotoAsync` metodunu kullan

**PopulateViewDataAsync Metodu (Line 601-616):**

- Bu metod zaten iyi, her yerde kullan

### 4.2 UzmanlikAlaniKategorisiController Guncelle

**Dosya:** `Controllers/UzmanlikAlaniKategorisiController.cs`

**Line 27-44 Index:**

- Cache ekle (TerapistController'daki gibi)
- Empty state handle et
- Pagination ekle (cok fazla kategori olursa)

**Line 60-90 Ekle POST:**

- Duplicate isim kontrolu ekle
- Success sonrasi cache invalidate et

**Line 124-164 Duzenle POST:**

- Duplicate isim kontrolu ekle (kendisi haric)
- Cache invalidate et

**Line 171-208 Sil:**

- Cache invalidate et
- Soft delete dogru calisiyor ✓

**Line 215-253 QuickAdd:**

- CSRF token kontrolunu duzelt (IgnoreAntiforgeryToken kaldirilabilir)
- Cache invalidate et

## Faz 5: Service Layer Iyilestirmeleri

### 5.1 TerapistService Duzelt

**Dosya:** `Services/TerapistService.cs`

**Line 26-42 GetAllAsync:**

```csharp
var terapistler = await _unitOfWork.Terapistler
    .FindAsync(
        t => t.AktifMi && !t.KurumdanAyrildiMi,
        include: q => q.Include(t => t.UzmanlikAlaniKategorisi) // EKLE
    );
```

**Line 44-84 GetByIdAsync:**

- Include zaten var ✓
- Null kontrolu ekle

**Line 86-143 AddAsync:**

- UzmanlikAlaniKategorisiId null kontrolu ekle
- Uzmanlik alani var mi kontrol et

**Line 145-205 UpdateAsync:**

- UzmanlikAlaniKategorisiId degisirse gecerlilik kontrolu yap

### 5.2 UzmanlikAlaniKategorisiService Olustur

**Yeni Dosya:** `Services/IUzmanlikAlaniKategorisiService.cs`

**Yeni Dosya:** `Services/UzmanlikAlaniKategorisiService.cs`

- CRUD operasyonlari
- Duplicate kontrolu
- Cache yonetimi
- Terapist iliskisi kontrolu
- Controller'dan business logic'i service'e tasi

## Faz 6: View Iyilestirmeleri

### 6.1 Terapist/Ekle.cshtml Duzelt

**Dosya:** `Views/Terapist/Ekle.cshtml`

**Line 28-54 Uzmanlik Alani:**

- Required indicator ekle: `<span class="text-danger">*</span>`
- Bos liste uyarisini guncelle
- "Hizli Ekle" modal'ini KALDIR
- "Uzmanlik Alani Ekle" link'ini ekle: `<a href="/UzmanlikAlaniKategorisi/Ekle" target="_blank">Yeni Uzmanlik Alani Ekle</a>`

**Line 238-252 Telefon ve Email:**

- Required indicator'lari KALDIR
- Placeholder'lari guncelle
- Help text ekle: "Opsiyonel"

### 6.2 Terapist/Duzenle.cshtml Duzelt

**Dosya:** `Views/Terapist/Duzenle.cshtml`

- Ekle.cshtml ile ayni degisiklikleri uygula
- Modal'i kaldir, link ekle

### 6.3 Terapist/Index.cshtml Duzelt

**Dosya:** `Views/Terapist/Index.cshtml`

- Uzmanlik alani sütununu vurgula
- Uzmanlik alani bossa "Tanimlanmamis" goster (artik olmamali)

## Faz 7: Randevu Entegrasyonu Kontrolu

### 7.1 RandevuService Kontrol

**Dosya:** `Services/RandevuService.cs`

- Line 252-310 CreateRandevuAsync: UzmanlikAlaniKategorisiId kontrolu var mi?
- Terapistin uzmanlik alani ile randevunun uzmanlik alani eslesmeli mi? (is kurali)

### 7.2 RandevuApiController Kontrol

**Dosya:** `Controllers/RandevuApiController.cs`

- Line 615-641 GetTerapistUzmanlikAlani: Include ekle
- Null safety kontrolu

## Faz 8: Cache Service Iyilestirmesi

### 8.1 ICacheService'e UzmanlikAlani Metodlari Ekle

**Dosya:** `Services/ICacheService.cs`

- `InvalidateUzmanlikAlaniCache()` metodu ekle

### 8.2 CacheService'i Guncelle

**Dosya:** `Services/CacheService.cs`

- UzmanlikAlani cache invalidation metodunu implement et
- Cache key'leri tutarli hale getir

## Faz 9: Dependency Injection

### 9.1 Program.cs Guncelle

**Dosya:** `Program.cs`

- `IUzmanlikAlaniKategorisiService` ve `UzmanlikAlaniKategorisiService` kaydet
- Scoped/Transient/Singleton duzgun secilsin

## Faz 10: Test ve Validasyon

### 10.1 Manuel Test Senaryolari

1. Uzmanlik alani olmadan sistem acilir mi?
2. Uzmanlik alani eklenebiliyor mu?
3. Uzmanlik alani secilemeden terapist eklenebiliyor mu? (HAYIR olmali)
4. Terapist telefon/email olmadan eklenebiliyor mu? (EVET olmali)
5. Randevu terapist uzmanlik alani ile birlikte olusturuluyor mu?
6. Cache dogru calisiyor mu?
7. Validation mesajlari tutarli mi?

### 10.2 Linter Hatalari Kontrolu

- Tum degisiklikleri yaptiktan sonra linter hatalarini kontrol et ve duzelt

## Onemli Dosyalar

**Degistirilecek:**

- Models/ViewModels/TerapistViewModel.cs
- Models/Terapist.cs
- Validators/TerapistViewModelValidator.cs
- Controllers/TerapistController.cs
- Controllers/UzmanlikAlaniKategorisiController.cs
- Services/TerapistService.cs
- Views/Terapist/Ekle.cshtml
- Views/Terapist/Duzenle.cshtml
- Views/Terapist/Index.cshtml

**Olusturulacak:**

- Views/UzmanlikAlaniKategorisi/Index.cshtml
- Views/UzmanlikAlaniKategorisi/Ekle.cshtml
- Views/UzmanlikAlaniKategorisi/Duzenle.cshtml
- Services/IUzmanlikAlaniKategorisiService.cs
- Services/UzmanlikAlaniKategorisiService.cs

## Beklenen Sonuc

- Her terapistin mutlaka bir uzmanlik alani olmali
- Telefon ve email opsiyonel kalmali
- Uzmanlik alani yonetimi icin tam fonksiyonel UI
- N+1 query problemleri cozulmus olmali
- Kod tekrari azalmis (DRY)
- Cache tutarli sekilde kullanilmali
- Validator ve model uyumlu olmali
- Hic veri girilmemis durumda bile sistem hatasiz acilmali

### To-dos

- [ ] UzmanlikAlaniKategorisi View dosyalarini olustur (Index, Ekle, Duzenle)
- [ ] TerapistViewModel ve Terapist modellerini duzelt, UzmanlikAlani zorunlu yap
- [ ] TerapistViewModelValidator'i guncelle, telefon/email opsiyonel, uzmanlik zorunlu
- [ ] TerapistController ve UzmanlikAlaniKategorisiController'i optimize et
- [ ] Service katmanini iyilestir, UzmanlikAlaniKategorisiService olustur
- [ ] Terapist view dosyalarini guncelle, required indicator'lari duzenle
- [ ] Randevu entegrasyonunu kontrol et, include'lari ekle
- [ ] Cache service'i iyilestir, UzmanlikAlani cache metodlari ekle
- [ ] Program.cs'de dependency injection kayitlarini guncelle
- [ ] Manuel test yap ve linter hatalarini duzelt