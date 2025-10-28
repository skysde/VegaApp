using Microsoft.EntityFrameworkCore;
using RehabilitasyonRandevuSistemi.Data;
using RehabilitasyonRandevuSistemi.Models;
using RehabilitasyonRandevuSistemi.Models.ViewModels;
using RehabilitasyonRandevuSistemi.Models.Enums;
using RehabilitasyonRandevuSistemi.Constants;

namespace RehabilitasyonRandevuSistemi.Services;

/// <summary>
/// 📚 Ev ödevleri için service implementation
/// </summary>
public class EvOdeviService : IEvOdeviService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<EvOdeviService> _logger;
    private readonly IWebHostEnvironment _environment;

    public EvOdeviService(ApplicationDbContext context, ILogger<EvOdeviService> logger, IWebHostEnvironment environment)
    {
        _context = context;
        _logger = logger;
        _environment = environment;
    }

    public async Task<IEnumerable<EvOdevi>> TumOdevleriGetirAsync()
    {
        try
        {
            return await _context.EvOdevleri
                .Include(eo => eo.Terapist)
                .Include(eo => eo.Danisan)
                .Include(eo => eo.SeansNotu)
                .Include(eo => eo.OlusturanKullanici)
                .Include(eo => eo.GuncelleyenKullanici)
                .OrderByDescending(eo => eo.VerilisTarihi)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Tüm ev ödevleri getirilirken hata oluştu");
            return new List<EvOdevi>();
        }
    }

    public async Task<IEnumerable<EvOdevi>> AktifOdevleriGetirAsync()
    {
        try
        {
            return await _context.EvOdevleri
                .Include(eo => eo.Terapist)
                .Include(eo => eo.Danisan)
                .Include(eo => eo.SeansNotu)
                .Include(eo => eo.OlusturanKullanici)
                .Include(eo => eo.GuncelleyenKullanici)
                .Where(eo => eo.AktifMi)
                .OrderByDescending(eo => eo.VerilisTarihi)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Aktif ev ödevleri getirilirken hata oluştu");
            return new List<EvOdevi>();
        }
    }

    public async Task<EvOdevi?> OdevGetirAsync(int id)
    {
        try
        {
            return await _context.EvOdevleri
                .Include(eo => eo.Terapist)
                .Include(eo => eo.Danisan)
                .Include(eo => eo.SeansNotu)
                .Include(eo => eo.OlusturanKullanici)
                .Include(eo => eo.GuncelleyenKullanici)
                .Include(eo => eo.Dosyalar.Where(d => d.AktifMi))
                .FirstOrDefaultAsync(eo => eo.Id == id && eo.AktifMi);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ev ödevi getirilirken hata oluştu. ID: {Id}", id);
            return null;
        }
    }

    public async Task<IEnumerable<EvOdevi>> TerapistOdevleriniGetirAsync(int terapistId)
    {
        try
        {
            return await _context.EvOdevleri
                .Include(eo => eo.Terapist)
                .Include(eo => eo.Danisan)
                .Include(eo => eo.SeansNotu)
                .Include(eo => eo.OlusturanKullanici)
                .Include(eo => eo.GuncelleyenKullanici)
                .Where(eo => eo.TerapistId == terapistId && eo.AktifMi)
                .OrderByDescending(eo => eo.VerilisTarihi)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Terapist ev ödevleri getirilirken hata oluştu. Terapist ID: {TerapistId}", terapistId);
            return new List<EvOdevi>();
        }
    }

    public async Task<IEnumerable<EvOdevi>> DanisanOdevleriniGetirAsync(int danisanId)
    {
        try
        {
            return await _context.EvOdevleri
                .Include(eo => eo.Terapist)
                .Include(eo => eo.Danisan)
                .Include(eo => eo.SeansNotu)
                .Include(eo => eo.OlusturanKullanici)
                .Include(eo => eo.GuncelleyenKullanici)
                .Where(eo => eo.DanisanId == danisanId && eo.AktifMi)
                .OrderByDescending(eo => eo.VerilisTarihi)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Danışan ev ödevleri getirilirken hata oluştu. Danışan ID: {DanisanId}", danisanId);
            return new List<EvOdevi>();
        }
    }

    public async Task<IEnumerable<EvOdevi>> DurumaGoreOdevleriGetirAsync(OdevDurumu durum)
    {
        try
        {
            return await _context.EvOdevleri
                .Include(eo => eo.Terapist)
                .Include(eo => eo.Danisan)
                .Include(eo => eo.SeansNotu)
                .Include(eo => eo.OlusturanKullanici)
                .Include(eo => eo.GuncelleyenKullanici)
                .Where(eo => eo.Durum == durum && eo.AktifMi)
                .OrderByDescending(eo => eo.VerilisTarihi)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Duruma göre ev ödevleri getirilirken hata oluştu. Durum: {Durum}", durum);
            return new List<EvOdevi>();
        }
    }

    public async Task<IEnumerable<EvOdevi>> TarihAraliginaGoreOdevleriGetirAsync(DateTime baslangic, DateTime bitis)
    {
        try
        {
            return await _context.EvOdevleri
                .Include(eo => eo.Terapist)
                .Include(eo => eo.Danisan)
                .Include(eo => eo.SeansNotu)
                .Include(eo => eo.OlusturanKullanici)
                .Include(eo => eo.GuncelleyenKullanici)
                .Where(eo => eo.VerilisTarihi >= baslangic && eo.VerilisTarihi <= bitis && eo.AktifMi)
                .OrderByDescending(eo => eo.VerilisTarihi)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Tarih aralığına göre ev ödevleri getirilirken hata oluştu. Başlangıç: {Baslangic}, Bitiş: {Bitis}", baslangic, bitis);
            return new List<EvOdevi>();
        }
    }

    public async Task<bool> OdevEkleAsync(EvOdeviViewModel viewModel, int kullaniciId)
    {
        try
        {
            var model = ViewModelToModel(viewModel);
            model.OlusturanKullaniciId = kullaniciId;
            model.OlusturmaTarihi = DateTime.Now;

            _context.EvOdevleri.Add(model);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Yeni ev ödevi eklendi. ID: {Id}, Terapist: {TerapistId}, Danışan: {DanisanId}", 
                model.Id, model.TerapistId, model.DanisanId);

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ev ödevi eklenirken hata oluştu. Terapist: {TerapistId}, Danışan: {DanisanId}, Başlık: {Baslik}", 
                viewModel.TerapistId, viewModel.DanisanId, viewModel.Baslik);
            return false;
        }
    }

    public async Task<bool> OdevGuncelleAsync(EvOdeviViewModel viewModel, int kullaniciId)
    {
        try
        {
            var model = await _context.EvOdevleri.FindAsync(viewModel.Id);
            if (model == null) return false;

            model.TerapistId = viewModel.TerapistId;
            model.DanisanId = viewModel.DanisanId;
            model.Baslik = viewModel.Baslik;
            model.Aciklama = viewModel.Aciklama;
            model.VerilisTarihi = viewModel.VerilisTarihi;
            model.TeslimTarihi = viewModel.TeslimTarihi;
            model.Durum = viewModel.Durum;
            model.TerapistNotu = viewModel.TerapistNotu;
            model.Degerlendirme = viewModel.Degerlendirme;
            model.GuncelleyenKullaniciId = kullaniciId;
            model.GuncellenmeTarihi = DateTime.Now;

            await _context.SaveChangesAsync();

            _logger.LogInformation("Ev ödevi güncellendi. ID: {Id}", model.Id);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ev ödevi güncellenirken hata oluştu. ID: {Id}", viewModel.Id);
            return false;
        }
    }

    public async Task<bool> OdevSilAsync(int id, int kullaniciId)
    {
        try
        {
            var model = await _context.EvOdevleri.FindAsync(id);
            if (model == null) return false;

            model.AktifMi = false;
            model.GuncelleyenKullaniciId = kullaniciId;
            model.GuncellenmeTarihi = DateTime.Now;

            await _context.SaveChangesAsync();

            _logger.LogInformation("Ev ödevi silindi. ID: {Id}", id);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ev ödevi silinirken hata oluştu. ID: {Id}", id);
            return false;
        }
    }

    public async Task<bool> OdevDurumuGuncelleAsync(int id, OdevDurumu yeniDurum, int kullaniciId)
    {
        try
        {
            var model = await _context.EvOdevleri.FindAsync(id);
            if (model == null) return false;

            model.Durum = yeniDurum;
            model.GuncelleyenKullaniciId = kullaniciId;
            model.GuncellenmeTarihi = DateTime.Now;

            await _context.SaveChangesAsync();

            _logger.LogInformation("Ev ödevi durumu güncellendi. ID: {Id}, Yeni Durum: {Durum}", id, yeniDurum);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ev ödevi durumu güncellenirken hata oluştu. ID: {Id}", id);
            return false;
        }
    }

    public async Task<bool> OdevDegerlendirAsync(int id, string terapistNotu, int degerlendirme, int kullaniciId)
    {
        try
        {
            var model = await _context.EvOdevleri.FindAsync(id);
            if (model == null) return false;

            model.TerapistNotu = terapistNotu;
            model.Degerlendirme = degerlendirme;
            model.Durum = OdevDurumu.Degerlendirildi;
            model.GuncelleyenKullaniciId = kullaniciId;
            model.GuncellenmeTarihi = DateTime.Now;

            await _context.SaveChangesAsync();

            _logger.LogInformation("Ev ödevi değerlendirildi. ID: {Id}, Değerlendirme: {Degerlendirme}", id, degerlendirme);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ev ödevi değerlendirilirken hata oluştu. ID: {Id}", id);
            return false;
        }
    }

    public async Task<List<string>> DosyalarYukleAsync(List<IFormFile> dosyalar, int odevId, int kullaniciId)
    {
        var yuklenenDosyalar = new List<string>();
        
        if (dosyalar == null || !dosyalar.Any())
            return yuklenenDosyalar;

        foreach (var dosya in dosyalar)
        {
            if (dosya != null && dosya.Length > 0)
            {
                try
                {
                    var dosyaYolu = await DosyaYukleAsync(dosya, odevId, kullaniciId);
                    if (!string.IsNullOrEmpty(dosyaYolu))
                    {
                        yuklenenDosyalar.Add(dosyaYolu);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Dosya yüklenirken hata oluştu: {DosyaAdi}", dosya.FileName);
                }
            }
        }
        
        return yuklenenDosyalar;
    }

    public async Task<string?> DosyaYukleAsync(IFormFile dosya, int odevId, int kullaniciId)
    {
        try
        {
            if (dosya == null || dosya.Length == 0)
                return null;

            // Dosya boyutu kontrolü
            if (dosya.Length > FileConstants.MaxFileSize)
                throw new InvalidOperationException($"Dosya boyutu {FileConstants.MaxFileSize / (1024 * 1024)}MB'dan büyük olamaz.");

            // Dosya türü kontrolü
            var fileExtension = Path.GetExtension(dosya.FileName).ToLowerInvariant();
            if (!FileConstants.AllowedExtensions.Contains(fileExtension))
                throw new InvalidOperationException($"Sadece {string.Join(", ", FileConstants.AllowedExtensions)} dosyaları kabul edilir.");

            // 🔒 Magic number validation - Content-type spoofing koruması
            var isValidFileType = await ValidateFileMagicNumberAsync(dosya, fileExtension);
            if (!isValidFileType)
                throw new InvalidOperationException("Dosya türü güvenlik kontrolünden geçemedi. Dosya içeriği ile uzantısı uyuşmuyor.");

            // Dosya adını benzersiz yap
            var fileName = $"odev_{odevId}_{DateTime.Now:yyyyMMddHHmmss}{fileExtension}";
            var uploadPath = Path.Combine(_environment.WebRootPath, "uploads", "evodevleri");
            
            // Klasör yoksa oluştur
            if (!Directory.Exists(uploadPath))
            {
                Directory.CreateDirectory(uploadPath);
            }

            var filePath = Path.Combine(uploadPath, fileName);

            // Dosyayı kaydet
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await dosya.CopyToAsync(stream);
            }

            // EvOdeviDosya kaydı oluştur
            var evOdeviDosya = new EvOdeviDosya
            {
                EvOdeviId = odevId,
                DosyaAdi = dosya.FileName,
                DosyaYolu = $"/uploads/evodevleri/{fileName}",
                DosyaTuru = fileExtension,
                DosyaBoyutu = dosya.Length,
                ContentType = dosya.ContentType,
                OlusturanKullaniciId = kullaniciId,
                OlusturmaTarihi = DateTime.Now,
                AktifMi = true
            };

            _context.EvOdeviDosyalari.Add(evOdeviDosya);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Ev ödevi dosyası yüklendi. Ödev ID: {OdevId}, Dosya: {FileName}", odevId, fileName);
            return $"/uploads/evodevleri/{fileName}";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ev ödevi dosyası yüklenirken hata oluştu. Ödev ID: {OdevId}", odevId);
            throw;
        }
    }

    public async Task<bool> DosyaSilAsync(int odevId, int kullaniciId)
    {
        try
        {
            var odev = await _context.EvOdevleri.FindAsync(odevId);
            if (odev == null || string.IsNullOrEmpty(odev.DosyaYolu)) return false;

            // Fiziksel dosyayı sil
            var filePath = Path.Combine(_environment.WebRootPath, odev.DosyaYolu.TrimStart('/'));
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }

            // Veritabanından dosya bilgilerini temizle
            odev.DosyaYolu = null;
            odev.DosyaAdi = null;
            odev.DosyaTuru = null;
            odev.DosyaBoyutu = null;
            odev.GuncelleyenKullaniciId = kullaniciId;
            odev.GuncellenmeTarihi = DateTime.Now;

            await _context.SaveChangesAsync();

            _logger.LogInformation("Ev ödevi dosyası silindi. Ödev ID: {OdevId}", odevId);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ev ödevi dosyası silinirken hata oluştu. Ödev ID: {OdevId}", odevId);
            return false;
        }
    }

    public async Task<(byte[] dosya, string dosyaAdi, string contentType)?> DosyaIndirAsync(int odevId)
    {
        try
        {
            var odev = await _context.EvOdevleri.FindAsync(odevId);
            if (odev == null || string.IsNullOrEmpty(odev.DosyaYolu)) return null;

            var filePath = Path.Combine(_environment.WebRootPath, odev.DosyaYolu.TrimStart('/'));
            if (!File.Exists(filePath)) return null;

            var dosyaBytes = await File.ReadAllBytesAsync(filePath);
            return (dosyaBytes, odev.DosyaAdi ?? "dosya", odev.DosyaTuru ?? "application/octet-stream");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ev ödevi dosyası indirilirken hata oluştu. Ödev ID: {OdevId}", odevId);
            return null;
        }
    }

    /// <summary>
    /// 🔒 Magic number validation - Dosya içeriğini kontrol eder
    /// </summary>
    private async Task<bool> ValidateFileMagicNumberAsync(IFormFile dosya, string fileExtension)
    {
        try
        {
            // Dosya başlığını oku (ilk 10 byte)
            var header = new byte[10];
            using (var stream = dosya.OpenReadStream())
            {
                await stream.ReadAsync(header, 0, 10);
                stream.Position = 0; // Stream'i başa al
            }

            return fileExtension switch
            {
                ".pdf" => IsPdfFile(header),
                ".jpg" or ".jpeg" => IsJpegFile(header),
                ".png" => IsPngFile(header),
                _ => false
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Magic number validation sırasında hata oluştu");
            return false;
        }
    }

    /// <summary>
    /// PDF dosya magic number kontrolü
    /// </summary>
    private static bool IsPdfFile(byte[] header)
    {
        return header.Length >= FileConstants.MagicNumbers.Pdf.Length && 
               FileConstants.MagicNumbers.Pdf.SequenceEqual(header.Take(FileConstants.MagicNumbers.Pdf.Length));
    }

    /// <summary>
    /// JPEG dosya magic number kontrolü
    /// </summary>
    private static bool IsJpegFile(byte[] header)
    {
        return header.Length >= FileConstants.MagicNumbers.Jpeg.Length && 
               FileConstants.MagicNumbers.Jpeg.SequenceEqual(header.Take(FileConstants.MagicNumbers.Jpeg.Length));
    }

    /// <summary>
    /// PNG dosya magic number kontrolü
    /// </summary>
    private static bool IsPngFile(byte[] header)
    {
        return header.Length >= FileConstants.MagicNumbers.Png.Length && 
               FileConstants.MagicNumbers.Png.SequenceEqual(header.Take(FileConstants.MagicNumbers.Png.Length));
    }

    /// <summary>
    /// ViewModel'i Model'e çevirir
    /// </summary>
    public EvOdevi ViewModelToModel(EvOdeviViewModel viewModel)
    {
        return new EvOdevi
        {
            Id = viewModel.Id,
            TerapistId = viewModel.TerapistId,
            DanisanId = viewModel.DanisanId,
            SeansNotuId = viewModel.SeansNotuId,
            Baslik = viewModel.Baslik,
            Aciklama = viewModel.Aciklama,
            VerilisTarihi = viewModel.VerilisTarihi,
            TeslimTarihi = viewModel.TeslimTarihi,
            Durum = viewModel.Durum,
            TerapistNotu = viewModel.TerapistNotu,
            Degerlendirme = viewModel.Degerlendirme,
            AktifMi = true
        };
    }

    /// <summary>
    /// Model'i ViewModel'e çevirir
    /// </summary>
    public EvOdeviViewModel ModelToViewModel(EvOdevi model)
    {
        return new EvOdeviViewModel
        {
            Id = model.Id,
            TerapistId = model.TerapistId,
            DanisanId = model.DanisanId,
            SeansNotuId = model.SeansNotuId,
            Baslik = model.Baslik,
            Aciklama = model.Aciklama,
            VerilisTarihi = model.VerilisTarihi,
            TeslimTarihi = model.TeslimTarihi,
            Durum = model.Durum,
            TerapistNotu = model.TerapistNotu,
            Degerlendirme = model.Degerlendirme,
            AktifMi = model.AktifMi,
            TerapistAdi = model.Terapist?.AdSoyad ?? "",
            DanisanAdi = model.Danisan?.AdSoyad ?? ""
        };
    }

    /// <summary>
    /// Genel istatistikleri getirir
    /// </summary>
    public async Task<object> IstatistikleriGetirAsync()
    {
        try
        {
            var toplamOdev = await _context.EvOdevleri.CountAsync(e => e.AktifMi);
            var tamamlananOdev = await _context.EvOdevleri.CountAsync(e => e.AktifMi && e.Durum == OdevDurumu.Tamamlandi);
            var bekleyenOdev = await _context.EvOdevleri.CountAsync(e => e.AktifMi && e.Durum == OdevDurumu.Verildi);
            var gecikmisOdev = await _context.EvOdevleri.CountAsync(e => e.AktifMi && e.Durum == OdevDurumu.TeslimEdildi);

            return new
            {
                ToplamOdev = toplamOdev,
                TamamlananOdev = tamamlananOdev,
                BekleyenOdev = bekleyenOdev,
                GecikmisOdev = gecikmisOdev,
                TamamlanmaOrani = toplamOdev > 0 ? (double)tamamlananOdev / toplamOdev * 100 : 0
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ev ödevi istatistikleri getirilirken hata oluştu");
            return new { Hata = "İstatistikler alınamadı" };
        }
    }

    /// <summary>
    /// Terapist istatistiklerini getirir
    /// </summary>
    public async Task<object> TerapistIstatistikleriniGetirAsync(int terapistId)
    {
        try
        {
            var terapistOdevleri = await _context.EvOdevleri
                .Where(e => e.AktifMi && e.TerapistId == terapistId)
                .ToListAsync();

            return new
            {
                TerapistId = terapistId,
                ToplamOdev = terapistOdevleri.Count,
                TamamlananOdev = terapistOdevleri.Count(e => e.Durum == OdevDurumu.Tamamlandi),
                BekleyenOdev = terapistOdevleri.Count(e => e.Durum == OdevDurumu.Verildi),
                GecikmisOdev = terapistOdevleri.Count(e => e.Durum == OdevDurumu.TeslimEdildi)
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Terapist ev ödevi istatistikleri getirilirken hata oluştu. Terapist ID: {TerapistId}", terapistId);
            return new { Hata = "Terapist istatistikleri alınamadı" };
        }
    }

    /// <summary>
    /// Danışan istatistiklerini getirir
    /// </summary>
    public async Task<object> DanisanIstatistikleriniGetirAsync(int danisanId)
    {
        try
        {
            var danisanOdevleri = await _context.EvOdevleri
                .Where(e => e.AktifMi && e.DanisanId == danisanId)
                .ToListAsync();

            return new
            {
                DanisanId = danisanId,
                ToplamOdev = danisanOdevleri.Count,
                TamamlananOdev = danisanOdevleri.Count(e => e.Durum == OdevDurumu.Tamamlandi),
                BekleyenOdev = danisanOdevleri.Count(e => e.Durum == OdevDurumu.Verildi),
                GecikmisOdev = danisanOdevleri.Count(e => e.Durum == OdevDurumu.TeslimEdildi)
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Danışan ev ödevi istatistikleri getirilirken hata oluştu. Danışan ID: {DanisanId}", danisanId);
            return new { Hata = "Danışan istatistikleri alınamadı" };
        }
    }
}