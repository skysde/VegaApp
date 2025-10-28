using Microsoft.AspNetCore.SignalR;
using RehabilitasyonRandevuSistemi.Hubs;

namespace RehabilitasyonRandevuSistemi.Services;

/// <summary>
/// 🌐 SystemHub için service interface
/// </summary>
public interface ISystemHubService
{
    /// <summary>
    /// Sistem güncellemesi bildir
    /// </summary>
    Task BroadcastSystemUpdateAsync(string updateType, object data);
    
    /// <summary>
    /// Genel bildirim gönder
    /// </summary>
    Task BroadcastNotificationAsync(string title, string message, string type = "info");
    
    /// <summary>
    /// Role-based bildirim gönder
    /// </summary>
    Task BroadcastToRoleAsync(string role, string eventType, object data);
    
    /// <summary>
    /// Kullanıcıya özel bildirim gönder
    /// </summary>
    Task BroadcastToUserAsync(int userId, string eventType, object data);
    
    /// <summary>
    /// Danışan olayı bildir
    /// </summary>
    Task BroadcastDanisanEventAsync(string eventType, int danisanId, object data);
    
    /// <summary>
    /// Terapist olayı bildir
    /// </summary>
    Task BroadcastTerapistEventAsync(string eventType, int terapistId, object data);
    
    /// <summary>
    /// Randevu olayı bildir
    /// </summary>
    Task BroadcastRandevuEventAsync(string eventType, int randevuId, object data);
    
    /// <summary>
    /// Devamsızlık olayı bildir
    /// </summary>
    Task BroadcastDevamsizlikEventAsync(string eventType, int devamsizlikId, object data);
    
    /// <summary>
    /// Ödeme olayı bildir
    /// </summary>
    Task BroadcastOdemeEventAsync(string eventType, int odemeId, object data);
    
    /// <summary>
    /// İzin olayı bildir
    /// </summary>
    Task BroadcastIzinEventAsync(string eventType, int izinId, object data);
}
