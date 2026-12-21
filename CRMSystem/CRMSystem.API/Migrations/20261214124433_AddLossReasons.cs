using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CRMSystem.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddLossReasons : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "LossReasonId",
                table: "Opportunities",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "LossReasons",
                columns: table => new
                {
                    LossReasonId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LossReasons", x => x.LossReasonId);
                });

            migrationBuilder.InsertData(
                table: "LossReasons",
                columns: new[] { "LossReasonId", "IsActive", "Name" },
                values: new object[,]
                {
                    { 1, true, "Preço" },
                    { 2, true, "Concorrente" },
                    { 3, true, "Sem resposta" },
                    { 4, true, "Outro" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Opportunities_LossReasonId",
                table: "Opportunities",
                column: "LossReasonId");

            migrationBuilder.AddForeignKey(
                name: "FK_Opportunities_LossReasons_LossReasonId",
                table: "Opportunities",
                column: "LossReasonId",
                principalTable: "LossReasons",
                principalColumn: "LossReasonId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Opportunities_LossReasons_LossReasonId",
                table: "Opportunities");

            migrationBuilder.DropTable(
                name: "LossReasons");

            migrationBuilder.DropIndex(
                name: "IX_Opportunities_LossReasonId",
                table: "Opportunities");

            migrationBuilder.DropColumn(
                name: "LossReasonId",
                table: "Opportunities");
        }
    }
}
