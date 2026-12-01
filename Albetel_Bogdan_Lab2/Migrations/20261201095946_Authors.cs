using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Albetel_Bogdan_Lab2.Migrations
{
    /// <inheritdoc />
    public partial class Authors : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AuthorID",
                table: "Book",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Author",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Author", x => x.ID);
                });

            migrationBuilder.Sql("""
                INSERT INTO [Author] ([FirstName], [LastName])
                SELECT DISTINCT LEFT(CASE WHEN CHARINDEX(' ', Name) = 0 THEN Name
                                         ELSE LEFT(Name, CHARINDEX(' ', Name) - 1) END, 100),
                                LEFT(CASE WHEN CHARINDEX(' ', Name) = 0 THEN ''
                                         ELSE LTRIM(SUBSTRING(Name, CHARINDEX(' ', Name) + 1, LEN(Name))) END, 100)
                FROM (SELECT TRIM([Author]) AS Name FROM [Book]) AS Legacy
                WHERE Name <> '';

                UPDATE b SET [AuthorID] = a.[ID]
                FROM [Book] b INNER JOIN [Author] a
                    ON TRIM(b.[Author]) = TRIM(CONCAT(a.[FirstName], ' ', a.[LastName]));
                """);

            migrationBuilder.DropColumn(
                name: "Author",
                table: "Book");

            migrationBuilder.CreateIndex(
                name: "IX_Book_AuthorID",
                table: "Book",
                column: "AuthorID");

            migrationBuilder.AddForeignKey(
                name: "FK_Book_Author_AuthorID",
                table: "Book",
                column: "AuthorID",
                principalTable: "Author",
                principalColumn: "ID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Book_Author_AuthorID",
                table: "Book");

            migrationBuilder.AddColumn<string>(
                name: "Author",
                table: "Book",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.Sql("""
                UPDATE b SET [Author] = TRIM(CONCAT(a.[FirstName], ' ', a.[LastName]))
                FROM [Book] b INNER JOIN [Author] a ON b.[AuthorID] = a.[ID];
                """);

            migrationBuilder.DropTable(
                name: "Author");

            migrationBuilder.DropIndex(
                name: "IX_Book_AuthorID",
                table: "Book");

            migrationBuilder.DropColumn(
                name: "AuthorID",
                table: "Book");


        }
    }
}
