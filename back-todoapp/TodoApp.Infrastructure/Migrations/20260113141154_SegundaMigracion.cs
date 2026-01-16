using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TodoApp.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SegundaMigracion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "fld_detalle",
                table: "tbl_tareas",
                type: "TEXT",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT");

            migrationBuilder.AddColumn<int>(
                name: "fld_id_actividad",
                table: "tbl_tareas",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "tbl_actividades",
                columns: table => new
                {
                    fld_id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    fld_nombre = table.Column<string>(type: "TEXT", maxLength: 70, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_actividades", x => x.fld_id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_tbl_tareas_fld_id_actividad",
                table: "tbl_tareas",
                column: "fld_id_actividad");

            migrationBuilder.AddForeignKey(
                name: "FK_tbl_tareas_tbl_actividades_fld_id_actividad",
                table: "tbl_tareas",
                column: "fld_id_actividad",
                principalTable: "tbl_actividades",
                principalColumn: "fld_id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tbl_tareas_tbl_actividades_fld_id_actividad",
                table: "tbl_tareas");

            migrationBuilder.DropTable(
                name: "tbl_actividades");

            migrationBuilder.DropIndex(
                name: "IX_tbl_tareas_fld_id_actividad",
                table: "tbl_tareas");

            migrationBuilder.DropColumn(
                name: "fld_id_actividad",
                table: "tbl_tareas");

            migrationBuilder.AlterColumn<string>(
                name: "fld_detalle",
                table: "tbl_tareas",
                type: "TEXT",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldNullable: true);
        }
    }
}
