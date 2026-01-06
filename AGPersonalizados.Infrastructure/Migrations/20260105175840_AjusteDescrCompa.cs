using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AGPersonalizados.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AjusteDescrCompa : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "descricao",
                table: "Compras",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "descricao",
                table: "Compras");
        }
    }
}
