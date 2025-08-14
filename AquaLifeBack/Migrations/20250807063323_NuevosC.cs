using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AquaLifeBack.Migrations
{
    /// <inheritdoc />
    public partial class NuevosC : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Comentarios",
                table: "Cotizaciones",
                newName: "ProductoNombre");

            migrationBuilder.RenameColumn(
                name: "AreaM2",
                table: "Cotizaciones",
                newName: "PrecioFinal");

            migrationBuilder.AddColumn<string>(
                name: "EstadoCotizacion",
                table: "Cotizaciones",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EstadoCotizacion",
                table: "Cotizaciones");

            migrationBuilder.RenameColumn(
                name: "ProductoNombre",
                table: "Cotizaciones",
                newName: "Comentarios");

            migrationBuilder.RenameColumn(
                name: "PrecioFinal",
                table: "Cotizaciones",
                newName: "AreaM2");
        }
    }
}
