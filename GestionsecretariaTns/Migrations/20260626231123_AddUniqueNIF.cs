using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestionsecretariaTns.Migrations
{
    /// <inheritdoc />
    public partial class AddUniqueNIF : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DateCreation",
                table: "Clients");

            migrationBuilder.CreateIndex(
                name: "IX_Clients_NIF",
                table: "Clients",
                column: "NIF",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Clients_NIF",
                table: "Clients");

            migrationBuilder.AddColumn<DateTime>(
                name: "DateCreation",
                table: "Clients",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }
    }
}
