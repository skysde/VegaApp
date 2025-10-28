using Microsoft.EntityFrameworkCore;
using RehabilitasyonRandevuSistemi.Data;
using RehabilitasyonRandevuSistemi.Models;
using RehabilitasyonRandevuSistemi.Models.ViewModels;
using RehabilitasyonRandevuSistemi.Services;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace RehabilitasyonRandevuSistemi.Services;

/// <summary>
/// 🧠 Duyu Motor Test Service Implementation
/// </summary>
public class DuyuMotorTestService : IDuyuMotorTestService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<DuyuMotorTestService> _logger;

    public DuyuMotorTestService(ApplicationDbContext context, ILogger<DuyuMotorTestService> logger)
    {
        _context = context;
        _logger = logger;
    }

    #region Test İşlemleri

    public async Task<DuyuMotorTestResult> TestKaydetAsync(DuyuMotorTestViewModel model)
    {
        try
        {
            var test = new DuyuMotorTestResult
            {
                DanisanId = model.DanisanId,
                TerapistId = model.TerapistId,
                TestTarihi = model.TestTarihi,
                CocukAdi = model.CocukAdi,
                Cinsiyet = model.Cinsiyet,
                DogumTarihi = model.DogumTarihi,
                AnketiUygulayan = model.AnketiUygulayan,
                RegulasyonPuan = model.RegulasyonPuan,
                DokunmaPuan = model.DokunmaPuan,
                HareketHiporeaktifPuan = model.HareketHiporeaktifPuan,
                HareketHiperreaktifPuan = model.HareketHiperreaktifPuan,
                DuygusalOlgunlukPuan = model.DuygusalOlgunlukPuan,
                MotorOlgunlukPuan = model.MotorOlgunlukPuan,
                TerapistNotlari = model.TerapistNotlari,
                Oneriler = model.Oneriler,
                GenelDegerlendirme = model.GenelDegerlendirme
            };

            _context.DuyuMotorTestResults.Add(test);
            await _context.SaveChangesAsync();

            // Analiz yap
            await AnalizYapAsync(test);

            return test;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Duyu Motor test kaydedilirken hata oluştu");
            throw;
        }
    }

    public async Task<DuyuMotorTestResult?> TestGetirAsync(int id)
    {
        try
        {
            return await _context.DuyuMotorTestResults
                .Include(t => t.Danisan)
                .Include(t => t.Terapist)
                .FirstOrDefaultAsync(t => t.Id == id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Duyu Motor test getirilirken hata oluştu. ID: {Id}", id);
            return null;
        }
    }

    public async Task<bool> TestGuncelleAsync(int id, DuyuMotorTestViewModel model)
    {
        try
        {
            var test = await _context.DuyuMotorTestResults.FindAsync(id);
            if (test == null) return false;

            test.DanisanId = model.DanisanId;
            test.TerapistId = model.TerapistId;
            test.TestTarihi = model.TestTarihi;
            test.CocukAdi = model.CocukAdi;
            test.Cinsiyet = model.Cinsiyet;
            test.DogumTarihi = model.DogumTarihi;
            test.AnketiUygulayan = model.AnketiUygulayan;
            test.RegulasyonPuan = model.RegulasyonPuan;
            test.DokunmaPuan = model.DokunmaPuan;
            test.HareketHiporeaktifPuan = model.HareketHiporeaktifPuan;
            test.HareketHiperreaktifPuan = model.HareketHiperreaktifPuan;
            test.DuygusalOlgunlukPuan = model.DuygusalOlgunlukPuan;
            test.MotorOlgunlukPuan = model.MotorOlgunlukPuan;
            test.TerapistNotlari = model.TerapistNotlari;
            test.Oneriler = model.Oneriler;
            test.GenelDegerlendirme = model.GenelDegerlendirme;
            test.GuncellenmeTarihi = DateTime.Now;

            await _context.SaveChangesAsync();

            // Analiz yeniden yap
            await AnalizYapAsync(test);

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Duyu Motor test güncellenirken hata oluştu. ID: {Id}", id);
            return false;
        }
    }

    public async Task<bool> TestSilAsync(int id)
    {
        try
        {
            var test = await _context.DuyuMotorTestResults.FindAsync(id);
            if (test == null) return false;

            _context.DuyuMotorTestResults.Remove(test);
            await _context.SaveChangesAsync();
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Duyu Motor test silinirken hata oluştu. ID: {Id}", id);
            return false;
        }
    }

    public async Task<List<DuyuMotorTestAnalizViewModel>> TumTestleriGetirAsync()
    {
        try
        {
            var testler = await _context.DuyuMotorTestResults
                .Include(t => t.Danisan)
                .Include(t => t.Terapist)
                .OrderByDescending(t => t.TestTarihi)
                .ToListAsync();

            return testler.Select(t => new DuyuMotorTestAnalizViewModel
            {
                Id = t.Id,
                DanisanAdi = t.Danisan.AdSoyad,
                TerapistAdi = t.Terapist.AdSoyad,
                CocukYasi = $"{t.YasAy} ay",
                TestTarihi = t.TestTarihi,
                CocukAdi = t.CocukAdi,
                Cinsiyet = t.Cinsiyet,
                DogumTarihi = t.DogumTarihi,
                AnketiUygulayan = t.AnketiUygulayan,
                RegulasyonPuan = t.RegulasyonPuan,
                DokunmaPuan = t.DokunmaPuan,
                HareketHiporeaktifPuan = t.HareketHiporeaktifPuan,
                HareketHiperreaktifPuan = t.HareketHiperreaktifPuan,
                DuygusalOlgunlukPuan = t.DuygusalOlgunlukPuan,
                MotorOlgunlukPuan = t.MotorOlgunlukPuan,
                RegulasyonNorm = t.RegulasyonNorm,
                DokunmaNorm = t.DokunmaNorm,
                HareketHiporeaktifNorm = t.HareketHiporeaktifNorm,
                HareketHiperreaktifNorm = t.HareketHiperreaktifNorm,
                DuygusalOlgunlukNorm = t.DuygusalOlgunlukNorm,
                MotorOlgunlukNorm = t.MotorOlgunlukNorm,
                GenelRiskSeviyesi = t.GenelRiskSeviyesi,
                RiskAciklamasi = t.RiskAciklamasi,
                TerapistNotlari = t.TerapistNotlari,
                Oneriler = t.Oneriler,
                GenelDegerlendirme = t.GenelDegerlendirme
            }).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Duyu Motor testleri getirilirken hata oluştu");
            return new List<DuyuMotorTestAnalizViewModel>();
        }
    }

    public async Task<List<DuyuMotorTestAnalizViewModel>> FiltreliTestleriGetirAsync(DuyuMotorTestViewModel model)
    {
        try
        {
            var query = _context.DuyuMotorTestResults
                .Include(t => t.Danisan)
                .Include(t => t.Terapist)
                .AsQueryable();

            // Filtreler burada uygulanabilir
            // Örnek: Tarih aralığı, danışan, terapist filtreleri

            var testler = await query
                .OrderByDescending(t => t.TestTarihi)
                .ToListAsync();

            return testler.Select(t => new DuyuMotorTestAnalizViewModel
            {
                Id = t.Id,
                DanisanAdi = t.Danisan.AdSoyad,
                TerapistAdi = t.Terapist.AdSoyad,
                CocukYasi = $"{t.YasAy} ay",
                TestTarihi = t.TestTarihi,
                CocukAdi = t.CocukAdi,
                Cinsiyet = t.Cinsiyet,
                DogumTarihi = t.DogumTarihi,
                AnketiUygulayan = t.AnketiUygulayan,
                RegulasyonPuan = t.RegulasyonPuan,
                DokunmaPuan = t.DokunmaPuan,
                HareketHiporeaktifPuan = t.HareketHiporeaktifPuan,
                HareketHiperreaktifPuan = t.HareketHiperreaktifPuan,
                DuygusalOlgunlukPuan = t.DuygusalOlgunlukPuan,
                MotorOlgunlukPuan = t.MotorOlgunlukPuan,
                RegulasyonNorm = t.RegulasyonNorm,
                DokunmaNorm = t.DokunmaNorm,
                HareketHiporeaktifNorm = t.HareketHiporeaktifNorm,
                HareketHiperreaktifNorm = t.HareketHiperreaktifNorm,
                DuygusalOlgunlukNorm = t.DuygusalOlgunlukNorm,
                MotorOlgunlukNorm = t.MotorOlgunlukNorm,
                GenelRiskSeviyesi = t.GenelRiskSeviyesi,
                RiskAciklamasi = t.RiskAciklamasi,
                TerapistNotlari = t.TerapistNotlari,
                Oneriler = t.Oneriler,
                GenelDegerlendirme = t.GenelDegerlendirme
            }).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Filtreli Duyu Motor testleri getirilirken hata oluştu");
            return new List<DuyuMotorTestAnalizViewModel>();
        }
    }

    #endregion

    #region Analiz İşlemleri

    public async Task<DuyuMotorTestAnalizViewModel> AnalizSonucuGetirAsync(int id)
    {
        try
        {
            var test = await TestGetirAsync(id);
            if (test == null) throw new ArgumentException("Test bulunamadı");

            return new DuyuMotorTestAnalizViewModel
            {
                Id = test.Id,
                DanisanAdi = test.Danisan.AdSoyad,
                TerapistAdi = test.Terapist.AdSoyad,
                CocukYasi = $"{test.YasAy} ay",
                TestTarihi = test.TestTarihi,
                CocukAdi = test.CocukAdi,
                Cinsiyet = test.Cinsiyet,
                DogumTarihi = test.DogumTarihi,
                AnketiUygulayan = test.AnketiUygulayan,
                RegulasyonPuan = test.RegulasyonPuan,
                DokunmaPuan = test.DokunmaPuan,
                HareketHiporeaktifPuan = test.HareketHiporeaktifPuan,
                HareketHiperreaktifPuan = test.HareketHiperreaktifPuan,
                DuygusalOlgunlukPuan = test.DuygusalOlgunlukPuan,
                MotorOlgunlukPuan = test.MotorOlgunlukPuan,
                RegulasyonNorm = test.RegulasyonNorm,
                DokunmaNorm = test.DokunmaNorm,
                HareketHiporeaktifNorm = test.HareketHiporeaktifNorm,
                HareketHiperreaktifNorm = test.HareketHiperreaktifNorm,
                DuygusalOlgunlukNorm = test.DuygusalOlgunlukNorm,
                MotorOlgunlukNorm = test.MotorOlgunlukNorm,
                GenelRiskSeviyesi = test.GenelRiskSeviyesi,
                RiskAciklamasi = test.RiskAciklamasi,
                TerapistNotlari = test.TerapistNotlari,
                Oneriler = test.Oneriler,
                GenelDegerlendirme = test.GenelDegerlendirme
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Duyu Motor analiz sonucu getirilirken hata oluştu. ID: {Id}", id);
            throw;
        }
    }

    public async Task AnalizYapAsync(DuyuMotorTestResult test)
    {
        try
        {
            // Norm hesaplamaları
            test.RegulasyonNorm = await NormHesaplaAsync("Regulasyon", test.RegulasyonPuan);
            test.DokunmaNorm = await NormHesaplaAsync("Dokunma", test.DokunmaPuan);
            test.HareketHiporeaktifNorm = await NormHesaplaAsync("HareketHiporeaktif", test.HareketHiporeaktifPuan);
            test.HareketHiperreaktifNorm = await NormHesaplaAsync("HareketHiperreaktif", test.HareketHiperreaktifPuan);
            test.DuygusalOlgunlukNorm = await NormHesaplaAsync("DuygusalOlgunluk", test.DuygusalOlgunlukPuan);
            test.MotorOlgunlukNorm = await NormHesaplaAsync("MotorOlgunluk", test.MotorOlgunlukPuan);

            // Risk seviyesi hesaplama
            test.GenelRiskSeviyesi = await RiskSeviyesiHesaplaAsync(test);

            // Risk açıklaması oluştur
            test.RiskAciklamasi = RiskAciklamasiOlustur(test);

            await _context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Duyu Motor analiz yapılırken hata oluştu. Test ID: {TestId}", test.Id);
            throw;
        }
    }

    public Task<DuyuMotorTestAnalizViewModel> TestValidasyonuAsync(DuyuMotorTestViewModel model)
    {
        // Bu metod test verilerinin geçerliliğini kontrol eder
        // Şimdilik basit bir implementasyon
        return Task.FromResult(new DuyuMotorTestAnalizViewModel());
    }

    #endregion

    #region Norm Hesaplama

    public Task<DuyuMotorNormDurumu> NormHesaplaAsync(string altOlcek, int hamPuan)
    {
        return Task.Run(() =>
        {
            return DuyuMotorTestNormHesaplama.NormDurumuHesapla(altOlcek, hamPuan);
        });
    }

    public Task<DuyuMotorRiskSeviyesi> RiskSeviyesiHesaplaAsync(DuyuMotorTestResult test)
    {
        return Task.Run(() =>
        {
            return DuyuMotorTestNormHesaplama.RiskSeviyesiHesapla(
                test.RegulasyonNorm,
                test.DokunmaNorm,
                test.HareketHiporeaktifNorm,
                test.HareketHiperreaktifNorm,
                test.DuygusalOlgunlukNorm,
                test.MotorOlgunlukNorm
            );
        });
    }

    #endregion

    #region Arama

    public async Task<List<DuyuMotorTestResult>> TestAraAsync(string arama)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(arama))
                return new List<DuyuMotorTestResult>();

            return await _context.DuyuMotorTestResults
                .Include(t => t.Danisan)
                .Include(t => t.Terapist)
                .Where(t => t.Danisan.AdSoyad.Contains(arama) || 
                           t.Terapist.AdSoyad.Contains(arama) ||
                           t.CocukAdi.Contains(arama))
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Duyu Motor test arama yapılırken hata oluştu");
            return new List<DuyuMotorTestResult>();
        }
    }

    #endregion

    #region PDF Rapor

    public async Task<byte[]> PdfRaporOlusturAsync(int testId)
    {
        try
        {
            var test = await TestGetirAsync(testId);
            if (test == null) throw new ArgumentException("Test bulunamadı");

            var analiz = await AnalizSonucuGetirAsync(testId);
            
            // QuestPDF ile Duyu Motor raporu oluştur
            QuestPDF.Settings.License = LicenseType.Community;
            
            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(12));

                    // Başlık
                    page.Header()
                        .AlignCenter()
                        .Text("DUYU VE MOTOR FONKSİYON TEST RAPORU")
                        .SemiBold().FontSize(20).FontColor(Colors.Blue.Medium);

                    // İçerik
                    page.Content()
                        .PaddingVertical(1, Unit.Centimetre)
                        .Column(x =>
                        {
                            // Test bilgileri
                            x.Item().Text($"Çocuk Adı: {analiz.CocukAdi}")
                                .FontSize(14).SemiBold();
                            x.Item().Text($"Danışan: {analiz.DanisanAdi}")
                                .FontSize(12);
                            x.Item().Text($"Terapist: {analiz.TerapistAdi}")
                                .FontSize(12);
                            x.Item().Text($"Test Tarihi: {analiz.TestTarihi:dd.MM.yyyy}")
                                .FontSize(12);
                            x.Item().Text($"Yaş: {analiz.CocukYasi}")
                                .FontSize(12);

                            // Alt ölçekler tablosu
                            x.Item().PaddingTop(20).Text("ALT ÖLÇEK SONUÇLARI")
                                .FontSize(16).SemiBold().FontColor(Colors.Blue.Medium);

                            x.Item().PaddingTop(10).Table(table =>
                            {
                                table.ColumnsDefinition(columns =>
                                {
                                    columns.RelativeColumn();
                                    columns.RelativeColumn();
                                    columns.RelativeColumn();
                                });

                                table.Header(header =>
                                {
                                    header.Cell().Text("Alt Ölçek").SemiBold();
                                    header.Cell().Text("Ham Puan").SemiBold();
                                    header.Cell().Text("Norm Durumu").SemiBold();
                                });

                                table.Cell().Text("A. Regülasyon");
                                table.Cell().Text(analiz.RegulasyonPuan.ToString());
                                table.Cell().Text(analiz.RegulasyonNormAdi);

                                table.Cell().Text("B. Dokunma");
                                table.Cell().Text(analiz.DokunmaPuan.ToString());
                                table.Cell().Text(analiz.DokunmaNormAdi);

                                table.Cell().Text("C. Hareket (Hiporeaktif)");
                                table.Cell().Text(analiz.HareketHiporeaktifPuan.ToString());
                                table.Cell().Text(analiz.HareketHiporeaktifNormAdi);

                                table.Cell().Text("C. Hareket (Hiperreaktif)");
                                table.Cell().Text(analiz.HareketHiperreaktifPuan.ToString());
                                table.Cell().Text(analiz.HareketHiperreaktifNormAdi);

                                table.Cell().Text("D. Duygusal Olgunluk");
                                table.Cell().Text(analiz.DuygusalOlgunlukPuan.ToString());
                                table.Cell().Text(analiz.DuygusalOlgunlukNormAdi);

                                table.Cell().Text("E. Motor Olgunluk");
                                table.Cell().Text(analiz.MotorOlgunlukPuan.ToString());
                                table.Cell().Text(analiz.MotorOlgunlukNormAdi);
                            });

                            // Risk değerlendirmesi
                            x.Item().PaddingTop(20).Text("RİSK DEĞERLENDİRMESİ")
                                .FontSize(16).SemiBold().FontColor(Colors.Red.Medium);
                            
                            x.Item().PaddingTop(5).Text($"Genel Risk Seviyesi: {analiz.GenelRiskSeviyesiAdi}")
                                .FontSize(12).SemiBold();

                            // Terapist notları
                            if (!string.IsNullOrEmpty(analiz.TerapistNotlari))
                            {
                                x.Item().PaddingTop(20).Text("TERAPİST NOTLARI")
                                    .FontSize(16).SemiBold().FontColor(Colors.Green.Medium);
                                
                                x.Item().PaddingTop(5).Text(analiz.TerapistNotlari)
                                    .FontSize(12);
                            }

                            // Öneriler
                            if (!string.IsNullOrEmpty(analiz.Oneriler))
                            {
                                x.Item().PaddingTop(15).Text("ÖNERİLER")
                                    .FontSize(16).SemiBold().FontColor(Colors.Orange.Medium);
                                
                                x.Item().PaddingTop(5).Text(analiz.Oneriler)
                                    .FontSize(12);
                            }

                            // Genel değerlendirme
                            if (!string.IsNullOrEmpty(analiz.GenelDegerlendirme))
                            {
                                x.Item().PaddingTop(15).Text("GENEL DEĞERLENDİRME")
                                    .FontSize(16).SemiBold().FontColor(Colors.Purple.Medium);
                                
                                x.Item().PaddingTop(5).Text(analiz.GenelDegerlendirme)
                                    .FontSize(12);
                            }
                        });

                    // Alt bilgi
                    page.Footer()
                        .AlignCenter()
                        .Text(x =>
                        {
                            x.Span("Rapor Oluşturma Tarihi: ");
                            x.Span(DateTime.Now.ToString("dd.MM.yyyy HH:mm"));
                        });
                });
            });

            return document.GeneratePdf();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Duyu Motor PDF raporu oluşturulurken hata oluştu. Test ID: {TestId}", testId);
            throw;
        }
    }

    #endregion

    #region Helper Methods

    private string RiskAciklamasiOlustur(DuyuMotorTestResult test)
    {
        var riskAlanlari = new List<string>();
        
        if (test.RegulasyonNorm == DuyuMotorNormDurumu.RiskAltinda)
            riskAlanlari.Add("Regülasyon");
        if (test.DokunmaNorm == DuyuMotorNormDurumu.RiskAltinda)
            riskAlanlari.Add("Dokunma");
        if (test.HareketHiporeaktifNorm == DuyuMotorNormDurumu.RiskAltinda)
            riskAlanlari.Add("Hareket (Hiporeaktif)");
        if (test.HareketHiperreaktifNorm == DuyuMotorNormDurumu.RiskAltinda)
            riskAlanlari.Add("Hareket (Hiperreaktif)");
        if (test.DuygusalOlgunlukNorm == DuyuMotorNormDurumu.RiskAltinda)
            riskAlanlari.Add("Duygusal Olgunluk");
        if (test.MotorOlgunlukNorm == DuyuMotorNormDurumu.RiskAltinda)
            riskAlanlari.Add("Motor Olgunluk");

        if (riskAlanlari.Count == 0)
            return "Tüm alanlarda normal gelişim gözlenmektedir.";

        return $"Risk altında olan alanlar: {string.Join(", ", riskAlanlari)}";
    }

    #endregion
}
