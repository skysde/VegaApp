using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RehabilitasyonRandevuSistemi.Migrations
{
    /// <inheritdoc />
    public partial class RemoveAGTEAnnotations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Notlar",
                table: "Randevular",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Notlar",
                table: "Randevular");

            migrationBuilder.UpdateData(
                table: "Kullanicilar",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "KayitTarihi", "KullaniciGuid", "ParolaHash" },
                values: new object[] { new DateTime(2025, 10, 25, 16, 46, 2, 838, DateTimeKind.Local).AddTicks(9274), new Guid("b360cde6-23b1-4a26-9b9e-6b3d01cdbd5c"), "$2a$11$o1K15EF5a2vvGBxqNTukZOktvwd7Ayq4k8C4tJa1McTvvYsMmCBmi" });

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 1,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 25, 16, 46, 2, 951, DateTimeKind.Local).AddTicks(9156));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 2,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 25, 16, 46, 2, 951, DateTimeKind.Local).AddTicks(9158));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 3,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 25, 16, 46, 2, 951, DateTimeKind.Local).AddTicks(9160));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 4,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 25, 16, 46, 2, 951, DateTimeKind.Local).AddTicks(9211));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 9,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 25, 16, 46, 2, 951, DateTimeKind.Local).AddTicks(9213));

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 1,
                column: "KayitTarihi",
                value: new DateTime(2025, 10, 25, 16, 46, 2, 838, DateTimeKind.Local).AddTicks(9158));

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 2,
                column: "KayitTarihi",
                value: new DateTime(2025, 10, 25, 16, 46, 2, 838, DateTimeKind.Local).AddTicks(9173));

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 3,
                column: "KayitTarihi",
                value: new DateTime(2025, 10, 25, 16, 46, 2, 838, DateTimeKind.Local).AddTicks(9174));
        }
    }
}
