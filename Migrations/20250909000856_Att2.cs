using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CP1_FIAP.Migrations
{
    /// <inheritdoc />
    public partial class Att2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "Preco",
                table: "Produtos",
                type: "NUMBER(100,100)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "NUMBER(18,2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "ValorTotal",
                table: "Pedidos",
                type: "NUMBER(100,100)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "NUMBER(18,2)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "Preco",
                table: "Produtos",
                type: "NUMBER(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "NUMBER(100,100)");

            migrationBuilder.AlterColumn<decimal>(
                name: "ValorTotal",
                table: "Pedidos",
                type: "NUMBER(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "NUMBER(100,100)");
        }
    }
}
