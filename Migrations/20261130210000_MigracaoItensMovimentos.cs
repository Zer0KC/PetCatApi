using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PetCatApi.Migrations
{
    /// <inheritdoc />
    public partial class MigracaoItensMovimentos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Conteudo",
                table: "TB_DOACOES");

            migrationBuilder.DropColumn(
                name: "EstabelecimentoONG",
                table: "TB_DOACOES");

            migrationBuilder.CreateTable(
                name: "TB_MOVIMENTOS",
                columns: table => new
                {
                    idMovimentos = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Sequencial = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: true),
                    Nome_Doador = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false),
                    Quantidade = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TB_MOVIMENTOS", x => x.idMovimentos);
                });

            migrationBuilder.CreateTable(
                name: "TB_ITENS",
                columns: table => new
                {
                    idItens = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    idDoacao = table.Column<int>(type: "int", nullable: false),
                    idMovimentos = table.Column<int>(type: "int", nullable: true),
                    Quantidade_Prevista = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false),
                    Quantidade_Realizada = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: true),
                    Data_2 = table.Column<DateTime>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TB_ITENS", x => x.idItens);
                    table.ForeignKey(
                        name: "FK_TB_ITENS_TB_DOACOES_idDoacao",
                        column: x => x.idDoacao,
                        principalTable: "TB_DOACOES",
                        principalColumn: "idDoacao",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TB_ITENS_TB_MOVIMENTOS_idMovimentos",
                        column: x => x.idMovimentos,
                        principalTable: "TB_MOVIMENTOS",
                        principalColumn: "idMovimentos",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TB_ITENS_idDoacao",
                table: "TB_ITENS",
                column: "idDoacao");

            migrationBuilder.CreateIndex(
                name: "IX_TB_ITENS_idMovimentos",
                table: "TB_ITENS",
                column: "idMovimentos");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TB_ITENS");

            migrationBuilder.DropTable(
                name: "TB_MOVIMENTOS");

            migrationBuilder.AddColumn<string>(
                name: "Conteudo",
                table: "TB_DOACOES",
                type: "varchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "EstabelecimentoONG",
                table: "TB_DOACOES",
                type: "varchar(200)",
                maxLength: 200,
                nullable: true);
        }
    }
}
