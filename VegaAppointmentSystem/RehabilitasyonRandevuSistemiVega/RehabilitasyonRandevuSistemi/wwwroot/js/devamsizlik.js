/**
 * 📅 Devamsızlık Yönetimi JavaScript
 * AJAX filtreleme, export, form validation, duplicate check
 * Partial view uyumlu versiyon
 */

// Global namespace
window.DevamsizlikManager = {
    currentTip: 'danisan',
    currentPage: 1,
    currentPageSize: 25,
    isLoading: false,
    initialized: false
};

$(document).ready(function() {
    // Sayfa yüklendiğinde
    initializePage();

    // Event listeners
    bindEvents();

    /**
     * Sayfa başlatma
     */
    function initializePage() {
        if (window.DevamsizlikManager.initialized) return;
        
        // URL'den parametreleri al
        const urlParams = new URLSearchParams(window.location.search);
        window.DevamsizlikManager.currentTip = urlParams.get('tip') || 'danisan';
        window.DevamsizlikManager.currentPage = parseInt(urlParams.get('page')) || 1;
        window.DevamsizlikManager.currentPageSize = parseInt(urlParams.get('pageSize')) || 25;

        // İlk yükleme
        loadDevamsizlikList();
        window.DevamsizlikManager.initialized = true;
    }

    /**
     * Event listener'ları bağla
     */
    function bindEvents() {
        // Filtreleme formu
        $('#filterForm').on('submit', function(e) {
            e.preventDefault();
            currentPage = 1;
            loadDevamsizlikList();
        });

        // Sayfa boyutu değişikliği
        $('#PageSize').on('change', function() {
            currentPageSize = parseInt($(this).val());
            currentPage = 1;
            loadDevamsizlikList();
        });

        // Export butonları
        $('.export-excel').on('click', function(e) {
            e.preventDefault();
            exportToExcel();
        });

        $('.export-pdf').on('click', function(e) {
            e.preventDefault();
            exportToPdf();
        });

        // Duplicate check
        $('#Tarih, #EntityId').on('change', function() {
            checkDuplicate();
        });

        // Form validation
        $('#devamsizlikForm').on('submit', function(e) {
            validateForm();
        });
    }

    /**
     * Devamsızlık listesini yükle
     */
    function loadDevamsizlikList() {
        if (window.DevamsizlikManager.isLoading) return;
        
        window.DevamsizlikManager.isLoading = true;
        showLoading();

        const filterData = {
            tip: window.DevamsizlikManager.currentTip,
            page: window.DevamsizlikManager.currentPage,
            pageSize: window.DevamsizlikManager.currentPageSize,
            baslangicTarihi: $('#BaslangicTarihi').val() || null,
            bitisTarihi: $('#BitisTarihi').val() || null,
            devamsizlikTuru: $('#DevamsizlikTuru').val() || null,
            mazeretliMi: $('#MazeretliMi').val() || null,
            searchTerm: $('#SearchTerm').val() || null
        };

        $.ajax({
            url: '/Devamsizlik/GetFiltered',
            type: 'GET',
            data: filterData,
            headers: {
                'RequestVerificationToken': $('input[name="__RequestVerificationToken"]').val()
            },
            success: function(response) {
                if (response.success) {
                    updateTable(response.data);
                    updatePagination(response);
                    updateStats(response);
                } else {
                    showError('Veri yüklenirken bir hata oluştu.');
                }
            },
            error: function() {
                showError('Veri yüklenirken bir hata oluştu.');
            },
            complete: function() {
                window.DevamsizlikManager.isLoading = false;
                hideLoading();
            }
        });
    }

    /**
     * Tabloyu güncelle
     */
    function updateTable(data) {
        const tbody = $('tbody');
        tbody.empty();

        if (data && data.length > 0) {
            data.forEach(function(item) {
                const row = createTableRow(item);
                tbody.append(row);
            });
        } else {
            tbody.append(`
                <tr>
                    <td colspan="7" class="text-center py-4">
                        <div class="text-muted">
                            <i class="fas fa-inbox fa-2x mb-3"></i>
                            <div>Devamsızlık kaydı bulunamadı</div>
                        </div>
                    </td>
                </tr>
            `);
        }
    }

    /**
     * Tablo satırı oluştur
     */
    function createTableRow(item) {
        const tarih = new Date(item.tarih).toLocaleDateString('tr-TR');
        const gunAdi = new Date(item.tarih).toLocaleDateString('tr-TR', { weekday: 'long' });
        
        return `
            <tr>
                <td>
                    <div class="d-flex align-items-center">
                        <i class="fas fa-calendar text-muted me-2"></i>
                        <div>
                            <div class="fw-semibold">${tarih}</div>
                            <small class="text-muted">${gunAdi}</small>
                        </div>
                    </div>
                </td>
                <td>
                    <div class="d-flex align-items-center">
                        <i class="fas fa-user text-muted me-2"></i>
                        <div>
                            <div class="fw-semibold">${item.entityAdi}</div>
                            <small class="text-muted">${getTipAdi(item.tip)}</small>
                        </div>
                    </div>
                </td>
                <td>
                    <span class="${getDevamsizlikTuruBadgeClass(item.devamsizlikTuru)}">
                        <i class="${getDevamsizlikTuruIcon(item.devamsizlikTuru)} me-1"></i>
                        ${getDevamsizlikTuruAdi(item.devamsizlikTuru)}
                    </span>
                </td>
                <td>
                    <span class="${item.mazeretliMi ? 'badge bg-success' : 'badge bg-danger'}">
                        ${item.mazeretliMi ? 'Mazeretli' : 'Mazeretsiz'}
                    </span>
                </td>
                <td>
                    <div class="text-truncate" style="max-width: 200px;" title="${item.aciklama || ''}">
                        ${getKisaAciklama(item.aciklama)}
                    </div>
                </td>
                <td>
                    <div class="text-truncate" style="max-width: 150px;" title="${item.not || ''}">
                        ${getKisaNot(item.not)}
                    </div>
                </td>
                <td>
                    <div class="btn-group btn-group-sm" role="group">
                        <a href="/Devamsizlik/Guncelle?tip=${item.tip}&id=${item.id}" 
                           class="btn btn-outline-primary btn-sm" title="Güncelle">
                            <i class="fas fa-edit"></i>
                        </a>
                        <button type="button" class="btn btn-outline-danger btn-sm" 
                                onclick="deleteDevamsizlik('${item.tip}', ${item.id})" title="Sil">
                            <i class="fas fa-trash"></i>
                        </button>
                    </div>
                </td>
            </tr>
        `;
    }

    /**
     * Sayfalama güncelle
     */
    function updatePagination(response) {
        // Sayfalama HTML'ini güncelle
        const pagination = $('.pagination');
        pagination.empty();

        if (response.totalPages > 1) {
            // Önceki sayfa
            if (response.hasPreviousPage) {
                pagination.append(`
                    <li class="page-item">
                        <a class="page-link" href="#" data-page="1">
                            <i class="fas fa-angle-double-left"></i>
                        </a>
                    </li>
                    <li class="page-item">
                        <a class="page-link" href="#" data-page="${response.currentPage - 1}">
                            <i class="fas fa-angle-left"></i>
                        </a>
                    </li>
                `);
            }

            // Sayfa numaraları
            const startPage = Math.max(1, response.currentPage - 2);
            const endPage = Math.min(response.totalPages, response.currentPage + 2);

            for (let i = startPage; i <= endPage; i++) {
                const activeClass = i === response.currentPage ? 'active' : '';
                pagination.append(`
                    <li class="page-item ${activeClass}">
                        <a class="page-link" href="#" data-page="${i}">${i}</a>
                    </li>
                `);
            }

            // Sonraki sayfa
            if (response.hasNextPage) {
                pagination.append(`
                    <li class="page-item">
                        <a class="page-link" href="#" data-page="${response.currentPage + 1}">
                            <i class="fas fa-angle-right"></i>
                        </a>
                    </li>
                    <li class="page-item">
                        <a class="page-link" href="#" data-page="${response.totalPages}">
                            <i class="fas fa-angle-double-right"></i>
                        </a>
                    </li>
                `);
            }

            // Sayfa linklerine tıklama
            pagination.find('a[data-page]').on('click', function(e) {
                e.preventDefault();
                const page = parseInt($(this).data('page'));
                currentPage = page;
                loadDevamsizlikList();
            });
        }
    }

    /**
     * İstatistikleri güncelle
     */
    function updateStats(response) {
        // İstatistik kartlarını güncelle
        $('#toplam-devamsizlik').text(response.totalCount || 0);
        $('#mazeretli-devamsizlik').text(response.mazeretliCount || 0);
        $('#mazeretsiz-devamsizlik').text(response.mazeretsizCount || 0);
    }

    /**
     * Duplicate kontrolü
     */
    function checkDuplicate() {
        const tip = $('#Tip').val();
        const entityId = $('#EntityId').val();
        const tarih = $('#Tarih').val();
        const excludeId = $('#Id').val() || null;

        if (tip && entityId && tarih) {
            $.ajax({
                url: '/Devamsizlik/CheckDuplicate',
                type: 'GET',
                data: {
                    tip: tip,
                    entityId: entityId,
                    tarih: tarih,
                    excludeId: excludeId
                },
                success: function(response) {
                    if (response.isDuplicate) {
                        showDuplicateWarning();
                    } else {
                        hideDuplicateWarning();
                    }
                }
            });
        }
    }

    /**
     * Form validasyonu
     */
    function validateForm() {
        const form = $('#devamsizlikForm')[0];
        if (!form.checkValidity()) {
            event.preventDefault();
            event.stopPropagation();
        }
        $(form).addClass('was-validated');
    }

    /**
     * Excel export
     */
    function exportToExcel() {
        const baslangic = $('#BaslangicTarihi').val();
        const bitis = $('#BitisTarihi').val();
        
        const url = `/Devamsizlik/ExportExcel?tip=${currentTip}&baslangic=${baslangic}&bitis=${bitis}`;
        window.open(url, '_blank');
    }

    /**
     * PDF export
     */
    function exportToPdf() {
        const baslangic = $('#BaslangicTarihi').val();
        const bitis = $('#BitisTarihi').val();
        
        const url = `/Devamsizlik/ExportPdf?tip=${currentTip}&baslangic=${baslangic}&bitis=${bitis}`;
        window.open(url, '_blank');
    }

    /**
     * Devamsızlık silme
     */
    window.deleteDevamsizlik = function(tip, id) {
        if (confirm('Bu devamsızlık kaydını silmek istediğinizden emin misiniz?')) {
            $.ajax({
                url: '/Devamsizlik/Sil',
                type: 'POST',
                data: {
                    tip: tip,
                    id: id,
                    __RequestVerificationToken: $('input[name="__RequestVerificationToken"]').val()
                },
                success: function(response) {
                    if (response.success) {
                        showSuccess('Devamsızlık kaydı başarıyla silindi.');
                        loadDevamsizlikList();
                    } else {
                        showError('Devamsızlık kaydı silinirken bir hata oluştu.');
                    }
                },
                error: function() {
                    showError('Devamsızlık kaydı silinirken bir hata oluştu.');
                }
            });
        }
    };

    /**
     * Helper functions
     */
    function getTipAdi(tip) {
        switch (tip) {
            case 'danisan': return 'Danışan';
            case 'terapist': return 'Terapist';
            case 'personel': return 'Personel';
            default: return '';
        }
    }

    function getDevamsizlikTuruAdi(tur) {
        const turMap = {
            'Hastalik': 'Hastalık',
            'Izin': 'İzin',
            'GecKalma': 'Geç Kalma',
            'ErkenCikis': 'Erken Çıkış',
            'KisiselNeden': 'Kişisel Neden',
            'RandevuyaGelmedi': 'Randevuya Gelmedi'
        };
        return turMap[tur] || tur;
    }

    function getDevamsizlikTuruBadgeClass(tur) {
        const classMap = {
            'Hastalik': 'badge bg-warning',
            'Izin': 'badge bg-info',
            'GecKalma': 'badge bg-secondary',
            'ErkenCikis': 'badge bg-secondary',
            'KisiselNeden': 'badge bg-primary',
            'RandevuyaGelmedi': 'badge bg-danger'
        };
        return classMap[tur] || 'badge bg-light text-dark';
    }

    function getDevamsizlikTuruIcon(tur) {
        const iconMap = {
            'Hastalik': 'fas fa-thermometer-half text-warning',
            'Izin': 'fas fa-calendar-check text-info',
            'GecKalma': 'fas fa-clock text-secondary',
            'ErkenCikis': 'fas fa-sign-out-alt text-secondary',
            'KisiselNeden': 'fas fa-user text-primary',
            'RandevuyaGelmedi': 'fas fa-calendar-times text-danger'
        };
        return iconMap[tur] || 'fas fa-question-circle text-muted';
    }

    function getKisaAciklama(aciklama) {
        if (!aciklama) return '-';
        return aciklama.length > 50 ? aciklama.substring(0, 50) + '...' : aciklama;
    }

    function getKisaNot(not) {
        if (!not) return '-';
        return not.length > 30 ? not.substring(0, 30) + '...' : not;
    }

    function showDuplicateWarning() {
        if ($('#duplicate-warning').length === 0) {
            $('#Tarih').after(`
                <div id="duplicate-warning" class="alert alert-warning mt-2">
                    <i class="fas fa-exclamation-triangle me-2"></i>
                    Bu kişi için aynı tarihte zaten devamsızlık kaydı bulunmaktadır.
                </div>
            `);
        }
    }

    function hideDuplicateWarning() {
        $('#duplicate-warning').remove();
    }

    function showLoading() {
        $('#loading-spinner').show();
    }

    function hideLoading() {
        $('#loading-spinner').hide();
    }

    function showSuccess(message) {
        toastr.success(message);
    }

    function showError(message) {
        toastr.error(message);
    }

    /**
     * Sayfa değiştir
     */
    function changePage(page) {
        window.DevamsizlikManager.currentPage = page;
        loadDevamsizlikList();
    }

    /**
     * Tip değiştir
     */
    function changeTip(tip) {
        window.DevamsizlikManager.currentTip = tip;
        window.DevamsizlikManager.currentPage = 1;
        loadDevamsizlikList();
    }

    /**
     * Filtreleri temizle
     */
    function clearFilters() {
        $('#BaslangicTarihi').val('');
        $('#BitisTarihi').val('');
        $('#DevamsizlikTuru').val('');
        $('#MazeretliMi').val('');
        $('#SearchTerm').val('');
        window.DevamsizlikManager.currentPage = 1;
        loadDevamsizlikList();
    }

    /**
     * Sayfa boyutunu değiştir
     */
    function changePageSize(pageSize) {
        window.DevamsizlikManager.currentPageSize = parseInt(pageSize);
        window.DevamsizlikManager.currentPage = 1;
        loadDevamsizlikList();
    }

    /**
     * Tarih aralığı preset'leri
     */
    function setDateRangePreset(preset) {
        const today = new Date();
        let startDate, endDate;

        switch (preset) {
            case 'bugun':
                startDate = endDate = today;
                break;
            case 'buHafta':
                const startOfWeek = new Date(today);
                startOfWeek.setDate(today.getDate() - today.getDay() + 1); // Pazartesi
                startDate = startOfWeek;
                endDate = today;
                break;
            case 'buAy':
                startDate = new Date(today.getFullYear(), today.getMonth(), 1);
                endDate = today;
                break;
            case 'son30Gun':
                startDate = new Date(today);
                startDate.setDate(today.getDate() - 30);
                endDate = today;
                break;
            case 'son3Ay':
                startDate = new Date(today);
                startDate.setMonth(today.getMonth() - 3);
                endDate = today;
                break;
            case 'son6Ay':
                startDate = new Date(today);
                startDate.setMonth(today.getMonth() - 6);
                endDate = today;
                break;
            case 'buYil':
                startDate = new Date(today.getFullYear(), 0, 1);
                endDate = today;
                break;
            default:
                return;
        }

        $('#BaslangicTarihi').val(formatDate(startDate));
        $('#BitisTarihi').val(formatDate(endDate));
        loadDevamsizlikList();
    }

    /**
     * Tarih formatla (YYYY-MM-DD)
     */
    function formatDate(date) {
        const year = date.getFullYear();
        const month = String(date.getMonth() + 1).padStart(2, '0');
        const day = String(date.getDate()).padStart(2, '0');
        return `${year}-${month}-${day}`;
    }

    /**
     * Gelişmiş arama
     */
    function performAdvancedSearch() {
        const searchData = {
            tip: window.DevamsizlikManager.currentTip,
            page: 1,
            pageSize: window.DevamsizlikManager.currentPageSize,
            baslangicTarihi: $('#BaslangicTarihi').val() || null,
            bitisTarihi: $('#BitisTarihi').val() || null,
            devamsizlikTuru: $('#DevamsizlikTuru').val() || null,
            mazeretliMi: $('#MazeretliMi').val() || null,
            searchTerm: $('#SearchTerm').val() || null,
            // Gelişmiş filtreler
            entityId: $('#EntityId').val() || null,
            olusturanKullaniciId: $('#OlusturanKullaniciId').val() || null,
            minTarih: $('#MinTarih').val() || null,
            maxTarih: $('#MaxTarih').val() || null
        };

        window.DevamsizlikManager.currentPage = 1;
        performSearch(searchData);
    }

    /**
     * Arama işlemi
     */
    function performSearch(searchData) {
        if (window.DevamsizlikManager.isLoading) return;
        
        window.DevamsizlikManager.isLoading = true;
        showLoading();

        $.ajax({
            url: '/Devamsizlik/GetFiltered',
            type: 'GET',
            data: searchData,
            headers: {
                'RequestVerificationToken': $('input[name="__RequestVerificationToken"]').val()
            },
            success: function(response) {
                if (response.success) {
                    updateTable(response.data);
                    updatePagination(response);
                    updateStats(response);
                    updateUrl(searchData);
                } else {
                    showError('Arama sırasında hata oluştu: ' + response.message);
                }
            },
            error: function() {
                showError('Arama sırasında bir hata oluştu.');
            },
            complete: function() {
                window.DevamsizlikManager.isLoading = false;
                hideLoading();
            }
        });
    }

    /**
     * URL'i güncelle
     */
    function updateUrl(searchData) {
        const url = new URL(window.location);
        Object.keys(searchData).forEach(key => {
            if (searchData[key] !== null && searchData[key] !== '') {
                url.searchParams.set(key, searchData[key]);
            } else {
                url.searchParams.delete(key);
            }
        });
        window.history.replaceState({}, '', url);
    }

    /**
     * Filtre kaydetme
     */
    function saveFilter() {
        const filterName = prompt('Filtre adını girin:');
        if (!filterName) return;

        const filterData = {
            name: filterName,
            tip: window.DevamsizlikManager.currentTip,
            baslangicTarihi: $('#BaslangicTarihi').val(),
            bitisTarihi: $('#BitisTarihi').val(),
            devamsizlikTuru: $('#DevamsizlikTuru').val(),
            mazeretliMi: $('#MazeretliMi').val(),
            searchTerm: $('#SearchTerm').val()
        };

        // LocalStorage'a kaydet
        const savedFilters = JSON.parse(localStorage.getItem('devamsizlikFilters') || '[]');
        savedFilters.push(filterData);
        localStorage.setItem('devamsizlikFilters', JSON.stringify(savedFilters));
        
        showSuccess('Filtre kaydedildi: ' + filterName);
        updateFilterDropdown();
    }

    /**
     * Kaydedilmiş filtreleri yükle
     */
    function loadSavedFilter(filterName) {
        const savedFilters = JSON.parse(localStorage.getItem('devamsizlikFilters') || '[]');
        const filter = savedFilters.find(f => f.name === filterName);
        
        if (filter) {
            window.DevamsizlikManager.currentTip = filter.tip;
            $('#BaslangicTarihi').val(filter.baslangicTarihi || '');
            $('#BitisTarihi').val(filter.bitisTarihi || '');
            $('#DevamsizlikTuru').val(filter.devamsizlikTuru || '');
            $('#MazeretliMi').val(filter.mazeretliMi || '');
            $('#SearchTerm').val(filter.searchTerm || '');
            
            loadDevamsizlikList();
            showSuccess('Filtre yüklendi: ' + filterName);
        }
    }

    /**
     * Filtre dropdown'ını güncelle
     */
    function updateFilterDropdown() {
        const savedFilters = JSON.parse(localStorage.getItem('devamsizlikFilters') || '[]');
        const dropdown = $('#savedFilters');
        dropdown.empty();
        dropdown.append('<option value="">Kaydedilmiş Filtreler</option>');
        
        savedFilters.forEach(filter => {
            dropdown.append(`<option value="${filter.name}">${filter.name}</option>`);
        });
    }

    /**
     * CSRF token al
     */
    function getCsrfToken() {
        return $('input[name="__RequestVerificationToken"]').val() || 
               $('meta[name="csrf-token"]').attr('content') || '';
    }

    /**
     * Güvenli AJAX çağrısı (CSRF token ile)
     */
    function secureAjax(options) {
        const defaultOptions = {
            headers: {
                'RequestVerificationToken': getCsrfToken(),
                'X-Requested-With': 'XMLHttpRequest'
            },
            beforeSend: function(xhr) {
                // XSS koruması için content type kontrolü
                if (options.data && typeof options.data === 'object') {
                    // Input sanitization
                    Object.keys(options.data).forEach(key => {
                        if (typeof options.data[key] === 'string') {
                            options.data[key] = sanitizeInput(options.data[key]);
                        }
                    });
                }
            }
        };

        return $.ajax($.extend(defaultOptions, options));
    }

    /**
     * Input sanitization
     */
    function sanitizeInput(input) {
        if (typeof input !== 'string') return input;
        
        return input
            .replace(/[<>]/g, '') // HTML tag'leri kaldır
            .replace(/javascript:/gi, '') // JavaScript URL'leri kaldır
            .replace(/on\w+=/gi, '') // Event handler'ları kaldır
            .trim();
    }

    /**
     * Output encoding
     */
    function encodeOutput(text) {
        if (typeof text !== 'string') return text;
        
        return text
            .replace(/&/g, '&amp;')
            .replace(/</g, '&lt;')
            .replace(/>/g, '&gt;')
            .replace(/"/g, '&quot;')
            .replace(/'/g, '&#x27;')
            .replace(/\//g, '&#x2F;');
    }

    // Global fonksiyonları window'a ekle
    window.DevamsizlikManager.changePage = changePage;
    window.DevamsizlikManager.changeTip = changeTip;
    window.DevamsizlikManager.clearFilters = clearFilters;
    window.DevamsizlikManager.changePageSize = changePageSize;
    window.DevamsizlikManager.loadDevamsizlikList = loadDevamsizlikList;
    window.DevamsizlikManager.setDateRangePreset = setDateRangePreset;
    window.DevamsizlikManager.performAdvancedSearch = performAdvancedSearch;
    window.DevamsizlikManager.saveFilter = saveFilter;
    window.DevamsizlikManager.loadSavedFilter = loadSavedFilter;
    window.DevamsizlikManager.secureAjax = secureAjax;
    window.DevamsizlikManager.sanitizeInput = sanitizeInput;
    window.DevamsizlikManager.encodeOutput = encodeOutput;
});
