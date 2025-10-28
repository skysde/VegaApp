using Microsoft.AspNetCore.SignalR;
using Microsoft.AspNetCore.Authorization;
using System.Collections.Concurrent;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using RehabilitasyonRandevuSistemi.Data;

namespace RehabilitasyonRandevuSistemi.Hubs;

/// <summary>
/// 🌐 Genel sistem olayları için SignalR Hub
/// Tüm sistem güncellemelerini yönetir
/// </summary>
[Authorize]
public class SystemHub : Hub
{
    private readonly ILogger<SystemHub> _logger;
    private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;
    
    // 👥 Online kullanıcıları takip et
    private static readonly ConcurrentDictionary<string, UserInfo> OnlineUsers = new();
    
    // 📊 Sistem istatistikleri
    private static readonly ConcurrentDictionary<string, object> SystemStats = new();
    
    public SystemHub(ILogger<SystemHub> logger, IDbContextFactory<ApplicationDbContext> contextFactory)
    {
        _logger = logger;
        _contextFactory = contextFactory;
    }

    #region Connection Management

    /// <summary>
    /// 🔌 Kullanıcı bağlandığında
    /// </summary>
    public override async Task OnConnectedAsync()
    {
        var kullaniciId = GetCurrentUserId();
        var kullaniciAdi = GetCurrentUserName();
        var kullaniciRolu = GetCurrentUserRole();
        
        if (kullaniciId.HasValue)
        {
            var userInfo = new UserInfo
            {
                KullaniciId = kullaniciId.Value,
                KullaniciAdi = kullaniciAdi,
                Rol = kullaniciRolu,
                ConnectionId = Context.ConnectionId,
                BaglanmaTarihi = DateTime.Now
            };
            
            OnlineUsers.AddOrUpdate(Context.ConnectionId, userInfo, (key, old) => userInfo);
            
            // Genel gruplara katıl
            await Groups.AddToGroupAsync(Context.ConnectionId, "SystemUsers");
            
            // Role-based gruplara katıl
            await JoinRoleBasedGroups(kullaniciRolu, kullaniciId.Value);
            
            // Online kullanıcı sayısını güncelle
            await Clients.All.SendAsync("usercountupdated", OnlineUsers.Count);
            
            // Sistem istatistiklerini gönder
            await SendSystemStats();
            
            // Diğer kullanıcılara bildir
            await Clients.Others.SendAsync("UserJoined", new
            {
                kullaniciAdi,
                rol = kullaniciRolu,
                baglanmaTarihi = DateTime.Now
            });
            
            _logger.LogInformation("✅ SystemHub: {KullaniciAdi} ({Rol}) bağlandı - Connection: {ConnectionId}", 
                kullaniciAdi, kullaniciRolu, Context.ConnectionId);
        }
        
        await base.OnConnectedAsync();
    }

    /// <summary>
    /// 🔌 Kullanıcı bağlantı kestiğinde
    /// </summary>
    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        var connectionId = Context.ConnectionId;
        
        if (OnlineUsers.TryRemove(connectionId, out var userInfo))
        {
            // Online kullanıcı sayısını güncelle
            await Clients.All.SendAsync("usercountupdated", OnlineUsers.Count);
            
            // Diğer kullanıcılara bildir
            await Clients.Others.SendAsync("UserLeft", new
            {
                kullaniciAdi = userInfo.KullaniciAdi,
                rol = userInfo.Rol,
                ayrilmaTarihi = DateTime.Now
            });
            
            _logger.LogInformation("❌ SystemHub: {KullaniciAdi} ({Rol}) ayrıldı - Connection: {ConnectionId}", 
                userInfo.KullaniciAdi, userInfo.Rol, connectionId);
        }
        
        await base.OnDisconnectedAsync(exception);
    }

    #endregion

    #region System Events

    /// <summary>
    /// 📊 Sistem istatistiklerini gönder
    /// </summary>
    public async Task SendSystemStats()
    {
        try
        {
            using var context = _contextFactory.CreateDbContext();
            
            var stats = new
            {
                OnlineUsers = OnlineUsers.Count,
                TotalUsers = await context.Kullanicilar.CountAsync(),
                TotalDanisanlar = await context.Danisanlar.CountAsync(d => d.AktifMi),
                TotalTerapistler = await context.Terapistler.CountAsync(t => t.AktifMi),
                TotalRandevular = await context.Randevular.CountAsync(),
                TotalDevamsizliklar = await context.DanisanDevamsizliklar.CountAsync(d => d.AktifMi) +
                                     await context.TerapistDevamsizliklar.CountAsync(t => t.AktifMi) +
                                     await context.PersonelDevamsizliklar.CountAsync(p => p.AktifMi),
                ServerTime = DateTime.Now
            };
            
            await Clients.Caller.SendAsync("SystemStatsUpdated", stats);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Sistem istatistikleri gönderilirken hata oluştu");
        }
    }

    /// <summary>
    /// 🔄 Sistem güncellemesi bildir
    /// </summary>
    public async Task BroadcastSystemUpdate(string updateType, object data)
    {
        await Clients.All.SendAsync("SystemUpdate", new
        {
            Type = updateType,
            Data = data,
            Timestamp = DateTime.Now
        });
        
        _logger.LogInformation("📢 SystemHub: Sistem güncellemesi bildirildi - Tip: {UpdateType}", updateType);
    }

    /// <summary>
    /// 📢 Genel bildirim gönder
    /// </summary>
    public async Task BroadcastNotification(string title, string message, string type = "info")
    {
        await Clients.All.SendAsync("Notification", new
        {
            Title = title,
            Message = message,
            Type = type,
            Timestamp = DateTime.Now
        });
        
        _logger.LogInformation("📢 SystemHub: Bildirim gönderildi - {Title}: {Message}", title, message);
    }

    /// <summary>
    /// 🎯 Role-based bildirim gönder
    /// </summary>
    public async Task BroadcastToRole(string role, string eventType, object data)
    {
        await Clients.Group($"Role_{role}").SendAsync("RoleUpdate", new
        {
            Role = role,
            EventType = eventType,
            Data = data,
            Timestamp = DateTime.Now
        });
        
        _logger.LogInformation("📢 SystemHub: Role-based bildirim gönderildi - Rol: {Role}, Event: {EventType}", role, eventType);
    }

    /// <summary>
    /// 👤 Kullanıcıya özel bildirim gönder
    /// </summary>
    public async Task BroadcastToUser(int userId, string eventType, object data)
    {
        var userConnections = OnlineUsers.Values
            .Where(u => u.KullaniciId == userId)
            .Select(u => u.ConnectionId)
            .ToList();
        
        foreach (var connectionId in userConnections)
        {
            await Clients.Client(connectionId).SendAsync("UserUpdate", new
            {
                UserId = userId,
                EventType = eventType,
                Data = data,
                Timestamp = DateTime.Now
            });
        }
        
        _logger.LogInformation("📢 SystemHub: Kullanıcı bildirimi gönderildi - UserId: {UserId}, Event: {EventType}", userId, eventType);
    }

    #endregion

    #region Entity Events

    /// <summary>
    /// 👥 Danışan olayları
    /// </summary>
    public async Task BroadcastDanisanEvent(string eventType, int danisanId, object data)
    {
        await Clients.All.SendAsync("DanisanEvent", new
        {
            EventType = eventType,
            DanisanId = danisanId,
            Data = data,
            Timestamp = DateTime.Now
        });
        
        _logger.LogInformation("📢 SystemHub: Danışan olayı - {EventType}, ID: {DanisanId}", eventType, danisanId);
    }

    /// <summary>
    /// 👨‍⚕️ Terapist olayları
    /// </summary>
    public async Task BroadcastTerapistEvent(string eventType, int terapistId, object data)
    {
        await Clients.All.SendAsync("TerapistEvent", new
        {
            EventType = eventType,
            TerapistId = terapistId,
            Data = data,
            Timestamp = DateTime.Now
        });
        
        _logger.LogInformation("📢 SystemHub: Terapist olayı - {EventType}, ID: {TerapistId}", eventType, terapistId);
    }

    /// <summary>
    /// 📅 Randevu olayları
    /// </summary>
    public async Task BroadcastRandevuEvent(string eventType, int randevuId, object data)
    {
        await Clients.All.SendAsync("RandevuEvent", new
        {
            EventType = eventType,
            RandevuId = randevuId,
            Data = data,
            Timestamp = DateTime.Now
        });
        
        _logger.LogInformation("📢 SystemHub: Randevu olayı - {EventType}, ID: {RandevuId}", eventType, randevuId);
    }

    /// <summary>
    /// 📊 Devamsızlık olayları
    /// </summary>
    public async Task BroadcastDevamsizlikEvent(string eventType, int devamsizlikId, object data)
    {
        await Clients.All.SendAsync("DevamsizlikEvent", new
        {
            EventType = eventType,
            DevamsizlikId = devamsizlikId,
            Data = data,
            Timestamp = DateTime.Now
        });
        
        _logger.LogInformation("📢 SystemHub: Devamsızlık olayı - {EventType}, ID: {DevamsizlikId}", eventType, devamsizlikId);
    }

    /// <summary>
    /// 💰 Ödeme olayları
    /// </summary>
    public async Task BroadcastOdemeEvent(string eventType, int odemeId, object data)
    {
        await Clients.All.SendAsync("OdemeEvent", new
        {
            EventType = eventType,
            OdemeId = odemeId,
            Data = data,
            Timestamp = DateTime.Now
        });
        
        _logger.LogInformation("📢 SystemHub: Ödeme olayı - {EventType}, ID: {OdemeId}", eventType, odemeId);
    }

    /// <summary>
    /// 🏖️ İzin olayları
    /// </summary>
    public async Task BroadcastIzinEvent(string eventType, int izinId, object data)
    {
        await Clients.All.SendAsync("IzinEvent", new
        {
            EventType = eventType,
            IzinId = izinId,
            Data = data,
            Timestamp = DateTime.Now
        });
        
        _logger.LogInformation("📢 SystemHub: İzin olayı - {EventType}, ID: {IzinId}", eventType, izinId);
    }

    #endregion

    #region Helper Methods

    /// <summary>
    /// Role-based gruplara katıl
    /// </summary>
    private async Task JoinRoleBasedGroups(string role, int userId)
    {
        switch (role)
        {
            case "Admin":
                await Groups.AddToGroupAsync(Context.ConnectionId, "Administrators");
                await Groups.AddToGroupAsync(Context.ConnectionId, "Admins");
                break;
            case "Yetkili":
                await Groups.AddToGroupAsync(Context.ConnectionId, "Administrators");
                await Groups.AddToGroupAsync(Context.ConnectionId, "Managers");
                break;
            case "Terapist":
                await Groups.AddToGroupAsync(Context.ConnectionId, "Therapists");
                await Groups.AddToGroupAsync(Context.ConnectionId, $"Terapist_{userId}");
                break;
        }
    }

    /// <summary>
    /// Mevcut kullanıcı ID'sini al
    /// </summary>
    private int? GetCurrentUserId()
    {
        var userIdClaim = Context.User?.FindFirst(ClaimTypes.NameIdentifier);
        return userIdClaim != null && int.TryParse(userIdClaim.Value, out int userId) ? userId : null;
    }

    /// <summary>
    /// Mevcut kullanıcı adını al
    /// </summary>
    private string GetCurrentUserName()
    {
        return Context.User?.FindFirst(ClaimTypes.Name)?.Value ?? "Bilinmeyen";
    }

    /// <summary>
    /// Mevcut kullanıcı rolünü al
    /// </summary>
    private string GetCurrentUserRole()
    {
        return Context.User?.FindFirst(ClaimTypes.Role)?.Value ?? "Terapist";
    }

    #endregion
}

