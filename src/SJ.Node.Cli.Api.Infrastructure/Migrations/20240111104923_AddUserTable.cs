using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SJ.Node.Cli.Api.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddUserTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "AllowOthersViewContent",
                table: "Script",
                type: "Bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "Language",
                table: "Script",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "User",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "UniqueIdentifier", nullable: false),
                    Username = table.Column<string>(type: "NVarChar(100)", maxLength: 100, nullable: false),
                    Password = table.Column<string>(type: "NVarChar(500)", maxLength: 500, nullable: false),
                    Enable = table.Column<bool>(type: "Bit", nullable: false),
                    CreatedOn = table.Column<DateTimeOffset>(type: "DateTimeOffset", nullable: false),
                    UpdatedOn = table.Column<DateTimeOffset>(type: "DateTimeOffset", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "UniqueIdentifier", nullable: true),
                    CreatedBy = table.Column<Guid>(type: "UniqueIdentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_User", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "User");

            migrationBuilder.DropColumn(
                name: "AllowOthersViewContent",
                table: "Script");

            migrationBuilder.DropColumn(
                name: "Language",
                table: "Script");
        }
    }
}
