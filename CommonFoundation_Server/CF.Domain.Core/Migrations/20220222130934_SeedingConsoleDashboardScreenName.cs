using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class SeedingConsoleDashboardScreenName : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
INSERT INTO [dbo].[Screens]
           ([ScreenName]
           ,[IsActive]
           ,[CreatedAt]
           ,[UpdatedAt]
           ,[ModuleId])
     VALUES
           ('tc_dashboard'
           ,1
           ,2222022
           ,2222022
           ,1)");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
