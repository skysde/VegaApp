using Microsoft.AspNetCore.SignalR;
using Microsoft.AspNetCore.Authorization;
using System.Collections.Concurrent;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using RehabilitasyonRandevuSistemi.Data;

namespace RehabilitasyonRandevuSistemi.Hubs;

/// <summary>
/// 📡 Real-time randevu güncellemelerini yöneten SignalR Hub
/// </summary>
[Authorize]
public class RandevuHub : Hub
{
    private readonly ILogger<RandevuHub> _logger;
    private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;
    
    // 👥 Online kullanıcıları takip et
    private static readonly ConcurrentDictionary<string, UserInfo> OnlineUsers = new();
    
    // 🔒 Aktif düzenleme kilit sistemi
    private static readonly ConcurrentDictionary<int, EditLock> ActiveEdits = new();
    
    public RandevuHub(ILogger<RandevuHub> logger, IDbContextFactory<ApplicationDbContext> contextFactory)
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
            
            // Gruplara katıl
            await Groups.AddToGroupAsync(Context.ConnectionId, "TakvimUsers");
            
            // Role-based gruplara katıl
            if (kullaniciRolu == "Admin" || kullaniciRolu == "Yonetici")
            {
                await Groups.AddToGroupAsync(Context.ConnectionId, "Administrators");
            }
            else if (kullaniciRolu == "Terapist")
            {
                await Groups.AddToGroupAsync(Context.ConnectionId, $"Terapist_{kullaniciId}");
            }
            
            // Online kullanıcı sayısını güncelle
            await Clients.All.SendAsync("UserCountUpdated", OnlineUsers.Count);
            
            // Diğer kullanıcılara bildir
            await Clients.Others.SendAsync("UserJoined", new
            {
                kullaniciAdi,
                rol = kullaniciRolu,
                baglanmaTarihi = DateTime.Now
            });
            
            _logger.LogInformation("✅ SignalR: {KullaniciAdi} ({Rol}) bağlandı - Connection: {ConnectionId}", 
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
            // Aktif düzenlemeleri temizle
            var userEdits = ActiveEdits.Where(x => x.Value.KullaniciId == userInfo.KullaniciId).ToList();
            foreach (var edit in userEdits)
            {
                if (ActiveEdits.TryRemove(edit.Key, out var removedEdit))
                {
                    await Clients.Others.SendAsync("EditLockReleased", edit.Key);
                }
            }
            
            // Online kullanıcı sayısını güncelle
            await Clients.All.SendAsync("UserCountUpdated", OnlineUsers.Count);
            
            // Diğer kullanıcılara bildir
            await Clients.Others.SendAsync("UserLeft", new
            {
                kullaniciAdi = userInfo.KullaniciAdi,
                rol = userInfo.Rol,
                ayrilmaTarihi = DateTime.Now
            });
            
            _logger.LogInformation("❌ SignalR: {KullaniciAdi} ({Rol}) ayrıldı - Connection: {ConnectionId}", 
                userInfo.KullaniciAdi, userInfo.Rol, connectionId);
        }
        
        await base.OnDisconnectedAsync(exception);
    }

    #endregion

    #region Randevu Real-time Updates

    /// <summary>
    /// 📅 Yeni randevu oluşturulduğunda tüm kullanıcılara bildir
    /// </summary>
    public async Task BroadcastRandevuCreated(int randevuId, object randevuData)
    {
        await Clients.All.SendAsync("RandevuCreated", randevuId, randevuData);
        _logger.LogInformation("📢 SignalR: Yeni randevu bildirimi gönderildi - ID: {RandevuId}", randevuId);
    }

    /// <summary>
    /// 📝 Randevu güncellendiğinde tüm kullanıcılara bildir
    /// </summary>
    public async Task BroadcastRandevuUpdated(int randevuId, object randevuData)
    {
        await Clients.All.SendAsync("RandevuUpdated", randevuId, randevuData);
        _logger.LogInformation("📢 SignalR: Randevu güncelleme bildirimi gönderildi - ID: {RandevuId}", randevuId);
    }

    /// <summary>
    /// 🗑️ Randevu silindiğinde/iptal edildiğinde tüm kullanıcılara bildir
    /// </summary>
    public async Task BroadcastRandevuDeleted(int randevuId)
    {
        await Clients.All.SendAsync("RandevuDeleted", randevuId);
        _logger.LogInformation("📢 SignalR: Randevu silme bildirimi gönderildi - ID: {RandevuId}", randevuId);
    }

    /// <summary>
    /// 🎯 Randevu taşındığında tüm kullanıcılara bildir
    /// </summary>
    public async Task BroadcastRandevuMoved(int randevuId, object newTimeSlot)
    {
        await Clients.All.SendAsync("RandevuMoved", randevuId, newTimeSlot);
        _logger.LogInformation("📢 SignalR: Randevu taşıma bildirimi gönderildi - ID: {RandevuId}", randevuId);
    }

    #endregion

    #region Edit Locks & Conflict Management

    /// <summary>
    /// 🔒 Randevu düzenleme kilidi al
    /// </summary>
    public async Task<bool> TryLockRandevu(int randevuId)
    {
        var kullaniciId = GetCurrentUserId();
        var kullaniciAdi = GetCurrentUserName();
        
        if (!kullaniciId.HasValue) return false;
        
        var editLock = new EditLock
        {
            RandevuId = randevuId,
            KullaniciId = kullaniciId.Value,
            KullaniciAdi = kullaniciAdi,
            LockTime = DateTime.Now
        };
        
        var success = ActiveEdits.TryAdd(randevuId, editLock);
        
        if (success)
        {
            // Diğer kullanıcılara bildir
            await Clients.Others.SendAsync("EditLockAcquired", randevuId, new
            {
                kullaniciAdi,
                lockTime = DateTime.Now
            });
            
            _logger.LogInformation("🔒 Edit lock alındı: Randevu {RandevuId} -> {KullaniciAdi}", randevuId, kullaniciAdi);
        }
        
        return success;
    }

    /// <summary>
    /// 🔓 Randevu düzenleme kilidini bırak
    /// </summary>
    public async Task ReleaseLockRandevu(int randevuId)
    {
        var kullaniciId = GetCurrentUserId();
        
        if (kullaniciId.HasValue && ActiveEdits.TryGetValue(randevuId, out var existingLock))
        {
            if (existingLock.KullaniciId == kullaniciId.Value)
            {
                if (ActiveEdits.TryRemove(randevuId, out var removedLock))
                {
                    await Clients.Others.SendAsync("EditLockReleased", randevuId);
                    _logger.LogInformation("🔓 Edit lock bırakıldı: Randevu {RandevuId} -> {KullaniciAdi}", 
                        randevuId, removedLock.KullaniciAdi);
                }
            }
        }
    }

    /// <summary>
    /// 📊 Aktif düzenlemeleri getir
    /// </summary>
    public object[] GetActiveLocks()
    {
        var locks = ActiveEdits.Values.Select(x => new
        {
            randevuId = x.RandevuId,
            kullaniciAdi = x.KullaniciAdi,
            lockTime = x.LockTime,
            duration = DateTime.Now - x.LockTime
        }).ToArray();
        
        return locks;
    }

    #endregion

    #region Notifications

    /// <summary>
    /// 🔔 Kullanıcıya özel bildirim gönder
    /// </summary>
    public async Task SendNotificationToUser(int targetUserId, string message, string type = "info")
    {
        var targetConnections = OnlineUsers.Values
            .Where(u => u.KullaniciId == targetUserId)
            .Select(u => u.ConnectionId)
            .ToList();
        
        if (targetConnections.Any())
        {
            await Clients.Clients(targetConnections).SendAsync("ShowNotification", new
            {
                message,
                type,
                timestamp = DateTime.Now
            });
        }
    }

    /// <summary>
    /// 📢 Tüm kullanıcılara genel bildirim
    /// </summary>
    public async Task BroadcastNotification(string message, string type = "info")
    {
        await Clients.All.SendAsync("ShowNotification", new
        {
            message,
            type,
            timestamp = DateTime.Now
        });
    }

    /// <summary>
    /// ⚠️ Çakışma uyarısı gönder
    /// </summary>
    public async Task SendConflictWarning(int randevuId, object conflictInfo)
    {
        await Clients.All.SendAsync("ConflictWarning", randevuId, conflictInfo);
    }
    
    /// <summary>
    /// ✅ Randevu onaylandığında bildir
    /// </summary>
    public async Task BroadcastRandevuOnaylandi(int randevuId, string danisanAdi, string terapistAdi, DateTime baslangic)
    {
        await Clients.All.SendAsync("RandevuOnaylandi", new
        {
            randevuId,
            danisanAdi,
            terapistAdi,
            baslangic = baslangic.ToString("dd.MM.yyyy HH:mm"),
            message = $"✅ {danisanAdi} için {baslangic:dd.MM.yyyy HH:mm} randevusu onaylandı.",
            timestamp = DateTime.Now
        });
        _logger.LogInformation("📢 Randevu onay bildirimi gönderildi - ID: {RandevuId}", randevuId);
    }
    
    /// <summary>
    /// ❌ Randevu iptal edildiğinde bildir
    /// </summary>
    public async Task BroadcastRandevuIptal(int randevuId, string danisanAdi, string iptalNedeni)
    {
        await Clients.All.SendAsync("RandevuIptal", new
        {
            randevuId,
            danisanAdi,
            iptalNedeni,
            message = $"❌ {danisanAdi} randevusu iptal edildi. Neden: {iptalNedeni}",
            timestamp = DateTime.Now
        });
        _logger.LogInformation("📢 Randevu iptal bildirimi gönderildi - ID: {RandevuId}", randevuId);
    }
    
    /// <summary>
    /// ⏰ Randevu tamamlandığında bildir
    /// </summary>
    public async Task BroadcastRandevuTamamlandi(int randevuId, string danisanAdi, string terapistAdi)
    {
        await Clients.All.SendAsync("RandevuTamamlandi", new
        {
            randevuId,
            danisanAdi,
            terapistAdi,
            message = $"✅ {danisanAdi} randevusu tamamlandı.",
            timestamp = DateTime.Now
        });
        _logger.LogInformation("📢 Randevu tamamlama bildirimi gönderildi - ID: {RandevuId}", randevuId);
    }
    
    /// <summary>
    /// ❗ Randevu durumu değiştiğinde bildir (Genel)
    /// </summary>
    public async Task BroadcastRandevuDurumDegisti(int randevuId, string danisanAdi, string eskiDurum, string yeniDurum)
    {
        var icon = yeniDurum switch
        {
            "Onaylandı" => "✅",
            "İptal Edildi" => "❌",
            "Tamamlandı" => "⏰",
            "Geldi" => "👍",
            "Gelmedi" => "❌",
            _ => "📝"
        };
        
        await Clients.All.SendAsync("RandevuDurumDegisti", new
        {
            randevuId,
            danisanAdi,
            eskiDurum,
            yeniDurum,
            message = $"{icon} {danisanAdi} randevusu: {eskiDurum} → {yeniDurum}",
            timestamp = DateTime.Now
        });
        _logger.LogInformation("📢 Randevu durum değişikliği bildirimi gönderildi - ID: {RandevuId}, {EskiDurum} → {YeniDurum}", 
            randevuId, eskiDurum, yeniDurum);
    }

    #endregion

    #region Grup Seansı Events

    /// <summary>
    /// 👥 Grup seansına katılımcı eklendiğinde bildirim gönder
    /// </summary>
    public async Task BroadcastGrupSeansiKatilimciEklendi(int randevuId, string danisanAdi, int mevcutKatilimci, int maksimumKatilimci)
    {
        try
        {
            var message = $"Grup seansına {danisanAdi} katılımcı olarak eklendi. ({mevcutKatilimci}/{maksimumKatilimci})";
            
            // Terapist grubuna bildirim gönder
            await Clients.Group($"Terapist_{GetTerapistIdFromRandevu(randevuId)}")
                .SendAsync("GrupSeansiKatilimciEklendi", new
                {
                    RandevuId = randevuId,
                    DanisanAdi = danisanAdi,
                    MevcutKatilimci = mevcutKatilimci,
                    MaksimumKatilimci = maksimumKatilimci,
                    Message = message,
                    Timestamp = DateTime.Now
                });

            _logger.LogInformation($"Grup seansı katılımcı eklendi bildirimi gönderildi: Randevu ID {randevuId}, Danışan {danisanAdi}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Grup seansı katılımcı eklendi bildirimi gönderilirken hata oluştu: Randevu ID {randevuId}");
        }
    }

    /// <summary>
    /// 👥 Grup seansından katılımcı çıkarıldığında bildirim gönder
    /// </summary>
    public async Task BroadcastGrupSeansiKatilimciCikarildi(int randevuId, string danisanAdi, int mevcutKatilimci)
    {
        try
        {
            var message = $"Grup seansından {danisanAdi} katılımcı olarak çıkarıldı. (Kalan: {mevcutKatilimci})";
            
            // Terapist grubuna bildirim gönder
            await Clients.Group($"Terapist_{GetTerapistIdFromRandevu(randevuId)}")
                .SendAsync("GrupSeansiKatilimciCikarildi", new
                {
                    RandevuId = randevuId,
                    DanisanAdi = danisanAdi,
                    MevcutKatilimci = mevcutKatilimci,
                    Message = message,
                    Timestamp = DateTime.Now
                });

            _logger.LogInformation($"Grup seansı katılımcı çıkarıldı bildirimi gönderildi: Randevu ID {randevuId}, Danışan {danisanAdi}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Grup seansı katılımcı çıkarıldı bildirimi gönderilirken hata oluştu: Randevu ID {randevuId}");
        }
    }

    /// <summary>
    /// 🚨 Grup seansı kapasitesi dolduğunda bildirim gönder
    /// </summary>
    public async Task BroadcastGrupSeansiKapasiteDoldu(int randevuId, int maksimumKatilimci)
    {
        try
        {
            var message = $"Grup seansı kapasitesi dolu! (Maksimum: {maksimumKatilimci})";
            
            // Terapist grubuna bildirim gönder
            await Clients.Group($"Terapist_{GetTerapistIdFromRandevu(randevuId)}")
                .SendAsync("GrupSeansiKapasiteDoldu", new
                {
                    RandevuId = randevuId,
                    MaksimumKatilimci = maksimumKatilimci,
                    Message = message,
                    Timestamp = DateTime.Now
                });

            _logger.LogInformation($"Grup seansı kapasite dolu bildirimi gönderildi: Randevu ID {randevuId}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Grup seansı kapasite dolu bildirimi gönderilirken hata oluştu: Randevu ID {randevuId}");
        }
    }

    /// <summary>
    /// 🚫 Grup seansı iptal edildiğinde tüm katılımcılara bildirim gönder
    /// </summary>
    public async Task BroadcastGrupSeansiIptal(int randevuId, List<string> katilimcilar, string iptalNedeni)
    {
        try
        {
            var message = $"Grup seansı iptal edildi. Sebep: {iptalNedeni}";
            
            // Terapist grubuna bildirim gönder
            await Clients.Group($"Terapist_{GetTerapistIdFromRandevu(randevuId)}")
                .SendAsync("GrupSeansiIptal", new
                {
                    RandevuId = randevuId,
                    Katilimcilar = katilimcilar,
                    IptalNedeni = iptalNedeni,
                    Message = message,
                    Timestamp = DateTime.Now
                });

            // Her katılımcıya ayrı ayrı bildirim gönder
            foreach (var katilimci in katilimcilar)
            {
                await Clients.All.SendAsync("GrupSeansiIptalKatilimci", new
                {
                    RandevuId = randevuId,
                    KatilimciAdi = katilimci,
                    IptalNedeni = iptalNedeni,
                    Message = $"Grup seansınız iptal edildi. Sebep: {iptalNedeni}",
                    Timestamp = DateTime.Now
                });
            }

            _logger.LogInformation($"Grup seansı iptal bildirimi gönderildi: Randevu ID {randevuId}, Katılımcı sayısı {katilimcilar.Count}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Grup seansı iptal bildirimi gönderilirken hata oluştu: Randevu ID {randevuId}");
        }
    }

    /// <summary>
    /// 💰 Grup seansı katılımcı ödeme durumu güncellendiğinde bildirim gönder
    /// </summary>
    public async Task BroadcastGrupSeansiOdemeDurumuGuncellendi(int randevuId, string danisanAdi, bool odemeAlindi, decimal ucret)
    {
        try
        {
            var odemeDurumu = odemeAlindi ? "ödendi" : "beklemede";
            var message = $"{danisanAdi} için ödeme durumu güncellendi: {odemeDurumu} ({ucret:C})";
            
            // Terapist grubuna bildirim gönder
            await Clients.Group($"Terapist_{GetTerapistIdFromRandevu(randevuId)}")
                .SendAsync("GrupSeansiOdemeDurumuGuncellendi", new
                {
                    RandevuId = randevuId,
                    DanisanAdi = danisanAdi,
                    OdemeAlindi = odemeAlindi,
                    Ucret = ucret,
                    Message = message,
                    Timestamp = DateTime.Now
                });

            _logger.LogInformation($"Grup seansı ödeme durumu güncellendi bildirimi gönderildi: Randevu ID {randevuId}, Danışan {danisanAdi}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Grup seansı ödeme durumu güncellendi bildirimi gönderilirken hata oluştu: Randevu ID {randevuId}");
        }
    }

    /// <summary>
    /// 📊 Grup seansı istatistikleri güncellendiğinde bildirim gönder
    /// </summary>
    public async Task BroadcastGrupSeansiIstatistikGuncellendi(int randevuId, int mevcutKatilimci, int maksimumKatilimci, decimal toplamUcret, decimal toplamOdenen)
    {
        try
        {
            var dolulukOrani = maksimumKatilimci > 0 ? (decimal)mevcutKatilimci / maksimumKatilimci * 100 : 0;
            
            // Terapist grubuna bildirim gönder
            await Clients.Group($"Terapist_{GetTerapistIdFromRandevu(randevuId)}")
                .SendAsync("GrupSeansiIstatistikGuncellendi", new
                {
                    RandevuId = randevuId,
                    MevcutKatilimci = mevcutKatilimci,
                    MaksimumKatilimci = maksimumKatilimci,
                    DolulukOrani = dolulukOrani,
                    ToplamUcret = toplamUcret,
                    ToplamOdenen = toplamOdenen,
                    KalanBorc = toplamUcret - toplamOdenen,
                    Timestamp = DateTime.Now
                });

            _logger.LogInformation($"Grup seansı istatistik güncellendi bildirimi gönderildi: Randevu ID {randevuId}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Grup seansı istatistik güncellendi bildirimi gönderilirken hata oluştu: Randevu ID {randevuId}");
        }
    }

    #endregion

    #region Helper Methods

    private int? GetCurrentUserId()
    {
        var userIdClaim = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return int.TryParse(userIdClaim, out var userId) ? userId : null;
    }
    
    private string GetCurrentUserName()
    {
        return Context.User?.FindFirst(ClaimTypes.Name)?.Value ?? "Bilinmeyen Kullanıcı";
    }
    
    private string GetCurrentUserRole()
    {
        return Context.User?.FindFirst(ClaimTypes.Role)?.Value ?? "Kullanıcı";
    }

    /// <summary>
    /// 🔍 Randevu ID'den terapist ID'sini getir
    /// </summary>
    private async Task<int> GetTerapistIdFromRandevu(int randevuId)
    {
        try
        {
            using var context = _contextFactory.CreateDbContext();
            var randevu = await context.Randevular
                .FirstOrDefaultAsync(r => r.Id == randevuId);
            
            return randevu?.TerapistId ?? 0;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Terapist ID alınırken hata oluştu: Randevu ID {randevuId}");
            return 0;
        }
    }

    #endregion
}

#region Support Classes

/// <summary>
/// 👤 Online kullanıcı bilgileri
/// </summary>
public class UserInfo
{
    public int KullaniciId { get; set; }
    public string KullaniciAdi { get; set; } = string.Empty;
    public string Rol { get; set; } = string.Empty;
    public string ConnectionId { get; set; } = string.Empty;
    public DateTime BaglanmaTarihi { get; set; }
}

/// <summary>
/// 🔒 Düzenleme kilidi bilgileri
/// </summary>
public class EditLock
{
    public int RandevuId { get; set; }
    public int KullaniciId { get; set; }
    public string KullaniciAdi { get; set; } = string.Empty;
    public DateTime LockTime { get; set; }
}

#endregion 