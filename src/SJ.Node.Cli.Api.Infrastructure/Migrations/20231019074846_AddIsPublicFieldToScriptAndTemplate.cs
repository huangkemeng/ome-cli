using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SJ.Node.Cli.Api.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddIsPublicFieldToScriptAndTemplate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsPublic",
                table: "Template",
                type: "Bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsPublic",
                table: "Script",
                type: "Bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsPublic",
                table: "Template");

            migrationBuilder.DropColumn(
                name: "IsPublic",
                table: "Script");
        }
    }
}
