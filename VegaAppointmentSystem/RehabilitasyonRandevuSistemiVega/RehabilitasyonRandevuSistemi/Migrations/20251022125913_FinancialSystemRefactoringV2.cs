using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RehabilitasyonRandevuSistemi.Migrations
{
    /// <inheritdoc />
    public partial class FinancialSystemRefactoringV2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Kullanicilar",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "KayitTarihi", "KullaniciGuid", "ParolaHash" },
                values: new object[] { new DateTime(2025, 10, 22, 15, 59, 12, 586, DateTimeKind.Local).AddTicks(3238), new Guid("c9775e95-85dc-44e0-a661-21099d128312"), "$2a$11$Z8HaT.Pu5MQDqgZmRmvYXOx0MVRxhBJ02eYsJKJQ25xg93cbHWKXe" });

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 1,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 22, 15, 59, 12, 699, DateTimeKind.Local).AddTicks(9811));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 2,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 22, 15, 59, 12, 699, DateTimeKind.Local).AddTicks(9813));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 3,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 22, 15, 59, 12, 699, DateTimeKind.Local).AddTicks(9815));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 4,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 22, 15, 59, 12, 699, DateTimeKind.Local).AddTicks(9817));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 9,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 22, 15, 59, 12, 699, DateTimeKind.Local).AddTicks(9821));

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 1,
                column: "KayitTarihi",
                value: new DateTime(2025, 10, 22, 15, 59, 12, 586, DateTimeKind.Local).AddTicks(3061));

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 2,
                column: "KayitTarihi",
                value: new DateTime(2025, 10, 22, 15, 59, 12, 586, DateTimeKind.Local).AddTicks(3082));

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 3,
                column: "KayitTarihi",
                value: new DateTime(2025, 10, 22, 15, 59, 12, 586, DateTimeKind.Local).AddTicks(3084));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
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
    }
}
