using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RehabilitasyonRandevuSistemi.Migrations
{
    /// <inheritdoc />
    public partial class RandevuDurumuBasitlestirme : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Mevcut randevu durumlarını yeni enum'a göre dönüştür
            migrationBuilder.Sql(@"
                UPDATE Randevular 
                SET RandevuDurumu = CASE 
                    WHEN RandevuDurumu IN (1, 2, 6) THEN 1  -- Planlandi (Beklemede, Onaylandi, Ertelendi)
                    WHEN RandevuDurumu IN (3, 7) THEN 2      -- Geldi (Tamamlandi, Geldi)
                    WHEN RandevuDurumu = 5 THEN 3            -- Gelmedi
                    WHEN RandevuDurumu IN (4, 8) THEN 4      -- Iptal (IptalEdildi, Iptal)
                    ELSE 1
                END;
            ");

            // GrupSeansiKatilimcilar tablosunda KatildiMi boolean alanını KatilimDurumu int alanına dönüştür
            migrationBuilder.AddColumn<int>(
                name: "KatilimDurumu",
                table: "GrupSeansiKatilimcilar",
                type: "int",
                nullable: false,
                defaultValue: 1);

            // Mevcut KatildiMi değerlerini KatilimDurumu'na dönüştür
            migrationBuilder.Sql(@"
                UPDATE GrupSeansiKatilimcilar 
                SET KatilimDurumu = CASE 
                    WHEN KatildiMi = 1 THEN 2  -- Geldi
                    WHEN KatildiMi = 0 THEN 3  -- Gelmedi
                    ELSE 1  -- Planlandi
                END;
            ");

            // Eski KatildiMi kolonunu kaldır
            migrationBuilder.DropColumn(
                name: "KatildiMi",
                table: "GrupSeansiKatilimcilar");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Geri alma işlemi
            migrationBuilder.AddColumn<bool>(
                name: "KatildiMi",
                table: "GrupSeansiKatilimcilar",
                type: "bit",
                nullable: false,
                defaultValue: true);

            // KatilimDurumu değerlerini KatildiMi'ye dönüştür
            migrationBuilder.Sql(@"
                UPDATE GrupSeansiKatilimcilar 
                SET KatildiMi = CASE 
                    WHEN KatilimDurumu = 2 THEN 1  -- Geldi -> true
                    ELSE 0  -- Diğerleri -> false
                END;
            ");

            // KatilimDurumu kolonunu kaldır
            migrationBuilder.DropColumn(
                name: "KatilimDurumu",
                table: "GrupSeansiKatilimcilar");

            // Randevu durumlarını eski haline döndür (tam tersi dönüşüm)
            migrationBuilder.Sql(@"
                UPDATE Randevular 
                SET RandevuDurumu = CASE 
                    WHEN RandevuDurumu = 1 THEN 1  -- Planlandi -> Beklemede
                    WHEN RandevuDurumu = 2 THEN 7  -- Geldi -> Geldi
                    WHEN RandevuDurumu = 3 THEN 5  -- Gelmedi -> Gelmedi
                    WHEN RandevuDurumu = 4 THEN 8  -- Iptal -> Iptal
                    ELSE 1
                END;
            ");
        }
    }
}
