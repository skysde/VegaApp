/**
 * 🧠 Bebeklik Çağı Duyu Profili Testi JavaScript Validasyonu
 * 
 * Bu dosya duyu profili testi için gerekli validasyonları ve
 * kullanıcı deneyimi iyileştirmelerini içerir.
 */

$(document).ready(function() {
    // 🎯 Skor validasyonu ve kullanıcı deneyimi
    initializeDuyuProfiliValidation();
    
    // 📊 Gerçek zamanlı analiz önizlemesi
    initializeRealTimeAnalysis();
    
    // 🔍 Arama ve filtreleme
    initializeSearchAndFilter();
});

/**
 * 🎯 Duyu profili validasyonunu başlat
 */
function initializeDuyuProfiliValidation() {
    // Skor input'larını bul
    const skorInputs = $('.skor-input');
    
    skorInputs.each(function() {
        const $input = $(this);
        const maxValue = parseInt($input.attr('max'));
        const minValue = parseInt($input.attr('min')) || 0;
        
        // Gerçek zamanlı validasyon
        $input.on('input', function() {
            validateScoreInput($input, minValue, maxValue);
            updateRealTimeAnalysis();
        });
        
        // Focus olayı
        $input.on('focus', function() {
            $input.addClass('border-primary');
            showScoreRangeInfo($input, maxValue);
        });
        
        // Blur olayı
        $input.on('blur', function() {
            $input.removeClass('border-primary');
            hideScoreRangeInfo();
        });
    });
    
    // Form gönderim validasyonu
    $('#testForm').on('submit', function(e) {
        if (!validateAllScores()) {
            e.preventDefault();
            showValidationErrors();
        }
    });
}

/**
 * 📊 Gerçek zamanlı analiz önizlemesini başlat
 */
function initializeRealTimeAnalysis() {
    // Analiz önizleme paneli oluştur
    createAnalysisPreviewPanel();
    
    // Skor değişikliklerini dinle
    $('.skor-input').on('input', function() {
        updateRealTimeAnalysis();
    });
}

/**
 * 🔍 Arama ve filtreleme işlevlerini başlat
 */
function initializeSearchAndFilter() {
    // Arama input'u
    const searchInput = $('#searchInput');
    if (searchInput.length) {
        searchInput.on('input', debounce(function() {
            performSearch($(this).val());
        }, 300));
    }
    
    // Filtreleme formu
    const filterForm = $('#filterForm');
    if (filterForm.length) {
        filterForm.on('submit', function(e) {
            e.preventDefault();
            applyFilters();
        });
    }
}

/**
 * ✅ Skor input'unu validate et
 */
function validateScoreInput($input, minValue, maxValue) {
    const value = parseInt($input.val());
    const $parent = $input.closest('.col-md-3, .col-md-4, .col-md-6');
    
    // Önceki hata mesajlarını temizle
    $parent.find('.score-error').remove();
    $input.removeClass('is-invalid');
    
    // Boş değer kontrolü
    if ($input.val() === '' || isNaN(value)) {
        showScoreError($input, 'Bu alan zorunludur');
        return false;
    }
    
    // Min-Max kontrolü
    if (value < minValue) {
        showScoreError($input, `Minimum değer: ${minValue}`);
        return false;
    }
    
    if (value > maxValue) {
        showScoreError($input, `Maksimum değer: ${maxValue}`);
        $input.val(maxValue);
        return false;
    }
    
    // Başarı durumu
    $input.addClass('is-valid');
    return true;
}

/**
 * ❌ Skor hatası göster
 */
function showScoreError($input, message) {
    const $parent = $input.closest('.col-md-3, .col-md-4, .col-md-6');
    $input.addClass('is-invalid');
    
    $parent.append(`
        <div class="score-error text-danger small mt-1">
            <i class="fas fa-exclamation-triangle"></i> ${message}
        </div>
    `);
}

/**
 * 📊 Skor aralığı bilgisi göster
 */
function showScoreRangeInfo($input, maxValue) {
    const $parent = $input.closest('.col-md-3, .col-md-4, .col-md-6');
    
    $parent.append(`
        <div class="score-range-info text-info small mt-1">
            <i class="fas fa-info-circle"></i> Maksimum: ${maxValue}
        </div>
    `);
}

/**
 * 📊 Skor aralığı bilgisi gizle
 */
function hideScoreRangeInfo() {
    $('.score-range-info').remove();
}

/**
 * ✅ Tüm skorları validate et
 */
function validateAllScores() {
    let isValid = true;
    const $inputs = $('.skor-input');
    
    $inputs.each(function() {
        const $input = $(this);
        const maxValue = parseInt($input.attr('max'));
        const minValue = parseInt($input.attr('min')) || 0;
        
        if (!validateScoreInput($input, minValue, maxValue)) {
            isValid = false;
        }
    });
    
    return isValid;
}

/**
 * ❌ Validasyon hatalarını göster
 */
function showValidationErrors() {
    const errors = [];
    const $inputs = $('.skor-input');
    
    $inputs.each(function() {
        const $input = $(this);
        const label = $input.prev('label').text();
        
        if ($input.val() === '' || $input.val() === null) {
            errors.push(`${label} alanı boş bırakılamaz`);
        }
    });
    
    if (errors.length > 0) {
        showAlert('Hata', errors.join('<br>'), 'error');
    }
}

/**
 * 📊 Gerçek zamanlı analiz önizlemesi oluştur
 */
function createAnalysisPreviewPanel() {
    const $form = $('#testForm');
    if ($form.length === 0) return;
    
    const previewHtml = `
        <div class="card mt-4" id="analysisPreview">
            <div class="card-header">
                <h6><i class="fas fa-chart-line"></i> Gerçek Zamanlı Analiz Önizlemesi</h6>
            </div>
            <div class="card-body">
                <div class="row">
                    <div class="col-md-6">
                        <h6>Ana Kategoriler</h6>
                        <div id="mainCategoriesPreview"></div>
                    </div>
                    <div class="col-md-6">
                        <h6>Alt Parametreler</h6>
                        <div id="subParametersPreview"></div>
                    </div>
                </div>
            </div>
        </div>
    `;
    
    $form.append(previewHtml);
}

/**
 * 📊 Gerçek zamanlı analizi güncelle
 */
function updateRealTimeAnalysis() {
    const scores = getCurrentScores();
    if (Object.keys(scores).length === 0) return;
    
    // Ana kategoriler analizi
    updateMainCategoriesPreview(scores);
    
    // Alt parametreler analizi
    updateSubParametersPreview(scores);
}

/**
 * 📊 Mevcut skorları al
 */
function getCurrentScores() {
    const scores = {};
    
    $('.skor-input').each(function() {
        const $input = $(this);
        const name = $input.attr('name');
        const value = parseInt($input.val()) || 0;
        
        if (name) {
            scores[name] = value;
        }
    });
    
    return scores;
}

/**
 * 📊 Ana kategoriler önizlemesini güncelle
 */
function updateMainCategoriesPreview(scores) {
    const categories = [
        { name: 'DuyusalArayis', label: 'Duyusal Arayış', max: 35 },
        { name: 'Kacinma', label: 'Kaçınma', max: 55 },
        { name: 'Hassasiyet', label: 'Hassasiyet', max: 65 },
        { name: 'Kayit', label: 'Kayıt', max: 55 }
    ];
    
    let html = '';
    categories.forEach(category => {
        const score = scores[category.name] || 0;
        const analysis = analyzeScore(score, category.max);
        
        html += `
            <div class="mb-2">
                <div class="d-flex justify-content-between">
                    <span>${category.label}</span>
                    <span class="badge bg-${analysis.color}">${analysis.category}</span>
                </div>
                <div class="progress mt-1" style="height: 5px;">
                    <div class="progress-bar bg-${analysis.color}" 
                         style="width: ${(score / category.max) * 100}%"></div>
                </div>
            </div>
        `;
    });
    
    $('#mainCategoriesPreview').html(html);
}

/**
 * 📊 Alt parametreler önizlemesini güncelle
 */
function updateSubParametersPreview(scores) {
    const parameters = [
        { name: 'GenelSurec', label: 'Genel Süreç', max: 50 },
        { name: 'IsitselSurec', label: 'İşitsel Süreç', max: 35 },
        { name: 'GorselSurec', label: 'Görsel Süreç', max: 30 },
        { name: 'DokunmaGelisimi', label: 'Dokunma Gelişimi', max: 30 },
        { name: 'HareketSureci', label: 'Hareket Süreci', max: 25 },
        { name: 'OralDuyusalSurec', label: 'Oral Duyusal Süreç', max: 35 },
        { name: 'DuyusalSurecleIliskiliDavranissalCevaplar', label: 'Davranışsal Cevaplar', max: 30 }
    ];
    
    let html = '';
    parameters.forEach(parameter => {
        const score = scores[parameter.name] || 0;
        const analysis = analyzeScore(score, parameter.max);
        
        html += `
            <div class="mb-2">
                <div class="d-flex justify-content-between">
                    <span>${parameter.label}</span>
                    <span class="badge bg-${analysis.color}">${analysis.category}</span>
                </div>
                <div class="progress mt-1" style="height: 5px;">
                    <div class="progress-bar bg-${analysis.color}" 
                         style="width: ${(score / parameter.max) * 100}%"></div>
                </div>
            </div>
        `;
    });
    
    $('#subParametersPreview').html(html);
}

/**
 * 📊 Skor analizi yap
 */
function analyzeScore(score, maxScore) {
    // Basit analiz mantığı (gerçek implementasyonda daha karmaşık olacak)
    const percentage = (score / maxScore) * 100;
    
    if (percentage < 20) {
        return { category: 'Kesin Fark (Az)', color: 'warning' };
    } else if (percentage < 40) {
        return { category: 'Muhtemel Fark (Az)', color: 'info' };
    } else if (percentage < 80) {
        return { category: 'Tipik Performans', color: 'success' };
    } else if (percentage < 95) {
        return { category: 'Muhtemel Fark (Fazla)', color: 'primary' };
    } else {
        return { category: 'Kesin Fark (Fazla)', color: 'danger' };
    }
}

/**
 * 🔍 Arama yap
 */
function performSearch(query) {
    if (query.length < 2) return;
    
    // AJAX arama isteği
    $.get('/BebeklikCagiDuyuProfili/Arama', { q: query })
        .done(function(data) {
            displaySearchResults(data);
        })
        .fail(function() {
            console.error('Arama sırasında hata oluştu');
        });
}

/**
 * 🔍 Arama sonuçlarını göster
 */
function displaySearchResults(results) {
    // Arama sonuçları UI'ını güncelle
    console.log('Arama sonuçları:', results);
}

/**
 * 🔍 Filtreleri uygula
 */
function applyFilters() {
    const formData = $('#filterForm').serialize();
    
    // Filtreleme işlemi
    window.location.href = '/BebeklikCagiDuyuProfili/Index?' + formData;
}

/**
 * ⚠️ Uyarı mesajı göster
 */
function showAlert(title, message, type = 'info') {
    const alertClass = type === 'error' ? 'alert-danger' : 'alert-info';
    
    const alertHtml = `
        <div class="alert ${alertClass} alert-dismissible fade show" role="alert">
            <strong>${title}:</strong> ${message}
            <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
        </div>
    `;
    
    // Mevcut alert'leri temizle
    $('.alert').remove();
    
    // Yeni alert'i ekle
    $('body').prepend(alertHtml);
    
    // 5 saniye sonra otomatik kapat
    setTimeout(function() {
        $('.alert').fadeOut();
    }, 5000);
}

/**
 * ⏱️ Debounce fonksiyonu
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

/**
 * 📊 İstatistikleri yükle
 */
function loadStatistics() {
    $.get('/BebeklikCagiDuyuProfili/KategoriIstatistikleri')
        .done(function(data) {
            updateStatisticsDisplay(data);
        })
        .fail(function() {
            console.error('İstatistikler yüklenirken hata oluştu');
        });
}

/**
 * 📊 İstatistik görünümünü güncelle
 */
function updateStatisticsDisplay(statistics) {
    // İstatistik kartlarını güncelle
    Object.keys(statistics).forEach(key => {
        const $element = $(`[data-statistic="${key}"]`);
        if ($element.length) {
            $element.text(statistics[key]);
        }
    });
}

// Sayfa yüklendiğinde istatistikleri yükle
$(document).ready(function() {
    if ($('#statisticsContainer').length) {
        loadStatistics();
    }
});
