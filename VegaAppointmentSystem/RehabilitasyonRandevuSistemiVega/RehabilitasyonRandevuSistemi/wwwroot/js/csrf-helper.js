/**
 * 🛡️ CSRF Token Helper - Güvenlik için CSRF token yönetimi
 * Bu dosya tüm AJAX isteklerinde CSRF token'ını otomatik olarak ekler
 */

class CSRFHelper {
    constructor() {
        this.token = this.getToken();
        this.setupAjaxDefaults();
    }

    /**
     * 📋 CSRF token'ını alır
     */
    getToken() {
        // Cookie'den token al
        const cookieToken = this.getCookie('CSRF-TOKEN');
        if (cookieToken) {
            return cookieToken;
        }

        // Meta tag'den token al
        const metaToken = document.querySelector('meta[name="csrf-token"]');
        if (metaToken) {
            return metaToken.getAttribute('content');
        }

        // Hidden input'tan token al
        const inputToken = document.querySelector('input[name="__RequestVerificationToken"]');
        if (inputToken) {
            return inputToken.value;
        }

        console.warn('CSRF token bulunamadı!');
        return null;
    }

    /**
     * 🍪 Cookie'den değer alır
     */
    getCookie(name) {
        const value = `; ${document.cookie}`;
        const parts = value.split(`; ${name}=`);
        if (parts.length === 2) {
            return parts.pop().split(';').shift();
        }
        return null;
    }

    /**
     * 🔧 AJAX varsayılanlarını ayarlar
     */
    setupAjaxDefaults() {
        // jQuery varsa jQuery AJAX için
        if (typeof $ !== 'undefined') {
            $.ajaxSetup({
                beforeSend: (xhr, settings) => {
                    if (this.shouldAddToken(settings)) {
                        xhr.setRequestHeader('X-CSRF-TOKEN', this.token);
                    }
                }
            });
        }

        // Fetch API için interceptor
        this.setupFetchInterceptor();
    }

    /**
     * 🔍 Token eklenip eklenmeyeceğini kontrol eder
     */
    shouldAddToken(settings) {
        // GET istekleri için token gerekmez
        if (settings.type && settings.type.toUpperCase() === 'GET') {
            return false;
        }

        // Aynı domain'den gelen istekler için token ekle
        if (settings.url && settings.url.startsWith('/')) {
            return true;
        }

        // External URL'ler için token ekleme
        return false;
    }

    /**
     * 🌐 Fetch API interceptor'ı
     */
    setupFetchInterceptor() {
        const originalFetch = window.fetch;
        
        window.fetch = async (url, options = {}) => {
            // POST, PUT, DELETE, PATCH istekleri için token ekle
            if (options.method && ['POST', 'PUT', 'DELETE', 'PATCH'].includes(options.method.toUpperCase())) {
                options.headers = options.headers || {};
                options.headers['X-CSRF-TOKEN'] = this.token;
            }

            return originalFetch(url, options);
        };
    }

    /**
     * 🔄 Token'ı yeniler
     */
    async refreshToken() {
        try {
            const response = await fetch('/api/csrf/refresh', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json'
                }
            });

            if (response.ok) {
                const data = await response.json();
                this.token = data.token;
                return true;
            }
        } catch (error) {
            console.error('CSRF token yenilenemedi:', error);
        }
        return false;
    }

    /**
     * ✅ Token geçerliliğini kontrol eder
     */
    async validateToken() {
        try {
            const response = await fetch('/api/csrf/validate', {
                method: 'POST',
                headers: {
                    'X-CSRF-TOKEN': this.token,
                    'Content-Type': 'application/json'
                }
            });

            return response.ok;
        } catch (error) {
            console.error('CSRF token doğrulanamadı:', error);
            return false;
        }
    }

    /**
     * 🚨 Hata durumunda token yenileme
     */
    async handleTokenError() {
        console.warn('CSRF token hatası, token yenileniyor...');
        const refreshed = await this.refreshToken();
        
        if (refreshed) {
            console.log('CSRF token başarıyla yenilendi');
            return true;
        } else {
            console.error('CSRF token yenilenemedi, sayfa yeniden yüklenmeli');
            window.location.reload();
            return false;
        }
    }
}

// 🌍 Global instance oluştur
window.csrfHelper = new CSRFHelper();

// 📡 SignalR bağlantıları için CSRF token ekleme
if (typeof signalR !== 'undefined') {
    // SignalR connection options'ına token ekle
    const originalStart = signalR.HubConnectionBuilder.prototype.start;
    signalR.HubConnectionBuilder.prototype.start = function() {
        this.withUrl(this.url, {
            accessTokenFactory: () => window.csrfHelper.getToken()
        });
        return originalStart.call(this);
    };
}

// 🎯 Form submit'lerde otomatik token ekleme
document.addEventListener('DOMContentLoaded', function() {
    const forms = document.querySelectorAll('form');
    forms.forEach(form => {
        if (!form.querySelector('input[name="__RequestVerificationToken"]')) {
            const tokenInput = document.createElement('input');
            tokenInput.type = 'hidden';
            tokenInput.name = '__RequestVerificationToken';
            tokenInput.value = window.csrfHelper.getToken();
            form.appendChild(tokenInput);
        }
    });
});

// 🚨 Global error handler - CSRF hatalarını yakala
window.addEventListener('unhandledrejection', function(event) {
    if (event.reason && event.reason.status === 403) {
        const response = event.reason.response;
        if (response && response.includes('CSRF')) {
            window.csrfHelper.handleTokenError();
            event.preventDefault();
        }
    }
});

// 📋 Export for module systems
if (typeof module !== 'undefined' && module.exports) {
    module.exports = CSRFHelper;
}
