// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

// 🎯 Modern UX Enhancements
class ModernUX {
    constructor() {
        this.init();
    }
    
    init() {
        this.setupIntersectionObserver();
        this.setupSmoothScrolling();
        this.setupLazyLoading();
        this.setupCounterAnimations();
        this.setupThemeToggle();
    }
    
    // 🎯 Intersection Observer for Animations
    setupIntersectionObserver() {
        const observerOptions = {
            threshold: 0.1,
            rootMargin: '0px 0px -50px 0px'
        };
        
        const observer = new IntersectionObserver((entries) => {
            entries.forEach(entry => {
                if (entry.isIntersecting) {
                    entry.target.classList.add('fade-in');
                    observer.unobserve(entry.target);
                }
            });
        }, observerOptions);
        
        // Observe KPI cards
        document.querySelectorAll('.kpi-card').forEach(card => {
            observer.observe(card);
        });
    }
    
    // 🎯 Smooth Scrolling
    setupSmoothScrolling() {
        document.querySelectorAll('a[href^="#"]').forEach(anchor => {
            anchor.addEventListener('click', function (e) {
                // Alt menü linklerini hariç tut
                if (this.closest('.nav-item.has-submenu')) {
                    return; // Alt menü linklerini işleme
                }
                
                e.preventDefault();
                const href = this.getAttribute('href');
                if (href && href !== '#') {
                    const target = document.querySelector(href);
                    if (target) {
                        target.scrollIntoView({
                            behavior: 'smooth',
                            block: 'start'
                        });
                    }
                }
            });
        });
    }
    
    // 🎯 Lazy Loading
    setupLazyLoading() {
        const images = document.querySelectorAll('img[data-src]');
        const imageObserver = new IntersectionObserver((entries) => {
            entries.forEach(entry => {
                if (entry.isIntersecting) {
                    const img = entry.target;
                    img.src = img.dataset.src;
                    img.classList.remove('lazy');
                    imageObserver.unobserve(img);
                }
            });
        });
        
        images.forEach(img => imageObserver.observe(img));
    }
    
    // 🎯 Counter Animations
    setupCounterAnimations() {
        const counters = document.querySelectorAll('.kpi-content h3');
        counters.forEach(counter => {
            const target = parseInt(counter.textContent);
            if (!isNaN(target)) {
                this.animateCounter(counter, 0, target, 2000);
            }
        });
    }
    
    animateCounter(element, start, end, duration) {
        const startTime = performance.now();
        const animate = (currentTime) => {
            const elapsed = currentTime - startTime;
            const progress = Math.min(elapsed / duration, 1);
            const current = Math.floor(progress * (end - start) + start);
            element.textContent = current;
            
            if (progress < 1) {
                requestAnimationFrame(animate);
            }
        };
        requestAnimationFrame(animate);
    }
    
    // 🎯 Theme Toggle Enhancement
    setupThemeToggle() {
        const themeToggle = document.getElementById('themeToggle');
        if (themeToggle) {
            themeToggle.addEventListener('click', () => {
                const currentTheme = document.body.getAttribute('data-theme');
                const newTheme = currentTheme === 'light' ? 'dark' : 'light';
                
                document.body.setAttribute('data-theme', newTheme);
                localStorage.setItem('theme', newTheme);
                
                // Smooth transition
                document.body.style.transition = 'background-color 0.3s ease, color 0.3s ease';
                setTimeout(() => {
                    document.body.style.transition = '';
                }, 300);
            });
        }
    }
}

// 🎯 Enhanced Loading States
class LoadingManager {
    constructor() {
        this.loadingOverlay = null;
        this.init();
    }
    
    init() {
        this.createLoadingOverlay();
        this.setupGlobalLoading();
    }
    
    createLoadingOverlay() {
        this.loadingOverlay = document.createElement('div');
        this.loadingOverlay.id = 'loadingOverlay';
        this.loadingOverlay.className = 'loading-overlay';
        this.loadingOverlay.innerHTML = `
            <div class="loading-spinner"></div>
            <div class="loading-text">Yükleniyor...</div>
        `;
        this.loadingOverlay.style.display = 'none';
        document.body.appendChild(this.loadingOverlay);
    }
    
    showLoading(message = 'Yükleniyor...') {
        if (this.loadingOverlay) {
            this.loadingOverlay.querySelector('.loading-text').textContent = message;
            this.loadingOverlay.style.display = 'flex';
        }
    }
    
    hideLoading() {
        if (this.loadingOverlay) {
            this.loadingOverlay.style.display = 'none';
        }
    }
    
    setupGlobalLoading() {
        // Show loading on form submissions
        document.addEventListener('submit', (e) => {
            if (e.target.tagName === 'FORM') {
                this.showLoading('İşlem yapılıyor...');
            }
        });
        
        // Show loading on AJAX requests
        if (typeof $ !== 'undefined') {
            $(document).ajaxStart(() => this.showLoading('Veri yükleniyor...'));
            $(document).ajaxStop(() => this.hideLoading());
        }
    }
}

// 🎯 Enhanced Toast Notifications
class ToastManager {
    constructor() {
        this.container = null;
        this.init();
    }
    
    init() {
        this.createContainer();
    }
    
    createContainer() {
        this.container = document.createElement('div');
        this.container.id = 'toast-container';
        this.container.className = 'toast-container';
        this.container.style.cssText = `
            position: fixed;
            top: 20px;
            right: 20px;
            z-index: 10000;
            display: flex;
            flex-direction: column;
            gap: 10px;
        `;
        document.body.appendChild(this.container);
    }
    
    show(message, type = 'info', duration = 3000) {
        const toast = document.createElement('div');
        toast.className = `toast toast-${type} fade-in`;
        toast.style.cssText = `
            background: ${this.getTypeColor(type)};
            color: white;
            padding: 1rem 1.5rem;
            border-radius: 8px;
            box-shadow: 0 4px 12px rgba(0,0,0,0.15);
            max-width: 300px;
            word-wrap: break-word;
        `;
        toast.textContent = message;
        
        this.container.appendChild(toast);
        
        setTimeout(() => {
            toast.style.opacity = '0';
            toast.style.transform = 'translateX(100%)';
            setTimeout(() => toast.remove(), 300);
        }, duration);
    }
    
    getTypeColor(type) {
        const colors = {
            success: '#10b981',
            error: '#ef4444',
            warning: '#f59e0b',
            info: '#3b82f6'
        };
        return colors[type] || colors.info;
    }
}

// 🎯 Initialize Modern UX
const modernUX = new ModernUX();
const loadingManager = new LoadingManager();
const toastManager = new ToastManager();

// 🎯 Global Functions
window.showLoading = (message) => loadingManager.showLoading(message);
window.hideLoading = () => loadingManager.hideLoading();
window.showToast = (message, type, duration) => toastManager.show(message, type, duration);

// 🎯 Submenu handling moved to ultra-modern-menu.js

// Global Arama Sistemi - Gelişmiş Versiyon
$(document).ready(function() {
    let searchTimeout;
    const searchInput = $('#globalSearchInput');
    const searchForm = $('#globalSearchForm');
    
    // Arama geçmişini yükle
    loadSearchHistory();
    
    // Arama input'u değiştiğinde
    searchInput.on('input', function() {
        const query = $(this).val().trim();
        
        clearTimeout(searchTimeout);
        
        if (query.length >= 2) {
            searchTimeout = setTimeout(() => {
                performGlobalSearch(query);
            }, 300);
        } else if (query.length === 0) {
            showSearchSuggestions();
        } else {
            hideSearchResults();
        }
    });
    
    // Form submit
    searchForm.on('submit', function(e) {
        e.preventDefault();
        const query = searchInput.val().trim();
        if (query.length >= 2) {
            performGlobalSearch(query);
            saveSearchHistory(query);
        }
    });
    
    // Enter tuşu ile arama
    searchInput.on('keydown', function(e) {
        if (e.key === 'Enter') {
            const query = $(this).val().trim();
            if (query.length >= 2) {
                performGlobalSearch(query);
                saveSearchHistory(query);
            }
        }
    });
    
    // Sayfa herhangi bir yerine tıklandığında sonuçları gizle
    $(document).on('click', function(e) {
        if (!$(e.target).closest('.global-search-container').length) {
            hideSearchResults();
        }
    });
    
    // Arama input'una focus olduğunda önerileri göster
    searchInput.on('focus', function() {
        const query = $(this).val().trim();
        if (query.length === 0) {
            showSearchSuggestions();
        }
    });
});

function performGlobalSearch(query) {
    $.get('/Home/GlobalSearch', { q: query })
        .done(function(response) {
            if (response.success) {
                displaySearchResults(response.data, query);
            } else {
                showAlert('warning', response.message);
            }
        })
        .fail(function() {
            showAlert('danger', 'Arama sırasında bir hata oluştu.');
        });
}

function displaySearchResults(data, query) {
    // Mevcut sonuçları temizle
    $('.global-search-results').remove();
    
    const results = [];
    
    // Danışanlar
    if (data.danisanlar && data.danisanlar.length > 0) {
        results.push('<div class="search-section"><h6 class="text-muted mb-2">👤 Danışanlar</h6>');
        data.danisanlar.forEach(item => {
            results.push(`<a href="${item.url}" class="search-item d-block p-2 text-decoration-none border-bottom">
                <div class="fw-bold">${highlightText(item.ad, query)}</div>
                <small class="text-muted">${item.tip}</small>
            </a>`);
        });
        results.push('</div>');
    }
    
    // Terapistler
    if (data.terapistler && data.terapistler.length > 0) {
        results.push('<div class="search-section"><h6 class="text-muted mb-2">👨‍⚕️ Terapistler</h6>');
        data.terapistler.forEach(item => {
            results.push(`<a href="${item.url}" class="search-item d-block p-2 text-decoration-none border-bottom">
                <div class="fw-bold">${highlightText(item.ad, query)}</div>
                <small class="text-muted">${item.tip}</small>
            </a>`);
        });
        results.push('</div>');
    }
    
    // Randevular
    if (data.randevular && data.randevular.length > 0) {
        results.push('<div class="search-section"><h6 class="text-muted mb-2">📅 Randevular</h6>');
        data.randevular.forEach(item => {
            results.push(`<a href="${item.url}" class="search-item d-block p-2 text-decoration-none border-bottom">
                <div class="fw-bold">${highlightText(item.ad, query)}</div>
                <small class="text-muted">${item.tip}</small>
            </a>`);
        });
        results.push('</div>');
    }
    
    if (results.length === 0) {
        results.push('<div class="p-3 text-center text-muted">Sonuç bulunamadı.</div>');
    }
    
    // Sonuçları göster
    const searchContainer = $('#globalSearchInput').closest('.input-group');
    searchContainer.after(`
        <div class="global-search-results position-absolute bg-white border rounded shadow-lg" 
             style="top: 100%; left: 0; right: 0; z-index: 1000; max-height: 400px; overflow-y: auto;">
            ${results.join('')}
        </div>
    `);
}

function highlightText(text, query) {
    const regex = new RegExp(`(${query})`, 'gi');
    return text.replace(regex, '<mark>$1</mark>');
}

function hideSearchResults() {
    $('.global-search-results').remove();
}

// Arama geçmişini kaydet
function saveSearchHistory(query) {
    try {
        let history = JSON.parse(localStorage.getItem('searchHistory') || '[]');
        
        // Aynı aramayı tekrar ekleme
        history = history.filter(item => item.query !== query);
        
        // Yeni aramayı başa ekle
        history.unshift({
            query: query,
            timestamp: new Date().toISOString(),
            count: 1
        });
        
        // Son 20 aramayı tut
        history = history.slice(0, 20);
        
        localStorage.setItem('searchHistory', JSON.stringify(history));
    } catch (e) {
        console.error('Arama geçmişi kaydedilemedi:', e);
    }
}

// Arama geçmişini yükle
function loadSearchHistory() {
    try {
        const history = JSON.parse(localStorage.getItem('searchHistory') || '[]');
        return history;
    } catch (e) {
        console.error('Arama geçmişi yüklenemedi:', e);
        return [];
    }
}

// Arama önerilerini göster
function showSearchSuggestions() {
    const history = loadSearchHistory();
    const favorites = loadFavoriteSearches();
    
    // Mevcut sonuçları temizle
    $('.global-search-results').remove();
    
    let suggestions = [];
    
    // Favori aramalar
    if (favorites.length > 0) {
        suggestions.push('<div class="search-section"><h6 class="text-muted mb-2">⭐ Favori Aramalar</h6>');
        favorites.forEach(item => {
            suggestions.push(`<div class="search-item d-flex justify-content-between align-items-center p-2 border-bottom">
                <a href="#" class="text-decoration-none flex-grow-1" onclick="performSearchFromHistory('${item.query}')">
                    <div class="fw-bold">${item.query}</div>
                    <small class="text-muted">${item.category}</small>
                </a>
                <button class="btn btn-sm btn-outline-danger" onclick="removeFavoriteSearch('${item.query}')" title="Favorilerden kaldır">
                    <i class="fas fa-heart-broken"></i>
                </button>
            </div>`);
        });
        suggestions.push('</div>');
    }
    
    // Son aramalar
    if (history.length > 0) {
        suggestions.push('<div class="search-section"><h6 class="text-muted mb-2">🕒 Son Aramalar</h6>');
        history.slice(0, 5).forEach(item => {
            const timeAgo = getTimeAgo(new Date(item.timestamp));
            suggestions.push(`<div class="search-item d-flex justify-content-between align-items-center p-2 border-bottom">
                <a href="#" class="text-decoration-none flex-grow-1" onclick="performSearchFromHistory('${item.query}')">
                    <div class="fw-bold">${item.query}</div>
                    <small class="text-muted">${timeAgo}</small>
                </a>
                <button class="btn btn-sm btn-outline-primary" onclick="addToFavorites('${item.query}')" title="Favorilere ekle">
                    <i class="fas fa-heart"></i>
                </button>
            </div>`);
        });
        suggestions.push('</div>');
    }
    
    // Hızlı filtreler
    suggestions.push('<div class="search-section"><h6 class="text-muted mb-2">🔍 Hızlı Filtreler</h6>');
    suggestions.push(`<div class="search-item d-flex flex-wrap gap-1 p-2">
        <span class="badge bg-primary cursor-pointer" onclick="performSearchFromHistory('bugün')">Bugün</span>
        <span class="badge bg-success cursor-pointer" onclick="performSearchFromHistory('bu hafta')">Bu Hafta</span>
        <span class="badge bg-info cursor-pointer" onclick="performSearchFromHistory('aktif')">Aktif</span>
        <span class="badge bg-warning cursor-pointer" onclick="performSearchFromHistory('bekleyen')">Bekleyen</span>
        <span class="badge bg-danger cursor-pointer" onclick="performSearchFromHistory('iptal')">İptal</span>
    </div>`);
    suggestions.push('</div>');
    
    if (suggestions.length > 0) {
        const searchContainer = $('.global-search');
        const resultsHtml = `<div class="global-search-results position-absolute bg-white border rounded shadow-lg" style="width: 100%; max-height: 400px; overflow-y: auto; z-index: 1000; top: 100%; left: 0;">
            ${suggestions.join('')}
        </div>`;
        searchContainer.append(resultsHtml);
    }
}

// Favori aramaları kaydet
function addToFavorites(query) {
    try {
        let favorites = JSON.parse(localStorage.getItem('favoriteSearches') || '[]');
        
        // Aynı aramayı tekrar ekleme
        if (!favorites.find(item => item.query === query)) {
            favorites.push({
                query: query,
                category: 'Manuel',
                timestamp: new Date().toISOString()
            });
            
            localStorage.setItem('favoriteSearches', JSON.stringify(favorites));
            showToast('success', 'Arama favorilere eklendi!');
        }
    } catch (e) {
        console.error('Favori arama kaydedilemedi:', e);
    }
}

// Favori aramaları yükle
function loadFavoriteSearches() {
    try {
        return JSON.parse(localStorage.getItem('favoriteSearches') || '[]');
    } catch (e) {
        console.error('Favori aramalar yüklenemedi:', e);
        return [];
    }
}

// Favori aramadan kaldır
function removeFavoriteSearch(query) {
    try {
        let favorites = JSON.parse(localStorage.getItem('favoriteSearches') || '[]');
        favorites = favorites.filter(item => item.query !== query);
        localStorage.setItem('favoriteSearches', JSON.stringify(favorites));
        showSearchSuggestions(); // Önerileri yenile
        showToast('info', 'Arama favorilerden kaldırıldı!');
    } catch (e) {
        console.error('Favori arama kaldırılamadı:', e);
    }
}

// Geçmişten arama yap
function performSearchFromHistory(query) {
    $('#globalSearchInput').val(query);
    performGlobalSearch(query);
    saveSearchHistory(query);
    hideSearchResults();
}

// Zaman önce hesapla
function getTimeAgo(date) {
    const now = new Date();
    const diffInSeconds = Math.floor((now - date) / 1000);
    
    if (diffInSeconds < 60) return 'Az önce';
    if (diffInSeconds < 3600) return `${Math.floor(diffInSeconds / 60)} dk önce`;
    if (diffInSeconds < 86400) return `${Math.floor(diffInSeconds / 3600)} saat önce`;
    if (diffInSeconds < 2592000) return `${Math.floor(diffInSeconds / 86400)} gün önce`;
    
    return date.toLocaleDateString('tr-TR');
}

// Dark Mode Toggle
function toggleDarkMode() {
    const html = document.documentElement;
    const currentTheme = html.getAttribute('data-bs-theme');
    const newTheme = currentTheme === 'dark' ? 'light' : 'dark';
    
    html.setAttribute('data-bs-theme', newTheme);
    localStorage.setItem('theme', newTheme);
    
    // Update toggle button
    const toggleBtn = document.getElementById('darkModeToggle');
    if (toggleBtn) {
        toggleBtn.innerHTML = newTheme === 'dark' ? 
            '<i class="fas fa-sun"></i>' : 
            '<i class="fas fa-moon"></i>';
    }
}

// Initialize dark mode from localStorage
function initializeDarkMode() {
    const savedTheme = localStorage.getItem('theme') || 'light';
    document.documentElement.setAttribute('data-bs-theme', savedTheme);
    
    const toggleBtn = document.getElementById('darkModeToggle');
    if (toggleBtn) {
        toggleBtn.innerHTML = savedTheme === 'dark' ? 
            '<i class="fas fa-sun"></i>' : 
            '<i class="fas fa-moon"></i>';
    }
}

// Toast Notification System
function showToast(message, type = 'info', duration = 5000) {
    const toastContainer = document.getElementById('toastContainer') || createToastContainer();
    
    const toast = document.createElement('div');
    toast.className = `toast show bg-${type} text-white`;
    toast.innerHTML = `
        <div class="toast-body">
            <i class="fas fa-${getToastIcon(type)} me-2"></i>
            ${message}
        </div>
    `;
    
    toastContainer.appendChild(toast);
    
    setTimeout(() => {
        toast.remove();
    }, duration);
}

function createToastContainer() {
    const container = document.createElement('div');
    container.id = 'toastContainer';
    container.className = 'toast-container';
    document.body.appendChild(container);
    return container;
}

function getToastIcon(type) {
    const icons = {
        'success': 'check-circle',
        'error': 'exclamation-circle',
        'warning': 'exclamation-triangle',
        'info': 'info-circle'
    };
    return icons[type] || 'info-circle';
}

// Loading Spinner
function showLoading(element) {
    if (element) {
        element.disabled = true;
        element.innerHTML = '<span class="loading-spinner"></span> Yükleniyor...';
    }
}

function hideLoading(element, originalText) {
    if (element) {
        element.disabled = false;
        element.innerHTML = originalText;
    }
}

// AJAX Helper
function ajaxRequest(url, options = {}) {
    const defaultOptions = {
        method: 'GET',
        headers: {
            'Content-Type': 'application/json',
            'RequestVerificationToken': document.querySelector('input[name="__RequestVerificationToken"]')?.value
        }
    };
    
    const finalOptions = { ...defaultOptions, ...options };
    
    return fetch(url, finalOptions)
        .then(response => {
            if (!response.ok) {
                throw new Error(`HTTP error! status: ${response.status}`);
            }
            return response.json();
        })
        .catch(error => {
            console.error('AJAX Error:', error);
            showToast('Bir hata oluştu. Lütfen tekrar deneyin.', 'error');
            throw error;
        });
}

// Form Validation Enhancement
function enhanceFormValidation() {
    const forms = document.querySelectorAll('form[data-validate]');
    
    forms.forEach(form => {
        form.addEventListener('submit', function(e) {
            if (!form.checkValidity()) {
                e.preventDefault();
                e.stopPropagation();
                
                // Show first error
                const firstInvalid = form.querySelector(':invalid');
                if (firstInvalid) {
                    firstInvalid.focus();
                    showToast('Lütfen tüm zorunlu alanları doldurun.', 'warning');
                }
            }
            
            form.classList.add('was-validated');
        });
    });
}

// Table Enhancement
function enhanceTables() {
    const tables = document.querySelectorAll('.table');
    
    tables.forEach(table => {
        // Add hover effect
        table.classList.add('table-hover');
        
        // Add responsive wrapper if not exists
        if (!table.parentElement.classList.contains('table-responsive')) {
            const wrapper = document.createElement('div');
            wrapper.className = 'table-responsive';
            table.parentNode.insertBefore(wrapper, table);
            wrapper.appendChild(table);
        }
    });
}

// Search Enhancement
function enhanceSearch() {
    const searchInputs = document.querySelectorAll('input[data-search]');
    
    searchInputs.forEach(input => {
        let timeout;
        
        input.addEventListener('input', function() {
            clearTimeout(timeout);
            timeout = setTimeout(() => {
                const searchTerm = this.value.trim();
                const targetTable = document.querySelector(this.dataset.search);
                
                if (targetTable && searchTerm) {
                    filterTable(targetTable, searchTerm);
                }
            }, 300);
        });
    });
}

function filterTable(table, searchTerm) {
    const rows = table.querySelectorAll('tbody tr');
    const term = searchTerm.toLowerCase();
    
    rows.forEach(row => {
        const text = row.textContent.toLowerCase();
        row.style.display = text.includes(term) ? '' : 'none';
    });
}

// Date Picker Enhancement
function enhanceDatePickers() {
    const dateInputs = document.querySelectorAll('input[type="date"]');
    
    dateInputs.forEach(input => {
        // Set max date to today for date inputs
        if (input.dataset.maxToday === 'true') {
            input.max = new Date().toISOString().split('T')[0];
        }
        
        // Set min date to today for future dates
        if (input.dataset.minToday === 'true') {
            input.min = new Date().toISOString().split('T')[0];
        }
    });
}

// Auto-save functionality
function enableAutoSave() {
    const forms = document.querySelectorAll('form[data-autosave]');
    
    forms.forEach(form => {
        const inputs = form.querySelectorAll('input, select, textarea');
        let timeout;
        
        inputs.forEach(input => {
            input.addEventListener('input', function() {
                clearTimeout(timeout);
                timeout = setTimeout(() => {
                    saveFormData(form);
                }, 1000);
            });
        });
    });
}

function saveFormData(form) {
    const formData = new FormData(form);
    const data = Object.fromEntries(formData);
    
    localStorage.setItem(`autosave_${form.id || 'form'}`, JSON.stringify(data));
    showToast('Form verileri otomatik kaydedildi.', 'info', 2000);
}

function loadFormData(form) {
    const saved = localStorage.getItem(`autosave_${form.id || 'form'}`);
    if (saved) {
        const data = JSON.parse(saved);
        Object.keys(data).forEach(key => {
            const input = form.querySelector(`[name="${key}"]`);
            if (input) {
                input.value = data[key];
            }
        });
    }
}

// Initialize all enhancements
document.addEventListener('DOMContentLoaded', function() {
    initializeDarkMode();
    enhanceFormValidation();
    enhanceTables();
    enhanceSearch();
    enhanceDatePickers();
    enableAutoSave();
    
    // Add fade-in animation to cards
    const cards = document.querySelectorAll('.card');
    cards.forEach((card, index) => {
        card.style.animationDelay = `${index * 0.1}s`;
        card.classList.add('fade-in');
    });
    
    // Alert'leri toast'a çevirme - kaldırıldı
});

// Export functions for global use
// Drag & Drop Sistemi
function initializeDragAndDrop() {
    // Randevu kartları için drag & drop
    const draggableItems = document.querySelectorAll('.draggable');
    const dropZones = document.querySelectorAll('.drop-zone');
    
    draggableItems.forEach(item => {
        item.setAttribute('draggable', true);
        
        item.addEventListener('dragstart', function(e) {
            e.dataTransfer.setData('text/plain', this.dataset.id);
            this.classList.add('dragging');
        });
        
        item.addEventListener('dragend', function() {
            this.classList.remove('dragging');
        });
    });
    
    dropZones.forEach(zone => {
        zone.addEventListener('dragover', function(e) {
            e.preventDefault();
            this.classList.add('drag-over');
        });
        
        zone.addEventListener('dragleave', function() {
            this.classList.remove('drag-over');
        });
        
        zone.addEventListener('drop', function(e) {
            e.preventDefault();
            this.classList.remove('drag-over');
            
            const itemId = e.dataTransfer.getData('text/plain');
            const draggedItem = document.querySelector(`[data-id="${itemId}"]`);
            
            if (draggedItem && this.dataset.accept === draggedItem.dataset.type) {
                handleDrop(draggedItem, this);
            }
        });
    });
}

function handleDrop(draggedItem, dropZone) {
    const itemId = draggedItem.dataset.id;
    const dropZoneId = dropZone.dataset.zone;
    
    // AJAX ile drop işlemini backend'e bildir
    $.post('/AjaxApi/HandleDrop', {
        itemId: itemId,
        dropZoneId: dropZoneId,
        itemType: draggedItem.dataset.type
    })
    .done(function(response) {
        if (response.success) {
            showToast('success', 'Öğe başarıyla taşındı!');
            // UI'ı güncelle
            updateUIAfterDrop(draggedItem, dropZone);
        } else {
            showToast('error', response.message || 'Taşıma işlemi başarısız!');
        }
    })
    .fail(function() {
        showToast('error', 'Taşıma sırasında hata oluştu!');
    });
}

function updateUIAfterDrop(draggedItem, dropZone) {
    // Animasyonlu taşıma efekti
    const rect = dropZone.getBoundingClientRect();
    const itemRect = draggedItem.getBoundingClientRect();
    
    draggedItem.style.position = 'fixed';
    draggedItem.style.top = itemRect.top + 'px';
    draggedItem.style.left = itemRect.left + 'px';
    draggedItem.style.width = itemRect.width + 'px';
    draggedItem.style.height = itemRect.height + 'px';
    draggedItem.style.zIndex = '9999';
    
    // Animasyonlu taşıma
    requestAnimationFrame(() => {
        draggedItem.style.transition = 'all 0.3s ease';
        draggedItem.style.top = rect.top + 'px';
        draggedItem.style.left = rect.left + 'px';
        draggedItem.style.width = rect.width + 'px';
        draggedItem.style.height = rect.height + 'px';
        
        setTimeout(() => {
            draggedItem.style.position = '';
            draggedItem.style.transition = '';
            draggedItem.style.zIndex = '';
            draggedItem.style.top = '';
            draggedItem.style.left = '';
            draggedItem.style.width = '';
            draggedItem.style.height = '';
            
            // Öğeyi yeni konuma yerleştir
            dropZone.appendChild(draggedItem);
        }, 300);
    });
}

// Sortable Tables
function initializeSortableTables() {
    const sortableTables = document.querySelectorAll('.sortable-table');
    
    sortableTables.forEach(table => {
        const headers = table.querySelectorAll('th[data-sort]');
        
        headers.forEach(header => {
            header.addEventListener('click', function() {
                const column = this.dataset.sort;
                const direction = this.dataset.direction === 'asc' ? 'desc' : 'asc';
                
                // Tüm header'lardan active class'ını kaldır
                headers.forEach(h => h.classList.remove('sort-active'));
                
                // Bu header'a active class'ını ekle
                this.classList.add('sort-active');
                this.dataset.direction = direction;
                
                // Sıralama ikonunu güncelle
                updateSortIcon(this, direction);
                
                // Tabloyu sırala
                sortTable(table, column, direction);
            });
        });
    });
}

function updateSortIcon(header, direction) {
    // Mevcut ikonları temizle
    header.querySelectorAll('.sort-icon').forEach(icon => icon.remove());
    
    // Yeni ikon ekle
    const icon = document.createElement('i');
    icon.className = `fas fa-sort-${direction === 'asc' ? 'up' : 'down'} sort-icon ms-1`;
    header.appendChild(icon);
}

function sortTable(table, column, direction) {
    const tbody = table.querySelector('tbody');
    const rows = Array.from(tbody.querySelectorAll('tr'));
    
    rows.sort((a, b) => {
        const aValue = a.querySelector(`[data-${column}]`)?.dataset[column] || '';
        const bValue = b.querySelector(`[data-${column}]`)?.dataset[column] || '';
        
        if (direction === 'asc') {
            return aValue.localeCompare(bValue, 'tr');
        } else {
            return bValue.localeCompare(aValue, 'tr');
        }
    });
    
    // Sıralanmış satırları tabloya ekle
    rows.forEach(row => tbody.appendChild(row));
}

// Lazy Loading Sistemi
function initializeLazyLoading() {
    // Intersection Observer ile lazy loading
    const lazyElements = document.querySelectorAll('[data-lazy]');
    
    if ('IntersectionObserver' in window) {
        const lazyObserver = new IntersectionObserver((entries, observer) => {
            entries.forEach(entry => {
                if (entry.isIntersecting) {
                    const element = entry.target;
                    loadLazyElement(element);
                    observer.unobserve(element);
                }
            });
        }, {
            rootMargin: '50px 0px',
            threshold: 0.1
        });
        
        lazyElements.forEach(element => {
            lazyObserver.observe(element);
        });
    } else {
        // Fallback: Tüm elementleri hemen yükle
        lazyElements.forEach(element => {
            loadLazyElement(element);
        });
    }
}

function loadLazyElement(element) {
    const lazyType = element.dataset.lazy;
    const lazyUrl = element.dataset.url;
    const lazyParams = element.dataset.params;
    
    switch (lazyType) {
        case 'image':
            loadLazyImage(element, lazyUrl);
            break;
        case 'content':
            loadLazyContent(element, lazyUrl, lazyParams);
            break;
        case 'table':
            loadLazyTable(element, lazyUrl, lazyParams);
            break;
        case 'chart':
            loadLazyChart(element, lazyUrl, lazyParams);
            break;
        default:
            console.warn('Bilinmeyen lazy loading türü:', lazyType);
    }
}

function loadLazyImage(element, url) {
    if (!url) return;
    
    element.classList.add('loading-shimmer');
    
    const img = new Image();
    img.onload = function() {
        element.src = url;
        element.classList.remove('loading-shimmer');
        element.classList.add('fade-in');
    };
    img.onerror = function() {
        element.classList.remove('loading-shimmer');
        element.classList.add('error-placeholder');
    };
    img.src = url;
}

function loadLazyContent(element, url, params) {
    if (!url) return;
    
    element.innerHTML = '<div class="skeleton skeleton-text"></div><div class="skeleton skeleton-text"></div><div class="skeleton skeleton-text"></div>';
    
    $.get(url, params)
        .done(function(response) {
            element.innerHTML = response;
            element.classList.add('fade-in');
        })
        .fail(function() {
            element.innerHTML = '<div class="alert alert-danger">İçerik yüklenemedi</div>';
        });
}

function loadLazyTable(element, url, params) {
    if (!url) return;
    
    element.innerHTML = `
        <div class="table-responsive">
            <table class="table">
                <thead>
                    <tr>
                        <th class="skeleton skeleton-text"></th>
                        <th class="skeleton skeleton-text"></th>
                        <th class="skeleton skeleton-text"></th>
                        <th class="skeleton skeleton-text"></th>
                    </tr>
                </thead>
                <tbody>
                    <tr><td class="skeleton skeleton-text"></td><td class="skeleton skeleton-text"></td><td class="skeleton skeleton-text"></td><td class="skeleton skeleton-text"></td></tr>
                    <tr><td class="skeleton skeleton-text"></td><td class="skeleton skeleton-text"></td><td class="skeleton skeleton-text"></td><td class="skeleton skeleton-text"></td></tr>
                    <tr><td class="skeleton skeleton-text"></td><td class="skeleton skeleton-text"></td><td class="skeleton skeleton-text"></td><td class="skeleton skeleton-text"></td></tr>
                </tbody>
            </table>
        </div>
    `;
    
    $.get(url, params)
        .done(function(response) {
            element.innerHTML = response;
            element.classList.add('fade-in');
            // Tablo iyileştirmelerini uygula
            enhanceTables();
            initializeSortableTables();
        })
        .fail(function() {
            element.innerHTML = '<div class="alert alert-danger">Tablo yüklenemedi</div>';
        });
}

function loadLazyChart(element, url, params) {
    if (!url) return;
    
    element.innerHTML = '<div class="skeleton skeleton-title"></div><div class="skeleton" style="height: 200px;"></div>';
    
    $.get(url, params)
        .done(function(response) {
            element.innerHTML = response;
            element.classList.add('fade-in');
            // Chart.js varsa yeniden render et
            if (typeof Chart !== 'undefined') {
                Chart.instances.forEach(chart => {
                    chart.resize();
                });
            }
        })
        .fail(function() {
            element.innerHTML = '<div class="alert alert-danger">Grafik yüklenemedi</div>';
        });
}

// Infinite Scroll
function initializeInfiniteScroll() {
    const infiniteScrollContainers = document.querySelectorAll('[data-infinite-scroll]');
    
    infiniteScrollContainers.forEach(container => {
        const loadMoreUrl = container.dataset.loadMoreUrl;
        const pageParam = container.dataset.pageParam || 'page';
        let currentPage = 1;
        let isLoading = false;
        let hasMore = true;
        
        const loadMoreObserver = new IntersectionObserver((entries) => {
            entries.forEach(entry => {
                if (entry.isIntersecting && !isLoading && hasMore) {
                    loadMoreContent(container, loadMoreUrl, pageParam, ++currentPage);
                }
            });
        }, {
            rootMargin: '100px 0px',
            threshold: 0.1
        });
        
        // Load more trigger element
        const loadMoreTrigger = container.querySelector('[data-load-more-trigger]');
        if (loadMoreTrigger) {
            loadMoreObserver.observe(loadMoreTrigger);
        }
    });
}

function loadMoreContent(container, url, pageParam, page) {
    if (!url) return;
    
    const isLoading = container.dataset.loading === 'true';
    if (isLoading) return;
    
    container.dataset.loading = 'true';
    
    const params = {};
    params[pageParam] = page;
    
    $.get(url, params)
        .done(function(response) {
            if (response.success && response.data) {
                const content = response.data.content || response.data;
                const hasMore = response.data.hasMore !== false;
                
                // İçeriği ekle
                const contentContainer = container.querySelector('[data-content-container]');
                if (contentContainer) {
                    contentContainer.insertAdjacentHTML('beforeend', content);
                }
                
                // Loading state'i güncelle
                container.dataset.hasMore = hasMore.toString();
                
                // Yeni elementler için iyileştirmeleri uygula
                enhanceTables();
                initializeSortableTables();
                initializeDragAndDrop();
            }
        })
        .fail(function() {
            showToast('error', 'Daha fazla içerik yüklenemedi');
        })
        .always(function() {
            container.dataset.loading = 'false';
        });
}

// Virtual Scrolling (Büyük listeler için)
function initializeVirtualScrolling() {
    const virtualScrollContainers = document.querySelectorAll('[data-virtual-scroll]');
    
    virtualScrollContainers.forEach(container => {
        const itemHeight = parseInt(container.dataset.itemHeight) || 50;
        const totalItems = parseInt(container.dataset.totalItems) || 0;
        const visibleItems = Math.ceil(container.clientHeight / itemHeight);
        
        let startIndex = 0;
        let endIndex = Math.min(visibleItems + 5, totalItems);
        
        function updateVisibleItems() {
            const scrollTop = container.scrollTop;
            startIndex = Math.floor(scrollTop / itemHeight);
            endIndex = Math.min(startIndex + visibleItems + 10, totalItems);
            
            // Sadece görünür elementleri render et
            renderVisibleItems();
        }
        
        function renderVisibleItems() {
            // Bu fonksiyon container'a göre özelleştirilebilir
            // Örnek: Randevu listesi için
            if (container.dataset.type === 'randevu') {
                loadRandevuItems(startIndex, endIndex);
            }
        }
        
        container.addEventListener('scroll', updateVisibleItems);
        updateVisibleItems();
    });
}

function loadRandevuItems(startIndex, endIndex) {
    // Randevu verilerini AJAX ile yükle
    $.get('/AjaxApi/GetRandevuItems', { start: startIndex, end: endIndex })
        .done(function(response) {
            if (response.success) {
                // Container'ı güncelle
                const container = document.querySelector('[data-virtual-scroll][data-type="randevu"]');
                if (container) {
                    container.innerHTML = response.data;
                }
            }
        });
}

// Service Worker Kayıt
function registerServiceWorker() {
    if ('serviceWorker' in navigator) {
        window.addEventListener('load', function() {
            navigator.serviceWorker.register('/js/sw.js')
                .then(function(registration) {
                    console.log('✅ Service Worker kayıt başarılı:', registration.scope);
                    
                    // Service Worker güncellemelerini dinle
                    registration.addEventListener('updatefound', function() {
                        const newWorker = registration.installing;
                        newWorker.addEventListener('statechange', function() {
                            if (newWorker.state === 'installed' && navigator.serviceWorker.controller) {
                                // Yeni service worker mevcut, kullanıcıya bildir
                                showUpdateNotification();
                            }
                        });
                    });
                })
                .catch(function(error) {
                    console.error('❌ Service Worker kayıt hatası:', error);
                });
        });
    }
}

// Güncelleme bildirimi
function showUpdateNotification() {
    const notification = document.createElement('div');
    notification.className = 'alert alert-info alert-dismissible fade show position-fixed';
    notification.style.cssText = 'top: 20px; right: 20px; z-index: 9999; max-width: 300px;';
    notification.innerHTML = `
        <strong>🔄 Güncelleme Mevcut</strong><br>
        Yeni bir güncelleme mevcut. Sayfayı yenileyin.
        <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
    `;
    
    document.body.appendChild(notification);
    
    // 10 saniye sonra otomatik kaldır
    setTimeout(() => {
        if (notification.parentNode) {
            notification.remove();
        }
    }, 10000);
}

// PWA Kurulum Bildirimi
function showInstallPrompt() {
    let deferredPrompt;
    
    window.addEventListener('beforeinstallprompt', function(e) {
        e.preventDefault();
        deferredPrompt = e;
        
        const installButton = document.createElement('button');
        installButton.className = 'btn btn-primary position-fixed';
        installButton.style.cssText = 'bottom: 20px; right: 20px; z-index: 9999;';
        installButton.innerHTML = '📱 Uygulamayı Kur';
        installButton.onclick = function() {
            deferredPrompt.prompt();
            deferredPrompt.userChoice.then(function(choiceResult) {
                if (choiceResult.outcome === 'accepted') {
                    console.log('✅ PWA kurulumu kabul edildi');
                }
                deferredPrompt = null;
                installButton.remove();
            });
        };
        
        document.body.appendChild(installButton);
        
        // 30 saniye sonra otomatik kaldır
        setTimeout(() => {
            if (installButton.parentNode) {
                installButton.remove();
            }
        }, 30000);
    });
}

// Offline/Online Durumu
function handleOnlineOffline() {
    function updateOnlineStatus() {
        const isOnline = navigator.onLine;
        
        if (isOnline) {
            // Online olduğunda offline verileri senkronize et
            syncOfflineData();
        } else {
            // Offline mod bildirimi
            showToast('warning', 'Offline mod - Değişiklikler senkronize edilecek');
        }
        
        // UI'ı güncelle
        document.body.classList.toggle('offline', !isOnline);
    }
    
    window.addEventListener('online', updateOnlineStatus);
    window.addEventListener('offline', updateOnlineStatus);
    updateOnlineStatus();
}

// Offline veri senkronizasyonu
function syncOfflineData() {
    // IndexedDB'den offline verileri al ve senkronize et
    // Bu implementasyon IndexedDB kullanımına göre değişebilir
    console.log('🔄 Offline veriler senkronize ediliyor...');
}

// Document Ready - Service Worker ve PWA desteği ekle
$(document).ready(function() {
    // Service Worker ve PWA desteği
    registerServiceWorker();
    showInstallPrompt();
    handleOnlineOffline();
});

window.AppUtils = {
    showToast,
    showLoading,
    hideLoading,
    ajaxRequest,
    toggleDarkMode,
    filterTable,
    initializeDragAndDrop,
    initializeSortableTables,
    initializeLazyLoading,
    initializeInfiniteScroll,
    initializeVirtualScrolling,
    registerServiceWorker,
    showInstallPrompt,
    handleOnlineOffline
};

// ============================================================
// 🔔 REAL-TIME BİLDİRİM SİSTEMİ - SIGNALR
// ============================================================

let randevuConnection = null;

// 📡 SignalR bağlantısını başlat
function initializeSignalR() {
    // Sadece authenticated kullanıcılar için
    const isAuthenticated = document.body.getAttribute('data-user-authenticated') === 'true';
    if (!isAuthenticated) {
        console.log('👤 Kullanıcı giriş yapmamış, SignalR bağlantısı kurulmayacak');
        return;
    }
    
    randevuConnection = new signalR.HubConnectionBuilder()
        .withUrl("/randevuHub")
        .withAutomaticReconnect([0, 2000, 5000, 10000, 30000]) // Otomatik yeniden bağlanma
        .configureLogging(signalR.LogLevel.Information)
        .build();
    
    // 🔌 Bağlantı durumu event'leri
    randevuConnection.onreconnecting((error) => {
        console.warn('⚠️ SignalR yeniden bağlanıyor...', error);
        showNotification('Bağlantı yeniden kuruluyor...', 'warning', 2000);
    });
    
    randevuConnection.onreconnected((connectionId) => {
        console.log('✅ SignalR yeniden bağlandı:', connectionId);
        showNotification('Bağlantı yeniden kuruldu', 'success', 2000);
    });
    
    randevuConnection.onclose((error) => {
        console.error('❌ SignalR bağlantısı kapandı:', error);
        showNotification('Bağlantı kesildi', 'danger', 3000);
        
        // 30 saniye sonra tekrar bağlanmayı dene
        setTimeout(() => {
            console.log('🔄 SignalR yeniden başlatılıyor...');
            startSignalRConnection();
        }, 30000);
    });
    
    // 📋 Randevu event'leri
    randevuConnection.on("RandevuCreated", (randevuId, randevuData) => {
        console.log('📅 Yeni randevu:', randevuId, randevuData);
        // Takvimi güncelle (eğer takvim varsa)
        if (typeof window.refreshTakvim === 'function') {
            window.refreshTakvim();
        }
    });
    
    randevuConnection.on("RandevuUpdated", (randevuId, randevuData) => {
        console.log('📝 Randevu güncellendi:', randevuId, randevuData);
        // Takvimi güncelle
        if (typeof window.refreshTakvim === 'function') {
            window.refreshTakvim();
        }
    });
    
    randevuConnection.on("RandevuDeleted", (randevuId) => {
        console.log('🗑️ Randevu silindi:', randevuId);
        // Debounce ile takvim yenile
        if (window.refreshTimeout) {
            clearTimeout(window.refreshTimeout);
        }
        window.refreshTimeout = setTimeout(() => {
            if (typeof window.refreshTakvim === 'function') {
                window.refreshTakvim();
            }
        }, 500); // 500ms bekle
    });
    
    // 🔔 Bildirim event'leri
    randevuConnection.on("RandevuDurumDegisti", (data) => {
        console.log('📢 Randevu durum değişti:', data);
        showRandevuNotification(data);
        
        // Takvimi güncelle
        if (typeof window.refreshTakvim === 'function') {
            window.refreshTakvim();
        }
    });
    
    randevuConnection.on("RandevuIptal", (data) => {
        console.log('❌ Randevu iptal:', data);
        showRandevuNotification(data, 'danger');
        
        // Takvimi güncelle
        if (typeof window.refreshTakvim === 'function') {
            window.refreshTakvim();
        }
    });
    
    randevuConnection.on("RandevuOnaylandi", (data) => {
        console.log('✅ Randevu onaylandı:', data);
        showRandevuNotification(data, 'success');
        
        // Takvimi güncelle
        if (typeof window.refreshTakvim === 'function') {
            window.refreshTakvim();
        }
    });
    
    randevuConnection.on("RandevuTamamlandi", (data) => {
        console.log('⏰ Randevu tamamlandı:', data);
        showRandevuNotification(data, 'info');
        
        // Takvimi güncelle
        if (typeof window.refreshTakvim === 'function') {
            window.refreshTakvim();
        }
    });
    
    // Bağlantıyı başlat
    startSignalRConnection();
}

// 🚀 Bağlantıyı başlat
async function startSignalRConnection() {
    if (!randevuConnection) return;
    
    try {
        await randevuConnection.start();
        console.log('✅ SignalR bağlantısı kuruldu');
    } catch (err) {
        console.error('❌ SignalR bağlantı hatası:', err);
        // 5 saniye sonra tekrar dene
        setTimeout(() => startSignalRConnection(), 5000);
    }
}

// 🔔 Randevu bildirimi göster
function showRandevuNotification(data, type = 'info') {
    const notificationHtml = `
        <div class="alert alert-${type} alert-dismissible fade show shadow-sm mb-2" role="alert" style="animation: slideInRight 0.3s ease;">
            <div class="d-flex align-items-center">
                <i class="fas fa-calendar-check fs-4 me-3"></i>
                <div class="flex-grow-1">
                    <strong>${data.message || 'Bildirim'}</strong>
                    <div class="small text-muted mt-1">
                        ${new Date(data.timestamp).toLocaleTimeString('tr-TR')}
                    </div>
                </div>
                <button type="button" class="btn-close" data-bs-dismiss="alert" aria-label="Close"></button>
            </div>
        </div>
    `;
    
    const container = document.getElementById('notificationContainer');
    if (container) {
        container.insertAdjacentHTML('beforeend', notificationHtml);
        
        // 10 saniye sonra otomatik kapat
        setTimeout(() => {
            const alerts = container.querySelectorAll('.alert');
            if (alerts.length > 0) {
                alerts[0].classList.remove('show');
                setTimeout(() => alerts[0].remove(), 300);
            }
        }, 10000);
        
        // Maksimum 5 bildirim göster
        const allAlerts = container.querySelectorAll('.alert');
        if (allAlerts.length > 5) {
            allAlerts[0].remove();
        }
    }
}

// 📢 Genel bildirim göster
function showNotification(message, type = 'info', duration = 5000) {
    const notificationHtml = `
        <div class="alert alert-${type} alert-dismissible fade show shadow-sm mb-2" role="alert" style="animation: slideInRight 0.3s ease;">
            <div class="d-flex align-items-center">
                <i class="fas fa-info-circle fs-5 me-2"></i>
                <span>${message}</span>
                <button type="button" class="btn-close ms-auto" data-bs-dismiss="alert" aria-label="Close"></button>
            </div>
        </div>
    `;
    
    const container = document.getElementById('notificationContainer');
    if (container) {
        container.insertAdjacentHTML('beforeend', notificationHtml);
        
        // Otomatik kapat
        setTimeout(() => {
            const alerts = container.querySelectorAll('.alert');
            if (alerts.length > 0) {
                alerts[0].classList.remove('show');
                setTimeout(() => alerts[0].remove(), 300);
            }
        }, duration);
    }
}

// CSS animasyonu
const styleSheet = document.createElement("style");
styleSheet.textContent = `
    @@keyframes slideInRight {
        from {
            transform: translateX(100%);
            opacity: 0;
        }
        to {
            transform: translateX(0);
            opacity: 1;
        }
    }
`;
document.head.appendChild(styleSheet);

// Document ready - SignalR'ı başlat
$(document).ready(function() {
    initializeSignalR();
});

// Global olarak erişilebilir yap
window.showRandevuNotification = showRandevuNotification;
window.showNotification = showNotification;
