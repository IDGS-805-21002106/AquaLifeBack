using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AquaLifeBack.Migrations
{
    /// <inheritdoc />
    public partial class AddUsuarioIdColumnOnly : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "UsuarioId",
                table: "Cotizaciones",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UsuarioId",
                table: "Cotizaciones");
        }
    }
}
