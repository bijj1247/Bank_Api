using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Bank_API.Migrations
{
    /// <inheritdoc />
    public partial class FixUserPassword : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "userId",
                table: "Users",
                newName: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "UserId",
                table: "Users",
                newName: "userId");
        }
    }
}
