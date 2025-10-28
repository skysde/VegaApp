using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RehabilitasyonRandevuSistemi.Migrations
{
    /// <inheritdoc />
    public partial class AddAyrilmaIslemColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "AyrilmaIslemTarihi",
                table: "Terapistler",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "AyrilmaIsleminiYapanKullaniciId",
                table: "Terapistler",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "AyrilmaIslemTarihi",
                table: "Personeller",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "AyrilmaIsleminiYapanKullaniciId",
                table: "Personeller",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "AyrilmaTarihi",
                table: "Personeller",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "AyrilmaIslemTarihi",
                table: "Danisanlar",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "AyrilmaIsleminiYapanKullaniciId",
                table: "Danisanlar",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "AyrilmaGecmisi",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EntityId = table.Column<int>(type: "int", nullable: false),
                    EntityType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    AyrilmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AyrilmaNedeniKategorisi = table.Column<int>(type: "int", nullable: true),
                    AyrilmaDetayi = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    AyrilmaIsleminiYapanKullaniciId = table.Column<int>(type: "int", nullable: true),
                    AyrilmaIslemTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TekrarAktifEdilmeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TekrarAktifEdenKullaniciId = table.Column<int>(type: "int", nullable: true),
                    TekrarAktifEtmeNedeni = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false),
                    Durum = table.Column<int>(type: "int", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellenmeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    OlusturanKullaniciId = table.Column<int>(type: "int", nullable: true),
                    GuncelleyenKullaniciId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AyrilmaGecmisi", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AyrilmaGecmisi_Kullanicilar_AyrilmaIsleminiYapanKullaniciId",
                        column: x => x.AyrilmaIsleminiYapanKullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_AyrilmaGecmisi_Kullanicilar_GuncelleyenKullaniciId",
                        column: x => x.GuncelleyenKullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_AyrilmaGecmisi_Kullanicilar_OlusturanKullaniciId",
                        column: x => x.OlusturanKullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_AyrilmaGecmisi_Kullanicilar_TekrarAktifEdenKullaniciId",
                        column: x => x.TekrarAktifEdenKullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id");
                });

            migrationBuilder.UpdateData(
                table: "Kullanicilar",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "KayitTarihi", "KullaniciGuid", "OlusturmaTarihi", "ParolaHash" },
                values: new object[] { new DateTime(2025, 10, 19, 0, 2, 59, 368, DateTimeKind.Local).AddTicks(6932), new Guid("39a71667-562a-4351-8947-7c3b362dbe9f"), new DateTime(2025, 10, 19, 0, 2, 59, 540, DateTimeKind.Local).AddTicks(5855), "$2a$11$1nTmrCvkEFUWVsf1/dd5VujAh1r7OhPYszn0t.sNXsLJA2WXVvAam" });

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "KayitTarihi", "OlusturmaTarihi" },
                values: new object[] { new DateTime(2025, 10, 19, 0, 2, 59, 368, DateTimeKind.Local).AddTicks(6781), new DateTime(2025, 10, 19, 0, 2, 59, 368, DateTimeKind.Local).AddTicks(6798) });

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "KayitTarihi", "OlusturmaTarihi" },
                values: new object[] { new DateTime(2025, 10, 19, 0, 2, 59, 368, DateTimeKind.Local).AddTicks(6799), new DateTime(2025, 10, 19, 0, 2, 59, 368, DateTimeKind.Local).AddTicks(6801) });

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "KayitTarihi", "OlusturmaTarihi" },
                values: new object[] { new DateTime(2025, 10, 19, 0, 2, 59, 368, DateTimeKind.Local).AddTicks(6802), new DateTime(2025, 10, 19, 0, 2, 59, 368, DateTimeKind.Local).AddTicks(6803) });

            migrationBuilder.CreateIndex(
                name: "IX_Terapistler_AyrilmaIsleminiYapanKullaniciId",
                table: "Terapistler",
                column: "AyrilmaIsleminiYapanKullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_Personeller_AyrilmaIsleminiYapanKullaniciId",
                table: "Personeller",
                column: "AyrilmaIsleminiYapanKullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_Danisanlar_AyrilmaIsleminiYapanKullaniciId",
                table: "Danisanlar",
                column: "AyrilmaIsleminiYapanKullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_AyrilmaGecmisi_AyrilmaIsleminiYapanKullaniciId",
                table: "AyrilmaGecmisi",
                column: "AyrilmaIsleminiYapanKullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_AyrilmaGecmisi_GuncelleyenKullaniciId",
                table: "AyrilmaGecmisi",
                column: "GuncelleyenKullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_AyrilmaGecmisi_OlusturanKullaniciId",
                table: "AyrilmaGecmisi",
                column: "OlusturanKullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_AyrilmaGecmisi_TekrarAktifEdenKullaniciId",
                table: "AyrilmaGecmisi",
                column: "TekrarAktifEdenKullaniciId");

            migrationBuilder.AddForeignKey(
                name: "FK_Danisanlar_Kullanicilar_AyrilmaIsleminiYapanKullaniciId",
                table: "Danisanlar",
                column: "AyrilmaIsleminiYapanKullaniciId",
                principalTable: "Kullanicilar",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Personeller_Kullanicilar_AyrilmaIsleminiYapanKullaniciId",
                table: "Personeller",
                column: "AyrilmaIsleminiYapanKullaniciId",
                principalTable: "Kullanicilar",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Terapistler_Kullanicilar_AyrilmaIsleminiYapanKullaniciId",
                table: "Terapistler",
                column: "AyrilmaIsleminiYapanKullaniciId",
                principalTable: "Kullanicilar",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Danisanlar_Kullanicilar_AyrilmaIsleminiYapanKullaniciId",
                table: "Danisanlar");

            migrationBuilder.DropForeignKey(
                name: "FK_Personeller_Kullanicilar_AyrilmaIsleminiYapanKullaniciId",
                table: "Personeller");

            migrationBuilder.DropForeignKey(
                name: "FK_Terapistler_Kullanicilar_AyrilmaIsleminiYapanKullaniciId",
                table: "Terapistler");

            migrationBuilder.DropTable(
                name: "AyrilmaGecmisi");

            migrationBuilder.DropIndex(
                name: "IX_Terapistler_AyrilmaIsleminiYapanKullaniciId",
                table: "Terapistler");

            migrationBuilder.DropIndex(
                name: "IX_Personeller_AyrilmaIsleminiYapanKullaniciId",
                table: "Personeller");

            migrationBuilder.DropIndex(
                name: "IX_Danisanlar_AyrilmaIsleminiYapanKullaniciId",
                table: "Danisanlar");

            migrationBuilder.DropColumn(
                name: "AyrilmaIslemTarihi",
                table: "Terapistler");

            migrationBuilder.DropColumn(
                name: "AyrilmaIsleminiYapanKullaniciId",
                table: "Terapistler");

            migrationBuilder.DropColumn(
                name: "AyrilmaIslemTarihi",
                table: "Personeller");

            migrationBuilder.DropColumn(
                name: "AyrilmaIsleminiYapanKullaniciId",
                table: "Personeller");

            migrationBuilder.DropColumn(
                name: "AyrilmaTarihi",
                table: "Personeller");

            migrationBuilder.DropColumn(
                name: "AyrilmaIslemTarihi",
                table: "Danisanlar");

            migrationBuilder.DropColumn(
                name: "AyrilmaIsleminiYapanKullaniciId",
                table: "Danisanlar");

            migrationBuilder.UpdateData(
                table: "Kullanicilar",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "KayitTarihi", "KullaniciGuid", "OlusturmaTarihi", "ParolaHash" },
                values: new object[] { new DateTime(2025, 10, 18, 3, 23, 50, 595, DateTimeKind.Local).AddTicks(9043), new Guid("a940f518-4d20-4bec-bb50-75978140fbc9"), new DateTime(2025, 10, 18, 3, 23, 50, 748, DateTimeKind.Local).AddTicks(7278), "$2a$11$82DOAvKZp/9eLDrconDfB.RhvI5n1Di3zbvWr0qPZPltUyNNFBdOi" });

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "KayitTarihi", "OlusturmaTarihi" },
                values: new object[] { new DateTime(2025, 10, 18, 3, 23, 50, 595, DateTimeKind.Local).AddTicks(8828), new DateTime(2025, 10, 18, 3, 23, 50, 595, DateTimeKind.Local).AddTicks(8842) });

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "KayitTarihi", "OlusturmaTarihi" },
                values: new object[] { new DateTime(2025, 10, 18, 3, 23, 50, 595, DateTimeKind.Local).AddTicks(8843), new DateTime(2025, 10, 18, 3, 23, 50, 595, DateTimeKind.Local).AddTicks(8845) });

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "KayitTarihi", "OlusturmaTarihi" },
                values: new object[] { new DateTime(2025, 10, 18, 3, 23, 50, 595, DateTimeKind.Local).AddTicks(8845), new DateTime(2025, 10, 18, 3, 23, 50, 595, DateTimeKind.Local).AddTicks(8846) });
        }
    }
}
