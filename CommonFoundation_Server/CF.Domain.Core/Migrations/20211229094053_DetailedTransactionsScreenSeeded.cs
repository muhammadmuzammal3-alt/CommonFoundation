using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    /// <summary>
    /// The detailed transactions screen seeded.
    /// </summary>
    public partial class DetailedTransactionsScreenSeeded : Migration
    {
        /// <summary>
        /// Ups the.
        /// </summary>
        /// <param name="migrationBuilder">The migration builder.</param>
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"

--Database
USE [CommonFoundation]
GO
--Screens
SET IDENTITY_INSERT [dbo].[Screens] ON 
GO
INSERT[dbo].[Screens] ([Id], [ScreenName], [IsActive], [CreatedAt], [UpdatedAt], [ModuleId]) VALUES(22, N'detailed_transactions', 1, 0, 0, 2)
GO
SET IDENTITY_INSERT [dbo].[Screens] OFF
GO
   ");
        }

        /// <summary>
        /// Downs the.
        /// </summary>
        /// <param name="migrationBuilder">The migration builder.</param>
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
