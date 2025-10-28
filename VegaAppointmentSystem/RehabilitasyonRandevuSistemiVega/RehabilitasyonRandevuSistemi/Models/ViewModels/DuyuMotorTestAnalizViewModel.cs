using RehabilitasyonRandevuSistemi.Models;

namespace RehabilitasyonRandevuSistemi.Models.ViewModels;

/// <summary>
/// 📊 Duyu Motor Test Analiz Sonuçları ViewModel
/// </summary>
public class DuyuMotorTestAnalizViewModel : DuyuMotorTestViewModel
{
    public new int Id { get; set; }
    public string DanisanAdi { get; set; } = string.Empty;
    public string TerapistAdi { get; set; } = string.Empty;
    public string CocukYasi { get; set; } = string.Empty;

    public DuyuMotorNormDurumu RegulasyonNorm { get; set; }
    public DuyuMotorNormDurumu DokunmaNorm { get; set; }
    public DuyuMotorNormDurumu HareketHiporeaktifNorm { get; set; }
    public DuyuMotorNormDurumu HareketHiperreaktifNorm { get; set; }
    public DuyuMotorNormDurumu DuygusalOlgunlukNorm { get; set; }
    public DuyuMotorNormDurumu MotorOlgunlukNorm { get; set; }

    public DuyuMotorRiskSeviyesi GenelRiskSeviyesi { get; set; }
    public string? RiskAciklamasi { get; set; }
    public List<string> RiskAlanlari { get; set; } = new List<string>();
    public int RiskAlanSayisi { get; set; }

    // Norm durumu adları
    public string RegulasyonNormAdi => RegulasyonNorm.ToString();
    public string DokunmaNormAdi => DokunmaNorm.ToString();
    public string HareketHiporeaktifNormAdi => HareketHiporeaktifNorm.ToString();
    public string HareketHiperreaktifNormAdi => HareketHiperreaktifNorm.ToString();
    public string DuygusalOlgunlukNormAdi => DuygusalOlgunlukNorm.ToString();
    public string MotorOlgunlukNormAdi => MotorOlgunlukNorm.ToString();
    public string GenelRiskSeviyesiAdi => GenelRiskSeviyesi.ToString();
}
