using System.ComponentModel.DataAnnotations;

namespace RehabilitasyonRandevuSistemi.Models.Enums;

/// <summary>
/// 🔔 Bildirim türleri - Sistem genelinde kullanılan bildirim kategorileri
/// </summary>
public enum BildirimTipi
{
    [Display(Name = "Devamsızlık")]
    Devamsizlik = 1,
    
    [Display(Name = "Randevu")]
    Randevu = 2,
    
    [Display(Name = "Ödeme")]
    Odeme = 3,
    
    [Display(Name = "İzin")]
    Izin = 4,
    
    [Display(Name = "Sistem")]
    Sistem = 5,
    
    [Display(Name = "Terapist")]
    Terapist = 6,
    
    [Display(Name = "Danışan")]
    Danisan = 7,
    
    [Display(Name = "Personel")]
    Personel = 8
}


/// <summary>
/// 💰 Ödeme bildirim türleri
/// </summary>
public enum OdemeBildirimTipi
{
    [Display(Name = "Ödeme Alındı")]
    OdemeAlindi = 1,
    
    [Display(Name = "Ödeme Gecikmesi")]
    OdemeGecikmesi = 2,
    
    [Display(Name = "Ödeme İptali")]
    OdemeIptali = 3
}

/// <summary>
/// 📅 İzin bildirim türleri
/// </summary>
public enum IzinBildirimTipi
{
    [Display(Name = "İzin Oluşturuldu")]
    IzinOlusturuldu = 1,
    
    [Display(Name = "İzin Onaylandı")]
    IzinOnaylandi = 2,
    
    [Display(Name = "İzin Reddedildi")]
    IzinReddedildi = 3,
    
    [Display(Name = "İzin İptal Edildi")]
    IzinIptalEdildi = 4
}

/// <summary>
/// ⚡ Bildirim öncelik seviyeleri
/// </summary>
public enum BildirimOnceligi
{
    [Display(Name = "Düşük")]
    Dusuk = 1,
    
    [Display(Name = "Normal")]
    Normal = 2,
    
    [Display(Name = "Yüksek")]
    Yuksek = 3,
    
    [Display(Name = "Kritik")]
    Kritik = 4
}
