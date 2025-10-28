using RehabilitasyonRandevuSistemi.Models;

namespace RehabilitasyonRandevuSistemi.Models.ViewModels;

/// <summary>
/// 🔍 Danışan detay sayfası için composite ViewModel
/// </summary>
public class DanisanDetayViewModel
{
    /// <summary>
    /// 👤 Danışan bilgileri
    /// </summary>
    public DanisanViewModel Danisan { get; set; } = new();

    /// <summary>
    /// 📅 Randevular
    /// </summary>
    public List<Randevu> Randevular { get; set; } = new();

    /// <summary>
    /// 💰 Ödemeler
    /// </summary>
    public List<Odeme> Odemeler { get; set; } = new();

    /// <summary>
    /// 👥 Grup seansları
    /// </summary>
    public List<Randevu> GrupSeanslari { get; set; } = new();

    /// <summary>
    /// 📊 Randevu sayısı
    /// </summary>
    public int RandevuSayisi => Randevular.Count;

    /// <summary>
    /// 💰 Ödeme sayısı
    /// </summary>
    public int OdemeSayisi => Odemeler.Count;

    /// <summary>
    /// 👥 Grup seansı sayısı
    /// </summary>
    public int GrupSeansSayisi => GrupSeanslari.Count;

    /// <summary>
    /// 📊 Toplam ödeme tutarı
    /// </summary>
    public decimal ToplamOdemeTutari => Odemeler.Sum(o => o.Tutar);

    /// <summary>
    /// 📅 Son randevu tarihi
    /// </summary>
    public DateTime? SonRandevuTarihi => Randevular.OrderByDescending(r => r.Baslangic).FirstOrDefault()?.Baslangic;

    /// <summary>
    /// 📅 Son ödeme tarihi
    /// </summary>
    public DateTime? SonOdemeTarihi => Odemeler.OrderByDescending(o => o.Tarih).FirstOrDefault()?.Tarih;

    /// <summary>
    /// 🎯 Aktif randevu var mı?
    /// </summary>
    public bool AktifRandevuVar => Randevular.Any(r => r.Baslangic > DateTime.Now && r.AktifMi);

    /// <summary>
    /// 💰 Ödenmemiş borç var mı?
    /// </summary>
    public bool OdenmemisBorcVar => Randevular.Any(r => !r.OdemeAlindi && r.Ucret.HasValue && r.AktifMi);

    /// <summary>
    /// 📊 Özet bilgiler
    /// </summary>
    public Dictionary<string, object> OzetBilgiler => new()
    {
        ["RandevuSayisi"] = RandevuSayisi,
        ["OdemeSayisi"] = OdemeSayisi,
        ["GrupSeansSayisi"] = GrupSeansSayisi,
        ["ToplamOdemeTutari"] = ToplamOdemeTutari,
        ["AktifRandevuVar"] = AktifRandevuVar,
        ["OdenmemisBorcVar"] = OdenmemisBorcVar
    };
}