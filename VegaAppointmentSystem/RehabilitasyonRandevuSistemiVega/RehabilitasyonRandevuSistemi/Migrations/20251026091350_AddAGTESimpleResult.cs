using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RehabilitasyonRandevuSistemi.Migrations
{
    /// <inheritdoc />
    public partial class AddAGTESimpleResult : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AGTEResults");

            migrationBuilder.CreateTable(
                name: "AGTESimpleResults",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DanisanId = table.Column<int>(type: "int", nullable: false),
                    TerapistId = table.Column<int>(type: "int", nullable: false),
                    TestTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    YasAy = table.Column<int>(type: "int", nullable: false),
                    Notlar = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    Degerlendirmeler = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    CizimVerisi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OlusturulmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellenmeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AGTESimpleResults", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AGTESimpleResults_Danisanlar_DanisanId",
                        column: x => x.DanisanId,
                        principalTable: "Danisanlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AGTESimpleResults_Terapistler_TerapistId",
                        column: x => x.TerapistId,
                        principalTable: "Terapistler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "Kullanicilar",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "KayitTarihi", "KullaniciGuid", "ParolaHash" },
                values: new object[] { new DateTime(2025, 10, 26, 12, 13, 48, 568, DateTimeKind.Local).AddTicks(3823), new Guid("5406f417-37ae-4d74-90ad-7788fe9a9abf"), "$2a$11$yWJSi0Gmv8BQgJG4AIHWseek2QJl5qWGR9p3Wh5GWBu4.tvYFvkyK" });

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 1,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 26, 12, 13, 48, 708, DateTimeKind.Local).AddTicks(3756));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 2,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 26, 12, 13, 48, 708, DateTimeKind.Local).AddTicks(3759));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 3,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 26, 12, 13, 48, 708, DateTimeKind.Local).AddTicks(3762));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 4,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 26, 12, 13, 48, 708, DateTimeKind.Local).AddTicks(3764));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 9,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 26, 12, 13, 48, 708, DateTimeKind.Local).AddTicks(3772));

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 1,
                column: "KayitTarihi",
                value: new DateTime(2025, 10, 26, 12, 13, 48, 568, DateTimeKind.Local).AddTicks(3631));

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 2,
                column: "KayitTarihi",
                value: new DateTime(2025, 10, 26, 12, 13, 48, 568, DateTimeKind.Local).AddTicks(3669));

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 3,
                column: "KayitTarihi",
                value: new DateTime(2025, 10, 26, 12, 13, 48, 568, DateTimeKind.Local).AddTicks(3672));

            migrationBuilder.CreateIndex(
                name: "IX_AGTESimpleResults_DanisanId",
                table: "AGTESimpleResults",
                column: "DanisanId");

            migrationBuilder.CreateIndex(
                name: "IX_AGTESimpleResults_TerapistId",
                table: "AGTESimpleResults",
                column: "TerapistId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AGTESimpleResults");

            migrationBuilder.CreateTable(
                name: "AGTEResults",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DanisanId = table.Column<int>(type: "int", nullable: false),
                    TerapistId = table.Column<int>(type: "int", nullable: false),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false),
                    DilBilisselNorm = table.Column<int>(type: "int", nullable: false),
                    DilBilisselPuan = table.Column<int>(type: "int", nullable: false),
                    GenelDegerlendirme = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    GenelGelisimNorm = table.Column<int>(type: "int", nullable: false),
                    GenelGelisimPuan = table.Column<int>(type: "int", nullable: false),
                    GenelRiskSeviyesi = table.Column<int>(type: "int", nullable: false),
                    GrafikCizimVerisi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GuncellenmeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    InceMotorNorm = table.Column<int>(type: "int", nullable: false),
                    InceMotorPuan = table.Column<int>(type: "int", nullable: false),
                    KabaMotorNorm = table.Column<int>(type: "int", nullable: false),
                    KabaMotorPuan = table.Column<int>(type: "int", nullable: false),
                    OlusturulmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Oneriler = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    RiskAciklamasi = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    SosyalBeceriNorm = table.Column<int>(type: "int", nullable: false),
                    SosyalBeceriPuan = table.Column<int>(type: "int", nullable: false),
                    TerapistNotlari = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    TestTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    YasAy = table.Column<int>(type: "int", nullable: false),
                    YasGun = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AGTEResults", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AGTEResults_Danisanlar_DanisanId",
                        column: x => x.DanisanId,
                        principalTable: "Danisanlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AGTEResults_Terapistler_TerapistId",
                        column: x => x.TerapistId,
                        principalTable: "Terapistler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "Kullanicilar",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "KayitTarihi", "KullaniciGuid", "ParolaHash" },
                values: new object[] { new DateTime(2025, 10, 26, 2, 20, 26, 336, DateTimeKind.Local).AddTicks(2217), new Guid("141ab545-c441-4587-9adb-e3ee4ede89b3"), "$2a$11$k.pnZPSdvO2JHQhHGik/eOfU6pq0cFoy.2htKDk81TwWxYQN2v192" });

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 1,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 26, 2, 20, 26, 467, DateTimeKind.Local).AddTicks(9426));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 2,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 26, 2, 20, 26, 467, DateTimeKind.Local).AddTicks(9430));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 3,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 26, 2, 20, 26, 467, DateTimeKind.Local).AddTicks(9432));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 4,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 26, 2, 20, 26, 467, DateTimeKind.Local).AddTicks(9435));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 9,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 26, 2, 20, 26, 467, DateTimeKind.Local).AddTicks(9448));

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 1,
                column: "KayitTarihi",
                value: new DateTime(2025, 10, 26, 2, 20, 26, 336, DateTimeKind.Local).AddTicks(1977));

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 2,
                column: "KayitTarihi",
                value: new DateTime(2025, 10, 26, 2, 20, 26, 336, DateTimeKind.Local).AddTicks(2000));

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 3,
                column: "KayitTarihi",
                value: new DateTime(2025, 10, 26, 2, 20, 26, 336, DateTimeKind.Local).AddTicks(2002));

            migrationBuilder.CreateIndex(
                name: "IX_AGTEResults_DanisanId",
                table: "AGTEResults",
                column: "DanisanId");

            migrationBuilder.CreateIndex(
                name: "IX_AGTEResults_TerapistId",
                table: "AGTEResults",
                column: "TerapistId");
        }
    }
}
