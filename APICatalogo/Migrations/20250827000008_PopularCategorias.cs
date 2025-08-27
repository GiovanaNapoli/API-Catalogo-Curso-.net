using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace APICatalogo.Migrations
{
    /// <inheritdoc />
    public partial class PopularCategorias : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("INSERT INTO Categoria (Nome, ImagemUrl) VALUES ('Bebidas', 'Bebidas.jpg');");
            migrationBuilder.Sql("INSERT INTO Categoria (Nome, ImagemUrl) VALUES ('Lanches', 'Lanches.jpg');");
            migrationBuilder.Sql("INSERT INTO Categoria (Nome, ImagemUrl) VALUES ('Sobremesas', 'Sobremesas.jpg');");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DELETE FROM Categoria");
        }
    }
}
