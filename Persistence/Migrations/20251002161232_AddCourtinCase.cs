using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddCourtinCase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CourtId",
                table: "Cases",
                type: "int",
                nullable: true
                );

            migrationBuilder.CreateIndex(
                name: "IX_Cases_CourtId",
                table: "Cases",
                column: "CourtId");

            migrationBuilder.AddForeignKey(
                name: "FK_Cases_Courts_CourtId",
                table: "Cases",
                column: "CourtId",
                principalTable: "Courts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Cases_Courts_CourtId",
                table: "Cases");

            migrationBuilder.DropIndex(
                name: "IX_Cases_CourtId",
                table: "Cases");

            migrationBuilder.DropColumn(
                name: "CourtId",
                table: "Cases");
        }
    }
}
