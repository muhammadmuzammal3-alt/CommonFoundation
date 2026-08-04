using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.TotalCare.Domain.Migrations
{
    public partial class SeedingDataInSeverityTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
SET IDENTITY_INSERT [dbo].[tblTcmessageSeverity] ON
GO
INSERT [dbo].[tblTcmessageSeverity] ([Id], [Name]) VALUES 
(0, N'Info')
GO
INSERT [dbo].[tblTcmessageSeverity] ([Id], [Name]) VALUES 
(1, N'Warning')
GO
INSERT [dbo].[tblTcmessageSeverity] ([Id], [Name]) VALUES 
(2, N'Error')
GO
SET IDENTITY_INSERT [dbo].[tblTcmessageSeverity] OFF
GO


            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
