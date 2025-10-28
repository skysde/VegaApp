namespace RehabilitasyonRandevuSistemi.Models.Common;

/// <summary>
/// 🔍 Benzersizlik kontrol sonucu modeli
/// </summary>
public class BenzersizlikKontrolSonucu
{
    /// <summary>
    /// Kontrol başarılı mı?
    /// </summary>
    public bool Basarili { get; set; }

    /// <summary>
    /// Hata mesajları
    /// </summary>
    public List<string> Hatalar { get; set; } = new();

    /// <summary>
    /// Uyarı mesajları
    /// </summary>
    public List<string> Uyarilar { get; set; } = new();

    /// <summary>
    /// Bilgi mesajları
    /// </summary>
    public List<string> Bilgiler { get; set; } = new();

    /// <summary>
    /// Toplam hata sayısı
    /// </summary>
    public int HataSayisi => Hatalar.Count;

    /// <summary>
    /// Toplam uyarı sayısı
    /// </summary>
    public int UyariSayisi => Uyarilar.Count;

    /// <summary>
    /// Toplam bilgi sayısı
    /// </summary>
    public int BilgiSayisi => Bilgiler.Count;

    /// <summary>
    /// Hata var mı?
    /// </summary>
    public bool HataVar => Hatalar.Any();

    /// <summary>
    /// Uyarı var mı?
    /// </summary>
    public bool UyariVar => Uyarilar.Any();

    /// <summary>
    /// Bilgi var mı?
    /// </summary>
    public bool BilgiVar => Bilgiler.Any();

    /// <summary>
    /// Tüm mesajları birleştir
    /// </summary>
    public string TumMesajlar => string.Join("; ", Hatalar.Concat(Uyarilar).Concat(Bilgiler));

    /// <summary>
    /// Hata mesajlarını birleştir
    /// </summary>
    public string HataMesajlari => string.Join("; ", Hatalar);

    /// <summary>
    /// Uyarı mesajlarını birleştir
    /// </summary>
    public string UyariMesajlari => string.Join("; ", Uyarilar);

    /// <summary>
    /// Bilgi mesajlarını birleştir
    /// </summary>
    public string BilgiMesajlari => string.Join("; ", Bilgiler);

    /// <summary>
    /// Hata ekle
    /// </summary>
    public void HataEkle(string hata)
    {
        if (!string.IsNullOrWhiteSpace(hata))
        {
            Hatalar.Add(hata);
            Basarili = false;
        }
    }

    /// <summary>
    /// Uyarı ekle
    /// </summary>
    public void UyariEkle(string uyari)
    {
        if (!string.IsNullOrWhiteSpace(uyari))
        {
            Uyarilar.Add(uyari);
        }
    }

    /// <summary>
    /// Bilgi ekle
    /// </summary>
    public void BilgiEkle(string bilgi)
    {
        if (!string.IsNullOrWhiteSpace(bilgi))
        {
            Bilgiler.Add(bilgi);
        }
    }

    /// <summary>
    /// Başka bir sonucu bu sonuca birleştir
    /// </summary>
    public void Birlestir(BenzersizlikKontrolSonucu diger)
    {
        if (diger == null) return;

        Hatalar.AddRange(diger.Hatalar);
        Uyarilar.AddRange(diger.Uyarilar);
        Bilgiler.AddRange(diger.Bilgiler);

        if (diger.Hatalar.Any())
        {
            Basarili = false;
        }
    }

    /// <summary>
    /// Sonucu temizle
    /// </summary>
    public void Temizle()
    {
        Hatalar.Clear();
        Uyarilar.Clear();
        Bilgiler.Clear();
        Basarili = true;
    }
}
