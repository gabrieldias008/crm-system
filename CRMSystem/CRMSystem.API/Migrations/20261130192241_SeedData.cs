using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CRMSystem.Api.Migrations
{
    /// <inheritdoc />
    public partial class SeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Areas",
                columns: new[] { "AreaId", "AreaName" },
                values: new object[,]
                {
                    { 1, "Tecnologia" },
                    { 2, "Saúde" },
                    { 3, "Educação" },
                    { 4, "Comércio" },
                    { 5, "Indústria" },
                    { 6, "Serviços" },
                    { 7, "Outro" }
                });

            migrationBuilder.InsertData(
                table: "InteractionTypes",
                columns: new[] { "InteractionTypeId", "Name" },
                values: new object[,]
                {
                    { 1, "Chamada" },
                    { 2, "Email" },
                    { 3, "Reunião" },
                    { 4, "Nota" }
                });

            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "RoleId", "RoleName" },
                values: new object[,]
                {
                    { 1, "Gestor" },
                    { 2, "Comercial" }
                });

            migrationBuilder.InsertData(
                table: "Stages",
                columns: new[] { "StageId", "Name", "Position" },
                values: new object[,]
                {
                    { 1, "Novo", 1 },
                    { 2, "Contactado", 2 },
                    { 3, "Proposta", 3 },
                    { 4, "Negociação", 4 },
                    { 5, "Ganho", 5 },
                    { 6, "Perdido", 6 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Areas",
                keyColumn: "AreaId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Areas",
                keyColumn: "AreaId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Areas",
                keyColumn: "AreaId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Areas",
                keyColumn: "AreaId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Areas",
                keyColumn: "AreaId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Areas",
                keyColumn: "AreaId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Areas",
                keyColumn: "AreaId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "InteractionTypes",
                keyColumn: "InteractionTypeId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "InteractionTypes",
                keyColumn: "InteractionTypeId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "InteractionTypes",
                keyColumn: "InteractionTypeId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "InteractionTypes",
                keyColumn: "InteractionTypeId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "RoleId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "RoleId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Stages",
                keyColumn: "StageId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Stages",
                keyColumn: "StageId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Stages",
                keyColumn: "StageId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Stages",
                keyColumn: "StageId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Stages",
                keyColumn: "StageId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Stages",
                keyColumn: "StageId",
                keyValue: 6);
        }
    }
}
