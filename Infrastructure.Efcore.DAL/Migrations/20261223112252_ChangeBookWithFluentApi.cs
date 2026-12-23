using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Efcore.DAL.Migrations
{
    /// <inheritdoc />
    public partial class ChangeBookWithFluentApi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BookCategory_DA-Books_BooksId",
                table: "BookCategory");

            migrationBuilder.DropForeignKey(
                name: "FK_DA-Books_Authors_AuthorId",
                table: "DA-Books");

            migrationBuilder.DropPrimaryKey(
                name: "PK_DA-Books",
                table: "DA-Books");

            migrationBuilder.RenameTable(
                name: "DA-Books",
                newName: "Books");

            migrationBuilder.RenameColumn(
                name: "BK_Price",
                table: "Books",
                newName: "Price");

            migrationBuilder.RenameIndex(
                name: "IX_DA-Books_AuthorId",
                table: "Books",
                newName: "IX_Books_AuthorId");

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                table: "Books",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<decimal>(
                name: "Price",
                table: "Books",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "DECIMAL(15,3)");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Books",
                table: "Books",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_BookCategory_Books_BooksId",
                table: "BookCategory",
                column: "BooksId",
                principalTable: "Books",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Books_Authors_AuthorId",
                table: "Books",
                column: "AuthorId",
                principalTable: "Authors",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BookCategory_Books_BooksId",
                table: "BookCategory");

            migrationBuilder.DropForeignKey(
                name: "FK_Books_Authors_AuthorId",
                table: "Books");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Books",
                table: "Books");

            migrationBuilder.RenameTable(
                name: "Books",
                newName: "DA-Books");

            migrationBuilder.RenameColumn(
                name: "Price",
                table: "DA-Books",
                newName: "BK_Price");

            migrationBuilder.RenameIndex(
                name: "IX_Books_AuthorId",
                table: "DA-Books",
                newName: "IX_DA-Books_AuthorId");

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                table: "DA-Books",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<decimal>(
                name: "BK_Price",
                table: "DA-Books",
                type: "DECIMAL(15,3)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AddPrimaryKey(
                name: "PK_DA-Books",
                table: "DA-Books",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_BookCategory_DA-Books_BooksId",
                table: "BookCategory",
                column: "BooksId",
                principalTable: "DA-Books",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_DA-Books_Authors_AuthorId",
                table: "DA-Books",
                column: "AuthorId",
                principalTable: "Authors",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
