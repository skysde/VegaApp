/**
 * Modern Time Picker Component
 * A beautiful, customizable time picker with modern UI
 */
class ModernTimePicker {
    constructor(inputElement, options = {}) {
        this.input = inputElement;
        this.options = {
            format: '24h',
            step: 1, // 1 dakika adımı
            presets: [], // Önceden tanımlı saatleri kaldır
            placeholder: 'Saat seçiniz',
            ...options
        };
        
        this.isOpen = false;
        this.currentTime = this.parseTime(this.input.value || '09:00');
        this.dropdown = null;
        
        this.init();
    }
    
    init() {
        // Create wrapper
        this.wrapper = document.createElement('div');
        this.wrapper.className = 'modern-timepicker';
        
        // Style the input
        this.input.style.display = 'none';
        this.input.parentNode.insertBefore(this.wrapper, this.input);
        
        // Create visible input
        this.visibleInput = document.createElement('input');
        this.visibleInput.className = 'modern-timepicker-input';
        this.visibleInput.placeholder = this.options.placeholder;
        this.visibleInput.readOnly = true;
        this.visibleInput.value = this.formatTime(this.currentTime);
        
        this.wrapper.appendChild(this.visibleInput);
        
        // Add click event
        this.visibleInput.addEventListener('click', () => this.toggle());
        
        // Add keyboard support
        this.visibleInput.addEventListener('keydown', (e) => {
            if (e.key === 'Enter' || e.key === ' ') {
                e.preventDefault();
                this.toggle();
            }
        });
        
        // Close on outside click
        document.addEventListener('click', (e) => {
            if (!this.wrapper.contains(e.target)) {
                this.close();
            }
        });
        
        // Sync with hidden input
        this.input.addEventListener('change', () => {
            this.currentTime = this.parseTime(this.input.value);
            this.visibleInput.value = this.formatTime(this.currentTime);
        });
    }
    
    toggle() {
        if (this.isOpen) {
            this.close();
        } else {
            this.open();
        }
    }
    
    open() {
        if (this.isOpen) return;
        
        this.createDropdown();
        this.wrapper.appendChild(this.dropdown);
        
        // Trigger animation
        requestAnimationFrame(() => {
            this.dropdown.classList.add('show');
        });
        
        this.isOpen = true;
    }
    
    close() {
        if (!this.isOpen) return;
        
        if (this.dropdown) {
            this.dropdown.classList.remove('show');
            setTimeout(() => {
                if (this.dropdown && this.dropdown.parentNode) {
                    this.dropdown.parentNode.removeChild(this.dropdown);
                }
            }, 300);
        }
        
        this.isOpen = false;
    }
    
    createDropdown() {
        this.dropdown = document.createElement('div');
        this.dropdown.className = 'modern-timepicker-dropdown';
        
        // Header kaldırıldı - gereksiz
        
        // Body
        const body = document.createElement('div');
        body.className = 'modern-timepicker-body';
        
        // Time display kaldırıldı - gereksiz tekrar
        
        // Controls
        const controls = document.createElement('div');
        controls.className = 'modern-timepicker-controls';
        
        // Hour control
        const hourControl = document.createElement('div');
        hourControl.className = 'modern-timepicker-control';
        hourControl.innerHTML = `
            <div class="modern-timepicker-control-label">Saat</div>
            <div class="modern-timepicker-buttons">
                <button type="button" class="modern-timepicker-btn" data-action="hour-up">
                    <i class="fas fa-chevron-up"></i>
                </button>
                <input type="number" class="modern-timepicker-input-number" id="hourInput" 
                       min="0" max="23" value="${this.currentTime.hours.toString().padStart(2, '0')}"
                       style="background: #4f46e5; color: white; font-size: 16px; font-weight: 700; text-align: center; border: none; width: 60px; height: 40px; border-radius: 50%;">
                <button type="button" class="modern-timepicker-btn" data-action="hour-down">
                    <i class="fas fa-chevron-down"></i>
                </button>
            </div>
        `;
        
        // Minute control
        const minuteControl = document.createElement('div');
        minuteControl.className = 'modern-timepicker-control';
        minuteControl.innerHTML = `
            <div class="modern-timepicker-control-label">Dakika</div>
            <div class="modern-timepicker-buttons">
                <button type="button" class="modern-timepicker-btn" data-action="minute-up">
                    <i class="fas fa-chevron-up"></i>
                </button>
                <input type="number" class="modern-timepicker-input-number" id="minuteInput" 
                       min="0" max="59" value="${this.currentTime.minutes.toString().padStart(2, '0')}"
                       style="background: #4f46e5; color: white; font-size: 16px; font-weight: 700; text-align: center; border: none; width: 60px; height: 40px; border-radius: 50%;">
                <button type="button" class="modern-timepicker-btn" data-action="minute-down">
                    <i class="fas fa-chevron-down"></i>
                </button>
            </div>
        `;
        
        controls.appendChild(hourControl);
        controls.appendChild(minuteControl);
        
        // Presets kaldırıldı - daha kompakt tasarım için
        
        // Footer
        const footer = document.createElement('div');
        footer.className = 'modern-timepicker-footer';
        footer.innerHTML = `
            <button type="button" class="modern-timepicker-footer-btn cancel">
                <i class="fas fa-times me-1"></i>
                İptal
            </button>
            <button type="button" class="modern-timepicker-footer-btn apply">
                <i class="fas fa-check me-1"></i>
                Uygula
            </button>
        `;
        
        // Assemble dropdown
        body.appendChild(controls);
        
        this.dropdown.appendChild(body);
        this.dropdown.appendChild(footer);
        
        // Add event listeners
        this.addEventListeners(hourControl, minuteControl, footer);
    }
    
    addEventListeners(hourControl, minuteControl, footer) {
        // Hour controls
        const hourUp = hourControl.querySelector('[data-action="hour-up"]');
        const hourDown = hourControl.querySelector('[data-action="hour-down"]');
        const hourInput = hourControl.querySelector('#hourInput');
        
        hourUp.addEventListener('click', () => this.adjustHour(1));
        hourDown.addEventListener('click', () => this.adjustHour(-1));
        
        // Hour input change
        hourInput.addEventListener('input', (e) => {
            const value = parseInt(e.target.value);
            if (value >= 0 && value <= 23) {
                this.currentTime.hours = value;
                this.updateTimeDisplay();
            }
        });
        
        // Minute controls
        const minuteUp = minuteControl.querySelector('[data-action="minute-up"]');
        const minuteDown = minuteControl.querySelector('[data-action="minute-down"]');
        const minuteInput = minuteControl.querySelector('#minuteInput');
        
        minuteUp.addEventListener('click', () => this.adjustMinute(1)); // 1 dakika artır
        minuteDown.addEventListener('click', () => this.adjustMinute(-1)); // 1 dakika azalt
        
        // Minute input change
        minuteInput.addEventListener('input', (e) => {
            const value = parseInt(e.target.value);
            if (value >= 0 && value <= 59) {
                this.currentTime.minutes = value;
                this.updateTimeDisplay();
            }
        });
        
        // Footer buttons
        const cancelBtn = footer.querySelector('.cancel');
        const applyBtn = footer.querySelector('.apply');
        
        cancelBtn.addEventListener('click', () => this.close());
        applyBtn.addEventListener('click', () => this.apply());
        
        // Update time display when time changes
        this.updateTimeDisplay = () => {
            // Input değerlerini güncelle
            hourInput.value = this.currentTime.hours.toString().padStart(2, '0');
            minuteInput.value = this.currentTime.minutes.toString().padStart(2, '0');
        };
    }
    
    adjustHour(delta) {
        this.currentTime.hours = (this.currentTime.hours + delta + 24) % 24;
        this.updateTimeDisplay();
    }
    
    adjustMinute(delta) {
        const totalMinutes = this.currentTime.hours * 60 + this.currentTime.minutes + delta;
        this.currentTime.hours = Math.floor(totalMinutes / 60) % 24;
        this.currentTime.minutes = totalMinutes % 60;
        if (totalMinutes < 0) {
            this.currentTime.hours = (this.currentTime.hours + 24) % 24;
        }
        this.updateTimeDisplay();
    }
    
    setTime(timeString) {
        this.currentTime = this.parseTime(timeString);
    }
    
    apply() {
        const timeString = this.formatTime(this.currentTime);
        this.input.value = timeString;
        this.visibleInput.value = timeString;
        
        // Trigger change event
        this.input.dispatchEvent(new Event('change', { bubbles: true }));
        
        this.close();
    }
    
    parseTime(timeString) {
        if (!timeString) return { hours: 9, minutes: 0 };
        
        const [hours, minutes] = timeString.split(':').map(Number);
        return {
            hours: hours || 0,
            minutes: minutes || 0
        };
    }
    
    formatTime(time) {
        return `${time.hours.toString().padStart(2, '0')}:${time.minutes.toString().padStart(2, '0')}`;
    }
    
    // Public methods
    getValue() {
        return this.input.value;
    }
    
    setValue(timeString) {
        this.currentTime = this.parseTime(timeString);
        this.input.value = timeString;
        this.visibleInput.value = this.formatTime(this.currentTime);
    }
    
    destroy() {
        if (this.wrapper && this.wrapper.parentNode) {
            this.wrapper.parentNode.removeChild(this.wrapper);
        }
        this.input.style.display = '';
    }
}

// Auto-initialize time pickers
document.addEventListener('DOMContentLoaded', function() {
    // Initialize all time inputs with modern-timepicker class
    const timeInputs = document.querySelectorAll('input[type="time"].modern-timepicker, .modern-timepicker-input');
    
    timeInputs.forEach(input => {
        if (!input.hasAttribute('data-timepicker-initialized')) {
            new ModernTimePicker(input, {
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
            input.setAttribute('data-timepicker-initialized', 'true');
        }
    });
});

// Export for manual initialization
window.ModernTimePicker = ModernTimePicker;
