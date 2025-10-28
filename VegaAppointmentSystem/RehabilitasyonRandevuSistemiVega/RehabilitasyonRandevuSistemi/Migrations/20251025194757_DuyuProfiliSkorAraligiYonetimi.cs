using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RehabilitasyonRandevuSistemi.Migrations
{
    /// <inheritdoc />
    public partial class DuyuProfiliSkorAraligiYonetimi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DuyuProfiliSkorAraligiYonetimleri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KategoriAdi = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    AltParametreAdi = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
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
                    Aktif = table.Column<bool>(type: "bit", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellemeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DuyuProfiliSkorAraligiYonetimleri", x => x.Id);
                });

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
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DuyuProfiliSkorAraligiYonetimleri");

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
        }
    }
}
