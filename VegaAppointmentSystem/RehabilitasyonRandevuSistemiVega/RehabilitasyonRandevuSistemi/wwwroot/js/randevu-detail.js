/**
 * 🎯 Randevu Detay Sayfası - Sadeleştirilmiş JavaScript
 * Modern, performanslı ve maintainable kod yapısı
 */

class RandevuDetailManager {
    constructor() {
        this.config = {
            randevuId: null,
            isGrupSeansi: false,
            danisanId: null,
            csrfToken: null
        };
        
        this.elements = {
            loadingOverlay: null,
            toastContainer: null
        };
        
        this.init();
    }

    /**
     * 🚀 Initialize the manager
     */
    init() {
        this.setupConfig();
        this.bindEvents();
        this.setupAnimations();
        this.loadInitialData();
    }

    /**
     * ⚙️ Setup configuration from DOM
     */
    setupConfig() {
        const randevuIdEl = document.querySelector('[data-randevu-id]');
        const csrfTokenEl = document.querySelector('input[name="__RequestVerificationToken"]');
        
        if (randevuIdEl) {
            this.config.randevuId = parseInt(randevuIdEl.dataset.randevuId);
        }
        
        if (csrfTokenEl) {
            this.config.csrfToken = csrfTokenEl.value;
        }
        
        // Check if it's a group session
        this.config.isGrupSeansi = document.body.classList.contains('grup-seansi');
    }

    /**
     * 🎯 Bind event listeners
     */
    bindEvents() {
        // Global error handler
        window.addEventListener('error', this.handleGlobalError.bind(this));
        
        // Form submissions
        document.addEventListener('submit', this.handleFormSubmit.bind(this));
        
        // Button clicks
        document.addEventListener('click', this.handleButtonClick.bind(this));
        
        // Modal events
        document.addEventListener('show.bs.modal', this.handleModalShow.bind(this));
        document.addEventListener('hide.bs.modal', this.handleModalHide.bind(this));
        
        // New component events
        this.handleNewComponentEvents();
    }

    /**
     * 🎨 Setup animations and observers
     */
    setupAnimations() {
        // Intersection Observer for scroll animations
        const observer = new IntersectionObserver((entries) => {
            entries.forEach(entry => {
                if (entry.isIntersecting) {
                    entry.target.classList.add('fade-in');
                }
            });
        }, {
            threshold: 0.1,
            rootMargin: '0px 0px -50px 0px'
        });

        // Observe all cards
        document.querySelectorAll('.info-card, .quick-actions, .reports-section').forEach(card => {
            observer.observe(card);
        });
    }

    /**
     * 📊 Load initial data
     */
    loadInitialData() {
        if (this.config.isGrupSeansi) {
            this.loadGrupKatilimcilar();
        }
        
        // Load any additional data if needed
        this.loadSeansRaporlari();
    }

    /**
     * 🎯 Event Handlers
     */
    handleGlobalError(event) {
        console.error('Global error:', event.error);
        this.showToast('error', 'Beklenmeyen bir hata oluştu. Lütfen sayfayı yenileyin.');
    }

    /**
     * 🎨 Handle new component events
     */
    handleNewComponentEvents() {
        // Terapist bilgileri için telefon/email linkleri
        document.querySelectorAll('.terapist-info a[href^="tel:"], .terapist-info a[href^="mailto:"]').forEach(link => {
            link.addEventListener('click', (e) => {
                this.trackInteraction('terapist_contact', link.href);
            });
        });

        // Grup seansı katılımcı durumu güncelleme
        document.querySelectorAll('.katilimci-durum').forEach(badge => {
            badge.addEventListener('click', (e) => {
                this.handleKatilimciDurumChange(e.target);
            });
        });

        // Tekrarlayan randevu linkleri
        document.querySelectorAll('.tekrar-info a').forEach(link => {
            link.addEventListener('click', (e) => {
                this.trackInteraction('tekrar_randevu_navigation', link.href);
            });
        });

        // Sistem bilgileri toggle
        const systemInfoToggle = document.querySelector('[data-action="toggle-system-info"]');
        if (systemInfoToggle) {
            systemInfoToggle.addEventListener('click', (e) => {
                this.toggleSystemInfo();
            });
        }
    }

    /**
     * 👥 Handle katılımcı durumu değişikliği
     */
    handleKatilimciDurumChange(badge) {
        const katilimciId = badge.dataset.katilimciId;
        const currentDurum = badge.dataset.durum;
        
        // Durum seçenekleri
        const durumlar = ['bekliyor', 'katildi', 'gelmedi'];
        const currentIndex = durumlar.indexOf(currentDurum);
        const nextIndex = (currentIndex + 1) % durumlar.length;
        const nextDurum = durumlar[nextIndex];
        
        // UI güncelle
        badge.dataset.durum = nextDurum;
        badge.textContent = this.getDurumText(nextDurum);
        badge.className = `katilimci-durum ${nextDurum}`;
        
        // API çağrısı
        this.updateKatilimciDurum(katilimciId, nextDurum);
    }

    /**
     * 📊 Update katılımcı durumu via API
     */
    async updateKatilimciDurum(katilimciId, yeniDurum) {
        try {
            this.showLoading();
            
            const response = await fetch('/Randevu/UpdateKatilimciDurum', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                    'RequestVerificationToken': this.config.csrfToken
                },
                body: JSON.stringify({
                    katilimciId: katilimciId,
                    yeniDurum: yeniDurum
                })
            });
            
            if (response.ok) {
                this.showToast('success', 'Katılımcı durumu güncellendi');
            } else {
                throw new Error('Güncelleme başarısız');
            }
        } catch (error) {
            console.error('Katılımcı durumu güncelleme hatası:', error);
            this.showToast('error', 'Durum güncellenirken hata oluştu');
        } finally {
            this.hideLoading();
        }
    }

    /**
     * 🔍 Toggle sistem bilgileri görünürlüğü
     */
    toggleSystemInfo() {
        const systemInfo = document.querySelector('.system-info');
        if (systemInfo) {
            systemInfo.classList.toggle('d-none');
        }
    }

    /**
     * 📞 Track user interactions
     */
    trackInteraction(action, data) {
        console.log(`User interaction: ${action}`, data);
        // Analytics tracking could be added here
    }

    /**
     * 📝 Get durum text for display
     */
    getDurumText(durum) {
        const durumTexts = {
            'bekliyor': 'Bekliyor',
            'katildi': 'Katıldı',
            'gelmedi': 'Gelmedi'
        };
        return durumTexts[durum] || durum;
    }

    handleFormSubmit(event) {
        const form = event.target;
        if (form.classList.contains('needs-validation')) {
            if (!form.checkValidity()) {
                event.preventDefault();
                event.stopPropagation();
                form.classList.add('was-validated');
            }
        }
    }

    handleButtonClick(event) {
        const button = event.target.closest('button');
        if (!button) return;

        // Prevent disabled button clicks
        if (button.disabled) {
            event.preventDefault();
            return;
        }

        // Handle specific button actions
        const action = button.dataset.action;
        if (action) {
            this.handleAction(action, button);
        }
    }

    handleModalShow(event) {
        const modal = event.target;
        // Focus first input in modal
        const firstInput = modal.querySelector('input, textarea, select');
        if (firstInput) {
            setTimeout(() => firstInput.focus(), 100);
        }
    }

    handleModalHide(event) {
        const modal = event.target;
        // Reset form if exists
        const form = modal.querySelector('form');
        if (form) {
            form.reset();
            form.classList.remove('was-validated');
        }
    }

    /**
     * 🎯 Action Handlers
     */
    handleAction(action, button) {
        switch (action) {
            case 'edit-note':
                this.editShortNote();
                break;
            case 'save-note':
                this.saveShortNote();
                break;
            case 'cancel-note':
                this.cancelShortNoteEdit();
                break;
            case 'toggle-reports':
                this.toggleSeansRaporlari();
                break;
            case 'add-payment':
                this.showPaymentModal();
                break;
            case 'cancel-appointment':
                this.cancelAppointment();
                break;
            case 'delete-appointment':
                this.deleteAppointment();
                break;
            default:
                console.warn('Unknown action:', action);
        }
    }

    /**
     * 📝 Note Management
     */
    editShortNote() {
        const display = document.getElementById('shortNoteDisplay');
        const editor = document.getElementById('shortNoteEditor');
        
        if (display && editor) {
            display.style.display = 'none';
            editor.style.display = 'block';
            
            const textarea = editor.querySelector('textarea');
            if (textarea) {
                textarea.focus();
            }
        }
    }

    cancelShortNoteEdit() {
        const display = document.getElementById('shortNoteDisplay');
        const editor = document.getElementById('shortNoteEditor');
        
        if (display && editor) {
            display.style.display = 'block';
            editor.style.display = 'none';
        }
    }

    async saveShortNote() {
        const textarea = document.getElementById('shortNoteTextArea');
        if (!textarea) return;

        const noteText = textarea.value.trim();
        if (!noteText) {
            this.showToast('warning', 'Lütfen bir not yazınız.');
            return;
        }

        this.showLoading();

        try {
            const response = await fetch('/Randevu/NotEkle', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/x-www-form-urlencoded',
                    'RequestVerificationToken': this.config.csrfToken
                },
                body: `randevuId=${this.config.randevuId}&not=${encodeURIComponent(noteText)}`
            });

            const data = await response.json();
            
            if (data.success) {
                this.showToast('success', '✅ Kısa not başarıyla kaydedildi!');
                setTimeout(() => location.reload(), 1500);
            } else {
                this.showToast('error', '❌ ' + (data.message || 'Not kaydedilirken hata oluştu.'));
            }
        } catch (error) {
            console.error('Error:', error);
            this.showToast('error', '❌ Bir hata oluştu. Lütfen tekrar deneyiniz.');
        } finally {
            this.hideLoading();
        }
    }

    /**
     * 📋 Reports Management
     */
    toggleSeansRaporlari() {
        const reportsList = document.getElementById('seansRaporlariList');
        if (!reportsList) return;

        if (reportsList.style.display === 'none') {
            this.loadSeansRaporlari();
            reportsList.style.display = 'block';
        } else {
            reportsList.style.display = 'none';
        }
    }

    async loadSeansRaporlari() {
        const reportsList = document.getElementById('seansRaporlariList');
        if (!reportsList) return;

        this.showLoading();

        try {
            const response = await fetch(`/SeansNotu/GetSeansNotlari?randevuId=${this.config.randevuId}`);
            const data = await response.json();

            if (data.success && data.seansNotlari && data.seansNotlari.length > 0) {
                this.displaySeansRaporlari(data.seansNotlari);
            } else {
                reportsList.innerHTML = `
                    <div class="text-center py-4">
                        <i class="fas fa-file-alt fa-2x text-muted mb-3"></i>
                        <p class="text-muted">Bu randevu için henüz detaylı rapor eklenmemiş.</p>
                        <a href="/SeansNotu/Ekle?randevuId=${this.config.randevuId}" class="btn btn-primary">
                            📝 İlk Raporu Ekle
                        </a>
                    </div>
                `;
            }
        } catch (error) {
            console.error('Error loading seans raporlari:', error);
            reportsList.innerHTML = `
                <div class="alert alert-danger">
                    <i class="fas fa-exclamation-triangle me-2"></i>
                    Seans raporları yüklenirken bir hata oluştu.
                </div>
            `;
        } finally {
            this.hideLoading();
        }
    }

    displaySeansRaporlari(raporlar) {
        const reportsList = document.getElementById('seansRaporlariList');
        if (!reportsList) return;

        let html = '<div class="row">';
        
        raporlar.forEach((rapor, index) => {
            const degerlendirmeYildizlari = rapor.seansDegerlendirmesi ? 
                '★'.repeat(rapor.seansDegerlendirmesi) + '☆'.repeat(5 - rapor.seansDegerlendirmesi) : 
                'Değerlendirilmemiş';
            
            html += `
                <div class="col-md-6 mb-3">
                    <div class="info-card">
                        <div class="d-flex justify-content-between align-items-center mb-3">
                            <h6 class="mb-0">📋 Rapor #${index + 1}</h6>
                            <div>
                                <a href="/SeansNotu/Detay/${rapor.id}" class="btn btn-sm btn-outline">
                                    👁️ Görüntüle
                                </a>
                                <a href="/SeansNotu/Duzenle/${rapor.id}" class="btn btn-sm btn-outline">
                                    ✏️ Düzenle
                                </a>
                            </div>
                        </div>
                        <div class="info-grid">
                            <div class="info-item">
                                <label>📅 Tarih</label>
                                <p>${new Date(rapor.seansTarihi).toLocaleDateString('tr-TR')}</p>
                            </div>
                            <div class="info-item">
                                <label>👨‍⚕️ Terapist</label>
                                <p>${rapor.terapistAdi}</p>
                            </div>
                            <div class="info-item">
                                <label>⭐ Değerlendirme</label>
                                <p>${degerlendirmeYildizlari}</p>
                            </div>
                            <div class="info-item">
                                <label>✅ Katılım</label>
                                <span class="status-badge ${rapor.danisanKatilimi ? 'geldi' : 'gelmedi'}">
                                    ${rapor.danisanKatilimi ? 'Katıldı' : 'Katılmadı'}
                                </span>
                            </div>
                        </div>
                        ${rapor.not ? `
                            <div class="mt-3">
                                <label>📝 Not</label>
                                <p class="text-muted" style="font-size: 0.9em;">
                                    ${rapor.not.length > 100 ? rapor.not.substring(0, 100) + '...' : rapor.not}
                                </p>
                            </div>
                        ` : ''}
                    </div>
                </div>
            `;
        });
        
        html += '</div>';
        reportsList.innerHTML = html;
    }

    /**
     * 💰 Payment Management
     */
    showPaymentModal() {
        const modal = new bootstrap.Modal(document.getElementById('odemeModal'));
        modal.show();
    }

    async savePayment() {
        const formData = {
            randevuId: this.config.randevuId,
            danisanId: document.getElementById('danisanId')?.value,
            tutar: parseFloat(document.getElementById('odemeTutar')?.value),
            tarih: document.getElementById('odemeTarih')?.value,
            aciklama: document.getElementById('odemeAciklama')?.value,
            odemeAlindi: document.getElementById('odemeOdendi')?.checked
        };
        
        if (!formData.tutar || formData.tutar <= 0) {
            this.showToast('warning', 'Lütfen geçerli bir tutar giriniz.');
            return;
        }
        
        this.showLoading();
        
        try {
            const response = await fetch('/api/OdemeApi/CreateOdeme', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                    'RequestVerificationToken': this.config.csrfToken
                },
                body: JSON.stringify(formData)
            });
            
            const data = await response.json();
            
            if (data.success) {
                this.showToast('success', 'Ödeme başarıyla kaydedildi!');
                setTimeout(() => location.reload(), 1500);
            } else {
                this.showToast('error', data.message || 'Ödeme kaydedilirken hata oluştu.');
            }
        } catch (error) {
            console.error('Error:', error);
            this.showToast('error', 'Bir hata oluştu. Lütfen tekrar deneyin.');
        } finally {
            this.hideLoading();
        }
    }

    /**
     * ❌ Appointment Actions
     */
    cancelAppointment() {
        const iptalNedeni = prompt('İptal nedeni giriniz (zorunlu):');
        
        if (!iptalNedeni || iptalNedeni.trim() === '') {
            this.showToast('warning', 'İptal nedeni zorunludur!');
            return;
        }
        
        if (confirm('Bu randevuyu iptal etmek istediğinizden emin misiniz?')) {
            this.performAppointmentAction('IptalEt', { iptalNedeni });
        }
    }

    deleteAppointment() {
        if (confirm('Bu randevuyu silmek istediğinizden emin misiniz?')) {
            this.performAppointmentAction('Sil');
        }
    }

    async performAppointmentAction(action, data = {}) {
        this.showLoading();
        
        try {
            const response = await fetch(`/Randevu/${action}`, {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/x-www-form-urlencoded',
                    'RequestVerificationToken': this.config.csrfToken
                },
                body: new URLSearchParams({ id: this.config.randevuId, ...data })
            });
            
            if (response.redirected) {
                window.location.href = response.url;
            } else {
                const result = await response.json();
                if (result.success) {
                    this.showToast('success', result.message);
                    setTimeout(() => window.location.href = '/Randevu', 1500);
                } else {
                    this.showToast('error', result.message);
                }
            }
        } catch (error) {
            console.error('Error:', error);
            this.showToast('error', 'Bir hata oluştu!');
        } finally {
            this.hideLoading();
        }
    }

    /**
     * 🎨 UI Helpers
     */
    showLoading() {
        if (!this.elements.loadingOverlay) {
            this.elements.loadingOverlay = document.createElement('div');
            this.elements.loadingOverlay.className = 'loading-overlay';
            this.elements.loadingOverlay.innerHTML = `
                <div class="loading">
                    <div class="spinner"></div>
                    Yükleniyor...
                </div>
            `;
            document.body.appendChild(this.elements.loadingOverlay);
        }
        this.elements.loadingOverlay.style.display = 'flex';
    }

    hideLoading() {
        if (this.elements.loadingOverlay) {
            this.elements.loadingOverlay.style.display = 'none';
        }
    }

    showToast(type, message) {
        if (!this.elements.toastContainer) {
            this.elements.toastContainer = document.createElement('div');
            this.elements.toastContainer.className = 'toast-container position-fixed top-0 end-0 p-3';
            this.elements.toastContainer.style.zIndex = '9999';
            document.body.appendChild(this.elements.toastContainer);
        }

        const toastId = 'toast-' + Date.now();
        const toastHtml = `
            <div id="${toastId}" class="toast align-items-center text-white bg-${type} border-0" role="alert">
                <div class="d-flex">
                    <div class="toast-body">
                        ${message}
                    </div>
                    <button type="button" class="btn-close btn-close-white me-2 m-auto" data-bs-dismiss="toast"></button>
                </div>
            </div>
        `;
        
        this.elements.toastContainer.insertAdjacentHTML('beforeend', toastHtml);
        
        const toastElement = document.getElementById(toastId);
        const toast = new bootstrap.Toast(toastElement);
        toast.show();
        
        setTimeout(() => {
            if (toastElement) {
                toastElement.remove();
            }
        }, 5000);
    }
}

// 🚀 Initialize when DOM is ready
document.addEventListener('DOMContentLoaded', function() {
    window.randevuDetailManager = new RandevuDetailManager();
});

// 🎯 Global functions for backward compatibility
function editShortNote() {
    if (window.randevuDetailManager) {
        window.randevuDetailManager.editShortNote();
    }
}

function cancelShortNoteEdit() {
    if (window.randevuDetailManager) {
        window.randevuDetailManager.cancelShortNoteEdit();
    }
}

function saveShortNote() {
    if (window.randevuDetailManager) {
        window.randevuDetailManager.saveShortNote();
    }
}

function toggleSeansRaporlari() {
    if (window.randevuDetailManager) {
        window.randevuDetailManager.toggleSeansRaporlari();
    }
}

function odemeEkle() {
    if (window.randevuDetailManager) {
        window.randevuDetailManager.showPaymentModal();
    }
}

function odemeKaydet() {
    if (window.randevuDetailManager) {
        window.randevuDetailManager.savePayment();
    }
}

function randevuIptalEt(id) {
    if (window.randevuDetailManager) {
        window.randevuDetailManager.cancelAppointment();
    }
}

function randevuSil(id) {
    if (window.randevuDetailManager) {
        window.randevuDetailManager.deleteAppointment();
    }
}
