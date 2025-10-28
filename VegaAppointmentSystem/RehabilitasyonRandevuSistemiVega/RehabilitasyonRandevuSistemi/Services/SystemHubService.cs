using Microsoft.AspNetCore.SignalR;
using RehabilitasyonRandevuSistemi.Hubs;

namespace RehabilitasyonRandevuSistemi.Services;

/// <summary>
/// 🌐 SystemHub için service implementasyonu
/// </summary>
public class SystemHubService : ISystemHubService
{
    private readonly IHubContext<SystemHub> _hubContext;
    private readonly ILogger<SystemHubService> _logger;

    public SystemHubService(
        IHubContext<SystemHub> hubContext,
        ILogger<SystemHubService> logger)
    {
        _hubContext = hubContext;
        _logger = logger;
    }

    /// <summary>
    /// Sistem güncellemesi bildir
    /// </summary>
    public async Task BroadcastSystemUpdateAsync(string updateType, object data)
    {
        try
        {
            await _hubContext.Clients.All.SendAsync("SystemUpdate", new
            {
                Type = updateType,
                Data = data,
                Timestamp = DateTime.Now
            });
            
            _logger.LogInformation("📢 SystemHub: Sistem güncellemesi bildirildi - Tip: {UpdateType}", updateType);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ SystemHub: Sistem güncellemesi bildirilemedi - Tip: {UpdateType}", updateType);
        }
    }

    /// <summary>
    /// Genel bildirim gönder
    /// </summary>
    public async Task BroadcastNotificationAsync(string title, string message, string type = "info")
    {
        try
        {
            await _hubContext.Clients.All.SendAsync("Notification", new
            {
                Title = title,
                Message = message,
                Type = type,
                Timestamp = DateTime.Now
            });
            
            _logger.LogInformation("📢 SystemHub: Bildirim gönderildi - {Title}: {Message}", title, message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ SystemHub: Bildirim gönderilemedi - {Title}", title);
        }
    }

    /// <summary>
    /// Role-based bildirim gönder
    /// </summary>
    public async Task BroadcastToRoleAsync(string role, string eventType, object data)
    {
        try
        {
            await _hubContext.Clients.Group($"Role_{role}").SendAsync("RoleUpdate", new
            {
                Role = role,
                EventType = eventType,
                Data = data,
                Timestamp = DateTime.Now
            });
            
            _logger.LogInformation("📢 SystemHub: Role-based bildirim gönderildi - Rol: {Role}, Event: {EventType}", role, eventType);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ SystemHub: Role-based bildirim gönderilemedi - Rol: {Role}", role);
        }
    }

    /// <summary>
    /// Kullanıcıya özel bildirim gönder
    /// </summary>
    public async Task BroadcastToUserAsync(int userId, string eventType, object data)
    {
        try
        {
            await _hubContext.Clients.Group($"User_{userId}").SendAsync("UserUpdate", new
            {
                UserId = userId,
                EventType = eventType,
                Data = data,
                Timestamp = DateTime.Now
            });
            
            _logger.LogInformation("📢 SystemHub: Kullanıcı bildirimi gönderildi - UserId: {UserId}, Event: {EventType}", userId, eventType);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ SystemHub: Kullanıcı bildirimi gönderilemedi - UserId: {UserId}", userId);
        }
    }

    /// <summary>
    /// Danışan olayı bildir
    /// </summary>
    public async Task BroadcastDanisanEventAsync(string eventType, int danisanId, object data)
    {
        try
        {
            await _hubContext.Clients.All.SendAsync("DanisanEvent", new
            {
                EventType = eventType,
                DanisanId = danisanId,
                Data = data,
                Timestamp = DateTime.Now
            });
            
            _logger.LogInformation("📢 SystemHub: Danışan olayı - {EventType}, ID: {DanisanId}", eventType, danisanId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ SystemHub: Danışan olayı bildirilemedi - {EventType}, ID: {DanisanId}", eventType, danisanId);
        }
    }

    /// <summary>
    /// Terapist olayı bildir
    /// </summary>
    public async Task BroadcastTerapistEventAsync(string eventType, int terapistId, object data)
    {
        try
        {
            await _hubContext.Clients.All.SendAsync("TerapistEvent", new
            {
                EventType = eventType,
                TerapistId = terapistId,
                Data = data,
                Timestamp = DateTime.Now
            });
            
            _logger.LogInformation("📢 SystemHub: Terapist olayı - {EventType}, ID: {TerapistId}", eventType, terapistId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ SystemHub: Terapist olayı bildirilemedi - {EventType}, ID: {TerapistId}", eventType, terapistId);
        }
    }

    /// <summary>
    /// Randevu olayı bildir
    /// </summary>
    public async Task BroadcastRandevuEventAsync(string eventType, int randevuId, object data)
    {
        try
        {
            await _hubContext.Clients.All.SendAsync("RandevuEvent", new
            {
                EventType = eventType,
                RandevuId = randevuId,
                Data = data,
                Timestamp = DateTime.Now
            });
            
            _logger.LogInformation("📢 SystemHub: Randevu olayı - {EventType}, ID: {RandevuId}", eventType, randevuId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ SystemHub: Randevu olayı bildirilemedi - {EventType}, ID: {RandevuId}", eventType, randevuId);
        }
    }

    /// <summary>
    /// Devamsızlık olayı bildir
    /// </summary>
    public async Task BroadcastDevamsizlikEventAsync(string eventType, int devamsizlikId, object data)
    {
        try
        {
            await _hubContext.Clients.All.SendAsync("DevamsizlikEvent", new
            {
                EventType = eventType,
                DevamsizlikId = devamsizlikId,
                Data = data,
                Timestamp = DateTime.Now
            });
            
            _logger.LogInformation("📢 SystemHub: Devamsızlık olayı - {EventType}, ID: {DevamsizlikId}", eventType, devamsizlikId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ SystemHub: Devamsızlık olayı bildirilemedi - {EventType}, ID: {DevamsizlikId}", eventType, devamsizlikId);
        }
    }

    /// <summary>
    /// Ödeme olayı bildir
    /// </summary>
    public async Task BroadcastOdemeEventAsync(string eventType, int odemeId, object data)
    {
        try
        {
            await _hubContext.Clients.All.SendAsync("OdemeEvent", new
            {
                EventType = eventType,
                OdemeId = odemeId,
                Data = data,
                Timestamp = DateTime.Now
            });
            
            _logger.LogInformation("📢 SystemHub: Ödeme olayı - {EventType}, ID: {OdemeId}", eventType, odemeId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ SystemHub: Ödeme olayı bildirilemedi - {EventType}, ID: {OdemeId}", eventType, odemeId);
        }
    }

    /// <summary>
    /// İzin olayı bildir
    /// </summary>
    public async Task BroadcastIzinEventAsync(string eventType, int izinId, object data)
    {
        try
        {
            await _hubContext.Clients.All.SendAsync("IzinEvent", new
            {
                EventType = eventType,
                IzinId = izinId,
                Data = data,
                Timestamp = DateTime.Now
            });
            
            _logger.LogInformation("📢 SystemHub: İzin olayı - {EventType}, ID: {IzinId}", eventType, izinId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ SystemHub: İzin olayı bildirilemedi - {EventType}, ID: {IzinId}", eventType, izinId);
        }
    }
}
