using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RehabilitasyonRandevuSistemi.Migrations
{
    /// <inheritdoc />
    public partial class PersonelKategorisiStringType : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RandevuRenkAyarlari_Kullanicilar_OlusturanKullaniciId",
                table: "RandevuRenkAyarlari");

            migrationBuilder.DropIndex(
                name: "IX_RandevuRenkAyarlari_OlusturanKullaniciId",
                table: "RandevuRenkAyarlari");

            migrationBuilder.DeleteData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DropColumn(
                name: "OlusturanKullaniciId",
                table: "RandevuRenkAyarlari");

            migrationBuilder.AlterColumn<string>(
                name: "Aciklama",
                table: "RandevuRenkAyarlari",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PersonelKategorisi",
                table: "Personeller",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.UpdateData(
                table: "Kullanicilar",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "KayitTarihi", "KullaniciGuid", "ParolaHash" },
                values: new object[] { new DateTime(2025, 10, 21, 23, 51, 5, 201, DateTimeKind.Local).AddTicks(6482), new Guid("979f799e-4675-4d52-ac39-a43b254dd3f5"), "$2a$11$XNSRUXqDZJwz2dsPSuhSHuyhAZaBiv9B5MNr1OjuJyIixjx6OJT7u" });

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 1,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 21, 23, 51, 5, 360, DateTimeKind.Local).AddTicks(987));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 2,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 21, 23, 51, 5, 360, DateTimeKind.Local).AddTicks(991));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 3,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 21, 23, 51, 5, 360, DateTimeKind.Local).AddTicks(993));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 4,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 21, 23, 51, 5, 360, DateTimeKind.Local).AddTicks(995));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Aciklama", "OlusturmaTarihi", "RenkKodu" },
                values: new object[] { "Değerlendirme danışanı - Turuncu (Özel)", new DateTime(2025, 10, 21, 23, 51, 5, 360, DateTimeKind.Local).AddTicks(996), "#FF6B35" });

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 1,
                column: "KayitTarihi",
                value: new DateTime(2025, 10, 21, 23, 51, 5, 201, DateTimeKind.Local).AddTicks(6252));

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 2,
                column: "KayitTarihi",
                value: new DateTime(2025, 10, 21, 23, 51, 5, 201, DateTimeKind.Local).AddTicks(6273));

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 3,
                column: "KayitTarihi",
                value: new DateTime(2025, 10, 21, 23, 51, 5, 201, DateTimeKind.Local).AddTicks(6274));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Aciklama",
                table: "RandevuRenkAyarlari",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "OlusturanKullaniciId",
                table: "RandevuRenkAyarlari",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "PersonelKategorisi",
                table: "Personeller",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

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
                columns: new[] { "OlusturanKullaniciId", "OlusturmaTarihi" },
                values: new object[] { null, new DateTime(2025, 10, 21, 9, 33, 47, 412, DateTimeKind.Local).AddTicks(2371) });

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "OlusturanKullaniciId", "OlusturmaTarihi" },
                values: new object[] { null, new DateTime(2025, 10, 21, 9, 33, 47, 412, DateTimeKind.Local).AddTicks(2374) });

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "OlusturanKullaniciId", "OlusturmaTarihi" },
                values: new object[] { null, new DateTime(2025, 10, 21, 9, 33, 47, 412, DateTimeKind.Local).AddTicks(2376) });

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "OlusturanKullaniciId", "OlusturmaTarihi" },
                values: new object[] { null, new DateTime(2025, 10, 21, 9, 33, 47, 412, DateTimeKind.Local).AddTicks(2409) });

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Aciklama", "OlusturanKullaniciId", "OlusturmaTarihi", "RenkKodu" },
                values: new object[] { "Değerlendirme danışanı - Turuncu", null, new DateTime(2025, 10, 21, 9, 33, 47, 412, DateTimeKind.Local).AddTicks(2411), "#FFA726" });

            migrationBuilder.InsertData(
                table: "RandevuRenkAyarlari",
                columns: new[] { "Id", "Aciklama", "AktifMi", "DegerId", "GuncellenmeTarihi", "GuncelleyenKullaniciId", "OlusturanKullaniciId", "OlusturmaTarihi", "RenkKodu", "RenkTipi", "SistemVarsayilanMi" },
                values: new object[] { 10, "Devamlı danışan - Yeşil", true, 1, null, null, null, new DateTime(2025, 10, 21, 9, 33, 47, 412, DateTimeKind.Local).AddTicks(2412), "#66BB6A", "DanisanTipi", true });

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
                name: "IX_RandevuRenkAyarlari_OlusturanKullaniciId",
                table: "RandevuRenkAyarlari",
                column: "OlusturanKullaniciId");

            migrationBuilder.AddForeignKey(
                name: "FK_RandevuRenkAyarlari_Kullanicilar_OlusturanKullaniciId",
                table: "RandevuRenkAyarlari",
                column: "OlusturanKullaniciId",
                principalTable: "Kullanicilar",
                principalColumn: "Id");
        }
    }
}
