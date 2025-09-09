using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Library.Migrations
{
    /// <inheritdoc />
    public partial class MapToLowercaseTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BookIssues_Books_BookId",
                table: "BookIssues");

            migrationBuilder.DropForeignKey(
                name: "FK_BookIssues_Students_StudentId",
                table: "BookIssues");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Students",
                table: "Students");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Books",
                table: "Books");

            migrationBuilder.DropPrimaryKey(
                name: "PK_BookIssues",
                table: "BookIssues");

            migrationBuilder.RenameTable(
                name: "Students",
                newName: "students");

            migrationBuilder.RenameTable(
                name: "Books",
                newName: "books");

            migrationBuilder.RenameTable(
                name: "BookIssues",
                newName: "bookissues");

            migrationBuilder.RenameIndex(
                name: "IX_BookIssues_StudentId",
                table: "bookissues",
                newName: "IX_bookissues_StudentId");

            migrationBuilder.RenameIndex(
                name: "IX_BookIssues_BookId",
                table: "bookissues",
                newName: "IX_bookissues_BookId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_students",
                table: "students",
                column: "StudentId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_books",
                table: "books",
                column: "BookId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_bookissues",
                table: "bookissues",
                column: "IssueId");

            migrationBuilder.AddForeignKey(
                name: "FK_bookissues_books_BookId",
                table: "bookissues",
                column: "BookId",
                principalTable: "books",
                principalColumn: "BookId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_bookissues_students_StudentId",
                table: "bookissues",
                column: "StudentId",
                principalTable: "students",
                principalColumn: "StudentId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_bookissues_books_BookId",
                table: "bookissues");

            migrationBuilder.DropForeignKey(
                name: "FK_bookissues_students_StudentId",
                table: "bookissues");

            migrationBuilder.DropPrimaryKey(
                name: "PK_students",
                table: "students");

            migrationBuilder.DropPrimaryKey(
                name: "PK_books",
                table: "books");

            migrationBuilder.DropPrimaryKey(
                name: "PK_bookissues",
                table: "bookissues");

            migrationBuilder.RenameTable(
                name: "students",
                newName: "Students");

            migrationBuilder.RenameTable(
                name: "books",
                newName: "Books");

            migrationBuilder.RenameTable(
                name: "bookissues",
                newName: "BookIssues");

            migrationBuilder.RenameIndex(
                name: "IX_bookissues_StudentId",
                table: "BookIssues",
                newName: "IX_BookIssues_StudentId");

            migrationBuilder.RenameIndex(
                name: "IX_bookissues_BookId",
                table: "BookIssues",
                newName: "IX_BookIssues_BookId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Students",
                table: "Students",
                column: "StudentId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Books",
                table: "Books",
                column: "BookId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_BookIssues",
                table: "BookIssues",
                column: "IssueId");

            migrationBuilder.AddForeignKey(
                name: "FK_BookIssues_Books_BookId",
                table: "BookIssues",
                column: "BookId",
                principalTable: "Books",
                principalColumn: "BookId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_BookIssues_Students_StudentId",
                table: "BookIssues",
                column: "StudentId",
                principalTable: "Students",
                principalColumn: "StudentId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
