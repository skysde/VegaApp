using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RehabilitasyonRandevuSistemi.Migrations
{
    /// <inheritdoc />
    public partial class DoktorModelBasitlestirme : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SeansNotuSablonlari");

            migrationBuilder.DropColumn(
                name: "Adres",
                table: "Doktorlar");

            migrationBuilder.DropColumn(
                name: "Email",
                table: "Doktorlar");

            migrationBuilder.DropColumn(
                name: "Fotograf",
                table: "Doktorlar");

            migrationBuilder.DropColumn(
                name: "Ilce",
                table: "Doktorlar");

            migrationBuilder.DropColumn(
                name: "Not",
                table: "Doktorlar");

            migrationBuilder.DropColumn(
                name: "PostaKodu",
                table: "Doktorlar");

            migrationBuilder.DropColumn(
                name: "Sehir",
                table: "Doktorlar");

            migrationBuilder.DropColumn(
                name: "TcKimlikNo",
                table: "Doktorlar");

            migrationBuilder.DropColumn(
                name: "Telefon",
                table: "Doktorlar");

            migrationBuilder.UpdateData(
                table: "Kullanicilar",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "KayitTarihi", "KullaniciGuid", "ParolaHash" },
                values: new object[] { new DateTime(2025, 10, 26, 23, 21, 26, 375, DateTimeKind.Local).AddTicks(817), new Guid("fe5fb49d-ce9a-4f6f-8fc0-95acb50a5108"), "$2a$11$qJgs2c0oBLuTV6NrtOZoZuNmmEIsqHMPYZKO7XO1XypFiVxFDFmDC" });

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 1,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 26, 23, 21, 26, 490, DateTimeKind.Local).AddTicks(8100));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 2,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 26, 23, 21, 26, 490, DateTimeKind.Local).AddTicks(8103));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 3,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 26, 23, 21, 26, 490, DateTimeKind.Local).AddTicks(8105));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 4,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 26, 23, 21, 26, 490, DateTimeKind.Local).AddTicks(8106));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 9,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 26, 23, 21, 26, 490, DateTimeKind.Local).AddTicks(8112));

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 1,
                column: "KayitTarihi",
                value: new DateTime(2025, 10, 26, 23, 21, 26, 375, DateTimeKind.Local).AddTicks(634));

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 2,
                column: "KayitTarihi",
                value: new DateTime(2025, 10, 26, 23, 21, 26, 375, DateTimeKind.Local).AddTicks(651));

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 3,
                column: "KayitTarihi",
                value: new DateTime(2025, 10, 26, 23, 21, 26, 375, DateTimeKind.Local).AddTicks(653));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Adres",
                table: "Doktorlar",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "Doktorlar",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Fotograf",
                table: "Doktorlar",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Ilce",
                table: "Doktorlar",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Not",
                table: "Doktorlar",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PostaKodu",
                table: "Doktorlar",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Sehir",
                table: "Doktorlar",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TcKimlikNo",
                table: "Doktorlar",
                type: "nvarchar(11)",
                maxLength: 11,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Telefon",
                table: "Doktorlar",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "SeansNotuSablonlari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UzmanlikAlaniKategorisiId = table.Column<int>(type: "int", nullable: true),
                    Ad = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false),
                    GuncellenmeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    GuncelleyenKullaniciId = table.Column<int>(type: "int", nullable: true),
                    Icerik = table.Column<string>(type: "nvarchar(max)", maxLength: 8000, nullable: false),
                    OlusturanKullaniciId = table.Column<int>(type: "int", nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    VarsayilanMi = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SeansNotuSablonlari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SeansNotuSablonlari_UzmanlikAlaniKategorileri_UzmanlikAlaniKategorisiId",
                        column: x => x.UzmanlikAlaniKategorisiId,
                        principalTable: "UzmanlikAlaniKategorileri",
                        principalColumn: "Id");
                });

            migrationBuilder.UpdateData(
                table: "Kullanicilar",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "KayitTarihi", "KullaniciGuid", "ParolaHash" },
                values: new object[] { new DateTime(2025, 10, 26, 17, 7, 41, 15, DateTimeKind.Local).AddTicks(5650), new Guid("b0a305d0-6efc-43bf-8ff8-6468bba6cb77"), "$2a$11$yiNhmnbfLymsOClUPvC8l.X9NNeYtlCFBjtfTVuK7aU2zJhcpdB/6" });

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 1,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 26, 17, 7, 41, 120, DateTimeKind.Local).AddTicks(4069));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 2,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 26, 17, 7, 41, 120, DateTimeKind.Local).AddTicks(4071));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 3,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 26, 17, 7, 41, 120, DateTimeKind.Local).AddTicks(4072));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 4,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 26, 17, 7, 41, 120, DateTimeKind.Local).AddTicks(4074));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 9,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 26, 17, 7, 41, 120, DateTimeKind.Local).AddTicks(4081));

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 1,
                column: "KayitTarihi",
                value: new DateTime(2025, 10, 26, 17, 7, 41, 15, DateTimeKind.Local).AddTicks(5497));

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 2,
                column: "KayitTarihi",
                value: new DateTime(2025, 10, 26, 17, 7, 41, 15, DateTimeKind.Local).AddTicks(5515));

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 3,
                column: "KayitTarihi",
                value: new DateTime(2025, 10, 26, 17, 7, 41, 15, DateTimeKind.Local).AddTicks(5517));

            migrationBuilder.CreateIndex(
                name: "IX_SeansNotuSablonlari_UzmanlikAlaniKategorisiId",
                table: "SeansNotuSablonlari",
                column: "UzmanlikAlaniKategorisiId");
        }
    }
}
