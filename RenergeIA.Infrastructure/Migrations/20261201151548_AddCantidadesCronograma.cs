using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace RenergeIA.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddCantidadesCronograma : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CambiosCantidadActividad",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ProyectoId = table.Column<int>(type: "integer", nullable: false),
                    CodigoWBS = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    ActividadWBSId = table.Column<int>(type: "integer", nullable: true),
                    CantidadAnterior = table.Column<decimal>(type: "numeric(18,4)", nullable: true),
                    CantidadNueva = table.Column<decimal>(type: "numeric(18,4)", nullable: true),
                    UnidadAnterior = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    UnidadNueva = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    Fuente = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Origen = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Regla = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    Archivo = table.Column<string>(type: "character varying(260)", maxLength: 260, nullable: true),
                    FilasExcel = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    RevisionIngenieria = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: true),
                    RevisionConstruccion = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: true),
                    Motivo = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    Usuario = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    AvanceAnterior = table.Column<decimal>(type: "numeric(9,4)", nullable: true),
                    AvanceNuevo = table.Column<decimal>(type: "numeric(9,4)", nullable: true),
                    FechaCreacion = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    FechaModificacion = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CambiosCantidadActividad", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CambiosCantidadActividad_Proyectos_ProyectoId",
                        column: x => x.ProyectoId,
                        principalTable: "Proyectos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EquivalenciasCantidad",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ProyectoId = table.Column<int>(type: "integer", nullable: false),
                    ClaveFila = table.Column<string>(type: "character varying(600)", maxLength: 600, nullable: false),
                    CodigoWBS = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    AsignadoPor = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    FechaCreacion = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    FechaModificacion = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EquivalenciasCantidad", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EquivalenciasCantidad_Proyectos_ProyectoId",
                        column: x => x.ProyectoId,
                        principalTable: "Proyectos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CambiosCantidadActividad_ProyectoId_CodigoWBS",
                table: "CambiosCantidadActividad",
                columns: new[] { "ProyectoId", "CodigoWBS" });

            migrationBuilder.CreateIndex(
                name: "IX_EquivalenciasCantidad_ProyectoId_ClaveFila",
                table: "EquivalenciasCantidad",
                columns: new[] { "ProyectoId", "ClaveFila" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CambiosCantidadActividad");

            migrationBuilder.DropTable(
                name: "EquivalenciasCantidad");
        }
    }
}
