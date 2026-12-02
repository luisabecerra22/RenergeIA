using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RenergeIA.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddProyectoGeneral : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "EsGeneral",
                table: "Proyectos",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "ProyectoGeneralId",
                table: "Proyectos",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Proyectos_ProyectoGeneralId",
                table: "Proyectos",
                column: "ProyectoGeneralId");

            migrationBuilder.AddForeignKey(
                name: "FK_Proyectos_Proyectos_ProyectoGeneralId",
                table: "Proyectos",
                column: "ProyectoGeneralId",
                principalTable: "Proyectos",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Proyectos_Proyectos_ProyectoGeneralId",
                table: "Proyectos");

            migrationBuilder.DropIndex(
                name: "IX_Proyectos_ProyectoGeneralId",
                table: "Proyectos");

            migrationBuilder.DropColumn(
                name: "EsGeneral",
                table: "Proyectos");

            migrationBuilder.DropColumn(
                name: "ProyectoGeneralId",
                table: "Proyectos");
        }
    }
}
