using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RM550241_Checkpoint.Migrations
{
    /// <inheritdoc />
    public partial class NovaOperacao2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "RM550241_Fornecedor",
                columns: table => new
                {
                    idFornecedor = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    nrCEP = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    dsEndereco = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Estado = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Cidade = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RM550241_Fornecedor", x => x.idFornecedor);
                });

            migrationBuilder.CreateTable(
                name: "RM550241_Pedido",
                columns: table => new
                {
                    idPedido = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    dataPedido = table.Column<DateTime>(type: "datetime2", nullable: false),
                    valorTotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RM550241_Pedido", x => x.idPedido);
                });

            migrationBuilder.CreateTable(
                name: "RM550241_Produto",
                columns: table => new
                {
                    ProdutoId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nome = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Preco = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Estoque = table.Column<int>(type: "int", nullable: false),
                    FornecedorId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RM550241_Produto", x => x.ProdutoId);
                    table.ForeignKey(
                        name: "FK_RM550241_Produto_RM550241_Fornecedor_FornecedorId",
                        column: x => x.FornecedorId,
                        principalTable: "RM550241_Fornecedor",
                        principalColumn: "idFornecedor",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_RM550241_Produto_FornecedorId",
                table: "RM550241_Produto",
                column: "FornecedorId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RM550241_Pedido");

            migrationBuilder.DropTable(
                name: "RM550241_Produto");

            migrationBuilder.DropTable(
                name: "RM550241_Fornecedor");
        }
    }
}
