using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AquaLifeBack.Migrations
{
    /// <inheritdoc />
    public partial class vieja : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "Id",
                keyValue: 1,
                column: "NombreCompleto",
                value: "Admin");

            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "Id",
                keyValue: 2,
                column: "NombreCompleto",
                value: "Jorge");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "Id",
                keyValue: 1,
                column: "NombreCompleto",
                value: "Admin Principal");

            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "Id",
                keyValue: 2,
                column: "NombreCompleto",
                value: "Cliente Demo");
        }
    }
}
