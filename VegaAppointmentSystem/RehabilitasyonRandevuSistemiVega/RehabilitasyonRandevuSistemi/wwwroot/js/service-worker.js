// 🔧 Service Worker - Offline Support & Caching
const CACHE_NAME = 'rehabilitasyon-cache-v1';
const STATIC_CACHE = 'static-cache-v1';
const DYNAMIC_CACHE = 'dynamic-cache-v1';

// 📁 Cache edilecek statik dosyalar
const STATIC_FILES = [
    '/',
    '/css/dashboard.css',
    '/css/site.css',
    '/css/common.css',
    '/js/dashboard.js',
    '/js/site.js',
    '/js/common.js',
    '/lib/bootstrap/dist/css/bootstrap.min.css',
    '/lib/bootstrap/dist/js/bootstrap.bundle.min.js',
    '/lib/jquery/dist/jquery.min.js',
    'https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.0.0/css/all.min.css',
    'https://cdn.jsdelivr.net/npm/chart.js',
    'https://cdn.jsdelivr.net/npm/flatpickr',
    'https://cdnjs.cloudflare.com/ajax/libs/Sortable/1.15.0/Sortable.min.js'
];

// 🚀 Service Worker Kurulumu
self.addEventListener('install', event => {
    console.log('🔧 Service Worker kuruluyor...');
    
    event.waitUntil(
        caches.open(STATIC_CACHE)
            .then(cache => {
                console.log('📁 Statik dosyalar cache\'leniyor...');
                return cache.addAll(STATIC_FILES);
            })
            .then(() => {
                console.log('✅ Service Worker kurulumu tamamlandı');
                return self.skipWaiting();
            })
            .catch(error => {
                console.error('❌ Service Worker kurulum hatası:', error);
            })
    );
});

// 🔄 Service Worker Aktivasyonu
self.addEventListener('activate', event => {
    console.log('🔄 Service Worker aktifleştiriliyor...');
    
    event.waitUntil(
        caches.keys()
            .then(cacheNames => {
                return Promise.all(
                    cacheNames.map(cacheName => {
                        if (cacheName !== STATIC_CACHE && cacheName !== DYNAMIC_CACHE) {
                            console.log('🗑️ Eski cache siliniyor:', cacheName);
                            return caches.delete(cacheName);
                        }
                    })
                );
            })
            .then(() => {
                console.log('✅ Service Worker aktifleştirildi');
                return self.clients.claim();
            })
    );
});

// 📡 Fetch Event Handler
self.addEventListener('fetch', event => {
    const { request } = event;
    const url = new URL(request.url);

    // API istekleri için özel işlem
    if (url.pathname.startsWith('/api/') || url.pathname.startsWith('/Home/GetTakvimData')) {
        event.respondWith(handleApiRequest(request));
        return;
    }

    // Statik dosyalar için cache-first stratejisi
    if (isStaticFile(request.url)) {
        event.respondWith(handleStaticFile(request));
        return;
    }

    // Diğer istekler için network-first stratejisi
    event.respondWith(handleDynamicRequest(request));
});

// 🔌 API İsteklerini İşle
async function handleApiRequest(request) {
    try {
        // Önce network'ten dene
        const networkResponse = await fetch(request);
        
        if (networkResponse.ok) {
            // Başarılı ise cache'e kaydet
            const cache = await caches.open(DYNAMIC_CACHE);
            cache.put(request, networkResponse.clone());
            return networkResponse;
        }
    } catch (error) {
        console.log('🌐 Network hatası, cache\'den yükleniyor...');
    }

    // Network başarısızsa cache'den dene
    const cachedResponse = await caches.match(request);
    if (cachedResponse) {
        return cachedResponse;
    }

    // Cache'de de yoksa offline sayfası göster
    return new Response(
        JSON.stringify({
            error: 'Offline mod',
            message: 'İnternet bağlantınızı kontrol edin'
        }),
        {
            status: 503,
            headers: { 'Content-Type': 'application/json' }
        }
    );
}

// 📁 Statik Dosyaları İşle
async function handleStaticFile(request) {
    const cachedResponse = await caches.match(request);
    
    if (cachedResponse) {
        return cachedResponse;
    }

    try {
        const networkResponse = await fetch(request);
        if (networkResponse.ok) {
            const cache = await caches.open(STATIC_CACHE);
            cache.put(request, networkResponse.clone());
        }
        return networkResponse;
    } catch (error) {
        console.error('❌ Statik dosya yükleme hatası:', error);
        return new Response('Offline', { status: 503 });
    }
}

// 🌐 Dinamik İstekleri İşle
async function handleDynamicRequest(request) {
    try {
        const networkResponse = await fetch(request);
        
        if (networkResponse.ok) {
            const cache = await caches.open(DYNAMIC_CACHE);
            cache.put(request, networkResponse.clone());
        }
        
        return networkResponse;
    } catch (error) {
        console.log('🌐 Network hatası, cache\'den yükleniyor...');
        
        const cachedResponse = await caches.match(request);
        if (cachedResponse) {
            return cachedResponse;
        }

        // Offline sayfası göster
        return caches.match('/offline.html') || new Response('Offline', { status: 503 });
    }
}

// 🔍 Statik Dosya Kontrolü
function isStaticFile(url) {
    const staticExtensions = ['.css', '.js', '.png', '.jpg', '.jpeg', '.gif', '.svg', '.ico', '.woff', '.woff2', '.ttf'];
    return staticExtensions.some(ext => url.includes(ext));
}

// 📊 Background Sync
self.addEventListener('sync', event => {
    if (event.tag === 'background-sync') {
        console.log('🔄 Background sync başlatılıyor...');
        event.waitUntil(doBackgroundSync());
    }
});

// 🔄 Background Sync İşlemi
async function doBackgroundSync() {
    try {
        // Offline'da kaydedilen verileri senkronize et
        const offlineData = await getOfflineData();
        
        for (const data of offlineData) {
            await syncData(data);
        }
        
        console.log('✅ Background sync tamamlandı');
    } catch (error) {
        console.error('❌ Background sync hatası:', error);
    }
}

// 💾 Offline Verileri Al
async function getOfflineData() {
    // IndexedDB'den offline verileri al
    return [];
}

// 🔄 Veri Senkronizasyonu
async function syncData(data) {
    // Veriyi sunucuya gönder
    const response = await fetch(data.url, {
        method: data.method,
        headers: data.headers,
        body: data.body
    });
    
    if (response.ok) {
        // Başarılı senkronizasyon
        console.log('✅ Veri senkronize edildi:', data.url);
    }
}

// 📱 Push Notification
self.addEventListener('push', event => {
    console.log('📱 Push notification alındı');
    
    const options = {
        body: event.data ? event.data.text() : 'Yeni bildirim',
        icon: '/images/icon-192x192.png',
        badge: '/images/badge-72x72.png',
        vibrate: [100, 50, 100],
        data: {
            dateOfArrival: Date.now(),
            primaryKey: 1
        },
        actions: [
            {
                action: 'explore',
                title: 'Görüntüle',
                icon: '/images/checkmark.png'
            },
            {
                action: 'close',
                title: 'Kapat',
                icon: '/images/xmark.png'
            }
        ]
    };

    event.waitUntil(
        self.registration.showNotification('Rehabilitasyon Sistemi', options)
    );
});

// 👆 Notification Click
self.addEventListener('notificationclick', event => {
    console.log('👆 Notification tıklandı');
    
    event.notification.close();

    if (event.action === 'explore') {
        event.waitUntil(
            clients.openWindow('/')
        );
    }
});

// 📊 Cache Temizleme
async function cleanOldCaches() {
    const cacheNames = await caches.keys();
    const oldCaches = cacheNames.filter(name => 
        name !== STATIC_CACHE && name !== DYNAMIC_CACHE
    );
    
    await Promise.all(
        oldCaches.map(name => caches.delete(name))
    );
    
    console.log('🧹 Eski cache\'ler temizlendi');
}

// 🔄 Periyodik Cache Temizleme
setInterval(cleanOldCaches, 24 * 60 * 60 * 1000); // 24 saatte bir 