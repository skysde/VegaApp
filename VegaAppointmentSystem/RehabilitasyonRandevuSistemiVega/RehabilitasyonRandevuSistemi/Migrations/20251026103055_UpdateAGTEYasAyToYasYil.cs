using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RehabilitasyonRandevuSistemi.Migrations
{
    /// <inheritdoc />
    public partial class UpdateAGTEYasAyToYasYil : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "YasAy",
                table: "AGTESimpleResults",
                newName: "YasYil");

            migrationBuilder.AlterColumn<string>(
                name: "Notlar",
                table: "AGTESimpleResults",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(2000)",
                oldMaxLength: 2000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Degerlendirmeler",
                table: "AGTESimpleResults",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(2000)",
                oldMaxLength: 2000,
                oldNullable: true);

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
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "YasYil",
                table: "AGTESimpleResults",
                newName: "YasAy");

            migrationBuilder.AlterColumn<string>(
                name: "Notlar",
                table: "AGTESimpleResults",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Degerlendirmeler",
                table: "AGTESimpleResults",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.UpdateData(
                table: "Kullanicilar",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "KayitTarihi", "KullaniciGuid", "ParolaHash" },
                values: new object[] { new DateTime(2025, 10, 26, 12, 13, 48, 568, DateTimeKind.Local).AddTicks(3823), new Guid("5406f417-37ae-4d74-90ad-7788fe9a9abf"), "$2a$11$yWJSi0Gmv8BQgJG4AIHWseek2QJl5qWGR9p3Wh5GWBu4.tvYFvkyK" });

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 1,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 26, 12, 13, 48, 708, DateTimeKind.Local).AddTicks(3756));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 2,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 26, 12, 13, 48, 708, DateTimeKind.Local).AddTicks(3759));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 3,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 26, 12, 13, 48, 708, DateTimeKind.Local).AddTicks(3762));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 4,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 26, 12, 13, 48, 708, DateTimeKind.Local).AddTicks(3764));

            migrationBuilder.UpdateData(
                table: "RandevuRenkAyarlari",
                keyColumn: "Id",
                keyValue: 9,
                column: "OlusturmaTarihi",
                value: new DateTime(2025, 10, 26, 12, 13, 48, 708, DateTimeKind.Local).AddTicks(3772));

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 1,
                column: "KayitTarihi",
                value: new DateTime(2025, 10, 26, 12, 13, 48, 568, DateTimeKind.Local).AddTicks(3631));

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 2,
                column: "KayitTarihi",
                value: new DateTime(2025, 10, 26, 12, 13, 48, 568, DateTimeKind.Local).AddTicks(3669));

            migrationBuilder.UpdateData(
                table: "Roller",
                keyColumn: "Id",
                keyValue: 3,
                column: "KayitTarihi",
                value: new DateTime(2025, 10, 26, 12, 13, 48, 568, DateTimeKind.Local).AddTicks(3672));
        }
    }
}
