using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Efcore.DAL.Migrations
{
    /// <inheritdoc />
    public partial class ChangeBookWithFluentApi1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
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

            migrationBuilder.DropIndex(
                name: "IX_Books_AuthorId",
                table: "Books");

            migrationBuilder.RenameTable(
                name: "Books",
                newName: "FA-Books");

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                table: "FA-Books",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<decimal>(
                name: "Price",
                table: "FA-Books",
                type: "decimal(15,3)",
                precision: 15,
                scale: 3,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AddPrimaryKey(
                name: "PK_FA-Books",
                table: "FA-Books",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_FA-Books_AuthorId_Title",
                table: "FA-Books",
                columns: new[] { "AuthorId", "Title" },
                unique: true);

            migrationBuilder.AddCheckConstraint(
                name: "CK_Books_Price",
                table: "FA-Books",
                sql: "Price >= 0");

            migrationBuilder.AddForeignKey(
                name: "FK_BookCategory_FA-Books_BooksId",
                table: "BookCategory",
                column: "BooksId",
                principalTable: "FA-Books",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_FA-Books_Authors_AuthorId",
                table: "FA-Books",
                column: "AuthorId",
                principalTable: "Authors",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BookCategory_FA-Books_BooksId",
                table: "BookCategory");

            migrationBuilder.DropForeignKey(
                name: "FK_FA-Books_Authors_AuthorId",
                table: "FA-Books");

            migrationBuilder.DropPrimaryKey(
                name: "PK_FA-Books",
                table: "FA-Books");

            migrationBuilder.DropIndex(
                name: "IX_FA-Books_AuthorId_Title",
                table: "FA-Books");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Books_Price",
                table: "FA-Books");

            migrationBuilder.RenameTable(
                name: "FA-Books",
                newName: "Books");

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                table: "Books",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(150)",
                oldMaxLength: 150);

            migrationBuilder.AlterColumn<decimal>(
                name: "Price",
                table: "Books",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(15,3)",
                oldPrecision: 15,
                oldScale: 3);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Books",
                table: "Books",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_Books_AuthorId",
                table: "Books",
                column: "AuthorId");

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
    }
}
