/**
 * 🔧 Ortak JavaScript fonksiyonları
 * Tüm sayfalarda kullanılabilecek yardımcı fonksiyonlar
 */

// 📋 Global değişkenler
const CommonHelper = {
    // 🎨 Toast mesajları
    showToast: function(message, type = 'info', duration = 3000) {
        const toastContainer = document.getElementById('toast-container') || createToastContainer();
        
        const toast = document.createElement('div');
        toast.className = `toast align-items-center text-white bg-${type} border-0`;
        toast.setAttribute('role', 'alert');
        toast.setAttribute('aria-live', 'assertive');
        toast.setAttribute('aria-atomic', 'true');
        
        toast.innerHTML = `
            <div class="d-flex">
                <div class="toast-body">
                    ${message}
                </div>
                <button type="button" class="btn-close btn-close-white me-2 m-auto" data-bs-dismiss="toast"></button>
            </div>
        `;
        
        toastContainer.appendChild(toast);
        
        const bsToast = new bootstrap.Toast(toast, { delay: duration });
        bsToast.show();
        
        // Toast kapandığında DOM'dan kaldır
        toast.addEventListener('hidden.bs.toast', () => {
            toast.remove();
        });
    },

    // ✅ Başarı mesajı
    showSuccess: function(message) {
        this.showToast(message, 'success');
    },

    // ❌ Hata mesajı
    showError: function(message) {
        this.showToast(message, 'danger');
    },

    // ⚠️ Uyarı mesajı
    showWarning: function(message) {
        this.showToast(message, 'warning');
    },

    // ℹ️ Bilgi mesajı
    showInfo: function(message) {
        this.showToast(message, 'info');
    },

    // 🔄 Loading göster/gizle
    showLoading: function(show = true) {
        const loadingElement = document.getElementById('loading-overlay') || createLoadingOverlay();
        
        if (show) {
            loadingElement.style.display = 'flex';
        } else {
            loadingElement.style.display = 'none';
        }
    },

    // 🔍 Form validation
    validateForm: function(formId) {
        const form = document.getElementById(formId);
        if (!form) return false;

        const inputs = form.querySelectorAll('input[required], select[required], textarea[required]');
        let isValid = true;

        inputs.forEach(input => {
            if (!input.value.trim()) {
                this.markInvalid(input, 'Bu alan zorunludur');
                isValid = false;
            } else {
                this.markValid(input);
            }
        });

        return isValid;
    },

    // ❌ Geçersiz alan işaretle
    markInvalid: function(element, message) {
        element.classList.remove('is-valid');
        element.classList.add('is-invalid');
        
        // Hata mesajını göster
        let feedback = element.nextElementSibling;
        if (!feedback || !feedback.classList.contains('invalid-feedback')) {
            feedback = document.createElement('div');
            feedback.className = 'invalid-feedback';
            element.parentNode.insertBefore(feedback, element.nextSibling);
        }
        feedback.textContent = message;
    },

    // ✅ Geçerli alan işaretle
    markValid: function(element) {
        element.classList.remove('is-invalid');
        element.classList.add('is-valid');
        
        // Hata mesajını kaldır
        const feedback = element.nextElementSibling;
        if (feedback && feedback.classList.contains('invalid-feedback')) {
            feedback.remove();
        }
    },

    // 🔄 Form temizle
    clearForm: function(formId) {
        const form = document.getElementById(formId);
        if (!form) return;

        form.reset();
        
        // Validation sınıflarını temizle
        form.querySelectorAll('.is-valid, .is-invalid').forEach(element => {
            element.classList.remove('is-valid', 'is-invalid');
        });

        // Feedback mesajlarını temizle
        form.querySelectorAll('.valid-feedback, .invalid-feedback').forEach(element => {
            element.remove();
        });
    },

    // 📅 Tarih formatla
    formatDate: function(date) {
        if (!date) return '';
        
        const d = new Date(date);
        return d.toLocaleDateString('tr-TR');
    },

    // ⏰ Tarih ve saat formatla
    formatDateTime: function(dateTime) {
        if (!dateTime) return '';
        
        const d = new Date(dateTime);
        return d.toLocaleString('tr-TR');
    },

    // 💰 Para formatla
    formatCurrency: function(amount) {
        if (!amount) return '₺0,00';
        
        return new Intl.NumberFormat('tr-TR', {
            style: 'currency',
            currency: 'TRY'
        }).format(amount);
    },

    // 📱 Telefon formatla
    formatPhone: function(phone) {
        if (!phone) return '';
        
        const cleaned = phone.replace(/\D/g, '');
        if (cleaned.length === 10) {
            return `${cleaned.substring(0, 3)} ${cleaned.substring(3, 6)} ${cleaned.substring(6, 8)} ${cleaned.substring(8, 10)}`;
        }
        return phone;
    },

    // 🔍 Arama fonksiyonu
    debounce: function(func, wait) {
        let timeout;
        return function executedFunction(...args) {
            const later = () => {
                clearTimeout(timeout);
                func(...args);
            };
            clearTimeout(timeout);
            timeout = setTimeout(later, wait);
        };
    },

    // 📊 Tablo sıralama
    sortTable: function(tableId, columnIndex, dataType = 'string') {
        const table = document.getElementById(tableId);
        if (!table) return;

        const tbody = table.querySelector('tbody');
        const rows = Array.from(tbody.querySelectorAll('tr'));
        const header = table.querySelector(`th:nth-child(${columnIndex + 1})`);
        
        // Sıralama yönünü değiştir
        const isAscending = !header.classList.contains('sort-asc');
        
        // Önceki sıralama işaretlerini temizle
        table.querySelectorAll('th').forEach(th => {
            th.classList.remove('sort-asc', 'sort-desc');
        });
        
        // Yeni sıralama işaretini ekle
        header.classList.add(isAscending ? 'sort-asc' : 'sort-desc');

        // Satırları sırala
        rows.sort((a, b) => {
            const aValue = a.cells[columnIndex].textContent.trim();
            const bValue = b.cells[columnIndex].textContent.trim();
            
            let comparison = 0;
            
            switch (dataType) {
                case 'number':
                    comparison = parseFloat(aValue) - parseFloat(bValue);
                    break;
                case 'date':
                    comparison = new Date(aValue) - new Date(bValue);
                    break;
                default:
                    comparison = aValue.localeCompare(bValue, 'tr');
                    break;
            }
            
            return isAscending ? comparison : -comparison;
        });

        // Sıralanmış satırları tabloya ekle
        rows.forEach(row => tbody.appendChild(row));
    },

    // 🔄 AJAX isteği
    ajaxRequest: function(url, options = {}) {
        const defaultOptions = {
            method: 'GET',
            headers: {
                'Content-Type': 'application/json',
                'RequestVerificationToken': document.querySelector('input[name="__RequestVerificationToken"]')?.value || ''
            }
        };

        const finalOptions = { ...defaultOptions, ...options };
        
        if (finalOptions.data && finalOptions.method !== 'GET') {
            finalOptions.body = JSON.stringify(finalOptions.data);
        }

        return fetch(url, finalOptions)
            .then(response => {
                if (!response.ok) {
                    throw new Error(`HTTP error! status: ${response.status}`);
                }
                return response.json();
            })
            .catch(error => {
                console.error('AJAX Error:', error);
                this.showError('Bir hata oluştu. Lütfen tekrar deneyin.');
                throw error;
            });
    },

    // 📋 Modal işlemleri
    showModal: function(modalId) {
        const modal = document.getElementById(modalId);
        if (modal) {
            const bsModal = new bootstrap.Modal(modal);
            bsModal.show();
        }
    },

    hideModal: function(modalId) {
        const modal = document.getElementById(modalId);
        if (modal) {
            const bsModal = bootstrap.Modal.getInstance(modal);
            if (bsModal) {
                bsModal.hide();
            }
        }
    },

    // 🔍 Arama fonksiyonu
    searchTable: function(tableId, searchTerm) {
        const table = document.getElementById(tableId);
        if (!table) return;

        const rows = table.querySelectorAll('tbody tr');
        const term = searchTerm.toLowerCase();

        rows.forEach(row => {
            const text = row.textContent.toLowerCase();
            row.style.display = text.includes(term) ? '' : 'none';
        });
    },

    // 📊 Sayfalama
    paginateTable: function(tableId, pageSize = 10) {
        const table = document.getElementById(tableId);
        if (!table) return;

        const rows = Array.from(table.querySelectorAll('tbody tr'));
        const totalPages = Math.ceil(rows.length / pageSize);
        let currentPage = 1;

        function showPage(page) {
            const start = (page - 1) * pageSize;
            const end = start + pageSize;

            rows.forEach((row, index) => {
                row.style.display = (index >= start && index < end) ? '' : 'none';
            });
        }

        // Sayfalama kontrollerini oluştur
        const paginationContainer = document.createElement('div');
        paginationContainer.className = 'd-flex justify-content-center mt-3';
        paginationContainer.innerHTML = `
            <nav>
                <ul class="pagination">
                    <li class="page-item">
                        <button class="page-link" onclick="CommonHelper.prevPage()">Önceki</button>
                    </li>
                    <li class="page-item">
                        <span class="page-link" id="page-info">Sayfa 1 / ${totalPages}</span>
                    </li>
                    <li class="page-item">
                        <button class="page-link" onclick="CommonHelper.nextPage()">Sonraki</button>
                    </li>
                </ul>
            </nav>
        `;

        table.parentNode.insertBefore(paginationContainer, table.nextSibling);

        // İlk sayfayı göster
        showPage(1);

        // Sayfalama fonksiyonlarını global olarak ekle
        window.CommonHelper = window.CommonHelper || {};
        window.CommonHelper.prevPage = function() {
            if (currentPage > 1) {
                currentPage--;
                showPage(currentPage);
                document.getElementById('page-info').textContent = `Sayfa ${currentPage} / ${totalPages}`;
            }
        };

        window.CommonHelper.nextPage = function() {
            if (currentPage < totalPages) {
                currentPage++;
                showPage(currentPage);
                document.getElementById('page-info').textContent = `Sayfa ${currentPage} / ${totalPages}`;
            }
        };
    }
};

// 🎨 Toast container oluştur
function createToastContainer() {
    const container = document.createElement('div');
    container.id = 'toast-container';
    container.className = 'toast-container position-fixed top-0 end-0 p-3';
    container.style.zIndex = '9999';
    document.body.appendChild(container);
    return container;
}

// 🔄 Loading overlay oluştur
function createLoadingOverlay() {
    const overlay = document.createElement('div');
    overlay.id = 'loading-overlay';
    overlay.className = 'position-fixed top-0 start-0 w-100 h-100 d-flex justify-content-center align-items-center';
    overlay.style.cssText = 'background: rgba(0,0,0,0.5); z-index: 9999; display: none;';
    overlay.innerHTML = `
        <div class="spinner-border text-light" role="status">
            <span class="visually-hidden">Yükleniyor...</span>
        </div>
    `;
    document.body.appendChild(overlay);
    return overlay;
}

// 📋 Sayfa yüklendiğinde çalışacak fonksiyonlar
document.addEventListener('DOMContentLoaded', function() {
    // Tooltip'leri aktifleştir
    const tooltipTriggerList = [].slice.call(document.querySelectorAll('[data-bs-toggle="tooltip"]'));
    tooltipTriggerList.map(function (tooltipTriggerEl) {
        return new bootstrap.Tooltip(tooltipTriggerEl);
    });

    // Popover'ları aktifleştir
    const popoverTriggerList = [].slice.call(document.querySelectorAll('[data-bs-toggle="popover"]'));
    popoverTriggerList.map(function (popoverTriggerEl) {
        return new bootstrap.Popover(popoverTriggerEl);
    });

    // Form validation
    const forms = document.querySelectorAll('.needs-validation');
    forms.forEach(form => {
        form.addEventListener('submit', function(event) {
            if (!form.checkValidity()) {
                event.preventDefault();
                event.stopPropagation();
            }
            form.classList.add('was-validated');
        });
    });

    // Auto-save form data
    const autoSaveForms = document.querySelectorAll('[data-auto-save]');
    autoSaveForms.forEach(form => {
        const formId = form.id;
        const savedData = localStorage.getItem(`form_${formId}`);
        
        if (savedData) {
            try {
                const data = JSON.parse(savedData);
                Object.keys(data).forEach(key => {
                    const input = form.querySelector(`[name="${key}"]`);
                    if (input) {
                        input.value = data[key];
                    }
                });
            } catch (e) {
                console.error('Form data restore error:', e);
            }
        }

        // Form değişikliklerini kaydet
        form.addEventListener('input', CommonHelper.debounce(function() {
            const formData = new FormData(form);
            const data = {};
            for (let [key, value] of formData.entries()) {
                data[key] = value;
            }
            localStorage.setItem(`form_${formId}`, JSON.stringify(data));
        }, 1000));
    });
});

// 🌐 Global olarak erişilebilir hale getir
window.CommonHelper = CommonHelper; 