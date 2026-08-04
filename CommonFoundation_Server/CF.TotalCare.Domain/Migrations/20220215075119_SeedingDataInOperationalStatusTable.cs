using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.TotalCare.Domain.Migrations
{
    public partial class SeedingDataInOperationalStatusTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
SET IDENTITY_INSERT [dbo].[TblTcoperationalStatuses] ON
GO
INSERT [dbo].[TblTcoperationalStatuses] ([Id], [Name]) VALUES 
(1, N'All fine')
GO
INSERT [dbo].[TblTcoperationalStatuses] ([Id], [Name]) VALUES 
(2, N'Working needs attention')
GO
INSERT [dbo].[TblTcoperationalStatuses] ([Id], [Name]) VALUES 
(3, N'Working with errors')
GO
INSERT [dbo].[TblTcoperationalStatuses] ([Id], [Name]) VALUES 
(4, N'Out of order')
GO
SET IDENTITY_INSERT [dbo].[TblTcoperationalStatuses] OFF
GO


            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
