using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class SeedEncodingTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
SET IDENTITY_INSERT [dbo].[tblCommonEncodings] ON 
GO
INSERT [dbo].[tblCommonEncodings] ([Id]
      ,[Name]) VALUES 
(1, N'UTF-8')
INSERT [dbo].[tblCommonEncodings] ([Id]
      ,[Name]) VALUES 
(2, N'GSM')
SET IDENTITY_INSERT [dbo].[tblCommonEncodings] OFF 
GO
            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
