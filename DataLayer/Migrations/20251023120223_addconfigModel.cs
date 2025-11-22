using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataLayer.Migrations
{
    /// <inheritdoc />
    public partial class addconfigModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "Configs");

            migrationBuilder.CreateTable(
                name: "Configs",
                schema: "Configs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ContactUsPageFormTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ContactUsPageFormSubTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ContactUsMetaTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ContactUsMetaDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ContactUsIndexPage = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ContactUsFollow = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TellPhone = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WorkDateTime = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MapLocation = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Modified = table.Column<bool>(type: "bit", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Removed = table.Column<bool>(type: "bit", nullable: false),
                    RemovedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Configs", x => x.Id);
                });

            migrationBuilder.UpdateData(
                schema: "Users",
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2025, 10, 23, 15, 32, 19, 748, DateTimeKind.Local).AddTicks(6240));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Configs",
                schema: "Configs");

            migrationBuilder.UpdateData(
                schema: "Users",
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2025, 10, 19, 21, 55, 30, 811, DateTimeKind.Local).AddTicks(9002));
        }
    }
}
