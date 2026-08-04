using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class SeedingDataInContactTypes : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
SET IDENTITY_INSERT [dbo].[tblCommonContactTypes] ON 
GO
INSERT [dbo].[tblCommonContactTypes] ([Id]
      ,[Name]
      ,[IsActive]
      ,[CreatedAt]
      ,[UpdatedAt]) VALUES 
(1, N'SP operator', 1, 0, 0),
(2, N'Project Manager', 1, 0, 0),
(3, N'Location Manager', 1, 0, 0),
(4, N'Helpdesk', 1, 0, 0),
(5, N'CIT operator', 1, 0, 0),
(6, N'Field engineer', 1, 0, 0),
(7, N'CIT manager', 1, 0, 0)

            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
