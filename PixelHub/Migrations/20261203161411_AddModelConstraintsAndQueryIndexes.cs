using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PixelHub.Migrations
{
    /// <inheritdoc />
    public partial class AddModelConstraintsAndQueryIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Productos_Nombre",
                table: "Productos",
                column: "Nombre");

            migrationBuilder.CreateIndex(
                name: "IX_Productos_Precio",
                table: "Productos",
                column: "Precio");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Productos_Precio",
                table: "Productos",
                sql: "[Precio] > 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Productos_Stock",
                table: "Productos",
                sql: "[Stock] >= 0");

            migrationBuilder.CreateIndex(
                name: "IX_Eventos_Fecha",
                table: "Eventos",
                column: "Fecha");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Eventos_Aforo",
                table: "Eventos",
                sql: "[Aforo] > 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Eventos_PrecioInscripcion",
                table: "Eventos",
                sql: "[PrecioInscripcion] >= 0");

            migrationBuilder.CreateIndex(
                name: "IX_Clientes_FechaRegistro",
                table: "Clientes",
                column: "FechaRegistro");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Productos_Nombre",
                table: "Productos");

            migrationBuilder.DropIndex(
                name: "IX_Productos_Precio",
                table: "Productos");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Productos_Precio",
                table: "Productos");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Productos_Stock",
                table: "Productos");

            migrationBuilder.DropIndex(
                name: "IX_Eventos_Fecha",
                table: "Eventos");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Eventos_Aforo",
                table: "Eventos");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Eventos_PrecioInscripcion",
                table: "Eventos");

            migrationBuilder.DropIndex(
                name: "IX_Clientes_FechaRegistro",
                table: "Clientes");
        }
    }
}
