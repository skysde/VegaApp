using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RehabilitasyonRandevuSistemi.Migrations
{
    /// <inheritdoc />
    public partial class RandevuSistemiBasitlestirme : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // 1. Danisan tablosuna yeni kolon ekle
            migrationBuilder.AddColumn<int>(
                name: "VarsayilanRandevuTuru",
                table: "Danisanlar",
                type: "int",
                nullable: false,
                defaultValue: 1); // Degerlendirme = 1

            // 2. Mevcut DanisanTipi verilerini VarsayilanRandevuTuru'na kopyala
            migrationBuilder.Sql(@"
                UPDATE Danisanlar 
                SET VarsayilanRandevuTuru = CASE 
                    WHEN DanisanTipi = 0 THEN 1  -- Degerlendirme
                    WHEN DanisanTipi = 1 THEN 2   -- DevamliDanisan
                    ELSE 1 
                END");

            // 3. DegerlendirmeMi kolonunu kaldır (gereksiz)
            migrationBuilder.DropColumn(
                name: "DegerlendirmeMi",
                table: "Randevular");

            // 4. DanisanTipi kolonunu kaldır
            migrationBuilder.DropColumn(
                name: "DanisanTipi",
                table: "Danisanlar");

            // 5. RandevuRenkAyarlari tablosundaki DanisanTipi kayıtlarını güncelle
            migrationBuilder.Sql(@"
                UPDATE RandevuRenkAyarlari 
                SET RenkTipi = 'RandevuTuru', DegerId = 1
                WHERE RenkTipi = 'DanisanTipi' AND DegerId = 0");

            migrationBuilder.Sql(@"
                UPDATE RandevuRenkAyarlari 
                SET RenkTipi = 'RandevuTuru', DegerId = 2
                WHERE RenkTipi = 'DanisanTipi' AND DegerId = 1");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Rollback işlemleri
            migrationBuilder.AddColumn<int>(
                name: "DanisanTipi",
                table: "Danisanlar",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "DegerlendirmeMi",
                table: "Randevular",
                type: "bit",
                nullable: false,
                defaultValue: false);

            // VarsayilanRandevuTuru verilerini DanisanTipi'na geri kopyala
            migrationBuilder.Sql(@"
                UPDATE Danisanlar 
                SET DanisanTipi = CASE 
                    WHEN VarsayilanRandevuTuru = 1 THEN 0  -- Degerlendirme
                    WHEN VarsayilanRandevuTuru = 2 THEN 1   -- DevamliDanisan
                    ELSE 0 
                END");

            migrationBuilder.DropColumn(
                name: "VarsayilanRandevuTuru",
                table: "Danisanlar");
        }
    }
}
