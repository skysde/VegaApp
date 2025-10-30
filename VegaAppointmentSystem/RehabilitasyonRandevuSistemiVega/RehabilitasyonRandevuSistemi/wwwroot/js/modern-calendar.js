/**
 * 🎨 Modern Takvim Yönetim Sistemi
 * FullCalendar Scheduler ile Gelişmiş Randevu Takvimi
 *
 * Özellikler:
 * - Drag & Drop ile randevu taşıma
 * - Resource Timeline (Terapist bazlı görünüm)
 * - Right-click context menu
 * - Randevu kartlarında notlar
 * - İptal edilmiş seanslar passive görünüm
 * - Responsive ve modern tasarım
 */

class ModernCalendar {
    constructor(containerSelector, options = {}) {
        this.container = document.querySelector(containerSelector);
        this.calendar = null;
        this.options = {
            initialView: options.initialView || 'resourceTimelineDay',
            initialDate: options.initialDate || new Date(),
            locale: 'tr',
            timezone: 'Europe/Istanbul',
            ...options
        };

        this.init();
    }

    /**
     * 🎯 Takvimi başlat
     */
    async init() {
        try {
            console.log('🚀 Modern Calendar başlatılıyor...');

            // Resources (Terapistler) yükle
            const resources = await this.fetchResources();

            // FullCalendar instance oluştur
            this.calendar = new FullCalendar.Calendar(this.container, {
                // Temel ayarlar
                locale: this.options.locale,
                timeZone: this.options.timezone,
                initialView: this.options.initialView,
                initialDate: this.options.initialDate,

                // Scheduler özellikleri
                schedulerLicenseKey: 'CC-Attribution-NonCommercial-NoDerivatives',
                resources: resources,
                resourceAreaWidth: '200px',
                resourceAreaHeaderContent: '👨‍⚕️ Terapistler',

                // Görünüm ayarları
                headerToolbar: {
                    left: 'prev,next today',
                    center: 'title',
                    right: 'resourceTimelineDay,resourceTimelineWeek'
                },

                buttonText: {
                    today: 'Bugün',
                    day: 'Günlük',
                    week: 'Haftalık'
                },

                // Zaman ayarları
                slotMinTime: '08:00:00',
                slotMaxTime: '20:00:00',
                slotDuration: '00:30:00',
                slotLabelInterval: '01:00',
                slotLabelFormat: {
                    hour: '2-digit',
                    minute: '2-digit',
                    hour12: false
                },

                // İçerik yüksekliği
                contentHeight: 'auto',
                aspectRatio: 2,

                // Etkinlikler
                events: this.fetchEvents.bind(this),

                // Drag & Drop
                editable: true,
                droppable: true,
                eventDurationEditable: true,
                eventStartEditable: true,

                // Event rendering - NOTLAR BURDA GÖSTERİLİYOR
                eventContent: this.renderEventContent.bind(this),

                // Event handlers
                eventClick: this.handleEventClick.bind(this),
                eventDrop: this.handleEventDrop.bind(this),
                eventResize: this.handleEventResize.bind(this),

                // Resource rendering
                resourceLabelContent: this.renderResourceLabel.bind(this),

                // Özel stil
                eventClassNames: this.getEventClassNames.bind(this),

                // Hafta sonu göster
                weekends: true,

                // Scroll
                nowIndicator: true,
                scrollTime: '08:00:00',

                // Loading
                loading: this.handleLoading.bind(this)
            });

            // Takvimi render et
            this.calendar.render();

            // Context menu ekle
            this.attachContextMenu();

            console.log('✅ Modern Calendar başarıyla başlatıldı');

        } catch (error) {
            console.error('❌ Modern Calendar başlatma hatası:', error);
            this.showError('Takvim yüklenirken hata oluştu: ' + error.message);
        }
    }

    /**
     * 📥 Resources (Terapistler) yükle
     */
    async fetchResources() {
        try {
            console.log('📥 Terapistler yükleniyor...');

            const response = await fetch('/api/util/GetAllTerapistler', {
                method: 'GET',
                headers: {
                    'Content-Type': 'application/json'
                }
            });

            if (!response.ok) {
                throw new Error(`HTTP ${response.status}: ${response.statusText}`);
            }

            const result = await response.json();

            if (result.success && result.data) {
                const resources = result.data.map(terapist => ({
                    id: terapist.id.toString(),
                    title: terapist.adSoyad,
                    extendedProps: {
                        uzmanlikAlani: terapist.uzmanlikAlani || '',
                        email: terapist.email || '',
                        telefon: terapist.telefon || ''
                    }
                }));

                console.log(`✅ ${resources.length} terapist yüklendi`);
                return resources;
            } else {
                throw new Error('Terapist verisi alınamadı');
            }

        } catch (error) {
            console.error('❌ Terapist yükleme hatası:', error);
            return [];
        }
    }

    /**
     * 📅 Events (Randevular) yükle
     */
    async fetchEvents(fetchInfo, successCallback, failureCallback) {
        try {
            console.log('📅 Randevular yükleniyor...', fetchInfo);

            // Tarih aralığını hazırla
            const startDate = new Date(fetchInfo.start);
            const endDate = new Date(fetchInfo.end);

            // API'ye istek gönder
            const response = await fetch(`/Home/GetTakvimData?tarih=${startDate.toISOString().split('T')[0]}`, {
                method: 'GET',
                headers: {
                    'Content-Type': 'application/json'
                }
            });

            if (!response.ok) {
                throw new Error(`HTTP ${response.status}: ${response.statusText}`);
            }

            const data = await response.json();
            console.log('📊 API Response:', data);

            // Randevuları FullCalendar format'ına çevir
            const events = this.transformToFullCalendarEvents(data);

            console.log(`✅ ${events.length} randevu yüklendi`);
            successCallback(events);

        } catch (error) {
            console.error('❌ Randevu yükleme hatası:', error);
            failureCallback(error);
        }
    }

    /**
     * 🔄 Backend verisini FullCalendar event formatına çevir
     */
    transformToFullCalendarEvents(data) {
        const events = [];

        if (!data || !data.terapistProgramlari) {
            return events;
        }

        // Her terapistin randevularını işle
        data.terapistProgramlari.forEach(terapist => {
            if (!terapist.randevular) return;

            terapist.randevular.forEach(randevu => {
                events.push({
                    id: randevu.id.toString(),
                    resourceId: randevu.terapistId.toString(),
                    title: randevu.danisanAdi,
                    start: randevu.baslangic,
                    end: randevu.bitis,
                    backgroundColor: this.getEventColor(randevu),
                    borderColor: this.getEventBorderColor(randevu),
                    textColor: this.getEventTextColor(randevu),
                    extendedProps: {
                        danisanId: randevu.danisanId,
                        uzmanlikAlani: randevu.uzmanlikAlani,
                        ucret: randevu.ucret,
                        ucretText: randevu.ucretText,
                        odemeAlindi: randevu.odemeAlindi,
                        randevuDurumu: randevu.randevuDurumu,
                        randevuTuru: randevu.randevuTuru,
                        sureDakika: randevu.sureDakika,
                        saatAraligi: randevu.saatAraligi,
                        not: randevu.not || '', // 📝 NOT BURDA
                        grupSeansiMi: randevu.grupSeansiMi,
                        grupKatilimciSayisi: randevu.grupKatilimciSayisi,
                        grupKatilimciIsimleri: randevu.grupKatilimciIsimleri || [],
                        iptal: randevu.randevuDurumu === 4 // 4 = İptal durumu
                    }
                });
            });
        });

        return events;
    }

    /**
     * 🎨 Event içeriğini render et (NOTLAR BURDA GÖSTERİLİYOR)
     */
    renderEventContent(arg) {
        const event = arg.event;
        const props = event.extendedProps;

        // İptal edilmiş mi?
        const isIptal = props.iptal || props.randevuDurumu === 4;

        // Container
        const container = document.createElement('div');
        container.className = `fc-event-main-frame ${isIptal ? 'fc-event-cancelled' : ''}`;
        container.style.padding = '4px 6px';
        container.style.fontSize = '12px';
        container.style.lineHeight = '1.4';

        // Title (Danışan adı)
        const title = document.createElement('div');
        title.className = 'fc-event-title';
        title.style.fontWeight = '600';
        title.style.marginBottom = '2px';

        if (props.grupSeansiMi) {
            title.innerHTML = `<i class="fas fa-users" style="margin-right: 4px;"></i>${event.title}`;
            if (props.grupKatilimciSayisi > 1) {
                title.innerHTML += ` <small style="opacity: 0.8;">(+${props.grupKatilimciSayisi - 1})</small>`;
            }
        } else {
            title.innerHTML = `<i class="fas fa-user" style="margin-right: 4px;"></i>${event.title}`;
        }

        container.appendChild(title);

        // Saat aralığı
        const time = document.createElement('div');
        time.className = 'fc-event-time';
        time.style.fontSize = '11px';
        time.style.opacity = '0.9';
        time.innerHTML = `<i class="fas fa-clock" style="margin-right: 3px;"></i>${props.saatAraligi || arg.timeText}`;
        container.appendChild(time);

        // Uzmanlık alanı
        if (props.uzmanlikAlani) {
            const uzmanlik = document.createElement('div');
            uzmanlik.className = 'fc-event-uzmanlik';
            uzmanlik.style.fontSize = '10px';
            uzmanlik.style.opacity = '0.85';
            uzmanlik.innerHTML = `<i class="fas fa-brain" style="margin-right: 3px;"></i>${props.uzmanlikAlani}`;
            container.appendChild(uzmanlik);
        }

        // Ücret ve ödeme durumu
        if (props.ucret > 0) {
            const ucret = document.createElement('div');
            ucret.className = 'fc-event-ucret';
            ucret.style.fontSize = '11px';
            ucret.style.marginTop = '3px';
            ucret.style.display = 'flex';
            ucret.style.alignItems = 'center';
            ucret.style.gap = '4px';

            const ucretIcon = props.odemeAlindi ?
                '<i class="fas fa-check-circle" style="color: #28a745;"></i>' :
                '<i class="fas fa-clock" style="color: #ffc107;"></i>';

            ucret.innerHTML = `<i class="fas fa-money-bill-wave" style="margin-right: 3px;"></i>${props.ucretText} ${ucretIcon}`;
            container.appendChild(ucret);
        }

        // 📝 NOT GÖSTER (ÖNEMLİ!)
        if (props.not && props.not.trim() !== '') {
            const notDiv = document.createElement('div');
            notDiv.className = 'fc-event-note';
            notDiv.style.fontSize = '10px';
            notDiv.style.marginTop = '4px';
            notDiv.style.padding = '3px 5px';
            notDiv.style.backgroundColor = 'rgba(255, 255, 255, 0.2)';
            notDiv.style.borderRadius = '3px';
            notDiv.style.fontStyle = 'italic';
            notDiv.style.borderLeft = '2px solid rgba(255, 255, 255, 0.5)';

            // Not uzunsa kısalt
            const notText = props.not.length > 50 ? props.not.substring(0, 50) + '...' : props.not;
            notDiv.innerHTML = `<i class="fas fa-sticky-note" style="margin-right: 3px;"></i>${notText}`;
            notDiv.title = props.not; // Tam not tooltip'te görünsün

            container.appendChild(notDiv);
        }

        // İptal edilmiş işareti
        if (isIptal) {
            const iptalBadge = document.createElement('div');
            iptalBadge.className = 'fc-event-iptal-badge';
            iptalBadge.style.fontSize = '10px';
            iptalBadge.style.marginTop = '3px';
            iptalBadge.style.padding = '2px 6px';
            iptalBadge.style.backgroundColor = 'rgba(220, 53, 69, 0.2)';
            iptalBadge.style.borderRadius = '3px';
            iptalBadge.style.fontWeight = '600';
            iptalBadge.style.textDecoration = 'line-through';
            iptalBadge.innerHTML = '<i class="fas fa-ban" style="margin-right: 3px;"></i>İPTAL EDİLDİ';
            container.appendChild(iptalBadge);
        }

        return { domNodes: [container] };
    }

    /**
     * 🎨 Resource label render et
     */
    renderResourceLabel(arg) {
        const resource = arg.resource;
        const props = resource.extendedProps;

        const container = document.createElement('div');
        container.style.padding = '8px';

        // Terapist adı
        const name = document.createElement('div');
        name.style.fontWeight = '600';
        name.style.marginBottom = '4px';
        name.textContent = resource.title;
        container.appendChild(name);

        // Uzmanlık alanı
        if (props.uzmanlikAlani) {
            const uzmanlik = document.createElement('div');
            uzmanlik.style.fontSize = '11px';
            uzmanlik.style.opacity = '0.7';
            uzmanlik.innerHTML = `<i class="fas fa-graduation-cap" style="margin-right: 3px;"></i>${props.uzmanlikAlani}`;
            container.appendChild(uzmanlik);
        }

        return { domNodes: [container] };
    }

    /**
     * 🎨 Event rengi
     */
    getEventColor(randevu) {
        // İptal edilmişse
        if (randevu.randevuDurumu === 4) {
            return '#dc3545'; // Kırmızı
        }

        // Grup seansı
        if (randevu.grupSeansiMi) {
            return '#6f42c1'; // Mor
        }

        // Ödeme alındıysa
        if (randevu.odemeAlindi) {
            return '#28a745'; // Yeşil
        }

        // Değerlendirme randevusu
        if (randevu.randevuTuru === 1) {
            return '#17a2b8'; // Cyan
        }

        // Normal randevu
        return '#667eea'; // Mavi-mor gradient
    }

    /**
     * 🎨 Event border rengi
     */
    getEventBorderColor(randevu) {
        return this.getEventColor(randevu);
    }

    /**
     * 🎨 Event text rengi
     */
    getEventTextColor(randevu) {
        return '#ffffff'; // Her zaman beyaz
    }

    /**
     * 🎨 Event CSS class'ları
     */
    getEventClassNames(arg) {
        const classes = [];
        const props = arg.event.extendedProps;

        if (props.iptal || props.randevuDurumu === 4) {
            classes.push('fc-event-cancelled');
        }

        if (props.grupSeansiMi) {
            classes.push('fc-event-group');
        }

        if (props.odemeAlindi) {
            classes.push('fc-event-paid');
        }

        return classes;
    }

    /**
     * 🖱️ Event click handler
     */
    handleEventClick(info) {
        info.jsEvent.preventDefault();

        // Sol tık - Detay sayfasına git
        if (info.jsEvent.button === 0) {
            window.open(`/Randevu/Detay/${info.event.id}`, '_blank');
        }
    }

    /**
     * 🔄 Event drop (drag-and-drop) handler
     */
    async handleEventDrop(info) {
        try {
            console.log('🔄 Randevu taşınıyor...', info);

            const eventId = info.event.id;
            const newStart = info.event.start;
            const newEnd = info.event.end;
            const newResourceId = info.event.getResources()[0]?.id;

            // API'ye güncelleme isteği gönder
            const response = await fetch('/api/randevu/UpdateRandevuZaman', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                    'RequestVerificationToken': document.querySelector('input[name="__RequestVerificationToken"]')?.value || ''
                },
                body: JSON.stringify({
                    randevuId: parseInt(eventId),
                    yeniBaslangic: newStart.toISOString(),
                    yeniBitis: newEnd.toISOString(),
                    yeniTerapistId: parseInt(newResourceId)
                })
            });

            const result = await response.json();

            if (result.success) {
                this.showSuccess('Randevu başarıyla taşındı');
                console.log('✅ Randevu başarıyla taşındı');
            } else {
                // Hata varsa geri al
                info.revert();
                this.showError('Randevu taşınırken hata oluştu: ' + result.message);
                console.error('❌ Randevu taşıma hatası:', result.message);
            }

        } catch (error) {
            // Hata varsa geri al
            info.revert();
            this.showError('Randevu taşınırken hata oluştu: ' + error.message);
            console.error('❌ Randevu taşıma hatası:', error);
        }
    }

    /**
     * ↔️ Event resize handler
     */
    async handleEventResize(info) {
        try {
            console.log('↔️ Randevu süresi değiştiriliyor...', info);

            const eventId = info.event.id;
            const newStart = info.event.start;
            const newEnd = info.event.end;

            // API'ye güncelleme isteği gönder
            const response = await fetch('/api/randevu/UpdateRandevuZaman', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                    'RequestVerificationToken': document.querySelector('input[name="__RequestVerificationToken"]')?.value || ''
                },
                body: JSON.stringify({
                    randevuId: parseInt(eventId),
                    yeniBaslangic: newStart.toISOString(),
                    yeniBitis: newEnd.toISOString()
                })
            });

            const result = await response.json();

            if (result.success) {
                this.showSuccess('Randevu süresi başarıyla güncellendi');
                console.log('✅ Randevu süresi başarıyla güncellendi');
            } else {
                // Hata varsa geri al
                info.revert();
                this.showError('Randevu süresi güncellenirken hata oluştu: ' + result.message);
                console.error('❌ Randevu süre güncelleme hatası:', result.message);
            }

        } catch (error) {
            // Hata varsa geri al
            info.revert();
            this.showError('Randevu süresi güncellenirken hata oluştu: ' + error.message);
            console.error('❌ Randevu süre güncelleme hatası:', error);
        }
    }

    /**
     * 🖱️ Context menu ekle (sağ tık)
     */
    attachContextMenu() {
        // FullCalendar eventlerine right-click listener ekle
        this.container.addEventListener('contextmenu', (e) => {
            // Event element mi?
            const eventEl = e.target.closest('.fc-event');
            if (!eventEl) return;

            e.preventDefault();

            // Event ID'yi al
            const eventId = eventEl.getAttribute('data-event-id') ||
                           eventEl.fcSeg?.eventRange?.def?.publicId;

            if (!eventId) {
                console.warn('Event ID bulunamadı');
                return;
            }

            // Mevcut context menu sistemini kullan
            if (typeof showAppointmentContextMenu === 'function') {
                showAppointmentContextMenu(e, eventId);
            } else {
                console.warn('showAppointmentContextMenu fonksiyonu bulunamadı');
            }
        });
    }

    /**
     * ⏳ Loading handler
     */
    handleLoading(isLoading) {
        if (isLoading) {
            console.log('⏳ Takvim yükleniyor...');
            // Loading spinner gösterilebilir
        } else {
            console.log('✅ Takvim yüklendi');
        }
    }

    /**
     * 🔄 Takvimi yenile
     */
    refresh() {
        if (this.calendar) {
            this.calendar.refetchEvents();
            console.log('🔄 Takvim yenilendi');
        }
    }

    /**
     * 📅 Tarihe git
     */
    goToDate(date) {
        if (this.calendar) {
            this.calendar.gotoDate(date);
            console.log('📅 Tarihe gidildi:', date);
        }
    }

    /**
     * 👁️ Görünümü değiştir
     */
    changeView(viewName) {
        if (this.calendar) {
            this.calendar.changeView(viewName);
            console.log('👁️ Görünüm değiştirildi:', viewName);
        }
    }

    /**
     * ✅ Başarı mesajı göster
     */
    showSuccess(message) {
        // Toast notification veya alert
        console.log('✅', message);
        // Mevcut notification sistemini kullanabilirsiniz
        if (typeof showNotification === 'function') {
            showNotification(message, 'success');
        }
    }

    /**
     * ❌ Hata mesajı göster
     */
    showError(message) {
        // Toast notification veya alert
        console.error('❌', message);
        // Mevcut notification sistemini kullanabilirsiniz
        if (typeof showNotification === 'function') {
            showNotification(message, 'error');
        } else {
            alert(message);
        }
    }

    /**
     * 🗑️ Destroy
     */
    destroy() {
        if (this.calendar) {
            this.calendar.destroy();
            console.log('🗑️ Takvim kaldırıldı');
        }
    }
}

// Global instance
window.ModernCalendar = ModernCalendar;
