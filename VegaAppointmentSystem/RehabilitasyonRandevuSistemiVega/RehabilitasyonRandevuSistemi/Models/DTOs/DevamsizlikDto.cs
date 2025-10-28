using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using RehabilitasyonRandevuSistemi.Models.Enums;

namespace RehabilitasyonRandevuSistemi.Models.DTOs;

/// <summary>
/// 📊 Devamsızlık DTO - Strongly-typed data transfer object
/// </summary>
public class DevamsizlikDto
{
    /// <summary>
    /// Kayıt ID'si
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Devamsızlık tipi
    /// </summary>
    public DevamsizlikTipi Tip { get; set; }

    /// <summary>
    /// İlgili kişi ID'si
    /// </summary>
    public int EntityId { get; set; }

    /// <summary>
    /// Kişi adı
    /// </summary>
    public string EntityAdi { get; set; } = string.Empty;

    /// <summary>
    /// Devamsızlık tarihi
    /// </summary>
    public DateTime Tarih { get; set; }

    /// <summary>
    /// Devamsızlık türü
    /// </summary>
    public DevamsizlikTuru DevamsizlikTuru { get; set; }

    /// <summary>
    /// Açıklama
    /// </summary>
    public string? Aciklama { get; set; }

    /// <summary>
    /// Mazeretli mi?
    /// </summary>
    public bool MazeretliMi { get; set; }

    /// <summary>
    /// Not
    /// </summary>
    public string? Not { get; set; }

    /// <summary>
    /// Oluşturma tarihi
    /// </summary>
    public DateTime OlusturmaTarihi { get; set; }

    /// <summary>
    /// Güncelleme tarihi
    /// </summary>
    public DateTime? GuncellenmeTarihi { get; set; }

    /// <summary>
    /// Randevu ID'si (eğer randevu kaynaklı ise)
    /// </summary>
    public int? RandevuId { get; set; }

    /// <summary>
    /// Devamsızlık türü görüntüleme adı
    /// </summary>
    [NotMapped]
    public string DevamsizlikTuruAdi => DevamsizlikTuru.ToDisplayString();

    /// <summary>
    /// Devamsızlık türü badge class
    /// </summary>
    [NotMapped]
    public string DevamsizlikTuruBadgeClass => DevamsizlikTuru.GetBadgeClass();

    /// <summary>
    /// Devamsızlık türü icon
    /// </summary>
    [NotMapped]
    public string DevamsizlikTuruIcon => DevamsizlikTuru.GetIcon();

    /// <summary>
    /// Tip badge class
    /// </summary>
    [NotMapped]
    public string TipBadgeClass => Tip.GetBadgeClass();

    /// <summary>
    /// Tip icon
    /// </summary>
    [NotMapped]
    public string TipIcon => Tip.GetIcon();

    /// <summary>
    /// Mazeretli durumu badge class
    /// </summary>
    [NotMapped]
    public string MazeretBadgeClass => MazeretliMi ? "badge bg-success" : "badge bg-danger";

    /// <summary>
    /// Mazeretli durumu text
    /// </summary>
    [NotMapped]
    public string MazeretText => MazeretliMi ? "Mazeretli" : "Mazeretsiz";

    /// <summary>
    /// Kısa açıklama (50 karakter)
    /// </summary>
    [NotMapped]
    public string KisaAciklama => 
        string.IsNullOrEmpty(Aciklama) ? "-" : 
        Aciklama.Length > 50 ? Aciklama.Substring(0, 50) + "..." : Aciklama;

    /// <summary>
    /// Kısa not (30 karakter)
    /// </summary>
    [NotMapped]
    public string KisaNot => 
        string.IsNullOrEmpty(Not) ? "-" : 
        Not.Length > 30 ? Not.Substring(0, 30) + "..." : Not;

    /// <summary>
    /// Gün adı
    /// </summary>
    [NotMapped]
    public string GunAdi => Tarih.ToString("dddd", new System.Globalization.CultureInfo("tr-TR"));

    /// <summary>
    /// Tarih string formatı
    /// </summary>
    [NotMapped]
    public string TarihString => Tarih.ToString("dd.MM.yyyy");

    /// <summary>
    /// Oluşturma tarihi string formatı
    /// </summary>
    [NotMapped]
    public string OlusturmaTarihiString => OlusturmaTarihi.ToString("dd.MM.yyyy HH:mm");

    /// <summary>
    /// Güncelleme tarihi string formatı
    /// </summary>
    [NotMapped]
    public string GuncellenmeTarihiString => GuncellenmeTarihi?.ToString("dd.MM.yyyy HH:mm") ?? "-";
}
