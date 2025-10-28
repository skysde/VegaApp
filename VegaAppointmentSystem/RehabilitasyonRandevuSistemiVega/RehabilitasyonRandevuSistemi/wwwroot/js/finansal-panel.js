/**
 * 🏦 Finansal Panel JavaScript - Professional Dashboard Management
 * Modern, responsive ve performanslı finansal panel yönetimi
 */

// Global variables
let trendChart = null;
let kategoriChart = null;
let gelirKategoriChart = null;
let giderKategoriChart = null;

// Chart.js default configuration
Chart.defaults.font.family = "'Inter', -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, sans-serif";
Chart.defaults.font.size = 12;
Chart.defaults.color = '#6c757d';

/**
 * 📊 Trend Chart Initialization
 */
function initializeTrendChart() {
    const ctx = document.getElementById('trendChart');
    if (!ctx) return;

    // Parent container'ı kaydet
    const parent = ctx.parentElement;
    
    // Show loading state
    showChartLoading(ctx);

    // Fetch trend data via AJAX
    fetch('/FinansalPanel/GetTrendData?gunSayisi=7')
        .then(response => response.json())
        .then(result => {
            if (result.success) {
                createTrendChart(parent, result.data);
            } else {
                console.error('Trend data fetch error:', result.message);
                showNotification('error', 'Trend verileri yüklenemedi');
                showChartError(parent, 'Trend verileri yüklenemedi');
            }
        })
        .catch(error => {
            console.error('Trend chart error:', error);
            showNotification('error', 'Trend grafiği yüklenirken hata oluştu');
            showChartError(parent, 'Grafik yüklenirken hata oluştu');
        });
}

/**
 * 📊 Create Trend Chart
 */
function createTrendChart(parent, data) {
    // Loading state'i kaldır ve canvas'ı geri yükle
    parent.innerHTML = `<canvas id="trendChart" height="100"></canvas>`;
    
    // Canvas elementini al
    const ctx = document.getElementById('trendChart');
    
    const labels = data.map(item => {
        const date = new Date(item.tarih);
        return date.toLocaleDateString('tr-TR', { month: 'short', day: 'numeric' });
    });

    trendChart = new Chart(ctx, {
        type: 'line',
        data: {
            labels: labels,
            datasets: [
                {
                    label: 'Gelir',
                    data: data.map(item => item.gelir),
                    borderColor: '#28a745',
                    backgroundColor: 'rgba(40, 167, 69, 0.1)',
                    borderWidth: 3,
                    fill: true,
                    tension: 0.4
                },
                {
                    label: 'Gider',
                    data: data.map(item => item.gider),
                    borderColor: '#dc3545',
                    backgroundColor: 'rgba(220, 53, 69, 0.1)',
                    borderWidth: 3,
                    fill: true,
                    tension: 0.4
                },
                {
                    label: 'Net Kar',
                    data: data.map(item => item.netKar),
                    borderColor: '#007bff',
                    backgroundColor: 'rgba(0, 123, 255, 0.1)',
                    borderWidth: 3,
                    fill: true,
                    tension: 0.4
                }
            ]
        },
        options: {
            responsive: true,
            maintainAspectRatio: false,
            plugins: {
                legend: {
                    position: 'top',
                    labels: {
                        usePointStyle: true,
                        padding: 20
                    }
                },
                tooltip: {
                    mode: 'index',
                    intersect: false,
                    backgroundColor: 'rgba(0, 0, 0, 0.8)',
                    titleColor: 'white',
                    bodyColor: 'white',
                    borderColor: '#007bff',
                    borderWidth: 1
                }
            },
            scales: {
                x: {
                    grid: {
                        display: false
                    },
                    ticks: {
                        color: '#6c757d'
                    }
                },
                y: {
                    beginAtZero: true,
                    grid: {
                        color: '#e9ecef'
                    },
                    ticks: {
                        color: '#6c757d',
                        callback: function(value) {
                            return '₺' + value.toLocaleString('tr-TR');
                        }
                    }
                }
            },
            interaction: {
                mode: 'nearest',
                axis: 'x',
                intersect: false
            }
        }
    });
}

/**
 * 📊 Kategori Charts Initialization
 */
function initializeKategoriCharts() {
    // Fetch kategori data
    fetch('/FinansalPanel/GetKategoriDagilimi')
        .then(response => response.json())
        .then(result => {
            if (result.success) {
                createKategoriCharts(result.data);
            } else {
                console.error('Kategori data fetch error:', result.message);
                showNotification('error', 'Kategori verileri yüklenemedi');
            }
        })
        .catch(error => {
            console.error('Kategori charts error:', error);
            showNotification('error', 'Kategori grafikleri yüklenirken hata oluştu');
        });
}

/**
 * 📊 Create Kategori Charts
 */
function createKategoriCharts(data) {
    // Gelir Kategorileri Chart
    const gelirCtx = document.getElementById('gelirKategoriChart');
    if (gelirCtx && data.gelirKategorileri) {
        createPieChart(gelirCtx, data.gelirKategorileri, 'Gelir Kategorileri');
    }

    // Gider Kategorileri Chart
    const giderCtx = document.getElementById('giderKategoriChart');
    if (giderCtx && data.giderKategorileri) {
        createPieChart(giderCtx, data.giderKategorileri, 'Gider Kategorileri');
    }
}

/**
 * 📊 Create Pie Chart
 */
function createPieChart(ctx, data, title) {
    const colors = [
        '#007bff', '#28a745', '#dc3545', '#ffc107', '#17a2b8',
        '#6f42c1', '#fd7e14', '#20c997', '#e83e8c', '#6c757d'
    ];

    new Chart(ctx, {
        type: 'doughnut',
        data: {
            labels: data.map(item => item.kategori),
            datasets: [{
                data: data.map(item => item.tutar),
                backgroundColor: data.map((item, index) => item.renk || colors[index % colors.length]),
                borderWidth: 2,
                borderColor: '#fff'
            }]
        },
        options: {
            responsive: true,
            maintainAspectRatio: false,
            plugins: {
                legend: {
                    position: 'bottom',
                    labels: {
                        usePointStyle: true,
                        padding: 15,
                        generateLabels: function(chart) {
                            const data = chart.data;
                            if (data.labels.length && data.datasets.length) {
                                return data.labels.map((label, i) => {
                                    const dataset = data.datasets[0];
                                    const value = dataset.data[i];
                                    const total = dataset.data.reduce((a, b) => a + b, 0);
                                    const percentage = ((value / total) * 100).toFixed(1);
                                    
                                    return {
                                        text: `${label}: ₺${value.toLocaleString('tr-TR')} (${percentage}%)`,
                                        fillStyle: dataset.backgroundColor[i],
                                        strokeStyle: dataset.borderColor,
                                        lineWidth: dataset.borderWidth,
                                        pointStyle: 'circle',
                                        hidden: false,
                                        index: i
                                    };
                                });
                            }
                            return [];
                        }
                    }
                },
                tooltip: {
                    callbacks: {
                        label: function(context) {
                            const label = context.label || '';
                            const value = context.parsed;
                            const total = context.dataset.data.reduce((a, b) => a + b, 0);
                            const percentage = ((value / total) * 100).toFixed(1);
                            return `${label}: ₺${value.toLocaleString('tr-TR')} (${percentage}%)`;
                        }
                    }
                }
            }
        }
    });
}

/**
 * 📋 Tab Events Initialization
 */
function initializeTabEvents() {
    const tabButtons = document.querySelectorAll('#finansalTabs button[data-bs-toggle="tab"]');
    
    tabButtons.forEach(button => {
        button.addEventListener('shown.bs.tab', function(event) {
            const targetTab = event.target.getAttribute('data-bs-target');
            
            // Lazy loading for tab content
            switch(targetTab) {
                case '#cari':
                    loadCariData();
                    break;
                case '#odeme':
                    loadOdemeData();
                    break;
                case '#gider-gelir':
                    loadGiderGelirData();
                    break;
            }
        });
    });
}

/**
 * 📋 Load Cari Data
 */
function loadCariData() {
    const tableBody = document.querySelector('#cariTable tbody');
    if (!tableBody) return;

    showLoading('#cari');
    
    fetch('/FinansalPanel/GetCariData?page=1&pageSize=20')
        .then(response => response.json())
        .then(result => {
            if (result.success) {
                updateCariTable(result.data.items);
            } else {
                showNotification('error', 'Cari veriler yüklenemedi');
                showTableError(tableBody, 6, 'Veri yüklenirken hata oluştu');
            }
        })
        .catch(error => {
            console.error('Cari data error:', error);
            showNotification('error', 'Cari veriler yüklenirken hata oluştu');
            showTableError(tableBody, 6, 'Veri yüklenirken hata oluştu');
        })
        .finally(() => {
            hideLoading('#cari');
        });
}

/**
 * 📋 Update Cari Table
 */
function updateCariTable(items) {
    const tableBody = document.querySelector('#cariTable tbody');
    if (!tableBody || !items) return;

    tableBody.innerHTML = '';
    
    items.forEach(item => {
        const row = document.createElement('tr');
        row.setAttribute('data-danisan-id', item.danisanId);
        
        const statusClass = item.bakiye < 0 ? 'text-danger' : item.bakiye > 0 ? 'text-success' : 'text-muted';
        const statusBadge = item.bakiye < 0 ? 'bg-danger' : item.bakiye > 0 ? 'bg-success' : 'bg-secondary';
        const statusText = item.bakiye < 0 ? 'Borçlu' : item.bakiye > 0 ? 'Alacaklı' : 'Sıfır';
        
        row.innerHTML = `
            <td>
                <input type="checkbox" class="form-check-input row-checkbox" value="${item.danisanId}">
            </td>
            <td>${item.adSoyad}</td>
            <td>${item.terapistAdi || 'Atanmamış'}</td>
            <td class="text-danger">${formatCurrency(item.toplamBorc)}</td>
            <td class="text-success">${formatCurrency(item.toplamOdeme)}</td>
            <td class="${statusClass} fw-bold">${formatCurrency(item.bakiye)}</td>
            <td>
                <span class="badge ${statusBadge}">${statusText}</span>
            </td>
            <td>
                <div class="btn-group btn-group-sm">
                    <button class="btn btn-outline-primary btn-sm" onclick="viewDanisanDetail(${item.danisanId})" title="Detay">
                        <i class="fas fa-eye"></i>
                    </button>
                    <button class="btn btn-outline-success btn-sm" onclick="addPayment(${item.danisanId})" title="Ödeme Ekle">
                        <i class="fas fa-plus"></i>
                    </button>
                </div>
            </td>
        `;
        
        tableBody.appendChild(row);
    });
}

/**
 * 💰 Load Odeme Data
 */
function loadOdemeData() {
    const tableBody = document.querySelector('#odemeTable tbody');
    if (!tableBody) return;

    showLoading('#odeme');
    
    fetch('/FinansalPanel/GetOdemeData?page=1&pageSize=20')
        .then(response => response.json())
        .then(result => {
            if (result.success) {
                updateOdemeTable(result.data.items);
            } else {
                showNotification('error', 'Ödeme verileri yüklenemedi');
                showTableError(tableBody, 5, 'Veri yüklenirken hata oluştu');
            }
        })
        .catch(error => {
            console.error('Odeme data error:', error);
            showNotification('error', 'Ödeme verileri yüklenirken hata oluştu');
            showTableError(tableBody, 5, 'Veri yüklenirken hata oluştu');
        })
        .finally(() => {
            hideLoading('#odeme');
        });
}

/**
 * 💰 Update Odeme Table
 */
function updateOdemeTable(items) {
    const tableBody = document.querySelector('#odemeTable tbody');
    if (!tableBody || !items) return;

    tableBody.innerHTML = '';
    
    items.forEach(item => {
        const row = document.createElement('tr');
        
        row.innerHTML = `
            <td>${item.danisanAdi}</td>
            <td class="text-success fw-bold">${formatCurrency(item.tutar)}</td>
            <td>${formatDate(item.tarih)}</td>
            <td>${item.odemeYontemi}</td>
            <td>${item.aciklama || '-'}</td>
        `;
        
        tableBody.appendChild(row);
    });
}

/**
 * 📊 Load Gider-Gelir Data
 */
function loadGiderGelirData() {
    const container = document.querySelector('#gider-gelir .tab-content');
    if (!container) return;

    showLoading('#gider-gelir');
    
    // Gider-gelir verileri zaten ana sayfada yüklenmiş olmalı
    // Sadece loading state'i kaldır
    setTimeout(() => {
        hideLoading('#gider-gelir');
    }, 500);
}

/**
 * 📋 Update Cari Table
 */
function updateCariTable(data) {
    const tableBody = document.querySelector('#cariTable tbody');
    if (!tableBody) return;

    tableBody.innerHTML = '';
    
    data.forEach(item => {
        const row = document.createElement('tr');
        row.innerHTML = `
            <td>${item.adSoyad}</td>
            <td>${item.terapistAdi}</td>
            <td class="text-danger">₺${item.toplamBorc.toLocaleString('tr-TR')}</td>
            <td class="text-success">₺${item.toplamOdeme.toLocaleString('tr-TR')}</td>
            <td class="${item.bakiye < 0 ? 'text-danger' : item.bakiye > 0 ? 'text-success' : 'text-muted'} fw-bold">₺${item.bakiye.toLocaleString('tr-TR')}</td>
            <td>
                ${item.bakiye < 0 ? '<span class="badge bg-danger">Borçlu</span>' : 
                  item.bakiye > 0 ? '<span class="badge bg-success">Alacaklı</span>' : 
                  '<span class="badge bg-secondary">Sıfır</span>'}
            </td>
        `;
        tableBody.appendChild(row);
    });
}

/**
 * 💰 Update Odeme Table
 */
function updateOdemeTable(data) {
    const tableBody = document.querySelector('#odemeTable tbody');
    if (!tableBody) return;

    tableBody.innerHTML = '';
    
    data.forEach(item => {
        const row = document.createElement('tr');
        row.innerHTML = `
            <td>${item.danisanAdSoyad}</td>
            <td class="fw-bold">₺${item.tutar.toLocaleString('tr-TR')}</td>
            <td>${new Date(item.tarih).toLocaleDateString('tr-TR')}</td>
            <td>${item.odemeYontemi}</td>
            <td>
                ${item.odemeAlindi ? '<span class="badge bg-success">Ödendi</span>' : '<span class="badge bg-warning">Ödenmedi</span>'}
            </td>
            <td>${item.aciklama || ''}</td>
        `;
        tableBody.appendChild(row);
    });
}

/**
 * 🔄 AJAX Events Initialization
 */
function initializeAjaxEvents() {
    // Refresh Dashboard Button
    const refreshBtn = document.getElementById('refreshDashboard');
    if (refreshBtn) {
        refreshBtn.addEventListener('click', function() {
            refreshDashboard();
        });
    }

    // Hızlı Ödeme Button
    const hizliOdemeBtn = document.getElementById('hizliOdemeBtn');
    if (hizliOdemeBtn) {
        hizliOdemeBtn.addEventListener('click', function() {
            openHizliOdemeModal();
        });
    }

    // Export Buttons
    const exportCariBtn = document.getElementById('exportCariBtn');
    if (exportCariBtn) {
        exportCariBtn.addEventListener('click', function() {
            exportCariExcel();
        });
    }

    const exportOdemeBtn = document.getElementById('exportOdemeExcel');
    if (exportOdemeBtn) {
        exportOdemeBtn.addEventListener('click', function() {
            exportOdemeExcel();
        });
    }

    // Search and Filter Events
    const cariSearch = document.getElementById('cariSearch');
    if (cariSearch) {
        cariSearch.addEventListener('input', debounce(function() {
            filterCariData();
        }, 500));
    }

    const cariBakiyeFilter = document.getElementById('cariBakiyeFilter');
    if (cariBakiyeFilter) {
        cariBakiyeFilter.addEventListener('change', function() {
            filterCariData();
        });
    }

    const odemeFilterBtn = document.getElementById('odemeFilterBtn');
    if (odemeFilterBtn) {
        odemeFilterBtn.addEventListener('click', function() {
            filterOdemeData();
        });
    }
}

/**
 * 🔄 Refresh Dashboard
 */
function refreshDashboard() {
    const refreshBtn = document.getElementById('refreshDashboard');
    if (refreshBtn) {
        refreshBtn.disabled = true;
        refreshBtn.innerHTML = '<i class="fas fa-spinner fa-spin me-1"></i>Yenileniyor...';
    }

    // Show loading for all tabs
    showLoading('#cari');
    showLoading('#odeme');
    showLoading('#gider-gelir');

    // Refresh all data without page reload
    Promise.all([
        loadCariData(),
        loadOdemeData(),
        loadGiderGelirData(),
        initializeTrendChart(),
        initializeKategoriCharts()
    ])
    .then(() => {
        showNotification('success', 'Dashboard başarıyla yenilendi');
    })
    .catch(error => {
        console.error('Refresh error:', error);
        showNotification('error', 'Dashboard yenilenirken hata oluştu');
    })
    .finally(() => {
        if (refreshBtn) {
            refreshBtn.disabled = false;
            refreshBtn.innerHTML = '<i class="fas fa-sync-alt me-1"></i>Yenile';
        }
    });
}

/**
 * 💸 Load Gider-Gelir Data
 */
function loadGiderGelirData() {
    const container = document.querySelector('#gider-gelir .tab-content');
    if (!container) return;

    showLoading('#gider-gelir');
    
    // Load gider-gelir data (simplified for now)
    setTimeout(() => {
        hideLoading('#gider-gelir');
    }, 1000);
}

/**
 * 💰 Open Hızlı Ödeme Modal
 */
function openHizliOdemeModal() {
    const modal = new bootstrap.Modal(document.getElementById('hizliOdemeModal'));
    const modalBody = document.getElementById('hizliOdemeModalBody');
    
    // Show loading
    modalBody.innerHTML = '<div class="text-center"><div class="spinner-border text-primary" role="status"></div><p class="mt-2">Form yükleniyor...</p></div>';
    modal.show();
    
    // Load form via AJAX
    fetch('/FinansalPanel/HizliOdemeForm')
        .then(response => response.text())
        .then(html => {
            modalBody.innerHTML = html;
        })
        .catch(error => {
            console.error('Modal form error:', error);
            modalBody.innerHTML = '<div class="alert alert-danger">Form yüklenirken hata oluştu.</div>';
        });
}

/**
 * 📊 Export Functions
 */
function exportCariExcel() {
    showNotification('info', 'Excel export özelliği yakında eklenecek');
}

function exportOdemeExcel() {
    showNotification('info', 'Excel export özelliği yakında eklenecek');
}

/**
 * 🔍 Filter Functions
 */
function filterCariData() {
    const searchTerm = document.getElementById('cariSearch')?.value || '';
    const bakiyeDurumu = document.getElementById('cariBakiyeFilter')?.value || '';
    
    showLoading('#cari');
    
    fetch(`/FinansalPanel/GetCariData?page=1&pageSize=20&filter=${encodeURIComponent(searchTerm)}&bakiyeDurumu=${encodeURIComponent(bakiyeDurumu)}`)
        .then(response => response.json())
        .then(result => {
            if (result.success) {
                updateCariTable(result.data.items);
            } else {
                showNotification('error', 'Filtreleme sırasında hata oluştu');
            }
        })
        .catch(error => {
            console.error('Filter error:', error);
            showNotification('error', 'Filtreleme sırasında hata oluştu');
        })
        .finally(() => {
            hideLoading('#cari');
        });
}

function filterOdemeData() {
    const baslangic = document.getElementById('odemeBaslangic')?.value || '';
    const bitis = document.getElementById('odemeBitis')?.value || '';
    const odemeDurumu = document.getElementById('odemeDurumuFilter')?.value || '';
    
    showLoading('#odeme');
    
    fetch(`/FinansalPanel/GetOdemeData?page=1&pageSize=20&baslangic=${baslangic}&bitis=${bitis}&odemeDurumu=${encodeURIComponent(odemeDurumu)}`)
        .then(response => response.json())
        .then(result => {
            if (result.success) {
                updateOdemeTable(result.data.items);
            } else {
                showNotification('error', 'Filtreleme sırasında hata oluştu');
            }
        })
        .catch(error => {
            console.error('Filter error:', error);
            showNotification('error', 'Filtreleme sırasında hata oluştu');
        })
        .finally(() => {
            hideLoading('#odeme');
        });
}

/**
 * 🔄 Loading Functions
 */
function showLoading(selector) {
    const element = document.querySelector(selector);
    if (element) {
        const loadingSpinner = document.getElementById('loadingSpinner');
        if (loadingSpinner) {
            loadingSpinner.style.display = 'block';
        }
    }
}

function hideLoading(selector) {
    const element = document.querySelector(selector);
    if (element) {
        const loadingSpinner = document.getElementById('loadingSpinner');
        if (loadingSpinner) {
            loadingSpinner.style.display = 'none';
        }
    }
}

/**
 * 📢 Notification System
 */
function showNotification(type, message) {
    // Remove existing notifications
    const existingNotifications = document.querySelectorAll('.notification');
    existingNotifications.forEach(notification => notification.remove());
    
    // Create new notification
    const notification = document.createElement('div');
    notification.className = `notification ${type}`;
    notification.innerHTML = `
        <div class="d-flex align-items-center">
            <i class="fas fa-${type === 'success' ? 'check-circle' : type === 'error' ? 'exclamation-circle' : type === 'warning' ? 'exclamation-triangle' : 'info-circle'} me-2"></i>
            <span>${message}</span>
            <button type="button" class="btn-close btn-close-white ms-auto" onclick="this.parentElement.parentElement.remove()"></button>
        </div>
    `;
    
    document.body.appendChild(notification);
    
    // Show notification
    setTimeout(() => {
        notification.classList.add('show');
    }, 100);
    
    // Auto hide after 5 seconds
    setTimeout(() => {
        notification.classList.remove('show');
        setTimeout(() => {
            if (notification.parentElement) {
                notification.remove();
            }
        }, 300);
    }, 5000);
}

/**
 * 🛠️ Utility Functions
 */
function debounce(func, wait) {
    let timeout;
    return function executedFunction(...args) {
        const later = () => {
            clearTimeout(timeout);
            func(...args);
        };
        clearTimeout(timeout);
        timeout = setTimeout(later, wait);
    };
}

function formatCurrency(amount) {
    return new Intl.NumberFormat('tr-TR', {
        style: 'currency',
        currency: 'TRY'
    }).format(amount);
}

function formatDate(date) {
    return new Date(date).toLocaleDateString('tr-TR');
}

function formatCurrency(amount) {
    return new Intl.NumberFormat('tr-TR', {
        style: 'currency',
        currency: 'TRY'
    }).format(amount);
}

// Auto-refresh dashboard every 5 minutes
// Auto-refresh disabled to prevent unwanted page reloads
// Manual refresh is available via refresh button
// setInterval(() => {
//     if (!document.hidden) {
//         refreshDashboard();
//     }
// }, 300000); // 5 minutes

/**
 * 📊 Chart Loading States
 */
function showChartLoading(ctx) {
    const parent = ctx.parentElement;
    parent.innerHTML = `
        <div class="tab-loading">
            <div class="spinner-border" role="status">
                <span class="visually-hidden">Grafik yükleniyor...</span>
            </div>
        </div>
    `;
}

function showChartError(parent, message) {
    parent.innerHTML = `
        <div class="alert alert-warning text-center">
            <i class="fas fa-exclamation-triangle me-2"></i>
            ${message}
        </div>
    `;
}

/**
 * 📋 Table Loading States
 */
function showTableLoading(tableBody, colCount) {
    tableBody.innerHTML = `
        <tr>
            <td colspan="${colCount}" class="text-center">
                <div class="spinner-border spinner-border-sm" role="status">
                    <span class="visually-hidden">Yükleniyor...</span>
                </div>
                <span class="ms-2">Veriler yükleniyor...</span>
            </td>
        </tr>
    `;
}

function showTableError(tableBody, colCount, message) {
    tableBody.innerHTML = `
        <tr>
            <td colspan="${colCount}" class="text-center text-danger">
                <i class="fas fa-exclamation-triangle me-2"></i>
                ${message}
            </td>
        </tr>
    `;
}

/**
 * 🔄 Global Loading States
 */
function showLoading(selector) {
    const element = document.querySelector(selector);
    if (element) {
        // Mevcut içeriği sakla
        if (!element.dataset.originalContent) {
            element.dataset.originalContent = element.innerHTML;
        }
        
        element.innerHTML = `
            <div class="tab-loading">
                <div class="text-center py-5">
                    <div class="spinner-border text-primary" role="status"></div>
                    <p class="mt-2 text-muted">Veriler yükleniyor...</p>
                </div>
            </div>
        `;
    }
}

function hideLoading(selector) {
    const element = document.querySelector(selector);
    if (element) {
        // Loading state'i kaldır
        const loadingElement = element.querySelector('.tab-loading');
        if (loadingElement) {
            loadingElement.remove();
        }
        
        // Eğer orijinal içerik varsa geri yükle
        if (element.dataset.originalContent) {
            element.innerHTML = element.dataset.originalContent;
            delete element.dataset.originalContent;
        }
    }
}

/**
 * 🔍 Gelişmiş Filtreleme Fonksiyonları
 */
function initializeAdvancedFilters() {
    // Apply filters button
    document.getElementById('applyFilters')?.addEventListener('click', function() {
        applyAdvancedFilters();
    });

    // Clear filters button
    document.getElementById('clearFilters')?.addEventListener('click', function() {
        clearAdvancedFilters();
    });

    // Load filter options
    loadTerapistOptions();
    loadUzmanlikOptions();
}

function applyAdvancedFilters() {
    const filters = {
        aramaTerimi: document.getElementById('cariSearch')?.value || '',
        bakiyeDurumu: document.getElementById('cariBakiyeFilter')?.value || '',
        minTutar: document.getElementById('minTutar')?.value || '',
        maxTutar: document.getElementById('maxTutar')?.value || '',
        terapistId: document.getElementById('terapistFilter')?.value || '',
        uzmanlikAlaniKategorisiId: document.getElementById('uzmanlikFilter')?.value || '',
        sortBy: document.getElementById('sortBy')?.value || 'AdSoyad',
        sortDirection: document.getElementById('sortDirection')?.value || 'asc'
    };

    // Show loading
    showLoading('#cari');

    // Build query string
    const queryParams = new URLSearchParams();
    Object.keys(filters).forEach(key => {
        if (filters[key]) {
            queryParams.append(key, filters[key]);
        }
    });

    // Fetch filtered data
    fetch(`/FinansalPanel/GetCariData?${queryParams.toString()}`)
        .then(response => response.json())
        .then(result => {
            if (result.success) {
                updateCariTable(result.data.items);
                showNotification('success', 'Filtreler uygulandı');
            } else {
                showNotification('error', 'Filtreleme sırasında hata oluştu');
            }
        })
        .catch(error => {
            console.error('Filter error:', error);
            showNotification('error', 'Filtreleme sırasında hata oluştu');
        })
        .finally(() => {
            hideLoading('#cari');
        });
}

function clearAdvancedFilters() {
    // Clear all filter inputs
    document.getElementById('cariSearch').value = '';
    document.getElementById('cariBakiyeFilter').value = '';
    document.getElementById('minTutar').value = '';
    document.getElementById('maxTutar').value = '';
    document.getElementById('terapistFilter').value = '';
    document.getElementById('uzmanlikFilter').value = '';
    document.getElementById('sortBy').value = 'AdSoyad';
    document.getElementById('sortDirection').value = 'asc';

    // Reload data with default filters
    loadCariData();
    showNotification('info', 'Filtreler temizlendi');
}

function loadTerapistOptions() {
    fetch('/FinansalPanel/GetTerapistler')
        .then(response => response.json())
        .then(result => {
            if (result.success) {
                const select = document.getElementById('terapistFilter');
                if (select) {
                    select.innerHTML = '<option value="">Tüm Terapistler</option>';
                    result.data.forEach(terapist => {
                        select.innerHTML += `<option value="${terapist.id}">${terapist.adSoyad}</option>`;
                    });
                }
            }
        })
        .catch(error => console.error('Terapist options error:', error));
}

function loadUzmanlikOptions() {
    fetch('/FinansalPanel/GetUzmanlikAlanlari')
        .then(response => response.json())
        .then(result => {
            if (result.success) {
                const select = document.getElementById('uzmanlikFilter');
                if (select) {
                    select.innerHTML = '<option value="">Tüm Alanlar</option>';
                    result.data.forEach(alan => {
                        select.innerHTML += `<option value="${alan.id}">${alan.ad}</option>`;
                    });
                }
            }
        })
        .catch(error => console.error('Uzmanlik options error:', error));
}

/**
 * 🔄 Toplu İşlemler Fonksiyonları
 */
function initializeBulkActions() {
    // Select all checkbox
    document.getElementById('selectAllCheckbox')?.addEventListener('change', function() {
        const isChecked = this.checked;
        document.querySelectorAll('.row-checkbox').forEach(checkbox => {
            checkbox.checked = isChecked;
        });
        updateBulkActionsToolbar();
    });

    // Individual checkboxes
    document.addEventListener('change', function(e) {
        if (e.target.classList.contains('row-checkbox')) {
            updateBulkActionsToolbar();
        }
    });

    // Bulk action buttons
    document.getElementById('selectAllBtn')?.addEventListener('click', function() {
        document.querySelectorAll('.row-checkbox').forEach(checkbox => {
            checkbox.checked = true;
        });
        document.getElementById('selectAllCheckbox').checked = true;
        updateBulkActionsToolbar();
    });

    document.getElementById('deselectAllBtn')?.addEventListener('click', function() {
        document.querySelectorAll('.row-checkbox').forEach(checkbox => {
            checkbox.checked = false;
        });
        document.getElementById('selectAllCheckbox').checked = false;
        updateBulkActionsToolbar();
    });

    document.getElementById('bulkPaymentBtn')?.addEventListener('click', function() {
        openBulkPaymentModal();
    });

    document.getElementById('bulkReminderBtn')?.addEventListener('click', function() {
        sendBulkReminders();
    });

    document.getElementById('bulkExportBtn')?.addEventListener('click', function() {
        exportSelectedItems();
    });
}

function updateBulkActionsToolbar() {
    const selectedCheckboxes = document.querySelectorAll('.row-checkbox:checked');
    const selectedCount = selectedCheckboxes.length;
    const toolbar = document.getElementById('bulkActionsToolbar');
    const countElement = document.getElementById('selectedCount');

    if (countElement) {
        countElement.textContent = selectedCount;
    }

    if (toolbar) {
        toolbar.style.display = selectedCount > 0 ? 'block' : 'none';
    }

    // Update select all checkbox state
    const totalCheckboxes = document.querySelectorAll('.row-checkbox').length;
    const selectAllCheckbox = document.getElementById('selectAllCheckbox');
    if (selectAllCheckbox) {
        selectAllCheckbox.checked = selectedCount === totalCheckboxes;
        selectAllCheckbox.indeterminate = selectedCount > 0 && selectedCount < totalCheckboxes;
    }
}

function openBulkPaymentModal() {
    const selectedIds = getSelectedDanisanIds();
    if (selectedIds.length === 0) {
        showNotification('warning', 'Lütfen en az bir danışan seçin');
        return;
    }

    // Show bulk payment modal
    const modal = new bootstrap.Modal(document.getElementById('bulkPaymentModal'));
    modal.show();
}

function sendBulkReminders() {
    const selectedIds = getSelectedDanisanIds();
    if (selectedIds.length === 0) {
        showNotification('warning', 'Lütfen en az bir danışan seçin');
        return;
    }

    if (confirm(`${selectedIds.length} danışana hatırlatma gönderilecek. Devam etmek istiyor musunuz?`)) {
        // Show loading
        showNotification('info', 'Hatırlatmalar gönderiliyor...');

        fetch('/FinansalPanel/SendBulkReminders', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
            },
            body: JSON.stringify({ danisanIds: selectedIds })
        })
        .then(response => response.json())
        .then(result => {
            if (result.success) {
                showNotification('success', `${result.data.sentCount} hatırlatma gönderildi`);
            } else {
                showNotification('error', 'Hatırlatma gönderilirken hata oluştu');
            }
        })
        .catch(error => {
            console.error('Bulk reminder error:', error);
            showNotification('error', 'Hatırlatma gönderilirken hata oluştu');
        });
    }
}

function exportSelectedItems() {
    const selectedIds = getSelectedDanisanIds();
    if (selectedIds.length === 0) {
        showNotification('warning', 'Lütfen en az bir danışan seçin');
        return;
    }

    // Build export URL with selected IDs
    const params = new URLSearchParams();
    selectedIds.forEach(id => params.append('danisanIds', id));
    
    window.open(`/FinansalPanel/ExportCari?${params.toString()}`, '_blank');
    showNotification('success', 'Export işlemi başlatıldı');
}

function getSelectedDanisanIds() {
    const selectedCheckboxes = document.querySelectorAll('.row-checkbox:checked');
    return Array.from(selectedCheckboxes).map(checkbox => checkbox.value);
}

function viewDanisanDetail(danisanId) {
    // Open danisan detail modal or navigate to detail page
    window.open(`/Danisan/Detay/${danisanId}`, '_blank');
}

function addPayment(danisanId) {
    // Open quick payment modal with pre-selected danisan
    openHizliOdemeModal(danisanId);
}

/**
 * 📊 Export Fonksiyonları
 */
function initializeExportFunctions() {
    // Export buttons
    document.getElementById('exportCariBtn')?.addEventListener('click', function(e) {
        e.preventDefault();
        exportCari();
    });

    document.getElementById('exportOdemelerBtn')?.addEventListener('click', function(e) {
        e.preventDefault();
        exportOdemeler();
    });

    document.getElementById('exportFinansalOzetBtn')?.addEventListener('click', function(e) {
        e.preventDefault();
        exportFinansalOzet();
    });
}

function exportCari() {
    const selectedIds = getSelectedDanisanIds();
    let url = '/FinansalPanel/ExportCari';
    
    if (selectedIds.length > 0) {
        const params = new URLSearchParams();
        selectedIds.forEach(id => params.append('danisanIds', id));
        url += '?' + params.toString();
    }
    
    window.open(url, '_blank');
    showNotification('success', 'Cari hesaplar export ediliyor...');
}

function exportOdemeler() {
    const baslangic = document.getElementById('baslangicTarihi')?.value;
    const bitis = document.getElementById('bitisTarihi')?.value;
    
    let url = '/FinansalPanel/ExportOdemeler';
    const params = new URLSearchParams();
    
    if (baslangic) params.append('baslangic', baslangic);
    if (bitis) params.append('bitis', bitis);
    
    if (params.toString()) {
        url += '?' + params.toString();
    }
    
    window.open(url, '_blank');
    showNotification('success', 'Ödeme geçmişi export ediliyor...');
}

function exportFinansalOzet() {
    const baslangic = document.getElementById('baslangicTarihi')?.value;
    const bitis = document.getElementById('bitisTarihi')?.value;
    
    let url = '/FinansalPanel/ExportFinansalOzet';
    const params = new URLSearchParams();
    
    if (baslangic) params.append('baslangic', baslangic);
    if (bitis) params.append('bitis', bitis);
    
    if (params.toString()) {
        url += '?' + params.toString();
    }
    
    window.open(url, '_blank');
    showNotification('success', 'Finansal özet export ediliyor...');
}

/**
 * 🔄 System Client için refresh fonksiyonları
 */
function refreshOdemeList() {
    console.log('🔄 Finansal Panel: Ödeme listesi yenileniyor');
    loadOdemeData();
}

function refreshCariList() {
    console.log('🔄 Finansal Panel: Cari listesi yenileniyor');
    loadCariData();
}

// Global olarak tanımla
window.refreshOdemeList = refreshOdemeList;
window.refreshCariList = refreshCariList;

// Initialize when DOM is loaded
document.addEventListener('DOMContentLoaded', function() {
    console.log('🏦 Finansal Panel JavaScript loaded successfully');
    
    // Initialize all components
    initializeTrendChart();
    initializeKategoriCharts();
    initializeTabEvents();
    initializeAjaxEvents();
    initializeAdvancedFilters();
    initializeBulkActions();
    initializeExportFunctions();
});
