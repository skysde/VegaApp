using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RehabilitasyonRandevuSistemi.Migrations
{
    /// <inheritdoc />
    public partial class AddRandevuTuruFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "DegerlendirmeMi",
                table: "Randevular",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "RandevuTuru",
                table: "Randevular",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "Kullanicilar",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "KayitTarihi", "KullaniciGuid", "ParolaHash" },
                values: new object[] { new DateTime(2025, 10, 23, 1, 31, 51, 235, DateTimeKind.Local).AddTicks(6829), new Guid("e549bdd5-01fc-4bb0-b5f2-f2d58cc59714"), "$2a$11$Drs1eDhfE09S7MktgsL/O.nFB0BIgsK576F7FSQEPTa9ytrZIUjEC" });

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DegerlendirmeMi",
                table: "Randevular");

            migrationBuilder.DropColumn(
                name: "RandevuTuru",
                table: "Randevular");

            migrationBuilder.UpdateData(
                table: "Kullanicilar",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "KayitTarihi", "KullaniciGuid", "ParolaHash" },
                values: new object[] { new DateTime(2025, 10, 22, 23, 17, 47, 267, DateTimeKind.Local).AddTicks(6404), new Guid("3b6c78a1-6be6-4f63-a225-9e3221cb6d1d"), "$2a$11$9kokc7V5./t3kUUEf3QrX.ERhYke3Xk9jlnmFfsQSDJzI5R/BHvf." });

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 1,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 22, 23, 17, 47, 379, DateTimeKind.Local).AddTicks(9651));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 2,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 22, 23, 17, 47, 379, DateTimeKind.Local).AddTicks(9654));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 3,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 22, 23, 17, 47, 379, DateTimeKind.Local).AddTicks(9656));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 4,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 22, 23, 17, 47, 379, DateTimeKind.Local).AddTicks(9657));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 9,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 22, 23, 17, 47, 379, DateTimeKind.Local).AddTicks(9665));

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 1,
                column: "KayitTarihi",
                value: new DateTime(2025, 10, 22, 23, 17, 47, 267, DateTimeKind.Local).AddTicks(5855));

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 2,
                column: "KayitTarihi",
                value: new DateTime(2025, 10, 22, 23, 17, 47, 267, DateTimeKind.Local).AddTicks(5932));

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 3,
                column: "KayitTarihi",
                value: new DateTime(2025, 10, 22, 23, 17, 47, 267, DateTimeKind.Local).AddTicks(5935));
        }
    }
}
