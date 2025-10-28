-- 🎨 Renk ayarlarını güncelle - Sadece değerlendirme danışanları özel renk alsın
-- Devamlı danışan rengini kaldır
DELETE FROM RandevuRenkAyarlari WHERE RenkTipi = 'DanisanTipi' AND DegerId = 2;

-- Değerlendirme danışanı rengini güncelle (daha belirgin olsun)
UPDATE RandevuRenkAyarlari 
SET RenkKodu = '#FF6B35', Aciklama = 'Değerlendirme danışanı - Turuncu (Özel)'
WHERE RenkTipi = 'DanisanTipi' AND DegerId = 1;
