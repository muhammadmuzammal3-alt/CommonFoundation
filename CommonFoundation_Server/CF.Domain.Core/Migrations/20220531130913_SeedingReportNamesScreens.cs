using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class SeedingReportNamesScreens : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                SET IDENTITY_INSERT [dbo].[Screens] ON 
                GO
                INSERT [dbo].[Screens] ([Id], [ScreenName], [IsActive], [CreatedAt], [UpdatedAt], [ApplicationId]) 
                VALUES 
                (34, N'daily_transactions', 1, 0, 0, 2),
                (35, N'daily_card_payment_transactions', 1, 0, 0, 2),
                (36, N'daily_requested_transactions', 1, 0, 0, 2),
                (37, N'daily_dispensed_pieces_per_denomination', 1, 0, 0, 2)
                GO
                SET IDENTITY_INSERT [dbo].[Screens] OFF
                GO
            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
