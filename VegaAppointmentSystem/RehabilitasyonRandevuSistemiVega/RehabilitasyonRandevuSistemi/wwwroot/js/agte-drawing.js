/**
 * 🎨 AGTE Çizim Sistemi JavaScript
 * AGTE profil şablonu üzerinde çizim araçları
 */

class AGTEDrawingSystem {
    constructor() {
        this.canvas = null;
        this.ctx = null;
        this.isDrawing = false;
        this.currentTool = 'pen';
        this.currentColor = '#000000';
        this.currentThickness = 2;
        this.drawingHistory = [];
        this.historyIndex = -1;
        this.startX = 0;
        this.startY = 0;
        this.lastX = 0;
        this.lastY = 0;
        
        this.init();
    }

    /**
     * Sistem başlatma
     */
    init() {
        this.canvas = document.getElementById('drawingCanvas');
        if (!this.canvas) {
            console.error('AGTE çizim canvas bulunamadı!');
            return;
        }

        this.ctx = this.canvas.getContext('2d');
        this.setupCanvas();
        this.bindEvents();
        this.loadExistingDrawing();
    }

    /**
     * Canvas ayarları
     */
    setupCanvas() {
        // Canvas boyutunu ayarla
        const template = document.getElementById('agteTemplate');
        if (template) {
            this.canvas.width = template.offsetWidth;
            this.canvas.height = template.offsetHeight;
        }

        // Çizim ayarları
        this.ctx.lineCap = 'round';
        this.ctx.lineJoin = 'round';
        this.ctx.strokeStyle = this.currentColor;
        this.ctx.lineWidth = this.currentThickness;
    }

    /**
     * Event listener'ları bağla
     */
    bindEvents() {
        // Mouse events
        this.canvas.addEventListener('mousedown', this.startDrawing.bind(this));
        this.canvas.addEventListener('mousemove', this.draw.bind(this));
        this.canvas.addEventListener('mouseup', this.stopDrawing.bind(this));
        this.canvas.addEventListener('mouseout', this.stopDrawing.bind(this));

        // Touch events (mobil uyumluluk)
        this.canvas.addEventListener('touchstart', this.handleTouch.bind(this));
        this.canvas.addEventListener('touchmove', this.handleTouch.bind(this));
        this.canvas.addEventListener('touchend', this.stopDrawing.bind(this));

        // Keyboard events
        document.addEventListener('keydown', this.handleKeyboard.bind(this));
    }

    /**
     * Çizim başlatma
     */
    startDrawing(e) {
        if (this.currentTool === 'eraser') return;
        
        this.isDrawing = true;
        const rect = this.canvas.getBoundingClientRect();
        this.startX = e.clientX - rect.left;
        this.startY = e.clientY - rect.top;
        this.lastX = this.startX;
        this.lastY = this.startY;

        // Nokta aracı için
        if (this.currentTool === 'point') {
            this.drawPoint(this.startX, this.startY);
        }
    }

    /**
     * Çizim yapma
     */
    draw(e) {
        if (!this.isDrawing) return;

        const rect = this.canvas.getBoundingClientRect();
        const currentX = e.clientX - rect.left;
        const currentY = e.clientY - rect.top;

        switch (this.currentTool) {
            case 'pen':
                this.drawPen(currentX, currentY);
                break;
            case 'line':
                this.drawLine(currentX, currentY);
                break;
        }

        this.lastX = currentX;
        this.lastY = currentY;
    }

    /**
     * Çizim durdurma
     */
    stopDrawing() {
        if (!this.isDrawing) return;
        
        this.isDrawing = false;
        this.saveState();
    }

    /**
     * Kalem çizimi
     */
    drawPen(x, y) {
        this.ctx.beginPath();
        this.ctx.moveTo(this.lastX, this.lastY);
        this.ctx.lineTo(x, y);
        this.ctx.stroke();
    }

    /**
     * Nokta çizimi
     */
    drawPoint(x, y) {
        this.ctx.beginPath();
        this.ctx.arc(x, y, this.currentThickness, 0, 2 * Math.PI);
        this.ctx.fill();
    }

    /**
     * Çizgi çizimi
     */
    drawLine(x, y) {
        // Önceki çizgiyi temizle
        this.ctx.clearRect(0, 0, this.canvas.width, this.canvas.height);
        this.redrawHistory();
        
        // Yeni çizgiyi çiz
        this.ctx.beginPath();
        this.ctx.moveTo(this.startX, this.startY);
        this.ctx.lineTo(x, y);
        this.ctx.stroke();
    }

    /**
     * Touch event handler
     */
    handleTouch(e) {
        e.preventDefault();
        const touch = e.touches[0];
        const mouseEvent = new MouseEvent(e.type === 'touchstart' ? 'mousedown' : 
                                         e.type === 'touchmove' ? 'mousemove' : 'mouseup', {
            clientX: touch.clientX,
            clientY: touch.clientY
        });
        this.canvas.dispatchEvent(mouseEvent);
    }

    /**
     * Keyboard event handler
     */
    handleKeyboard(e) {
        if (e.ctrlKey || e.metaKey) {
            switch (e.key) {
                case 'z':
                    e.preventDefault();
                    this.undo();
                    break;
                case 'y':
                    e.preventDefault();
                    this.redo();
                    break;
                case 's':
                    e.preventDefault();
                    this.saveDrawing();
                    break;
            }
        }
    }

    /**
     * Araç seçimi
     */
    selectTool(tool) {
        this.currentTool = tool;
        
        // UI güncelleme
        document.querySelectorAll('.btn-group .btn').forEach(btn => {
            btn.classList.remove('active');
        });
        document.getElementById(tool + 'Tool').classList.add('active');
        
        // Cursor değiştir
        const cursors = {
            'pen': 'crosshair',
            'point': 'crosshair',
            'line': 'crosshair',
            'eraser': 'grab'
        };
        this.canvas.style.cursor = cursors[tool] || 'default';
    }

    /**
     * Renk seçimi
     */
    selectColor(color) {
        this.currentColor = color;
        this.ctx.strokeStyle = color;
        this.ctx.fillStyle = color;
    }

    /**
     * Kalınlık seçimi
     */
    selectThickness(thickness) {
        this.currentThickness = thickness;
        this.ctx.lineWidth = thickness;
    }

    /**
     * Silgi
     */
    erase(x, y) {
        this.ctx.globalCompositeOperation = 'destination-out';
        this.ctx.beginPath();
        this.ctx.arc(x, y, this.currentThickness * 2, 0, 2 * Math.PI);
        this.ctx.fill();
        this.ctx.globalCompositeOperation = 'source-over';
    }

    /**
     * Durum kaydetme
     */
    saveState() {
        const imageData = this.ctx.getImageData(0, 0, this.canvas.width, this.canvas.height);
        this.drawingHistory = this.drawingHistory.slice(0, this.historyIndex + 1);
        this.drawingHistory.push(imageData);
        this.historyIndex++;
        
        // Maksimum 20 adım geçmiş tut
        if (this.drawingHistory.length > 20) {
            this.drawingHistory.shift();
            this.historyIndex--;
        }
    }

    /**
     * Geri al
     */
    undo() {
        if (this.historyIndex > 0) {
            this.historyIndex--;
            this.redrawHistory();
        }
    }

    /**
     * İleri al
     */
    redo() {
        if (this.historyIndex < this.drawingHistory.length - 1) {
            this.historyIndex++;
            this.redrawHistory();
        }
    }

    /**
     * Geçmişi yeniden çiz
     */
    redrawHistory() {
        this.ctx.clearRect(0, 0, this.canvas.width, this.canvas.height);
        if (this.drawingHistory[this.historyIndex]) {
            this.ctx.putImageData(this.drawingHistory[this.historyIndex], 0, 0);
        }
    }

    /**
     * Çizimi temizle
     */
    clear() {
        this.ctx.clearRect(0, 0, this.canvas.width, this.canvas.height);
        this.drawingHistory = [];
        this.historyIndex = -1;
    }

    /**
     * Çizimi kaydet
     */
    saveDrawing() {
        const drawingData = this.canvas.toDataURL('image/png');
        
        // AJAX ile kaydet
        fetch('/AGTE/GrafikKaydet', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
                'RequestVerificationToken': document.querySelector('input[name="__RequestVerificationToken"]').value
            },
            body: JSON.stringify(drawingData)
        })
        .then(response => response.json())
        .then(data => {
            if (data.success) {
                this.showMessage('Çizim başarıyla kaydedildi!', 'success');
            } else {
                this.showMessage('Çizim kaydedilirken hata oluştu!', 'error');
            }
        })
        .catch(error => {
            console.error('Kaydetme hatası:', error);
            this.showMessage('Çizim kaydedilirken hata oluştu!', 'error');
        });
    }

    /**
     * Mevcut çizimi yükle
     */
    loadExistingDrawing() {
        // Mevcut çizim verisi varsa yükle
        const existingData = document.getElementById('existingDrawingData');
        if (existingData && existingData.value) {
            const img = new Image();
            img.onload = () => {
                this.ctx.drawImage(img, 0, 0);
                this.saveState();
            };
            img.src = existingData.value;
        }
    }

    /**
     * Mesaj göster
     */
    showMessage(message, type) {
        const alertClass = type === 'success' ? 'alert-success' : 'alert-danger';
        const alertHtml = `
            <div class="alert ${alertClass} alert-dismissible fade show" role="alert">
                ${message}
                <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
            </div>
        `;
        
        // Mevcut alert'leri temizle
        document.querySelectorAll('.alert').forEach(alert => alert.remove());
        
        // Yeni alert ekle
        const container = document.querySelector('.container-fluid');
        if (container) {
            container.insertAdjacentHTML('afterbegin', alertHtml);
        }
    }

    /**
     * Canvas'ı yeniden boyutlandır
     */
    resizeCanvas() {
        const template = document.getElementById('agteTemplate');
        if (template) {
            this.canvas.width = template.offsetWidth;
            this.canvas.height = template.offsetHeight;
            this.redrawHistory();
        }
    }
}

// Global fonksiyonlar (HTML'den çağrılacak)
let agteDrawing = null;

function selectTool(tool) {
    if (agteDrawing) {
        agteDrawing.selectTool(tool);
    }
}

function selectColor(color) {
    if (agteDrawing) {
        agteDrawing.selectColor(color);
    }
}

function selectThickness(thickness) {
    if (agteDrawing) {
        agteDrawing.selectThickness(thickness);
    }
}

function undo() {
    if (agteDrawing) {
        agteDrawing.undo();
    }
}

function redo() {
    if (agteDrawing) {
        agteDrawing.redo();
    }
}

function clearDrawing() {
    if (agteDrawing) {
        if (confirm('Çizimi temizlemek istediğinizden emin misiniz?')) {
            agteDrawing.clear();
        }
    }
}

function saveDrawing() {
    if (agteDrawing) {
        agteDrawing.saveDrawing();
    }
}

// Sayfa yüklendiğinde başlat
document.addEventListener('DOMContentLoaded', function() {
    agteDrawing = new AGTEDrawingSystem();
    
    // Window resize event
    window.addEventListener('resize', function() {
        if (agteDrawing) {
            agteDrawing.resizeCanvas();
        }
    });
});
