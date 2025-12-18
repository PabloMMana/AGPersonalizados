using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AGPersonalizados.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AjusteTabelaCompraItens : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_ComprasItens",
                table: "ComprasItens");

            migrationBuilder.RenameTable(
                name: "ComprasItens",
                newName: "CompraItens");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CompraItens",
                table: "CompraItens",
                column: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_CompraItens",
                table: "CompraItens");

            migrationBuilder.RenameTable(
                name: "CompraItens",
                newName: "ComprasItens");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ComprasItens",
                table: "ComprasItens",
                column: "Id");
        }
    }
}
