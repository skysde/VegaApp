using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RehabilitasyonRandevuSistemi.Migrations
{
    /// <inheritdoc />
    public partial class BebeklikCagiDuyuProfiliSistemi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BebeklikCagiDuyuProfilleri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DanisanId = table.Column<int>(type: "int", nullable: false),
                    TerapistId = table.Column<int>(type: "int", nullable: false),
                    TestTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DuyusalArayis = table.Column<int>(type: "int", nullable: false),
                    Kacinma = table.Column<int>(type: "int", nullable: false),
                    Hassasiyet = table.Column<int>(type: "int", nullable: false),
                    Kayit = table.Column<int>(type: "int", nullable: false),
                    GenelSurec = table.Column<int>(type: "int", nullable: false),
                    IsitselSurec = table.Column<int>(type: "int", nullable: false),
                    GorselSurec = table.Column<int>(type: "int", nullable: false),
                    DokunmaGelisimi = table.Column<int>(type: "int", nullable: false),
                    HareketSureci = table.Column<int>(type: "int", nullable: false),
                    OralDuyusalSurec = table.Column<int>(type: "int", nullable: false),
                    DuyusalSurecleIliskiliDavranissalCevaplar = table.Column<int>(type: "int", nullable: false),
                    AnalizSonuclari = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TerapistNotlari = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    Oneriler = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    Durum = table.Column<int>(type: "int", nullable: false),
                    GenelDegerlendirme = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellenmeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    OlusturanKullaniciId = table.Column<int>(type: "int", nullable: true),
                    GuncelleyenKullaniciId = table.Column<int>(type: "int", nullable: true),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BebeklikCagiDuyuProfilleri", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BebeklikCagiDuyuProfilleri_Danisanlar_DanisanId",
                        column: x => x.DanisanId,
                        principalTable: "Danisanlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BebeklikCagiDuyuProfilleri_Kullanicilar_GuncelleyenKullaniciId",
                        column: x => x.GuncelleyenKullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BebeklikCagiDuyuProfilleri_Kullanicilar_OlusturanKullaniciId",
                        column: x => x.OlusturanKullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BebeklikCagiDuyuProfilleri_Terapistler_TerapistId",
                        column: x => x.TerapistId,
                        principalTable: "Terapistler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DuyuProfiliSkorAraliklari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KategoriAdi = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    MaksimumPuan = table.Column<int>(type: "int", nullable: false),
                    KesinFarkAzMin = table.Column<int>(type: "int", nullable: false),
                    KesinFarkAzMax = table.Column<int>(type: "int", nullable: false),
                    MuhtemelFarkAzMin = table.Column<int>(type: "int", nullable: false),
                    MuhtemelFarkAzMax = table.Column<int>(type: "int", nullable: false),
                    TipikPerformansMin = table.Column<int>(type: "int", nullable: false),
                    TipikPerformansMax = table.Column<int>(type: "int", nullable: false),
                    MuhtemelFarkFazlaMin = table.Column<int>(type: "int", nullable: false),
                    MuhtemelFarkFazlaMax = table.Column<int>(type: "int", nullable: false),
                    KesinFarkFazlaMin = table.Column<int>(type: "int", nullable: false),
                    KesinFarkFazlaMax = table.Column<int>(type: "int", nullable: false),
                    OzelDurum = table.Column<bool>(type: "bit", nullable: false),
                    OzelDurumAciklamasi = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Aktif = table.Column<bool>(type: "bit", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DuyuProfiliSkorAraliklari", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DuyuProfiliAnalizSonuclari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BebeklikCagiDuyuProfiliId = table.Column<int>(type: "int", nullable: false),
                    DuyusalArayisAnalizi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    KacinmaAnalizi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HassasiyetAnalizi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    KayitAnalizi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GenelSurecAnalizi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsitselSurecAnalizi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GorselSurecAnalizi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DokunmaGelisimiAnalizi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HareketSureciAnalizi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OralDuyusalSurecAnalizi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DuyusalSurecleIliskiliDavranissalCevaplarAnalizi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GenelDegerlendirme = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    RiskFaktorleri = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    GucluYonler = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Oneriler = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    AnalizTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DuyuProfiliAnalizSonuclari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DuyuProfiliAnalizSonuclari_BebeklikCagiDuyuProfilleri_BebeklikCagiDuyuProfiliId",
                        column: x => x.BebeklikCagiDuyuProfiliId,
                        principalTable: "BebeklikCagiDuyuProfilleri",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "Kullanicilar",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "KayitTarihi", "KullaniciGuid", "ParolaHash" },
                values: new object[] { new DateTime(2025, 10, 25, 22, 26, 7, 28, DateTimeKind.Local).AddTicks(9530), new Guid("7c390bbb-cc52-4fad-b494-97a83020d575"), "$2a$11$c4i2O0cJu/F3NgMgu5oejOGDW5wUoS/3RzDAIQwwI01uRDyMAhXvG" });

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 1,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 25, 22, 26, 7, 195, DateTimeKind.Local).AddTicks(4837));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 2,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 25, 22, 26, 7, 195, DateTimeKind.Local).AddTicks(4839));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 3,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 25, 22, 26, 7, 195, DateTimeKind.Local).AddTicks(4841));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 4,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 25, 22, 26, 7, 195, DateTimeKind.Local).AddTicks(4843));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 9,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 25, 22, 26, 7, 195, DateTimeKind.Local).AddTicks(4845));

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 1,
                column: "KayitTarihi",
                value: new DateTime(2025, 10, 25, 22, 26, 7, 28, DateTimeKind.Local).AddTicks(9349));

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 2,
                column: "KayitTarihi",
                value: new DateTime(2025, 10, 25, 22, 26, 7, 28, DateTimeKind.Local).AddTicks(9368));

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 3,
                column: "KayitTarihi",
                value: new DateTime(2025, 10, 25, 22, 26, 7, 28, DateTimeKind.Local).AddTicks(9370));

            migrationBuilder.CreateIndex(
                name: "IX_BebeklikCagiDuyuProfilleri_DanisanId",
                table: "BebeklikCagiDuyuProfilleri",
                column: "DanisanId");

            migrationBuilder.CreateIndex(
                name: "IX_BebeklikCagiDuyuProfilleri_Durum",
                table: "BebeklikCagiDuyuProfilleri",
                column: "Durum");

            migrationBuilder.CreateIndex(
                name: "IX_BebeklikCagiDuyuProfilleri_GuncelleyenKullaniciId",
                table: "BebeklikCagiDuyuProfilleri",
                column: "GuncelleyenKullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_BebeklikCagiDuyuProfilleri_OlusturanKullaniciId",
                table: "BebeklikCagiDuyuProfilleri",
                column: "OlusturanKullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_BebeklikCagiDuyuProfilleri_TerapistId",
                table: "BebeklikCagiDuyuProfilleri",
                column: "TerapistId");

            migrationBuilder.CreateIndex(
                name: "IX_BebeklikCagiDuyuProfilleri_TestTarihi",
                table: "BebeklikCagiDuyuProfilleri",
                column: "TestTarihi");

            migrationBuilder.CreateIndex(
                name: "IX_DuyuProfiliAnalizSonuclari_AnalizTarihi",
                table: "DuyuProfiliAnalizSonuclari",
                column: "AnalizTarihi");

            migrationBuilder.CreateIndex(
                name: "IX_DuyuProfiliAnalizSonuclari_BebeklikCagiDuyuProfiliId",
                table: "DuyuProfiliAnalizSonuclari",
                column: "BebeklikCagiDuyuProfiliId");

            migrationBuilder.CreateIndex(
                name: "IX_DuyuProfiliSkorAraliklari_Aktif",
                table: "DuyuProfiliSkorAraliklari",
                column: "Aktif");

            migrationBuilder.CreateIndex(
                name: "IX_DuyuProfiliSkorAraliklari_KategoriAdi",
                table: "DuyuProfiliSkorAraliklari",
                column: "KategoriAdi",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DuyuProfiliAnalizSonuclari");

            migrationBuilder.DropTable(
                name: "DuyuProfiliSkorAraliklari");

            migrationBuilder.DropTable(
                name: "BebeklikCagiDuyuProfilleri");

            migrationBuilder.UpdateData(
                table: "Kullanicilar",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "KayitTarihi", "KullaniciGuid", "ParolaHash" },
                values: new object[] { new DateTime(2025, 10, 25, 22, 2, 29, 123, DateTimeKind.Local).AddTicks(2090), new Guid("fe842349-ab3d-460a-91f3-8010ce8f2fd6"), "$2a$11$e9fvbLar8cC3Ap1RVUdkcOM348qbb8nGv/f2xhV07QvoZBiyqZqjy" });

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 1,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 25, 22, 2, 29, 290, DateTimeKind.Local).AddTicks(489));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 2,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 25, 22, 2, 29, 290, DateTimeKind.Local).AddTicks(492));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 3,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 25, 22, 2, 29, 290, DateTimeKind.Local).AddTicks(493));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 4,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 25, 22, 2, 29, 290, DateTimeKind.Local).AddTicks(495));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 9,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 25, 22, 2, 29, 290, DateTimeKind.Local).AddTicks(496));

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 1,
                column: "KayitTarihi",
                value: new DateTime(2025, 10, 25, 22, 2, 29, 123, DateTimeKind.Local).AddTicks(1901));

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 2,
                column: "KayitTarihi",
                value: new DateTime(2025, 10, 25, 22, 2, 29, 123, DateTimeKind.Local).AddTicks(1920));

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 3,
                column: "KayitTarihi",
                value: new DateTime(2025, 10, 25, 22, 2, 29, 123, DateTimeKind.Local).AddTicks(1922));
        }
    }
}
