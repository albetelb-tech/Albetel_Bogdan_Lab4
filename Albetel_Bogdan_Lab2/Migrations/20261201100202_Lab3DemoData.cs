using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Albetel_Bogdan_Lab2.Migrations
{
    /// <inheritdoc />
    public partial class Lab3DemoData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                SET IDENTITY_INSERT [Category] ON;
                INSERT INTO [Category] ([ID], [CategoryName])
                VALUES (-1, N'Ficțiune'), (-2, N'Literatură pentru copii'), (-3, N'Roman istoric');
                SET IDENTITY_INSERT [Category] OFF;

                SET IDENTITY_INSERT [Book] ON;
                INSERT INTO [Book] ([ID], [Title], [Price], [PublishingDate], [AuthorID], [PublisherID])
                SELECT -3, N'Charlie și fabrica de ciocolată', 39.90, '1964-01-01',
                       (SELECT [ID] FROM [Author] WHERE [ID] = -2),
                       (SELECT [ID] FROM [Publisher] WHERE [ID] = -3);
                SET IDENTITY_INSERT [Book] OFF;

                INSERT INTO [BookCategory] ([BookID], [CategoryID])
                SELECT b.[ID], c.[CategoryID]
                FROM (VALUES (-1, -1), (-1, -3), (-3, -2)) AS c([BookID], [CategoryID])
                INNER JOIN [Book] b ON b.[ID] = c.[BookID];
                """);

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                DELETE FROM [Book] WHERE [ID] = -3;
                DELETE FROM [Category] WHERE [ID] IN (-1, -2, -3);
                """);

        }
    }
}
