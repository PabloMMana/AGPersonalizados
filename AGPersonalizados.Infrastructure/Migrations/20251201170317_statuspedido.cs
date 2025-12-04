using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AGPersonalizados.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class statuspedido : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "PedidoItens",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Status",
                table: "PedidoItens");
        }
    }
}
