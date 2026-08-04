using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.TotalCare.Domain.Migrations
{
    public partial class SeedingDataInSourceTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
SET IDENTITY_INSERT [dbo].[tblTcmessageSource] ON
GO
INSERT [dbo].[tblTcmessageSource] ([Id], [Name]) VALUES 
(0, N'System Messages')
GO
INSERT [dbo].[tblTcmessageSource] ([Id], [Name]) VALUES 
(1, N'Application Messages')
GO
INSERT [dbo].[tblTcmessageSource] ([Id], [Name]) VALUES 
(2, N'User Messages')
GO
SET IDENTITY_INSERT [dbo].[tblTcmessageSource] OFF
GO


            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
