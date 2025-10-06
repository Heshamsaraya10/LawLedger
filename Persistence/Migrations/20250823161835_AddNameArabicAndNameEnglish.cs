using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddNameArabicAndNameEnglish : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "LastName",
                table: "Lawyers",
                newName: "NameEnglish");

            migrationBuilder.RenameColumn(
                name: "FirstName",
                table: "Lawyers",
                newName: "NameArabic");

            migrationBuilder.RenameColumn(
                name: "FileName",
                table: "Documents",
                newName: "FileNameEn");

            migrationBuilder.RenameColumn(
                name: "LastName",
                table: "Clients",
                newName: "NameEnglish");

            migrationBuilder.RenameColumn(
                name: "FirstName",
                table: "Clients",
                newName: "NameArabic");

            migrationBuilder.AddColumn<string>(
                name: "FileNameAr",
                table: "Documents",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FileNameAr",
                table: "Documents");

            migrationBuilder.RenameColumn(
                name: "NameEnglish",
                table: "Lawyers",
                newName: "LastName");

            migrationBuilder.RenameColumn(
                name: "NameArabic",
                table: "Lawyers",
                newName: "FirstName");

            migrationBuilder.RenameColumn(
                name: "FileNameEn",
                table: "Documents",
                newName: "FileName");

            migrationBuilder.RenameColumn(
                name: "NameEnglish",
                table: "Clients",
                newName: "LastName");

            migrationBuilder.RenameColumn(
                name: "NameArabic",
                table: "Clients",
                newName: "FirstName");
        }
    }
}
