using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class SeedConnectionSecurityTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
SET IDENTITY_INSERT [dbo].[tblCommonConnectionSecurities] ON 
GO
INSERT [dbo].[tblCommonConnectionSecurities] ([Id]
      ,[Name]) VALUES 
(1, N'None')
INSERT [dbo].[tblCommonConnectionSecurities] ([Id]
      ,[Name]) VALUES 
(2, N'TLS, if available')
INSERT [dbo].[tblCommonConnectionSecurities] ([Id]
      ,[Name]) VALUES 
(3, N'TLS')
INSERT [dbo].[tblCommonConnectionSecurities] ([Id]
      ,[Name]) VALUES 
(4, N'SSL')
SET IDENTITY_INSERT [dbo].[tblCommonConnectionSecurities] OFF 
GO
            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
