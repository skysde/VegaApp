using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RehabilitasyonRandevuSistemi.Migrations
{
    /// <inheritdoc />
    public partial class RemoveTerapistIdAndUcretFromDanisan : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Danisanlar_Terapistler_TerapistId",
                table: "Danisanlar");

            migrationBuilder.DropColumn(
                name: "Ucret",
                table: "Danisanlar");

            migrationBuilder.AlterColumn<int>(
                name: "TerapistId",
                table: "Danisanlar",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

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

            migrationBuilder.AddForeignKey(
                name: "FK_Danisanlar_Terapistler_TerapistId",
                table: "Danisanlar",
                column: "TerapistId",
                principalTable: "Terapistler",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Danisanlar_Terapistler_TerapistId",
                table: "Danisanlar");

            migrationBuilder.AlterColumn<int>(
                name: "TerapistId",
                table: "Danisanlar",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Ucret",
                table: "Danisanlar",
                type: "decimal(10,2)",
                precision: 10,
                scale: 2,
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Kullanicilar",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "KayitTarihi", "KullaniciGuid", "OlusturmaTarihi", "ParolaHash" },
                values: new object[] { new DateTime(2025, 10, 18, 2, 58, 0, 933, DateTimeKind.Local).AddTicks(7117), new Guid("6e66c9c9-c48d-4b5c-8414-14a133c08df5"), new DateTime(2025, 10, 18, 2, 58, 1, 46, DateTimeKind.Local).AddTicks(816), "$2a$11$sz2rw7qhbW8Tj8k0cRWYPObWKIokD92O7xKXi.BujWXzRqPuKEuLm" });

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "KayitTarihi", "OlusturmaTarihi" },
                values: new object[] { new DateTime(2025, 10, 18, 2, 58, 0, 933, DateTimeKind.Local).AddTicks(6553), new DateTime(2025, 10, 18, 2, 58, 0, 933, DateTimeKind.Local).AddTicks(6594) });

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "KayitTarihi", "OlusturmaTarihi" },
                values: new object[] { new DateTime(2025, 10, 18, 2, 58, 0, 933, DateTimeKind.Local).AddTicks(6596), new DateTime(2025, 10, 18, 2, 58, 0, 933, DateTimeKind.Local).AddTicks(6597) });

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "KayitTarihi", "OlusturmaTarihi" },
                values: new object[] { new DateTime(2025, 10, 18, 2, 58, 0, 933, DateTimeKind.Local).AddTicks(6598), new DateTime(2025, 10, 18, 2, 58, 0, 933, DateTimeKind.Local).AddTicks(6599) });

            migrationBuilder.AddForeignKey(
                name: "FK_Danisanlar_Terapistler_TerapistId",
                table: "Danisanlar",
                column: "TerapistId",
                principalTable: "Terapistler",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
