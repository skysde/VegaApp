using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace RehabilitasyonRandevuSistemi.Migrations
{
    /// <inheritdoc />
    public partial class AddKatilimDurumuToGrupSeansiKatilimcilar : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DropColumn(
                name: "KatildiMi",
                table: "GrupSeansiKatilimcilar");

            migrationBuilder.AddColumn<int>(
                name: "KatilimDurumu",
                table: "GrupSeansiKatilimcilar",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "AileToplantisiKatilimcilar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AileToplantisiId = table.Column<int>(type: "int", nullable: false),
                    DanisanId = table.Column<int>(type: "int", nullable: false),
                    KatilimciTuru = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    KatildiMi = table.Column<bool>(type: "bit", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    OlusturanKullaniciId = table.Column<int>(type: "int", nullable: false),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false),
                    GuncellenmeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    GuncelleyenKullaniciId = table.Column<int>(type: "int", nullable: true),
                    KatilimTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Not = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AileToplantisiKatilimcilar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AileToplantisiKatilimcilar_AileToplantilari_AileToplantisiId",
                        column: x => x.AileToplantisiId,
                        principalTable: "AileToplantilari",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AileToplantisiKatilimcilar_Danisanlar_DanisanId",
                        column: x => x.DanisanId,
                        principalTable: "Danisanlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AileToplantisiKatilimcilar_Kullanicilar_GuncelleyenKullaniciId",
                        column: x => x.GuncelleyenKullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_AileToplantisiKatilimcilar_Kullanicilar_OlusturanKullaniciId",
                        column: x => x.OlusturanKullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RaporSablonlari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ad = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Aciklama = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SablonIcerik = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RaporTipi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    VarsayilanMi = table.Column<bool>(type: "bit", nullable: false),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    OlusturanKullaniciId = table.Column<int>(type: "int", nullable: false),
                    GuncellenmeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    GuncelleyenKullaniciId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RaporSablonlari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RaporSablonlari_Kullanicilar_GuncelleyenKullaniciId",
                        column: x => x.GuncelleyenKullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_RaporSablonlari_Kullanicilar_OlusturanKullaniciId",
                        column: x => x.OlusturanKullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "Kullanicilar",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Eposta", "KayitTarihi", "KullaniciGuid", "OlusturmaTarihi", "ParolaHash" },
                values: new object[] { null, new DateTime(2025, 10, 20, 14, 13, 14, 684, DateTimeKind.Local).AddTicks(244), new Guid("6c7524cb-b03f-490d-a135-477ea411476f"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "$2a$11$U.ojdZ1uwR1kfldh0i3YIOMVZXQq4VPhJ3V2BZikuOH7fKF5cBlCW" });

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Aciklama", "DegerId", "OlusturmaTarihi", "RenkKodu" },
                values: new object[] { "Planlandı durumu - Mavi", 1, new DateTime(2025, 10, 20, 14, 13, 14, 790, DateTimeKind.Local).AddTicks(2944), "#007bff" });

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Aciklama", "DegerId", "OlusturmaTarihi", "RenkKodu" },
                values: new object[] { "Geldi durumu - Yeşil", 2, new DateTime(2025, 10, 20, 14, 13, 14, 790, DateTimeKind.Local).AddTicks(2946), "#28a745" });

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Aciklama", "DegerId", "OlusturmaTarihi", "RenkKodu" },
                values: new object[] { "Gelmedi durumu - Kırmızı", 3, new DateTime(2025, 10, 20, 14, 13, 14, 790, DateTimeKind.Local).AddTicks(2948), "#dc3545" });

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Aciklama", "DegerId", "OlusturmaTarihi", "RenkKodu" },
                values: new object[] { "İptal durumu - Sarı", 4, new DateTime(2025, 10, 20, 14, 13, 14, 790, DateTimeKind.Local).AddTicks(2959), "#ffc107" });

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 9,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 20, 14, 13, 14, 790, DateTimeKind.Local).AddTicks(2965));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 10,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 20, 14, 13, 14, 790, DateTimeKind.Local).AddTicks(2976));

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "KayitTarihi", "OlusturmaTarihi" },
                values: new object[] { new DateTime(2025, 10, 20, 14, 13, 14, 683, DateTimeKind.Local).AddTicks(9934), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) });

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "KayitTarihi", "OlusturmaTarihi" },
                values: new object[] { new DateTime(2025, 10, 20, 14, 13, 14, 683, DateTimeKind.Local).AddTicks(9982), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) });

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "KayitTarihi", "OlusturmaTarihi" },
                values: new object[] { new DateTime(2025, 10, 20, 14, 13, 14, 683, DateTimeKind.Local).AddTicks(9984), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) });

            migrationBuilder.CreateIndex(
                name: "IX_AileToplantisiKatilimcilar_AileToplantisiId",
                table: "AileToplantisiKatilimcilar",
                column: "AileToplantisiId");

            migrationBuilder.CreateIndex(
                name: "IX_AileToplantisiKatilimcilar_DanisanId",
                table: "AileToplantisiKatilimcilar",
                column: "DanisanId");

            migrationBuilder.CreateIndex(
                name: "IX_AileToplantisiKatilimcilar_GuncelleyenKullaniciId",
                table: "AileToplantisiKatilimcilar",
                column: "GuncelleyenKullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_AileToplantisiKatilimcilar_OlusturanKullaniciId",
                table: "AileToplantisiKatilimcilar",
                column: "OlusturanKullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_RaporSablonlari_GuncelleyenKullaniciId",
                table: "RaporSablonlari",
                column: "GuncelleyenKullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_RaporSablonlari_OlusturanKullaniciId",
                table: "RaporSablonlari",
                column: "OlusturanKullaniciId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AileToplantisiKatilimcilar");

            migrationBuilder.DropTable(
                name: "RaporSablonlari");

            migrationBuilder.DropColumn(
                name: "KatilimDurumu",
                table: "GrupSeansiKatilimcilar");

            migrationBuilder.AddColumn<bool>(
                name: "KatildiMi",
                table: "GrupSeansiKatilimcilar",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.UpdateData(
                table: "Kullanicilar",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Eposta", "KayitTarihi", "KullaniciGuid", "OlusturmaTarihi", "ParolaHash" },
                values: new object[] { "admin@rehabilitasyon.com", new DateTime(2025, 10, 19, 17, 6, 42, 268, DateTimeKind.Local).AddTicks(7501), new Guid("ac538098-941f-4a2c-be1c-2c411cd1bc10"), new DateTime(2025, 10, 19, 17, 6, 42, 378, DateTimeKind.Local).AddTicks(5590), "$2a$11$w/1FvLxOf5CUDjn14Updu.hWGo8Z/7mKjF8/.M7LuEQK5pjHYUvoW" });

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Aciklama", "DegerId", "OlusturmaTarihi", "RenkKodu" },
                values: new object[] { "Geldi durumu - Yeşil", 7, new DateTime(2025, 10, 19, 17, 6, 42, 379, DateTimeKind.Local).AddTicks(6529), "#28a745" });

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Aciklama", "DegerId", "OlusturmaTarihi", "RenkKodu" },
                values: new object[] { "Gelmedi durumu - Kırmızı", 5, new DateTime(2025, 10, 19, 17, 6, 42, 379, DateTimeKind.Local).AddTicks(6532), "#dc3545" });

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Aciklama", "DegerId", "OlusturmaTarihi", "RenkKodu" },
                values: new object[] { "İptal durumu - Sarı", 8, new DateTime(2025, 10, 19, 17, 6, 42, 379, DateTimeKind.Local).AddTicks(6534), "#ffc107" });

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Aciklama", "DegerId", "OlusturmaTarihi", "RenkKodu" },
                values: new object[] { "Beklemede durumu - Gri", 1, new DateTime(2025, 10, 19, 17, 6, 42, 379, DateTimeKind.Local).AddTicks(6536), "#6c757d" });

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 9,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 19, 17, 6, 42, 379, DateTimeKind.Local).AddTicks(6546));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 10,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 19, 17, 6, 42, 379, DateTimeKind.Local).AddTicks(6548));

            migrationBuilder.InsertData(
                table: "RandevuRenkAyarlari",
                columns: new[] { "Id", "Aciklama", "AktifMi", "DegerId", "GuncellenmeTarihi", "GuncelleyenKullaniciId", "OlusturanKullaniciId", "OlusturmaTarihi", "RenkKodu", "RenkTipi", "SistemVarsayilanMi" },
                values: new object[,]
                {
                    { 5, "Onaylandı durumu - Mavi", true, 2, null, null, null, new DateTime(2025, 10, 19, 17, 6, 42, 379, DateTimeKind.Local).AddTicks(6539), "#17a2b8", "RandevuDurumu", true },
                    { 6, "Tamamlandı durumu - Yeşil", true, 3, null, null, null, new DateTime(2025, 10, 19, 17, 6, 42, 379, DateTimeKind.Local).AddTicks(6541), "#28a745", "RandevuDurumu", true },
                    { 7, "İptal Edildi durumu - Sarı", true, 4, null, null, null, new DateTime(2025, 10, 19, 17, 6, 42, 379, DateTimeKind.Local).AddTicks(6543), "#ffc107", "RandevuDurumu", true },
                    { 8, "Ertelendi durumu - Turuncu", true, 6, null, null, null, new DateTime(2025, 10, 19, 17, 6, 42, 379, DateTimeKind.Local).AddTicks(6544), "#fd7e14", "RandevuDurumu", true }
                });

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "KayitTarihi", "OlusturmaTarihi" },
                values: new object[] { new DateTime(2025, 10, 19, 17, 6, 42, 268, DateTimeKind.Local).AddTicks(7338), new DateTime(2025, 10, 19, 17, 6, 42, 268, DateTimeKind.Local).AddTicks(7356) });

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "KayitTarihi", "OlusturmaTarihi" },
                values: new object[] { new DateTime(2025, 10, 19, 17, 6, 42, 268, DateTimeKind.Local).AddTicks(7357), new DateTime(2025, 10, 19, 17, 6, 42, 268, DateTimeKind.Local).AddTicks(7363) });

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "KayitTarihi", "OlusturmaTarihi" },
                values: new object[] { new DateTime(2025, 10, 19, 17, 6, 42, 268, DateTimeKind.Local).AddTicks(7364), new DateTime(2025, 10, 19, 17, 6, 42, 268, DateTimeKind.Local).AddTicks(7368) });
        }
    }
}
