using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RehabilitasyonRandevuSistemi.Migrations
{
    /// <inheritdoc />
    public partial class RemoveTelefonFromKullanici : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Telefon",
                table: "Kullanicilar");

            migrationBuilder.UpdateData(
                table: "Kullanicilar",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "KayitTarihi", "KullaniciGuid", "ParolaHash" },
                values: new object[] { new DateTime(2025, 10, 23, 15, 37, 50, 568, DateTimeKind.Local).AddTicks(1772), new Guid("bd6961c6-094b-455d-aada-ad856c97f8c8"), "$2a$11$KBZ5qaeU3zwtcA8alnoYueKIIEjOtfTNukRhT5EpTU9CDP6fWLsA6" });

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 1,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 23, 15, 37, 50, 732, DateTimeKind.Local).AddTicks(4358));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 2,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 23, 15, 37, 50, 732, DateTimeKind.Local).AddTicks(4363));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 3,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 23, 15, 37, 50, 732, DateTimeKind.Local).AddTicks(4365));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 4,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 23, 15, 37, 50, 732, DateTimeKind.Local).AddTicks(4366));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 9,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 23, 15, 37, 50, 732, DateTimeKind.Local).AddTicks(4368));

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 1,
                column: "KayitTarihi",
                value: new DateTime(2025, 10, 23, 15, 37, 50, 568, DateTimeKind.Local).AddTicks(1587));

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 2,
                column: "KayitTarihi",
                value: new DateTime(2025, 10, 23, 15, 37, 50, 568, DateTimeKind.Local).AddTicks(1613));

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 3,
                column: "KayitTarihi",
                value: new DateTime(2025, 10, 23, 15, 37, 50, 568, DateTimeKind.Local).AddTicks(1615));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Telefon",
                table: "Kullanicilar",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Kullanicilar",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "KayitTarihi", "KullaniciGuid", "ParolaHash", "Telefon" },
                values: new object[] { new DateTime(2025, 10, 23, 1, 31, 51, 235, DateTimeKind.Local).AddTicks(6829), new Guid("e549bdd5-01fc-4bb0-b5f2-f2d58cc59714"), "$2a$11$Drs1eDhfE09S7MktgsL/O.nFB0BIgsK576F7FSQEPTa9ytrZIUjEC", null });

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 1,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 23, 1, 31, 51, 371, DateTimeKind.Local).AddTicks(6933));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 2,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 23, 1, 31, 51, 371, DateTimeKind.Local).AddTicks(6936));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 3,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 23, 1, 31, 51, 371, DateTimeKind.Local).AddTicks(6938));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 4,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 23, 1, 31, 51, 371, DateTimeKind.Local).AddTicks(6940));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 9,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 23, 1, 31, 51, 371, DateTimeKind.Local).AddTicks(6957));

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 1,
                column: "KayitTarihi",
                value: new DateTime(2025, 10, 23, 1, 31, 51, 235, DateTimeKind.Local).AddTicks(6435));

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 2,
                column: "KayitTarihi",
                value: new DateTime(2025, 10, 23, 1, 31, 51, 235, DateTimeKind.Local).AddTicks(6471));

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 3,
                column: "KayitTarihi",
                value: new DateTime(2025, 10, 23, 1, 31, 51, 235, DateTimeKind.Local).AddTicks(6474));
        }
    }
}
