<!-- 30bbaf11-66b6-4173-ade4-c6c06bbc4501 b7f3af64-1277-4913-af37-379ed4a688a5 -->
# Rehabilitasyon Randevu Sistemi - Kapsamlı Geliştirme Planı

## Genel Bakış

Bu plan, sistemin mevcut durumunu analiz ederek eksik özellikleri ekleyecek ve mevcut özellikleri iyileştirecektir. Tüm geliştirmeler mevcut mimari ile uyumlu olacak şekilde yapılacaktır.

## 1. Doktor Yönetimi Sistemi

### 1.1 Doktor Modeli Oluşturma

**Yeni Dosya:** `Models/Doktor.cs`

Doktorlar için ayrı bir tablo oluşturulacak:
- Ad Soyad
- Uzmanlık Alanı
- Telefon
- Email
- Hastane/Kurum
- TC Kimlik No
- Diploma No
- Adres
- Fotoğraf
- Not

**Yeni Dosya:** `Models/DanisanDoktor.cs` (Many-to-Many ilişki)

Danışan-Doktor ilişkisi için ara tablo:
- DanisanId
- DoktorId
- BaslangicTarihi
- BitisTarihi (null olabilir - hala takip ediyorsa)
- TakipNotu

### 1.2 DoktorRaporu Güncelleme

`Models/DoktorRaporu.cs` dosyasına eklenecek:
- `TakipEdenDoktorlar` navigation property (ICollection<DanisanDoktor>)
- Raporda birden fazla doktor seçilebilecek

### 1.3 Controller ve Service

**Yeni Dosyalar:**
- `Controllers/DoktorController.cs` - CRUD işlemleri
- `Services/IDoktorService.cs` ve `Services/DoktorService.cs`
- `Models/ViewModels/DoktorViewModel.cs`

### 1.4 Views

**Yeni Dosyalar:**
- `Views/Doktor/Index.cshtml` - Doktor listesi
- `Views/Doktor/Ekle.cshtml` - Yeni doktor ekleme
- `Views/Doktor/Duzenle.cshtml` - Doktor düzenleme
- `Views/Doktor/Detay.cshtml` - Doktor detayları

### 1.5 Danışan Formuna Entegrasyon

`Views/Danisan/Ekle.cshtml` ve `Duzenle.cshtml`:
- Takip eden doktorları seçme (multi-select)
- Doktor ekleme quick-add butonu

## 2. Devamsızlık ve İzin Grafikleri

### 2.1 Grafik Kütüphanesi

Chart.js kullanılacak (zaten projede mevcut).

### 2.2 Devamsızlık Grafikleri

**Güncellenecek Dosya:** `Controllers/DevamsizlikController.cs`

Yeni action eklenecek:
- `Grafikler()` - Grafik sayfası
- `GetDevamsizlikGrafikData(string tip, DateTime? baslangic, DateTime? bitis)` - JSON API

**Yeni Dosya:** `Views/Devamsizlik/Grafikler.cshtml`

Grafikler:
- Aylık devamsızlık trendi (çizgi grafik)
- Devamsızlık türlerine göre dağılım (pasta grafik)
- Kişi bazlı devamsızlık karşılaştırması (bar grafik)
- Mazeretli/Mazeretsiz oranı (doughnut grafik)

Filtreler:
- Tarih aralığı
- Danışan/Terapist/Personel seçimi
- Devamsızlık türü

### 2.3 İzin Grafikleri

**Güncellenecek Dosya:** `Controllers/IzinController.cs`

Yeni action eklenecek:
- `Grafikler()` - Grafik sayfası
- `GetIzinGrafikData(string tip, DateTime? baslangic, DateTime? bitis)` - JSON API

**Yeni Dosya:** `Views/Izin/Grafikler.cshtml`

Grafikler:
- Aylık izin kullanımı trendi (çizgi grafik)
- İzin türlerine göre dağılım (pasta grafik)
- Kişi bazlı izin kullanımı (bar grafik)
- İzin durumları (Beklemede/Onaylandı/Reddedildi) (doughnut grafik)

## 3. Seans Katılım Takibi ve Grafikleri

### 3.1 Danışan Bazlı Seans Katılım Raporu

**Güncellenecek Dosya:** `Controllers/RaporlamaController.cs`

Yeni action:
- `DanisanSeansKatilim(int? danisanId, DateTime? baslangic, DateTime? bitis)`
- `GetDanisanSeansKatilimData(int danisanId, DateTime? baslangic, DateTime? bitis)` - JSON API

**Yeni Dosya:** `Views/Raporlama/DanisanSeansKatilim.cshtml`

İçerik:
- Toplam randevu sayısı
- Katıldığı seans sayısı
- Katılmadığı seans sayısı (Gelmedi)
- İptal edilen seanslar
- Katılım oranı (%)
- Aylık katılım trendi grafiği
- Durum bazlı dağılım (pasta grafik)

### 3.2 Terapist Bazlı Seans Katılım Raporu

**Güncellenecek Dosya:** `Controllers/RaporlamaController.cs`

Yeni action:
- `TerapistSeansKatilim(int? terapistId, DateTime? baslangic, DateTime? bitis)`
- `GetTerapistSeansKatilimData(int terapistId, DateTime? baslangic, DateTime? bitis)` - JSON API

**Yeni Dosya:** `Views/Raporlama/TerapistSeansKatilim.cshtml`

İçerik:
- Toplam seans sayısı
- Gerçekleşen seanslar
- İptal edilen seanslar
- Danışan gelmedi durumu
- Tamamlanma oranı
- Danışan bazlı katılım karşılaştırması (bar grafik)
- Aylık seans dağılımı (çizgi grafik)

## 4. Yazdırma Butonu - Tüm Raporlar

### 4.1 Print CSS Dosyası

**Yeni Dosya:** `wwwroot/css/print.css`

Yazdırma için özel stil kuralları:
- A4 sayfa boyutu
- Margin ayarları
- Renkli/siyah-beyaz seçenekleri
- Logo ve başlık yerleşimi
- Sayfa numaralandırma

### 4.2 Print Helper JavaScript

**Yeni Dosya:** `wwwroot/js/print-helper.js`

Fonksiyonlar:
- `printReport(elementId)` - Belirli bir elementi yazdır
- `printWithHeader(title, content)` - Başlık ile yazdır
- `exportToPDF(elementId, filename)` - PDF'e aktar (html2pdf.js kullanarak)

### 4.3 Raporlara Print Butonu Ekleme

Güncellenecek dosyalar:
- `Views/DoktorRaporu/Detay.cshtml` - Zaten var, iyileştir
- `Views/AileToplantisi/Detay.cshtml` - Zaten var, iyileştir
- `Views/DanisanGelisimRaporu/Detay.cshtml` - Print butonu ekle
- `Views/Raporlama/DanisanSeansKatilim.cshtml` - Print butonu ekle
- `Views/Raporlama/TerapistSeansKatilim.cshtml` - Print butonu ekle
- `Views/Devamsizlik/Grafikler.cshtml` - Print butonu ekle
- `Views/Izin/Grafikler.cshtml` - Print butonu ekle
- `Views/Raporlama/GelirGiderAnaliz.cshtml` - Print butonu ekle (yeni)

Her raporda:
```html
<button onclick="window.print()" class="btn btn-primary">
    <i class="fas fa-print"></i> Yazdır
</button>
<button onclick="exportToPDF('report-content', 'rapor.pdf')" class="btn btn-secondary">
    <i class="fas fa-file-pdf"></i> PDF İndir
</button>
```

## 5. Terapist İzin Aktarımı

### 5.1 Randevu Aktarım Modülü

**Güncellenecek Dosya:** `Controllers/IzinController.cs`

Yeni action:
- `RandevuAktar(int izinId)` - Aktarım sayfası
- `RandevuAktarKaydet(int izinId, Dictionary<int, int> aktarimlar)` - POST

**Yeni Dosya:** `Views/Izin/RandevuAktar.cshtml`

Özellikler:
- İzinli terapistin izin tarihleri arasındaki randevuları listele
- Her randevu için:
  - Danışan adı
  - Tarih-saat
  - Uzmanlık alanı
  - Aktarılacak terapist seçimi (dropdown)
  - Aynı uzmanlık alanındaki terapistleri öncelikli göster
  - Müsaitlik kontrolü (çakışma uyarısı)
- Toplu aktarım seçeneği (tüm randevuları aynı terapiste)
- Önizleme ve onay

### 5.2 Aktarım Service

**Yeni Dosya:** `Services/IRandevuAktarimService.cs` ve `Services/RandevuAktarimService.cs`

Metodlar:
- `GetAktarilabilirRandevular(int terapistId, DateTime baslangic, DateTime bitis)`
- `CheckTerapistMusaitlik(int terapistId, DateTime baslangic, DateTime bitis)`
- `AktarRandevu(int randevuId, int yeniTerapistId, int aktaranKullaniciId)`
- `TopluAktar(List<int> randevuIdler, int yeniTerapistId, int aktaranKullaniciId)`

Özellikler:
- Çakışma kontrolü
- Otomatik log kaydı
- Bildirim gönderme (opsiyonel)

## 6. Ücret Sistemi İyileştirmeleri

### 6.1 Mevcut Durum Analizi

Sistemde zaten var:
- Nakit ödeme desteği
- Randevu bazlı ücret
- Grup seanslarında danışan bazlı ücret
- Bakiye takibi (`BakiyeService.cs`)

### 6.2 İyileştirmeler

**Güncellenecek Dosya:** `Services/BakiyeService.cs`

Eklenecek metodlar:
- `GetOdemeGecmisi(int danisanId, DateTime? baslangic, DateTime? bitis)` - Detaylı ödeme geçmişi
- `GetBorcluDanisanlar(decimal minBorc)` - Borçlu danışanlar listesi

**Güncellenecek Dosya:** `Controllers/OdemeController.cs`

Yeni action'lar:
- `OdemeGecmisi(int danisanId)` - Detaylı ödeme geçmişi sayfası
- `BorcluDanisanlar()` - Borçlu danışanlar raporu

**Yeni Dosyalar:**
- `Views/Odeme/OdemeGecmisi.cshtml`
- `Views/Odeme/BorcluDanisanlar.cshtml`

### 6.3 Ödeme Hatırlatıcıları

**Güncellenecek Dosya:** `Views/Home/Index.cshtml` (Dashboard)

Dashboard'a widget ekle:
- Bugün ödemesi gereken danışanlar
- Bu hafta ödemesi gereken danışanlar
- Toplam borç tutarı
- En yüksek borçlu 5 danışan

## 7. Değerlendirme Süreci İyileştirmeleri

### 7.1 Değerlendirme Formu

**Yeni Dosya:** `Models/DegerlendirmeFormu.cs`

Alanlar:
- DanisanId
- TerapistId
- DegerlendirmeTarihi
- DegerlendirmeTuru (İlk Görüşme, Ara Değerlendirme, Final)
- GozlemNotlari
- GucluYonler
- GelismeAlanlari
- OnerilerVeHedefler
- AileBilgilendirme
- SonrakiAdimlar
- DevamliDanisanOlabilirMi (bool)
- DevamliDanisanYapilmaTarihi

### 7.2 Değerlendirme Süreci Workflow

**Güncellenecek Dosya:** `Controllers/DanisanController.cs`

Yeni action'lar:
- `DegerlendirmeFormu(int danisanId)` - Form görüntüleme/oluşturma
- `DegerlendirmeFormuKaydet(DegerlendirmeFormuViewModel model)` - Kaydetme
- `DegerlendirmeGecmisi(int danisanId)` - Tüm değerlendirmeleri listele

**Yeni Dosyalar:**
- `Views/Danisan/DegerlendirmeFormu.cshtml`
- `Views/Danisan/DegerlendirmeGecmisi.cshtml`

### 7.3 Otomatik Geçiş

Değerlendirme formunda "Devamlı Danışan Yapılabilir" işaretlendiğinde:
- Danışan tipi otomatik "Devamlı Danışan" olarak güncellenir
- DevamliDanisanOlmaTarihi set edilir
- Bildirim gönderilir

## 8. Gelir-Gider Pasta Grafik Raporu

### 8.1 Gelir-Gider Analiz Sayfası

**Güncellenecek Dosya:** `Controllers/RaporlamaController.cs`

Yeni action:
- `GelirGiderAnaliz(DateTime? baslangic, DateTime? bitis)`
- `GetGelirGiderData(DateTime? baslangic, DateTime? bitis)` - JSON API

**Yeni Dosya:** `Views/Raporlama/GelirGiderAnaliz.cshtml`

İçerik:
- Tarih aralığı seçimi
- Toplam gelir (ödemelerden)
- Toplam gider (gider tablosundan)
- Net kar/zarar
- Gelir-Gider pasta grafiği
- Kategori bazlı gelir dağılımı (eğer gelir kategorisi varsa)
- Kategori bazlı gider dağılımı (GiderKategorisi'nden)
- Aylık gelir-gider trendi (çizgi grafik)
- Yazdırma butonu

### 8.2 Dashboard Entegrasyonu

**Güncellenecek Dosya:** `Views/Home/Index.cshtml`

Dashboard'a widget ekle:
- Bu ay gelir
- Bu ay gider
- Bu ay kar/zarar
- Gelir-gider mini grafiği

## 9. Kurumdan Ayrılanlar İyileştirmesi

### 9.1 Ayrılma Nedeni Kategorileri

**Yeni Dosya:** `Models/Enums/AyrilmaNedeni.cs`

Enum değerleri:
- KendiIstegi
- IsverenKarari
- SaglikNedenleri
- TasinmaRelokasyon
- MemnuniyetsizlikSikayet
- MaliNedenler
- DigerKurumaTercih
- Diger

### 9.2 Model Güncellemeleri

`Models/Danisan.cs`, `Models/Terapist.cs`, `Models/Personel.cs`:
- `AyrilmaNedeniKategorisi` (enum) ekle
- `AyrilmaDetayi` (string) - Detaylı açıklama

### 9.3 Kurumdan Ayrılanlar Detaylı Rapor

**Güncellenecek Dosya:** `Controllers/KurumdanAyrilanlarController.cs`

Yeni özellikler:
- Ayrılma nedenine göre filtreleme
- Ayrılma tarihine göre filtreleme
- İstatistikler (nedenlere göre dağılım)
- Grafik (pasta grafik - ayrılma nedenleri)

## 10. Database Migration Planı

Sıralı migration'lar:

1. `AddDoktorTable` - Doktor tablosu
2. `AddDanisanDoktorRelation` - Danışan-Doktor ilişki tablosu
3. `AddDegerlendirmeFormuTable` - Değerlendirme formu tablosu
4. `UpdateAyrilmaNedeniFields` - Ayrılma nedeni kategorisi alanları
5. `AddRandevuAktarimLog` - Randevu aktarım log tablosu (opsiyonel)

## 11. Test Senaryoları

### Doktor Yönetimi
- Doktor ekleme/düzenleme/silme
- Danışana doktor atama (birden fazla)
- Doktor raporunda doktor seçimi

### Grafikler
- Devamsızlık grafiklerinin doğru veri göstermesi
- İzin grafiklerinin doğru veri göstermesi
- Seans katılım grafiklerinin doğru hesaplanması
- Gelir-gider grafiklerinin doğru hesaplanması

### Yazdırma
- Tüm raporların düzgün yazdırılması
- PDF export çalışması
- Sayfa düzeninin doğru olması

### Terapist İzin Aktarımı
- Randevuların doğru listelenmesi
- Çakışma kontrolünün çalışması
- Aktarımın başarılı olması
- Log kaydının tutulması

### Ücret Sistemi
- Ödeme geçmişinin doğru gösterilmesi
- Borçlu danışanlar raporunun doğru çalışması
- Taksit planı oluşturma

### Değerlendirme Süreci
- Form doldurma ve kaydetme
- Otomatik devamlı danışana geçiş
- Değerlendirme geçmişi görüntüleme

## 12. Performans ve Güvenlik

- Tüm grafik verilerinde cache kullanımı (5 dakika)
- Büyük raporlarda pagination
- SQL injection koruması (Entity Framework kullanıldığı için mevcut)
- XSS koruması (input validation)
- Yetkilendirme kontrolleri (Admin/Yetkili/Terapist)

## 13. Dokümantasyon

- Kullanıcı rehberi güncelleme
- Yeni özelliklerin ekran görüntüleri
- API dokümantasyonu (eğer gerekirse)
- CHANGELOG.md güncelleme
