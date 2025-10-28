using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RehabilitasyonRandevuSistemi.Migrations
{
    /// <inheritdoc />
    public partial class AddVarsayilanRandevuTuruColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DegerlendirmeMi",
                table: "Randevular");

            migrationBuilder.RenameColumn(
                name: "DanisanTipi",
                table: "Danisanlar",
                newName: "VarsayilanRandevuTuru");

            migrationBuilder.UpdateData(
                table: "Kullanicilar",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "KayitTarihi", "KullaniciGuid", "ParolaHash" },
                values: new object[] { new DateTime(2025, 10, 26, 17, 7, 41, 15, DateTimeKind.Local).AddTicks(5650), new Guid("b0a305d0-6efc-43bf-8ff8-6468bba6cb77"), "$2a$11$yiNhmnbfLymsOClUPvC8l.X9NNeYtlCFBjtfTVuK7aU2zJhcpdB/6" });

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 1,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 26, 17, 7, 41, 120, DateTimeKind.Local).AddTicks(4069));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 2,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 26, 17, 7, 41, 120, DateTimeKind.Local).AddTicks(4071));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 3,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 26, 17, 7, 41, 120, DateTimeKind.Local).AddTicks(4072));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 4,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 26, 17, 7, 41, 120, DateTimeKind.Local).AddTicks(4074));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Aciklama", "DegerId", "OlusturmaTarihi", "RenkTipi" },
                values: new object[] { "Değerlendirme randevusu - Turuncu (Özel)", 1, new DateTime(2025, 10, 26, 17, 7, 41, 120, DateTimeKind.Local).AddTicks(4081), "RandevuTuru" });

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 1,
                column: "KayitTarihi",
                value: new DateTime(2025, 10, 26, 17, 7, 41, 15, DateTimeKind.Local).AddTicks(5497));

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 2,
                column: "KayitTarihi",
                value: new DateTime(2025, 10, 26, 17, 7, 41, 15, DateTimeKind.Local).AddTicks(5515));

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 3,
                column: "KayitTarihi",
                value: new DateTime(2025, 10, 26, 17, 7, 41, 15, DateTimeKind.Local).AddTicks(5517));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "VarsayilanRandevuTuru",
                table: "Danisanlar",
                newName: "DanisanTipi");

            migrationBuilder.AddColumn<bool>(
                name: "DegerlendirmeMi",
                table: "Randevular",
                type: "bit",
                nullable: false,
                defaultValue: false);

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
                columns: new[] { "Aciklama", "DegerId", "OlusturmaTarihi", "RenkTipi" },
                values: new object[] { "Değerlendirme danışanı - Turuncu (Özel)", 0, new DateTime(2025, 10, 26, 14, 43, 37, 867, DateTimeKind.Local).AddTicks(1925), "DanisanTipi" });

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
    }
}
