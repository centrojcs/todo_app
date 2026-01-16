using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TodoApp.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tbl_tipo_estado",
                columns: table => new
                {
                    fld_id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    fld_nombre = table.Column<string>(type: "TEXT", maxLength: 70, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_tipo_estado", x => x.fld_id);
                });

            migrationBuilder.CreateTable(
                name: "tbl_tareas",
                columns: table => new
                {
                    fld_id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    fld_nombre = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                    fld_detalle = table.Column<string>(type: "TEXT", nullable: false),
                    fld_id_tipo_estado = table.Column<int>(type: "INTEGER", nullable: false),
                    fld_prioridad = table.Column<string>(type: "TEXT", nullable: false),
                    fld_fecha_alta = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_tareas", x => x.fld_id);
                    table.ForeignKey(
                        name: "FK_tbl_tareas_tbl_tipo_estado_fld_id_tipo_estado",
                        column: x => x.fld_id_tipo_estado,
                        principalTable: "tbl_tipo_estado",
                        principalColumn: "fld_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tbl_historial_cambios",
                columns: table => new
                {
                    fld_id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    fld_id_tarea = table.Column<int>(type: "INTEGER", nullable: false),
                    fld_id_tipo_estado_anterior = table.Column<int>(type: "INTEGER", nullable: true),
                    fld_id_tipo_estado_actual = table.Column<int>(type: "INTEGER", nullable: false),
                    fld_fecha_alta = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_historial_cambios", x => x.fld_id);
                    table.ForeignKey(
                        name: "FK_tbl_historial_cambios_tbl_tareas_fld_id_tarea",
                        column: x => x.fld_id_tarea,
                        principalTable: "tbl_tareas",
                        principalColumn: "fld_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tbl_historial_cambios_tbl_tipo_estado_fld_id_tipo_estado_actual",
                        column: x => x.fld_id_tipo_estado_actual,
                        principalTable: "tbl_tipo_estado",
                        principalColumn: "fld_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tbl_historial_cambios_tbl_tipo_estado_fld_id_tipo_estado_anterior",
                        column: x => x.fld_id_tipo_estado_anterior,
                        principalTable: "tbl_tipo_estado",
                        principalColumn: "fld_id");
                });

            migrationBuilder.InsertData(
                table: "tbl_tipo_estado",
                columns: new[] { "fld_id", "fld_nombre" },
                values: new object[,]
                {
                    { 1, "Pendiente" },
                    { 2, "En Progreso" },
                    { 3, "Completada" },
                    { 4, "Cancelada" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_tbl_historial_cambios_fld_id_tarea",
                table: "tbl_historial_cambios",
                column: "fld_id_tarea");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_historial_cambios_fld_id_tipo_estado_actual",
                table: "tbl_historial_cambios",
                column: "fld_id_tipo_estado_actual");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_historial_cambios_fld_id_tipo_estado_anterior",
                table: "tbl_historial_cambios",
                column: "fld_id_tipo_estado_anterior");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_tareas_fld_id_tipo_estado",
                table: "tbl_tareas",
                column: "fld_id_tipo_estado");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tbl_historial_cambios");

            migrationBuilder.DropTable(
                name: "tbl_tareas");

            migrationBuilder.DropTable(
                name: "tbl_tipo_estado");
        }
    }
}
