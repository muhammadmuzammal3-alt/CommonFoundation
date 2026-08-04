using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class SeedingUptimeScreens : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                SET IDENTITY_INSERT [dbo].[Screens] ON 
                GO
                INSERT [dbo].[Screens] ([Id], [ScreenName], [IsActive], [CreatedAt], [UpdatedAt], [ApplicationId]) 
                VALUES 
                (38, N'downtime_messages_lists', 1, 0, 0, 3),
                (39, N'sp_uptime_basic', 1, 0, 0, 3),
                (40, N'service_availability', 1, 0, 0, 3),
                (41, N'sp_availability', 1, 0, 0, 3)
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
