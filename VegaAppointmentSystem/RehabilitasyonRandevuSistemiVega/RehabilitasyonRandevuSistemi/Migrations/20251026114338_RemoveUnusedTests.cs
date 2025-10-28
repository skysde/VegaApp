using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RehabilitasyonRandevuSistemi.Migrations
{
    /// <inheritdoc />
    public partial class RemoveUnusedTests : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Kullanicilar",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "KayitTarihi", "KullaniciGuid", "ParolaHash" },
                values: new object[] { new DateTime(2025, 10, 26, 14, 43, 37, 761, DateTimeKind.Local).AddTicks(9299), new Guid("1ac6b193-0f7b-43b1-856f-8f3a99dea3ae"), "$2a$11$QE1AqbX45Oq2/DU1WIySoO41Zcf.2/E2UVHfxshOuSPOdlLjR9E/C" });

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 1,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 26, 14, 43, 37, 867, DateTimeKind.Local).AddTicks(1903));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 2,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 26, 14, 43, 37, 867, DateTimeKind.Local).AddTicks(1905));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 3,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 26, 14, 43, 37, 867, DateTimeKind.Local).AddTicks(1907));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 4,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 26, 14, 43, 37, 867, DateTimeKind.Local).AddTicks(1909));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 9,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 26, 14, 43, 37, 867, DateTimeKind.Local).AddTicks(1925));

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 1,
                column: "KayitTarihi",
                value: new DateTime(2025, 10, 26, 14, 43, 37, 761, DateTimeKind.Local).AddTicks(9150));

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 2,
                column: "KayitTarihi",
                value: new DateTime(2025, 10, 26, 14, 43, 37, 761, DateTimeKind.Local).AddTicks(9175));

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 3,
                column: "KayitTarihi",
                value: new DateTime(2025, 10, 26, 14, 43, 37, 761, DateTimeKind.Local).AddTicks(9176));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Kullanicilar",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "KayitTarihi", "KullaniciGuid", "ParolaHash" },
                values: new object[] { new DateTime(2025, 10, 26, 14, 39, 58, 295, DateTimeKind.Local).AddTicks(9975), new Guid("88e01a8e-ee74-4a32-82e2-df4a2070751c"), "$2a$11$pqIqzGvSB9yIh/mjKA41LOvJajZhcidH3CHYm4f01IHj7l3U/0aOm" });

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 1,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 26, 14, 39, 58, 401, DateTimeKind.Local).AddTicks(2052));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 2,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 26, 14, 39, 58, 401, DateTimeKind.Local).AddTicks(2055));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 3,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 26, 14, 39, 58, 401, DateTimeKind.Local).AddTicks(2056));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 4,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 26, 14, 39, 58, 401, DateTimeKind.Local).AddTicks(2058));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 9,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 26, 14, 39, 58, 401, DateTimeKind.Local).AddTicks(2074));

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 1,
                column: "KayitTarihi",
                value: new DateTime(2025, 10, 26, 14, 39, 58, 295, DateTimeKind.Local).AddTicks(9776));

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 2,
                column: "KayitTarihi",
                value: new DateTime(2025, 10, 26, 14, 39, 58, 295, DateTimeKind.Local).AddTicks(9817));

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 3,
                column: "KayitTarihi",
                value: new DateTime(2025, 10, 26, 14, 39, 58, 295, DateTimeKind.Local).AddTicks(9819));
        }
    }
}
