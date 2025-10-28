/**
 * 🎯 Context Menu Component
 * Modern, accessible context menu for appointment cards
 */

class ContextMenu {
    constructor() {
        this.menu = null;
        this.isVisible = false;
        this.currentTarget = null;
        this.options = [];
        
        this.init();
    }

    init() {
        this.createMenu();
        this.bindEvents();
    }

    createMenu() {
        // Create context menu element
        this.menu = document.createElement('div');
        this.menu.className = 'context-menu';
        this.menu.id = 'appointmentContextMenu';
        this.menu.setAttribute('role', 'menu');
        this.menu.setAttribute('aria-label', 'Randevu işlemleri');
        
        document.body.appendChild(this.menu);
    }

    bindEvents() {
        // Hide menu when clicking outside
        document.addEventListener('click', (e) => {
            if (this.isVisible && !this.menu.contains(e.target)) {
                this.hide();
            }
        });

        // Hide menu on escape key
        document.addEventListener('keydown', (e) => {
            if (e.key === 'Escape' && this.isVisible) {
                this.hide();
            }
        });

        // Handle menu item clicks
        this.menu.addEventListener('click', (e) => {
            e.stopPropagation();
            const item = e.target.closest('.context-menu-item');
            if (item && item.dataset.action) {
                this.handleAction(item.dataset.action, item.dataset.randevuId);
            }
        });

        // Handle keyboard navigation
        this.menu.addEventListener('keydown', (e) => {
            this.handleKeyboardNavigation(e);
        });
    }

    show(event, options = []) {
        event.preventDefault();
        event.stopPropagation();

        this.options = options;
        this.currentTarget = event.currentTarget;
        
        this.renderMenu();
        this.positionMenu(event);
        this.showMenu();
    }

    hide() {
        if (this.menu && this.isVisible) {
            this.menu.classList.remove('show', 'fade-in');
            this.menu.classList.add('fade-out');
            
            setTimeout(() => {
                this.menu.style.display = 'none';
                this.menu.classList.remove('fade-out');
                this.isVisible = false;
                this.currentTarget = null;
            }, 150);
        }
    }

    renderMenu() {
        this.menu.innerHTML = '';
        
        this.options.forEach(option => {
            if (option.separator) {
                const separator = document.createElement('div');
                separator.className = 'context-menu-separator';
                this.menu.appendChild(separator);
                return;
            }

            const item = document.createElement('button');
            item.className = `context-menu-item ${option.class || ''}`;
            item.dataset.action = option.action;
            item.dataset.randevuId = option.randevuId;
            item.setAttribute('role', 'menuitem');
            item.setAttribute('tabindex', '0');
            
            if (option.icon) {
                item.innerHTML = `<i class="${option.icon}"></i>${option.text}`;
            } else {
                item.textContent = option.text;
            }
            
            if (option.disabled) {
                item.disabled = true;
            }
            
            this.menu.appendChild(item);
        });
    }

    positionMenu(event) {
        const menu = this.menu;
        const viewport = {
            width: window.innerWidth,
            height: window.innerHeight
        };
        
        const menuRect = menu.getBoundingClientRect();
        const menuWidth = 180; // min-width from CSS
        const menuHeight = menu.offsetHeight;
        
        let x = event.clientX;
        let y = event.clientY;
        
        // Adjust horizontal position
        if (x + menuWidth > viewport.width) {
            x = viewport.width - menuWidth - 10;
        }
        
        // Adjust vertical position
        if (y + menuHeight > viewport.height) {
            y = viewport.height - menuHeight - 10;
        }
        
        // Ensure menu is not off-screen
        x = Math.max(10, x);
        y = Math.max(10, y);
        
        menu.style.left = `${x}px`;
        menu.style.top = `${y}px`;
        menu.style.display = 'block';
    }

    showMenu() {
        this.menu.style.display = 'block';
        
        // Force reflow
        this.menu.offsetHeight;
        
        this.menu.classList.add('show', 'fade-in');
        this.isVisible = true;
        
        // Focus first menu item
        const firstItem = this.menu.querySelector('.context-menu-item:not(:disabled)');
        if (firstItem) {
            firstItem.focus();
        }
    }

    handleAction(action, randevuId, status = null) {
        this.hide();
        
        switch (action) {
            case 'updateStatus':
                this.updateAppointmentStatus(randevuId, status);
                break;
            case 'addNote':
                this.addNote(randevuId);
                break;
            case 'changeDate':
                this.changeDate(randevuId);
                break;
            case 'cancel':
                this.cancelAppointment(randevuId);
                break;
            case 'edit':
                this.editAppointment(randevuId);
                break;
            case 'view':
                this.viewAppointment(randevuId);
                break;
            case 'delete':
                this.deleteAppointment(randevuId);
                break;
            default:
                console.warn('Unknown action:', action);
        }
    }

    handleKeyboardNavigation(e) {
        const items = Array.from(this.menu.querySelectorAll('.context-menu-item:not(:disabled)'));
        const currentIndex = items.indexOf(document.activeElement);
        
        switch (e.key) {
            case 'ArrowDown':
                e.preventDefault();
                const nextIndex = (currentIndex + 1) % items.length;
                items[nextIndex].focus();
                break;
            case 'ArrowUp':
                e.preventDefault();
                const prevIndex = currentIndex === 0 ? items.length - 1 : currentIndex - 1;
                items[prevIndex].focus();
                break;
            case 'Enter':
            case ' ':
                e.preventDefault();
                if (document.activeElement && document.activeElement.dataset.action) {
                    this.handleAction(
                        document.activeElement.dataset.action,
                        document.activeElement.dataset.randevuId
                    );
                }
                break;
        }
    }

    // Action handlers
    cancelAppointment(randevuId) {
        if (typeof showCancelModal === 'function') {
            showCancelModal(randevuId);
        } else {
            console.warn('showCancelModal function not found');
        }
    }

    editAppointment(randevuId) {
        if (typeof editRandevu === 'function') {
            editRandevu(randevuId);
        } else {
            console.warn('editRandevu function not found');
        }
    }

    viewAppointment(randevuId) {
        if (typeof randevuDetay === 'function') {
            randevuDetay(randevuId);
        } else {
            console.warn('randevuDetay function not found');
        }
    }

    deleteAppointment(randevuId) {
        if (confirm('Bu randevuyu silmek istediğinizden emin misiniz?')) {
            fetch(`/Randevu/Sil/${randevuId}`, {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json'
                }
            })
            .then(response => response.json())
            .then(data => {
                if (data.success) {
                    showNotification('Randevu başarıyla silindi', 'success');
                    // Debounce ile takvim yenile
                    if (window.refreshTimeout) {
                        clearTimeout(window.refreshTimeout);
                    }
                    window.refreshTimeout = setTimeout(() => {
                        if (typeof refreshTakvim === 'function') {
                            refreshTakvim();
                        } else {
                            location.reload();
                        }
                    }, 500); // 500ms bekle
                } else {
                    showNotification('Randevu silinirken hata oluştu: ' + data.message, 'error');
                }
            })
            .catch(error => {
                console.error('Silme hatası:', error);
                showNotification('Randevu silinirken hata oluştu', 'error');
            });
        }
    }

    updateAppointmentStatus(randevuId, status) {
        fetch('/Randevu/HizliDurumGuncelle', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
                'RequestVerificationToken': document.querySelector('input[name="__RequestVerificationToken"]').value
            },
            body: JSON.stringify({
                randevuId: randevuId,
                yeniDurum: status
            })
        })
        .then(response => response.json())
        .then(result => {
            if (result.success) {
                showNotification('Durum güncellendi', 'success');
                if (typeof refreshTakvim === 'function') {
                    refreshTakvim();
                }
            } else {
                showNotification(result.message || 'Durum güncellenemedi', 'error');
            }
        })
        .catch(error => {
            console.error('Durum güncelleme hatası:', error);
            showNotification('Durum güncellenirken hata oluştu', 'error');
        });
    }

    addNote(randevuId) {
        const not = prompt('Randevu notu:');
        if (not && not.trim()) {
            // Backend'e not gönderme işlemi burada yapılabilir
            fetch('/Randevu/HizliDurumGuncelle', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                    'RequestVerificationToken': document.querySelector('input[name="__RequestVerificationToken"]').value
                },
                body: JSON.stringify({
                    randevuId: randevuId,
                    yeniDurum: 'Geldi', // Not eklerken durum değişmez
                    not: not.trim()
                })
            })
            .then(response => response.json())
            .then(result => {
                if (result.success) {
                    showNotification('Not eklendi', 'success');
                } else {
                    showNotification('Not eklenemedi', 'error');
                }
            });
        }
    }

    changeDate(randevuId) {
        // Tarih değiştirme modal'ı aç
        if (typeof editRandevu === 'function') {
            editRandevu(randevuId);
        } else {
            showNotification('Tarih değiştirme özelliği henüz hazır değil', 'info');
        }
    }
}

// Global context menu instance
let appointmentContextMenu = null;

// Initialize context menu when DOM is ready
document.addEventListener('DOMContentLoaded', () => {
    appointmentContextMenu = new ContextMenu();
});

// Helper function to show context menu for appointment cards
function showAppointmentContextMenu(event, randevuId) {
    if (!appointmentContextMenu) {
        console.error('Context menu not initialized');
        return;
    }

    const options = [
        {
            text: 'Detay Görüntüle',
            icon: 'fas fa-eye',
            action: 'view',
            randevuId: randevuId,
            class: 'primary'
        },
        {
            text: 'Düzenle',
            icon: 'fas fa-edit',
            action: 'edit',
            randevuId: randevuId,
            class: 'info'
        },
        { separator: true },
        {
            text: 'İptal Et',
            icon: 'fas fa-ban',
            action: 'updateStatus',
            randevuId: randevuId,
            status: 'Iptal',
            class: 'danger'
        },
        {
            text: 'Sil',
            icon: 'fas fa-trash',
            action: 'delete',
            randevuId: randevuId,
            class: 'danger'
        }
    ];

    appointmentContextMenu.show(event, options);
}

// Export for module systems
if (typeof module !== 'undefined' && module.exports) {
    module.exports = { ContextMenu, showAppointmentContextMenu };
}
