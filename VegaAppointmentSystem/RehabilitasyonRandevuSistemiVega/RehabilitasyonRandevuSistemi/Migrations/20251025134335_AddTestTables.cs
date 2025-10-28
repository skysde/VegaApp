using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RehabilitasyonRandevuSistemi.Migrations
{
    /// <inheritdoc />
    public partial class AddTestTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Kullanicilar_Eposta",
                table: "Kullanicilar");

            migrationBuilder.DropColumn(
                name: "Eposta",
                table: "Kullanicilar");

            migrationBuilder.CreateTable(
                name: "Tests",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TestAdi = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    TestKodu = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Aciklama = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Aktif = table.Column<bool>(type: "bit", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tests", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TestSonuclari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DanisanId = table.Column<int>(type: "int", nullable: false),
                    TestId = table.Column<int>(type: "int", nullable: false),
                    TestTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TestAdi = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    SonucJson = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TestSonuclari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TestSonuclari_Danisanlar_DanisanId",
                        column: x => x.DanisanId,
                        principalTable: "Danisanlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TestSonuclari_Tests_TestId",
                        column: x => x.TestId,
                        principalTable: "Tests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "Kullanicilar",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "KayitTarihi", "KullaniciGuid", "ParolaHash" },
                values: new object[] { new DateTime(2025, 10, 25, 16, 43, 34, 381, DateTimeKind.Local).AddTicks(5469), new Guid("07cd31fc-8465-454d-bd50-d979035b67d6"), "$2a$11$iQav9cUvyowf7foOb9apoec.xf.ZyFDVEm5OxzPGfYnsLgDSwdj5O" });

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 1,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 25, 16, 43, 34, 491, DateTimeKind.Local).AddTicks(4707));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 2,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 25, 16, 43, 34, 491, DateTimeKind.Local).AddTicks(4709));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 3,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 25, 16, 43, 34, 491, DateTimeKind.Local).AddTicks(4711));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 4,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 25, 16, 43, 34, 491, DateTimeKind.Local).AddTicks(4712));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 9,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 25, 16, 43, 34, 491, DateTimeKind.Local).AddTicks(4718));

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 1,
                column: "KayitTarihi",
                value: new DateTime(2025, 10, 25, 16, 43, 34, 381, DateTimeKind.Local).AddTicks(5185));

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 2,
                column: "KayitTarihi",
                value: new DateTime(2025, 10, 25, 16, 43, 34, 381, DateTimeKind.Local).AddTicks(5235));

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 3,
                column: "KayitTarihi",
                value: new DateTime(2025, 10, 25, 16, 43, 34, 381, DateTimeKind.Local).AddTicks(5237));

            migrationBuilder.CreateIndex(
                name: "IX_TestSonuclari_DanisanId",
                table: "TestSonuclari",
                column: "DanisanId");

            migrationBuilder.CreateIndex(
                name: "IX_TestSonuclari_TestId",
                table: "TestSonuclari",
                column: "TestId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TestSonuclari");

            migrationBuilder.DropTable(
                name: "Tests");

            migrationBuilder.AddColumn<string>(
                name: "Eposta",
                table: "Kullanicilar",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Kullanicilar",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Eposta", "KayitTarihi", "KullaniciGuid", "ParolaHash" },
                values: new object[] { null, new DateTime(2025, 10, 23, 15, 37, 50, 568, DateTimeKind.Local).AddTicks(1772), new Guid("bd6961c6-094b-455d-aada-ad856c97f8c8"), "$2a$11$KBZ5qaeU3zwtcA8alnoYueKIIEjOtfTNukRhT5EpTU9CDP6fWLsA6" });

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

            migrationBuilder.CreateIndex(
                name: "IX_Kullanicilar_Eposta",
                table: "Kullanicilar",
                column: "Eposta");
        }
    }
}
