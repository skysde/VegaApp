using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RehabilitasyonRandevuSistemi.Migrations
{
    /// <inheritdoc />
    public partial class RemoveFaturaNoFromGider : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Giderler_GiderKategorileri_GiderKategorisiId",
                table: "Giderler");

            migrationBuilder.DropTable(
                name: "Gelirler");

            migrationBuilder.DropTable(
                name: "GelirKategorileri");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                table: "Odemeler");

            migrationBuilder.DropColumn(
                name: "FaturaNo",
                table: "Giderler");

            migrationBuilder.AlterColumn<DateTime>(
                name: "KayitTarihi",
                table: "Giderler",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETDATE()",
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<DateTime>(
                name: "KayitTarihi",
                table: "GiderKategorileri",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETDATE()",
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.UpdateData(
                table: "Kullanicilar",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "KayitTarihi", "KullaniciGuid", "ParolaHash" },
                values: new object[] { new DateTime(2025, 10, 22, 21, 32, 20, 892, DateTimeKind.Local).AddTicks(2318), new Guid("da5858e5-7e38-4fee-9224-c76062d2c567"), "$2a$11$7bf6qaXqXAQdsWSAvsyE6uGwFiaFaDW/tuXq4shseHgZDdWByjcVO" });

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 1,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 22, 21, 32, 21, 4, DateTimeKind.Local).AddTicks(9610));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 2,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 22, 21, 32, 21, 4, DateTimeKind.Local).AddTicks(9612));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 3,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 22, 21, 32, 21, 4, DateTimeKind.Local).AddTicks(9614));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 4,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 22, 21, 32, 21, 4, DateTimeKind.Local).AddTicks(9616));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 9,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 22, 21, 32, 21, 4, DateTimeKind.Local).AddTicks(9622));

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 1,
                column: "KayitTarihi",
                value: new DateTime(2025, 10, 22, 21, 32, 20, 892, DateTimeKind.Local).AddTicks(2200));

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 2,
                column: "KayitTarihi",
                value: new DateTime(2025, 10, 22, 21, 32, 20, 892, DateTimeKind.Local).AddTicks(2217));

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 3,
                column: "KayitTarihi",
                value: new DateTime(2025, 10, 22, 21, 32, 20, 892, DateTimeKind.Local).AddTicks(2219));

            migrationBuilder.CreateIndex(
                name: "IX_Giderler_OdendiMi",
                table: "Giderler",
                column: "OdendiMi");

            migrationBuilder.CreateIndex(
                name: "IX_Giderler_Tarih",
                table: "Giderler",
                column: "Tarih");

            migrationBuilder.CreateIndex(
                name: "IX_GiderKategorileri_Ad",
                table: "GiderKategorileri",
                column: "Ad",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_GiderKategorileri_AktifMi",
                table: "GiderKategorileri",
                column: "AktifMi");

            migrationBuilder.AddForeignKey(
                name: "FK_Giderler_GiderKategorileri_GiderKategorisiId",
                table: "Giderler",
                column: "GiderKategorisiId",
                principalTable: "GiderKategorileri",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Giderler_GiderKategorileri_GiderKategorisiId",
                table: "Giderler");

            migrationBuilder.DropIndex(
                name: "IX_Giderler_OdendiMi",
                table: "Giderler");

            migrationBuilder.DropIndex(
                name: "IX_Giderler_Tarih",
                table: "Giderler");

            migrationBuilder.DropIndex(
                name: "IX_GiderKategorileri_Ad",
                table: "GiderKategorileri");

            migrationBuilder.DropIndex(
                name: "IX_GiderKategorileri_AktifMi",
                table: "GiderKategorileri");

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                table: "Odemeler",
                type: "rowversion",
                rowVersion: true,
                nullable: false,
                defaultValue: new byte[0]);

            migrationBuilder.AlterColumn<DateTime>(
                name: "KayitTarihi",
                table: "Giderler",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldDefaultValueSql: "GETDATE()");

            migrationBuilder.AddColumn<string>(
                name: "FaturaNo",
                table: "Giderler",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "KayitTarihi",
                table: "GiderKategorileri",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldDefaultValueSql: "GETDATE()");

            migrationBuilder.CreateTable(
                name: "GelirKategorileri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Aciklama = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Ad = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false),
                    GuncellenmeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    GuncelleyenKullaniciId = table.Column<int>(type: "int", nullable: true),
                    KayitTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    OlusturanKullaniciId = table.Column<int>(type: "int", nullable: true),
                    RenkKodu = table.Column<string>(type: "nvarchar(7)", maxLength: 7, nullable: true),
                    SistemVarsayilaniMi = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GelirKategorileri", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Gelirler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GelirKategorisiId = table.Column<int>(type: "int", nullable: false),
                    Aciklama = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false),
                    GuncellenmeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    GuncelleyenKullaniciId = table.Column<int>(type: "int", nullable: true),
                    KayitTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Not = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    OlusturanKullaniciId = table.Column<int>(type: "int", nullable: true),
                    ReferansNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Tarih = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Tutar = table.Column<decimal>(type: "decimal(10,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Gelirler", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Gelirler_GelirKategorileri_GelirKategorisiId",
                        column: x => x.GelirKategorisiId,
                        principalTable: "GelirKategorileri",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "Kullanicilar",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "KayitTarihi", "KullaniciGuid", "ParolaHash" },
                values: new object[] { new DateTime(2025, 10, 22, 15, 59, 12, 586, DateTimeKind.Local).AddTicks(3238), new Guid("c9775e95-85dc-44e0-a661-21099d128312"), "$2a$11$Z8HaT.Pu5MQDqgZmRmvYXOx0MVRxhBJ02eYsJKJQ25xg93cbHWKXe" });

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 1,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 22, 15, 59, 12, 699, DateTimeKind.Local).AddTicks(9811));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 2,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 22, 15, 59, 12, 699, DateTimeKind.Local).AddTicks(9813));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 3,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 22, 15, 59, 12, 699, DateTimeKind.Local).AddTicks(9815));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 4,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 22, 15, 59, 12, 699, DateTimeKind.Local).AddTicks(9817));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 9,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 22, 15, 59, 12, 699, DateTimeKind.Local).AddTicks(9821));

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 1,
                column: "KayitTarihi",
                value: new DateTime(2025, 10, 22, 15, 59, 12, 586, DateTimeKind.Local).AddTicks(3061));

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 2,
                column: "KayitTarihi",
                value: new DateTime(2025, 10, 22, 15, 59, 12, 586, DateTimeKind.Local).AddTicks(3082));

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 3,
                column: "KayitTarihi",
                value: new DateTime(2025, 10, 22, 15, 59, 12, 586, DateTimeKind.Local).AddTicks(3084));

            migrationBuilder.CreateIndex(
                name: "IX_Gelirler_GelirKategorisiId",
                table: "Gelirler",
                column: "GelirKategorisiId");

            migrationBuilder.AddForeignKey(
                name: "FK_Giderler_GiderKategorileri_GiderKategorisiId",
                table: "Giderler",
                column: "GiderKategorisiId",
                principalTable: "GiderKategorileri",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
