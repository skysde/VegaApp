// 🚀 Randevu Index JavaScript - Professional Management System

/**
 * 🎯 Randevu Index Manager
 * Randevu listesi sayfası için tüm JavaScript işlevlerini yönetir
 */
class RandevuIndexManager {
    constructor() {
        this.selectedRandevular = new Set();
        this.currentSort = { column: null, direction: null };
        this.init();
    }

    /**
     * 🚀 Initialize the manager
     */
    init() {
        this.setupEventListeners();
        this.setupInitialState();
        console.log('🎯 Randevu Index Manager initialized');
    }

    /**
     * 🎯 Setup event listeners
     */
    setupEventListeners() {
        // Filtreleme event listeners
        document.addEventListener('change', (e) => {
            if (e.target.matches('#searchTerm')) {
                this.handleSearch(e.target.value);
            }
        });

        // Form submission
        const searchForm = document.querySelector('form[method="get"]');
        if (searchForm) {
            searchForm.addEventListener('submit', (e) => {
                e.preventDefault();
                this.handleFormSubmit();
            });
        }

        // Gelişmiş filtreler toggle (REMOVED - No longer needed)
        // const filterToggle = document.querySelector('[onclick="toggleAdvancedFilters()"]');
        // if (filterToggle) {
        //     filterToggle.addEventListener('click', this.toggleAdvancedFilters.bind(this));
        // }

        // Randevu silme
        document.addEventListener('click', (e) => {
            if (e.target.closest('[onclick*="randevuSil"]')) {
                const randevuId = e.target.closest('[data-randevu-id]')?.dataset.randevuId;
                if (randevuId) {
                    this.deleteRandevu(randevuId);
                }
            }
        });
    }

    /**
     * 🚀 Setup initial state
     */
    setupInitialState() {
        // Tarih filtrelerini otomatik doldur
        this.setDefaultDates();
        
        // Arama kutusuna odaklan
        const searchInput = document.getElementById('searchTerm');
        if (searchInput && !searchInput.value) {
            searchInput.focus();
        }

        // Tablo hover efektleri
        this.setupTableHoverEffects();
        
        // Initialize filter panel state
        this.initializeFilterPanelState();
    }

    /**
     * 🔄 Initialize filter panel state
     */
    initializeFilterPanelState() {
        const panel = document.getElementById('filterPanel');
        const icon = document.getElementById('filterToggleIcon');
        const text = document.getElementById('filterToggleText');
        
        if (panel && panel.style.display === 'block') {
            icon.className = 'fas fa-chevron-up me-1';
            text.textContent = 'Filtreleri Gizle';
        } else {
            icon.className = 'fas fa-chevron-down me-1';
            text.textContent = 'Filtreleri Göster';
        }
    }

    /**
     * 🔍 Handle search
     */
    handleSearch(query) {
        if (query.length < 2) return;
        
        // Debounce search
        clearTimeout(this.searchTimeout);
        this.searchTimeout = setTimeout(() => {
            this.performSearch(query);
        }, 300);
    }

    /**
     * 🔍 Perform search
     */
    performSearch(query) {
        const table = document.getElementById('randevuTable');
        if (!table) return;

        const rows = table.querySelectorAll('tbody tr');
        let visibleCount = 0;

        rows.forEach(row => {
            const text = row.textContent.toLowerCase();
            const isVisible = text.includes(query.toLowerCase());
            
            row.style.display = isVisible ? '' : 'none';
            if (isVisible) visibleCount++;
        });

        this.showToast(`${visibleCount} randevu bulundu`, 'info');
    }

    /**
     * 📅 Set default dates
     */
    setDefaultDates() {
        const today = new Date();
        const tomorrow = new Date(today);
        tomorrow.setDate(tomorrow.getDate() + 1);
        
        const baslangicTarihi = document.getElementById('baslangicTarihi');
        const bitisTarihi = document.getElementById('bitisTarihi');
        
        if (baslangicTarihi && !baslangicTarihi.value) {
            baslangicTarihi.value = today.toISOString().split('T')[0];
        }
        if (bitisTarihi && !bitisTarihi.value) {
            bitisTarihi.value = tomorrow.toISOString().split('T')[0];
        }
    }

    /**
     * 🔽 Toggle advanced filters (REMOVED - No longer needed)
     */
    toggleAdvancedFilters() {
        // Function removed - all filters are now visible by default
        console.log('Advanced filters toggle removed - all filters are now unified');
    }

    /**
     * 📋 Setup table hover effects
     */
    setupTableHoverEffects() {
        const tableRows = document.querySelectorAll('#randevuTable tbody tr');
        tableRows.forEach(row => {
            row.addEventListener('mouseenter', function() {
                this.style.backgroundColor = '#f8f9fa';
            });
            row.addEventListener('mouseleave', function() {
                this.style.backgroundColor = '';
            });
        });
    }

    /**
     * 🔄 Sort table
     */
    sortBy(column, direction) {
        const table = document.getElementById('randevuTable');
        if (!table) return;

        const tbody = table.querySelector('tbody');
        const rows = Array.from(tbody.querySelectorAll('tr'));
        
        // Aktif sıralama butonlarını güncelle
        this.updateActiveSortButtons(column, direction);
        
        // Sıralama işlemi
        rows.sort((a, b) => {
            let aValue, bValue;
            
            switch(column) {
                case 'tarih':
                    aValue = new Date(a.cells[1].querySelector('.fw-bold').textContent);
                    bValue = new Date(b.cells[1].querySelector('.fw-bold').textContent);
                    break;
                case 'danisan':
                    aValue = a.cells[2].querySelector('.fw-bold').textContent.toLowerCase();
                    bValue = b.cells[2].querySelector('.fw-bold').textContent.toLowerCase();
                    break;
                case 'terapist':
                    aValue = a.cells[3].querySelector('.fw-bold').textContent.toLowerCase();
                    bValue = b.cells[3].querySelector('.fw-bold').textContent.toLowerCase();
                    break;
                case 'sure':
                    aValue = parseInt(a.cells[5].textContent.replace(/\D/g, ''));
                    bValue = parseInt(b.cells[5].textContent.replace(/\D/g, ''));
                    break;
                case 'ucret':
                    aValue = parseFloat(a.cells[6].textContent.replace(/[^\d.,]/g, '').replace(',', '.'));
                    bValue = parseFloat(b.cells[6].textContent.replace(/[^\d.,]/g, '').replace(',', '.'));
                    break;
                default:
                    return 0;
            }
            
            if (direction === 'asc') {
                return aValue > bValue ? 1 : aValue < bValue ? -1 : 0;
            } else {
                return aValue < bValue ? 1 : aValue > bValue ? -1 : 0;
            }
        });
        
        // Sıralanmış satırları tabloya geri ekle
        rows.forEach(row => tbody.appendChild(row));
        
        this.showToast(`${column} sütununa göre ${direction === 'asc' ? 'artan' : 'azalan'} sıralandı`, 'success');
    }

    /**
     * 🔄 Update active sort buttons
     */
    updateActiveSortButtons(column, direction) {
        // Tüm sıralama butonlarını pasif yap
        document.querySelectorAll('.sort-buttons .btn').forEach(btn => {
            btn.classList.remove('active');
        });
        
        // Aktif sıralama butonunu aktif yap
        const activeButton = document.querySelector(`[onclick="sortBy('${column}', '${direction}')"]`);
        if (activeButton) {
            activeButton.classList.add('active');
        }
    }

    /**
     * 🔄 Toggle select all
     */
    toggleSelectAll() {
        const selectAllCheckbox = document.getElementById('selectAll');
        const checkboxes = document.querySelectorAll('.randevu-checkbox');
        
        checkboxes.forEach(checkbox => {
            checkbox.checked = selectAllCheckbox.checked;
        });
        
        this.updateBulkActions();
    }

    /**
     * 🔄 Update bulk actions
     */
    updateBulkActions() {
        const checkboxes = document.querySelectorAll('.randevu-checkbox:checked');
        const bulkPanel = document.getElementById('bulkActionsPanel');
        const selectedCount = document.getElementById('selectedCount');
        
        if (checkboxes.length > 0) {
            bulkPanel.style.display = 'block';
            selectedCount.textContent = checkboxes.length;
        } else {
            bulkPanel.style.display = 'none';
        }
        
        // Select all checkbox'ını güncelle
        const selectAllCheckbox = document.getElementById('selectAll');
        const allCheckboxes = document.querySelectorAll('.randevu-checkbox');
        const checkedCheckboxes = document.querySelectorAll('.randevu-checkbox:checked');
        
        if (checkedCheckboxes.length === 0) {
            selectAllCheckbox.indeterminate = false;
            selectAllCheckbox.checked = false;
        } else if (checkedCheckboxes.length === allCheckboxes.length) {
            selectAllCheckbox.indeterminate = false;
            selectAllCheckbox.checked = true;
        } else {
            selectAllCheckbox.indeterminate = true;
        }
    }

    /**
     * 🔄 Clear selection
     */
    clearSelection() {
        const checkboxes = document.querySelectorAll('.randevu-checkbox');
        const selectAllCheckbox = document.getElementById('selectAll');
        
        checkboxes.forEach(checkbox => {
            checkbox.checked = false;
        });
        
        selectAllCheckbox.checked = false;
        selectAllCheckbox.indeterminate = false;
        
        this.updateBulkActions();
    }

    /**
     * 🔄 Bulk cancel
     */
    bulkCancel() {
        const selectedIds = this.getSelectedIds();
        if (selectedIds.length === 0) return;
        
        if (confirm(`${selectedIds.length} randevuyu iptal etmek istediğinizden emin misiniz?`)) {
            this.performBulkAction('cancel', selectedIds);
        }
    }

    /**
     * 🔄 Bulk delete
     */
    bulkDelete() {
        const selectedIds = this.getSelectedIds();
        if (selectedIds.length === 0) return;
        
        if (confirm(`${selectedIds.length} randevuyu silmek istediğinizden emin misiniz? Bu işlem geri alınamaz!`)) {
            this.performBulkAction('delete', selectedIds);
        }
    }

    /**
     * 🔄 Bulk mark paid
     */
    bulkMarkPaid() {
        const selectedIds = this.getSelectedIds();
        if (selectedIds.length === 0) return;
        
        if (confirm(`${selectedIds.length} randevuyu ödendi olarak işaretlemek istediğinizden emin misiniz?`)) {
            this.performBulkAction('markPaid', selectedIds);
        }
    }

    /**
     * 🔄 Get selected IDs
     */
    getSelectedIds() {
        const checkboxes = document.querySelectorAll('.randevu-checkbox:checked');
        return Array.from(checkboxes).map(checkbox => checkbox.value);
    }

    /**
     * 🔄 Perform bulk action
     */
    performBulkAction(action, ids) {
        this.showLoading();
        
        fetch('/Randevu/BulkAction', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
                'RequestVerificationToken': document.querySelector('input[name="__RequestVerificationToken"]').value
            },
            body: JSON.stringify({
                action: action,
                ids: ids
            })
        })
        .then(response => response.json())
        .then(data => {
            this.hideLoading();
            if (data.success) {
                this.showToast(`${ids.length} randevu başarıyla ${action === 'cancel' ? 'iptal edildi' : action === 'delete' ? 'silindi' : 'ödendi olarak işaretlendi'}`, 'success');
                this.clearSelection();
                setTimeout(() => location.reload(), 1000);
            } else {
                this.showToast(data.message || 'İşlem sırasında bir hata oluştu', 'error');
            }
        })
        .catch(error => {
            this.hideLoading();
            console.error('Error:', error);
            this.showToast('İşlem sırasında bir hata oluştu', 'error');
        });
    }

    /**
     * 🗑️ Delete single randevu
     */
    deleteRandevu(id) {
        if (confirm('Bu randevuyu silmek istediğinizden emin misiniz?')) {
            this.showLoading();
            
            fetch(`/Randevu/Sil/${id}`, {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                    'RequestVerificationToken': document.querySelector('input[name="__RequestVerificationToken"]').value
                }
            })
            .then(response => response.json())
            .then(data => {
                this.hideLoading();
                if (data.success) {
                    this.showToast('Randevu başarıyla silindi', 'success');
                    setTimeout(() => location.reload(), 1000);
                } else {
                    this.showToast(data.message || 'Randevu silinirken bir hata oluştu', 'error');
                }
            })
            .catch(error => {
                this.hideLoading();
                console.error('Error:', error);
                this.showToast('Bir hata oluştu!', 'error');
            });
        }
    }

    /**
     * 🖨️ Print table
     */
    printTable() {
        window.print();
    }

    /**
     * 📊 Export to Excel
     */
    exportToExcel() {
        const table = document.getElementById('randevuTable');
        if (!table) {
            this.showToast('Yazdırılacak tablo bulunamadı!', 'error');
            return;
        }

        const html = table.outerHTML;
        const url = 'data:application/vnd.ms-excel,' + encodeURIComponent(html);
        const downloadLink = document.createElement("a");
        document.body.appendChild(downloadLink);
        downloadLink.href = url;
        downloadLink.download = `randevular_${new Date().toISOString().split('T')[0]}.xls`;
        downloadLink.click();
        document.body.removeChild(downloadLink);
        this.showToast('Excel dosyası başarıyla indirildi!', 'success');
    }

    /**
     * 📄 Export to PDF
     */
    exportToPDF() {
        const table = document.getElementById('randevuTable');
        if (!table) {
            this.showToast('Yazdırılacak tablo bulunamadı!', 'error');
            return;
        }

        const html = `
            <!DOCTYPE html>
            <html>
            <head>
                <title>Randevu Raporu</title>
                <style>
                    body { font-family: Arial, sans-serif; }
                    table { width: 100%; border-collapse: collapse; margin-top: 20px; }
                    th, td { border: 1px solid #ddd; padding: 8px; text-align: left; }
                    th { background-color: #f2f2f2; font-weight: bold; }
                    .header { text-align: center; margin-bottom: 20px; }
                    .date { color: #666; font-size: 12px; }
                </style>
            </head>
            <body>
                <div class="header">
                    <h1>Randevu Raporu</h1>
                    <div class="date">Oluşturulma Tarihi: ${new Date().toLocaleDateString('tr-TR')}</div>
                </div>
                ${table.outerHTML}
            </body>
            </html>
        `;
        
        const blob = new Blob([html], { type: 'text/html' });
        const url = URL.createObjectURL(blob);
        const downloadLink = document.createElement("a");
        document.body.appendChild(downloadLink);
        downloadLink.href = url;
        downloadLink.download = `randevular_${new Date().toISOString().split('T')[0]}.html`;
        downloadLink.click();
        document.body.removeChild(downloadLink);
        URL.revokeObjectURL(url);
        this.showToast('PDF dosyası başarıyla indirildi!', 'success');
    }

    /**
     * 📊 Export to CSV
     */
    exportToCSV() {
        const table = document.getElementById('randevuTable');
        if (!table) {
            this.showToast('Yazdırılacak tablo bulunamadı!', 'error');
            return;
        }

        let csv = [];
        const rows = table.querySelectorAll('tr');
        
        for (let i = 0; i < rows.length; i++) {
            const row = [], cols = rows[i].querySelectorAll('td, th');
            
            for (let j = 0; j < cols.length; j++) {
                let cellText = cols[j].innerText.replace(/\n/g, ' ').replace(/\s+/g, ' ').trim();
                cellText = cellText.replace(/"/g, '""');
                row.push('"' + cellText + '"');
            }
            csv.push(row.join(','));
        }
        
        const csvContent = csv.join('\n');
        const blob = new Blob([csvContent], { type: 'text/csv;charset=utf-8;' });
        const link = document.createElement("a");
        if (link.download !== undefined) {
            const url = URL.createObjectURL(blob);
            link.setAttribute("href", url);
            link.setAttribute("download", `randevular_${new Date().toISOString().split('T')[0]}.csv`);
            link.style.visibility = 'hidden';
            document.body.appendChild(link);
            link.click();
            document.body.removeChild(link);
            URL.revokeObjectURL(url);
        }
        this.showToast('CSV dosyası başarıyla indirildi!', 'success');
    }

    /**
     * 🔄 Filter randevular (UPDATED - Now uses unified form)
     */
    filterRandevular(aktifMi) {
        // This function is now handled by the unified form submission
        console.log('filterRandevular called with:', aktifMi);
        // The form will handle the filtering automatically
    }

    /**
     * 🏷️ Filter by danışan tipi (UPDATED - Now uses unified form)
     */
    filterByDanisanTipi(tip) {
        // This function is now handled by the unified form submission
        console.log('filterByDanisanTipi called with:', tip);
        // The form will handle the filtering automatically
    }

    /**
     * 🔄 Toggle filter panel visibility
     */
    toggleFilterPanel() {
        const panel = document.getElementById('filterPanel');
        const icon = document.getElementById('filterToggleIcon');
        const text = document.getElementById('filterToggleText');
        
        if (panel.style.display === 'none') {
            panel.style.display = 'block';
            icon.className = 'fas fa-chevron-up me-1';
            text.textContent = 'Filtreleri Gizle';
        } else {
            panel.style.display = 'none';
            icon.className = 'fas fa-chevron-down me-1';
            text.textContent = 'Filtreleri Göster';
        }
    }

    /**
     * 🧹 Clear search input
     */
    clearSearch() {
        const searchInput = document.getElementById('searchTerm');
        if (searchInput) {
            searchInput.value = '';
            searchInput.focus();
        }
    }

    /**
     * 🚀 Apply quick filters
     */
    applyQuickFilter(filterType) {
        const form = document.getElementById('filterForm');
        if (!form) return;

        // Reset all filters first
        this.resetAllFilters();

        const today = new Date();
        const tomorrow = new Date(today);
        tomorrow.setDate(tomorrow.getDate() + 1);
        const weekEnd = new Date(today);
        weekEnd.setDate(today.getDate() + 7);

        switch(filterType) {
            case 'today':
                document.getElementById('baslangicTarihi').value = today.toISOString().split('T')[0];
                document.getElementById('bitisTarihi').value = today.toISOString().split('T')[0];
                break;
            case 'tomorrow':
                document.getElementById('baslangicTarihi').value = tomorrow.toISOString().split('T')[0];
                document.getElementById('bitisTarihi').value = tomorrow.toISOString().split('T')[0];
                break;
            case 'thisWeek':
                document.getElementById('baslangicTarihi').value = today.toISOString().split('T')[0];
                document.getElementById('bitisTarihi').value = weekEnd.toISOString().split('T')[0];
                break;
            case 'evaluation':
                document.getElementById('randevuTuru').value = '1';
                break;
            case 'followup':
                document.getElementById('randevuTuru').value = '2';
                break;
            case 'unpaid':
                document.getElementById('odemeDurumu').value = 'false';
                break;
        }

        // Show filter panel if it's hidden
        const panel = document.getElementById('filterPanel');
        if (panel.style.display === 'none') {
            this.toggleFilterPanel();
        }

        // Submit form
        form.submit();
    }

    /**
     * 🔄 Reset all filters
     */
    resetAllFilters() {
        const form = document.getElementById('filterForm');
        if (!form) return;

        // Reset all form inputs
        const inputs = form.querySelectorAll('input, select');
        inputs.forEach(input => {
            if (input.type === 'text' || input.type === 'date') {
                input.value = '';
            } else if (input.type === 'checkbox' || input.type === 'radio') {
                input.checked = false;
            } else if (input.tagName === 'SELECT') {
                input.selectedIndex = 0;
            }
        });
    }

    /**
     * 👥 Show group participants
     */
    grupKatilimcilariniGoster(randevuId) {
        fetch(`/Randevu/GrupKatilimcilar/${randevuId}`)
            .then(response => response.json())
            .then(data => {
                if (data.success) {
                    this.showGroupParticipantsModal(data.participants, data.randevuBilgileri);
                } else {
                    this.showToast('Katılımcı bilgileri alınamadı: ' + data.message, 'error');
                }
            })
            .catch(error => {
                console.error('Error:', error);
                this.showToast('Bir hata oluştu!', 'error');
            });
    }

    /**
     * 📋 Show group participants modal
     */
    showGroupParticipantsModal(participants, randevuBilgileri) {
        const modalHtml = `
            <div class="modal fade" id="grupKatilimcilarModal" tabindex="-1">
                <div class="modal-dialog modal-lg">
                    <div class="modal-content">
                        <div class="modal-header">
                            <h5 class="modal-title">
                                <i class="fas fa-users text-info me-2"></i>
                                Grup Seansı Katılımcıları
                            </h5>
                            <button type="button" class="btn-close" data-bs-dismiss="modal"></button>
                        </div>
                        <div class="modal-body">
                            <div class="row mb-3">
                                <div class="col-md-6">
                                    <strong>Seans Bilgileri:</strong><br>
                                    <small class="text-muted">
                                        ${randevuBilgileri.tarih} - ${randevuBilgileri.saat}<br>
                                        ${randevuBilgileri.seansTipi}<br>
                                        ${randevuBilgileri.terapist}
                                    </small>
                                </div>
                                <div class="col-md-6">
                                    <strong>Toplam Katılımcı:</strong> ${participants.length} kişi<br>
                                    <strong>Toplam Ücret:</strong> ₺${randevuBilgileri.toplamUcret}<br>
                                    <strong>Kişi Başı:</strong> ₺${randevuBilgileri.kisiBasinaUcret}
                                </div>
                            </div>
                            <div class="table-responsive">
                                <table class="table table-sm">
                                    <thead>
                                        <tr>
                                            <th>#</th>
                                            <th>Ad Soyad</th>
                                            <th>Telefon</th>
                                            <th>Durum</th>
                                        </tr>
                                    </thead>
                                    <tbody>
                                        ${participants.map((participant, index) => `
                                            <tr>
                                                <td>${index + 1}</td>
                                                <td>
                                                    <div class="d-flex align-items-center">
                                                        <div class="participant-avatar me-2">${participant.adSoyad.charAt(0).toUpperCase()}</div>
                                                        ${participant.adSoyad}
                                                    </div>
                                                </td>
                                                <td>${participant.telefon || '-'}</td>
                                                <td>
                                                    <span class="status-badge badge-success">Katılımcı</span>
                                                </td>
                                            </tr>
                                        `).join('')}
                                    </tbody>
                                </table>
                            </div>
                        </div>
                        <div class="modal-footer">
                            <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Kapat</button>
                        </div>
                    </div>
                </div>
            </div>
        `;
        
        // Mevcut modal'ı kaldır
        const existingModal = document.getElementById('grupKatilimcilarModal');
        if (existingModal) {
            existingModal.remove();
        }
        
        // Yeni modal'ı ekle ve göster
        document.body.insertAdjacentHTML('beforeend', modalHtml);
        const modal = new bootstrap.Modal(document.getElementById('grupKatilimcilarModal'));
        modal.show();
    }

    /**
     * 🍞 Show toast notification
     */
    showToast(message, type = 'success') {
        const toastContainer = document.getElementById('toast-container') || this.createToastContainer();
        
        const toast = document.createElement('div');
        toast.className = `toast toast-${type} fade-in`;
        toast.innerHTML = `
            <i class="fas fa-${type === 'success' ? 'check' : type === 'error' ? 'exclamation' : 'info'} me-2"></i>
            ${message}
            <button type="button" class="btn-close ms-auto" onclick="this.parentElement.remove()"></button>
        `;
        
        toastContainer.appendChild(toast);
        
        // 3 saniye sonra otomatik kaldır
        setTimeout(() => {
            if (toast.parentElement) {
                toast.style.animation = 'slideOut 0.3s ease-out';
                setTimeout(() => toast.remove(), 300);
            }
        }, 3000);
    }

    /**
     * 🍞 Create toast container
     */
    createToastContainer() {
        const container = document.createElement('div');
        container.id = 'toast-container';
        container.className = 'toast-container';
        document.body.appendChild(container);
        return container;
    }

    /**
     * 🔄 Show loading
     */
    showLoading() {
        const loading = document.createElement('div');
        loading.id = 'loadingOverlay';
        loading.className = 'loading-overlay';
        loading.innerHTML = `
            <div class="loading">
                <div class="spinner-border text-primary me-2"></div>
                İşlem yapılıyor...
            </div>
        `;
        document.body.appendChild(loading);
    }

    /**
     * 🔄 Hide loading
     */
    hideLoading() {
        const loading = document.getElementById('loadingOverlay');
        if (loading) {
            loading.remove();
        }
    }
}

// 🚀 Global instance
let randevuIndexManager;

// 🚀 Initialize when DOM is ready
document.addEventListener('DOMContentLoaded', function() {
    randevuIndexManager = new RandevuIndexManager();
    
    // Global functions for backward compatibility
    window.sortBy = (column, direction) => randevuIndexManager.sortBy(column, direction);
    window.toggleSelectAll = () => randevuIndexManager.toggleSelectAll();
    window.updateBulkActions = () => randevuIndexManager.updateBulkActions();
    window.clearSelection = () => randevuIndexManager.clearSelection();
    window.bulkCancel = () => randevuIndexManager.bulkCancel();
    window.bulkDelete = () => randevuIndexManager.bulkDelete();
    window.bulkMarkPaid = () => randevuIndexManager.bulkMarkPaid();
    window.randevuSil = (id) => randevuIndexManager.deleteRandevu(id);
    window.printTable = () => randevuIndexManager.printTable();
    window.exportToExcel = () => randevuIndexManager.exportToExcel();
    window.exportToPDF = () => randevuIndexManager.exportToPDF();
    window.exportToCSV = () => randevuIndexManager.exportToCSV();
    window.filterRandevular = (aktifMi) => randevuIndexManager.filterRandevular(aktifMi);
    window.filterByDanisanTipi = (tip) => randevuIndexManager.filterByDanisanTipi(tip);
    window.grupKatilimcilariniGoster = (randevuId) => randevuIndexManager.grupKatilimcilariniGoster(randevuId);
    window.toggleAdvancedFilters = () => randevuIndexManager.toggleAdvancedFilters();
    window.toggleFilterPanel = () => randevuIndexManager.toggleFilterPanel();
    window.clearSearch = () => randevuIndexManager.clearSearch();
    window.applyQuickFilter = (filterType) => randevuIndexManager.applyQuickFilter(filterType);
    window.showToast = (message, type) => randevuIndexManager.showToast(message, type);
});
