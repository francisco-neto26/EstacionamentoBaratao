using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EstacionamentoBaratao.Migrations
{
    /// <inheritdoc />
    public partial class VinculoTabelaRegistroEHistorico : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TabelaPrecoId",
                table: "Registros",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "HistoricoTabelasPreco",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    TabelaPrecoId = table.Column<int>(type: "INTEGER", nullable: false),
                    DataAlteracao = table.Column<DateTime>(type: "TEXT", nullable: false),
                    TipoAlteracao = table.Column<string>(type: "TEXT", nullable: false),
                    DataInicio = table.Column<DateTime>(type: "TEXT", nullable: false),
                    DataFim = table.Column<DateTime>(type: "TEXT", nullable: false),
                    ValorHoraInicial = table.Column<decimal>(type: "TEXT", nullable: false),
                    ValorHoraAdicional = table.Column<decimal>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HistoricoTabelasPreco", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HistoricoTabelasPreco_TabelasPreco_TabelaPrecoId",
                        column: x => x.TabelaPrecoId,
                        principalTable: "TabelasPreco",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Registros_TabelaPrecoId",
                table: "Registros",
                column: "TabelaPrecoId");

            migrationBuilder.CreateIndex(
                name: "IX_HistoricoTabelasPreco_TabelaPrecoId",
                table: "HistoricoTabelasPreco",
                column: "TabelaPrecoId");

            migrationBuilder.AddForeignKey(
                name: "FK_Registros_TabelasPreco_TabelaPrecoId",
                table: "Registros",
                column: "TabelaPrecoId",
                principalTable: "TabelasPreco",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Registros_TabelasPreco_TabelaPrecoId",
                table: "Registros");

            migrationBuilder.DropTable(
                name: "HistoricoTabelasPreco");

            migrationBuilder.DropIndex(
                name: "IX_Registros_TabelaPrecoId",
                table: "Registros");

            migrationBuilder.DropColumn(
                name: "TabelaPrecoId",
                table: "Registros");
        }
    }
}
