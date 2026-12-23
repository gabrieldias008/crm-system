using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CRMSystem.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddIsSystemToInteractions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsSystem",
                table: "Interactions",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsSystem",
                table: "Interactions");
        }
    }
}
