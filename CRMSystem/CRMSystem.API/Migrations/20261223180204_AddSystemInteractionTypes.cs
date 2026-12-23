using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CRMSystem.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddSystemInteractionTypes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "InteractionTypes",
                columns: new[] { "InteractionTypeId", "Name" },
                values: new object[,]
                {
                    { 5, "Mudança de fase" },
                    { 6, "Reatribuição" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "InteractionTypes",
                keyColumn: "InteractionTypeId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "InteractionTypes",
                keyColumn: "InteractionTypeId",
                keyValue: 6);
        }
    }
}
