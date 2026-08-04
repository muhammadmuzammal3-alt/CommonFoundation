using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.TotalCare.Domain.Migrations
{
    public partial class UpdateOperationalStatuses : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
update TblTcoperationalStatuses set [Name] = 'All Fine' where Id = 1
update TblTcoperationalStatuses set [Name] = 'Out Of Order' where Id = 2
update TblTcoperationalStatuses set [Name] = 'Working With Errors' where Id = 3
update TblTcoperationalStatuses set [Name] = 'Needs Attention' where Id = 4
SET IDENTITY_INSERT [dbo].[TblTcoperationalStatuses] ON
GO
INSERT [dbo].[TblTcoperationalStatuses] ([Id], [Name]) VALUES 
(-1, N'Unknown')
SET IDENTITY_INSERT [dbo].[TblTcoperationalStatuses] OFF
GO
");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
