namespace RehabilitasyonRandevuSistemi.Models.ViewModels;

/// <summary>
/// 📋 Rapor şablonu için ViewModel
/// </summary>
public class RaporSablonuViewModel
{
    public int Id { get; set; }
    public string Ad { get; set; } = string.Empty;
    public string Aciklama { get; set; } = string.Empty;
    public string SablonIcerik { get; set; } = string.Empty;
    public string RaporTipi { get; set; } = string.Empty;
    public bool VarsayilanMi { get; set; }
    public bool AktifMi { get; set; }
    public DateTime OlusturmaTarihi { get; set; }
    public string OlusturanKullaniciAdi { get; set; } = string.Empty;
    public DateTime? GuncellenmeTarihi { get; set; }
    public string? GuncelleyenKullaniciAdi { get; set; }
}
