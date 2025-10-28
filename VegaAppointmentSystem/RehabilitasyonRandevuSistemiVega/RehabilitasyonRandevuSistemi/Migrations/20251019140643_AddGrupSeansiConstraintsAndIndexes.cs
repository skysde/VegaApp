using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RehabilitasyonRandevuSistemi.Migrations
{
    /// <inheritdoc />
    public partial class AddGrupSeansiConstraintsAndIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Kullanicilar",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "KayitTarihi", "KullaniciGuid", "OlusturmaTarihi", "ParolaHash" },
                values: new object[] { new DateTime(2025, 10, 19, 17, 6, 42, 268, DateTimeKind.Local).AddTicks(7501), new Guid("ac538098-941f-4a2c-be1c-2c411cd1bc10"), new DateTime(2025, 10, 19, 17, 6, 42, 378, DateTimeKind.Local).AddTicks(5590), "$2a$11$w/1FvLxOf5CUDjn14Updu.hWGo8Z/7mKjF8/.M7LuEQK5pjHYUvoW" });

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 1,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 19, 17, 6, 42, 379, DateTimeKind.Local).AddTicks(6529));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 2,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 19, 17, 6, 42, 379, DateTimeKind.Local).AddTicks(6532));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 3,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 19, 17, 6, 42, 379, DateTimeKind.Local).AddTicks(6534));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 4,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 19, 17, 6, 42, 379, DateTimeKind.Local).AddTicks(6536));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 5,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 19, 17, 6, 42, 379, DateTimeKind.Local).AddTicks(6539));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 6,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 19, 17, 6, 42, 379, DateTimeKind.Local).AddTicks(6541));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 7,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 19, 17, 6, 42, 379, DateTimeKind.Local).AddTicks(6543));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 8,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 19, 17, 6, 42, 379, DateTimeKind.Local).AddTicks(6544));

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Kullanicilar",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "KayitTarihi", "KullaniciGuid", "OlusturmaTarihi", "ParolaHash" },
                values: new object[] { new DateTime(2025, 10, 19, 15, 46, 20, 59, DateTimeKind.Local).AddTicks(2027), new Guid("3c3e530f-104e-4fce-abb9-cc5656be86f6"), new DateTime(2025, 10, 19, 15, 46, 20, 189, DateTimeKind.Local).AddTicks(8319), "$2a$11$XRyGJ4c7h6H2YXWEwNald.SBh92IX2Bomd1SKRgGMPsadR65MVJ26" });

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 1,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 19, 15, 46, 20, 191, DateTimeKind.Local).AddTicks(142));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 2,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 19, 15, 46, 20, 191, DateTimeKind.Local).AddTicks(145));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 3,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 19, 15, 46, 20, 191, DateTimeKind.Local).AddTicks(148));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 4,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 19, 15, 46, 20, 191, DateTimeKind.Local).AddTicks(149));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 5,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 19, 15, 46, 20, 191, DateTimeKind.Local).AddTicks(151));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 6,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 19, 15, 46, 20, 191, DateTimeKind.Local).AddTicks(153));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 7,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 19, 15, 46, 20, 191, DateTimeKind.Local).AddTicks(155));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 8,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 19, 15, 46, 20, 191, DateTimeKind.Local).AddTicks(157));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 9,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 19, 15, 46, 20, 191, DateTimeKind.Local).AddTicks(158));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 10,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 19, 15, 46, 20, 191, DateTimeKind.Local).AddTicks(160));

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "KayitTarihi", "OlusturmaTarihi" },
                values: new object[] { new DateTime(2025, 10, 19, 15, 46, 20, 59, DateTimeKind.Local).AddTicks(1840), new DateTime(2025, 10, 19, 15, 46, 20, 59, DateTimeKind.Local).AddTicks(1859) });

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "KayitTarihi", "OlusturmaTarihi" },
                values: new object[] { new DateTime(2025, 10, 19, 15, 46, 20, 59, DateTimeKind.Local).AddTicks(1860), new DateTime(2025, 10, 19, 15, 46, 20, 59, DateTimeKind.Local).AddTicks(1869) });

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "KayitTarihi", "OlusturmaTarihi" },
                values: new object[] { new DateTime(2025, 10, 19, 15, 46, 20, 59, DateTimeKind.Local).AddTicks(1870), new DateTime(2025, 10, 19, 15, 46, 20, 59, DateTimeKind.Local).AddTicks(1874) });
        }
    }
}
