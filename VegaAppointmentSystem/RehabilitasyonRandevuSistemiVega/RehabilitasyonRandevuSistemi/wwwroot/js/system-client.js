/**
 * 🌐 System Client - Genel sistem olayları için JavaScript client
 * Tüm sistem güncellemelerini yönetir
 */

class SystemClient {
    constructor() {
        this.connection = null;
        this.isConnected = false;
        this.reconnectAttempts = 0;
        this.maxReconnectAttempts = 5;
        this.init();
    }

    /**
     * System client'ını başlat
     */
    async init() {
        try {
            // Kullanıcı authenticated değilse başlatma
            if (!document.body.dataset.userAuthenticated || document.body.dataset.userAuthenticated !== 'true') {
                console.log('👤 Kullanıcı kimlik doğrulaması yapılmamış, SystemHub başlatılmıyor.');
                return;
            }
            
            await this.initSignalR();
            this.setupEventListeners();
            
            console.log('🌐 System client başlatıldı');
        } catch (error) {
            console.error('❌ System client başlatılamadı:', error);
        }
    }

    /**
     * SignalR bağlantısını başlat
     */
    async initSignalR() {
        if (typeof signalR === 'undefined') {
            console.warn('⚠️ SignalR kütüphanesi yüklenmemiş');
            return;
        }

        this.connection = new signalR.HubConnectionBuilder()
            .withUrl("/systemHub")
            .withAutomaticReconnect([0, 2000, 5000, 10000, 30000])
            .configureLogging(signalR.LogLevel.Information)
            .build();

        // Event handler'ları tanımla
        this.setupSignalREventHandlers();

        // Bağlantıyı başlat
        try {
            await this.connection.start();
            this.isConnected = true;
            this.reconnectAttempts = 0;
            console.log('🔗 SystemHub bağlantısı kuruldu');
        } catch (error) {
            console.error('❌ SystemHub bağlantısı kurulamadı:', error);
            this.isConnected = false;
            this.attemptReconnect();
        }
    }

    /**
     * SignalR event handler'larını tanımla
     */
    setupSignalREventHandlers() {
        // Bağlantı durumu değiştiğinde
        this.connection.onclose((error) => {
            this.isConnected = false;
            console.warn('🔌 SystemHub bağlantısı kesildi:', error);
            this.attemptReconnect();
        });

        this.connection.onreconnecting((error) => {
            console.log('🔄 SystemHub yeniden bağlanıyor...', error);
        });

        this.connection.onreconnected((connectionId) => {
            this.isConnected = true;
            this.reconnectAttempts = 0;
            console.log('✅ SystemHub yeniden bağlandı:', connectionId);
        });

        // ✅ SADECE KRİTİK EVENT'LER
        this.connection.on("RandevuCreated", (randevuId, data) => {
            this.handleRandevuCreated(randevuId, data);
        });

        this.connection.on("RandevuIptal", (data) => {
            this.handleRandevuIptal(data);
        });

        this.connection.on("RandevuDeleted", (randevuId) => {
            this.handleRandevuDeleted(randevuId);
        });

        this.connection.on("SystemUpdate", (data) => {
            this.handleSystemUpdate(data);
        });

        this.connection.on("Notification", (notification) => {
            this.handleNotification(notification);
        });
    }

    /**
     * Event listener'ları ekle
     */
    setupEventListeners() {
        // Sayfa kapanırken bağlantıyı kapat
        window.addEventListener('beforeunload', () => {
            if (this.connection) {
                this.connection.stop();
            }
        });

        // Online/offline durumu
        window.addEventListener('online', () => {
            if (!this.isConnected) {
                this.attemptReconnect();
            }
        });

        window.addEventListener('offline', () => {
            console.warn('🌐 İnternet bağlantısı kesildi');
        });
    }

    /**
     * Sistem güncellemesi işle
     */
    handleSystemUpdate(data) {
        console.log('🔄 Sistem güncellemesi:', data);
        
        // Toast bildirimi göster
        this.showToast(data.Type, `Sistem güncellemesi: ${data.Type}`, 'info');
        
        // Sayfa yenileme gerekebilir
        if (data.Type === 'SystemRestart' || data.Type === 'Maintenance') {
            this.showMaintenanceNotification(data);
        }
    }

    /**
     * Sistem istatistikleri işle
     */
    handleSystemStats(stats) {
        console.log('📊 Sistem istatistikleri:', stats);
        
        // UI'da istatistikleri güncelle
        this.updateSystemStatsUI(stats);
    }

    /**
     * Bildirim işle
     */
    handleNotification(notification) {
        console.log('📢 Bildirim:', notification);
        
        this.showToast(notification.Title, notification.Message, notification.Type);
    }

    /**
     * Role-based güncelleme işle
     */
    handleRoleUpdate(data) {
        console.log('🎯 Role güncellemesi:', data);
        
        // Sadece ilgili rollere bildirim göster
        this.showToast(`${data.Role} Güncellemesi`, data.EventType, 'info');
    }

    /**
     * Kullanıcı güncellemesi işle
     */
    handleUserUpdate(data) {
        console.log('👤 Kullanıcı güncellemesi:', data);
        
        // Kişisel güncellemeler
        this.showToast('Kişisel Güncelleme', data.EventType, 'info');
    }

    /**
     * ✅ KRİTİK EVENT HANDLER'LAR
     */
    
    /**
     * Randevu oluşturuldu işle
     */
    handleRandevuCreated(randevuId, data) {
        console.log('📅 Yeni randevu oluşturuldu:', randevuId, data);
        
        // Sadece randevu sayfasındaysa güncelle
        if (window.location.pathname.includes('/Randevu')) {
            this.refreshRandevuList();
        }
        
        // Bildirim göster
        this.showNotification('info', 'Yeni randevu eklendi');
    }

    /**
     * Randevu iptal edildi işle
     */
    handleRandevuIptal(data) {
        console.log('❌ Randevu iptal edildi:', data);
        
        // Sadece randevu sayfasındaysa güncelle
        if (window.location.pathname.includes('/Randevu')) {
            this.refreshRandevuList();
        }
        
        // Bildirim göster
        this.showNotification('warning', 'Randevu iptal edildi');
    }

    /**
     * Randevu silindi işle
     */
    handleRandevuDeleted(randevuId) {
        console.log('🗑️ Randevu silindi:', randevuId);
        
        // Sadece randevu sayfasındaysa güncelle
        if (window.location.pathname.includes('/Randevu')) {
            this.refreshRandevuList();
        }
        
        // Bildirim göster
        this.showNotification('info', 'Randevu silindi');
    }

    /**
     * Yeniden bağlanma dene
     */
    async attemptReconnect() {
        if (this.reconnectAttempts >= this.maxReconnectAttempts) {
            console.error('❌ Maksimum yeniden bağlanma denemesi aşıldı');
            return;
        }

        this.reconnectAttempts++;
        const delay = Math.min(1000 * Math.pow(2, this.reconnectAttempts), 30000);
        
        console.log(`🔄 ${delay}ms sonra yeniden bağlanma denenecek (${this.reconnectAttempts}/${this.maxReconnectAttempts})`);
        
        setTimeout(async () => {
            try {
                await this.initSignalR();
            } catch (error) {
                console.error('❌ Yeniden bağlanma başarısız:', error);
            }
        }, delay);
    }

    /**
     * Toast bildirimi göster
     */
    showToast(title, message, type = 'info') {
        if (typeof showNotification === 'function') {
            showNotification(message, type, 5000);
        } else {
            console.log(`📢 ${title}: ${message}`);
        }
    }

    /**
     * Bakım bildirimi göster
     */
    showMaintenanceNotification(data) {
        const message = `Sistem bakımı: ${data.Data?.Message || 'Sistem bakımda'}`;
        this.showToast('Bakım Bildirimi', message, 'warning');
    }

    /**
     * Sistem istatistikleri UI'ını güncelle
     */
    updateSystemStatsUI(stats) {
        // İstatistikleri UI'da güncelle
        const statsElement = document.getElementById('systemStats');
        if (statsElement) {
            statsElement.innerHTML = `
                <div class="row">
                    <div class="col-md-3">
                        <div class="card text-center">
                            <div class="card-body">
                                <h5 class="card-title">${stats.OnlineUsers}</h5>
                                <p class="card-text">Online Kullanıcı</p>
                            </div>
                        </div>
                    </div>
                    <div class="col-md-3">
                        <div class="card text-center">
                            <div class="card-body">
                                <h5 class="card-title">${stats.TotalDanisanlar}</h5>
                                <p class="card-text">Danışan</p>
                            </div>
                        </div>
                    </div>
                    <div class="col-md-3">
                        <div class="card text-center">
                            <div class="card-body">
                                <h5 class="card-title">${stats.TotalRandevular}</h5>
                                <p class="card-text">Randevu</p>
                            </div>
                        </div>
                    </div>
                    <div class="col-md-3">
                        <div class="card text-center">
                            <div class="card-body">
                                <h5 class="card-title">${stats.TotalDevamsizliklar}</h5>
                                <p class="card-text">Devamsızlık</p>
                            </div>
                        </div>
                    </div>
                </div>
            `;
        }
    }

    /**
     * Online kullanıcı listesini güncelle
     */
    updateOnlineUsersList(data) {
        // Online kullanıcı listesi UI'ını güncelle
        console.log('👥 Online kullanıcı listesi güncellendi');
    }

    /**
     * Kullanıcı sayısı UI'ını güncelle
     */
    updateUserCountUI(count) {
        const countElement = document.getElementById('onlineUserCount');
        if (countElement) {
            countElement.textContent = count;
        }
    }

    /**
     * ✅ SADECE GEREKLİ REFRESH METODLARI
     */
    
    /**
     * Randevu listesini yenile
     */
    refreshRandevuList() {
        if (typeof refreshRandevuList === 'function') {
            refreshRandevuList();
        } else {
            location.reload();
        }
    }

    /**
     * Bildirim göster
     */
    showNotification(type, message) {
        if (typeof showNotification === 'function') {
            showNotification(type, message);
        } else {
            console.log(`📢 ${type.toUpperCase()}: ${message}`);
        }
    }

    /**
     * Bağlantı durumunu kontrol et
     */
    isSignalRConnected() {
        return this.isConnected && this.connection && this.connection.state === signalR.HubConnectionState.Connected;
    }

    /**
     * Bağlantıyı yeniden kur
     */
    async reconnect() {
        if (this.connection) {
            try {
                await this.connection.stop();
            } catch (error) {
                console.warn('⚠️ Mevcut bağlantı durdurulamadı:', error);
            }
        }
        
        this.reconnectAttempts = 0;
        await this.initSignalR();
    }
}

// Global system client instance'ı
window.systemClient = null;

// Sayfa yüklendiğinde system client'ını başlat
document.addEventListener('DOMContentLoaded', () => {
    if (typeof signalR !== 'undefined') {
        window.systemClient = new SystemClient();
    } else {
        console.warn('⚠️ SignalR kütüphanesi yüklenmemiş, system client devre dışı');
    }
});

// Sayfa kapanırken bağlantıyı kapat
window.addEventListener('beforeunload', () => {
    if (window.systemClient && window.systemClient.connection) {
        window.systemClient.connection.stop();
    }
});
