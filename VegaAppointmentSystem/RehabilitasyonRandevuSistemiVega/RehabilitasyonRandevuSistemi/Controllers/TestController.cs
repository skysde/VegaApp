using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using RehabilitasyonRandevuSistemi.Models;
using RehabilitasyonRandevuSistemi.Models.ViewModels;
using RehabilitasyonRandevuSistemi.Data;
using System.Text.Json;

namespace RehabilitasyonRandevuSistemi.Controllers
{
    /// <summary>
    /// Test Controller - Değerlendirme testleri için controller
    /// </summary>
    [Authorize]
    public class TestController : BaseController
    {
        private readonly ApplicationDbContext _context;
        
        public TestController(ApplicationDbContext context, ILogger<TestController> logger) : base(logger)
        {
            _context = context;
        }
        
        
        /// <summary>
        /// Danışan bilgilerini getir
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetDanisanInfo(int danisanId)
        {
            var danisan = await _context.Danisanlar.FindAsync(danisanId);
            if (danisan == null)
                return NotFound();
                
            var yasAy = (DateTime.Today - danisan.DogumTarihi).Days / 30;
            var yasYil = yasAy / 12;
            var yasAyKalan = yasAy % 12;
            
            return Json(new
            {
                dogumTarihi = danisan.DogumTarihi.ToString("yyyy-MM-dd"),
                yasAy = yasAy,
                yasYil = $"{yasYil} yıl {yasAyKalan} ay"
            });
        }
        
    }
}