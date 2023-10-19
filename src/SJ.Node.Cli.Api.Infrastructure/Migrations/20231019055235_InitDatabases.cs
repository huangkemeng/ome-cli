using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SJ.Node.Cli.Api.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitDatabases : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Script",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "UniqueIdentifier", nullable: false),
                    CreatedOn = table.Column<DateTimeOffset>(type: "DateTimeOffset", nullable: false),
                    UpdatedOn = table.Column<DateTimeOffset>(type: "DateTimeOffset", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "UniqueIdentifier", nullable: true),
                    CreatedBy = table.Column<Guid>(type: "UniqueIdentifier", nullable: true),
                    Name = table.Column<string>(type: "NVarChar(100)", maxLength: 100, nullable: false),
                    Content = table.Column<string>(type: "NVarChar(100)", maxLength: 100, nullable: false),
                    Platform = table.Column<string>(type: "NVarChar(100)", maxLength: 100, nullable: true),
                    Label = table.Column<string>(type: "NVarChar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Script", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Template",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "UniqueIdentifier", nullable: false),
                    CreatedOn = table.Column<DateTimeOffset>(type: "DateTimeOffset", nullable: false),
                    UpdatedOn = table.Column<DateTimeOffset>(type: "DateTimeOffset", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "UniqueIdentifier", nullable: true),
                    CreatedBy = table.Column<Guid>(type: "UniqueIdentifier", nullable: true),
                    Name = table.Column<string>(type: "NVarChar(100)", maxLength: 100, nullable: false),
                    GitUrl = table.Column<string>(type: "NVarChar(100)", maxLength: 100, nullable: false),
                    Replaced = table.Column<string>(type: "NVarChar(100)", maxLength: 100, nullable: true),
                    SetupScriptFileName = table.Column<string>(type: "NVarChar(100)", maxLength: 100, nullable: true),
                    Label = table.Column<string>(type: "NVarChar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Template", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Script");

            migrationBuilder.DropTable(
                name: "Template");
        }
    }
}
