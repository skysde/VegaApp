using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RehabilitasyonRandevuSistemi.Migrations
{
    /// <inheritdoc />
    public partial class AddDuyusalIslemTesti : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DuyuProfiliAnalizSonuclari");

            migrationBuilder.DropTable(
                name: "DuyuProfiliSkorAraligiYonetimleri");

            migrationBuilder.DropTable(
                name: "DuyuProfiliSkorAraliklari");

            migrationBuilder.DropTable(
                name: "BebeklikCagiDuyuProfilleri");

            migrationBuilder.CreateTable(
                name: "DuyusalIslemTestleri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DanisanId = table.Column<int>(type: "int", nullable: false),
                    TerapistId = table.Column<int>(type: "int", nullable: false),
                    TestTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    YasYil = table.Column<int>(type: "int", nullable: false),
                    Notlar = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Degerlendirmeler = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    DuyusalGirdiArama = table.Column<int>(type: "int", nullable: false),
                    DuygusalTepki = table.Column<int>(type: "int", nullable: false),
                    DusukEnduransTonus = table.Column<int>(type: "int", nullable: false),
                    OralDuyusalHassasiyet = table.Column<int>(type: "int", nullable: false),
                    DikkatsizlikDagınıklık = table.Column<int>(type: "int", nullable: false),
                    ZayifKayit = table.Column<int>(type: "int", nullable: false),
                    DuyuHassasiyeti = table.Column<int>(type: "int", nullable: false),
                    Hareketsiz = table.Column<int>(type: "int", nullable: false),
                    AlgisalInceMotor = table.Column<int>(type: "int", nullable: false),
                    Kayit = table.Column<int>(type: "int", nullable: false),
                    Arayis = table.Column<int>(type: "int", nullable: false),
                    Hassasiyet = table.Column<int>(type: "int", nullable: false),
                    Kacinma = table.Column<int>(type: "int", nullable: false),
                    DuymaIslemi = table.Column<int>(type: "int", nullable: false),
                    GormeIslemi = table.Column<int>(type: "int", nullable: false),
                    VestibulerIslem = table.Column<int>(type: "int", nullable: false),
                    DokunmaIslem = table.Column<int>(type: "int", nullable: false),
                    CokluDuyusalIslem = table.Column<int>(type: "int", nullable: false),
                    OralDuyusalIslem = table.Column<int>(type: "int", nullable: false),
                    EnduransTonus = table.Column<int>(type: "int", nullable: false),
                    HareketVucutPozisyonu = table.Column<int>(type: "int", nullable: false),
                    AktiviteSeviyesi = table.Column<int>(type: "int", nullable: false),
                    DuyusalGirdiDuzenleme = table.Column<int>(type: "int", nullable: false),
                    GorselGirdiDuzenleme = table.Column<int>(type: "int", nullable: false),
                    DuygusalSosyalCevaplar = table.Column<int>(type: "int", nullable: false),
                    DuyusalIslemDavranissalSonuclar = table.Column<int>(type: "int", nullable: false),
                    TepkiVermeEsigi = table.Column<int>(type: "int", nullable: false),
                    OlusturulmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellenmeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DuyusalIslemTestleri", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DuyusalIslemTestleri_Danisanlar_DanisanId",
                        column: x => x.DanisanId,
                        principalTable: "Danisanlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DuyusalIslemTestleri_Terapistler_TerapistId",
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

            migrationBuilder.CreateIndex(
                name: "IX_DuyusalIslemTestleri_DanisanId",
                table: "DuyusalIslemTestleri",
                column: "DanisanId");

            migrationBuilder.CreateIndex(
                name: "IX_DuyusalIslemTestleri_TerapistId",
                table: "DuyusalIslemTestleri",
                column: "TerapistId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DuyusalIslemTestleri");

            migrationBuilder.CreateTable(
                name: "BebeklikCagiDuyuProfilleri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DanisanId = table.Column<int>(type: "int", nullable: false),
                    GuncelleyenKullaniciId = table.Column<int>(type: "int", nullable: true),
                    OlusturanKullaniciId = table.Column<int>(type: "int", nullable: true),
                    TerapistId = table.Column<int>(type: "int", nullable: false),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false),
                    AnalizSonuclari = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DokunmaGelisimi = table.Column<int>(type: "int", nullable: false),
                    Durum = table.Column<int>(type: "int", nullable: false),
                    DuyusalArayis = table.Column<int>(type: "int", nullable: false),
                    DuyusalSurecleIliskiliDavranissalCevaplar = table.Column<int>(type: "int", nullable: false),
                    GenelDegerlendirme = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    GenelSurec = table.Column<int>(type: "int", nullable: false),
                    GorselSurec = table.Column<int>(type: "int", nullable: false),
                    GuncellenmeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    HareketSureci = table.Column<int>(type: "int", nullable: false),
                    Hassasiyet = table.Column<int>(type: "int", nullable: false),
                    IsitselSurec = table.Column<int>(type: "int", nullable: false),
                    Kacinma = table.Column<int>(type: "int", nullable: false),
                    Kayit = table.Column<int>(type: "int", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Oneriler = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    OralDuyusalSurec = table.Column<int>(type: "int", nullable: false),
                    TerapistNotlari = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    TestTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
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
                name: "DuyuProfiliSkorAraligiYonetimleri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Aktif = table.Column<bool>(type: "bit", nullable: false),
                    AltParametreAdi = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    GuncellemeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    KategoriAdi = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    KesinFarkAzMax = table.Column<int>(type: "int", nullable: false),
                    KesinFarkAzMin = table.Column<int>(type: "int", nullable: false),
                    KesinFarkFazlaMax = table.Column<int>(type: "int", nullable: false),
                    KesinFarkFazlaMin = table.Column<int>(type: "int", nullable: false),
                    MaksimumPuan = table.Column<int>(type: "int", nullable: false),
                    MuhtemelFarkAzMax = table.Column<int>(type: "int", nullable: false),
                    MuhtemelFarkAzMin = table.Column<int>(type: "int", nullable: false),
                    MuhtemelFarkFazlaMax = table.Column<int>(type: "int", nullable: false),
                    MuhtemelFarkFazlaMin = table.Column<int>(type: "int", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TipikPerformansMax = table.Column<int>(type: "int", nullable: false),
                    TipikPerformansMin = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DuyuProfiliSkorAraligiYonetimleri", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DuyuProfiliSkorAraliklari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Aktif = table.Column<bool>(type: "bit", nullable: false),
                    KategoriAdi = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    KesinFarkAzMax = table.Column<int>(type: "int", nullable: false),
                    KesinFarkAzMin = table.Column<int>(type: "int", nullable: false),
                    KesinFarkFazlaMax = table.Column<int>(type: "int", nullable: false),
                    KesinFarkFazlaMin = table.Column<int>(type: "int", nullable: false),
                    MaksimumPuan = table.Column<int>(type: "int", nullable: false),
                    MuhtemelFarkAzMax = table.Column<int>(type: "int", nullable: false),
                    MuhtemelFarkAzMin = table.Column<int>(type: "int", nullable: false),
                    MuhtemelFarkFazlaMax = table.Column<int>(type: "int", nullable: false),
                    MuhtemelFarkFazlaMin = table.Column<int>(type: "int", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    OzelDurum = table.Column<bool>(type: "bit", nullable: false),
                    OzelDurumAciklamasi = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    TipikPerformansMax = table.Column<int>(type: "int", nullable: false),
                    TipikPerformansMin = table.Column<int>(type: "int", nullable: false)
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
                    AnalizTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DokunmaGelisimiAnalizi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DuyusalArayisAnalizi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DuyusalSurecleIliskiliDavranissalCevaplarAnalizi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GenelDegerlendirme = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    GenelSurecAnalizi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GorselSurecAnalizi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GucluYonler = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    HareketSureciAnalizi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HassasiyetAnalizi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsitselSurecAnalizi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    KacinmaAnalizi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    KayitAnalizi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Oneriler = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    OralDuyusalSurecAnalizi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RiskFaktorleri = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true)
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
                values: new object[] { new DateTime(2025, 10, 26, 13, 30, 53, 840, DateTimeKind.Local).AddTicks(5251), new Guid("49ebe9ec-fae8-47b9-b142-d6892083f929"), "$2a$11$JGi/uSXrwhVu8R8eJpLTxOPswGN01CZeQQGbHxAsjxWkpfZqA5292" });

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 1,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 26, 13, 30, 53, 968, DateTimeKind.Local).AddTicks(6805));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 2,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 26, 13, 30, 53, 968, DateTimeKind.Local).AddTicks(6808));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 3,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 26, 13, 30, 53, 968, DateTimeKind.Local).AddTicks(6810));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 4,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 26, 13, 30, 53, 968, DateTimeKind.Local).AddTicks(6812));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 9,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 26, 13, 30, 53, 968, DateTimeKind.Local).AddTicks(6820));

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 1,
                column: "KayitTarihi",
                value: new DateTime(2025, 10, 26, 13, 30, 53, 840, DateTimeKind.Local).AddTicks(5035));

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 2,
                column: "KayitTarihi",
                value: new DateTime(2025, 10, 26, 13, 30, 53, 840, DateTimeKind.Local).AddTicks(5062));

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 3,
                column: "KayitTarihi",
                value: new DateTime(2025, 10, 26, 13, 30, 53, 840, DateTimeKind.Local).AddTicks(5064));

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
                name: "IX_DuyuProfiliSkorAraligiYonetimleri_Aktif",
                table: "DuyuProfiliSkorAraligiYonetimleri",
                column: "Aktif");

            migrationBuilder.CreateIndex(
                name: "IX_DuyuProfiliSkorAraligiYonetimleri_AltParametreAdi",
                table: "DuyuProfiliSkorAraligiYonetimleri",
                column: "AltParametreAdi");

            migrationBuilder.CreateIndex(
                name: "IX_DuyuProfiliSkorAraligiYonetimleri_KategoriAdi",
                table: "DuyuProfiliSkorAraligiYonetimleri",
                column: "KategoriAdi");

            migrationBuilder.CreateIndex(
                name: "IX_DuyuProfiliSkorAraligiYonetimleri_KategoriAdi_AltParametreAdi",
                table: "DuyuProfiliSkorAraligiYonetimleri",
                columns: new[] { "KategoriAdi", "AltParametreAdi" },
                unique: true,
                filter: "[AltParametreAdi] IS NOT NULL");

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
    }
}
