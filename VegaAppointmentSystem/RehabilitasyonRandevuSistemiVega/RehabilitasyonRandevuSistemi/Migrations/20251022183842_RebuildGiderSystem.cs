using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RehabilitasyonRandevuSistemi.Migrations
{
    /// <inheritdoc />
    public partial class RebuildGiderSystem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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

            migrationBuilder.CreateIndex(
                name: "IX_Giderler_GuncelleyenKullaniciId",
                table: "Giderler",
                column: "GuncelleyenKullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_Giderler_OlusturanKullaniciId",
                table: "Giderler",
                column: "OlusturanKullaniciId");

            migrationBuilder.AddForeignKey(
                name: "FK_Giderler_Kullanicilar_GuncelleyenKullaniciId",
                table: "Giderler",
                column: "GuncelleyenKullaniciId",
                principalTable: "Kullanicilar",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Giderler_Kullanicilar_OlusturanKullaniciId",
                table: "Giderler",
                column: "OlusturanKullaniciId",
                principalTable: "Kullanicilar",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Giderler_Kullanicilar_GuncelleyenKullaniciId",
                table: "Giderler");

            migrationBuilder.DropForeignKey(
                name: "FK_Giderler_Kullanicilar_OlusturanKullaniciId",
                table: "Giderler");

            migrationBuilder.DropIndex(
                name: "IX_Giderler_GuncelleyenKullaniciId",
                table: "Giderler");

            migrationBuilder.DropIndex(
                name: "IX_Giderler_OlusturanKullaniciId",
                table: "Giderler");

            migrationBuilder.UpdateData(
                table: "Kullanicilar",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "KayitTarihi", "KullaniciGuid", "ParolaHash" },
                values: new object[] { new DateTime(2025, 10, 22, 21, 32, 20, 892, DateTimeKind.Local).AddTicks(2318), new Guid("da5858e5-7e38-4fee-9224-c76062d2c567"), "$2a$11$7bf6qaXqXAQdsWSAvsyE6uGwFiaFaDW/tuXq4shseHgZDdWByjcVO" });

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 1,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 22, 21, 32, 21, 4, DateTimeKind.Local).AddTicks(9610));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 2,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 22, 21, 32, 21, 4, DateTimeKind.Local).AddTicks(9612));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 3,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 22, 21, 32, 21, 4, DateTimeKind.Local).AddTicks(9614));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 4,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 22, 21, 32, 21, 4, DateTimeKind.Local).AddTicks(9616));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 9,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 22, 21, 32, 21, 4, DateTimeKind.Local).AddTicks(9622));

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 1,
                column: "KayitTarihi",
                value: new DateTime(2025, 10, 22, 21, 32, 20, 892, DateTimeKind.Local).AddTicks(2200));

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 2,
                column: "KayitTarihi",
                value: new DateTime(2025, 10, 22, 21, 32, 20, 892, DateTimeKind.Local).AddTicks(2217));

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 3,
                column: "KayitTarihi",
                value: new DateTime(2025, 10, 22, 21, 32, 20, 892, DateTimeKind.Local).AddTicks(2219));
        }
    }
}
