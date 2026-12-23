using DevIO.Data.Context;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace DevIO.Data.Migrations
{
    [DbContext(typeof(MeuDbContext))]
    [Migration("20220210120000_AdicionarSkuProduto")]
    public partial class AdicionarSkuProduto : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Sku",
                table: "Produtos",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            // Produtos existentes recebem o Id em maiúsculas, que é único e já normalizado (RN-05).
            migrationBuilder.Sql("UPDATE Produtos SET Sku = UPPER(CONVERT(nvarchar(36), Id));");

            migrationBuilder.AlterColumn<string>(
                name: "Sku",
                table: "Produtos",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Produtos_FornecedorId_Sku",
                table: "Produtos",
                columns: new[] { "FornecedorId", "Sku" },
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Produtos_FornecedorId_Sku",
                table: "Produtos");

            migrationBuilder.DropColumn(
                name: "Sku",
                table: "Produtos");
        }
    }
}
