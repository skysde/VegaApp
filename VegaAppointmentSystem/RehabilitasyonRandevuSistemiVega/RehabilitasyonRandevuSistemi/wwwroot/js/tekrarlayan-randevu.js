/**
 * 🔁 Tekrarlayan Randevu Yönetimi JavaScript Fonksiyonları
 * Senior Developer - Professional Implementation
 */

// Global değişkenler
let currentTekrarlayanGrupId = null;
let currentTekrarlayanRandevular = [];

/**
 * Tekrarlayan randevu serisi durumunu yükle
 */
async function loadTekrarlayanRandevuSerisiDurumu(grupId) {
    try {
        const response = await fetch(`/Randevu/GetTekrarlayanRandevuSerisiDurumu?grupId=${grupId}`);
        const data = await response.json();
        
        if (data.success) {
            const durumElement = document.getElementById('seriDurumBilgisi');
            if (durumElement) {
                const yuzde = data.yuzde || 0;
                const durumText = data.tamamlandi ? 'Tamamlandı' : 'Devam Ediyor';
                const durumClass = data.tamamlandi ? 'text-success' : 'text-warning';
                
                durumElement.innerHTML = `
                    <div class="d-flex align-items-center">
                        <div class="flex-grow-1">
                            <strong class="${durumClass}">${durumText}</strong>
                            <span class="text-muted ms-2">(${data.tamamlananSayisi}/${data.toplamSayisi} - %${yuzde})</span>
                        </div>
                        <div class="progress" style="width: 100px; height: 8px;">
                            <div class="progress-bar ${data.tamamlandi ? 'bg-success' : 'bg-warning'}" 
                                 style="width: ${yuzde}%"></div>
                        </div>
                    </div>
                `;
            }
        }
    } catch (error) {
        console.error('Seri durumu yüklenirken hata:', error);
        const durumElement = document.getElementById('seriDurumBilgisi');
        if (durumElement) {
            durumElement.innerHTML = '<span class="text-danger">Durum yüklenemedi</span>';
        }
    }
}

/**
 * Tekrarlayan randevu serisini göster
 */
function showTekrarlayanRandevuSerisi(grupId) {
    if (!grupId) {
        showAlert('Hata', 'Grup ID bulunamadı.', 'error');
        return;
    }

    currentTekrarlayanGrupId = grupId;
    
    // Modal'ı göster
    const modal = new bootstrap.Modal(document.getElementById('tekrarlayanRandevuSerisiModal'));
    modal.show();
    
    // Randevu listesini yükle
    loadTekrarlayanRandevuSerisi(grupId);
}

/**
 * Tekrarlayan randevu serisini yükle
 */
async function loadTekrarlayanRandevuSerisi(grupId) {
    try {
        showLoading('tekrarlayanRandevuListesi');
        
        const response = await fetch(`/Randevu/GetTekrarlayanRandevuSerisi?grupId=${grupId}`);
        const data = await response.json();
        
        if (data.success) {
            currentTekrarlayanRandevular = data.randevular;
            displayTekrarlayanRandevuListesi(data.randevular);
            updateSeriBilgileri(data.randevular);
        } else {
            showAlert('Hata', data.message || 'Tekrarlayan randevu serisi yüklenemedi.', 'error');
        }
    } catch (error) {
        console.error('Tekrarlayan randevu serisi yüklenirken hata:', error);
        showAlert('Hata', 'Tekrarlayan randevu serisi yüklenirken bir hata oluştu.', 'error');
    }
}

/**
 * Tekrarlayan randevu listesini göster
 */
function displayTekrarlayanRandevuListesi(randevular) {
    const container = document.getElementById('tekrarlayanRandevuListesi');
    
    if (!randevular || randevular.length === 0) {
        container.innerHTML = `
            <div class="text-center py-4">
                <i class="fas fa-calendar-times text-muted fa-3x mb-3"></i>
                <p class="text-muted">Tekrarlayan randevu bulunamadı.</p>
            </div>
        `;
        return;
    }

    let html = '';
    randevular.forEach((randevu, index) => {
        const durumBadge = getDurumBadge(randevu.durumText, randevu.durumRengi);
        const tarihClass = isPastDate(randevu.baslangic) ? 'text-muted' : 'text-dark';
        
        html += `
            <div class="card mb-3">
                <div class="card-body">
                    <div class="row align-items-center">
                        <div class="col-md-1">
                            <span class="badge bg-primary fs-6">${randevu.tekrarSiraNo || index + 1}</span>
                        </div>
                        <div class="col-md-2">
                            <strong class="${tarihClass}">${randevu.danisanAdi}</strong>
                        </div>
                        <div class="col-md-2">
                            <span class="text-muted">${randevu.baslangic}</span>
                        </div>
                        <div class="col-md-2">
                            <span class="text-muted">${randevu.saatAraligi}</span>
                        </div>
                        <div class="col-md-2">
                            ${durumBadge}
                        </div>
                        <div class="col-md-2">
                            <span class="text-success fw-bold">₺${randevu.ucret || 0}</span>
                        </div>
                        <div class="col-md-1">
                            <button class="btn btn-sm btn-outline-primary" onclick="randevuDetay(${randevu.id})" title="Randevu Detayı">
                                <i class="fas fa-eye"></i>
                            </button>
                        </div>
                    </div>
                    ${randevu.not ? `
                        <div class="row mt-2">
                            <div class="col-md-12">
                                <small class="text-muted">
                                    <i class="fas fa-sticky-note me-1"></i>${randevu.not}
                                </small>
                            </div>
                        </div>
                    ` : ''}
                </div>
            </div>
        `;
    });
    
    container.innerHTML = html;
}

/**
 * Seri bilgilerini güncelle
 */
function updateSeriBilgileri(randevular) {
    if (!randevular || randevular.length === 0) return;
    
    const ilkRandevu = randevular[0];
    const tamamlananSayisi = randevular.filter(r => r.durumText === 'Tamamlandı').length;
    const toplamSayisi = randevular.length;
    const yuzde = toplamSayisi > 0 ? Math.round((tamamlananSayisi / toplamSayisi) * 100) : 0;
    
    // Seri bilgilerini güncelle
    document.getElementById('seriPeriyodu').textContent = getPeriyodText(ilkRandevu.tekrarPeriyodu);
    document.getElementById('seriToplam').textContent = toplamSayisi;
    document.getElementById('seriTamamlanan').textContent = `${tamamlananSayisi} (${yuzde}%)`;
    
    // Durum badge'i
    const durumBadge = document.getElementById('seriDurum');
    if (yuzde === 100) {
        durumBadge.className = 'badge bg-success';
        durumBadge.textContent = 'Tamamlandı';
    } else if (yuzde > 0) {
        durumBadge.className = 'badge bg-warning';
        durumBadge.textContent = 'Devam Ediyor';
    } else {
        durumBadge.className = 'badge bg-info';
        durumBadge.textContent = 'Başlamadı';
    }
}

/**
 * Tekrarlayan randevu serisini yenile
 */
function refreshTekrarlayanRandevuListesi() {
    if (currentTekrarlayanGrupId) {
        loadTekrarlayanRandevuSerisi(currentTekrarlayanGrupId);
    }
}

/**
 * Tekrarlayan randevu serisini güncelle
 */
function updateTekrarlayanSerisi() {
    if (!currentTekrarlayanGrupId) {
        showAlert('Hata', 'Grup ID bulunamadı.', 'error');
        return;
    }
    
    // Güncelleme modal'ını göster
    const modal = new bootstrap.Modal(document.getElementById('tekrarlayanRandevuGuncellemeModal'));
    modal.show();
    
    // Form alanlarını doldur
    fillTekrarlayanRandevuGuncellemeForm();
}

/**
 * Tekrarlayan randevu güncelleme formunu doldur
 */
async function fillTekrarlayanRandevuGuncellemeForm() {
    try {
        // Terapist listesini yükle
        const terapistResponse = await fetch('/Terapist/GetTerapistler');
        const terapistData = await terapistResponse.json();
        
        if (terapistData.success) {
            const terapistSelect = document.getElementById('guncellemeTerapistId');
            terapistSelect.innerHTML = '<option value="">Terapist Seçiniz</option>';
            terapistData.data.forEach(terapist => {
                terapistSelect.innerHTML += `<option value="${terapist.id}">${terapist.adSoyad}</option>`;
            });
        }
        
        // Uzmanlık alanı listesini yükle
        const uzmanlikResponse = await fetch('/UzmanlikAlaniKategorisi/GetUzmanlikAlaniKategorileri');
        const uzmanlikData = await uzmanlikResponse.json();
        
        if (uzmanlikData.success) {
            const uzmanlikSelect = document.getElementById('guncellemeUzmanlikAlaniId');
            uzmanlikSelect.innerHTML = '<option value="">Uzmanlık Alanı Seçiniz</option>';
            uzmanlikData.data.forEach(uzmanlik => {
                uzmanlikSelect.innerHTML += `<option value="${uzmanlik.id}">${uzmanlik.ad}</option>`;
            });
        }
        
        // Mevcut randevu bilgilerini doldur
        if (currentTekrarlayanRandevular.length > 0) {
            const ilkRandevu = currentTekrarlayanRandevular[0];
            document.getElementById('guncellemeUcret').value = ilkRandevu.ucret || '';
            document.getElementById('guncellemeNot').value = ilkRandevu.not || '';
        }
    } catch (error) {
        console.error('Form doldurulurken hata:', error);
    }
}

/**
 * Tekrarlayan randevu güncellemesini kaydet
 */
async function saveTekrarlayanRandevuGuncelleme() {
    if (!currentTekrarlayanGrupId) {
        showAlert('Hata', 'Grup ID bulunamadı.', 'error');
        return;
    }
    
    const form = document.getElementById('tekrarlayanRandevuGuncellemeForm');
    const formData = new FormData(form);
    
    const model = {
        TerapistId: parseInt(document.getElementById('guncellemeTerapistId').value),
        UzmanlikAlaniKategorisiId: parseInt(document.getElementById('guncellemeUzmanlikAlaniId').value),
        Ucret: safeParseFloat(document.getElementById('guncellemeUcret').value),
        Not: document.getElementById('guncellemeNot').value || ''
    };
    
    // Validation
    if (!model.TerapistId || !model.UzmanlikAlaniKategorisiId) {
        showAlert('Hata', 'Lütfen terapist ve uzmanlık alanı seçiniz.', 'error');
        return;
    }
    
    try {
        showLoading('tekrarlayanRandevuGuncellemeForm');
        
        const sadeceGelecekteki = document.getElementById('sadeceGelecektekiRandevular').checked;
        const endpoint = sadeceGelecekteki ? 'UpdateFutureTekrarlayanRandevular' : 'UpdateTekrarlayanRandevuSerisi';
        
        const response = await fetch(`/Randevu/${endpoint}?grupId=${currentTekrarlayanGrupId}`, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
                'RequestVerificationToken': document.querySelector('input[name="__RequestVerificationToken"]').value
            },
            body: JSON.stringify(model)
        });
        
        const data = await response.json();
        
        if (data.success) {
            showAlert('Başarılı', data.message, 'success');
            
            // Modal'ları kapat
            bootstrap.Modal.getInstance(document.getElementById('tekrarlayanRandevuGuncellemeModal')).hide();
            
            // Listeyi yenile
            refreshTekrarlayanRandevuListesi();
        } else {
            showAlert('Hata', data.message || 'Güncelleme başarısız.', 'error');
        }
    } catch (error) {
        console.error('Güncelleme sırasında hata:', error);
        showAlert('Hata', 'Güncelleme sırasında bir hata oluştu.', 'error');
    }
}

/**
 * Tekrarlayan randevu serisini sil
 */
async function deleteTekrarlayanSerisi() {
    if (!currentTekrarlayanGrupId) {
        showAlert('Hata', 'Grup ID bulunamadı.', 'error');
        return;
    }
    
    if (!confirm('Tekrarlayan randevu serisini silmek istediğinizden emin misiniz? Bu işlem geri alınamaz.')) {
        return;
    }
    
    try {
        const response = await fetch(`/Randevu/DeleteTekrarlayanRandevuSerisi?grupId=${currentTekrarlayanGrupId}`, {
            method: 'POST',
            headers: {
                'RequestVerificationToken': document.querySelector('input[name="__RequestVerificationToken"]').value
            }
        });
        
        const data = await response.json();
        
        if (data.success) {
            showAlert('Başarılı', data.message, 'success');
            
            // Modal'ı kapat
            bootstrap.Modal.getInstance(document.getElementById('tekrarlayanRandevuSerisiModal')).hide();
            
            // Sayfayı yenile
            location.reload();
        } else {
            showAlert('Hata', data.message || 'Silme işlemi başarısız.', 'error');
        }
    } catch (error) {
        console.error('Silme sırasında hata:', error);
        showAlert('Hata', 'Silme sırasında bir hata oluştu.', 'error');
    }
}

/**
 * Tekrarlayan randevu istatistiklerini göster
 */
async function showTekrarlayanRandevuIstatistikleri() {
    try {
        const modal = new bootstrap.Modal(document.getElementById('tekrarlayanRandevuIstatistikleriModal'));
        modal.show();
        
        showLoading('tekrarlayanRandevuIstatistikleri');
        
        const response = await fetch('/Randevu/GetTekrarlayanRandevuIstatistikleri');
        const data = await response.json();
        
        if (data.success) {
            displayTekrarlayanRandevuIstatistikleri(data.data);
        } else {
            showAlert('Hata', data.message || 'İstatistikler yüklenemedi.', 'error');
        }
    } catch (error) {
        console.error('İstatistikler yüklenirken hata:', error);
        showAlert('Hata', 'İstatistikler yüklenirken bir hata oluştu.', 'error');
    }
}

/**
 * Tekrarlayan randevu istatistiklerini göster
 */
function displayTekrarlayanRandevuIstatistikleri(istatistikler) {
    const container = document.getElementById('tekrarlayanRandevuIstatistikleri');
    
    const html = `
        <div class="row">
            <div class="col-md-6">
                <div class="card border-primary">
                    <div class="card-body text-center">
                        <h3 class="text-primary">${istatistikler.toplamSeri || 0}</h3>
                        <p class="text-muted mb-0">Toplam Seri</p>
                    </div>
                </div>
            </div>
            <div class="col-md-6">
                <div class="card border-success">
                    <div class="card-body text-center">
                        <h3 class="text-success">${istatistikler.toplamRandevu || 0}</h3>
                        <p class="text-muted mb-0">Toplam Randevu</p>
                    </div>
                </div>
            </div>
        </div>
        <div class="row mt-3">
            <div class="col-md-6">
                <div class="card border-info">
                    <div class="card-body text-center">
                        <h3 class="text-info">${istatistikler.enPopulerPeriyod || 'N/A'}</h3>
                        <p class="text-muted mb-0">En Popüler Periyod</p>
                    </div>
                </div>
            </div>
            <div class="col-md-6">
                <div class="card border-warning">
                    <div class="card-body text-center">
                        <h3 class="text-warning">${Math.round(istatistikler.ortalamaSeriUzunlugu || 0)}</h3>
                        <p class="text-muted mb-0">Ortalama Seri Uzunluğu</p>
                    </div>
                </div>
            </div>
        </div>
        <div class="row mt-3">
            <div class="col-md-6">
                <div class="card border-success">
                    <div class="card-body text-center">
                        <h3 class="text-success">${istatistikler.tamamlananSeriler || 0}</h3>
                        <p class="text-muted mb-0">Tamamlanan Seriler</p>
                    </div>
                </div>
            </div>
            <div class="col-md-6">
                <div class="card border-primary">
                    <div class="card-body text-center">
                        <h3 class="text-primary">${istatistikler.aktifSeriler || 0}</h3>
                        <p class="text-muted mb-0">Aktif Seriler</p>
                    </div>
                </div>
            </div>
        </div>
    `;
    
    container.innerHTML = html;
}

// Utility fonksiyonlar
function getDurumBadge(durumText, durumRengi) {
    const renkClass = durumRengi || 'bg-secondary';
    return `<span class="badge ${renkClass}">${durumText}</span>`;
}

function getPeriyodText(periyod) {
    const periyodlar = {
        1: 'Haftalık',
        2: 'İki Haftalık',
        3: 'Aylık'
    };
    return periyodlar[periyod] || 'Bilinmeyen';
}

function isPastDate(dateString) {
    const date = new Date(dateString);
    const now = new Date();
    return date < now;
}

function showLoading(elementId) {
    const element = document.getElementById(elementId);
    if (element) {
        element.innerHTML = `
            <div class="text-center py-4">
                <div class="spinner-border text-primary" role="status">
                    <span class="visually-hidden">Yükleniyor...</span>
                </div>
                <p class="mt-2 text-muted">Yükleniyor...</p>
            </div>
        `;
    }
}

function showAlert(title, message, type) {
    // SweetAlert2 kullanılıyorsa
    if (typeof Swal !== 'undefined') {
        Swal.fire({
            title: title,
            text: message,
            icon: type,
            confirmButtonText: 'Tamam'
        });
    } else {
        // Fallback alert
        alert(`${title}: ${message}`);
    }
}

/**
 * Sayı formatını düzelt (Türkçe virgül -> nokta)
 */
function fixNumberFormat(value) {
    if (typeof value === 'string') {
        return value.replace(',', '.');
    }
    return value;
}

/**
 * Sayıyı güvenli şekilde parse et
 */
function safeParseFloat(value) {
    const fixedValue = fixNumberFormat(value);
    const parsed = parseFloat(fixedValue);
    return isNaN(parsed) ? 0 : parsed;
}
