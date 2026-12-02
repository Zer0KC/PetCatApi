using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PetCatApi.Migrations
{
    /// <inheritdoc />
    public partial class MigracaoDoacao : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TB_DOACOES",
                columns: table => new
                {
                    idDoacao = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EnderecoDoador = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false),
                    Conteudo = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false),
                    DataPrevisao = table.Column<DateTime>(type: "date", nullable: true),
                    EstabelecimentoONG = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: true),
                    ConsultaProdutos = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: true),
                    AprovacaoDoacao = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: true, defaultValue: "Pendente")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TB_DOACOES", x => x.idDoacao);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TB_DOACOES");
        }
    }
}
