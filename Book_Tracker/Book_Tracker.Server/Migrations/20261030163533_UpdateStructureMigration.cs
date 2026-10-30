using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Book_Tracker.Server.Migrations
{
    /// <inheritdoc />
    public partial class UpdateStructureMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BookAuthors_Authors_IdAuthor",
                table: "BookAuthors");

            migrationBuilder.DropForeignKey(
                name: "FK_BookAuthors_Books_IdBook",
                table: "BookAuthors");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Users",
                table: "Users");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Books",
                table: "Books");

            migrationBuilder.DropPrimaryKey(
                name: "PK_BookAuthors",
                table: "BookAuthors");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Authors",
                table: "Authors");

            migrationBuilder.RenameTable(
                name: "Users",
                newName: "user");

            migrationBuilder.RenameTable(
                name: "Books",
                newName: "book");

            migrationBuilder.RenameTable(
                name: "BookAuthors",
                newName: "book_author");

            migrationBuilder.RenameTable(
                name: "Authors",
                newName: "author");

            migrationBuilder.RenameColumn(
                name: "IdUser",
                table: "user",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "IdBook",
                table: "book",
                newName: "Id");

            migrationBuilder.RenameIndex(
                name: "IX_BookAuthors_IdAuthor",
                table: "book_author",
                newName: "IX_book_author_IdAuthor");

            migrationBuilder.RenameColumn(
                name: "IdAuthor",
                table: "author",
                newName: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_user",
                table: "user",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_book",
                table: "book",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_book_author",
                table: "book_author",
                columns: new[] { "IdBook", "IdAuthor" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_author",
                table: "author",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_book_author_author_IdAuthor",
                table: "book_author",
                column: "IdAuthor",
                principalTable: "author",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_book_author_book_IdBook",
                table: "book_author",
                column: "IdBook",
                principalTable: "book",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_book_author_author_IdAuthor",
                table: "book_author");

            migrationBuilder.DropForeignKey(
                name: "FK_book_author_book_IdBook",
                table: "book_author");

            migrationBuilder.DropPrimaryKey(
                name: "PK_user",
                table: "user");

            migrationBuilder.DropPrimaryKey(
                name: "PK_book_author",
                table: "book_author");

            migrationBuilder.DropPrimaryKey(
                name: "PK_book",
                table: "book");

            migrationBuilder.DropPrimaryKey(
                name: "PK_author",
                table: "author");

            migrationBuilder.RenameTable(
                name: "user",
                newName: "Users");

            migrationBuilder.RenameTable(
                name: "book_author",
                newName: "BookAuthors");

            migrationBuilder.RenameTable(
                name: "book",
                newName: "Books");

            migrationBuilder.RenameTable(
                name: "author",
                newName: "Authors");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Users",
                newName: "IdUser");

            migrationBuilder.RenameIndex(
                name: "IX_book_author_IdAuthor",
                table: "BookAuthors",
                newName: "IX_BookAuthors_IdAuthor");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Books",
                newName: "IdBook");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Authors",
                newName: "IdAuthor");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Users",
                table: "Users",
                column: "IdUser");

            migrationBuilder.AddPrimaryKey(
                name: "PK_BookAuthors",
                table: "BookAuthors",
                columns: new[] { "IdBook", "IdAuthor" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_Books",
                table: "Books",
                column: "IdBook");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Authors",
                table: "Authors",
                column: "IdAuthor");

            migrationBuilder.AddForeignKey(
                name: "FK_BookAuthors_Authors_IdAuthor",
                table: "BookAuthors",
                column: "IdAuthor",
                principalTable: "Authors",
                principalColumn: "IdAuthor",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_BookAuthors_Books_IdBook",
                table: "BookAuthors",
                column: "IdBook",
                principalTable: "Books",
                principalColumn: "IdBook",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
