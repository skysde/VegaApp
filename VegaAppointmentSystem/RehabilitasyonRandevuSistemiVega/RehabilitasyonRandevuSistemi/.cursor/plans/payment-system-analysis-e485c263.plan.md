<!-- e485c263-744b-4653-80fb-319b4b58bc00 94935ca0-5361-43fd-bc98-723987958e6e -->
# Değerlendirme Danışanları Özelliği - Tam Entegrasyon Planı

## 🎯 PROJE HEDEF

**Amaç**: Sadece değerlendirme için gelen danışanları devamlı danışanlardan ayırt etmek ve yönetimini kolaylaştırmak.

**Gereksinimler**:

1. ✅ Değerlendirme danışanları ayrı işaretlenecek
2. ✅ Randevu listesinde karışmayacak (filtreleme)
3. ✅ Takvimde görsel olarak ayırt edilecek
4. ✅ İsteğe bağlı olarak devamlı danışana dönüştürülebilecek
5. ✅ Raporlarda ayrı gösterilecek

---

## 📋 İMPLEMENTASYON ADIMLARI

### ADIM 1: Enum Oluşturma (5 dakika)

#### Dosya: `Models/Enums/DanisanTipi.cs` (YENİ)

```csharp
using System.ComponentModel.DataAnnotations;

namespace RehabilitasyonRandevuSistemi.Models.Enums;

/// <summary>
/// 👤 Danışan tipi enum'u - Değerlendirme vs Devamlı Danışan
/// </summary>
public enum DanisanTipi
{
    /// <summary>
    /// Sadece değerlendirme için gelen danışan
    /// </summary>
    [Display(Name = "Değerlendirme")]
    Degerlendirme = 0,
    
    /// <summary>
    /// Devamlı takip edilen danışan
    /// </summary>
    [Display(Name = "Devamlı Danışan")]
    DevamliDanisan = 1
}

/// <summary>
/// 🎯 Danışan tipi extension methods
/// </summary>
public static class DanisanTipiExtensions
{
    /// <summary>
    /// Danışan tipi enum'unu string'e çevir
    /// </summary>
    public static string ToDisplayString(this DanisanTipi tip)
    {
        return tip switch
        {
            DanisanTipi.Degerlendirme => "Değerlendirme",
            DanisanTipi.DevamliDanisan => "Devamlı Danışan",
            _ => "Bilinmiyor"
        };
    }

    /// <summary>
    /// Danışan tipi için Bootstrap badge class
    /// </summary>
    public static string GetBadgeClass(this DanisanTipi tip)
    {
        return tip switch
        {
            DanisanTipi.Degerlendirme => "badge bg-warning text-dark",
            DanisanTipi.DevamliDanisan => "badge bg-success",
            _ => "badge bg-secondary"
        };
    }

    /// <summary>
    /// Danışan tipi için FontAwesome icon
    /// </summary>
    public static string GetIcon(this DanisanTipi tip)
    {
        return tip switch
        {
            DanisanTipi.Degerlendirme => "fas fa-clipboard-check",
            DanisanTipi.DevamliDanisan => "fas fa-user-check",
            _ => "fas fa-user"
        };
    }

    /// <summary>
    /// Danışan tipi için renk kodu (takvim için)
    /// </summary>
    public static string GetColorCode(this DanisanTipi tip)
    {
        return tip switch
        {
            DanisanTipi.Degerlendirme => "#FFA726", // Turuncu
            DanisanTipi.DevamliDanisan => "#66BB6A", // Yeşil
            _ => "#9E9E9E" // Gri
        };
    }
}
```

---

### ADIM 2: Model Güncellemeleri (15 dakika)

#### A. `Models/Danisan.cs` Güncelleme

**Eklenecek alanlar** (Line ~164 sonrasına):

```csharp
// 🏷️ Danışan Tipi
[Display(Name = "Danışan Tipi")]
public DanisanTipi DanisanTipi { get; set; } = DanisanTipi.Degerlendirme;

// 📅 Devamlı Danışan Olma Tarihi
[Display(Name = "Devamlı Danışan Olma Tarihi")]
[DataType(DataType.DateTime)]
public DateTime? DevamliDanisanOlmaTarihi { get; set; }

// 📝 Değerlendirme Notları
[MaxLength(1000)]
[Display(Name = "Değerlendirme Notları")]
public string? DegerlendirmeNotlari { get; set; }
```

**NotMapped Property Ekle** (sonunda):

```csharp
// 🎯 Computed Properties
[NotMapped]
public string DanisanTipiText => DanisanTipi.ToDisplayString();

[NotMapped]
public string DanisanTipiBadge => DanisanTipi.GetBadgeClass();

[NotMapped]
public string DanisanTipiIcon => DanisanTipi.GetIcon();

[NotMapped]
public bool DegerlendirmeDanisaniMi => DanisanTipi == DanisanTipi.Degerlendirme;
```

#### B. `Models/ViewModels/DanisanViewModel.cs` Güncelleme

```csharp
// 🏷️ Danışan Tipi
[Display(Name = "Danışan Tipi")]
public DanisanTipi DanisanTipi { get; set; } = DanisanTipi.Degerlendirme;

[Display(Name = "Devamlı Danışan Olma Tarihi")]
public DateTime? DevamliDanisanOlmaTarihi { get; set; }

[MaxLength(1000, ErrorMessage = "Değerlendirme notları en fazla 1000 karakter olabilir")]
[Display(Name = "Değerlendirme Notları")]
public string? DegerlendirmeNotlari { get; set; }
```

---

### ADIM 3: Database Migration (10 dakika)

#### Migration Oluşturma

```bash
dotnet ef migrations add AddDanisanTipi
```

#### Migration İçeriği

```csharp
public partial class AddDanisanTipi : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // Danışan tipi kolonu ekle
        migrationBuilder.AddColumn<int>(
            name: "DanisanTipi",
            table: "Danisanlar",
            type: "int",
            nullable: false,
            defaultValue: 1); // Mevcut danışanlar devamlı olarak işaretlensin
        
        // Devamlı danışan olma tarihi ekle
        migrationBuilder.AddColumn<DateTime>(
            name: "DevamliDanisanOlmaTarihi",
            table: "Danisanlar",
            type: "datetime2",
            nullable: true);
        
        // Değerlendirme notları ekle
        migrationBuilder.AddColumn<string>(
            name: "DegerlendirmeNotlari",
            table: "Danisanlar",
            type: "nvarchar(1000)",
            maxLength: 1000,
            nullable: true);
    }
    
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "DanisanTipi",
            table: "Danisanlar");
        
        migrationBuilder.DropColumn(
            name: "DevamliDanisanOlmaTarihi",
            table: "Danisanlar");
        
        migrationBuilder.DropColumn(
            name: "DegerlendirmeNotlari",
            table: "Danisanlar");
    }
}
```

#### Migration Uygula

```bash
dotnet ef database update
```

---

### ADIM 4: Controller Güncellemeleri (45 dakika)

#### A. `Controllers/DanisanController.cs` - Index Metoduna Filtre Ekle

**Mevcut metod** (Line 34-107) **güncelleme**:

```csharp
public async Task<IActionResult> Index(
    int page = 1, 
    int pageSize = 20, 
    string? searchTerm = null,
    int? danisanTipi = null)  // 🆕 Yeni parametre
{
    return await MeasurePerformanceAsync("DanisanIndex", async () =>
    {
        try
        {
            page = Math.Max(1, page);
            pageSize = Math.Min(Math.Max(1, pageSize), 100);
            
            if (!IsValidSearchTerm(searchTerm))
            {
                searchTerm = null;
            }

            var cacheKey = $"danisanlar_page_{page}_size_{pageSize}_search_{searchTerm ?? "null"}_tip_{danisanTipi?.ToString() ?? "null"}_user_{GetCurrentUserId()}";
            
            var result = await _cacheService.GetOrSetAsync(cacheKey, async () =>
            {
                var query = _context.Danisanlar
                    .Include(d => d.Terapist)
                    .Where(d => d.AktifMi && !d.KurumdanAyrildiMi);

                // User-based filtering
                query = ApplyUserFilter(query);

                // 🆕 Danışan tipi filtresi
                if (danisanTipi.HasValue)
                {
                    query = query.Where(d => (int)d.DanisanTipi == danisanTipi.Value);
                }

                // Search filter
                if (!string.IsNullOrWhiteSpace(searchTerm))
                {
                    query = query.Where(d => 
                        d.AdSoyad.Contains(searchTerm) ||
                        (d.Telefon != null && d.Telefon.Contains(searchTerm)) ||
                        (d.Email != null && d.Email.Contains(searchTerm)));
                }

                var totalCount = await query.CountAsync();
                var danisanlar = await query
                    .OrderBy(d => d.DanisanTipi)  // 🆕 Önce değerlendirme
                    .ThenBy(d => d.AdSoyad)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                return new
                {
                    Danisanlar = danisanlar,
                    TotalCount = totalCount,
                    CurrentPage = page,
                    PageSize = pageSize,
                    TotalPages = (int)Math.Ceiling((double)totalCount / pageSize)
                };
            }, TimeSpan.FromMinutes(5));

            // Log action
            LogAction("Index", "Danisan", null, new { page, pageSize, searchTerm, danisanTipi });

            // Set view data
            ViewData["CurrentPage"] = result.CurrentPage;
            ViewData["TotalPages"] = result.TotalPages;
            ViewData["TotalCount"] = result.TotalCount;
            ViewData["PageSize"] = result.PageSize;
            ViewData["HasPreviousPage"] = result.CurrentPage > 1;
            ViewData["HasNextPage"] = result.CurrentPage < result.TotalPages;
            ViewData["SearchTerm"] = searchTerm;
            ViewData["DanisanTipi"] = danisanTipi;  // 🆕

            return View(result.Danisanlar);
        }
        catch (Exception ex)
        {
            LogError("Index", "Danisan", ex);
            SetErrorMessage("Danışan listesi yüklenirken bir hata oluştu.");
            return View(new List<Danisan>());
        }
    });
}
```

#### B. Yeni Action: Devamlı Danışana Dönüştürme

```csharp
/// <summary>
/// 🔄 Değerlendirme danışanını devamlı danışana dönüştürür
/// </summary>
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> DevamliDanisanYap(int id)
{
    try
    {
        var danisan = await _context.Danisanlar.FindAsync(id);
        
        if (danisan == null)
        {
            return Json(new { success = false, message = "Danışan bulunamadı." });
        }
        
        if (danisan.DanisanTipi == DanisanTipi.DevamliDanisan)
        {
            return Json(new { success = false, message = "Danışan zaten devamlı danışan." });
        }
        
        // Dönüştür
        danisan.DanisanTipi = DanisanTipi.DevamliDanisan;
        danisan.DevamliDanisanOlmaTarihi = DateTime.Now;
        danisan.GuncellenmeTarihi = DateTime.Now;
        danisan.GuncelleyenKullaniciId = GetCurrentUserId();
        
        await _context.SaveChangesAsync();
        
        // Cache temizle
        await _cacheService.RemoveByPatternAsync("danisanlar_");
        
        Logger.LogInformation(
            "Danışan devamlı danışana dönüştürüldü: {DanisanId} - {AdSoyad} - Kullanıcı: {UserId}", 
            id, 
            danisan.AdSoyad, 
            GetCurrentUserId()
        );
        
        return Json(new { 
            success = true, 
            message = $"{danisan.AdSoyad} başarıyla devamlı danışana dönüştürüldü.",
            danizan = new
            {
                id = danisan.Id,
                adSoyad = danisan.AdSoyad,
                danisanTipi = danisan.DanisanTipi,
                danisanTipiText = danisan.DanisanTipiText,
                devamliDanisanOlmaTarihi = danisan.DevamliDanisanOlmaTarihi
            }
        });
    }
    catch (Exception ex)
    {
        Logger.LogError(ex, "Danışan devamlı danışana dönüştürülürken hata: {DanisanId}", id);
        return Json(new { success = false, message = "Bir hata oluştu: " + ex.Message });
    }
}
```

#### C. GetAllActive Metodunu Güncelle (Line 122-143)

```csharp
[HttpGet]
public async Task<IActionResult> GetAllActive(int? danisanTipi = null)  // 🆕 Parametre ekle
{
    try
    {
        var query = _context.Danisanlar
            .Where(d => d.AktifMi && !d.KurumdanAyrildiMi);
        
        // 🆕 Danışan tipi filtresi
        if (danisanTipi.HasValue)
        {
            query = query.Where(d => (int)d.DanisanTipi == danisanTipi.Value);
        }
        
        var danisanlar = await query
            .OrderBy(d => d.DanisanTipi)
            .ThenBy(d => d.AdSoyad)
            .Select(d => new
            {
                id = d.Id,
                adSoyad = d.AdSoyad,
                danisanTipi = d.DanisanTipi,
                danisanTipiText = d.DanisanTipiText
            })
            .ToListAsync();

        return Json(danisanlar);
    }
    catch (Exception ex)
    {
        Logger.LogError(ex, "Aktif danışanlar alınırken hata oluştu");
        return Json(new List<object>());
    }
}
```

#### D. `Controllers/RandevuController.cs` - Index Filtreleme

```csharp
public async Task<IActionResult> Index(
    DateTime? baslangic,
    DateTime? bitis,
    int? terapistId,
    int? danisanTipi)  // 🆕 Yeni parametre
{
    try
    {
        var query = _context.Randevular
            .Include(r => r.Danisan)
            .Include(r => r.Terapist)
            .Where(r => r.AktifMi);
        
        // Tarih filtresi
        if (baslangic.HasValue)
            query = query.Where(r => r.Baslangic >= baslangic.Value);
        
        if (bitis.HasValue)
            query = query.Where(r => r.Baslangic <= bitis.Value);
        
        // Terapist filtresi
        if (terapistId.HasValue)
            query = query.Where(r => r.TerapistId == terapistId.Value);
        
        // 🆕 Danışan tipi filtresi
        if (danisanTipi.HasValue)
            query = query.Where(r => r.Danisan != null && (int)r.Danisan.DanisanTipi == danisanTipi.Value);
        
        var randevular = await query
            .OrderByDescending(r => r.Baslangic)
            .ToListAsync();
        
        // ViewBag'e filtre değerlerini ekle
        ViewBag.Baslangic = baslangic;
        ViewBag.Bitis = bitis;
        ViewBag.TerapistId = terapistId;
        ViewBag.DanisanTipi = danisanTipi;  // 🆕
        ViewBag.Terapistler = await GetTerapistSelectListAsync();
        
        return View(randevular);
    }
    catch (Exception ex)
    {
        Logger.LogError(ex, "Randevu listesi alınırken hata");
        return View(new List<Randevu>());
    }
}
```

---

### ADIM 5: View Güncellemeleri (2 saat)

#### A. `Views/Danisan/Index.cshtml`

**Filtre Bölümü Ekle** (arama kutusunun yanına):

```html
<div class="row mb-3">
    <div class="col-md-8">
        <form method="get" class="input-group">
            <input type="text" name="searchTerm" class="form-control" 
                   placeholder="Danışan adı, telefon veya e-posta ara..." 
                   value="@ViewData["SearchTerm"]">
            <button type="submit" class="btn btn-primary">
                <i class="fas fa-search"></i> Ara
            </button>
        </form>
    </div>
    <div class="col-md-4">
        <!-- 🆕 Danışan Tipi Filtresi -->
        <select id="danisanTipiFilter" class="form-select" onchange="filterByDanisanTipi(this.value)">
            <option value="">Tüm Danışanlar</option>
            <option value="0" @(ViewData["DanisanTipi"]?.ToString() == "0" ? "selected" : "")>
                Sadece Değerlendirme
            </option>
            <option value="1" @(ViewData["DanisanTipi"]?.ToString() == "1" ? "selected" : "")>
                Sadece Devamlı Danışan
            </option>
        </select>
    </div>
</div>
```

**Tablo Satırlarını Güncelle**:

```html
<tbody>
    @foreach (var danisan in Model)
    {
        <tr class="@(danisan.DegerlendirmeDanisaniMi ? "evaluation-client-row" : "")">
            <td>
                <div class="d-flex align-items-center">
                    <div>
                        <strong>@danisan.AdSoyad</strong>
                        <!-- 🆕 Danışan Tipi Badge -->
                        <span class="@danisan.DanisanTipiBadge ms-2">
                            <i class="@danisan.DanisanTipiIcon me-1"></i>
                            @danisan.DanisanTipiText
                        </span>
                    </div>
                </div>
            </td>
            <td>@danisan.DogumTarihi.ToString("dd.MM.yyyy")</td>
            <td>@danisan.Telefon</td>
            <td>@(danisan.Terapist?.AdSoyad ?? "-")</td>
            <td>
                <div class="btn-group" role="group">
                    <a href="@Url.Action("Detay", new { id = danisan.Id })" 
                       class="btn btn-sm btn-info" title="Detay">
                        <i class="fas fa-eye"></i>
                    </a>
                    <a href="@Url.Action("Duzenle", new { id = danisan.Id })" 
                       class="btn btn-sm btn-warning" title="Düzenle">
                        <i class="fas fa-edit"></i>
                    </a>
                    
                    <!-- 🆕 Devamlı Danışan Yap Butonu -->
                    @if (danisan.DegerlendirmeDanisaniMi)
                    {
                        <button type="button" 
                                class="btn btn-sm btn-success" 
                                onclick="devamliDanisanYap(@danisan.Id, '@danisan.AdSoyad')"
                                title="Devamlı Danışan Yap">
                            <i class="fas fa-check"></i>
                        </button>
                    }
                </div>
            </td>
        </tr>
    }
</tbody>
```

**JavaScript Ekle** (sayfa sonuna):

```html
@section Scripts {
<script>
    // Danışan tipi filtreleme
    function filterByDanisanTipi(tip) {
        const url = new URL(window.location);
        
        if (tip) {
            url.searchParams.set('danisanTipi', tip);
        } else {
            url.searchParams.delete('danisanTipi');
        }
        
        url.searchParams.set('page', '1'); // İlk sayfaya dön
        window.location = url;
    }
    
    // Devamlı danışana dönüştürme
    function devamliDanisanYap(id, adSoyad) {
        if (!confirm(`"${adSoyad}" adlı danışanı devamlı danışana dönüştürmek istediğinizden emin misiniz?`)) {
            return;
        }
        
        const formData = new FormData();
        formData.append('__RequestVerificationToken', 
            document.querySelector('[name="__RequestVerificationToken"]').value);
        
        fetch(`/Danisan/DevamliDanisanYap/${id}`, {
            method: 'POST',
            body: formData
        })
        .then(response => response.json())
        .then(data => {
            if (data.success) {
                toastr.success(data.message);
                setTimeout(() => location.reload(), 1500);
            } else {
                toastr.error(data.message);
            }
        })
        .catch(error => {
            console.error('Hata:', error);
            toastr.error('Bir hata oluştu.');
        });
    }
</script>
}
```

#### B. `Views/Danisan/Ekle.cshtml` ve `Duzenle.cshtml`

**Danışan Tipi Seçimi Ekle** (terapist seçiminden sonra):

```html
<!-- Danışan Tipi -->
<div class="mb-3">
    <label asp-for="DanisanTipi" class="form-label">
        <i class="fas fa-user-tag"></i> Danışan Tipi
    </label>
    <select asp-for="DanisanTipi" class="form-select" required>
        <option value="0">Değerlendirme (İlk Görüşme)</option>
        <option value="1">Devamlı Danışan</option>
    </select>
    <span asp-validation-for="DanisanTipi" class="text-danger"></span>
    <small class="form-text text-muted">
        <i class="fas fa-info-circle"></i>
        Değerlendirme danışanları daha sonra devamlı danışana dönüştürülebilir.
    </small>
</div>

<!-- Değerlendirme Notları (sadece değerlendirme ise göster) -->
<div class="mb-3" id="degerlendirmeNotlariDiv" style="display: none;">
    <label asp-for="DegerlendirmeNotlari" class="form-label">
        <i class="fas fa-clipboard-list"></i> Değerlendirme Notları
    </label>
    <textarea asp-for="DegerlendirmeNotlari" 
              class="form-control" 
              rows="4" 
              placeholder="İlk görüşme notları, değerlendirme sonuçları..."></textarea>
    <span asp-validation-for="DegerlendirmeNotlari" class="text-danger"></span>
</div>

<script>
    // Danışan tipi değiştiğinde değerlendirme notlarını göster/gizle
    document.querySelector('[name="DanisanTipi"]')?.addEventListener('change', function() {
        const degerlendirmeDiv = document.getElementById('degerlendirmeNotlariDiv');
        if (this.value === '0') {
            degerlendirmeDiv.style.display = 'block';
        } else {
            degerlendirmeDiv.style.display = 'none';
        }
    });
    
    // Sayfa yüklendiğinde kontrol et
    document.addEventListener('DOMContentLoaded', function() {
        const danisanTipi = document.querySelector('[name="DanisanTipi"]')?.value;
        if (danisanTipi === '0') {
            document.getElementById('degerlendirmeNotlariDiv').style.display = 'block';
        }
    });
</script>
```

#### C. `Views/Randevu/Index.cshtml`

**Filtre Bölümüne Ekle**:

```html
<div class="col-md-3">
    <label for="danisanTipiFilter" class="form-label">Danışan Tipi</label>
    <select id="danisanTipiFilter" name="danisanTipi" class="form-select">
        <option value="">Tümü</option>
        <option value="0" @(ViewBag.DanisanTipi == 0 ? "selected" : "")>Sadece Değerlendirme</option>
        <option value="1" @(ViewBag.DanisanTipi == 1 ? "selected" : "")>Sadece Devamlı Danışan</option>
    </select>
</div>
```

**Tablo Satırlarını Güncelle**:

```html
<tr class="@(randevu.GrupSeansiMi ? "group-session-row" : "") @(randevu.Danisan?.DegerlendirmeDanisaniMi == true ? "evaluation-appointment-row" : "")">
    <td>
        <!-- Mevcut kod -->
    </td>
    <td>
        @if (randevu.GrupSeansiMi)
        {
            <!-- Grup seansı kodu -->
        }
        else
        {
            <strong>@randevu.DanisanAdi</strong>
            <!-- 🆕 Danışan tipi göstergesi -->
            @if (randevu.Danisan?.DegerlendirmeDanisaniMi == true)
            {
                <br>
                <span class="badge bg-warning text-dark">
                    <i class="fas fa-clipboard-check"></i> Değerlendirme
                </span>
            }
        }
    </td>
    <!-- Diğer kolonlar -->
</tr>
```

#### D. `Views/Home/Index.cshtml` - Takvim Görünümü

**Randevu Kartı Oluşturma Güncellemesi** (Line 419-444):

```html
@foreach (var randevu in slottakiRandevular.Take(3))
{
    var isEvaluation = randevu.Danisan?.DegerlendirmeDanisaniMi == true;
    var cardClass = randevu.GrupSeansiMi ? "group-session" : (isEvaluation ? "evaluation-appointment" : "");
    
    <div class="appointment-card @cardClass"
         style="background-color: var(--light-bg); 
                border: 2px solid @randevu.DurumRengi; 
                @(isEvaluation ? "border-left: 4px solid #FFA726;" : "")
                min-height: @(Math.Max(randevu.SureDakika * 1.2, 30))px;"
         data-randevu-id="@randevu.Id"
         onclick="randevuDetay(@randevu.Id)"
         title="@randevu.DanisanAdi - @randevu.UzmanlikAlani (@randevu.SaatAraligi)">
        
        <div class="appointment-content">
            <div class="appointment-title">
                @randevu.DanisanAdi
                @if (isEvaluation)
                {
                    <i class="fas fa-clipboard-check text-warning ms-1" title="Değerlendirme"></i>
                }
            </div>
            <div class="appointment-subtitle">@randevu.UzmanlikAlani</div>
            <div class="appointment-time">@randevu.SaatAraligi</div>
        </div>
    </div>
}
```

---

### ADIM 6: CSS Güncellemeleri (20 dakika)

#### `wwwroot/css/calendar-views.css` - Sonuna Ekle

```css
/* 📋 Değerlendirme Danışanları Stilleri */

/* Liste görünümü - Değerlendirme satırı */
.evaluation-client-row {
    background: linear-gradient(90deg, rgba(255, 167, 38, 0.03) 0%, transparent 100%) !important;
}

.evaluation-client-row:hover {
    background: linear-gradient(90deg, rgba(255, 167, 38, 0.08) 0%, transparent 100%) !important;
}

/* Randevu listesi - Değerlendirme randevusu satırı */
.evaluation-appointment-row {
    border-left: 3px solid #FFA726 !important;
}

.evaluation-appointment-row:hover {
    background: rgba(255, 167, 38, 0.05) !important;
}

/* Takvim - Değerlendirme randevu kartı */
.appointment-card.evaluation-appointment {
    border-left: 4px solid #FFA726 !important;
    background: linear-gradient(135deg, 
                rgba(255, 167, 38, 0.08) 0%, 
                rgba(255, 167, 38, 0.02) 100%) !important;
    position: relative;
}

.appointment-card.evaluation-appointment::before {
    content: '';
    position: absolute;
    top: 0;
    left: 0;
    width: 4px;
    height: 100%;
    background: #FFA726;
    border-radius: 4px 0 0 4px;
}

.appointment-card.evaluation-appointment:hover {
    background: linear-gradient(135deg, 
                rgba(255, 167, 38, 0.12) 0%, 
                rgba(255, 167, 38, 0.04) 100%) !important;
    transform: translateY(-2px);
    box-shadow: 0 4px 12px rgba(255, 167, 38, 0.2);
}

/* Değerlendirme göstergesi */
.evaluation-indicator {
    display: inline-block;
    background: rgba(255, 167, 38, 0.2);
    color: #F57C00;
    border-radius: 4px;
    padding: 2px 6px;
    font-size: 0.7rem;
    font-weight: 600;
    margin-left: 6px;
    animation: subtle-pulse 3s infinite;
}

@keyframes subtle-pulse {
    0%, 100% { opacity: 1; transform: scale(1); }
    50% { opacity: 0.85; transform: scale(0.98); }
}

/* Badge stilleri */
.badge.bg-warning.text-dark {
    background-color: #FFA726 !important;
    color: #fff !important;
    font-weight: 600;
}

/* Filtre dropdown */
#danisanTipiFilter {
    transition: all 0.3s ease;
}

#danisanTipiFilter:focus {
    border-color: #FFA726;
    box-shadow: 0 0 0 0.2rem rgba(255, 167, 38, 0.25);
}

/* Dönüştür butonu */
.btn-success[onclick*="devamliDanisanYap"] {
    position: relative;
    overflow: hidden;
}

.btn-success[onclick*="devamliDanisanYap"]::after {
    content: '';
    position: absolute;
    top: 50%;
    left: 50%;
    width: 0;
    height: 0;
    border-radius: 50%;
    background: rgba(255, 255, 255, 0.5);
    transform: translate(-50%, -50%);
    transition: width 0.6s, height 0.6s;
}

.btn-success[onclick*="devamliDanisanYap"]:hover::after {
    width: 300px;
    height: 300px;
}
```

---

### ADIM 7: Dashboard ve Raporlama (45 dakika)

#### A. `Controllers/HomeController.cs` - Dashboard İstatistikleri

```csharp
public async Task<IActionResult> Index()
{
    var model = new DashboardViewModel
    {
        // Danışan istatistikleri
        ToplamDanisan = await _context.Danisanlar.CountAsync(d => d.AktifMi),
        
        // 🆕 Tiplerine göre danışan sayıları
        DegerlendirmeDanisanSayisi = await _context.Danisanlar
            .CountAsync(d => d.AktifMi && d.DanisanTipi == DanisanTipi.Degerlendirme),
        
        DevamliDanisanSayisi = await _context.Danisanlar
            .CountAsync(d => d.AktifMi && d.DanisanTipi == DanisanTipi.DevamliDanisan),
        
        // 🆕 Bu ay değerlendirme randevuları
        BuAyDegerlendirmeRandevuSayisi = await _context.Randevular
            .CountAsync(r => r.AktifMi && 
                            r.Baslangic >= buAyBaslangici && 
                            r.Danisan != null && 
                            r.Danisan.DanisanTipi == DanisanTipi.Degerlendirme),
        
        // Diğer istatistikler...
    };
    
    return View(model);
}
```

#### B. `Views/Home/Index.cshtml` - Dashboard Kartları Ekle

```html
<div class="row mb-4">
    <!-- Değerlendirme Danışanları Kartı -->
    <div class="col-md-3">
        <div class="dashboard-card card-warning">
            <div class="card-body">
                <div class="card-icon">
                    <i class="fas fa-clipboard-check"></i>
                </div>
                <h3>@Model.DegerlendirmeDanisanSayisi</h3>
                <p class="card-label">Değerlendirme Danışanları</p>
                <small class="text-muted">
                    Bu ay @Model.BuAyDegerlendirmeRandevuSayisi randevu
                </small>
            </div>
            <a href="@Url.Action("Index", "Danisan", new { danisanTipi = 0 })" class="card-link">
                Tümünü Gör <i class="fas fa-arrow-right ms-1"></i>
            </a>
        </div>
    </div>
    
    <!-- Devamlı Danışanlar Kartı -->
    <div class="col-md-3">
        <div class="dashboard-card card-success">
            <div class="card-body">
                <div class="card-icon">
                    <i class="fas fa-user-check"></i>
                </div>
                <h3>@Model.DevamliDanisanSayisi</h3>
                <p class="card-label">Devamlı Danışanlar</p>
                <small class="text-muted">
                    Aktif takip edilen danışanlar
                </small>
            </div>
            <a href="@Url.Action("Index", "Danisan", new { danisanTipi = 1 })" class="card-link">
                Tümünü Gör <i class="fas fa-arrow-right ms-1"></i>
            </a>
        </div>
    </div>
    
    <!-- Diğer kartlar... -->
</div>
```

---

### ADIM 8: Service Güncellemeleri (30 dakika)

#### `Services/DanisanService.cs`

```csharp
// Model'den entity'e mapping - Ekle metodu
var entity = new Danisan
{
    // ... mevcut alanlar ...
    
    // 🆕 Yeni alanlar
    DanisanTipi = model.DanisanTipi,
    DegerlendirmeNotlari = model.DegerlendirmeNotlari,
    
    // Eğer baştan devamlı danışan olarak ekleniyorsa
    DevamliDanisanOlmaTarihi = model.DanisanTipi == DanisanTipi.DevamliDanisan 
        ? DateTime.Now 
        : null,
    
    // ... diğer alanlar ...
};
```

---

### ADIM 9: Test Senaryoları (1 saat)

#### Test 1: Değerlendirme Danışanı Ekleme

1. ✅ Danışan Ekle formuna git
2. ✅ "Değerlendirme" tipi seç
3. ✅ Bilgileri doldur ve kaydet
4. ✅ Listede turuncu badge ile göründüğünü kontrol et

#### Test 2: Filtreleme

1. ✅ Danışan listesinde filtre dropdown'ını kullan
2. ✅ "Sadece Değerlendirme" seç
3. ✅ Sadece değerlendirme danışanlarının göründüğünü kontrol et
4. ✅ "Sadece Devamlı Danışan" seç
5. ✅ Sadece devamlı danışanların göründüğünü kontrol et

#### Test 3: Devamlı Danışana Dönüştürme

1. ✅ Değerlendirme danışanının yanındaki ✓ butonuna tıkla
2. ✅ Onay penceresi çıktığını kontrol et
3. ✅ Onayla
4. ✅ Başarı mesajı göründüğünü kontrol et
5. ✅ Sayfa yenilendi ve badge'in değiştiğini kontrol et

#### Test 4: Takvimde Görünüm

1. ✅ Değerlendirme danışanı için randevu oluştur
2. ✅ Takvimde turuncu vurgu ile göründüğünü kontrol et
3. ✅ İkon göründüğünü kontrol et

#### Test 5: Randevu Listesi Filtreleme

1. ✅ Randevu listesine git
2. ✅ "Danışan Tipi" filtresini kullan
3. ✅ Filtrelemenin çalıştığını kontrol et

#### Test 6: Raporlar

1. ✅ Dashboard'da istatistikleri kontrol et
2. ✅ Sayıların doğru olduğunu kontrol et
3. ✅ Kartlara tıklayınca filtrelenmiş listeye gittiğini kontrol et

---

## 📋 YAPILACAKLAR LİSTESİ

### ✅ Faz 1: Altyapı (30 dakika)

- [ ] `Models/Enums/DanisanTipi.cs` oluştur
- [ ] `Models/Danisan.cs` güncelle
- [ ] `Models/ViewModels/DanisanViewModel.cs` güncelle
- [ ] Migration oluştur ve uygula
- [ ] Build kontrolü

### ✅ Faz 2: Backend (1 saat)

- [ ] `Controllers/DanisanController.cs` - Index filtre ekle
- [ ] `Controllers/DanisanController.cs` - DevamliDanisanYap action ekle
- [ ] `Controllers/DanisanController.cs` - GetAllActive güncelle
- [ ] `Controllers/RandevuController.cs` - Index filtre ekle
- [ ] `Services/DanisanService.cs` güncelle
- [ ] Build ve test

### ✅ Faz 3: UI - Danışan Views (1 saat)

- [ ] `Views/Danisan/Index.cshtml` - filtre ve buton ekle
- [ ] `Views/Danisan/Index.cshtml` - JavaScript ekle
- [ ] `Views/Danisan/Ekle.cshtml` - danışan tipi seçimi ekle
- [ ] `Views/Danisan/Duzenle.cshtml` - danışan tipi seçimi ekle
- [ ] Test

### ✅ Faz 4: UI - Randevu Views (45 dakika)

- [ ] `Views/Randevu/Index.cshtml` - filtre ekle
- [ ] `Views/Randevu/Index.cshtml` - badge gösterimi ekle
- [ ] `Views/Home/Index.cshtml` - takvim kartlarını güncelle
- [ ] Test

### ✅ Faz 5: CSS ve Tasarım (30 dakika)

- [ ] `wwwroot/css/calendar-views.css` güncelle
- [ ] Renk ve stil testleri
- [ ] Responsive kontrol

### ✅ Faz 6: Dashboard ve Raporlama (45 dakika)

- [ ] `Controllers/HomeController.cs` istatistikler ekle
- [ ] `Views/Home/Index.cshtml` dashboard kartları ekle
- [ ] `Models/ViewModels/DashboardViewModel.cs` güncelle (eğer varsa)
- [ ] Test

### ✅ Faz 7: Test (1 saat)

- [ ] Tüm test senaryolarını çalıştır
- [ ] Bug'ları düzelt
- [ ] Edge case'leri test et

### ✅ Faz 8: Dokümantasyon (15 dakika)

- [ ] CHANGELOG.md güncelle
- [ ] Kullanıcı rehberi (eğer varsa)
- [ ] Commit mesajları

---

## 🎯 TOPLAM TAHMİNİ SÜRE

**~5-6 saat** (tek seferde, test dahil)

---

## 🎨 GÖRSEL TASARIM ÖZETİ

### Renk Paleti:

- **Değerlendirme**: `#FFA726` (Turuncu)
- **Devamlı Danışan**: `#66BB6A` (Yeşil)
- **Grup Seansı**: `#64B5F6` (Mavi)

### İkonlar:

- **Değerlendirme**: `fa-clipboard-check`
- **Devamlı Danışan**: `fa-user-check`
- **Dönüştür**: `fa-exchange-alt` veya `fa-check`

---

Bu plan, sisteme değerlendirme danışanları özelliğini tam ve profesyonel bir şekilde entegre edecektir. Tüm bileşenler uyumlu çalışacak ve kullanıcı deneyimi mükemmel olacaktır.

### To-dos

- [ ] 