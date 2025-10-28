using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RehabilitasyonRandevuSistemi.Migrations
{
    /// <inheritdoc />
    public partial class AddAGTE : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AGTEResults",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DanisanId = table.Column<int>(type: "int", nullable: false),
                    TerapistId = table.Column<int>(type: "int", nullable: false),
                    TestTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    YasAy = table.Column<int>(type: "int", nullable: false),
                    YasGun = table.Column<int>(type: "int", nullable: false),
                    GenelGelisimPuan = table.Column<int>(type: "int", nullable: false),
                    DilBilisselPuan = table.Column<int>(type: "int", nullable: false),
                    InceMotorPuan = table.Column<int>(type: "int", nullable: false),
                    KabaMotorPuan = table.Column<int>(type: "int", nullable: false),
                    SosyalBeceriPuan = table.Column<int>(type: "int", nullable: false),
                    GenelGelisimNorm = table.Column<int>(type: "int", nullable: false),
                    DilBilisselNorm = table.Column<int>(type: "int", nullable: false),
                    InceMotorNorm = table.Column<int>(type: "int", nullable: false),
                    KabaMotorNorm = table.Column<int>(type: "int", nullable: false),
                    SosyalBeceriNorm = table.Column<int>(type: "int", nullable: false),
                    GenelRiskSeviyesi = table.Column<int>(type: "int", nullable: false),
                    RiskAciklamasi = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    TerapistNotlari = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    Oneriler = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    GenelDegerlendirme = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    GrafikCizimVerisi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OlusturulmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellenmeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false)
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

            migrationBuilder.CreateIndex(
                name: "IX_Randevular_OnKayitNotuOlusturanKullaniciId",
                table: "Randevular",
                column: "OnKayitNotuOlusturanKullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_AGTEResults_DanisanId",
                table: "AGTEResults",
                column: "DanisanId");

            migrationBuilder.CreateIndex(
                name: "IX_AGTEResults_TerapistId",
                table: "AGTEResults",
                column: "TerapistId");

            migrationBuilder.AddForeignKey(
                name: "FK_Randevular_Kullanicilar_OnKayitNotuOlusturanKullaniciId",
                table: "Randevular",
                column: "OnKayitNotuOlusturanKullaniciId",
                principalTable: "Kullanicilar",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Randevular_Kullanicilar_OnKayitNotuOlusturanKullaniciId",
                table: "Randevular");

            migrationBuilder.DropTable(
                name: "AGTEResults");

            migrationBuilder.DropIndex(
                name: "IX_Randevular_OnKayitNotuOlusturanKullaniciId",
                table: "Randevular");

            migrationBuilder.UpdateData(
                table: "Kullanicilar",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "KayitTarihi", "KullaniciGuid", "ParolaHash" },
                values: new object[] { new DateTime(2025, 10, 25, 22, 47, 56, 753, DateTimeKind.Local).AddTicks(1258), new Guid("a09ff440-1ebd-42dc-a393-d0c69e38b0d6"), "$2a$11$aX7GuGVnTEiyG7j9LWOtu.YtZLiy5FSwi7ABBtud21/mc2vg/OS7W" });

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 1,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 25, 22, 47, 56, 858, DateTimeKind.Local).AddTicks(4684));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 2,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 25, 22, 47, 56, 858, DateTimeKind.Local).AddTicks(4687));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 3,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 25, 22, 47, 56, 858, DateTimeKind.Local).AddTicks(4688));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 4,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 25, 22, 47, 56, 858, DateTimeKind.Local).AddTicks(4690));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 9,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 25, 22, 47, 56, 858, DateTimeKind.Local).AddTicks(4698));

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 1,
                column: "KayitTarihi",
                value: new DateTime(2025, 10, 25, 22, 47, 56, 753, DateTimeKind.Local).AddTicks(1008));

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 2,
                column: "KayitTarihi",
                value: new DateTime(2025, 10, 25, 22, 47, 56, 753, DateTimeKind.Local).AddTicks(1038));

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 3,
                column: "KayitTarihi",
                value: new DateTime(2025, 10, 25, 22, 47, 56, 753, DateTimeKind.Local).AddTicks(1040));
        }
    }
}
