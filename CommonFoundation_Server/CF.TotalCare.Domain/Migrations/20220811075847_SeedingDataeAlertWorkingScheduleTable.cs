using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.TotalCare.Domain.Migrations
{
    public partial class SeedingDataeAlertWorkingScheduleTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                        SET IDENTITY_INSERT [dbo].[tblTcAlertWorkingSchedules] ON
                        GO
                        INSERT [dbo].[tblTcAlertWorkingSchedules]([Id], [Name]) VALUES 
                        (1,N'Location Working Schedule'),
                        (2,N'SP Working Schedule'),
                        (3,N'24/7')
                        GO
                        SET IDENTITY_INSERT [dbo].[tblTcAlertWorkingSchedules] OFF
                        
            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
