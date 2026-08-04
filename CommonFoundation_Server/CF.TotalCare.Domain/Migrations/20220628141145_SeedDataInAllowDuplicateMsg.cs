using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.TotalCare.Domain.Migrations
{
    public partial class SeedDataInAllowDuplicateMsg : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                        SET IDENTITY_INSERT [dbo].[tblTcAllowDuplicateMsgs]  ON
                        GO
                        INSERT [dbo].[tblTcAllowDuplicateMsgs] ([Id], [Name]) VALUES 
                        (0,N'No'),
                        (1,N'Only if description is deferent'),
                        (2,N'Always')
                        GO
                        SET IDENTITY_INSERT [dbo].[tblTcAllowDuplicateMsgs] OFF
                        
            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
