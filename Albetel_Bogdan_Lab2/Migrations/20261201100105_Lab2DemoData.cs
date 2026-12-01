using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Albetel_Bogdan_Lab2.Migrations
{
    /// <inheritdoc />
    public partial class Lab2DemoData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                SET IDENTITY_INSERT [Publisher] ON;
                INSERT INTO [Publisher] ([ID], [PublisherName])
                VALUES (-1, N'Humanitas'), (-2, N'Nemira'), (-3, N'Arthur');
                SET IDENTITY_INSERT [Publisher] OFF;

                SET IDENTITY_INSERT [Author] ON;
                INSERT INTO [Author] ([ID], [FirstName], [LastName])
                VALUES (-1, N'Ioana', N'Pârvulescu'), (-2, N'Roald', N'Dahl');
                SET IDENTITY_INSERT [Author] OFF;

                SET IDENTITY_INSERT [Book] ON;
                INSERT INTO [Book] ([ID], [Title], [Price], [PublishingDate], [AuthorID], [PublisherID])
                VALUES (-1, N'Viața începe vineri', 49.90, '2009-01-01', -1, -1),
                       (-2, N'Matilda', 42.50, '1988-01-01', -2, -3);
                SET IDENTITY_INSERT [Book] OFF;
                """);

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                DELETE FROM [Book] WHERE [ID] IN (-1, -2);
                UPDATE [Book] SET [AuthorID] = NULL WHERE [AuthorID] IN (-1, -2);
                UPDATE [Book] SET [PublisherID] = NULL WHERE [PublisherID] IN (-1, -2, -3);
                DELETE FROM [Author] WHERE [ID] IN (-1, -2);
                DELETE FROM [Publisher] WHERE [ID] IN (-1, -2, -3);
                """);

        }
    }
}
