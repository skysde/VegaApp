using System.ComponentModel.DataAnnotations;

namespace RehabilitasyonRandevuSistemi.Models
{
    /// <summary>
    /// Test sonuçları modeli - Danışanların test sonuçlarını saklar
    /// </summary>
    public class TestSonucu
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "Danışan seçimi gereklidir")]
        public int DanisanId { get; set; }
        
        [Required(ErrorMessage = "Test seçimi gereklidir")]
        public int TestId { get; set; }
        
        [Required(ErrorMessage = "Test tarihi gereklidir")]
        public DateTime TestTarihi { get; set; }
        
        [Required(ErrorMessage = "Test adı gereklidir")]
        [StringLength(200, ErrorMessage = "Test adı en fazla 200 karakter olabilir")]
        public string TestAdi { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Test sonucu gereklidir")]
        public string SonucJson { get; set; } = string.Empty;
        
        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;
        
        // Navigation properties
        public virtual Danisan Danisan { get; set; } = null!;
        public virtual Test Test { get; set; } = null!;
    }
}
