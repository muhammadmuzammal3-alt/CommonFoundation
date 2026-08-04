using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class SeedValueInContactType : Migration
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
(8, N'SP UNIXFOR Incident Management Platform', 1, 0, 0)
GO

SET IDENTITY_INSERT [dbo].[tblCommonContactTypes] OFF
GO
            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
