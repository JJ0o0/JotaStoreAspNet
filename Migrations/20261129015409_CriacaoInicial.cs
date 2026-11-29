using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ecommerce.API.Migrations
{
    /// <inheritdoc />
    public partial class CriacaoInicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "cliente",
                columns: table => new
                {
                    cod_cliente = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    nome = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    cep = table.Column<int>(type: "int", nullable: true),
                    rua = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    numerocasa = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cliente", x => x.cod_cliente);
                });

            migrationBuilder.CreateTable(
                name: "email",
                columns: table => new
                {
                    cod_email = table.Column<int>(type: "int", nullable: false),
                    email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    cod_cliente = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_email", x => x.cod_email);
                });

            migrationBuilder.CreateTable(
                name: "tb_ate_atendimento",
                columns: table => new
                {
                    ate_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    datatendimento = table.Column<DateTime>(type: "datetime2", nullable: true),
                    cod_cliente = table.Column<int>(type: "int", nullable: true),
                    fuc_id = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tb_ate_atendimento", x => x.ate_id);
                });

            migrationBuilder.CreateTable(
                name: "tb_est_estoque",
                columns: table => new
                {
                    est_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    est_quantidade = table.Column<int>(type: "int", nullable: true),
                    fuc_id = table.Column<int>(type: "int", nullable: true),
                    prod_id = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tb_est_estoque", x => x.est_id);
                });

            migrationBuilder.CreateTable(
                name: "tb_fuc_funcionarios",
                columns: table => new
                {
                    fuc_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    fuc_nome = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    fuc_salario = table.Column<double>(type: "float", nullable: true),
                    fuc_cargo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    fuc_datacontratacao = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tb_fuc_funcionarios", x => x.fuc_id);
                });

            migrationBuilder.CreateTable(
                name: "tb_prod_produto",
                columns: table => new
                {
                    prod_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    prod_nome = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    prod_descricao = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    prod_precoDeVenda = table.Column<double>(type: "float", nullable: true),
                    prod_qtd = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tb_prod_produto", x => x.prod_id);
                });

            migrationBuilder.CreateTable(
                name: "telefone",
                columns: table => new
                {
                    cod_telefone = table.Column<int>(type: "int", nullable: false),
                    numero = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    cod_cliente = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_telefone", x => x.cod_telefone);
                });

            migrationBuilder.CreateTable(
                name: "tb_cop_compra",
                columns: table => new
                {
                    cop_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    cop_datacompra = table.Column<DateTime>(type: "datetime2", nullable: true),
                    cod_cliente = table.Column<int>(type: "int", nullable: true),
                    prod_id = table.Column<int>(type: "int", nullable: true),
                    ate_id = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tb_cop_compra", x => x.cop_id);
                    table.ForeignKey(
                        name: "FK_tb_cop_compra_cliente_cod_cliente",
                        column: x => x.cod_cliente,
                        principalTable: "cliente",
                        principalColumn: "cod_cliente");
                    table.ForeignKey(
                        name: "FK_tb_cop_compra_tb_ate_atendimento_ate_id",
                        column: x => x.ate_id,
                        principalTable: "tb_ate_atendimento",
                        principalColumn: "ate_id");
                    table.ForeignKey(
                        name: "FK_tb_cop_compra_tb_prod_produto_prod_id",
                        column: x => x.prod_id,
                        principalTable: "tb_prod_produto",
                        principalColumn: "prod_id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_tb_cop_compra_ate_id",
                table: "tb_cop_compra",
                column: "ate_id");

            migrationBuilder.CreateIndex(
                name: "IX_tb_cop_compra_cod_cliente",
                table: "tb_cop_compra",
                column: "cod_cliente");

            migrationBuilder.CreateIndex(
                name: "IX_tb_cop_compra_prod_id",
                table: "tb_cop_compra",
                column: "prod_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "email");

            migrationBuilder.DropTable(
                name: "tb_cop_compra");

            migrationBuilder.DropTable(
                name: "tb_est_estoque");

            migrationBuilder.DropTable(
                name: "tb_fuc_funcionarios");

            migrationBuilder.DropTable(
                name: "telefone");

            migrationBuilder.DropTable(
                name: "cliente");

            migrationBuilder.DropTable(
                name: "tb_ate_atendimento");

            migrationBuilder.DropTable(
                name: "tb_prod_produto");
        }
    }
}
