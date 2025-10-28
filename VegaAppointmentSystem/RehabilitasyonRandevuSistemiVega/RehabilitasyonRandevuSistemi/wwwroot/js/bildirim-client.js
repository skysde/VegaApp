/**
 * 🔔 Bildirim Client - Real-time bildirim sistemi için SignalR client
 * Sadece aktif kullanılan bildirim tipleri desteklenir
 */

const connection = new signalR.HubConnectionBuilder()
    .withUrl("/bildirimHub")
    .build();

// Bağlantı başlatma
connection.start().then(function () {
    console.log("🔔 Bildirim Hub bağlandı");
}).catch(function (err) {
    console.error("Bildirim Hub bağlantı hatası:", err);
});

// Bildirim event'leri - Sadece kullanılan tipler
connection.on("OkunmamisSayiGuncellendi", function (count) {
    updateNotificationCount(count);
});

connection.on("YeniBildirim", function (data) {
    showNotification(data);
});

connection.on("Baglandi", function (message) {
    console.log("Bildirim sistemi:", message);
});

/**
 * Bildirim sayısını güncelle
 */
function updateNotificationCount(count) {
    const badge = document.querySelector('.notification-badge');
    if (badge) {
        badge.textContent = count;
        badge.style.display = count > 0 ? 'block' : 'none';
    }
    
    // Navbar'daki bildirim sayısını güncelle
    const navbarBadge = document.querySelector('.navbar-notification-count');
    if (navbarBadge) {
        navbarBadge.textContent = count;
        navbarBadge.style.display = count > 0 ? 'inline' : 'none';
    }
}

/**
 * Yeni bildirim göster
 */
function showNotification(data) {
    console.log("Yeni bildirim:", data);
    
    // Toast notification göster
    if (typeof showToast === 'function') {
        showToast(data.baslik || 'Yeni Bildirim', data.mesaj || '', 'info');
    }
    
    // Bildirim sayısını güncelle
    updateNotificationCount(parseInt(data.okunmamisSayi || 0));
}

/**
 * Bildirim okundu olarak işaretle
 */
function markNotificationAsRead(bildirimId) {
    connection.invoke("BildirimOkundu", bildirimId).catch(function (err) {
        console.error("Bildirim okundu işaretleme hatası:", err);
    });
}

/**
 * Tüm bildirimleri okundu olarak işaretle
 */
function markAllNotificationsAsRead() {
    connection.invoke("TumBildirimleriOkunduIsaretle").catch(function (err) {
        console.error("Tüm bildirimleri okundu işaretleme hatası:", err);
    });
}

/**
 * Bildirim ayarlarını güncelle
 */
function updateNotificationSettings(ayarTipi, aktif) {
    connection.invoke("BildirimAyarlariniGuncelle", ayarTipi, aktif).catch(function (err) {
        console.error("Bildirim ayarları güncelleme hatası:", err);
    });
}

// Global fonksiyonlar
window.markNotificationAsRead = markNotificationAsRead;
window.markAllNotificationsAsRead = markAllNotificationsAsRead;
window.updateNotificationSettings = updateNotificationSettings;
