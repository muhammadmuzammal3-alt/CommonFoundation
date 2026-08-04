using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.TotalCare.Domain.Migrations
{
    public partial class SeedingDataInUserTypes : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                        SET IDENTITY_INSERT [dbo].[tblTcUserTypes] ON
                        GO
                        INSERT [dbo].[tblTcUserTypes]([Id], [Name]) VALUES 
                        (1,N'SP Operator'),
                        (2,N'Location Manager'),
                        (3,N'Project Manager'),
                        (4,N'Helpdesk'),
                        (5,N'CIT Operator'),
                        (6,N'CIT Manager'),
                        (7,N'Field Engineer'),
                        (8,N'UNIXFOR Incident Management Platform')
                        GO
                        SET IDENTITY_INSERT [dbo].[tblTcUserTypes] OFF
                        
            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
