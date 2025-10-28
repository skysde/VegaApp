using RehabilitasyonRandevuSistemi.Models;
using RehabilitasyonRandevuSistemi.Models.ViewModels;

namespace RehabilitasyonRandevuSistemi.Services;

/// <summary>
/// 🧠 Duyu Motor Test Service Interface
/// </summary>
public interface IDuyuMotorTestService
{
    // Test İşlemleri
    Task<DuyuMotorTestResult> TestKaydetAsync(DuyuMotorTestViewModel model);
    Task<DuyuMotorTestResult?> TestGetirAsync(int id);
    Task<bool> TestGuncelleAsync(int id, DuyuMotorTestViewModel model);
    Task<bool> TestSilAsync(int id);
    Task<List<DuyuMotorTestAnalizViewModel>> TumTestleriGetirAsync();
    Task<List<DuyuMotorTestAnalizViewModel>> FiltreliTestleriGetirAsync(DuyuMotorTestViewModel model);

    // Analiz İşlemleri
    Task<DuyuMotorTestAnalizViewModel> AnalizSonucuGetirAsync(int id);
    Task AnalizYapAsync(DuyuMotorTestResult test);
    Task<DuyuMotorTestAnalizViewModel> TestValidasyonuAsync(DuyuMotorTestViewModel model);

    // Norm Hesaplama
    Task<DuyuMotorNormDurumu> NormHesaplaAsync(string altOlcek, int hamPuan);
    Task<DuyuMotorRiskSeviyesi> RiskSeviyesiHesaplaAsync(DuyuMotorTestResult test);

    // İstatistik ve Raporlama
    Task<List<DuyuMotorTestResult>> TestAraAsync(string arama);
    Task<byte[]> PdfRaporOlusturAsync(int testId);
}
