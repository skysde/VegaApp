using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RehabilitasyonRandevuSistemi.Migrations
{
    /// <inheritdoc />
    public partial class AddAyrilmaGecmisiIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AyrilmaGecmisi_Kullanicilar_TekrarAktifEdenKullaniciId",
                table: "AyrilmaGecmisi");

            migrationBuilder.DropIndex(
                name: "IX_AyrilmaGecmisi_TekrarAktifEdenKullaniciId",
                table: "AyrilmaGecmisi");

            migrationBuilder.DropColumn(
                name: "IstenAyrilmaTarihi",
                table: "Personeller");

            migrationBuilder.DropColumn(
                name: "Durum",
                table: "AyrilmaGecmisi");

            migrationBuilder.DropColumn(
                name: "TekrarAktifEdenKullaniciId",
                table: "AyrilmaGecmisi");

            migrationBuilder.DropColumn(
                name: "TekrarAktifEdilmeTarihi",
                table: "AyrilmaGecmisi");

            migrationBuilder.DropColumn(
                name: "TekrarAktifEtmeNedeni",
                table: "AyrilmaGecmisi");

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

            migrationBuilder.CreateIndex(
                name: "IX_AyrilmaGecmisi_AyrilmaTarihi",
                table: "AyrilmaGecmisi",
                column: "AyrilmaTarihi");

            migrationBuilder.CreateIndex(
                name: "IX_AyrilmaGecmisi_EntityId_EntityType",
                table: "AyrilmaGecmisi",
                columns: new[] { "EntityId", "EntityType" });

            migrationBuilder.CreateIndex(
                name: "IX_AyrilmaGecmisi_EntityType",
                table: "AyrilmaGecmisi",
                column: "EntityType");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_AyrilmaGecmisi_AyrilmaTarihi",
                table: "AyrilmaGecmisi");

            migrationBuilder.DropIndex(
                name: "IX_AyrilmaGecmisi_EntityId_EntityType",
                table: "AyrilmaGecmisi");

            migrationBuilder.DropIndex(
                name: "IX_AyrilmaGecmisi_EntityType",
                table: "AyrilmaGecmisi");

            migrationBuilder.AddColumn<DateTime>(
                name: "IstenAyrilmaTarihi",
                table: "Personeller",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Durum",
                table: "AyrilmaGecmisi",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TekrarAktifEdenKullaniciId",
                table: "AyrilmaGecmisi",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "TekrarAktifEdilmeTarihi",
                table: "AyrilmaGecmisi",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TekrarAktifEtmeNedeni",
                table: "AyrilmaGecmisi",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Kullanicilar",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "KayitTarihi", "KullaniciGuid", "OlusturmaTarihi", "ParolaHash" },
                values: new object[] { new DateTime(2025, 10, 19, 0, 5, 9, 215, DateTimeKind.Local).AddTicks(3999), new Guid("eaafe49a-895e-4294-803a-ca18362aaa64"), new DateTime(2025, 10, 19, 0, 5, 9, 403, DateTimeKind.Local).AddTicks(9838), "$2a$11$3dM7C9mMj4VRPfGBlGIAFepGPEirVG.BUoSryZDJzD0c.wfW.Q6Ku" });

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "KayitTarihi", "OlusturmaTarihi" },
                values: new object[] { new DateTime(2025, 10, 19, 0, 5, 9, 215, DateTimeKind.Local).AddTicks(3770), new DateTime(2025, 10, 19, 0, 5, 9, 215, DateTimeKind.Local).AddTicks(3795) });

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "KayitTarihi", "OlusturmaTarihi" },
                values: new object[] { new DateTime(2025, 10, 19, 0, 5, 9, 215, DateTimeKind.Local).AddTicks(3798), new DateTime(2025, 10, 19, 0, 5, 9, 215, DateTimeKind.Local).AddTicks(3800) });

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "KayitTarihi", "OlusturmaTarihi" },
                values: new object[] { new DateTime(2025, 10, 19, 0, 5, 9, 215, DateTimeKind.Local).AddTicks(3800), new DateTime(2025, 10, 19, 0, 5, 9, 215, DateTimeKind.Local).AddTicks(3801) });

            migrationBuilder.CreateIndex(
                name: "IX_AyrilmaGecmisi_TekrarAktifEdenKullaniciId",
                table: "AyrilmaGecmisi",
                column: "TekrarAktifEdenKullaniciId");

            migrationBuilder.AddForeignKey(
                name: "FK_AyrilmaGecmisi_Kullanicilar_TekrarAktifEdenKullaniciId",
                table: "AyrilmaGecmisi",
                column: "TekrarAktifEdenKullaniciId",
                principalTable: "Kullanicilar",
                principalColumn: "Id");
        }
    }
}
