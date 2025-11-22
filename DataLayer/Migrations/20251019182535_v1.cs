using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataLayer.Migrations
{
    /// <inheritdoc />
    public partial class v1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ActiveCode",
                schema: "Users",
                table: "Users",
                newName: "SmsCode");

            migrationBuilder.AddColumn<DateTime>(
                name: "LastSmsCodeTime",
                schema: "Users",
                table: "Users",
                type: "datetime2",
                nullable: true);

            migrationBuilder.UpdateData(
                schema: "Users",
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedDate", "LastSmsCodeTime", "SmsCode" },
                values: new object[] { new DateTime(2025, 10, 19, 21, 55, 30, 811, DateTimeKind.Local).AddTicks(9002), null, null });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LastSmsCodeTime",
                schema: "Users",
                table: "Users");

            migrationBuilder.RenameColumn(
                name: "SmsCode",
                schema: "Users",
                table: "Users",
                newName: "ActiveCode");

            migrationBuilder.UpdateData(
                schema: "Users",
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ActiveCode", "CreatedDate" },
                values: new object[] { "1234", new DateTime(2025, 10, 11, 20, 5, 46, 146, DateTimeKind.Local).AddTicks(5946) });
        }
    }
}
