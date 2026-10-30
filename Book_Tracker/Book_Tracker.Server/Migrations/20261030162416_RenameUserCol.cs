using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Book_Tracker.Server.Migrations
{
    /// <inheritdoc />
    public partial class RenameUserCol : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "created_at",
                table: "Users",
                newName: "CreatedAt");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "Users",
                newName: "created_at");
        }
    }
}
