using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RehabilitasyonRandevuSistemi.Migrations
{
    /// <inheritdoc />
    public partial class DuyuMotorTestEklendi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DuyuMotorTestResults",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DanisanId = table.Column<int>(type: "int", nullable: false),
                    TerapistId = table.Column<int>(type: "int", nullable: false),
                    TestTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CocukAdi = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Cinsiyet = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DogumTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AnketiUygulayan = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    RegulasyonPuan = table.Column<int>(type: "int", nullable: false),
                    DokunmaPuan = table.Column<int>(type: "int", nullable: false),
                    HareketHiporeaktifPuan = table.Column<int>(type: "int", nullable: false),
                    HareketHiperreaktifPuan = table.Column<int>(type: "int", nullable: false),
                    DuygusalOlgunlukPuan = table.Column<int>(type: "int", nullable: false),
                    MotorOlgunlukPuan = table.Column<int>(type: "int", nullable: false),
                    RegulasyonNorm = table.Column<int>(type: "int", nullable: false),
                    DokunmaNorm = table.Column<int>(type: "int", nullable: false),
                    HareketHiporeaktifNorm = table.Column<int>(type: "int", nullable: false),
                    HareketHiperreaktifNorm = table.Column<int>(type: "int", nullable: false),
                    DuygusalOlgunlukNorm = table.Column<int>(type: "int", nullable: false),
                    MotorOlgunlukNorm = table.Column<int>(type: "int", nullable: false),
                    GenelRiskSeviyesi = table.Column<int>(type: "int", nullable: false),
                    RiskAciklamasi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TerapistNotlari = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    Oneriler = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    GenelDegerlendirme = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    OlusturulmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellenmeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DuyuMotorTestResults", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DuyuMotorTestResults_Danisanlar_DanisanId",
                        column: x => x.DanisanId,
                        principalTable: "Danisanlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DuyuMotorTestResults_Terapistler_TerapistId",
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
                name: "IX_DuyuMotorTestResults_DanisanId",
                table: "DuyuMotorTestResults",
                column: "DanisanId");

            migrationBuilder.CreateIndex(
                name: "IX_DuyuMotorTestResults_TerapistId",
                table: "DuyuMotorTestResults",
                column: "TerapistId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DuyuMotorTestResults");

            migrationBuilder.UpdateData(
                table: "Kullanicilar",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "KayitTarihi", "KullaniciGuid", "ParolaHash" },
                values: new object[] { new DateTime(2025, 10, 26, 1, 34, 52, 325, DateTimeKind.Local).AddTicks(4358), new Guid("2aa2d736-d6cd-4da3-9281-26f12b67b73b"), "$2a$11$nT04YQEJKK4VuKFCX4aQNOvzwkahhlrTxhsbM2tv28PpTq9DplRTm" });

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 1,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 26, 1, 34, 52, 432, DateTimeKind.Local).AddTicks(8292));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 2,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 26, 1, 34, 52, 432, DateTimeKind.Local).AddTicks(8294));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 3,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 26, 1, 34, 52, 432, DateTimeKind.Local).AddTicks(8296));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 4,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 26, 1, 34, 52, 432, DateTimeKind.Local).AddTicks(8298));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 9,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 26, 1, 34, 52, 432, DateTimeKind.Local).AddTicks(8303));

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 1,
                column: "KayitTarihi",
                value: new DateTime(2025, 10, 26, 1, 34, 52, 325, DateTimeKind.Local).AddTicks(4071));

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 2,
                column: "KayitTarihi",
                value: new DateTime(2025, 10, 26, 1, 34, 52, 325, DateTimeKind.Local).AddTicks(4114));

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 3,
                column: "KayitTarihi",
                value: new DateTime(2025, 10, 26, 1, 34, 52, 325, DateTimeKind.Local).AddTicks(4116));
        }
    }
}
