-- 🎨 Varsayılan renk ayarlarını ekle
-- Randevu Durumu Renkleri
INSERT INTO RandevuRenkAyarlari (RenkTipi, DegerId, RenkKodu, Aciklama, AktifMi, SistemVarsayilanMi, OlusturmaTarihi)
VALUES 
    ('RandevuDurumu', 1, '#007bff', 'Planlandı durumu - Mavi', 1, 1, GETDATE()),
    ('RandevuDurumu', 2, '#28a745', 'Geldi durumu - Yeşil', 1, 1, GETDATE()),
    ('RandevuDurumu', 3, '#dc3545', 'Gelmedi durumu - Kırmızı', 1, 1, GETDATE()),
    ('RandevuDurumu', 4, '#ffc107', 'İptal durumu - Sarı', 1, 1, GETDATE()),
    
    -- Danışan Tipi Renkleri
    ('DanisanTipi', 1, '#FFA726', 'Değerlendirme danışanı - Turuncu', 1, 1, GETDATE()),
    ('DanisanTipi', 2, '#66BB6A', 'Devamlı danışan - Yeşil', 1, 1, GETDATE());
