namespace RehabilitasyonRandevuSistemi.Models;

/// <summary>
/// 📋 Rapor şablonu modeli
/// </summary>
public class RaporSablonu
{
    public int Id { get; set; }
    public string Ad { get; set; } = string.Empty;
    public string Aciklama { get; set; } = string.Empty;
    public string SablonIcerik { get; set; } = string.Empty; // JSON formatında şablon içeriği
    public string RaporTipi { get; set; } = string.Empty; // "GelisimRaporu", "DeğerlendirmeRaporu", vb.
    public bool VarsayilanMi { get; set; }
    public bool AktifMi { get; set; }
    public DateTime OlusturmaTarihi { get; set; }
    public int OlusturanKullaniciId { get; set; }
    public DateTime? GuncellenmeTarihi { get; set; }
    public int? GuncelleyenKullaniciId { get; set; }

    // Navigation properties
    public virtual Kullanici OlusturanKullanici { get; set; } = null!;
    public virtual Kullanici? GuncelleyenKullanici { get; set; }
}
