using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class SeedingInDateFormatTbl : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
SET IDENTITY_INSERT [dbo].[tblCommonDateFormates] ON
GO
INSERT [dbo].[tblCommonDateFormates] ([Id]
      ,[Format]
      ,[IsActive]
      ,[CreatedAt]
      ,[UpdatedAt]) VALUES 
(1, N'dd/MM/yyyy', 1, 0, 0)

GO
SET IDENTITY_INSERT [dbo].[tblCommonDateFormates] OFF
GO

");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
