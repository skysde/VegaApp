// 🚀 Dashboard JavaScript - Optimized
class DashboardManager {
    constructor() {
        this.currentModal = null;
        this.virtualScrollConfig = {
            itemHeight: 120, // Her randevu kartının yüksekliği
            visibleItems: 10, // Görünür randevu sayısı
            buffer: 5 // Buffer için ekstra randevu sayısı
        };
        this.selectedRandevular = new Set(); // Seçili randevular
        this.isMultiSelectMode = false; // Çoklu seçim modu

        this.autoRefreshInterval = null; // Otomatik yenileme aralığı
        this.lastRefreshTime = 0; // Rate limiting için son yenileme zamanı
        this.init();
    }

    init() {
        this.initializeFlatpickr();
        this.loadSelectBoxData();
        this.initializeDashboardCharts();
        this.loadFinansalVeriler();
        this.loadTerapistVeriler();
        this.loadUserSpecificData();
        this.bindEvents();
        this.setupAutoRefresh();
        this.registerServiceWorker();
        this.initializeColorSystem();
        this.fixDropdownZIndex(); // YENİ EKLENEN
    }

    // 🔧 Dropdown Z-Index Düzeltme
    fixDropdownZIndex() {
        console.log('🔧 Dropdown z-index düzeltiliyor...');
        
        // Dropdown menüleri için z-index düzelt
        const dropdowns = document.querySelectorAll('.dropdown-menu');
        dropdowns.forEach(dropdown => {
            dropdown.style.zIndex = 'var(--z-dropdown)';
        });
        
        // User menu container için z-index düzelt
        const userMenu = document.querySelector('.user-menu');
        if (userMenu) {
            userMenu.style.zIndex = 'var(--z-dropdown)';
            userMenu.style.position = 'relative';
        }
        
        // Header için z-index düzelt
        const header = document.querySelector('.top-header');
        if (header) {
            header.style.zIndex = 'var(--z-header)';
        }
        
        console.log('✅ Dropdown z-index düzeltildi');
    }

    // 🎨 Renk sistemi başlatma
    initializeColorSystem() {
        console.log('🎨 Renk sistemi başlatılıyor...');
        this.loadRenkAyarlari().then(() => {
            console.log('✅ Renk ayarları yüklendi');
        }).catch(error => {
            console.error('❌ Renk ayarları yüklenirken hata:', error);
        });
    }

    // 🎨 Renk ayarlarını yükle
    async loadRenkAyarlari() {
        try {
            console.log('🎨 Renk ayarları yükleniyor...');
            
            // Cache-busting için timestamp ekle
            const timestamp = new Date().getTime();
            
            // Request timeout ekle
            const controller = new AbortController();
            const timeoutId = setTimeout(() => controller.abort(), 5000);
            
            const response = await fetch(`/Ayarlar/GetRenkAyarlari?t=${timestamp}`, {
                method: 'GET',
                headers: {
                    'Content-Type': 'application/json',
                    'Accept': 'application/json',
                    'Cache-Control': 'no-cache'
                },
                signal: controller.signal
            });
            
            clearTimeout(timeoutId);
            
            if (!response.ok) {
                throw new Error(`HTTP ${response.status}: ${response.statusText}`);
            }
            
            const result = await response.json();
            console.log('📊 API Response:', result);
            
            if (result.success && result.data && Array.isArray(result.data)) {
                window.renkAyarlari = {};
                result.data.forEach(ayar => {
                    const key = `${ayar.renkTipi}_${ayar.degerId}`;
                    window.renkAyarlari[key] = ayar.renkKodu;
                    console.log(`🎨 Renk yüklendi: ${key} = ${ayar.renkKodu}`);
                });
                console.log('✅ Renk ayarları yüklendi:', Object.keys(window.renkAyarlari).length, 'adet');
            } else {
                console.warn('⚠️ Renk ayarları yüklenemedi, varsayılan renkler kullanılacak');
            }
        } catch (error) {
            console.error('❌ Renk ayarları yüklenirken hata:', error);
        }
    }

    // 🎨 Tüm randevu kartlarının renklerini güncelle
    updateAllAppointmentColors() {
        console.log('🎨 Tüm randevu kartları renkleri güncelleniyor...');
        const cards = document.querySelectorAll('.appointment-card');
        console.log('📊 Bulunan kart sayısı:', cards.length);
        
        if (cards.length === 0) {
            console.warn('⚠️ Hiç randevu kartı bulunamadı');
            return;
        }
        
        cards.forEach((card, index) => {
            try {
                this.updateAppointmentCardColor(card);
                console.log(`✅ Kart ${index} güncellendi`);
            } catch (error) {
                console.error(`❌ Kart ${index} güncellenirken hata:`, error);
            }
        });
        
        console.log('✅ Tüm randevu kartları renkleri güncellendi');
    }

    // 🎨 Randevu kartı rengini güncelle
    updateAppointmentCardColor(card) {
        const randevuDurum = card.getAttribute('data-randevu-durum');
        const danisanTip = card.getAttribute('data-danisan-tip');
        const isSpanning = card.classList.contains('spanning');
        
        console.log(`🎨 Kart güncelleniyor - Durum: ${randevuDurum}, Tip: ${danisanTip}, Spanning: ${isSpanning}`);
        
        // Önce mevcut renkleri temizle
        card.style.borderColor = '';
        card.style.borderWidth = '';
        card.style.borderStyle = '';
        card.style.backgroundColor = '';
        card.style.borderLeftColor = '';
        card.style.borderLeftWidth = '';
        
        if (randevuDurum) {
            const durumRengi = this.getRandevuDurumuRenk(parseInt(randevuDurum));
            console.log(`🎨 Durum rengi: ${durumRengi}`);
            
            // Border rengini güncelle
            card.style.borderColor = durumRengi;
            card.style.borderWidth = '2px';
            card.style.borderStyle = 'solid';
            
            // Spanning randevular da diğer randevularla aynı renk sistemi kullanır
            // Özel sol kenar rengi kaldırıldı - normal border rengi kullanılır
        }
        
        // Danışan tipi rengi kaldırıldı - sadece randevu durumuna göre renk
        // if (danisanTip) {
        //     const tipRengi = this.getDanisanTipiRenk(parseInt(danisanTip));
        //     console.log(`🎨 Tip rengi: ${tipRengi}`);
        //     
        //     // Background rengini güncelle (şeffaf)
        //     card.style.backgroundColor = tipRengi + '20';
        // }
        
        // CSS class'ları güncelle
        card.classList.add('color-applied');
    }

    // 🎨 Randevu durumu rengini al
    getRandevuDurumuRenk(durum) {
        const key = `RandevuDurumu_${durum}`;
        return window.renkAyarlari?.[key] || this.getDefaultRandevuDurumuRenk(durum);
    }
    
    // 🎨 Danışan tipi rengini al
    getDanisanTipiRenk(tip) {
        const key = `DanisanTipi_${tip}`;
        return window.renkAyarlari?.[key] || this.getDefaultDanisanTipiRenk(tip);
    }
    
    // 🎨 Varsayılan randevu durumu renkleri
    getDefaultRandevuDurumuRenk(durum) {
        const defaultColors = {
            1: '#007bff', // Planlandı - Mavi
            2: '#28a745', // Geldi - Yeşil
            3: '#dc3545', // Gelmedi - Kırmızı
            4: '#ffc107'  // İptal - Sarı
        };
        return defaultColors[durum] || '#6c757d'; // Fallback: Gri
    }
    
    // 🎨 Varsayılan danışan tipi renkleri
    getDefaultDanisanTipiRenk(tip) {
        const defaultColors = {
            0: '#FFA726', // Degerlendirme
            1: '#66BB6A'  // DevamliDanisan
        };
        return defaultColors[tip] || '#6c757d';
    }

    // 🔧 Service Worker'ı kaydet
    async registerServiceWorker() {
        if ('serviceWorker' in navigator) {
            try {
                const registration = await navigator.serviceWorker.register('/js/service-worker.js');
                console.log('🔧 Service Worker kaydedildi:', registration);
                
                // Service Worker güncellemelerini dinle
                registration.addEventListener('updatefound', () => {
                    const newWorker = registration.installing;
                    newWorker.addEventListener('statechange', () => {
                        if (newWorker.state === 'installed' && navigator.serviceWorker.controller) {
                            this.showNotification('Güncelleme mevcut', 'Sayfayı yenileyerek yeni özellikleri kullanabilirsiniz', 'info');
                        }
                    });
                });
                
            } catch (error) {
                console.error('❌ Service Worker kayıt hatası:', error);
            }
        } else {
            console.log('⚠️ Service Worker desteklenmiyor');
        }
    }

    // 📅 Flatpickr başlat
    initializeFlatpickr() {
        flatpickr("#randevuTarihGoster", {
            locale: "tr",
            dateFormat: "d.m.Y",
            allowInput: false,
            clickOpens: true,
            minDate: "today",
            defaultDate: "today",
            onChange: (selectedDates, dateStr, instance) => {
                if (selectedDates[0]) {
                    const year = selectedDates[0].getFullYear();
                    const month = String(selectedDates[0].getMonth() + 1).padStart(2, '0');
                    const day = String(selectedDates[0].getDate()).padStart(2, '0');
                    const tarihStr = `${year}-${month}-${day}`;
                    
                    $('#randevuTarih').val(tarihStr);
                    $('#randevuTarihGoster').val(this.formatTarih(tarihStr));
                }
            }
        });
        
        // Modal açıldığında bugünün tarihini göster
        $('#hizliRandevuModal').on('show.bs.modal', () => {
            const bugun = new Date();
            const year = bugun.getFullYear();
            const month = String(bugun.getMonth() + 1).padStart(2, '0');
            const day = String(bugun.getDate()).padStart(2, '0');
            const tarihStr = `${year}-${month}-${day}`;
            
            $('#randevuTarih').val(tarihStr);
            $('#randevuTarihGoster').val(this.formatTarih(tarihStr));
        });
    }

    // 📅 Tarih formatla
    formatTarih(tarihStr) {
        if (!tarihStr) return '';
        const tarih = new Date(tarihStr);
        return tarih.toLocaleDateString('tr-TR', {
            day: '2-digit',
            month: '2-digit',
            year: 'numeric'
        });
    }

    // ⚡ Yeni randevu ekleme - Pop-up Modal
    yeniRandevuEkle(tarih = null, saat = null, terapistId = null) {
        console.log('🎯 Pop-up modal açılıyor...', { tarih, saat, terapistId });
        
        // Form'u sıfırla
        if (typeof window.hizliFormuTemizle === 'function') {
            window.hizliFormuTemizle();
        }
        
        // Bireysel randevu form değerlerini ayarla
        const bireyselTarih = document.getElementById('bireyselRandevuTarih');
        const bireyselTarihGoster = document.getElementById('bireyselRandevuTarihGoster');
        const bireyselSaat = document.getElementById('bireyselRandevuSaat');
        const bireyselSaatInput = document.getElementById('bireyselRandevuSaatInput');
        const bireyselTerapistId = document.getElementById('bireyselRandevuTerapistId');
        
        if (bireyselTarih) bireyselTarih.value = tarih || '';
        if (bireyselTarihGoster) bireyselTarihGoster.value = tarih ? (window.formatTarih ? window.formatTarih(tarih) : tarih) : '';
        if (bireyselSaat) bireyselSaat.value = saat || '';
        if (bireyselSaatInput) bireyselSaatInput.value = saat || '';
        if (bireyselTerapistId) bireyselTerapistId.value = terapistId || '';
        
        // Terapist ID'yi sakla
        if (typeof window.pendingTerapistId !== 'undefined') {
            window.pendingTerapistId = terapistId;
        }
        
        // Bireysel sekmesini aktif et
        if (typeof window.switchToTab === 'function') {
            window.switchToTab('bireysel');
        }
        
        // Pop-up modal'ı aç
        const modalElement = document.getElementById('hizliRandevuModal');
        if (modalElement) {
            // Pop-up'ı göster
            modalElement.classList.add('show');
            document.body.style.overflow = 'hidden';
            
            console.log('✅ Pop-up modal başarıyla açıldı');
        } else {
            console.error('❌ Pop-up modal element bulunamadı: hizliRandevuModal');
        }
    }

    // 🎯 Pop-up Modal Kapatma
    closeRandevuModal() {
        const modalElement = document.getElementById('hizliRandevuModal');
        if (modalElement) {
            modalElement.classList.remove('show');
            document.body.style.overflow = 'auto';
            console.log('✅ Pop-up modal kapatıldı');
        }
    }

    // 🔄 Takvim tablosunu yenile
    refreshTakvimTable() {
        const currentDate = this.getCurrentSelectedDate();
        this.loadTakvimData(currentDate);
    }

    // 📅 Mevcut seçili tarihi al
    getCurrentSelectedDate() {
        // URL'den tarih parametresini al
        const urlParams = new URLSearchParams(window.location.search);
        let selectedDate = urlParams.get('tarih');
        
        if (!selectedDate) {
            // Bugünün tarihini kullan
            const today = new Date();
            const year = today.getFullYear();
            const month = String(today.getMonth() + 1).padStart(2, '0');
            const day = String(today.getDate()).padStart(2, '0');
            selectedDate = `${year}-${month}-${day}`;
        }
        
        return selectedDate;
    }

    // 📊 Takvim verilerini yükle
    loadTakvimData(tarih) {
        // Loading animasyonu göster
        this.showTakvimLoading();
        
        // Abort controller ile timeout ekle
        const controller = new AbortController();
        const timeoutId = setTimeout(() => controller.abort(), 10000); // 10 saniye timeout
        
        fetch(`/Home/GetTakvimData?tarih=${tarih}`, { signal: controller.signal })
            .then(response => {
                clearTimeout(timeoutId);
                if (!response.ok) {
                    throw new Error(`HTTP error! status: ${response.status}`);
                }
                return response.json();
            })
            .then(data => {
                if (data.success) {
                    this.updateTakvimTable(data.data);
                    this.updateTakvimHeader(data.data);
                } else {
                    console.error('Takvim verileri yüklenemedi:', data.message);
                }
            })
            .catch(error => {
                clearTimeout(timeoutId);
                if (error.name === 'AbortError') {
                    console.warn('⚠️ Takvim verisi yükleme zaman aşımı');
                } else {
                    console.error('❌ Takvim verileri yüklenirken hata:', error);
                }
            })
            .finally(() => {
                this.hideTakvimLoading();
            });
    }

    // 🎨 Takvim tablosunu güncelle (Virtual Scrolling ile)
    updateTakvimTable(data) {
        const tableBody = document.querySelector('.calendar-table tbody');
        if (!tableBody) return;

        // Mevcut randevuları temizle
        tableBody.innerHTML = '';

        // Virtual scrolling için sadece görünür saatleri render et
        const visibleSlots = this.getVisibleTimeSlots(data.saatSlotlari);
        
        visibleSlots.forEach(saat => {
            const row = document.createElement('tr');
            
            // Saat hücresi
            const timeCell = document.createElement('td');
            timeCell.className = 'time-header';
            timeCell.textContent = saat;
            row.appendChild(timeCell);

            // Her terapist için hücre oluştur
            data.terapistProgramlari.forEach(terapist => {
                const cell = document.createElement('td');
                cell.className = 'takvim-hucre position-relative p-1';
                cell.setAttribute('data-tarih', data.secilenTarih);
                cell.setAttribute('data-saat', saat);
                cell.setAttribute('data-terapist-id', terapist.terapistId);
                cell.style.height = '120px';

                // Bu saatteki randevuları bul
                const saatTimeSpan = this.parseTime(saat);
                const slottakiRandevular = terapist.randevular.filter(randevu => {
                    const baslangic = this.parseTime(randevu.baslangicSaat);
                    const bitis = this.parseTime(randevu.bitisSaat);
                    return baslangic <= saatTimeSpan && bitis > saatTimeSpan;
                });

                // Virtual scrolling için sadece görünür randevuları render et
                const visibleRandevular = this.getVisibleRandevular(slottakiRandevular);

                // Randevuları ekle
                visibleRandevular.forEach(randevu => {
                    const randevuElement = this.createRandevuElement(randevu);
                    cell.appendChild(randevuElement);
                });

                // Eğer daha fazla randevu varsa placeholder ekle
                if (slottakiRandevular.length > visibleRandevular.length) {
                    const placeholder = document.createElement('div');
                    placeholder.className = 'virtual-scroll-placeholder';
                    placeholder.textContent = `+${slottakiRandevular.length - visibleRandevular.length} daha`;
                    placeholder.onclick = () => this.showAllRandevular(slottakiRandevular, cell);
                    cell.appendChild(placeholder);
                }

                // Boş hücrelere tıklama özelliği ekle
                if (slottakiRandevular.length === 0) {
                    cell.style.cursor = 'pointer';
                    cell.onclick = () => this.yeniRandevuEkle(data.secilenTarih, saat, terapist.terapistId);
                    cell.title = 'Yeni randevu eklemek için tıklayın';
                }

                row.appendChild(cell);
            });

            tableBody.appendChild(row);
        });

        // Virtual scrolling event listener'larını ekle
        this.setupVirtualScrolling();
        
        // Randevu kartları oluşturulduktan sonra renkleri güncelle
        setTimeout(() => {
            this.updateAllAppointmentColors();
        }, 200);
    }

    // 🔍 Görünür saat slotlarını hesapla
    getVisibleTimeSlots(saatSlotlari) {
        const scrollTop = window.pageYOffset || document.documentElement.scrollTop;
        const windowHeight = window.innerHeight;
        const tableTop = document.querySelector('.calendar-table')?.offsetTop || 0;
        
        const startIndex = Math.max(0, Math.floor((scrollTop - tableTop) / this.virtualScrollConfig.itemHeight));
        const endIndex = Math.min(saatSlotlari.length, startIndex + this.virtualScrollConfig.visibleItems + this.virtualScrollConfig.buffer);
        
        return saatSlotlari.slice(startIndex, endIndex);
    }

    // 🔍 Görünür randevuları hesapla
    getVisibleRandevular(randevular) {
        if (randevular.length <= this.virtualScrollConfig.visibleItems) {
            return randevular;
        }
        return randevular.slice(0, this.virtualScrollConfig.visibleItems);
    }

    // 📋 Tüm randevuları göster modal
    showAllRandevular(randevular, cell) {
        const modal = document.createElement('div');
        modal.className = 'modal fade';
        modal.innerHTML = `
            <div class="modal-dialog modal-lg">
                <div class="modal-content">
                    <div class="modal-header">
                        <h5 class="modal-title">Tüm Randevular</h5>
                        <button type="button" class="btn-close" data-bs-dismiss="modal"></button>
                    </div>
                    <div class="modal-body">
                        <div class="list-group">
                            ${randevular.map(r => `
                                <div class="list-group-item d-flex justify-content-between align-items-center">
                                    <div>
                                        <strong>${r.danisanAdi}</strong> - ${r.uzmanlikAlani}
                                        <br><small class="text-muted">${r.saatAraligi}</small>
                                    </div>
                                    <button class="btn btn-sm btn-outline-primary" onclick="dashboardManager.randevuDetay(${r.id})">
                                        Detay
                                    </button>
                                </div>
                            `).join('')}
                        </div>
                    </div>
                </div>
            </div>
        `;
        
        document.body.appendChild(modal);
        const bsModal = new bootstrap.Modal(modal);
        bsModal.show();
        
        modal.addEventListener('hidden.bs.modal', () => {
            document.body.removeChild(modal);
        });
    }

    // 🎯 Randevu elementi oluştur (Multi-select ile)
    createRandevuElement(randevu) {
        const div = document.createElement('div');
        div.className = `appointment-card resizable ${randevu.grupSeansiMi ? 'group-session' : ''}`;
        div.style.minHeight = `${(randevu.sureDakika / 60.0 * 100)}px`;
        div.setAttribute('data-randevu-id', randevu.id);
        div.setAttribute('data-randevu-durum', randevu.randevuDurumu);
        div.setAttribute('data-danisan-tip', randevu.danisanTipi);
        div.setAttribute('data-original-duration', randevu.sureDakika);
        div.setAttribute('draggable', 'true');
        div.onclick = (e) => this.handleRandevuClick(e, randevu);
        div.title = `${randevu.danisanAdi} - ${randevu.uzmanlikAlani} (${randevu.saatAraligi})`;

        // Drag & Drop event listener'ları
        div.addEventListener('dragstart', (e) => this.handleDragStart(e, randevu));
        div.addEventListener('dragend', (e) => this.handleDragEnd(e));

        // Resize event listener'ları
        div.addEventListener('mousedown', (e) => this.handleResizeStart(e, randevu));

        // Multi-select checkbox
        const checkbox = document.createElement('input');
        checkbox.type = 'checkbox';
        checkbox.className = 'randevu-checkbox';
        checkbox.checked = this.selectedRandevular.has(randevu.id);
        checkbox.addEventListener('change', (e) => this.handleRandevuSelection(e, randevu.id));

        div.innerHTML = `
            <div class="appointment-content">
                <div class="randevu-checkbox-container">
                    ${checkbox.outerHTML}
                </div>
                <div class="appointment-patient">
                    ${randevu.grupSeansiMi ? 
                        `<i class="fas fa-users"></i> Grup (${randevu.grupKatilimciSayisi})` : 
                        randevu.danisanAdi}
                </div>
                <div class="appointment-time">
                    🕐 ${randevu.saatAraligi}
                </div>
                <div class="appointment-type">
                    🧠 ${randevu.uzmanlikAlani}
                </div>
                <div class="appointment-status">
                    <span class="status-badge status-${randevu.durum.toLowerCase()}">
                        ${randevu.durum}
                    </span>
                </div>
                <div class="drag-handle">
                    <i class="fas fa-grip-vertical"></i>
                </div>
                <div class="resize-handle">
                    <i class="fas fa-arrows-alt-v"></i>
                </div>
            </div>
        `;

        return div;
    }

    // 🎯 Drag başlangıcı
    handleDragStart(e, randevu) {
        e.dataTransfer.setData('text/plain', JSON.stringify(randevu));
        e.dataTransfer.effectAllowed = 'move';
        
        // Drag görünümü
        e.target.style.opacity = '0.5';
        e.target.style.transform = 'rotate(5deg)';
        
        // Drop zone'ları göster
        this.showDropZones();
    }

    // 🎯 Drag bitişi
    handleDragEnd(e) {
        e.target.style.opacity = '1';
        e.target.style.transform = 'rotate(0deg)';
        
        // Drop zone'ları gizle
        this.hideDropZones();
    }

    // 🎯 Drop zone'ları göster
    showDropZones() {
        const cells = document.querySelectorAll('.takvim-hucre');
        cells.forEach(cell => {
            if (!cell.querySelector('.appointment-card')) {
                cell.classList.add('drop-zone-active');
                cell.addEventListener('dragover', this.handleDragOver.bind(this));
                cell.addEventListener('drop', this.handleDrop.bind(this));
            }
        });
    }

    // 🎯 Drop zone'ları gizle
    hideDropZones() {
        const cells = document.querySelectorAll('.takvim-hucre');
        cells.forEach(cell => {
            cell.classList.remove('drop-zone-active');
            cell.removeEventListener('dragover', this.handleDragOver.bind(this));
            cell.removeEventListener('drop', this.handleDrop.bind(this));
        });
    }

    // 🎯 Drag over
    handleDragOver(e) {
        e.preventDefault();
        e.dataTransfer.dropEffect = 'move';
        e.currentTarget.classList.add('drop-zone-hover');
    }

    // 🎯 Drop - Geliştirilmiş onay sistemi
    async handleDrop(e) {
        e.preventDefault();
        e.currentTarget.classList.remove('drop-zone-hover');
        
        const randevuData = JSON.parse(e.dataTransfer.getData('text/plain'));
        const targetCell = e.currentTarget;
        
        // Yeni tarih ve saat bilgilerini al
        const newDate = targetCell.getAttribute('data-tarih');
        const newTime = targetCell.getAttribute('data-saat');
        const newTerapistId = parseInt(targetCell.getAttribute('data-terapist-id'));
        
        // Onay modalını göster
        await this.showMoveConfirmationModal(randevuData, newDate, newTime, newTerapistId);
    }

    // 🎯 Randevu taşıma onay modalı
    async showMoveConfirmationModal(randevuData, newDate, newTime, newTerapistId) {
        // Modal HTML'i oluştur
        const modalHtml = `
            <div class="modal fade" id="moveConfirmationModal" tabindex="-1" aria-labelledby="moveConfirmationModalLabel" aria-hidden="true">
                <div class="modal-dialog modal-lg">
                    <div class="modal-content">
                        <div class="modal-header bg-primary text-white">
                            <h5 class="modal-title" id="moveConfirmationModalLabel">
                                <i class="fas fa-arrows-alt me-2"></i>
                                Randevu Taşıma Onayı
                            </h5>
                            <button type="button" class="btn-close btn-close-white" data-bs-dismiss="modal" aria-label="Close"></button>
                        </div>
                        <div class="modal-body">
                            <div class="alert alert-info">
                                <i class="fas fa-info-circle me-2"></i>
                                <strong>${randevuData.danisanAdi}</strong> randevusunu yeni konuma taşımak üzeresiniz.
                            </div>
                            
                            <div class="row">
                                <div class="col-md-6">
                                    <h6 class="text-muted">Mevcut Randevu</h6>
                                    <div class="card bg-light p-3">
                                        <div class="d-flex align-items-center mb-2">
                                            <i class="fas fa-calendar-alt text-primary me-2"></i>
                                            <strong>Tarih:</strong> ${new Date(randevuData.baslangic).toLocaleDateString('tr-TR')}
                                        </div>
                                        <div class="d-flex align-items-center mb-2">
                                            <i class="fas fa-clock text-primary me-2"></i>
                                            <strong>Saat:</strong> ${new Date(randevuData.baslangic).toLocaleTimeString('tr-TR', {hour: '2-digit', minute: '2-digit'})} - ${new Date(randevuData.bitis).toLocaleTimeString('tr-TR', {hour: '2-digit', minute: '2-digit'})}
                                        </div>
                                        <div class="d-flex align-items-center">
                                            <i class="fas fa-user-md text-primary me-2"></i>
                                            <strong>Terapist:</strong> ${randevuData.terapistAdi || 'Bilinmiyor'}
                                        </div>
                                    </div>
                                </div>
                                
                                <div class="col-md-6">
                                    <h6 class="text-muted">Yeni Randevu</h6>
                                    <div class="card bg-success bg-opacity-10 border-success p-3">
                                        <div class="d-flex align-items-center mb-2">
                                            <i class="fas fa-calendar-alt text-success me-2"></i>
                                            <strong>Tarih:</strong> ${new Date(newDate).toLocaleDateString('tr-TR')}
                                        </div>
                                        <div class="d-flex align-items-center mb-2">
                                            <i class="fas fa-clock text-success me-2"></i>
                                            <strong>Saat:</strong> ${newTime} - ${this.calculateEndTime(newTime, randevuData.sureDakika)}
                                        </div>
                                        <div class="d-flex align-items-center">
                                            <i class="fas fa-user-md text-success me-2"></i>
                                            <strong>Terapist:</strong> ${randevuData.terapistAdi || 'Bilinmiyor'}
                                        </div>
                                    </div>
                                </div>
                            </div>
                            
                            <div class="mt-3">
                                <div class="form-check">
                                    <input class="form-check-input" type="checkbox" id="confirmMove" required>
                                    <label class="form-check-label" for="confirmMove">
                                        <strong>Randevu taşıma işlemini onaylıyorum</strong>
                                    </label>
                                </div>
                            </div>
                        </div>
                        <div class="modal-footer">
                            <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">
                                <i class="fas fa-times me-1"></i> İptal
                            </button>
                            <button type="button" class="btn btn-primary" id="confirmMoveBtn" disabled>
                                <i class="fas fa-check me-1"></i> Randevuyu Taşı
                            </button>
                        </div>
                    </div>
                </div>
            </div>
        `;
        
        // Modal'ı DOM'a ekle
        document.body.insertAdjacentHTML('beforeend', modalHtml);
        
        // Modal'ı göster
        const modal = new bootstrap.Modal(document.getElementById('moveConfirmationModal'));
        modal.show();
        
        // Event listener'ları ekle
        const confirmCheckbox = document.getElementById('confirmMove');
        const confirmBtn = document.getElementById('confirmMoveBtn');
        
        confirmCheckbox.addEventListener('change', function() {
            confirmBtn.disabled = !this.checked;
        });
        
        confirmBtn.addEventListener('click', async () => {
            modal.hide();
            await this.moveRandevu(randevuData.id, newDate, newTime, newTerapistId, randevuData);
            
            // Modal'ı temizle
            setTimeout(() => {
                document.getElementById('moveConfirmationModal')?.remove();
            }, 300);
        });
        
        // Modal kapatıldığında temizle
        document.getElementById('moveConfirmationModal').addEventListener('hidden.bs.modal', function() {
            this.remove();
        });
    }

    // 🕐 Bitiş saatini hesapla
    calculateEndTime(startTime, durationMinutes) {
        const [hours, minutes] = startTime.split(':').map(Number);
        const startDate = new Date();
        startDate.setHours(hours, minutes, 0, 0);
        
        const endDate = new Date(startDate.getTime() + (durationMinutes * 60000));
        return endDate.toLocaleTimeString('tr-TR', {hour: '2-digit', minute: '2-digit'});
    }

    // 🎯 Randevu taşı - Düzeltilmiş versiyon
    async moveRandevu(randevuId, newDate, newTime, newTerapistId, originalRandevu) {
        try {
            // Tarih ve saati birleştir
            const yeniBaslangic = new Date(`${newDate}T${newTime}:00`);
            
            // Orijinal randevu süresini hesapla
            const orijinalSure = originalRandevu.bitis - originalRandevu.baslangic;
            const yeniBitis = new Date(yeniBaslangic.getTime() + orijinalSure);
            
            console.log('🔄 Randevu taşınıyor:', {
                randevuId,
                yeniBaslangic: yeniBaslangic.toISOString(),
                yeniBitis: yeniBitis.toISOString(),
                orijinalSure: orijinalSure / (1000 * 60) + ' dakika'
            });

            const response = await fetch('/api/randevu/move-randevu', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                    'RequestVerificationToken': document.querySelector('input[name="__RequestVerificationToken"]').value
                },
                body: JSON.stringify({
                    RandevuId: randevuId,
                    YeniBaslangic: yeniBaslangic.toISOString(),
                    YeniBitis: yeniBitis.toISOString()
                })
            });

            const result = await response.json();
            
            if (result.success) {
                this.showNotification('✅ Randevu taşındı', 'Randevu başarıyla yeni konumuna taşındı', 'success');
                this.refreshTakvimTable();
            } else {
                this.showNotification('❌ Hata', result.message, 'error');
            }
        } catch (error) {
            console.error('❌ Randevu taşıma hatası:', error);
            this.showNotification('❌ Hata', 'Randevu taşınırken hata oluştu', 'error');
        }
    }

    // 📏 Resize başlangıcı
    handleResizeStart(e, randevu) {
        // Sadece resize handle'a tıklandığında resize başlat
        if (!e.target.closest('.resize-handle')) return;
        
        e.preventDefault();
        e.stopPropagation();
        
        const element = e.currentTarget;
        const startY = e.clientY;
        const startHeight = element.offsetHeight;
        const originalDuration = parseInt(element.getAttribute('data-original-duration'));
        
        // Resize modunu aktifleştir
        element.classList.add('resizing');
        document.body.style.cursor = 'ns-resize';
        
        const handleMouseMove = (e) => {
            const deltaY = e.clientY - startY;
            const newHeight = Math.max(60, startHeight + deltaY); // Minimum 60px
            const newDuration = Math.round((newHeight / 100) * 60); // 100px = 60 dakika
            
            element.style.minHeight = `${newHeight}px`;
            element.setAttribute('data-temp-duration', newDuration);
            
            // Süre göstergesi
            this.showDurationIndicator(element, newDuration);
        };
        
        const handleMouseUp = async (e) => {
            document.removeEventListener('mousemove', handleMouseMove);
            document.removeEventListener('mouseup', handleMouseUp);
            
            element.classList.remove('resizing');
            document.body.style.cursor = '';
            
            const newDuration = parseInt(element.getAttribute('data-temp-duration'));
            this.hideDurationIndicator();
            
            // Süre değişikliği varsa kaydet
            if (newDuration !== originalDuration) {
                await this.resizeRandevu(randevu.id, newDuration);
            }
        };
        
        document.addEventListener('mousemove', handleMouseMove);
        document.addEventListener('mouseup', handleMouseUp);
    }

    // 📏 Süre göstergesi göster
    showDurationIndicator(element, duration) {
        let indicator = document.getElementById('durationIndicator');
        if (!indicator) {
            indicator = document.createElement('div');
            indicator.id = 'durationIndicator';
            indicator.className = 'duration-indicator';
            document.body.appendChild(indicator);
        }
        
        const rect = element.getBoundingClientRect();
        indicator.style.left = `${rect.right + 10}px`;
        indicator.style.top = `${rect.top}px`;
        indicator.textContent = `${duration} dakika`;
        indicator.style.display = 'block';
    }

    // 📏 Süre göstergesi gizle
    hideDurationIndicator() {
        const indicator = document.getElementById('durationIndicator');
        if (indicator) {
            indicator.style.display = 'none';
        }
    }

    // 📏 Randevu boyutunu değiştir
    async resizeRandevu(randevuId, newDuration) {
        try {
            const response = await fetch('/Randevu/ResizeRandevu', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                    'RequestVerificationToken': document.querySelector('input[name="__RequestVerificationToken"]').value
                },
                body: JSON.stringify({
                    randevuId: randevuId,
                    newDuration: newDuration
                })
            });

            const result = await response.json();
            
            if (result.success) {
                this.showNotification('Süre güncellendi', `Randevu süresi ${newDuration} dakikaya ayarlandı`, 'success');
                this.refreshTakvimTable();
            } else {
                this.showNotification('Hata', result.message, 'error');
                // Hata durumunda orijinal boyuta geri dön
                this.refreshTakvimTable();
            }
        } catch (error) {
            console.error('❌ Randevu boyutlandırma hatası:', error);
            this.showNotification('Hata', 'Randevu süresi değiştirilirken hata oluştu', 'error');
            this.refreshTakvimTable();
        }
    }

    // ⏰ Saat string'ini TimeSpan'e çevir
    parseTime(timeString) {
        const [hours, minutes] = timeString.split(':').map(Number);
        return hours * 60 + minutes; // dakika cinsinden
    }

    // 📋 Takvim başlığını güncelle
    updateTakvimHeader(data) {
        const titleElement = document.querySelector('.calendar-title');
        if (titleElement) {
            titleElement.textContent = `📅 ${data.tarihEtiketi}`;
        }

        const subtitleElement = document.querySelector('.calendar-subtitle');
        if (subtitleElement) {
            subtitleElement.textContent = data.terapistProgramlari.length > 0 ? 
                'Günlük randevu programı ve terapist takviminiz' : 
                'Bu tarihte aktif terapist bulunmamaktadır';
        }
    }

    // 🔄 Takvim loading animasyonu göster
    showTakvimLoading() {
        const tableBody = document.querySelector('.calendar-table tbody');
        if (tableBody) {
            tableBody.innerHTML = `
                <tr>
                    <td colspan="${document.querySelectorAll('.therapist-header').length + 1}" class="text-center py-4">
                        <div class="spinner-border text-primary" role="status">
                            <span class="visually-hidden">Yükleniyor...</span>
                        </div>
                        <div class="mt-2">Takvim verileri yükleniyor...</div>
                    </td>
                </tr>
            `;
        }
    }

    // ✅ Takvim loading animasyonunu gizle
    hideTakvimLoading() {
        // Loading animasyonu zaten updateTakvimTable'da temizleniyor
    }

    // 📅 Belirli bir tarihe git
    navigateToDate(tarih) {
        // URL'yi güncelle
        const currentUrl = new URL(window.location);
        currentUrl.searchParams.set('tarih', tarih);
        window.history.pushState({}, '', currentUrl);
        
        // Takvim verilerini yükle
        this.loadTakvimData(tarih);
        
        // Başlığı güncelle
        this.updatePageTitle(tarih);
    }

    // 📋 Sayfa başlığını güncelle
    updatePageTitle(tarih) {
        const tarihObj = new Date(tarih);
        const tarihText = tarihObj.toLocaleDateString('tr-TR', {
            day: '2-digit',
            month: 'long',
            year: 'numeric'
        });
        
        // Sayfa başlığını güncelle
        document.title = `📅 ${tarihText} - Ana Sayfa - Dashboard`;
        
        // Takvim başlığını güncelle
        const titleElement = document.querySelector('.calendar-title');
        if (titleElement) {
            titleElement.textContent = `📅 ${tarihText}`;
        }
    }

    // 📋 Randevu detay
    randevuDetay(randevuId) {
        window.location.href = '/Randevu/Detay/' + randevuId;
    }

    // 💾 Hızlı randevu kaydetme
    hizliRandevuKaydet() {
        const grupSeansiMi = $('#grupSeansiMi').is(':checked');
        let danisanIdler = [];
        let danisanUcretleri = [];
        
        if (grupSeansiMi) {
            $('#danisanCheckboxes input:checked').each(function() {
                const danisanId = parseInt($(this).val());
                const ucret = parseFloat($(`#ucret_${danisanId}`).val()) || 0;
                const odemeAlindi = $(`#odeme_${danisanId}`).is(':checked');
                
                danisanIdler.push(danisanId);
                danisanUcretleri.push({
                    danisanId: danisanId,
                    ucret: ucret,
                    odemeAlindi: odemeAlindi
                });
            });
            
            if (danisanIdler.length === 0) {
                this.showAlert('Lütfen en az bir danışan seçiniz.');
                return;
            }
        } else {
            const tekDanisanId = $('#randevuDanisan').val();
            if (!tekDanisanId) {
                this.showAlert('Lütfen danışan seçiniz.');
                return;
            }
            danisanIdler = [parseInt(tekDanisanId)];
            danisanUcretleri = [{
                danisanId: parseInt(tekDanisanId),
                ucret: parseFloat($('#randevuUcret').val()) || 0,
                odemeAlindi: false
            }];
        }

        const formData = {
            tarih: $('#randevuTarih').val(),
            saat: $('#randevuSaatInput').val(),
            danisanId: grupSeansiMi ? 0 : danisanIdler[0],
            danisanIdleri: danisanIdler,
            grupSeansiMi: grupSeansiMi,
            terapistId: parseInt($('#randevuTerapist').val()),
            seansTipiId: parseInt($('#randevuSeansTipi').val()),
            sureDakika: parseInt($('#randevuSure').val()),
            ucret: parseFloat($('#randevuUcret').val()) || 0,
            odemeAlindi: false,
            not: $('#randevuNot').val(),
            iptalNedeni: null,
            danisanUcretleri: danisanUcretleri
        };
        
        if (!formData.tarih || !formData.saat || !formData.terapistId || !formData.seansTipiId) {
            this.showAlert('Lütfen tüm zorunlu alanları doldurunuz.');
            return;
        }
        
        fetch('/api/RandevuApi/CreateHizliRandevu', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
                'RequestVerificationToken': $('input[name="__RequestVerificationToken"]').val()
            },
            body: JSON.stringify(formData)
        })
        .then(response => response.json())
        .then(data => {
            if (data.success) {
                const mesaj = grupSeansiMi ? 
                    `${danisanIdler.length} danışan için grup randevusu başarıyla eklendi!` :
                    'Randevu başarıyla eklendi!';
                this.showAlert(mesaj, 'success');
                this.currentModal.hide();
                
                // Takvimi yenile (sayfa yenilemek yerine)
                setTimeout(() => {
                    this.refreshTakvimTable();
                    this.refreshCharts(); // Grafikleri de yenile
                }, 500);
            } else {
                this.showAlert(data.message || 'Randevu eklenemedi.');
            }
        })
        .catch(error => {
            console.error('Error:', error);
            this.showAlert('Bir hata oluştu.');
        });
    }

    // 👤 Danışan ücret alanını göster/gizle
    toggleDanisanUcret(danisanId) {
        const isChecked = $(`#danisan_${danisanId}`).is(':checked');
        $(`#ucret_${danisanId}`).toggle(isChecked);
        $(`#odeme_${danisanId}`).toggle(isChecked);
        $(`#odeme_${danisanId}`).next('label').toggle(isChecked);
        
        if (isChecked) {
            const varsayilanUcret = parseFloat($('#randevuUcret').val()) || 0;
            $(`#ucret_${danisanId}`).val(varsayilanUcret);
        }
        
        this.updateToplamUcret();
    }

    // 💰 Toplam ücreti güncelle
    updateToplamUcret() {
        let toplam = 0;
        $('.danisan-ucret:visible').each(function() {
            toplam += parseFloat($(this).val()) || 0;
        });
        
        $('#randevuUcret').val(toplam.toFixed(2));
    }

    // 📋 SelectBox verilerini yükleme
    loadSelectBoxData() {
        // Danışanları yükle
        fetch('/Home/GetDanisanlar')
            .then(response => response.json())
            .then(data => {
                const select = $('#randevuDanisan');
                const checkboxContainer = $('#danisanCheckboxes');
                
                select.empty().append('<option value="">Danışan seçiniz</option>');
                checkboxContainer.empty();
                
                data.forEach(item => {
                    select.append(`<option value="${item.value}">${item.text}</option>`);
                    
                    const checkboxHtml = `
                        <div class="col-md-12 mb-3">
                            <div class="card border-primary" style="border-radius: 10px;">
                                <div class="card-body p-3">
                                    <div class="row align-items-center">
                                        <div class="col-md-4">
                                            <div class="form-check">
                                                <input class="form-check-input danisan-checkbox" type="checkbox" 
                                                       value="${item.value}" id="danisan_${item.value}" onchange="toggleDanisanUcret(${item.value})">
                                                <label class="form-check-label fw-bold" for="danisan_${item.value}">
                                                    ${item.text}
                                                </label>
                                            </div>
                                        </div>
                                        <div class="col-md-4">
                                            <div class="input-group input-group-sm">
                                                <span class="input-group-text">₺</span>
                                                <input type="number" class="form-control danisan-ucret" 
                                                       id="ucret_${item.value}" placeholder="0.00" min="0" step="0.01" 
                                                       style="display: none;" onchange="updateToplamUcret()">
                                            </div>
                                        </div>
                                        <div class="col-md-4">
                                            <div class="form-check">
                                                <input class="form-check-input danisan-odeme" type="checkbox" 
                                                       id="odeme_${item.value}" style="display: none;">
                                                <label class="form-check-label text-success" for="odeme_${item.value}" style="display: none;">
                                                    ✅ Ödeme Alındı
                                                </label>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    `;
                    checkboxContainer.append(checkboxHtml);
                });
            });
        
        // Terapistleri yükle
        fetch('/Home/GetTerapistler')
            .then(response => response.json())
            .then(data => {
                const select = $('#randevuTerapist');
                select.empty().append('<option value="">Terapist seçiniz</option>');
                data.forEach(item => {
                    select.append(`<option value="${item.value}">${item.text}</option>`);
                });
            });
        
        // Seans tipleri kaldırıldı - artık terapist uzmanlık alanları kullanılıyor
    }

    // 📊 Dashboard Grafikleri
    initializeDashboardCharts() {
        this.initializeTerapistChart();
        this.initializeDurumChart();
    }

    initializeTerapistChart() {
        const terapistCtx = document.getElementById('terapistRandevuChart');
        if (terapistCtx) {
            const terapistData = window.terapistChartData || [];
            const terapistValues = window.terapistChartValues || [];
            
            new Chart(terapistCtx, {
                type: 'bar',
                data: {
                    labels: terapistData,
                    datasets: [{
                        label: 'Randevu Sayısı',
                        data: terapistValues,
                        backgroundColor: 'rgba(74, 144, 226, 0.8)',
                        borderColor: 'rgba(74, 144, 226, 1)',
                        borderWidth: 2,
                        borderRadius: 8
                    }]
                },
                options: {
                    responsive: true,
                    maintainAspectRatio: false,
                    plugins: {
                        legend: { display: false }
                    },
                    scales: {
                        y: {
                            beginAtZero: true,
                            ticks: { stepSize: 1 }
                        }
                    }
                }
            });
        }
    }

    initializeDurumChart() {
        const durumCtx = document.getElementById('randevuDurumChart');
        if (durumCtx) {
            const durumData = this.calculateDurumDagilimi();
            
            new Chart(durumCtx, {
                type: 'doughnut',
                data: {
                    labels: durumData.labels,
                    datasets: [{
                        data: durumData.values,
                        backgroundColor: [
                            'rgba(76, 175, 80, 0.8)',
                            'rgba(255, 183, 77, 0.8)',
                            'rgba(255, 193, 7, 0.8)',
                            'rgba(100, 181, 246, 0.8)'
                        ],
                        borderWidth: 3,
                        borderColor: '#fff'
                    }]
                },
                options: {
                    responsive: true,
                    maintainAspectRatio: false,
                    plugins: {
                        legend: { position: 'bottom' }
                    }
                }
            });
        }
    }

    calculateDurumDagilimi() {
        const durumlar = {};
        const terapistData = window.terapistData || [];
        
        terapistData.forEach(function(terapist) {
            if (terapist.Randevular && Array.isArray(terapist.Randevular)) {
                terapist.Randevular.forEach(function(randevu) {
                    const durum = randevu.durumAdi || 'Bilinmiyor';
                    durumlar[durum] = (durumlar[durum] || 0) + 1;
                });
            }
        });
        
        return {
            labels: Object.keys(durumlar),
            values: Object.values(durumlar)
        };
    }

    // 💰 Finansal verileri yükle
    loadFinansalVeriler() {
        // Loading animasyonu başlat
        this.addKPILoadingAnimation();
        
        fetch('/Cari/api/finansal-ozet')
            .then(response => response.json())
            .then(response => {
                if (response.success) {
                    const data = response.data;
                    $('#haftalikSeansSayisi').text(data.haftalikSeansSayisi || 0);
                    $('#toplamBorcDetay').text(data.toplamBorc.toLocaleString('tr-TR', { style: 'currency', currency: 'TRY' }));
                    $('#toplamTahsilat').text(data.toplamOdeme.toLocaleString('tr-TR', { style: 'currency', currency: 'TRY' }));
                    $('#tahsilatOrani').text('%' + data.tahsilatOrani);
                    $('#buAyBorc').text(data.buAyBorc.toLocaleString('tr-TR', { style: 'currency', currency: 'TRY' }));
                    
                    // Günlük gelir hesaplama
                    const gunlukGelir = data.gunlukGelir || 0;
                    $('#gunlukGelir').text(gunlukGelir.toLocaleString('tr-TR', { style: 'currency', currency: 'TRY' }));
                    
                    // Trend göstergelerini güncelle
                    this.updateKPITrends(data);
                }
                
                // Loading animasyonunu kaldır
                setTimeout(() => this.removeKPILoadingAnimation(), 500);
            })
            .catch(error => {
                console.log('Finansal veriler yüklenemedi:', error);
                this.removeKPILoadingAnimation();
            });
    }

    // 📈 KPI Trend göstergelerini güncelle
    updateKPITrends(data) {
        // Bugünkü seanslar trendi
        const bugunSeanslar = data.bugunSeanslar || 0;
        const dunSeanslar = data.dunSeanslar || 0;
        const seansTrend = this.calculateTrend(bugunSeanslar, dunSeanslar);
        this.updateTrendIndicator('bugunku-seans-label', seansTrend);
        
        // Günlük gelir trendi
        const bugunGelir = data.gunlukGelir || 0;
        const dunGelir = data.dunGelir || 0;
        const gelirTrend = this.calculateTrend(bugunGelir, dunGelir);
        this.updateTrendIndicator('gunlukGelir', gelirTrend);
        
        // Haftalık seans trendi
        const buHaftaSeanslar = data.haftalikSeansSayisi || 0;
        const gecenHaftaSeanslar = data.gecenHaftaSeanslar || 0;
        const haftalikTrend = this.calculateTrend(buHaftaSeanslar, gecenHaftaSeanslar);
        this.updateTrendIndicator('haftalikSeansSayisi', haftalikTrend);
    }

    // 📊 Trend hesaplama
    calculateTrend(current, previous) {
        if (previous === 0) return { type: 'neutral', value: 0, percentage: 0 };
        
        const difference = current - previous;
        const percentage = Math.round((difference / previous) * 100);
        
        if (difference > 0) {
            return { type: 'positive', value: difference, percentage: percentage };
        } else if (difference < 0) {
            return { type: 'negative', value: Math.abs(difference), percentage: Math.abs(percentage) };
        } else {
            return { type: 'neutral', value: 0, percentage: 0 };
        }
    }

    // 🎯 Trend göstergesini güncelle
    updateTrendIndicator(elementId, trend) {
        const element = document.getElementById(elementId);
        if (!element) return;
        
        const card = element.closest('.kpi-card');
        if (!card) return;
        
        const trendElement = card.querySelector('.kpi-trend');
        if (!trendElement) return;
        
        const icon = trendElement.querySelector('i');
        const value = trendElement.querySelector('.trend-value');
        
        // Trend tipine göre renk ve ikon güncelle
        trendElement.className = `kpi-trend kpi-${trend.type}`;
        
        if (trend.type === 'positive') {
            icon.className = 'fas fa-arrow-up';
            value.textContent = `+${trend.percentage}%`;
            
            // Pozitif trend için animasyon ekle
            card.classList.add('animate-glow');
            setTimeout(() => card.classList.remove('animate-glow'), 3000);
        } else if (trend.type === 'negative') {
            icon.className = 'fas fa-arrow-down';
            value.textContent = `-${trend.percentage}%`;
            
            // Negatif trend için uyarı animasyonu
            card.classList.add('animate');
            setTimeout(() => card.classList.remove('animate'), 2000);
        } else {
            icon.className = 'fas fa-minus';
            value.textContent = '0%';
        }
    }

    // 🎬 KPI kartlarına loading animasyonu ekle
    addKPILoadingAnimation() {
        const kpiCards = document.querySelectorAll('.kpi-card');
        kpiCards.forEach(card => {
            card.classList.add('loading');
        });
    }

    // 🎬 KPI kartlarından loading animasyonunu kaldır
    removeKPILoadingAnimation() {
        const kpiCards = document.querySelectorAll('.kpi-card');
        kpiCards.forEach(card => {
            card.classList.remove('loading');
        });
    }

    // 👨‍⚕️ Terapist verilerini yükle
    loadTerapistVeriler() {
        fetch('/Home/GetTerapistOzet')
            .then(response => response.json())
            .then(response => {
                if (response.success) {
                    const data = response.data;
                    $('#benimRandevularim').text(data.bugunRandevularim);
                    $('#bugunRandevularim').text(data.bugunRandevularim);
                    $('#buHaftaRandevularim').text(data.buHaftaRandevularim);
                    $('#toplamSeansNotum').text(data.toplamSeansNotum);
                    $('#seansNotlarim').text(data.toplamSeansNotum);
                    $('#bekleyenNotlarim').text(data.bekleyenNotlarim);
                }
            })
            .catch(error => {
                console.log('Terapist verileri yüklenemedi:', error);
            });
    }

    // 👤 Kullanıcı rolüne göre veri yükle
    loadUserSpecificData() {
        if (window.isAdmin || window.isYetkili) {
            this.loadFinansalVeriler();
        } else {
            this.loadTerapistVeriler();
        }
    }

    // 🎯 Event binding
    bindEvents() {
        // Grup seansı kontrolü
        $('#grupSeansiMi').on('change', function() {
            if ($(this).is(':checked')) {
                $('#danisanSecimi').hide();
                $('#grupDanisanSecimi').show();
                $('#randevuDanisan').prop('disabled', true);
                $('.danisan-checkbox').prop('disabled', false);
            } else {
                $('#danisanSecimi').show();
                $('#grupDanisanSecimi').hide();
                $('#randevuDanisan').prop('disabled', false);
                $('.danisan-checkbox').prop('disabled', true);
                $('.danisan-checkbox').prop('checked', false);
            }
        });

        // Saat seçici
        window.setTime = (saat) => {
            $('#randevuSaatInput').val(saat);
        };

        // Süre seçici
        window.setDuration = (sure) => {
            $('#randevuSure').val(sure);
        };

        // Takvim yenileme butonu
        $(document).on('click', '[data-refresh-takvim]', () => {
            this.refreshTakvimTable();
        });

        // Boş takvim hücrelerine tıklama
        $(document).on('click', '.takvim-hucre:empty, .empty-slot', function(e) {
            e.preventDefault();
            e.stopPropagation();
            
            const tarih = $(this).data('tarih');
            const saat = $(this).data('saat');
            const terapistId = $(this).data('terapist-id');
            
            console.log('🎯 Takvim slot tıklandı:', { tarih, saat, terapistId });
            
            if (dashboardManager && typeof dashboardManager.yeniRandevuEkle === 'function') {
                dashboardManager.yeniRandevuEkle(tarih, saat, terapistId);
            } else {
                console.error('❌ DashboardManager instance bulunamadı veya yeniRandevuEkle fonksiyonu yok');
            }
        });

        
    }

    // 🚨 Alert göster
    showAlert(message, type = 'error') {
        const alertClass = type === 'success' ? 'alert-success' : 'alert-danger';
        const alertHtml = `
            <div class="alert ${alertClass} alert-dismissible fade show" role="alert">
                ${message}
                <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
            </div>
        `;
        
        // Mevcut alert'leri temizle
        $('.alert').remove();
        
        // Yeni alert'i ekle
        $('body').prepend(alertHtml);
        
        // 5 saniye sonra otomatik kaldır
        setTimeout(() => {
            $('.alert').fadeOut();
        }, 5000);
    }

    // 📊 Grafikleri yenile
    refreshCharts() {
        this.initializeDashboardCharts();
        this.showAlert('Grafikler yenilendi!', 'success');
    }

    // 📊 Grafik verilerini dışa aktar
    exportChartData() {
        const durumData = this.calculateDurumDagilimi();
        const csvContent = "data:text/csv;charset=utf-8," 
            + "Durum,Sayı\n"
            + durumData.labels.map((label, index) => `${label},${durumData.values[index]}`).join("\n");
        
        const encodedUri = encodeURI(csvContent);
        const link = document.createElement("a");
        link.setAttribute("href", encodedUri);
        link.setAttribute("download", "randevu_durumlari.csv");
        document.body.appendChild(link);
        link.click();
        document.body.removeChild(link);
        
        this.showAlert('Veriler başarıyla indirildi!', 'success');
    }

    // 🎬 Virtual scrolling event listener'larını kur
    setupVirtualScrolling() {
        // Scroll event listener'ını ekle
        const handleScroll = this.debounce(() => {
            this.refreshTakvimTable();
        }, 100);

        window.addEventListener('scroll', handleScroll);
        
        // Resize event listener'ını ekle
        const handleResize = this.debounce(() => {
            this.refreshTakvimTable();
        }, 250);

        window.addEventListener('resize', handleResize);
    }



    // 🔄 Takvim verilerini yenile (Rate limiting kontrolü ile)
    async refreshTakvimData() {
        // Rate limiting kontrolü - Sadece aynı anda birden fazla çağrıyı önle
        const now = Date.now();
        if (this.lastRefreshTime && (now - this.lastRefreshTime) < 500) { // 500ms'ye düşür
            console.log('🛡️ Rate limit: Takvim yenileme çok sık, atlanıyor');
            return;
        }
        
        this.lastRefreshTime = now;
        const tarih = this.getCurrentSelectedDate();
        await this.loadTakvimData(tarih);
    }



    // 🔄 Otomatik yenileme kurulumu
    setupAutoRefresh() {
        // 10 dakikada bir otomatik yenileme (Rate limiting için artırıldı)
        this.autoRefreshInterval = setInterval(() => {
            this.refreshTakvimData();
            console.log('🔄 Otomatik takvim yenileme');
        }, 10 * 60 * 1000); // 10 dakika
    }

    // 🛑 Otomatik yenilemeyi durdur
    stopAutoRefresh() {
        if (this.autoRefreshInterval) {
            clearInterval(this.autoRefreshInterval);
            this.autoRefreshInterval = null;
        }
    }

    // 📊 Bağlantı durumunu göster (basitleştirilmiş)
    showConnectionStatus(status) {
        const statusElement = document.getElementById('connectionStatus');
        if (!statusElement) return;

        const statusConfig = {
            connected: { text: '🟢 Bağlı', class: 'text-success' },
            disconnected: { text: '🟡 Bağlantı Kesildi', class: 'text-warning' },
            error: { text: '🔴 Hata', class: 'text-danger' },
            failed: { text: '🔴 Başarısız', class: 'text-danger' }
        };

        const config = statusConfig[status];
        if (config) {
            statusElement.textContent = config.text;
            statusElement.className = `badge ${config.class}`;
        }
    }

    // 🔔 Bildirim göster
    showNotification(title, message, type = 'info') {
        // Toast notification oluştur
        const toast = document.createElement('div');
        toast.className = `toast-notification toast-${type}`;
        toast.innerHTML = `
            <div class="toast-header">
                <strong>${title}</strong>
                <button type="button" class="btn-close" onclick="this.parentElement.parentElement.remove()"></button>
            </div>
            <div class="toast-body">
                ${message}
            </div>
        `;

        // Toast container'a ekle
        let container = document.getElementById('toastContainer');
        if (!container) {
            container = document.createElement('div');
            container.id = 'toastContainer';
            container.className = 'toast-container';
            document.body.appendChild(container);
        }

        container.appendChild(toast);

        // 5 saniye sonra otomatik kaldır
        setTimeout(() => {
            if (toast.parentElement) {
                toast.remove();
            }
        }, 5000);
    }

    // 👥 Aktif kullanıcı sayısını güncelle
    updateActiveUsersCount(count) {
        const element = document.getElementById('activeUsersCount');
        if (element) {
            element.textContent = count;
        }
    }

    // ⏱️ Debounce fonksiyonu
    debounce(func, wait) {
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

    // 🎯 Randevu tıklama işlemi
    handleRandevuClick(e, randevu) {
        // Checkbox'a tıklandıysa çoklu seçim modunda kal
        if (e.target.type === 'checkbox') {
            return;
        }

        // Ctrl/Cmd tuşu basılıysa çoklu seçim
        if (e.ctrlKey || e.metaKey) {
            this.toggleRandevuSelection(randevu.id);
            return;
        }

        // Shift tuşu basılıysa aralık seçimi
        if (e.shiftKey && this.lastSelectedRandevu) {
            this.selectRandevuRange(this.lastSelectedRandevu, randevu.id);
            return;
        }

        // Normal tıklama - detay göster
        this.randevuDetay(randevu.id);
    }

    // 🎯 Randevu seçimini değiştir
    toggleRandevuSelection(randevuId) {
        if (this.selectedRandevular.has(randevuId)) {
            this.selectedRandevular.delete(randevuId);
        } else {
            this.selectedRandevular.add(randevuId);
        }
        
        this.lastSelectedRandevu = randevuId;
        this.updateMultiSelectUI();
    }

    // 🎯 Randevu aralığı seç
    selectRandevuRange(startId, endId) {
        const randevular = Array.from(document.querySelectorAll('.appointment-card'));
        const startIndex = randevular.findIndex(card => card.getAttribute('data-randevu-id') == startId);
        const endIndex = randevular.findIndex(card => card.getAttribute('data-randevu-id') == endId);
        
        const start = Math.min(startIndex, endIndex);
        const end = Math.max(startIndex, endIndex);
        
        for (let i = start; i <= end; i++) {
            const randevuId = randevular[i].getAttribute('data-randevu-id');
            this.selectedRandevular.add(parseInt(randevuId));
        }
        
        this.updateMultiSelectUI();
    }

    // 🎯 Checkbox değişikliği
    handleRandevuSelection(e, randevuId) {
        if (e.target.checked) {
            this.selectedRandevular.add(randevuId);
        } else {
            this.selectedRandevular.delete(randevuId);
        }
        
        this.updateMultiSelectUI();
    }

    // 🎯 Çoklu seçim UI'ını güncelle
    updateMultiSelectUI() {
        const selectedCount = this.selectedRandevular.size;
        
        // Seçili randevuları görsel olarak işaretle
        document.querySelectorAll('.appointment-card').forEach(card => {
            const randevuId = parseInt(card.getAttribute('data-randevu-id'));
            const checkbox = card.querySelector('.randevu-checkbox');
            
            if (this.selectedRandevular.has(randevuId)) {
                card.classList.add('selected');
                if (checkbox) checkbox.checked = true;
            } else {
                card.classList.remove('selected');
                if (checkbox) checkbox.checked = false;
            }
        });

        // Toplu işlem toolbar'ını göster/gizle
        this.updateBulkActionToolbar(selectedCount);
    }

    // 🎯 Toplu işlem toolbar'ını güncelle
    updateBulkActionToolbar(selectedCount) {
        let toolbar = document.getElementById('bulkActionToolbar');
        
        if (selectedCount > 0) {
            if (!toolbar) {
                toolbar = this.createBulkActionToolbar();
            }
            toolbar.style.display = 'flex';
            toolbar.querySelector('.selected-count').textContent = `${selectedCount} randevu seçildi`;
        } else if (toolbar) {
            toolbar.style.display = 'none';
        }
    }

    // 🎯 Toplu işlem toolbar'ını oluştur
    createBulkActionToolbar() {
        const toolbar = document.createElement('div');
        toolbar.id = 'bulkActionToolbar';
        toolbar.className = 'bulk-action-toolbar';
        
        toolbar.innerHTML = `
            <div class="toolbar-content">
                <span class="selected-count">0 randevu seçildi</span>
                <div class="toolbar-actions">
                    <button class="btn btn-sm btn-outline-primary" onclick="dashboardManager.bulkMove()">
                        <i class="fas fa-arrows-alt"></i> Taşı
                    </button>
                    <button class="btn btn-sm btn-outline-warning" onclick="dashboardManager.bulkResize()">
                        <i class="fas fa-expand-arrows-alt"></i> Boyutlandır
                    </button>
                    <button class="btn btn-sm btn-outline-danger" onclick="dashboardManager.bulkDelete()">
                        <i class="fas fa-trash"></i> Sil
                    </button>
                    <button class="btn btn-sm btn-outline-secondary" onclick="dashboardManager.clearSelection()">
                        <i class="fas fa-times"></i> Temizle
                    </button>
                </div>
            </div>
        `;
        
        document.body.appendChild(toolbar);
        return toolbar;
    }

    // 🎯 Seçimi temizle
    clearSelection() {
        this.selectedRandevular.clear();
        this.updateMultiSelectUI();
    }

    // 🎯 Toplu taşıma
    async bulkMove() {
        if (this.selectedRandevular.size === 0) return;
        
        // Taşıma modal'ını göster
        this.showBulkMoveModal();
    }

    // 🎯 Toplu boyutlandırma
    async bulkResize() {
        if (this.selectedRandevular.size === 0) return;
        
        const newDuration = prompt('Yeni süre (dakika):', '60');
        if (newDuration && !isNaN(newDuration)) {
            await this.bulkResizeRandevular(parseInt(newDuration));
        }
    }

    // 🎯 Toplu silme
    async bulkDelete() {
        if (this.selectedRandevular.size === 0) return;
        
        if (confirm(`${this.selectedRandevular.size} randevuyu silmek istediğinizden emin misiniz?`)) {
            await this.bulkDeleteRandevular();
        }
    }

    // 🎯 Toplu boyutlandırma işlemi
    async bulkResizeRandevular(newDuration) {
        try {
            const response = await fetch('/Randevu/BulkResizeRandevular', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                    'RequestVerificationToken': document.querySelector('input[name="__RequestVerificationToken"]').value
                },
                body: JSON.stringify({
                    randevuIds: Array.from(this.selectedRandevular),
                    newDuration: newDuration
                })
            });

            const result = await response.json();
            
            if (result.success) {
                this.showNotification('Toplu güncelleme', `${result.count} randevu güncellendi`, 'success');
                this.clearSelection();
                this.refreshTakvimTable();
            } else {
                this.showNotification('Hata', result.message, 'error');
            }
        } catch (error) {
            console.error('❌ Toplu boyutlandırma hatası:', error);
            this.showNotification('Hata', 'Toplu işlem sırasında hata oluştu', 'error');
        }
    }

    // 🎯 Toplu silme işlemi
    async bulkDeleteRandevular() {
        try {
            const response = await fetch('/Randevu/BulkDeleteRandevular', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                    'RequestVerificationToken': document.querySelector('input[name="__RequestVerificationToken"]').value
                },
                body: JSON.stringify({
                    randevuIds: Array.from(this.selectedRandevular)
                })
            });

            const result = await response.json();
            
            if (result.success) {
                this.showNotification('Toplu silme', `${result.count} randevu silindi`, 'success');
                this.clearSelection();
                this.refreshTakvimTable();
            } else {
                this.showNotification('Hata', result.message, 'error');
            }
        } catch (error) {
            console.error('❌ Toplu silme hatası:', error);
            this.showNotification('Hata', 'Toplu silme sırasında hata oluştu', 'error');
        }
    }
}

// 🌐 Global değişkenler ve fonksiyonlar
let dashboardManager;

// 🛡️ Global debounce fonksiyonu
let globalRefreshTimeout = null;

function debouncedRefreshTakvim() {
    if (globalRefreshTimeout) {
        clearTimeout(globalRefreshTimeout);
    }
    globalRefreshTimeout = setTimeout(() => {
        if (typeof window.refreshTakvim === 'function') {
            window.refreshTakvim();
        }
    }, 500);
}

// 📅 Sayfa yüklendiğinde
$(document).ready(function() {
    dashboardManager = new DashboardManager();
    
    // Global fonksiyonları tanımla
    // ⚠️ yeniRandevuEkle ve randevuDetay dashboard'dan kullanılıyor
    window.yeniRandevuEkle = (tarih, saat, terapistId) => {
        console.log('🎯 Global yeniRandevuEkle çağrıldı:', { tarih, saat, terapistId });
        if (dashboardManager && typeof dashboardManager.yeniRandevuEkle === 'function') {
            try {
                dashboardManager.yeniRandevuEkle(tarih, saat, terapistId);
            } catch (error) {
                console.error('❌ yeniRandevuEkle çalıştırılırken hata:', error);
            }
        } else {
            console.error('❌ DashboardManager instance bulunamadı');
        }
    };
    window.randevuDetay = (randevuId) => {
        if (dashboardManager && typeof dashboardManager.randevuDetay === 'function') {
            dashboardManager.randevuDetay(randevuId);
        } else {
            console.error('❌ DashboardManager instance bulunamadı');
        }
    };
    
    // 🚫 hizliRandevuKaydet Index.cshtml'de tanımlı - OVERRIDE YAPMA!
    // window.hizliRandevuKaydet artık Index.cshtml'deki modern implementasyonu kullanıyor
    
    window.toggleDanisanUcret = (danisanId) => dashboardManager.toggleDanisanUcret(danisanId);
    window.updateToplamUcret = () => dashboardManager.updateToplamUcret();
    window.refreshCharts = () => dashboardManager.refreshCharts();
    window.exportChartData = () => dashboardManager.exportChartData();
    window.refreshTakvimTable = () => dashboardManager.refreshTakvimTable();
    window.refreshTakvim = () => dashboardManager.refreshTakvimTable(); // SignalR uyumluluğu için
    window.debouncedRefreshTakvim = debouncedRefreshTakvim; // Global debounce fonksiyonu
    window.navigateToDate = (tarih) => dashboardManager.navigateToDate(tarih);
    
    // 🎯 Pop-up Modal Global Fonksiyonları
    window.closeRandevuModal = () => dashboardManager.closeRandevuModal();
    window.openRandevuModal = (tarih, saat, terapistId) => dashboardManager.yeniRandevuEkle(tarih, saat, terapistId);
    
    // 🎯 Pop-up Modal Event Listeners
    document.addEventListener('click', function(e) {
        // Overlay'e tıklama ile kapatma
        if (e.target.classList.contains('modal-popup-overlay')) {
            dashboardManager.closeRandevuModal();
        }
    });
    
    // ESC tuşu ile kapatma
    document.addEventListener('keydown', function(e) {
        if (e.key === 'Escape') {
            const modalElement = document.getElementById('hizliRandevuModal');
            if (modalElement && modalElement.classList.contains('show')) {
                dashboardManager.closeRandevuModal();
            }
        }
    });
});

// 📊 Chart verilerini global olarak tanımla (Razor'dan gelecek)
window.terapistChartData = [];
window.terapistChartValues = [];
window.terapistData = [];
window.isAdmin = false;
window.isYetkili = false;

// 🔧 Dropdown açıldığında z-index'i tekrar düzelt
document.addEventListener('shown.bs.dropdown', function() {
    const dropdowns = document.querySelectorAll('.dropdown-menu.show');
    dropdowns.forEach(dropdown => {
        dropdown.style.zIndex = 'var(--z-dropdown)';
    });
}); 