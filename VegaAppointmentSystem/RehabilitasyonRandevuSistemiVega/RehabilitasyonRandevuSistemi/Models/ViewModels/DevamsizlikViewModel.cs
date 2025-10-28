using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using RehabilitasyonRandevuSistemi.Models.Enums;

namespace RehabilitasyonRandevuSistemi.Models.ViewModels;

/// <summary>
/// 📅 Devamsızlık kaydı için ViewModel - Tüm tipler için ortak
/// </summary>
public class DevamsizlikViewModel
{
    /// <summary>
    /// Kayıt ID'si (Update için)
    /// </summary>
    public int? Id { get; set; }

    /// <summary>
    /// Devamsızlık tipi (danisan, terapist, personel)
    /// </summary>
    [Required(ErrorMessage = "Devamsızlık tipi seçilmelidir.")]
    [Display(Name = "Tip")]
    public DevamsizlikTipi Tip { get; set; } = DevamsizlikTipi.Danisan;

    /// <summary>
    /// İlgili kişi ID'si (DanisanId, TerapistId, PersonelId)
    /// </summary>
    [Required(ErrorMessage = "Kişi seçilmelidir.")]
    [Range(1, int.MaxValue, ErrorMessage = "Geçerli bir kişi seçiniz.")]
    [Display(Name = "Kişi")]
    public int EntityId { get; set; }

    /// <summary>
    /// Kişi adı (display için)
    /// </summary>
    [Display(Name = "Kişi Adı")]
    public string EntityAdi { get; set; } = string.Empty;

    /// <summary>
    /// Devamsızlık tarihi
    /// </summary>
    [Required(ErrorMessage = "Devamsızlık tarihi girilmelidir.")]
    [DataType(DataType.Date)]
    [Display(Name = "Devamsızlık Tarihi")]
    public DateTime Tarih { get; set; } = DateTime.Today;

    /// <summary>
    /// Devamsızlık türü
    /// </summary>
    [Required(ErrorMessage = "Devamsızlık türü seçilmelidir.")]
    [Display(Name = "Devamsızlık Türü")]
    public DevamsizlikTuru DevamsizlikTuru { get; set; }

    /// <summary>
    /// Açıklama
    /// </summary>
    [StringLength(500, ErrorMessage = "Açıklama en fazla 500 karakter olabilir.")]
    [Display(Name = "Açıklama")]
    public string? Aciklama { get; set; }

    /// <summary>
    /// Mazeretli mi?
    /// </summary>
    [Display(Name = "Mazeretli mi?")]
    public bool MazeretliMi { get; set; } = false;

    /// <summary>
    /// Not
    /// </summary>
    [StringLength(500, ErrorMessage = "Not en fazla 500 karakter olabilir.")]
    [Display(Name = "Not")]
    public string? Not { get; set; }

    /// <summary>
    /// Oluşturma tarihi (readonly)
    /// </summary>
    [Display(Name = "Oluşturma Tarihi")]
    public DateTime? OlusturmaTarihi { get; set; }

    /// <summary>
    /// Güncelleme tarihi (readonly)
    /// </summary>
    [Display(Name = "Güncelleme Tarihi")]
    public DateTime? GuncellenmeTarihi { get; set; }

    /// <summary>
    /// Devamsızlık türü seçenekleri (dropdown için)
    /// </summary>
    [NotMapped]
    public List<DevamsizlikTuru> DevamsizlikTuruSecenekleri => 
        Enum.GetValues<DevamsizlikTuru>().ToList();

    /// <summary>
    /// Tip seçenekleri (dropdown için)
    /// </summary>
    [NotMapped]
    public List<DevamsizlikTipi> TipSecenekleri => DevamsizlikTipiExtensions.GetAll().ToList();

    /// <summary>
    /// Güncelleme modu mu?
    /// </summary>
    [NotMapped]
    public bool IsUpdate => Id.HasValue && Id.Value > 0;

    /// <summary>
    /// Yeni kayıt modu mu?
    /// </summary>
    [NotMapped]
    public bool IsCreate => !IsUpdate;
}
