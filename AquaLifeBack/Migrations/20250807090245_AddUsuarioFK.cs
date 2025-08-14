using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AquaLifeBack.Migrations
{
    /// <inheritdoc />
    public partial class AddUsuarioFK : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Cotizaciones_UsuarioId",
                table: "Cotizaciones",
                column: "UsuarioId");

            migrationBuilder.AddForeignKey(
                name: "FK_Cotizaciones_Usuarios_UsuarioId",
                table: "Cotizaciones",
                column: "UsuarioId",
                principalTable: "Usuarios",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Cotizaciones_Usuarios_UsuarioId",
                table: "Cotizaciones");

            migrationBuilder.DropIndex(
                name: "IX_Cotizaciones_UsuarioId",
                table: "Cotizaciones");
        }
    }
}
