using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Persistence.Migrations
{
    /// <inheritdoc />
    public partial class UpdateDefultValue : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<bool>(
               name: "IsDeleted",
               table: "Clients",
               nullable: false,
               defaultValue: false,
               oldClrType: typeof(bool),
               oldType: "bit");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<bool>(
              name: "IsDeleted",
              table: "Clients",
              type: "bit",
              nullable: false,
              oldClrType: typeof(bool),
              oldDefaultValue: false);
        }
    }
}
