using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TiendaRopa.Migrations
{
    /// <inheritdoc />
    public partial class mssqlonprem_migration_382 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
       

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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

            migrationBuilder.CreateTable(
                name: "DetalleCarrito",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CamisetaId = table.Column<int>(type: "int", nullable: false),
                    CarritoId = table.Column<int>(type: "int", nullable: false),
                    Cantidad = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DetalleCarrito", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DetalleCarrito_Camisetas_CamisetaId",
                        column: x => x.CamisetaId,
                        principalTable: "Camisetas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DetalleCarrito_Carritos_CarritoId",
                        column: x => x.CarritoId,
                        principalTable: "Carritos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DetalleCarrito_CamisetaId",
                table: "DetalleCarrito",
                column: "CamisetaId");

            migrationBuilder.CreateIndex(
                name: "IX_DetalleCarrito_CarritoId",
                table: "DetalleCarrito",
                column: "CarritoId");
        }
    }
}
