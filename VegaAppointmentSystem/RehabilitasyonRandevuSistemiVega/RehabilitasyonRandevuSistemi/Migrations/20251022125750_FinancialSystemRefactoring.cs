using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RehabilitasyonRandevuSistemi.Migrations
{
    /// <inheritdoc />
    public partial class FinancialSystemRefactoring : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OdemeAlindi",
                table: "GrupSeansiKatilimcilar");

            migrationBuilder.DropColumn(
                name: "OdemeTarihi",
                table: "GrupSeansiKatilimcilar");

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                table: "Odemeler",
                type: "rowversion",
                rowVersion: true,
                nullable: false,
                defaultValue: new byte[0]);

            migrationBuilder.UpdateData(
                table: "Kullanicilar",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "KayitTarihi", "KullaniciGuid", "ParolaHash" },
                values: new object[] { new DateTime(2025, 10, 22, 15, 57, 48, 958, DateTimeKind.Local).AddTicks(8964), new Guid("7af7c0f5-4b92-4ad8-af8e-2cef6169faa6"), "$2a$11$hvgt9OntV6yJCEG0FA3Ik.vX1XIiOi2C8NxJBMT069l6Wq8nK5jMm" });

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 1,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 22, 15, 57, 49, 78, DateTimeKind.Local).AddTicks(748));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 2,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 22, 15, 57, 49, 78, DateTimeKind.Local).AddTicks(751));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 3,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 22, 15, 57, 49, 78, DateTimeKind.Local).AddTicks(753));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 4,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 22, 15, 57, 49, 78, DateTimeKind.Local).AddTicks(754));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 9,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 22, 15, 57, 49, 78, DateTimeKind.Local).AddTicks(759));

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 1,
                column: "KayitTarihi",
                value: new DateTime(2025, 10, 22, 15, 57, 48, 958, DateTimeKind.Local).AddTicks(8763));

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 2,
                column: "KayitTarihi",
                value: new DateTime(2025, 10, 22, 15, 57, 48, 958, DateTimeKind.Local).AddTicks(8781));

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 3,
                column: "KayitTarihi",
                value: new DateTime(2025, 10, 22, 15, 57, 48, 958, DateTimeKind.Local).AddTicks(8784));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RowVersion",
                table: "Odemeler");

            migrationBuilder.AddColumn<bool>(
                name: "OdemeAlindi",
                table: "GrupSeansiKatilimcilar",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "OdemeTarihi",
                table: "GrupSeansiKatilimcilar",
                type: "datetime2",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Kullanicilar",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "KayitTarihi", "KullaniciGuid", "ParolaHash" },
                values: new object[] { new DateTime(2025, 10, 21, 23, 51, 5, 201, DateTimeKind.Local).AddTicks(6482), new Guid("979f799e-4675-4d52-ac39-a43b254dd3f5"), "$2a$11$XNSRUXqDZJwz2dsPSuhSHuyhAZaBiv9B5MNr1OjuJyIixjx6OJT7u" });

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 1,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 21, 23, 51, 5, 360, DateTimeKind.Local).AddTicks(987));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 2,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 21, 23, 51, 5, 360, DateTimeKind.Local).AddTicks(991));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 3,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 21, 23, 51, 5, 360, DateTimeKind.Local).AddTicks(993));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 4,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 21, 23, 51, 5, 360, DateTimeKind.Local).AddTicks(995));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 9,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 21, 23, 51, 5, 360, DateTimeKind.Local).AddTicks(996));

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 1,
                column: "KayitTarihi",
                value: new DateTime(2025, 10, 21, 23, 51, 5, 201, DateTimeKind.Local).AddTicks(6252));

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 2,
                column: "KayitTarihi",
                value: new DateTime(2025, 10, 21, 23, 51, 5, 201, DateTimeKind.Local).AddTicks(6273));

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 3,
                column: "KayitTarihi",
                value: new DateTime(2025, 10, 21, 23, 51, 5, 201, DateTimeKind.Local).AddTicks(6274));
        }
    }
}
