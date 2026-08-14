using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestionsecretariaTns.Migrations
{
    /// <inheritdoc />
    public partial class AjoutPaiementDette : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "MontantPaye",
                table: "Dettes",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "ResteAPayer",
                table: "Dettes",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "Statut",
                table: "Dettes",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "PaiementDettes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DetteId = table.Column<int>(type: "int", nullable: false),
                    Montant = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DatePaiement = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModePaiement = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Reference = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Observation = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    UserId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PaiementDettes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PaiementDettes_Dettes_DetteId",
                        column: x => x.DetteId,
                        principalTable: "Dettes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PaiementDettes_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "HistoriquePaiementDettes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PaiementDetteId = table.Column<int>(type: "int", nullable: false),
                    DetteId = table.Column<int>(type: "int", nullable: false),
                    Action = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Montant = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    AncienReste = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    NouveauReste = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DateAction = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Utilisateur = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Observation = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HistoriquePaiementDettes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HistoriquePaiementDettes_Dettes_DetteId",
                        column: x => x.DetteId,
                        principalTable: "Dettes",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_HistoriquePaiementDettes_PaiementDettes_PaiementDetteId",
                        column: x => x.PaiementDetteId,
                        principalTable: "PaiementDettes",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_HistoriquePaiementDettes_DetteId",
                table: "HistoriquePaiementDettes",
                column: "DetteId");

            migrationBuilder.CreateIndex(
                name: "IX_HistoriquePaiementDettes_PaiementDetteId",
                table: "HistoriquePaiementDettes",
                column: "PaiementDetteId");

            migrationBuilder.CreateIndex(
                name: "IX_PaiementDettes_DetteId",
                table: "PaiementDettes",
                column: "DetteId");

            migrationBuilder.CreateIndex(
                name: "IX_PaiementDettes_UserId",
                table: "PaiementDettes",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HistoriquePaiementDettes");

            migrationBuilder.DropTable(
                name: "PaiementDettes");

            migrationBuilder.DropColumn(
                name: "MontantPaye",
                table: "Dettes");

            migrationBuilder.DropColumn(
                name: "ResteAPayer",
                table: "Dettes");

            migrationBuilder.DropColumn(
                name: "Statut",
                table: "Dettes");
        }
    }
}
