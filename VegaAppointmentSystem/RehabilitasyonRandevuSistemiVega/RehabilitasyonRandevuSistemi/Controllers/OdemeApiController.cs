using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RehabilitasyonRandevuSistemi.Data;
using RehabilitasyonRandevuSistemi.Models;
using RehabilitasyonRandevuSistemi.Models.ViewModels;
using RehabilitasyonRandevuSistemi.Services;

namespace RehabilitasyonRandevuSistemi.Controllers;

/// <summary>
/// 💳 Ödeme API işlemleri
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin,Yetkili")]
public class OdemeApiController : BaseController
{
    private readonly ApplicationDbContext _context;
    private readonly IBakiyeService _bakiyeService;

    public OdemeApiController(
        ApplicationDbContext context,
        IBakiyeService bakiyeService,
        ILogger<OdemeApiController> logger) : base(logger)
    {
        _context = context;
        _bakiyeService = bakiyeService;
    }

    /// <summary>
    /// 💳 Yeni ödeme oluşturur
    /// </summary>
    [HttpPost("CreateOdeme")]
    public async Task<IActionResult> CreateOdemeAsync([FromBody] OdemeApiRequest request)
    {
        // 🔒 Transaction ile atomik işlem
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            // Çift ödeme kontrolü (aynı randevu için)
            if (request.RandevuId.HasValue)
            {
                var mevcutOdeme = await _context.Odemeler
                    .FirstOrDefaultAsync(o => o.RandevuId == request.RandevuId && o.AktifMi);
                
                if (mevcutOdeme != null)
                {
                    return Json(new { success = false, message = "Bu randevu için zaten ödeme kaydı bulunmaktadır." });
                }
            }

            // Ödeme kaydını oluştur
            var odeme = new Odeme
            {
                DanisanId = request.DanisanId,
                RandevuId = request.RandevuId,
                Tarih = DateTime.Parse(request.Tarih),
                Tutar = request.Tutar,
                Aciklama = request.Aciklama,
                OdemeAlindi = request.Odendi,
                AktifMi = true,
                OlusturmaTarihi = DateTime.Now,
                GuncellenmeTarihi = DateTime.Now
            };

            _context.Odemeler.Add(odeme);
            await _context.SaveChangesAsync();

            // 💰 Ödeme alındıysa randevu durumunu güncelle
            if (request.Odendi && request.RandevuId.HasValue)
            {
                var randevu = await _context.Randevular.FindAsync(request.RandevuId.Value);
                if (randevu != null)
                {
                    randevu.OdemeAlindi = true;
                    randevu.GuncellenmeTarihi = DateTime.Now;
                    await _context.SaveChangesAsync();
                }
            }

            // Bakiye güncelle
            await _bakiyeService.UpdateDanisanBakiyeAsync(request.DanisanId);

            // Transaction commit
            await transaction.CommitAsync();

            Logger.LogInformation("Ödeme başarıyla kaydedildi. Ödeme ID: {OdemeId}, Danışan ID: {DanisanId}, Randevu ID: {RandevuId}", 
                odeme.Id, request.DanisanId, request.RandevuId);

            return Json(new { success = true, message = "Ödeme başarıyla kaydedildi.", odemeId = odeme.Id });
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            Logger.LogError(ex, "Ödeme oluşturulurken hata oluştu");
            return Json(new { success = false, message = "Hata oluştu: " + ex.Message });
        }
    }
}

/// <summary>
/// 💳 Ödeme API request modeli
/// </summary>
public class OdemeApiRequest
{
    public int DanisanId { get; set; }
    public int? RandevuId { get; set; }
    public string Tarih { get; set; } = string.Empty;
    public decimal Tutar { get; set; }
    public string? Aciklama { get; set; }
    public bool Odendi { get; set; } = true;
} 