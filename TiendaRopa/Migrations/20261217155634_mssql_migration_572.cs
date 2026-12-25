using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TiendaRopa.Migrations
{
    /// <inheritdoc />
    public partial class mssql_migration_572 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Camisetas_Carritos_CarritosId",
                table: "Camisetas");

            migrationBuilder.DropIndex(
                name: "IX_Camisetas_CarritosId",
                table: "Camisetas");

            migrationBuilder.DropColumn(
                name: "CarritosId",
                table: "Camisetas");

            migrationBuilder.AddColumn<int>(
                name: "CamisetaId",
                table: "Carritos",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Cantidad",
                table: "Carritos",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Carritos_CamisetaId",
                table: "Carritos",
                column: "CamisetaId");

            migrationBuilder.AddForeignKey(
                name: "FK_Carritos_Camisetas_CamisetaId",
                table: "Carritos",
                column: "CamisetaId",
                principalTable: "Camisetas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Carritos_Camisetas_CamisetaId",
                table: "Carritos");

            migrationBuilder.DropIndex(
                name: "IX_Carritos_CamisetaId",
                table: "Carritos");

            migrationBuilder.DropColumn(
                name: "CamisetaId",
                table: "Carritos");

            migrationBuilder.DropColumn(
                name: "Cantidad",
                table: "Carritos");

            migrationBuilder.AddColumn<int>(
                name: "CarritosId",
                table: "Camisetas",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Camisetas_CarritosId",
                table: "Camisetas",
                column: "CarritosId");

            migrationBuilder.AddForeignKey(
                name: "FK_Camisetas_Carritos_CarritosId",
                table: "Camisetas",
                column: "CarritosId",
                principalTable: "Carritos",
                principalColumn: "Id");
        }
    }
}
