using System.ComponentModel.DataAnnotations;

namespace RehabilitasyonRandevuSistemi.Models.Enums;

/// <summary>
/// 🚪 Ayrılma nedeni kategorileri
/// </summary>
public enum AyrilmaNedeni
{
    [Display(Name = "Kendi İsteği")]
    KendiIstegi = 1,

    [Display(Name = "İşveren Kararı")]
    IsverenKarari = 2,

    [Display(Name = "Sağlık Nedenleri")]
    SaglikNedenleri = 3,

    [Display(Name = "Taşınma/Relokasyon")]
    TasinmaRelokasyon = 4,

    [Display(Name = "Memnuniyetsizlik/Şikayet")]
    MemnuniyetsizlikSikayet = 5,

    [Display(Name = "Mali Nedenler")]
    MaliNedenler = 6,

    [Display(Name = "Diğer Kuruma Tercih")]
    DigerKurumaTercih = 7,

    [Display(Name = "Diğer")]
    Diger = 8
}
