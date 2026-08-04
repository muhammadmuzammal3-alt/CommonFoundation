using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.TotalCare.Domain.Migrations
{
    public partial class SeedAlertTypes : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                        SET IDENTITY_INSERT [dbo].[tblTcAlertTypes] ON
                        GO
                        INSERT [dbo].[tblTcAlertTypes]([Id], [Name]) VALUES 
                        (1,N'Notification'),
                        (2,N'Reminder')
                        GO
                        SET IDENTITY_INSERT [dbo].[tblTcAlertTypes] OFF
                        
            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
