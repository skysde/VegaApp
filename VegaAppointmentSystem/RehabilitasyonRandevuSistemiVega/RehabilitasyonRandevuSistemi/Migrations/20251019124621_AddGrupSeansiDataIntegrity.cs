using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RehabilitasyonRandevuSistemi.Migrations
{
    /// <inheritdoc />
    public partial class AddGrupSeansiDataIntegrity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Kullanicilar",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "KayitTarihi", "KullaniciGuid", "OlusturmaTarihi", "ParolaHash" },
                values: new object[] { new DateTime(2025, 10, 19, 15, 43, 24, 120, DateTimeKind.Local).AddTicks(8326), new Guid("b84ec405-2ce5-444b-b9ff-7b443770b69a"), new DateTime(2025, 10, 19, 15, 43, 24, 283, DateTimeKind.Local).AddTicks(6280), "$2a$11$ewuDdb58bc1zSFa.IqwI/u/zrr6BokkcR.biB50P9gnfN/0NggrSm" });

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 1,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 19, 15, 43, 24, 284, DateTimeKind.Local).AddTicks(9965));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 2,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 19, 15, 43, 24, 284, DateTimeKind.Local).AddTicks(9968));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 3,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 19, 15, 43, 24, 284, DateTimeKind.Local).AddTicks(9971));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 4,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 19, 15, 43, 24, 284, DateTimeKind.Local).AddTicks(9973));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 5,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 19, 15, 43, 24, 284, DateTimeKind.Local).AddTicks(9976));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 6,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 19, 15, 43, 24, 284, DateTimeKind.Local).AddTicks(9978));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 7,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 19, 15, 43, 24, 284, DateTimeKind.Local).AddTicks(9980));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 8,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 19, 15, 43, 24, 284, DateTimeKind.Local).AddTicks(9982));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 9,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 19, 15, 43, 24, 284, DateTimeKind.Local).AddTicks(9985));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 10,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 19, 15, 43, 24, 284, DateTimeKind.Local).AddTicks(9987));

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "KayitTarihi", "OlusturmaTarihi" },
                values: new object[] { new DateTime(2025, 10, 19, 15, 43, 24, 120, DateTimeKind.Local).AddTicks(7802), new DateTime(2025, 10, 19, 15, 43, 24, 120, DateTimeKind.Local).AddTicks(7882) });

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "KayitTarihi", "OlusturmaTarihi" },
                values: new object[] { new DateTime(2025, 10, 19, 15, 43, 24, 120, DateTimeKind.Local).AddTicks(7884), new DateTime(2025, 10, 19, 15, 43, 24, 120, DateTimeKind.Local).AddTicks(7897) });

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "KayitTarihi", "OlusturmaTarihi" },
                values: new object[] { new DateTime(2025, 10, 19, 15, 43, 24, 120, DateTimeKind.Local).AddTicks(7898), new DateTime(2025, 10, 19, 15, 43, 24, 120, DateTimeKind.Local).AddTicks(7904) });
        }
    }
}
