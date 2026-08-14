using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestionsecretariaTns.Migrations
{
    /// <inheritdoc />
    public partial class MigrationDepenses : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PaiementDettes_Dettes_DetteId",
                table: "PaiementDettes");

            migrationBuilder.AddColumn<string>(
                name: "CodeVerification",
                table: "PaiementDettes",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NumeroRecu",
                table: "PaiementDettes",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "Depenses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Motif = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Montant = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DateDepense = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Categorie = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Depenses", x => x.Id);
                });

            migrationBuilder.AddForeignKey(
                name: "FK_PaiementDettes_Dettes_DetteId",
                table: "PaiementDettes",
                column: "DetteId",
                principalTable: "Dettes",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PaiementDettes_Dettes_DetteId",
                table: "PaiementDettes");

            migrationBuilder.DropTable(
                name: "Depenses");

            migrationBuilder.DropColumn(
                name: "CodeVerification",
                table: "PaiementDettes");

            migrationBuilder.DropColumn(
                name: "NumeroRecu",
                table: "PaiementDettes");

            migrationBuilder.AddForeignKey(
                name: "FK_PaiementDettes_Dettes_DetteId",
                table: "PaiementDettes",
                column: "DetteId",
                principalTable: "Dettes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
