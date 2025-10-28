/**
 * 🎯 Randevu Düzenleme Sayfası - Modüler JavaScript
 * Modern, performanslı ve maintainable kod yapısı
 */

class RandevuEditManager {
    constructor() {
        this.config = {
            randevuId: null,
            isGrupSeansi: false,
            danisanId: null,
            csrfToken: null
        };
        
        this.elements = {
            form: null,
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
        this.setupFormValidation();
        this.setupDateTimeHandlers();
        this.setupGroupSessionHandlers();
        this.setupRecurringHandlers();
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
        
        // Get form element
        this.elements.form = document.querySelector('.appointment-edit-form');
        this.elements.loadingOverlay = document.getElementById('loading-overlay');
    }

    /**
     * 📝 Setup form validation
     */
    setupFormValidation() {
        if (!this.elements.form) return;

        // Real-time validation
        const inputs = this.elements.form.querySelectorAll('input, select, textarea');
        inputs.forEach(input => {
            input.addEventListener('blur', () => this.validateField(input));
            input.addEventListener('input', () => this.clearFieldError(input));
        });

        // Form submit validation
        this.elements.form.addEventListener('submit', (e) => {
            if (!this.validateForm()) {
                e.preventDefault();
                this.showValidationErrors();
            }
        });
    }

    /**
     * 🕐 Setup date/time handlers
     */
    setupDateTimeHandlers() {
        const tarihInput = document.getElementById('randevuTarih');
        const saatInput = document.getElementById('randevuSaat');
        const sureInput = document.querySelector('input[name="SureDakika"]');
        const bitisDisplay = document.getElementById('bitis-zamani-display');

        if (tarihInput && saatInput && sureInput) {
            const updateBitis = () => {
                const tarih = tarihInput.value;
                const saat = saatInput.value;
                const sure = parseInt(sureInput.value) || 40;

                if (tarih && saat) {
                    const baslangic = new Date(`${tarih}T${saat}`);
                    const bitis = new Date(baslangic.getTime() + (sure * 60000));
                    
                    if (bitisDisplay) {
                        bitisDisplay.value = bitis.toLocaleString('tr-TR', {
                            day: '2-digit',
                            month: '2-digit',
                            year: 'numeric',
                            hour: '2-digit',
                            minute: '2-digit'
                        });
                    }
                }
            };

            tarihInput.addEventListener('change', updateBitis);
            saatInput.addEventListener('change', updateBitis);
            sureInput.addEventListener('input', updateBitis);
        }
    }

    /**
     * 👥 Setup group session handlers
     */
    setupGroupSessionHandlers() {
        const grupCheckbox = document.getElementById('grup-seansi-checkbox');
        const grupSection = document.getElementById('grup-seansi-section');
        const danisanSelect = document.getElementById('danisan-select');
        const addParticipantBtn = document.getElementById('add-participant');
        const selectedParticipants = document.getElementById('selected-participants');

        if (grupCheckbox && grupSection) {
            grupCheckbox.addEventListener('change', (e) => {
                if (e.target.checked) {
                    grupSection.style.display = 'block';
                } else {
                    grupSection.style.display = 'none';
                }
            });
        }

        if (addParticipantBtn && danisanSelect && selectedParticipants) {
            addParticipantBtn.addEventListener('click', () => {
                const selectedValue = danisanSelect.value;
                const selectedText = danisanSelect.options[danisanSelect.selectedIndex].text;

                if (selectedValue && !this.isParticipantSelected(selectedValue)) {
                    this.addParticipant(selectedValue, selectedText);
                    danisanSelect.value = '';
                }
            });
        }

        // Remove participant handlers
        if (selectedParticipants) {
            selectedParticipants.addEventListener('click', (e) => {
                if (e.target.classList.contains('remove-participant')) {
                    const danisanId = e.target.dataset.danisanId;
                    this.removeParticipant(danisanId);
                }
            });
        }
    }

    /**
     * 🔄 Setup recurring appointment handlers
     */
    setupRecurringHandlers() {
        const tekrarlayanCheckbox = document.getElementById('tekrarlayan-checkbox');
        const tekrarPeriyoduGroup = document.getElementById('tekrar-periyodu-group');
        const tekrarSayisiGroup = document.getElementById('tekrar-sayisi-group');
        const onKayitNotuGroup = document.getElementById('on-kayit-notu-group');

        if (tekrarlayanCheckbox) {
            tekrarlayanCheckbox.addEventListener('change', (e) => {
                const isChecked = e.target.checked;
                
                if (tekrarPeriyoduGroup) {
                    tekrarPeriyoduGroup.style.display = isChecked ? 'block' : 'none';
                }
                if (tekrarSayisiGroup) {
                    tekrarSayisiGroup.style.display = isChecked ? 'block' : 'none';
                }
                if (onKayitNotuGroup) {
                    onKayitNotuGroup.style.display = isChecked ? 'block' : 'none';
                }
            });
        }
    }

    /**
     * ✅ Validate single field
     */
    validateField(field) {
        const value = field.value.trim();
        const fieldName = field.name;
        let isValid = true;
        let errorMessage = '';

        // Required field validation
        if (field.hasAttribute('required') && !value) {
            isValid = false;
            errorMessage = `${fieldName} alanı zorunludur.`;
        }

        // Specific field validations
        switch (fieldName) {
            case 'SureDakika':
                const sure = parseInt(value);
                if (sure < 15 || sure > 480) {
                    isValid = false;
                    errorMessage = 'Süre 15-480 dakika arasında olmalıdır.';
                }
                break;
            case 'Ucret':
                const ucret = parseFloat(value);
                if (ucret < 0 || ucret > 10000) {
                    isValid = false;
                    errorMessage = 'Ücret 0-10.000 TL arasında olmalıdır.';
                }
                break;
        }

        if (!isValid) {
            this.showFieldError(field, errorMessage);
        } else {
            this.clearFieldError(field);
        }

        return isValid;
    }

    /**
     * ✅ Validate entire form
     */
    validateForm() {
        const inputs = this.elements.form.querySelectorAll('input[required], select[required], textarea[required]');
        let isFormValid = true;

        inputs.forEach(input => {
            if (!this.validateField(input)) {
                isFormValid = false;
            }
        });

        return isFormValid;
    }

    /**
     * ❌ Show field error
     */
    showFieldError(field, message) {
        this.clearFieldError(field);
        
        const errorDiv = document.createElement('div');
        errorDiv.className = 'field-error text-danger';
        errorDiv.textContent = message;
        
        field.classList.add('is-invalid');
        field.parentNode.appendChild(errorDiv);
    }

    /**
     * ✅ Clear field error
     */
    clearFieldError(field) {
        field.classList.remove('is-invalid');
        const errorDiv = field.parentNode.querySelector('.field-error');
        if (errorDiv) {
            errorDiv.remove();
        }
    }

    /**
     * 📋 Show validation errors summary
     */
    showValidationErrors() {
        const summary = document.getElementById('validation-summary');
        const errorsList = document.getElementById('validation-errors');
        
        if (summary && errorsList) {
            const errorFields = this.elements.form.querySelectorAll('.is-invalid');
            errorsList.innerHTML = '';
            
            errorFields.forEach(field => {
                const errorDiv = field.parentNode.querySelector('.field-error');
                if (errorDiv) {
                    const li = document.createElement('li');
                    li.textContent = `${field.name}: ${errorDiv.textContent}`;
                    errorsList.appendChild(li);
                }
            });
            
            summary.style.display = 'block';
            summary.scrollIntoView({ behavior: 'smooth' });
        }
    }

    /**
     * 👥 Check if participant is already selected
     */
    isParticipantSelected(danisanId) {
        const hiddenInputs = document.querySelectorAll('#hidden-participants input[value="' + danisanId + '"]');
        return hiddenInputs.length > 0;
    }

    /**
     * ➕ Add participant to group session
     */
    addParticipant(danisanId, danisanName) {
        const selectedParticipants = document.getElementById('selected-participants');
        const hiddenParticipants = document.getElementById('hidden-participants');
        
        if (selectedParticipants && hiddenParticipants) {
            // Add visual tag
            const tag = document.createElement('span');
            tag.className = 'participant-tag';
            tag.setAttribute('data-danisan-id', danisanId);
            tag.innerHTML = `
                ${danisanName}
                <button type="button" class="remove-participant" data-danisan-id="${danisanId}">×</button>
            `;
            selectedParticipants.appendChild(tag);
            
            // Add hidden input
            const hiddenInput = document.createElement('input');
            hiddenInput.type = 'hidden';
            hiddenInput.name = 'DanisanIdleri';
            hiddenInput.value = danisanId;
            hiddenParticipants.appendChild(hiddenInput);
        }
    }

    /**
     * ➖ Remove participant from group session
     */
    removeParticipant(danisanId) {
        const tag = document.querySelector(`.participant-tag[data-danisan-id="${danisanId}"]`);
        const hiddenInput = document.querySelector(`#hidden-participants input[value="${danisanId}"]`);
        
        if (tag) tag.remove();
        if (hiddenInput) hiddenInput.remove();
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
        
        // Field changes
        document.addEventListener('change', this.handleFieldChange.bind(this));
        document.addEventListener('input', this.handleFieldInput.bind(this));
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

        // Observe all form sections
        document.querySelectorAll('.form-section').forEach(section => {
            observer.observe(section);
        });
    }

    /**
     * 📊 Load initial data
     */
    loadInitialData() {
        // Load terapistler if needed
        this.loadTerapistler();
        
        // Setup timepicker
        this.setupTimepicker();
        
        // Calculate initial end time
        this.calculateEndTime();
        
        // Setup initial state
        this.setupInitialState();
        
        // Setup new component handlers
        this.setupNewComponentHandlers();
        
        // Initialize new features
        this.initializeNewFeatures();
    }

    /**
     * 🚀 Initialize new features
     */
    initializeNewFeatures() {
        // Initialize grup seansı state
        this.handleGrupSeansiChange();
        
        // Initialize tekrarlayan randevu state
        this.handleTekrarlayanRandevuChange();
        
        // Initialize randevu türü state
        this.handleRandevuTuruChange();
        
        // Initialize tekrar periyodu state
        this.handleTekrarPeriyoduChange();
        
        // Initialize değerlendirme state
        const degerlendirmeCheckbox = document.getElementById('degerlendirme-checkbox');
        if (degerlendirmeCheckbox) {
            this.handleDegerlendirmeChange(degerlendirmeCheckbox.checked);
        }
    }

    /**
     * 🎯 Event Handlers
     */
    handleGlobalError(event) {
        console.error('Global error:', event.error);
        this.showToast('error', 'Beklenmeyen bir hata oluştu. Lütfen sayfayı yenileyin.');
    }

    handleFormSubmit(event) {
        const form = event.target;
        if (form.classList.contains('appointment-edit-form')) {
            if (!form.checkValidity()) {
                event.preventDefault();
                event.stopPropagation();
                form.classList.add('was-validated');
                this.showToast('error', 'Lütfen tüm gerekli alanları doldurun.');
            } else {
                this.showLoading();
            }
        }
    }

    handleButtonClick(event) {
        const button = event.target.closest('button');
        if (!button) return;

        const action = button.dataset.action;
        if (action) {
            this.handleAction(action, button);
        }
    }

    handleFieldChange(event) {
        const field = event.target;
        
        // Terapist değişikliği
        if (field.id === 'terapist-select') {
            this.handleTerapistChange(field.value);
        }
        
        // Durum değişikliği
        if (field.id === 'durum-select') {
            this.handleDurumChange(field.value);
        }
        
        // Tarih/saat değişikliği
        if (field.id === 'randevuTarih' || field.id === 'randevuSaat') {
            this.updateBaslangic();
        }
    }

    handleFieldInput(event) {
        const field = event.target;
        
        // Süre değişikliği
        if (field.name === 'SureDakika') {
            this.calculateEndTime();
        }
    }

    /**
     * 👨‍⚕️ Handle terapist change
     */
    async handleTerapistChange(terapistId) {
        if (!terapistId) {
            this.clearUzmanlikAlani();
            return;
        }

        try {
            this.showLoading();
            
            const response = await fetch(`/api/randevu/terapist-uzmanlik-alani?terapistId=${terapistId}`, {
                method: 'GET',
                headers: {
                    'Content-Type': 'application/json',
                    'RequestVerificationToken': this.config.csrfToken
                }
            });

            if (response.ok) {
                const data = await response.json();
                if (data.success) {
                    this.setUzmanlikAlani(data.uzmanlikAlani, data.uzmanlikAlaniId);
                }
            }
        } catch (error) {
            console.error('Uzmanlık alanı alınırken hata:', error);
            this.showToast('error', 'Uzmanlık alanı alınırken hata oluştu.');
        } finally {
            this.hideLoading();
        }
    }

    /**
     * 📊 Handle durum change
     */
    handleDurumChange(durum) {
        const iptalAlani = document.getElementById('iptal-nedeni-alani');
        if (iptalAlani) {
            const isIptal = durum.toLowerCase().includes('iptal');
            iptalAlani.style.display = isIptal ? 'block' : 'none';
        }
    }

    /**
     * 🕐 Setup timepicker
     */
    setupTimepicker() {
        const saatInput = document.getElementById('randevuSaat');
        if (saatInput && typeof ModernTimePicker !== 'undefined') {
            if (!saatInput.hasAttribute('data-timepicker-initialized')) {
                new ModernTimePicker(saatInput, {
                    presets: [
                        '09:00', '09:15', '09:30', '09:45',
                        '10:00', '10:15', '10:30', '10:45',
                        '11:00', '11:15', '11:30', '11:45',
                        '12:00', '12:15', '12:30', '12:45',
                        '13:00', '13:15', '13:30', '13:45',
                        '14:00', '14:15', '14:30', '14:45',
                        '15:00', '15:15', '15:30', '15:45',
                        '16:00', '16:15', '16:30', '16:45',
                        '17:00', '17:15', '17:30', '17:45'
                    ]
                });
                saatInput.setAttribute('data-timepicker-initialized', 'true');
            }
        }
    }

    /**
     * 📅 Update başlangıç zamanı
     */
    updateBaslangic() {
        const tarihInput = document.getElementById('randevuTarih');
        const saatInput = document.getElementById('randevuSaat');
        const baslangicHidden = document.getElementById('baslangicHidden');
        
        if (tarihInput && saatInput && baslangicHidden) {
            const tarih = tarihInput.value;
            const saat = saatInput.value;
            
            if (tarih && saat) {
                const datetime = new Date(tarih + 'T' + saat);
                const isoString = datetime.toISOString().slice(0, 16);
                baslangicHidden.value = isoString;
                
                // Bitiş zamanını yeniden hesapla
                this.calculateEndTime();
            }
        }
    }

    /**
     * ⏰ Calculate end time
     */
    calculateEndTime() {
        const tarihInput = document.getElementById('randevuTarih');
        const saatInput = document.getElementById('randevuSaat');
        const sureInput = document.querySelector('input[name="SureDakika"]');
        const bitisDisplay = document.getElementById('bitis-zamani-display');
        
        if (tarihInput && saatInput && sureInput && bitisDisplay) {
            const tarih = tarihInput.value;
            const saat = saatInput.value;
            const sure = parseInt(sureInput.value) || 40;
            
            if (tarih && saat) {
                const baslangic = new Date(tarih + 'T' + saat);
                const bitis = new Date(baslangic.getTime() + (sure * 60 * 1000));
                
                bitisDisplay.value = bitis.toLocaleString('tr-TR', {
                    day: '2-digit',
                    month: '2-digit',
                    year: 'numeric',
                    hour: '2-digit',
                    minute: '2-digit'
                });
            }
        }
    }

    /**
     * 👨‍⚕️ Load terapistler
     */
    async loadTerapistler() {
        const terapistSelect = document.getElementById('terapist-select');
        if (!terapistSelect || terapistSelect.children.length > 1) return;

        try {
            const response = await fetch('/api/takvim/terapistler', {
                method: 'GET',
                headers: {
                    'Content-Type': 'application/json',
                    'RequestVerificationToken': this.config.csrfToken
                }
            });

            if (response.ok) {
                const data = await response.json();
                if (data.success && data.data) {
                    terapistSelect.innerHTML = '<option value="">Terapist seçiniz</option>';
                    data.data.forEach(terapist => {
                        const option = document.createElement('option');
                        option.value = terapist.Id;
                        option.textContent = terapist.AdSoyad;
                        terapistSelect.appendChild(option);
                    });
                }
            }
        } catch (error) {
            console.error('Terapistler yüklenirken hata:', error);
        }
    }

    /**
     * 🧠 Set uzmanlık alanı
     */
    setUzmanlikAlani(uzmanlikAlani, uzmanlikAlaniId) {
        const display = document.getElementById('uzmanlik-alani-display');
        const hidden = document.getElementById('uzmanlik-alani-id');
        
        if (display) display.value = uzmanlikAlani;
        if (hidden) hidden.value = uzmanlikAlaniId;
    }

    /**
     * 🧠 Clear uzmanlık alanı
     */
    clearUzmanlikAlani() {
        const display = document.getElementById('uzmanlik-alani-display');
        const hidden = document.getElementById('uzmanlik-alani-id');
        
        if (display) display.value = '';
        if (hidden) hidden.value = '';
    }

    /**
     * 🎯 Setup initial state
     */
    setupInitialState() {
        // İptal nedeni alanını kontrol et
        const durumSelect = document.getElementById('durum-select');
        if (durumSelect) {
            this.handleDurumChange(durumSelect.value);
        }
    }

    /**
     * 🎯 Handle specific actions
     */
    handleAction(action, button) {
        switch (action) {
            case 'save':
                this.saveForm();
                break;
            case 'cancel':
                this.cancelForm();
                break;
            case 'reset':
                this.resetForm();
                break;
            default:
                console.log('Unknown action:', action);
        }
    }

    /**
     * 👥 Handle grup seansı changes
     */
    handleGrupSeansiChange() {
        const grupSeansiMi = document.querySelector('input[name="GrupSeansiMi"]');
        const grupBilgileri = document.querySelector('.grup-seansi-bilgileri');
        
        if (grupSeansiMi && grupBilgileri) {
            grupBilgileri.style.display = grupSeansiMi.checked ? 'block' : 'none';
        }
    }

    /**
     * 🔄 Handle tekrarlayan randevu changes
     */
    handleTekrarlayanRandevuChange() {
        const tekrarlayanMi = document.querySelector('input[name="TekrarlayanMi"]');
        const tekrarBilgileri = document.querySelector('.tekrarlayan-randevu-bilgileri');
        
        if (tekrarlayanMi && tekrarBilgileri) {
            tekrarBilgileri.style.display = tekrarlayanMi.checked ? 'block' : 'none';
        }
    }

    /**
     * 🏷️ Handle randevu türü changes
     */
    handleRandevuTuruChange() {
        const randevuTuruSelect = document.getElementById('randevu-turu-select');
        const randevuTuruBilgi = document.getElementById('randevu-turu-bilgi');
        const randevuTuruAciklama = document.getElementById('randevu-turu-aciklama');
        const degerlendirmeCheckbox = document.getElementById('degerlendirme-checkbox');
        
        if (randevuTuruSelect && randevuTuruBilgi && randevuTuruAciklama) {
            const selectedValue = randevuTuruSelect.value;
            const selectedText = randevuTuruSelect.options[randevuTuruSelect.selectedIndex]?.text;
            
            if (selectedValue) {
                randevuTuruBilgi.style.display = 'block';
                randevuTuruAciklama.textContent = `Seçilen tür: ${selectedText}`;
                
                // Değerlendirme randevusu kontrolü
                if (degerlendirmeCheckbox) {
                    degerlendirmeCheckbox.checked = selectedValue === '1'; // Değerlendirme = 1, Devamlı Takip = 2
                }
            } else {
                randevuTuruBilgi.style.display = 'none';
            }
        }
    }

    /**
     * 🔄 Handle tekrar periyodu changes
     */
    handleTekrarPeriyoduChange() {
        const tekrarPeriyoduSelect = document.getElementById('tekrar-periyodu-select');
        const tekrarSayisiInput = document.querySelector('input[name="TekrarSayisi"]');
        const tekrarBilgiText = document.getElementById('tekrar-bilgi-text');
        
        if (tekrarPeriyoduSelect && tekrarSayisiInput && tekrarBilgiText) {
            const periyod = parseInt(tekrarPeriyoduSelect.value);
            const sayi = parseInt(tekrarSayisiInput.value) || 1;
            
            let aciklama = '';
            switch (periyod) {
                case 1:
                    aciklama = `Haftalık olarak ${sayi} kez tekrarlanacak`;
                    break;
                case 2:
                    aciklama = `2 haftada bir olarak ${sayi} kez tekrarlanacak`;
                    break;
                case 3:
                    aciklama = `Aylık olarak ${sayi} kez tekrarlanacak`;
                    break;
                default:
                    aciklama = 'Tekrar periyodu seçiniz';
            }
            
            tekrarBilgiText.textContent = aciklama;
        }
    }

    /**
     * 🎯 Setup new component event handlers
     */
    setupNewComponentHandlers() {
        // Grup seansı checkbox
        const grupSeansiCheckbox = document.querySelector('input[name="GrupSeansiMi"]');
        if (grupSeansiCheckbox) {
            grupSeansiCheckbox.addEventListener('change', this.handleGrupSeansiChange.bind(this));
        }

        // Tekrarlayan randevu checkbox
        const tekrarlayanCheckbox = document.querySelector('input[name="TekrarlayanMi"]');
        if (tekrarlayanCheckbox) {
            tekrarlayanCheckbox.addEventListener('change', this.handleTekrarlayanRandevuChange.bind(this));
        }

        // Randevu türü select
        const randevuTuruSelect = document.getElementById('randevu-turu-select');
        if (randevuTuruSelect) {
            randevuTuruSelect.addEventListener('change', this.handleRandevuTuruChange.bind(this));
        }

        // Tekrar periyodu select
        const tekrarPeriyoduSelect = document.getElementById('tekrar-periyodu-select');
        if (tekrarPeriyoduSelect) {
            tekrarPeriyoduSelect.addEventListener('change', this.handleTekrarPeriyoduChange.bind(this));
        }

        // Tekrar sayısı input
        const tekrarSayisiInput = document.querySelector('input[name="TekrarSayisi"]');
        if (tekrarSayisiInput) {
            tekrarSayisiInput.addEventListener('input', this.handleTekrarPeriyoduChange.bind(this));
        }

        // Değerlendirme checkbox
        const degerlendirmeCheckbox = document.getElementById('degerlendirme-checkbox');
        if (degerlendirmeCheckbox) {
            degerlendirmeCheckbox.addEventListener('change', (e) => {
                this.handleDegerlendirmeChange(e.target.checked);
            });
        }
    }

    /**
     * 📋 Handle değerlendirme checkbox change
     */
    handleDegerlendirmeChange(isChecked) {
        const degerlendirmeBilgileri = document.querySelector('.degerlendirme-ozel-bilgiler');
        
        if (degerlendirmeBilgileri) {
            degerlendirmeBilgileri.style.display = isChecked ? 'block' : 'none';
        }
    }

    /**
     * 💾 Save form
     */
    saveForm() {
        const form = document.querySelector('.appointment-edit-form');
        if (form) {
            form.submit();
        }
    }

    /**
     * ❌ Cancel form
     */
    cancelForm() {
        if (confirm('Değişiklikler kaydedilmeyecek. Devam etmek istediğinizden emin misiniz?')) {
            window.location.href = '/Randevu';
        }
    }

    /**
     * 🔄 Reset form
     */
    resetForm() {
        if (confirm('Form sıfırlanacak. Devam etmek istediğinizden emin misiniz?')) {
            const form = document.querySelector('.appointment-edit-form');
            if (form) {
                form.reset();
                this.calculateEndTime();
            }
        }
    }

    /**
     * 🎨 UI Helpers
     */
    showLoading() {
        // Create loading overlay if not exists
        if (!this.elements.loadingOverlay) {
            this.elements.loadingOverlay = document.createElement('div');
            this.elements.loadingOverlay.className = 'loading-overlay';
            this.elements.loadingOverlay.innerHTML = `
                <div class="loading">
                    <div class="spinner"></div>
                    Yükleniyor...
                </div>
            `;
            this.elements.loadingOverlay.style.cssText = `
                position: fixed;
                top: 0;
                left: 0;
                width: 100%;
                height: 100%;
                background: rgba(0, 0, 0, 0.5);
                display: flex;
                align-items: center;
                justify-content: center;
                z-index: 9999;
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
        // Create toast container if not exists
        if (!this.elements.toastContainer) {
            this.elements.toastContainer = document.createElement('div');
            this.elements.toastContainer.className = 'toast-container';
            this.elements.toastContainer.style.cssText = `
                position: fixed;
                top: 20px;
                right: 20px;
                z-index: 10000;
            `;
            document.body.appendChild(this.elements.toastContainer);
        }

        // Create toast
        const toast = document.createElement('div');
        toast.className = `toast toast-${type}`;
        toast.innerHTML = `
            <div class="toast-content">
                <i class="fas fa-${type === 'success' ? 'check-circle' : type === 'error' ? 'exclamation-circle' : 'info-circle'}"></i>
                <span>${message}</span>
            </div>
        `;
        toast.style.cssText = `
            background: ${type === 'success' ? '#10b981' : type === 'error' ? '#ef4444' : '#3b82f6'};
            color: white;
            padding: 12px 16px;
            border-radius: 8px;
            margin-bottom: 8px;
            box-shadow: 0 4px 6px rgba(0, 0, 0, 0.1);
            animation: slideIn 0.3s ease-out;
        `;

        this.elements.toastContainer.appendChild(toast);

        // Auto remove after 3 seconds
        setTimeout(() => {
            toast.style.animation = 'slideOut 0.3s ease-in';
            setTimeout(() => {
                if (toast.parentNode) {
                    toast.parentNode.removeChild(toast);
                }
            }, 300);
        }, 3000);
    }
}

// Initialize when DOM is ready
document.addEventListener('DOMContentLoaded', function() {
    new RandevuEditManager();
});
