using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RehabilitasyonRandevuSistemi.Migrations
{
    /// <inheritdoc />
    public partial class AddOnKayitNotuFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "OnKayitNotu",
                table: "Randevular",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "OnKayitNotuOlusturanKullaniciId",
                table: "Randevular",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "OnKayitNotuTarihi",
                table: "Randevular",
                type: "datetime2",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "SeansNotuSablonlari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ad = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Icerik = table.Column<string>(type: "nvarchar(max)", maxLength: 8000, nullable: false),
                    UzmanlikAlaniKategorisiId = table.Column<int>(type: "int", nullable: true),
                    VarsayilanMi = table.Column<bool>(type: "bit", nullable: false),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false),
                    OlusturanKullaniciId = table.Column<int>(type: "int", nullable: true),
                    GuncelleyenKullaniciId = table.Column<int>(type: "int", nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellenmeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SeansNotuSablonlari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SeansNotuSablonlari_UzmanlikAlaniKategorileri_UzmanlikAlaniKategorisiId",
                        column: x => x.UzmanlikAlaniKategorisiId,
                        principalTable: "UzmanlikAlaniKategorileri",
                        principalColumn: "Id");
                });

            migrationBuilder.UpdateData(
                table: "Kullanicilar",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "KayitTarihi", "KullaniciGuid", "ParolaHash" },
                values: new object[] { new DateTime(2025, 10, 21, 9, 33, 47, 247, DateTimeKind.Local).AddTicks(703), new Guid("f7c0a599-0dd3-4574-bd7e-a50311aab0d8"), "$2a$11$RLt5i/2XN91xTfXNKWxHCuV4BxCQ/Z9Pnu9qU0GcN7hsHltndaQjO" });

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 1,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 21, 9, 33, 47, 412, DateTimeKind.Local).AddTicks(2371));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 2,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 21, 9, 33, 47, 412, DateTimeKind.Local).AddTicks(2374));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 3,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 21, 9, 33, 47, 412, DateTimeKind.Local).AddTicks(2376));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 4,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 21, 9, 33, 47, 412, DateTimeKind.Local).AddTicks(2409));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 9,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 21, 9, 33, 47, 412, DateTimeKind.Local).AddTicks(2411));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 10,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 21, 9, 33, 47, 412, DateTimeKind.Local).AddTicks(2412));

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 1,
                column: "KayitTarihi",
                value: new DateTime(2025, 10, 21, 9, 33, 47, 247, DateTimeKind.Local).AddTicks(494));

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 2,
                column: "KayitTarihi",
                value: new DateTime(2025, 10, 21, 9, 33, 47, 247, DateTimeKind.Local).AddTicks(517));

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 3,
                column: "KayitTarihi",
                value: new DateTime(2025, 10, 21, 9, 33, 47, 247, DateTimeKind.Local).AddTicks(519));

            migrationBuilder.CreateIndex(
                name: "IX_SeansNotuSablonlari_UzmanlikAlaniKategorisiId",
                table: "SeansNotuSablonlari",
                column: "UzmanlikAlaniKategorisiId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SeansNotuSablonlari");

            migrationBuilder.DropColumn(
                name: "OnKayitNotu",
                table: "Randevular");

            migrationBuilder.DropColumn(
                name: "OnKayitNotuOlusturanKullaniciId",
                table: "Randevular");

            migrationBuilder.DropColumn(
                name: "OnKayitNotuTarihi",
                table: "Randevular");

            migrationBuilder.UpdateData(
                table: "Kullanicilar",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "KayitTarihi", "KullaniciGuid", "ParolaHash" },
                values: new object[] { new DateTime(2025, 10, 20, 14, 13, 14, 684, DateTimeKind.Local).AddTicks(244), new Guid("6c7524cb-b03f-490d-a135-477ea411476f"), "$2a$11$U.ojdZ1uwR1kfldh0i3YIOMVZXQq4VPhJ3V2BZikuOH7fKF5cBlCW" });

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 1,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 20, 14, 13, 14, 790, DateTimeKind.Local).AddTicks(2944));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 2,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 20, 14, 13, 14, 790, DateTimeKind.Local).AddTicks(2946));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 3,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 20, 14, 13, 14, 790, DateTimeKind.Local).AddTicks(2948));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 4,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 20, 14, 13, 14, 790, DateTimeKind.Local).AddTicks(2959));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 9,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 20, 14, 13, 14, 790, DateTimeKind.Local).AddTicks(2965));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 10,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 20, 14, 13, 14, 790, DateTimeKind.Local).AddTicks(2976));

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 1,
                column: "KayitTarihi",
                value: new DateTime(2025, 10, 20, 14, 13, 14, 683, DateTimeKind.Local).AddTicks(9934));

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 2,
                column: "KayitTarihi",
                value: new DateTime(2025, 10, 20, 14, 13, 14, 683, DateTimeKind.Local).AddTicks(9982));

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 3,
                column: "KayitTarihi",
                value: new DateTime(2025, 10, 20, 14, 13, 14, 683, DateTimeKind.Local).AddTicks(9984));
        }
    }
}
