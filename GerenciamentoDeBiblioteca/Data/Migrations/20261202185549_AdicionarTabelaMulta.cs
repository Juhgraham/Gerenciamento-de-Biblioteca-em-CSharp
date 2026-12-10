using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GerenciamentoDeBiblioteca.Data.Migrations
{
    /// <inheritdoc />
    public partial class AdicionarTabelaMulta : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "dias_atraso",
                table: "emprestimos");

            migrationBuilder.DropColumn(
                name: "valor_multa",
                table: "emprestimos");

            migrationBuilder.CreateTable(
                name: "multas",
                columns: table => new
                {
                    id_multa = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    id_emprestimo = table.Column<int>(type: "int", nullable: false),
                    dias_atraso = table.Column<int>(type: "int", nullable: false),
                    valor = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    status = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_multas", x => x.id_multa);
                    table.ForeignKey(
                        name: "FK_multas_emprestimos_id_emprestimo",
                        column: x => x.id_emprestimo,
                        principalTable: "emprestimos",
                        principalColumn: "id_emprestimo",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_multas_id_emprestimo",
                table: "multas",
                column: "id_emprestimo",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "multas");

            migrationBuilder.AddColumn<int>(
                name: "dias_atraso",
                table: "emprestimos",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "valor_multa",
                table: "emprestimos",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);
        }
    }
}
