namespace RehabilitasyonRandevuSistemi.Models.ViewModels;

/// <summary>
/// 💰 Cari hesap detay raporu için ViewModel
/// </summary>
public class CariHesapDetayRaporuViewModel
{
    public int DanisanId { get; set; }
    public string DanisanAdi { get; set; } = string.Empty;
    public string Telefon { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public decimal MevcutBakiye { get; set; }
    public decimal ToplamAlacak { get; set; }
    public decimal ToplamBorc { get; set; }
    public decimal NetBakiye { get; set; }
    public DateTime SonOdemeTarihi { get; set; }
    public DateTime SonRandevuTarihi { get; set; }
    public int ToplamRandevuSayisi { get; set; }
    public int TamamlananRandevuSayisi { get; set; }
    public int IptalRandevuSayisi { get; set; }
    public decimal ToplamOdeme { get; set; }
    public decimal OrtalamaOdeme { get; set; }
    public List<CariHesapHareketViewModel> Hareketler { get; set; } = new();
    public List<CariHesapYaslandirmaViewModel> Yaslandirma { get; set; } = new();
}

/// <summary>
/// 💰 Cari hesap hareket detayı
/// </summary>
public class CariHesapHareketViewModel
{
    public DateTime Tarih { get; set; }
    public string HareketTuru { get; set; } = string.Empty; // "Randevu", "Ödeme", "İade", vb.
    public string Aciklama { get; set; } = string.Empty;
    public decimal Alacak { get; set; }
    public decimal Borc { get; set; }
    public decimal Bakiye { get; set; }
    public string Referans { get; set; } = string.Empty; // Randevu ID, Ödeme ID, vb.
}

/// <summary>
/// 💰 Cari hesap yaşlandırma analizi
/// </summary>
public class CariHesapYaslandirmaViewModel
{
    public string YaslandirmaGrubu { get; set; } = string.Empty; // "0-30 Gün", "31-60 Gün", "61-90 Gün", "90+ Gün"
    public decimal Tutar { get; set; }
    public int HareketSayisi { get; set; }
    public decimal Yuzde { get; set; }
}

/// <summary>
/// 💰 Cari hesap özet raporu
/// </summary>
public class CariHesapOzetRaporuViewModel
{
    public DateTime RaporTarihi { get; set; }
    public int ToplamDanisanSayisi { get; set; }
    public decimal ToplamBakiye { get; set; }
    public decimal ToplamAlacak { get; set; }
    public decimal ToplamBorc { get; set; }
    public decimal NetBakiye { get; set; }
    public int PozitifBakiyeDanisanSayisi { get; set; }
    public int NegatifBakiyeDanisanSayisi { get; set; }
    public int SifirBakiyeDanisanSayisi { get; set; }
    public decimal OrtalamaBakiye { get; set; }
    public decimal EnYuksekBakiye { get; set; }
    public decimal EnDusukBakiye { get; set; }
    public List<CariHesapYaslandirmaViewModel> YaslandirmaAnalizi { get; set; } = new();
    public List<CariHesapTrendViewModel> TrendAnalizi { get; set; } = new();
}

/// <summary>
/// 💰 Cari hesap trend analizi
/// </summary>
public class CariHesapTrendViewModel
{
    public DateTime Tarih { get; set; }
    public decimal ToplamBakiye { get; set; }
    public decimal ToplamAlacak { get; set; }
    public decimal ToplamBorc { get; set; }
    public int HareketSayisi { get; set; }
}
