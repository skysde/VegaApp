using System.ComponentModel.DataAnnotations;

namespace RehabilitasyonRandevuSistemi.Models.ViewModels;

/// <summary>
/// 📅 Haftalık takvim ViewModel
/// </summary>
public class HaftalikTakvimViewModel
{
    public DateTime HaftaBaslangici { get; set; }
    public DateTime HaftaBitisi { get; set; }
    public List<GunlukTakvimViewModel> HaftalikGunler { get; set; } = new();
    public int ToplamRandevuSayisi { get; set; }
    public decimal ToplamGelir { get; set; }
    public DateTime OncekiHafta { get; set; }
    public DateTime SonrakiHafta { get; set; }
    
    // Haftalık istatistikler
    public int OrtalamaGunlukRandevu => ToplamRandevuSayisi / 7;
    public decimal OrtalamaGunlukGelir => ToplamGelir / 7;
    public int EnYogunGun => HaftalikGunler.Max(g => g.TerapistProgramlari.Sum(tp => tp.ToplamRandevuSayisi));
    public int EnAzYogunGun => HaftalikGunler.Min(g => g.TerapistProgramlari.Sum(tp => tp.ToplamRandevuSayisi));
}


/// <summary>
/// 📅 Takvim görünüm seçenekleri
/// </summary>
public class TakvimGorunumSecenekleri
{
    public string AktifGorunum { get; set; } = "Gunluk"; // Gunluk, Haftalik
    public bool TerapistFiltresiAktif { get; set; } = false;
    public int? SeciliTerapistId { get; set; }
    public bool DanisanFiltresiAktif { get; set; } = false;
    public int? SeciliDanisanId { get; set; }
    public bool SeansTipiFiltresiAktif { get; set; } = false;
    public int? SeciliSeansTipiId { get; set; }
    public bool DurumFiltresiAktif { get; set; } = false;
    public int? SeciliDurumId { get; set; }
    public DateTime? BaslangicTarihi { get; set; }
    public DateTime? BitisTarihi { get; set; }
    
    // Görünüm ayarları
    public bool SaatGosterimi { get; set; } = true;
    public bool FiyatGosterimi { get; set; } = true;
    public bool NotGosterimi { get; set; } = false;
    public bool DurumGosterimi { get; set; } = true;
    public string RenkTemasi { get; set; } = "Varsayilan"; // Varsayilan, Karanlik, Renkli
    public int SaatAraligi { get; set; } = 60; // 30, 60, 90, 120 dakika
}

/// <summary>
/// 📅 Takvim navigasyon ViewModel
/// </summary>
public class TakvimNavigasyonViewModel
{
    public DateTime MevcutTarih { get; set; }
    public string GörünümTipi { get; set; } = "Gunluk";
    public DateTime? OncekiTarih { get; set; }
    public DateTime? SonrakiTarih { get; set; }
    public string TarihEtiketi { get; set; } = string.Empty;
    public bool BugunButonuAktif { get; set; } = true;
    public bool OncekiButonuAktif { get; set; } = true;
    public bool SonrakiButonuAktif { get; set; } = true;
    
    // Navigasyon URL'leri
    public string OncekiUrl { get; set; } = string.Empty;
    public string SonrakiUrl { get; set; } = string.Empty;
    public string BugunUrl { get; set; } = string.Empty;
    
    // Görünüm değiştirme URL'leri
    public string GunlukUrl { get; set; } = string.Empty;
    public string HaftalikUrl { get; set; } = string.Empty;
    public string AylikUrl { get; set; } = string.Empty;
} 