using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.TotalCare.Domain.Migrations
{
    public partial class SeedingAlertHistoryStatusTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                        SET IDENTITY_INSERT [dbo].[tblTcAlertHistoryStatuses] ON
                        GO
                        INSERT [dbo].[tblTcAlertHistoryStatuses]([Id], [Name]) VALUES 
                        (1,N'Success'),
                        (2,N'In Process'),
                        (3,N'Failed')
                        GO
                        SET IDENTITY_INSERT [dbo].[tblTcAlertHistoryStatuses] OFF
                        
            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
