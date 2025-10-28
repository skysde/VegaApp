using RehabilitasyonRandevuSistemi.Models.Enums;

namespace RehabilitasyonRandevuSistemi.Models.ViewModels;

/// <summary>
/// 📊 Devamsızlık grafik verileri için ViewModel
/// </summary>
public class DevamsizlikGrafikViewModel
{
    /// <summary>
    /// Aylık trend verileri
    /// </summary>
    public List<AylikTrendVerisi> AylikTrend { get; set; } = new();

    /// <summary>
    /// Tür dağılımı verileri
    /// </summary>
    public List<TurDagilimVerisi> TurDagilimi { get; set; } = new();

    /// <summary>
    /// Kişi bazlı karşılaştırma verileri
    /// </summary>
    public List<KisiBazliVeri> KisiBazliKarsilastirma { get; set; } = new();

    /// <summary>
    /// Mazeretli/mazeretsiz dağılımı
    /// </summary>
    public List<MazeretDagilimVerisi> MazeretDagilimi { get; set; } = new();

    /// <summary>
    /// Haftalık dağılım
    /// </summary>
    public List<HaftalikDagilimVerisi> HaftalikDagilim { get; set; } = new();
}

/// <summary>
/// 📈 Aylık trend verisi
/// </summary>
public class AylikTrendVerisi
{
    public string Ay { get; set; } = string.Empty;
    public int DanisanDevamsizlik { get; set; }
    public int TerapistDevamsizlik { get; set; }
    public int PersonelDevamsizlik { get; set; }
    public int Toplam { get; set; }
}

/// <summary>
/// 🎯 Tür dağılımı verisi
/// </summary>
public class TurDagilimVerisi
{
    public string Tur { get; set; } = string.Empty;
    public int Sayi { get; set; }
    public double Yuzde { get; set; }
    public string Renk { get; set; } = string.Empty;
}

/// <summary>
/// 👥 Kişi bazlı veri
/// </summary>
public class KisiBazliVeri
{
    public string KisiAdi { get; set; } = string.Empty;
    public int ToplamDevamsizlik { get; set; }
    public int MazeretliDevamsizlik { get; set; }
    public int MazeretsizDevamsizlik { get; set; }
    public double MazeretOrani { get; set; }
}

/// <summary>
/// ✅ Mazeret dağılımı verisi
/// </summary>
public class MazeretDagilimVerisi
{
    public string Kategori { get; set; } = string.Empty;
    public int Sayi { get; set; }
    public double Yuzde { get; set; }
    public string Renk { get; set; } = string.Empty;
}

/// <summary>
/// 📅 Haftalık dağılım verisi
/// </summary>
public class HaftalikDagilimVerisi
{
    public string Gun { get; set; } = string.Empty;
    public int Pazartesi { get; set; }
    public int Sali { get; set; }
    public int Carsamba { get; set; }
    public int Persembe { get; set; }
    public int Cuma { get; set; }
    public int Cumartesi { get; set; }
    public int Pazar { get; set; }
}

/// <summary>
/// 📊 Grafik konfigürasyonu
/// </summary>
public class GrafikKonfigurasyonu
{
    public string Tip { get; set; } = string.Empty;
    public string Baslik { get; set; } = string.Empty;
    public string XAxisBaslik { get; set; } = string.Empty;
    public string YAxisBaslik { get; set; } = string.Empty;
    public bool GostergeVar { get; set; } = true;
    public bool AnimasyonVar { get; set; } = true;
    public List<string> Renkler { get; set; } = new();
}

/// <summary>
/// 📈 Dashboard widget verisi
/// </summary>
public class DashboardWidgetVerisi
{
    public string Baslik { get; set; } = string.Empty;
    public string Deger { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;
    public string Renk { get; set; } = string.Empty;
    public string Trend { get; set; } = string.Empty; // "up", "down", "stable"
    public double TrendYuzde { get; set; }
    public string Aciklama { get; set; } = string.Empty;
}
