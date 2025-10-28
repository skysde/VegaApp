using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RehabilitasyonRandevuSistemi.Migrations
{
    /// <inheritdoc />
    public partial class AddAyrilmaIslemFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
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
        }
    }
}
