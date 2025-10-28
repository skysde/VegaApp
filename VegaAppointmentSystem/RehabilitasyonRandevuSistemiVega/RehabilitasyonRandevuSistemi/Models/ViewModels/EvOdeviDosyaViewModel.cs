using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RehabilitasyonRandevuSistemi.Models.ViewModels
{
    /// <summary>
    /// Ev ödevi dosyası ViewModel
    /// </summary>
    public class EvOdeviDosyaViewModel
    {
        public int Id { get; set; }

        [Display(Name = "Ev Ödevi")]
        public int EvOdeviId { get; set; }

        [Required(ErrorMessage = "Dosya adı girilmelidir.")]
        [MaxLength(255, ErrorMessage = "Dosya adı en fazla 255 karakter olabilir.")]
        [Display(Name = "Dosya Adı")]
        public string DosyaAdi { get; set; } = string.Empty;

        [Required(ErrorMessage = "Dosya yolu girilmelidir.")]
        [MaxLength(500, ErrorMessage = "Dosya yolu en fazla 500 karakter olabilir.")]
        [Display(Name = "Dosya Yolu")]
        public string DosyaYolu { get; set; } = string.Empty;

        [MaxLength(100, ErrorMessage = "Dosya türü en fazla 100 karakter olabilir.")]
        [Display(Name = "Dosya Türü")]
        public string? DosyaTuru { get; set; }

        [Display(Name = "Dosya Boyutu (Byte)")]
        public long? DosyaBoyutu { get; set; }

        [MaxLength(100, ErrorMessage = "Content Type en fazla 100 karakter olabilir.")]
        [Display(Name = "Content Type")]
        public string? ContentType { get; set; }

        [MaxLength(500, ErrorMessage = "Dosya açıklaması en fazla 500 karakter olabilir.")]
        [Display(Name = "Dosya Açıklaması")]
        public string? Aciklama { get; set; }

        [Display(Name = "Oluşturma Tarihi")]
        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        [Display(Name = "Güncellenme Tarihi")]
        public DateTime? GuncellenmeTarihi { get; set; }

        [Display(Name = "Oluşturan Kullanıcı")]
        public int OlusturanKullaniciId { get; set; }

        [Display(Name = "Güncelleyen Kullanıcı")]
        public int? GuncelleyenKullaniciId { get; set; }

        [Display(Name = "Aktif mi?")]
        public bool AktifMi { get; set; } = true;

        // NotMapped property'ler
        [NotMapped]
        public string DosyaIcon
        {
            get
            {
                if (string.IsNullOrEmpty(DosyaTuru)) return "fas fa-file";
                
                return DosyaTuru.ToLower() switch
                {
                    ".pdf" => "fas fa-file-pdf text-danger",
                    ".doc" or ".docx" => "fas fa-file-word text-primary",
                    ".xls" or ".xlsx" => "fas fa-file-excel text-success",
                    ".ppt" or ".pptx" => "fas fa-file-powerpoint text-warning",
                    ".jpg" or ".jpeg" or ".png" or ".gif" or ".bmp" => "fas fa-file-image text-info",
                    ".mp4" or ".avi" or ".mov" or ".wmv" => "fas fa-file-video text-secondary",
                    ".mp3" or ".wav" or ".ogg" => "fas fa-file-audio text-dark",
                    ".zip" or ".rar" or ".7z" => "fas fa-file-archive text-warning",
                    ".txt" => "fas fa-file-alt text-muted",
                    _ => "fas fa-file text-muted"
                };
            }
        }

        [NotMapped]
        public string DosyaBoyutuFormatli
        {
            get
            {
                if (!DosyaBoyutu.HasValue) return "Bilinmiyor";
                
                var bytes = DosyaBoyutu.Value;
                string[] sizes = { "B", "KB", "MB", "GB" };
                double len = bytes;
                int order = 0;
                
                while (len >= 1024 && order < sizes.Length - 1)
                {
                    order++;
                    len = len / 1024;
                }
                
                return $"{len:0.##} {sizes[order]}";
            }
        }

        [NotMapped]
        public bool DosyaVarMi => !string.IsNullOrEmpty(DosyaYolu) && !string.IsNullOrEmpty(DosyaAdi);
    }
}
