using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AquaLifeBack.Migrations
{
    /// <inheritdoc />
    public partial class campon : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ProductoId",
                table: "Cotizaciones",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ProductoId",
                table: "Cotizaciones");
        }
    }
}
