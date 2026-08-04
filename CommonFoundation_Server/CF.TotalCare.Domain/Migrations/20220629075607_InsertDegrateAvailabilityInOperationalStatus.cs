using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.TotalCare.Domain.Migrations
{
    public partial class InsertDegrateAvailabilityInOperationalStatus : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
SET IDENTITY_INSERT [dbo].[TblTcoperationalStatuses] ON
GO
INSERT [dbo].[TblTcoperationalStatuses] ([Id], [Name]) VALUES 
(5, N'Degrade Availability')
SET IDENTITY_INSERT [dbo].[TblTcoperationalStatuses] OFF
");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
