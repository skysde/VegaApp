using RehabilitasyonRandevuSistemi.Models;

namespace RehabilitasyonRandevuSistemi.Services;

/// <summary>
/// 📊 Duyu Motor Test Norm Hesaplama
/// </summary>
public static class DuyuMotorTestNormHesaplama
{
    /// <summary>
    /// Norm durumunu hesapla
    /// </summary>
    public static DuyuMotorNormDurumu NormDurumuHesapla(string altOlcek, int hamPuan)
    {
        return altOlcek switch
        {
            "Regulasyon" => hamPuan <= 2 ? DuyuMotorNormDurumu.Normal : DuyuMotorNormDurumu.RiskAltinda,
            "Dokunma" => hamPuan <= 2 ? DuyuMotorNormDurumu.Normal : DuyuMotorNormDurumu.RiskAltinda,
            "HareketHiporeaktif" => hamPuan <= 2 ? DuyuMotorNormDurumu.Normal : DuyuMotorNormDurumu.RiskAltinda,
            "HareketHiperreaktif" => hamPuan == 0 ? DuyuMotorNormDurumu.Normal : DuyuMotorNormDurumu.RiskAltinda,
            "DuygusalOlgunluk" => hamPuan <= 2 ? DuyuMotorNormDurumu.Normal : DuyuMotorNormDurumu.RiskAltinda,
            "MotorOlgunluk" => hamPuan <= 3 ? DuyuMotorNormDurumu.Normal : DuyuMotorNormDurumu.RiskAltinda,
            _ => DuyuMotorNormDurumu.Normal
        };
    }

    /// <summary>
    /// Risk seviyesini hesapla
    /// </summary>
    public static DuyuMotorRiskSeviyesi RiskSeviyesiHesapla(
        DuyuMotorNormDurumu regulasyonNorm,
        DuyuMotorNormDurumu dokunmaNorm,
        DuyuMotorNormDurumu hareketHiporeaktifNorm,
        DuyuMotorNormDurumu hareketHiperreaktifNorm,
        DuyuMotorNormDurumu duygusalOlgunlukNorm,
        DuyuMotorNormDurumu motorOlgunlukNorm)
    {
        var riskAlanSayisi = 0;
        
        if (regulasyonNorm == DuyuMotorNormDurumu.RiskAltinda) riskAlanSayisi++;
        if (dokunmaNorm == DuyuMotorNormDurumu.RiskAltinda) riskAlanSayisi++;
        if (hareketHiporeaktifNorm == DuyuMotorNormDurumu.RiskAltinda) riskAlanSayisi++;
        if (hareketHiperreaktifNorm == DuyuMotorNormDurumu.RiskAltinda) riskAlanSayisi++;
        if (duygusalOlgunlukNorm == DuyuMotorNormDurumu.RiskAltinda) riskAlanSayisi++;
        if (motorOlgunlukNorm == DuyuMotorNormDurumu.RiskAltinda) riskAlanSayisi++;

        return riskAlanSayisi switch
        {
            0 => DuyuMotorRiskSeviyesi.Dusuk,
            1 => DuyuMotorRiskSeviyesi.Dusuk,
            2 => DuyuMotorRiskSeviyesi.Orta,
            3 => DuyuMotorRiskSeviyesi.Orta,
            4 => DuyuMotorRiskSeviyesi.Yuksek,
            5 => DuyuMotorRiskSeviyesi.Yuksek,
            6 => DuyuMotorRiskSeviyesi.Kritik,
            _ => DuyuMotorRiskSeviyesi.Dusuk
        };
    }
}
