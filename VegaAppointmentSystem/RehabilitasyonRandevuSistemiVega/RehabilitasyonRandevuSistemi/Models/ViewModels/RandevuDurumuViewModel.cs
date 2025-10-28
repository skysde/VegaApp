using System.ComponentModel.DataAnnotations;

namespace RehabilitasyonRandevuSistemi.Models.ViewModels
{
    public class RandevuDurumuViewModel : BaseViewModel
    {

        [Required(ErrorMessage = "Durum adı zorunludur.")]
        [StringLength(50, ErrorMessage = "Durum adı en fazla 50 karakter olabilir.")]
        [Display(Name = "Durum Adı")]
        public string Ad { get; set; } = string.Empty;

        [StringLength(200, ErrorMessage = "Açıklama en fazla 200 karakter olabilir.")]
        [Display(Name = "Açıklama")]
        public string? Aciklama { get; set; }

        [Display(Name = "Renk")]
        public string? Renk { get; set; } = "#6c757d";

        [Display(Name = "Sıralama")]
        public int Siralama { get; set; } = 0;

        [Display(Name = "Aktif")]
        public bool Aktif { get; set; } = true;

        [Display(Name = "Oluşturulma Tarihi")]
        public DateTime OlusturulmaTarihi { get; set; } = DateTime.Now;

        [Display(Name = "Güncellenme Tarihi")]
        public new DateTime? GuncellenmeTarihi { get; set; }

        // Navigation properties
        public virtual ICollection<RandevuViewModel> Randevular { get; set; } = new List<RandevuViewModel>();
    }
} 