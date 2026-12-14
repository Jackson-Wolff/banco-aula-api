using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BancoAula.Api.Migrations;

/// <inheritdoc />
public partial class _20261214010047_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Agencias",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Nome = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Cidade = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Agencias", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Clientes",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Nome = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                Cpf = table.Column<string>(type: "nvarchar(14)", maxLength: 14, nullable: false),
                Email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                Cidade = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Clientes", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Contas",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ClienteId = table.Column<int>(type: "int", nullable: false),
                AgenciaId = table.Column<int>(type: "int", nullable: false),
                Numero = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                Tipo = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                Saldo = table.Column<decimal>(type: "decimal(12,2)", nullable: false),
                Ativa = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Contas", x => x.Id);
                table.ForeignKey(
                    name: "FK_Contas_Agencias_AgenciaId",
                    column: x => x.AgenciaId,
                    principalTable: "Agencias",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Contas_Clientes_ClienteId",
                    column: x => x.ClienteId,
                    principalTable: "Clientes",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Cartoes",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ContaId = table.Column<int>(type: "int", nullable: false),
                Numero = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: false),
                NomeImpresso = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Limite = table.Column<decimal>(type: "decimal(12,2)", nullable: false),
                LimiteDisponivel = table.Column<decimal>(type: "decimal(12,2)", nullable: false),
                Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                DataEmissao = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Cartoes", x => x.Id);
                table.ForeignKey(
                    name: "FK_Cartoes_Contas_ContaId",
                    column: x => x.ContaId,
                    principalTable: "Contas",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Emprestimos",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ClienteId = table.Column<int>(type: "int", nullable: false),
                ContaId = table.Column<int>(type: "int", nullable: false),
                ValorSolicitado = table.Column<decimal>(type: "decimal(12,2)", nullable: false),
                TaxaJurosMensal = table.Column<decimal>(type: "decimal(5,4)", nullable: false),
                QuantidadeParcelas = table.Column<int>(type: "int", nullable: false),
                Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                MotivoRecusa = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                DataSolicitacao = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Emprestimos", x => x.Id);
                table.ForeignKey(
                    name: "FK_Emprestimos_Clientes_ClienteId",
                    column: x => x.ClienteId,
                    principalTable: "Clientes",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Emprestimos_Contas_ContaId",
                    column: x => x.ContaId,
                    principalTable: "Contas",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Transacoes",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ContaId = table.Column<int>(type: "int", nullable: false),
                Descricao = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                Tipo = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                Valor = table.Column<decimal>(type: "decimal(12,2)", nullable: false),
                DataHora = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Transacoes", x => x.Id);
                table.ForeignKey(
                    name: "FK_Transacoes_Contas_ContaId",
                    column: x => x.ContaId,
                    principalTable: "Contas",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "ComprasCartao",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                CartaoId = table.Column<int>(type: "int", nullable: false),
                Descricao = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                Valor = table.Column<decimal>(type: "decimal(12,2)", nullable: false),
                DataCompra = table.Column<DateTime>(type: "datetime2", nullable: false),
                Paga = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ComprasCartao", x => x.Id);
                table.ForeignKey(
                    name: "FK_ComprasCartao_Cartoes_CartaoId",
                    column: x => x.CartaoId,
                    principalTable: "Cartoes",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Parcelas",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                EmprestimoId = table.Column<int>(type: "int", nullable: false),
                Numero = table.Column<int>(type: "int", nullable: false),
                Valor = table.Column<decimal>(type: "decimal(12,2)", nullable: false),
                DataVencimento = table.Column<DateTime>(type: "datetime2", nullable: false),
                Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                DataPagamento = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Parcelas", x => x.Id);
                table.ForeignKey(
                    name: "FK_Parcelas_Emprestimos_EmprestimoId",
                    column: x => x.EmprestimoId,
                    principalTable: "Emprestimos",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Cartoes_ContaId",
            table: "Cartoes",
            column: "ContaId");

        migrationBuilder.CreateIndex(
            name: "IX_Cartoes_Numero",
            table: "Cartoes",
            column: "Numero",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Clientes_Cpf",
            table: "Clientes",
            column: "Cpf",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ComprasCartao_CartaoId",
            table: "ComprasCartao",
            column: "CartaoId");

        migrationBuilder.CreateIndex(
            name: "IX_Contas_AgenciaId",
            table: "Contas",
            column: "AgenciaId");

        migrationBuilder.CreateIndex(
            name: "IX_Contas_ClienteId",
            table: "Contas",
            column: "ClienteId");

        migrationBuilder.CreateIndex(
            name: "IX_Contas_Numero",
            table: "Contas",
            column: "Numero",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Emprestimos_ClienteId",
            table: "Emprestimos",
            column: "ClienteId");

        migrationBuilder.CreateIndex(
            name: "IX_Emprestimos_ContaId",
            table: "Emprestimos",
            column: "ContaId");

        migrationBuilder.CreateIndex(
            name: "IX_Parcelas_EmprestimoId",
            table: "Parcelas",
            column: "EmprestimoId");

        migrationBuilder.CreateIndex(
            name: "IX_Transacoes_ContaId",
            table: "Transacoes",
            column: "ContaId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "ComprasCartao");

        migrationBuilder.DropTable(
            name: "Parcelas");

        migrationBuilder.DropTable(
            name: "Transacoes");

        migrationBuilder.DropTable(
            name: "Cartoes");

        migrationBuilder.DropTable(
            name: "Emprestimos");

        migrationBuilder.DropTable(
            name: "Contas");

        migrationBuilder.DropTable(
            name: "Agencias");

        migrationBuilder.DropTable(
            name: "Clientes");
    }
}
