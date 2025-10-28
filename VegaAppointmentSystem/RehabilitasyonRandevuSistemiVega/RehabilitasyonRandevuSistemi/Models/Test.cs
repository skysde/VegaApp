using System.ComponentModel.DataAnnotations;

namespace RehabilitasyonRandevuSistemi.Models
{
    /// <summary>
    /// Test modeli - Farklı değerlendirme testlerini temsil eder
    /// </summary>
    public class Test
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "Test adı gereklidir")]
        [StringLength(200, ErrorMessage = "Test adı en fazla 200 karakter olabilir")]
        public string TestAdi { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Test kodu gereklidir")]
        [StringLength(50, ErrorMessage = "Test kodu en fazla 50 karakter olabilir")]
        public string TestKodu { get; set; } = string.Empty;
        
        [StringLength(500, ErrorMessage = "Açıklama en fazla 500 karakter olabilir")]
        public string? Aciklama { get; set; }
        
        public bool Aktif { get; set; } = true;
        
        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;
        
        // Navigation properties
        public virtual ICollection<TestSonucu> TestSonuclari { get; set; } = new List<TestSonucu>();
    }
}
