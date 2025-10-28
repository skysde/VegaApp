using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RehabilitasyonRandevuSistemi.Migrations
{
    /// <inheritdoc />
    public partial class RemoveGelisimPuaniProperties : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BilisselGelisimPuani",
                table: "DanisanGelisimRaporlari");

            migrationBuilder.DropColumn(
                name: "DilGelisimPuani",
                table: "DanisanGelisimRaporlari");

            migrationBuilder.DropColumn(
                name: "GenelGelisimPuani",
                table: "DanisanGelisimRaporlari");

            migrationBuilder.DropColumn(
                name: "MotorGelisimPuani",
                table: "DanisanGelisimRaporlari");

            migrationBuilder.DropColumn(
                name: "SosyalGelisimPuani",
                table: "DanisanGelisimRaporlari");

            migrationBuilder.AddColumn<string>(
                name: "EkDosyalar",
                table: "DanisanGelisimRaporlari",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EkDosyalar",
                table: "DanisanGelisimRaporlari");

            migrationBuilder.AddColumn<int>(
                name: "BilisselGelisimPuani",
                table: "DanisanGelisimRaporlari",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DilGelisimPuani",
                table: "DanisanGelisimRaporlari",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "GenelGelisimPuani",
                table: "DanisanGelisimRaporlari",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MotorGelisimPuani",
                table: "DanisanGelisimRaporlari",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SosyalGelisimPuani",
                table: "DanisanGelisimRaporlari",
                type: "int",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Kullanicilar",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "KayitTarihi", "KullaniciGuid", "ParolaHash" },
                values: new object[] { new DateTime(2025, 10, 22, 21, 38, 41, 524, DateTimeKind.Local).AddTicks(4978), new Guid("cf0e0b99-4587-477b-abb8-debb413c16dd"), "$2a$11$TQvLfmdBqE/lPR0ilVfczOmWnZONMAxkgzx48sa9WECtK3oybXxau" });

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 1,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 22, 21, 38, 41, 640, DateTimeKind.Local).AddTicks(6179));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 2,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 22, 21, 38, 41, 640, DateTimeKind.Local).AddTicks(6182));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 3,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 22, 21, 38, 41, 640, DateTimeKind.Local).AddTicks(6184));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 4,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 22, 21, 38, 41, 640, DateTimeKind.Local).AddTicks(6186));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 9,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 22, 21, 38, 41, 640, DateTimeKind.Local).AddTicks(6194));

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 1,
                column: "KayitTarihi",
                value: new DateTime(2025, 10, 22, 21, 38, 41, 524, DateTimeKind.Local).AddTicks(4722));

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 2,
                column: "KayitTarihi",
                value: new DateTime(2025, 10, 22, 21, 38, 41, 524, DateTimeKind.Local).AddTicks(4744));

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 3,
                column: "KayitTarihi",
                value: new DateTime(2025, 10, 22, 21, 38, 41, 524, DateTimeKind.Local).AddTicks(4785));
        }
    }
}
