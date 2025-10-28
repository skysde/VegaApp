using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace RehabilitasyonRandevuSistemi.Migrations
{
    /// <inheritdoc />
    public partial class AddGrupSeansiConstraints : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Nedeni",
                table: "PersonelDevamsizliklar");

            migrationBuilder.AddColumn<int>(
                name: "RandevuId",
                table: "TerapistDevamsizliklar",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Aciklama",
                table: "PersonelDevamsizliklar",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RandevuId",
                table: "DanisanDevamsizliklar",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "BildirimAyarlari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KullaniciId = table.Column<int>(type: "int", nullable: false),
                    DevamsizlikBildirimleri = table.Column<bool>(type: "bit", nullable: false),
                    RandevuBildirimleri = table.Column<bool>(type: "bit", nullable: false),
                    OdemeBildirimleri = table.Column<bool>(type: "bit", nullable: false),
                    IzinBildirimleri = table.Column<bool>(type: "bit", nullable: false),
                    SistemBildirimleri = table.Column<bool>(type: "bit", nullable: false),
                    TerapistBildirimleri = table.Column<bool>(type: "bit", nullable: false),
                    DanisanBildirimleri = table.Column<bool>(type: "bit", nullable: false),
                    PersonelBildirimleri = table.Column<bool>(type: "bit", nullable: false),
                    EmailBildirimleri = table.Column<bool>(type: "bit", nullable: false),
                    SmsBildirimleri = table.Column<bool>(type: "bit", nullable: false),
                    SessizBaslangicSaati = table.Column<TimeOnly>(type: "time", nullable: true),
                    SessizBitisSaati = table.Column<TimeOnly>(type: "time", nullable: true),
                    HaftaSonuBildirimleri = table.Column<bool>(type: "bit", nullable: false),
                    SadeceYuksekOncelikli = table.Column<bool>(type: "bit", nullable: false),
                    BildirimSikligi = table.Column<int>(type: "int", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellenmeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    OlusturanKullaniciId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BildirimAyarlari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BildirimAyarlari_Kullanicilar_KullaniciId",
                        column: x => x.KullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BildirimAyarlari_Kullanicilar_OlusturanKullaniciId",
                        column: x => x.OlusturanKullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Bildirimler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AliciKullaniciId = table.Column<int>(type: "int", nullable: false),
                    Baslik = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Mesaj = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    Tip = table.Column<int>(type: "int", nullable: false),
                    Oncelik = table.Column<int>(type: "int", nullable: false),
                    OkunduMu = table.Column<bool>(type: "bit", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    OkunmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IlgiliEntityTipi = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    IlgiliEntityId = table.Column<int>(type: "int", nullable: true),
                    ActionUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IconClass = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    RenkKodu = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    EkstraVeriler = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OlusturanKullaniciId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bildirimler", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Bildirimler_Kullanicilar_AliciKullaniciId",
                        column: x => x.AliciKullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Bildirimler_Kullanicilar_OlusturanKullaniciId",
                        column: x => x.OlusturanKullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DevamsizlikAuditLoglar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DevamsizlikId = table.Column<int>(type: "int", nullable: false),
                    Tip = table.Column<int>(type: "int", nullable: false),
                    IslemTuru = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    EskiDegerler = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    YeniDegerler = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Aciklama = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IpAdresi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserAgent = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IslemDetaylari = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IslemSonucu = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    HataMesaji = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IslemSuresi = table.Column<long>(type: "bigint", nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellenmeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    OlusturanKullaniciId = table.Column<int>(type: "int", nullable: true),
                    GuncelleyenKullaniciId = table.Column<int>(type: "int", nullable: true),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DevamsizlikAuditLoglar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DevamsizlikAuditLoglar_Kullanicilar_GuncelleyenKullaniciId",
                        column: x => x.GuncelleyenKullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DevamsizlikAuditLoglar_Kullanicilar_OlusturanKullaniciId",
                        column: x => x.OlusturanKullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "RandevuRenkAyarlari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RenkTipi = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DegerId = table.Column<int>(type: "int", nullable: false),
                    RenkKodu = table.Column<string>(type: "nvarchar(7)", maxLength: 7, nullable: false),
                    SistemVarsayilanMi = table.Column<bool>(type: "bit", nullable: false),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false),
                    Aciklama = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellenmeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    OlusturanKullaniciId = table.Column<int>(type: "int", nullable: true),
                    GuncelleyenKullaniciId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RandevuRenkAyarlari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RandevuRenkAyarlari_Kullanicilar_GuncelleyenKullaniciId",
                        column: x => x.GuncelleyenKullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_RandevuRenkAyarlari_Kullanicilar_OlusturanKullaniciId",
                        column: x => x.OlusturanKullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id");
                });

            migrationBuilder.UpdateData(
                table: "Kullanicilar",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "KayitTarihi", "KullaniciGuid", "OlusturmaTarihi", "ParolaHash" },
                values: new object[] { new DateTime(2025, 10, 19, 15, 43, 24, 120, DateTimeKind.Local).AddTicks(8326), new Guid("b84ec405-2ce5-444b-b9ff-7b443770b69a"), new DateTime(2025, 10, 19, 15, 43, 24, 283, DateTimeKind.Local).AddTicks(6280), "$2a$11$ewuDdb58bc1zSFa.IqwI/u/zrr6BokkcR.biB50P9gnfN/0NggrSm" });

            migrationBuilder.InsertData(
                table: "RandevuRenkAyarlari",
                columns: new[] { "Id", "Aciklama", "AktifMi", "DegerId", "GuncellenmeTarihi", "GuncelleyenKullaniciId", "OlusturanKullaniciId", "OlusturmaTarihi", "RenkKodu", "RenkTipi", "SistemVarsayilanMi" },
                values: new object[,]
                {
                    { 1, "Geldi durumu - Yeşil", true, 7, null, null, null, new DateTime(2025, 10, 19, 15, 43, 24, 284, DateTimeKind.Local).AddTicks(9965), "#28a745", "RandevuDurumu", true },
                    { 2, "Gelmedi durumu - Kırmızı", true, 5, null, null, null, new DateTime(2025, 10, 19, 15, 43, 24, 284, DateTimeKind.Local).AddTicks(9968), "#dc3545", "RandevuDurumu", true },
                    { 3, "İptal durumu - Sarı", true, 8, null, null, null, new DateTime(2025, 10, 19, 15, 43, 24, 284, DateTimeKind.Local).AddTicks(9971), "#ffc107", "RandevuDurumu", true },
                    { 4, "Beklemede durumu - Gri", true, 1, null, null, null, new DateTime(2025, 10, 19, 15, 43, 24, 284, DateTimeKind.Local).AddTicks(9973), "#6c757d", "RandevuDurumu", true },
                    { 5, "Onaylandı durumu - Mavi", true, 2, null, null, null, new DateTime(2025, 10, 19, 15, 43, 24, 284, DateTimeKind.Local).AddTicks(9976), "#17a2b8", "RandevuDurumu", true },
                    { 6, "Tamamlandı durumu - Yeşil", true, 3, null, null, null, new DateTime(2025, 10, 19, 15, 43, 24, 284, DateTimeKind.Local).AddTicks(9978), "#28a745", "RandevuDurumu", true },
                    { 7, "İptal Edildi durumu - Sarı", true, 4, null, null, null, new DateTime(2025, 10, 19, 15, 43, 24, 284, DateTimeKind.Local).AddTicks(9980), "#ffc107", "RandevuDurumu", true },
                    { 8, "Ertelendi durumu - Turuncu", true, 6, null, null, null, new DateTime(2025, 10, 19, 15, 43, 24, 284, DateTimeKind.Local).AddTicks(9982), "#fd7e14", "RandevuDurumu", true },
                    { 9, "Değerlendirme danışanı - Turuncu", true, 0, null, null, null, new DateTime(2025, 10, 19, 15, 43, 24, 284, DateTimeKind.Local).AddTicks(9985), "#FFA726", "DanisanTipi", true },
                    { 10, "Devamlı danışan - Yeşil", true, 1, null, null, null, new DateTime(2025, 10, 19, 15, 43, 24, 284, DateTimeKind.Local).AddTicks(9987), "#66BB6A", "DanisanTipi", true }
                });

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "KayitTarihi", "OlusturmaTarihi" },
                values: new object[] { new DateTime(2025, 10, 19, 15, 43, 24, 120, DateTimeKind.Local).AddTicks(7802), new DateTime(2025, 10, 19, 15, 43, 24, 120, DateTimeKind.Local).AddTicks(7882) });

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "KayitTarihi", "OlusturmaTarihi" },
                values: new object[] { new DateTime(2025, 10, 19, 15, 43, 24, 120, DateTimeKind.Local).AddTicks(7884), new DateTime(2025, 10, 19, 15, 43, 24, 120, DateTimeKind.Local).AddTicks(7897) });

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "KayitTarihi", "OlusturmaTarihi" },
                values: new object[] { new DateTime(2025, 10, 19, 15, 43, 24, 120, DateTimeKind.Local).AddTicks(7898), new DateTime(2025, 10, 19, 15, 43, 24, 120, DateTimeKind.Local).AddTicks(7904) });

            migrationBuilder.CreateIndex(
                name: "IX_TerapistDevamsizliklar_MazeretliMi_AktifMi",
                table: "TerapistDevamsizliklar",
                columns: new[] { "MazeretliMi", "AktifMi" });

            migrationBuilder.CreateIndex(
                name: "IX_TerapistDevamsizliklar_RandevuId",
                table: "TerapistDevamsizliklar",
                column: "RandevuId");

            migrationBuilder.CreateIndex(
                name: "IX_TerapistDevamsizliklar_Tarih_AktifMi",
                table: "TerapistDevamsizliklar",
                columns: new[] { "Tarih", "AktifMi" });

            migrationBuilder.CreateIndex(
                name: "IX_PersonelDevamsizliklar_MazeretliMi_AktifMi",
                table: "PersonelDevamsizliklar",
                columns: new[] { "MazeretliMi", "AktifMi" });

            migrationBuilder.CreateIndex(
                name: "IX_PersonelDevamsizliklar_Tarih_AktifMi",
                table: "PersonelDevamsizliklar",
                columns: new[] { "Tarih", "AktifMi" });

            migrationBuilder.CreateIndex(
                name: "IX_DanisanDevamsizliklar_MazeretliMi_AktifMi",
                table: "DanisanDevamsizliklar",
                columns: new[] { "MazeretliMi", "AktifMi" });

            migrationBuilder.CreateIndex(
                name: "IX_DanisanDevamsizliklar_RandevuId",
                table: "DanisanDevamsizliklar",
                column: "RandevuId");

            migrationBuilder.CreateIndex(
                name: "IX_DanisanDevamsizliklar_Tarih_AktifMi",
                table: "DanisanDevamsizliklar",
                columns: new[] { "Tarih", "AktifMi" });

            migrationBuilder.CreateIndex(
                name: "IX_BildirimAyarlari_KullaniciId",
                table: "BildirimAyarlari",
                column: "KullaniciId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_BildirimAyarlari_OlusturanKullaniciId",
                table: "BildirimAyarlari",
                column: "OlusturanKullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_Bildirimler_AliciKullaniciId_OkunduMu_OlusturmaTarihi",
                table: "Bildirimler",
                columns: new[] { "AliciKullaniciId", "OkunduMu", "OlusturmaTarihi" });

            migrationBuilder.CreateIndex(
                name: "IX_Bildirimler_IlgiliEntityTipi",
                table: "Bildirimler",
                column: "IlgiliEntityTipi");

            migrationBuilder.CreateIndex(
                name: "IX_Bildirimler_OlusturanKullaniciId",
                table: "Bildirimler",
                column: "OlusturanKullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_Bildirimler_OlusturmaTarihi",
                table: "Bildirimler",
                column: "OlusturmaTarihi");

            migrationBuilder.CreateIndex(
                name: "IX_Bildirimler_Tip_Oncelik",
                table: "Bildirimler",
                columns: new[] { "Tip", "Oncelik" });

            migrationBuilder.CreateIndex(
                name: "IX_DevamsizlikAuditLoglar_DevamsizlikId_Tip",
                table: "DevamsizlikAuditLoglar",
                columns: new[] { "DevamsizlikId", "Tip" });

            migrationBuilder.CreateIndex(
                name: "IX_DevamsizlikAuditLoglar_GuncelleyenKullaniciId",
                table: "DevamsizlikAuditLoglar",
                column: "GuncelleyenKullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_DevamsizlikAuditLoglar_IslemTuru_IslemSonucu",
                table: "DevamsizlikAuditLoglar",
                columns: new[] { "IslemTuru", "IslemSonucu" });

            migrationBuilder.CreateIndex(
                name: "IX_DevamsizlikAuditLoglar_OlusturanKullaniciId",
                table: "DevamsizlikAuditLoglar",
                column: "OlusturanKullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_DevamsizlikAuditLoglar_OlusturmaTarihi_AktifMi",
                table: "DevamsizlikAuditLoglar",
                columns: new[] { "OlusturmaTarihi", "AktifMi" });

            migrationBuilder.CreateIndex(
                name: "IX_RandevuRenkAyarlari_GuncelleyenKullaniciId",
                table: "RandevuRenkAyarlari",
                column: "GuncelleyenKullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_RandevuRenkAyarlari_OlusturanKullaniciId",
                table: "RandevuRenkAyarlari",
                column: "OlusturanKullaniciId");

            migrationBuilder.AddForeignKey(
                name: "FK_DanisanDevamsizliklar_Randevular_RandevuId",
                table: "DanisanDevamsizliklar",
                column: "RandevuId",
                principalTable: "Randevular",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_TerapistDevamsizliklar_Randevular_RandevuId",
                table: "TerapistDevamsizliklar",
                column: "RandevuId",
                principalTable: "Randevular",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DanisanDevamsizliklar_Randevular_RandevuId",
                table: "DanisanDevamsizliklar");

            migrationBuilder.DropForeignKey(
                name: "FK_TerapistDevamsizliklar_Randevular_RandevuId",
                table: "TerapistDevamsizliklar");

            migrationBuilder.DropTable(
                name: "BildirimAyarlari");

            migrationBuilder.DropTable(
                name: "Bildirimler");

            migrationBuilder.DropTable(
                name: "DevamsizlikAuditLoglar");

            migrationBuilder.DropTable(
                name: "RandevuRenkAyarlari");

            migrationBuilder.DropIndex(
                name: "IX_TerapistDevamsizliklar_MazeretliMi_AktifMi",
                table: "TerapistDevamsizliklar");

            migrationBuilder.DropIndex(
                name: "IX_TerapistDevamsizliklar_RandevuId",
                table: "TerapistDevamsizliklar");

            migrationBuilder.DropIndex(
                name: "IX_TerapistDevamsizliklar_Tarih_AktifMi",
                table: "TerapistDevamsizliklar");

            migrationBuilder.DropIndex(
                name: "IX_PersonelDevamsizliklar_MazeretliMi_AktifMi",
                table: "PersonelDevamsizliklar");

            migrationBuilder.DropIndex(
                name: "IX_PersonelDevamsizliklar_Tarih_AktifMi",
                table: "PersonelDevamsizliklar");

            migrationBuilder.DropIndex(
                name: "IX_DanisanDevamsizliklar_MazeretliMi_AktifMi",
                table: "DanisanDevamsizliklar");

            migrationBuilder.DropIndex(
                name: "IX_DanisanDevamsizliklar_RandevuId",
                table: "DanisanDevamsizliklar");

            migrationBuilder.DropIndex(
                name: "IX_DanisanDevamsizliklar_Tarih_AktifMi",
                table: "DanisanDevamsizliklar");

            migrationBuilder.DropColumn(
                name: "RandevuId",
                table: "TerapistDevamsizliklar");

            migrationBuilder.DropColumn(
                name: "RandevuId",
                table: "DanisanDevamsizliklar");

            migrationBuilder.AlterColumn<string>(
                name: "Aciklama",
                table: "PersonelDevamsizliklar",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Nedeni",
                table: "PersonelDevamsizliklar",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Kullanicilar",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "KayitTarihi", "KullaniciGuid", "OlusturmaTarihi", "ParolaHash" },
                values: new object[] { new DateTime(2025, 10, 19, 2, 41, 33, 115, DateTimeKind.Local).AddTicks(8856), new Guid("7cb2c25e-c486-40e4-adf4-39a3dc597176"), new DateTime(2025, 10, 19, 2, 41, 33, 277, DateTimeKind.Local).AddTicks(9842), "$2a$11$taGFeB0GDC3BxKHpsiVbfu.PG2/C0mgtabKQqgqjb9U8/7XfWJY7W" });

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "KayitTarihi", "OlusturmaTarihi" },
                values: new object[] { new DateTime(2025, 10, 19, 2, 41, 33, 115, DateTimeKind.Local).AddTicks(8506), new DateTime(2025, 10, 19, 2, 41, 33, 115, DateTimeKind.Local).AddTicks(8543) });

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "KayitTarihi", "OlusturmaTarihi" },
                values: new object[] { new DateTime(2025, 10, 19, 2, 41, 33, 115, DateTimeKind.Local).AddTicks(8545), new DateTime(2025, 10, 19, 2, 41, 33, 115, DateTimeKind.Local).AddTicks(8547) });

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "KayitTarihi", "OlusturmaTarihi" },
                values: new object[] { new DateTime(2025, 10, 19, 2, 41, 33, 115, DateTimeKind.Local).AddTicks(8548), new DateTime(2025, 10, 19, 2, 41, 33, 115, DateTimeKind.Local).AddTicks(8549) });
        }
    }
}
