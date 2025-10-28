using RehabilitasyonRandevuSistemi.Models.Enums;

namespace RehabilitasyonRandevuSistemi.Models.ViewModels;

/// <summary>
/// ⚡ Hızlı randevu ekleme request modeli - Senior Developer Optimized
/// </summary>
public class HizliRandevuRequest
{
    public int DanisanId { get; set; }
    public int TerapistId { get; set; }
    public int UzmanlikAlaniKategorisiId { get; set; } = 1;
    public DateTime Baslangic { get; set; }
    public DateTime Bitis { get; set; }
    public decimal? Ucret { get; set; }
    public bool OdemeAlindi { get; set; } = false;
    // Sekreter ön-kayıt notu (randevu oluştururken girilen not)
    public string? Not { get; set; }
    public int RandevuDurumuId { get; set; } = 1; // Varsayılan: Planlandı
    
    // 👥 Grup seansı özellikleri
    public bool GrupSeansiMi { get; set; } = false;
    public List<int> DanisanIdleri { get; set; } = new List<int>();
    public int? MaksimumKatilimci { get; set; }
    public int SureDakika { get; set; } = 40;
    
    // 🔁 Tekrarlayan randevu özellikleri
    public bool TekrarlayanMi { get; set; } = false;
    public int TekrarPeriyodu { get; set; } = 1; // 1=Haftalık, 2=2HaftadaBir, 3=Aylık
    public int TekrarSayisi { get; set; } = 1;
    
    // 🏷️ Randevu Türü Alanları
    public bool DegerlendirmeMi { get; set; } = false;
    public int RandevuTuru { get; set; } = 1; // 1=Değerlendirme, 2=DevamlıTakip
    
    // Geriye uyumluluk için eski alanlar (kullanılmıyor)
    public string Tarih { get; set; } = string.Empty;
    public string Saat { get; set; } = string.Empty;
    public string? IptalNedeni { get; set; }
    public List<DanisanUcretModel> DanisanUcretleri { get; set; } = new List<DanisanUcretModel>();
}

/// <summary>
/// 👤 Danışan ücret modeli (grup randevuları için)
/// </summary>
public class DanisanUcretModel
{
    public int DanisanId { get; set; }
    public decimal Ucret { get; set; }
    public bool OdemeAlindi { get; set; } = false;
}

/// <summary>
/// 🔁 Gelecekteki tekrarlayan randevuları iptal etme request modeli
/// </summary>
public class CancelFutureTekrarlayanRequest
{
    public string IptalNedeni { get; set; } = string.Empty;
}

/// <summary>
/// 🎯 Randevu taşıma request modeli
/// </summary>
public class MoveRandevuRequest
{
    public int RandevuId { get; set; }
    public DateTime YeniBaslangic { get; set; }
    public DateTime YeniBitis { get; set; }
}

/// <summary>
/// 🔄 Randevu süre güncelleme request modeli
/// </summary>
public class UpdateRandevuSureRequest
{
    public int RandevuId { get; set; }
    public int YeniSureDakika { get; set; }
}

/// <summary>
/// 🔍 Çakışma kontrolü request modeli
/// </summary>
public class CheckCakismaRequest
{
    public int TerapistId { get; set; }
    public DateTime Baslangic { get; set; }
    public DateTime Bitis { get; set; }
    public int? RandevuId { get; set; } // Opsiyonel: Güncelleme sırasında mevcut randevuyu hariç tutmak için
}

/// <summary>
/// 🎯 Unified Randevu Durumu Kontrolü Request Modeli
/// </summary>
public class RandevuDurumuRequest
{
    public int TerapistId { get; set; }
    public DateTime Baslangic { get; set; }
    public DateTime Bitis { get; set; }
    public string ActiveTab { get; set; } = "bireysel"; // "bireysel" veya "grup"
    public int? RandevuId { get; set; } // Opsiyonel: Güncelleme sırasında mevcut randevuyu hariç tutmak için
}

/// <summary>
/// 🚫 Randevu iptal request modeli
/// </summary>
public class IptalRandevuRequest
{
    public int RandevuId { get; set; }
    public string Durum { get; set; } = string.Empty; // "Gelmedi", "İptal", "Geldi"
    public string? Not { get; set; }
    public string? YeniTarih { get; set; }
    public string? YeniSaat { get; set; }
    
    // Devamsızlık kaydı için yeni alanlar
    public string? MazeretTuru { get; set; } // "Hastalik", "KisiselNeden", vb.
    public string? MazeretAciklama { get; set; }
    public bool MazeretliMi { get; set; } = false;
}

/// <summary>
/// 📝 Seans raporu request modeli
/// </summary>
public class SeansRaporuRequest
{
    public int RandevuId { get; set; }
    public string Rapor { get; set; } = string.Empty;
    public string Hedefler { get; set; } = string.Empty;
    public string İlerleme { get; set; } = string.Empty;
    public string SonrakiPlan { get; set; } = string.Empty;
    public List<string> Etiketler { get; set; } = new List<string>();
}

/// <summary>
/// 💰 Grup ücret önerisi request modeli
/// </summary>
public class GrupUcretOneriRequest
{
    public string UzmanlikAlani { get; set; } = string.Empty;
    public List<int> DanisanIdleri { get; set; } = new List<int>();
}

/// <summary>
/// ⚡ Hızlı durum güncelleme request modeli
/// </summary>
public class HizliDurumGuncelleRequest
{
    public int RandevuId { get; set; }
    public RandevuDurumu YeniDurum { get; set; }
    public string? Not { get; set; }
}

/// <summary>
/// 👥 Grup katılımcı durum güncelleme request modeli
/// </summary>
public class GrupKatilimciDurumGuncelleRequest
{
    public int KatilimciId { get; set; }
    public RandevuDurumu YeniDurum { get; set; }
    public string? Not { get; set; }
} 