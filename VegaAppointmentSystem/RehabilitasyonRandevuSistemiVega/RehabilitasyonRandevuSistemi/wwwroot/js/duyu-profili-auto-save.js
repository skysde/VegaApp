/**
 * 🚀 Duyu Profili Otomatik Kaydetme ve UX İyileştirmeleri
 */
class DuyuProfiliAutoSave {
    constructor() {
        this.autoSaveInterval = 30000; // 30 saniye
        this.lastSaveTime = null;
        this.isDirty = false;
        this.formData = {};
        this.init();
    }

    init() {
        this.setupFormWatchers();
        this.setupAutoSave();
        this.setupProgressBar();
        this.setupValidation();
        this.setupKeyboardShortcuts();
    }

    /**
     * Form değişikliklerini izle
     */
    setupFormWatchers() {
        const form = document.getElementById('testForm');
        if (!form) return;

        // Tüm input'ları izle
        const inputs = form.querySelectorAll('input, select, textarea');
        inputs.forEach(input => {
            input.addEventListener('input', () => {
                this.isDirty = true;
                this.updateProgressBar();
            });

            input.addEventListener('change', () => {
                this.isDirty = true;
                this.updateProgressBar();
            });
        });

        // Form submit'te dirty flag'i temizle
        form.addEventListener('submit', () => {
            this.isDirty = false;
            this.hideProgressBar();
        });
    }

    /**
     * Otomatik kaydetme
     */
    setupAutoSave() {
        setInterval(() => {
            if (this.isDirty) {
                this.autoSave();
            }
        }, this.autoSaveInterval);
    }

    /**
     * Otomatik kaydetme işlemi
     */
    async autoSave() {
        try {
            const formData = new FormData(document.getElementById('testForm'));
            const data = Object.fromEntries(formData.entries());

            const response = await fetch('/BebeklikCagiDuyuProfili/AutoSave', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                    'RequestVerificationToken': document.querySelector('input[name="__RequestVerificationToken"]').value
                },
                body: JSON.stringify(data)
            });

            if (response.ok) {
                this.lastSaveTime = new Date();
                this.showAutoSaveNotification();
                this.isDirty = false;
            }
        } catch (error) {
            console.error('Otomatik kaydetme hatası:', error);
        }
    }

    /**
     * Progress bar kurulumu
     */
    setupProgressBar() {
        const progressHtml = `
            <div id="progressContainer" class="progress-container" style="display: none;">
                <div class="progress">
                    <div class="progress-bar" role="progressbar" style="width: 0%"></div>
                </div>
                <small class="text-muted">Form otomatik kaydediliyor...</small>
            </div>
        `;
        
        const form = document.getElementById('testForm');
        if (form) {
            form.insertAdjacentHTML('afterbegin', progressHtml);
        }
    }

    /**
     * Progress bar güncelleme
     */
    updateProgressBar() {
        const container = document.getElementById('progressContainer');
        if (container) {
            container.style.display = 'block';
        }
    }

    /**
     * Progress bar gizleme
     */
    hideProgressBar() {
        const container = document.getElementById('progressContainer');
        if (container) {
            container.style.display = 'none';
        }
    }

    /**
     * Otomatik kaydetme bildirimi
     */
    showAutoSaveNotification() {
        const notification = document.createElement('div');
        notification.className = 'alert alert-info alert-dismissible fade show position-fixed';
        notification.style.cssText = 'top: 20px; right: 20px; z-index: 9999; min-width: 300px;';
        notification.innerHTML = `
            <i class="fas fa-save"></i> Form otomatik kaydedildi
            <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
        `;

        document.body.appendChild(notification);

        // 3 saniye sonra kaldır
        setTimeout(() => {
            if (notification.parentNode) {
                notification.parentNode.removeChild(notification);
            }
        }, 3000);
    }

    /**
     * Form validasyonu
     */
    setupValidation() {
        const form = document.getElementById('testForm');
        if (!form) return;

        // Real-time validation
        const inputs = form.querySelectorAll('input[type="number"]');
        inputs.forEach(input => {
            input.addEventListener('blur', () => {
                this.validateInput(input);
            });
        });
    }

    /**
     * Input validasyonu
     */
    validateInput(input) {
        const value = parseInt(input.value);
        const min = parseInt(input.getAttribute('min')) || 0;
        const max = parseInt(input.getAttribute('max')) || 100;

        if (isNaN(value) || value < min || value > max) {
            input.classList.add('is-invalid');
            this.showValidationError(input, `Değer ${min}-${max} arasında olmalıdır`);
        } else {
            input.classList.remove('is-invalid');
            input.classList.add('is-valid');
            this.hideValidationError(input);
        }
    }

    /**
     * Validasyon hatası göster
     */
    showValidationError(input, message) {
        let errorDiv = input.parentNode.querySelector('.invalid-feedback');
        if (!errorDiv) {
            errorDiv = document.createElement('div');
            errorDiv.className = 'invalid-feedback';
            input.parentNode.appendChild(errorDiv);
        }
        errorDiv.textContent = message;
    }

    /**
     * Validasyon hatası gizle
     */
    hideValidationError(input) {
        const errorDiv = input.parentNode.querySelector('.invalid-feedback');
        if (errorDiv) {
            errorDiv.remove();
        }
    }

    /**
     * Klavye kısayolları
     */
    setupKeyboardShortcuts() {
        document.addEventListener('keydown', (e) => {
            // Ctrl+S: Kaydet
            if (e.ctrlKey && e.key === 's') {
                e.preventDefault();
                document.getElementById('testForm').submit();
            }

            // Ctrl+Shift+A: Analiz
            if (e.ctrlKey && e.shiftKey && e.key === 'A') {
                e.preventDefault();
                this.showAnalysisPreview();
            }
        });
    }

    /**
     * Analiz önizleme
     */
    showAnalysisPreview() {
        const formData = new FormData(document.getElementById('testForm'));
        const data = Object.fromEntries(formData.entries());

        // Skorları hesapla
        const skorlar = this.calculateScores(data);
        
        // Modal göster
        this.showAnalysisModal(skorlar);
    }

    /**
     * Skorları hesapla
     */
    calculateScores(data) {
        return {
            duyusalArayis: parseInt(data.DuyusalArayis) || 0,
            kacinma: parseInt(data.Kacinma) || 0,
            hassasiyet: parseInt(data.Hassasiyet) || 0,
            kayit: parseInt(data.Kayit) || 0,
            genelSurec: parseInt(data.GenelSurec) || 0,
            isitselSurec: parseInt(data.IsitselSurec) || 0,
            gorselSurec: parseInt(data.GorselSurec) || 0,
            dokunmaGelisimi: parseInt(data.DokunmaGelisimi) || 0,
            hareketSureci: parseInt(data.HareketSureci) || 0,
            oralDuyusalSurec: parseInt(data.OralDuyusalSurec) || 0,
            duyusalSurecleIliskiliDavranissalCevaplar: parseInt(data.DuyusalSurecleIliskiliDavranissalCevaplar) || 0
        };
    }

    /**
     * Analiz modal göster
     */
    showAnalysisModal(skorlar) {
        const modalHtml = `
            <div class="modal fade" id="analysisModal" tabindex="-1">
                <div class="modal-dialog modal-lg">
                    <div class="modal-content">
                        <div class="modal-header">
                            <h5 class="modal-title">📊 Analiz Önizleme</h5>
                            <button type="button" class="btn-close" data-bs-dismiss="modal"></button>
                        </div>
                        <div class="modal-body">
                            <div class="row">
                                <div class="col-md-6">
                                    <h6>Ana Kategoriler</h6>
                                    <ul class="list-group list-group-flush">
                                        <li class="list-group-item d-flex justify-content-between">
                                            <span>Duyusal Arayış</span>
                                            <span class="badge bg-primary">${skorlar.duyusalArayis}/35</span>
                                        </li>
                                        <li class="list-group-item d-flex justify-content-between">
                                            <span>Kaçınma</span>
                                            <span class="badge bg-primary">${skorlar.kacinma}/55</span>
                                        </li>
                                        <li class="list-group-item d-flex justify-content-between">
                                            <span>Hassasiyet</span>
                                            <span class="badge bg-primary">${skorlar.hassasiyet}/65</span>
                                        </li>
                                        <li class="list-group-item d-flex justify-content-between">
                                            <span>Kayıt</span>
                                            <span class="badge bg-primary">${skorlar.kayit}/55</span>
                                        </li>
                                    </ul>
                                </div>
                                <div class="col-md-6">
                                    <h6>Alt Parametreler</h6>
                                    <ul class="list-group list-group-flush">
                                        <li class="list-group-item d-flex justify-content-between">
                                            <span>Genel Süreç</span>
                                            <span class="badge bg-secondary">${skorlar.genelSurec}/50</span>
                                        </li>
                                        <li class="list-group-item d-flex justify-content-between">
                                            <span>İşitsel Süreç</span>
                                            <span class="badge bg-secondary">${skorlar.isitselSurec}/35</span>
                                        </li>
                                        <li class="list-group-item d-flex justify-content-between">
                                            <span>Görsel Süreç</span>
                                            <span class="badge bg-secondary">${skorlar.gorselSurec}/30</span>
                                        </li>
                                        <li class="list-group-item d-flex justify-content-between">
                                            <span>Dokunma Gelişimi</span>
                                            <span class="badge bg-secondary">${skorlar.dokunmaGelisimi}/30</span>
                                        </li>
                                    </ul>
                                </div>
                            </div>
                        </div>
                        <div class="modal-footer">
                            <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Kapat</button>
                            <button type="button" class="btn btn-primary" onclick="document.getElementById('testForm').submit()">
                                <i class="fas fa-save"></i> Kaydet ve Analiz Et
                            </button>
                        </div>
                    </div>
                </div>
            </div>
        `;

        // Mevcut modal'ı kaldır
        const existingModal = document.getElementById('analysisModal');
        if (existingModal) {
            existingModal.remove();
        }

        // Yeni modal ekle
        document.body.insertAdjacentHTML('beforeend', modalHtml);

        // Modal'ı göster
        const modal = new bootstrap.Modal(document.getElementById('analysisModal'));
        modal.show();
    }
}

// Sayfa yüklendiğinde başlat
document.addEventListener('DOMContentLoaded', () => {
    new DuyuProfiliAutoSave();
});
