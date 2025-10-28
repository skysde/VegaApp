// Service Worker - Rehabilitasyon Randevu Sistemi
const CACHE_NAME = 'rehabilitasyon-v1.0.0';

// Cache'lenecek statik dosyalar
const STATIC_FILES = [
    '/css/site.css',
    '/js/site.js',
    '/lib/bootstrap/dist/css/bootstrap.min.css',
    '/lib/jquery/jquery.min.js',
    '/lib/bootstrap/dist/js/bootstrap.bundle.min.js'
];

// Service Worker Kurulumu
self.addEventListener('install', event => {
    console.log('🔧 Service Worker kuruluyor...');
    
    event.waitUntil(
        caches.open(CACHE_NAME)
            .then(cache => {
                console.log('📦 Statik dosyalar cache\'leniyor...');
                // Her dosyayı ayrı ayrı cache'le, hata durumunda devam et
                const cachePromises = STATIC_FILES.map(url => {
                    return cache.add(url).catch(error => {
                        console.warn(`⚠️ Cache hatası (${url}):`, error);
                        return null; // Hata durumunda null döndür
                    });
                });
                return Promise.all(cachePromises);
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

// Service Worker Aktivasyonu
self.addEventListener('activate', event => {
    console.log('🚀 Service Worker aktifleştiriliyor...');
    
    event.waitUntil(
        caches.keys()
            .then(cacheNames => {
                return Promise.all(
                    cacheNames.map(cacheName => {
                        if (cacheName !== CACHE_NAME) {
                            console.log('🗑️ Eski cache temizleniyor:', cacheName);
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

// Fetch Event Handler
self.addEventListener('fetch', event => {
    const { request } = event;
    
    // Sadece GET istekleri için cache
    if (request.method === 'GET') {
        event.respondWith(
            caches.match(request)
                .then(response => {
                    // Cache'de varsa döndür
                    if (response) {
                        return response;
                    }
                    
                    // Cache'de yoksa network'dan al
                    return fetch(request)
                        .then(response => {
                            // Sadece başarılı response'ları cache'le
                            if (response && response.status === 200) {
                                const responseClone = response.clone();
                                caches.open(CACHE_NAME)
                                    .then(cache => {
                                        cache.put(request, responseClone);
                                    });
                            }
                            return response;
                        });
                })
        );
    }
}); 