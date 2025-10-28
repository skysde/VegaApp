using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using RehabilitasyonRandevuSistemi.Data;
using RehabilitasyonRandevuSistemi.Services;
using System.Collections.Concurrent;

namespace RehabilitasyonRandevuSistemi.Hubs;

/// <summary>
/// 🔔 Bildirim Hub - Real-time bildirim sistemi için SignalR hub
/// </summary>
[Authorize]
public class BildirimHub : Hub
{
    private readonly IBildirimService _bildirimService;
    private readonly ILogger<BildirimHub> _logger;
    private static readonly ConcurrentDictionary<int, List<string>> UserConnections = new();
    
    public BildirimHub(IBildirimService bildirimService, ILogger<BildirimHub> logger)
    {
        _bildirimService = bildirimService;
        _logger = logger;
    }

    /// <summary>
    /// Kullanıcı bağlandığında çalışır
    /// </summary>
    public override async Task OnConnectedAsync()
    {
        try
        {
            var kullaniciId = GetCurrentUserId();
            if (kullaniciId.HasValue)
            {
                // Kullanıcının connection'larını takip et
                UserConnections.AddOrUpdate(
                    kullaniciId.Value,
                    new List<string> { Context.ConnectionId },
                    (key, list) => 
                    { 
                        if (!list.Contains(Context.ConnectionId))
                            list.Add(Context.ConnectionId); 
                        return list; 
                    }
                );
                
                _logger.LogInformation("Kullanıcı {KullaniciId} bağlandı. ConnectionId: {ConnectionId}", 
                    kullaniciId.Value, Context.ConnectionId);
                
                // Okunmamış bildirim sayısını gönder
                var count = await _bildirimService.GetOkunmamisSayiAsync(kullaniciId.Value);
                await Clients.Caller.SendAsync("OkunmamisSayiGuncellendi", count);
                
                // Kullanıcıya hoş geldin mesajı
                await Clients.Caller.SendAsync("Baglandi", "Bildirim sistemi aktif!");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "OnConnectedAsync sırasında hata oluştu");
        }
        
        await base.OnConnectedAsync();
    }

    /// <summary>
    /// Kullanıcı bağlantısı kesildiğinde çalışır
    /// </summary>
    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        try
        {
            var kullaniciId = GetCurrentUserId();
            if (kullaniciId.HasValue)
            {
                // Connection'ı listeden çıkar
                if (UserConnections.TryGetValue(kullaniciId.Value, out var connections))
                {
                    connections.Remove(Context.ConnectionId);
                    if (connections.Count == 0)
                    {
                        UserConnections.TryRemove(kullaniciId.Value, out _);
                    }
                }
                
                _logger.LogInformation("Kullanıcı {KullaniciId} bağlantısı kesildi. ConnectionId: {ConnectionId}", 
                    kullaniciId.Value, Context.ConnectionId);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "OnDisconnectedAsync sırasında hata oluştu");
        }
        
        await base.OnDisconnectedAsync(exception);
    }

    /// <summary>
    /// Bildirimi okundu olarak işaretle
    /// </summary>
    public async Task BildirimOkundu(int bildirimId)
    {
        try
        {
            var kullaniciId = GetCurrentUserId();
            if (kullaniciId.HasValue)
            {
                await _bildirimService.OkunduOlarakIsaretleAsync(bildirimId, kullaniciId.Value);
                var count = await _bildirimService.GetOkunmamisSayiAsync(kullaniciId.Value);
                await Clients.Caller.SendAsync("OkunmamisSayiGuncellendi", count);
                
                _logger.LogInformation("Bildirim {BildirimId} kullanıcı {KullaniciId} tarafından okundu olarak işaretlendi", 
                    bildirimId, kullaniciId.Value);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "BildirimOkundu sırasında hata oluştu. BildirimId: {BildirimId}", bildirimId);
        }
    }

    /// <summary>
    /// Tüm bildirimleri okundu olarak işaretle
    /// </summary>
    public async Task TumBildirimleriOkunduIsaretle()
    {
        try
        {
            var kullaniciId = GetCurrentUserId();
            if (kullaniciId.HasValue)
            {
                await _bildirimService.TumunuOkunduIsaretleAsync(kullaniciId.Value);
                await Clients.Caller.SendAsync("OkunmamisSayiGuncellendi", 0);
                
                _logger.LogInformation("Kullanıcı {KullaniciId} tüm bildirimlerini okundu olarak işaretledi", 
                    kullaniciId.Value);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "TumBildirimleriOkunduIsaretle sırasında hata oluştu");
        }
    }

    /// <summary>
    /// Bildirim ayarlarını güncelle
    /// </summary>
    public async Task BildirimAyarlariniGuncelle(string ayarTipi, bool aktif)
    {
        try
        {
            var kullaniciId = GetCurrentUserId();
            if (kullaniciId.HasValue)
            {
                await _bildirimService.BildirimAyariniGuncelleAsync(kullaniciId.Value, ayarTipi, aktif);
                await Clients.Caller.SendAsync("AyarGuncellendi", ayarTipi, aktif);
                
                _logger.LogInformation("Kullanıcı {KullaniciId} {AyarTipi} ayarını {Aktif} olarak güncelledi", 
                    kullaniciId.Value, ayarTipi, aktif);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "BildirimAyarlariniGuncelle sırasında hata oluştu. AyarTipi: {AyarTipi}", ayarTipi);
        }
    }

    /// <summary>
    /// Belirli bir kullanıcıya bildirim gönder
    /// </summary>
    public static async Task SendToUserAsync(IHubContext<BildirimHub> hubContext, int kullaniciId, string method, object data)
    {
        if (UserConnections.TryGetValue(kullaniciId, out var connections))
        {
            foreach (var connectionId in connections)
            {
                await hubContext.Clients.Client(connectionId).SendAsync(method, data);
            }
        }
    }

    /// <summary>
    /// Belirli bir role sahip kullanıcılara bildirim gönder
    /// </summary>
    public static async Task SendToRoleAsync(IHubContext<BildirimHub> hubContext, string rolAdi, string method, object data)
    {
        var roleConnections = UserConnections
            .Where(kvp => kvp.Key > 0) // Geçerli kullanıcı ID'leri
            .SelectMany(kvp => kvp.Value.Select(connId => new { UserId = kvp.Key, ConnectionId = connId }))
            .ToList();

        foreach (var connection in roleConnections)
        {
            await hubContext.Clients.Client(connection.ConnectionId).SendAsync(method, data);
        }
    }

    /// <summary>
    /// Tüm bağlı kullanıcılara bildirim gönder
    /// </summary>
    public static async Task SendToAllAsync(IHubContext<BildirimHub> hubContext, string method, object data)
    {
        await hubContext.Clients.All.SendAsync(method, data);
    }

    /// <summary>
    /// Aktif kullanıcı sayısını al
    /// </summary>
    public static int GetActiveUserCount()
    {
        return UserConnections.Count;
    }

    /// <summary>
    /// Belirli bir kullanıcının bağlı olup olmadığını kontrol et
    /// </summary>
    public static bool IsUserConnected(int kullaniciId)
    {
        return UserConnections.ContainsKey(kullaniciId);
    }

    /// <summary>
    /// Mevcut kullanıcı ID'sini al
    /// </summary>
    private int? GetCurrentUserId()
    {
        try
        {
            var userIdClaim = Context.User?.FindFirst("UserId")?.Value;
            if (int.TryParse(userIdClaim, out var userId))
            {
                return userId;
            }
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "GetCurrentUserId sırasında hata oluştu");
            return null;
        }
    }
}
