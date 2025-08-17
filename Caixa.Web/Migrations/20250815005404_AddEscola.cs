using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Caixa.Web.Migrations
{
    /// <inheritdoc />
    public partial class AddEscola : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "EscolaId",
                table: "Turmas",
                type: "TEXT",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateTable(
                name: "Escolas",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Nome = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Escolas", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Turmas_EscolaId",
                table: "Turmas",
                column: "EscolaId");

            migrationBuilder.AddForeignKey(
                name: "FK_Turmas_Escolas_EscolaId",
                table: "Turmas",
                column: "EscolaId",
                principalTable: "Escolas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Turmas_Escolas_EscolaId",
                table: "Turmas");

            migrationBuilder.DropTable(
                name: "Escolas");

            migrationBuilder.DropIndex(
                name: "IX_Turmas_EscolaId",
                table: "Turmas");

            migrationBuilder.DropColumn(
                name: "EscolaId",
                table: "Turmas");
        }
    }
}
