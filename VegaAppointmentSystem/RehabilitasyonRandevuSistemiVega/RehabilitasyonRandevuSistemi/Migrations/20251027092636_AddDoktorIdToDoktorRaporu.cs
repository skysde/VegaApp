using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RehabilitasyonRandevuSistemi.Migrations
{
    /// <inheritdoc />
    public partial class AddDoktorIdToDoktorRaporu : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DoktorAdi",
                table: "DoktorRaporlari",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DoktorImzaTarihi",
                table: "DoktorRaporlari",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DoktorKurum",
                table: "DoktorRaporlari",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DoktorSicilNo",
                table: "DoktorRaporlari",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DoktorUzmanlik",
                table: "DoktorRaporlari",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Kullanicilar",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "KayitTarihi", "KullaniciGuid", "ParolaHash" },
                values: new object[] { new DateTime(2025, 10, 27, 12, 26, 34, 863, DateTimeKind.Local).AddTicks(5852), new Guid("49deaf7f-fe95-49be-a4f5-547cd8a9b264"), "$2a$11$1CyHUw2d0fT7Gg512PxpVeLYJKtdP8NjVTeRKYfd32oxuT5BbbZHi" });

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 1,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 27, 12, 26, 34, 984, DateTimeKind.Local).AddTicks(9344));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 2,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 27, 12, 26, 34, 984, DateTimeKind.Local).AddTicks(9347));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 3,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 27, 12, 26, 34, 984, DateTimeKind.Local).AddTicks(9349));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 4,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 27, 12, 26, 34, 984, DateTimeKind.Local).AddTicks(9350));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 9,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 27, 12, 26, 34, 984, DateTimeKind.Local).AddTicks(9356));

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 1,
                column: "KayitTarihi",
                value: new DateTime(2025, 10, 27, 12, 26, 34, 863, DateTimeKind.Local).AddTicks(5647));

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 2,
                column: "KayitTarihi",
                value: new DateTime(2025, 10, 27, 12, 26, 34, 863, DateTimeKind.Local).AddTicks(5669));

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 3,
                column: "KayitTarihi",
                value: new DateTime(2025, 10, 27, 12, 26, 34, 863, DateTimeKind.Local).AddTicks(5671));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DoktorAdi",
                table: "DoktorRaporlari");

            migrationBuilder.DropColumn(
                name: "DoktorImzaTarihi",
                table: "DoktorRaporlari");

            migrationBuilder.DropColumn(
                name: "DoktorKurum",
                table: "DoktorRaporlari");

            migrationBuilder.DropColumn(
                name: "DoktorSicilNo",
                table: "DoktorRaporlari");

            migrationBuilder.DropColumn(
                name: "DoktorUzmanlik",
                table: "DoktorRaporlari");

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
    }
}
